namespace InheritTheWinter.Sim;

/// <summary>
/// The leadership vote and what follows it (docs/CONTRACT.md, "Leadership vote" and "Succession"): who stands
/// against the Keeper, what each voter makes of the two of them, and how the office changes hands. Everything here
/// works in facts. No sentence is built in this file, and nothing here draws.
/// </summary>
internal static class Leadership
{
    // The three parts a resident can play in a vote.
    public const string KeeperRole = "keeper";
    public const string Challenger = "challenger";
    public const string Voter = "voter";

    /// <summary>The kind <c>MakePromise</c> takes to match a challenger's offer.</summary>
    public const string Match = "match-offer";

    // How a promise came to be made, beside answering an item and pledging a hearing.
    public const string ByMatch = "match";
    public const string ByMandate = "mandate";

    /// <summary>
    /// The challenge that stands at this year's Reckoning, or null. A starting state's challenge stands in that
    /// state's own year, until the Hall has voted on it.
    /// </summary>
    public static ChallengeData? Standing(State state) =>
        state.Scenario.Challenge is ChallengeData challenge && state.Year == state.Scenario.Year
        && state.Keeper != challenge.Challenger && !state.Elections.Exists(election => election.Year == state.Year)
            ? challenge : null;

    /// <summary>How many years the Keeper has sealed the doors, this one included when it is sealed.</summary>
    public static int Tenure(State state) => Math.Max(0, state.Year - state.KeeperSince);

    /// <summary>The promise by which the Keeper matched an offer this year, or null.</summary>
    public static PromiseFact? MatchOf(State state, OfferData offer) =>
        state.Promises.Find(promise => promise.Origin == ByMatch && promise.Offer == offer.Id && promise.YearMade == state.Year);

    /// <summary>The Keeper matches an offer: the same heat for the same household, promised from the chair.</summary>
    public static void MakeMatch(State state, OfferData offer)
    {
        state.Promises.Add(new PromiseFact(
            "p" + Digits.Of(state.NextPromise++), state.Keeper, Reckoning.Office, Reckoning.HouseholdOf(state, offer.Household, state.Keeper),
            Reckoning.HeatDemand, offer.Household, offer.Level, state.Year, state.Year + 1, Reckoning.Witnesses(state),
            Reckoning.Open, 0, "", ByMatch, state.Keeper, offer.Id));
    }

    /// <summary>
    /// Whether the Keeper's matches could all be kept next winter together with what this Reckoning has granted.
    /// A match that could not is worth nothing to anyone.
    /// </summary>
    public static bool MatchesClash(State state)
    {
        var wanted = new List<(string Household, Heat Level)>();
        foreach (PromiseFact promise in state.Promises)
        {
            if (promise.Origin == ByMatch && promise.YearMade == state.Year) wanted.Add((promise.Household, promise.Level!.Value));
        }
        if (wanted.Count == 0) return false;
        foreach (AgendaItemFact item in state.Agenda)
        {
            if (item.Year == state.Year && item.Answer == Reckoning.Grant && item.Demand == Reckoning.HeatDemand)
                wanted.Add((item.Household, item.Level!.Value));
        }
        return Reckoning.HeatProblem(state, wanted) is not null;
    }

    /// <summary>
    /// What a voter makes of a person's word: their trust in them, moved by every promise that person answered for
    /// and kept or broke where the voter could see, as a beneficiary or a witness.
    /// </summary>
    public static BeliefFact Belief(State state, string voter, string person)
    {
        int trust = Ties.Trust(state, voter, person), kept = 0, broken = 0;
        foreach (PromiseFact promise in state.Promises)
        {
            if (promise.Bound != person || !(promise.Beneficiaries.Contains(voter) || promise.Witnesses.Contains(voter))) continue;
            if (promise.State == Reckoning.Kept) kept++;
            if (promise.State == Reckoning.Broken) broken++;
        }
        return new BeliefFact(person, trust, kept, broken,
            Math.Clamp(trust + (kept - broken) * Rules.CredibilityStep, 0, Rules.FullCredibility));
    }

    /// <summary>
    /// Every ballot as it would be cast now, in resident order. The Keeper and the challenger each vote for
    /// themselves. Every other voter adds up what they hold against the Keeper and for the challenger, and votes
    /// for the change only when the sum is above zero.
    /// </summary>
    public static List<LeaderBallot> Ballots(State state, ChallengeData challenge)
    {
        int tenure = Tenure(state);
        bool clash = MatchesClash(state);
        var ballots = new List<LeaderBallot>();
        foreach (ResidentState person in state.Residents)
        {
            if (!challenge.Voters.Contains(person.Id)) continue;
            if (person.Id == state.Keeper || person.Id == challenge.Challenger)
            {
                ballots.Add(new LeaderBallot(person.Id, person.Id == state.Keeper ? KeeperRole : Challenger, 0, 0, 0, "", 0, null, "", 0, null, false));
                continue;
            }
            int loyalty = (Rules.NeutralDial - (Bonds.Loyalty(state, person) ?? Rules.NeutralDial)) / Rules.LeadershipLoyaltyStep;
            int trust = (Ties.Trust(state, person.Id, challenge.Challenger) - Rules.NeutralDial) / Rules.VoteStep;
            int years = 0;
            if (tenure >= Rules.LongTenure)
            {
                // Long tenure counts through values: Freedom holds it against a Keeper, and Tradition counts it for.
                if (person.Values.Contains("freedom")) years += Rules.TenurePoints;
                if (person.Values.Contains("tradition")) years -= Rules.TenurePoints;
            }

            // An offer speaks to the household it names. The Keeper's match is the same heat on the Keeper's word.
            OfferData? offer = challenge.Offers.FirstOrDefault(one => one.Household == person.Household);
            int offerPoints = 0, matchPoints = 0;
            BeliefFact? offerBelief = null, matchBelief = null;
            string match = "";
            if (offer is not null)
            {
                int worth = Rules.OfferPointsPerLevel * Rules.LevelsAbove(offer.Level, Heat.Cold);
                offerBelief = Belief(state, person.Id, challenge.Challenger);
                offerPoints = Rules.AtCredibility(worth, offerBelief.Credibility);
                if (MatchOf(state, offer) is PromiseFact promise)
                {
                    match = promise.Id;
                    matchBelief = Belief(state, person.Id, state.Keeper);
                    matchPoints = clash ? 0 : Rules.AtCredibility(worth, matchBelief.Credibility);
                }
            }
            ballots.Add(new LeaderBallot(person.Id, Voter, loyalty, trust, years,
                offer?.Id ?? "", offerPoints, offerBelief, match, matchPoints, matchBelief, match != "" && clash));
        }
        return ballots;
    }

    /// <summary>
    /// Holds the vote on a standing challenge and, if the challenger wins, hands over the office. Called when the
    /// Reckoning closes, after its answers have moved loyalty, so the ballots count the meeting that just ended.
    /// </summary>
    public static void Decide(State state)
    {
        if (Standing(state) is not ChallengeData challenge) return;
        var election = new ElectionFact("e" + Digits.Of(state.NextEvent++), state.Year, state.Keeper, challenge.Challenger, Tenure(state), Ballots(state, challenge));
        state.Elections.Add(election);
        if (election.ChallengerWins) Succeed(state, challenge, election.Event);
    }

    /// <summary>
    /// The office changes hands. The offers become the new Keeper's mandate, each a promise in the ledger. Every
    /// open promise that binds the office passes to the new Keeper, who now answers for it. The former Keeper
    /// stays in the Hall as a resident.
    /// </summary>
    private static void Succeed(State state, ChallengeData challenge, string @event)
    {
        string old = state.Keeper, next = challenge.Challenger;
        var moved = new List<string>();
        for (int at = 0; at < state.Promises.Count; at++)
        {
            PromiseFact promise = state.Promises[at];
            if (promise.State != Reckoning.Open || promise.Binds != Reckoning.Office || promise.Bound != old) continue;
            state.Promises[at] = promise with { Bound = next };
            moved.Add(promise.Id);
        }
        var mandate = new List<string>();
        foreach (OfferData offer in challenge.Offers)
        {
            string id = "p" + Digits.Of(state.NextPromise++);
            state.Promises.Add(new PromiseFact(
                id, next, Reckoning.Office, Reckoning.HouseholdOf(state, offer.Household, next),
                Reckoning.HeatDemand, offer.Household, offer.Level, state.Year, state.Year + 1,
                state.Residents.Where(resident => resident.Id != next && resident.Age >= Rules.SpeakingAge).Select(resident => resident.Id).ToList(),
                Reckoning.Open, 0, "", ByMandate, next, offer.Id));
            mandate.Add(id);
        }
        state.Successions.Add(new SuccessionFact(@event, state.Year, old, next, mandate, moved));
        state.Keeper = next;
        state.KeeperSince = state.Year + 1;
    }
}
