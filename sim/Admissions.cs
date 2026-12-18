namespace InheritTheWinter.Sim;

/// <summary>The request and the people who can vote are part of the starting state.</summary>
internal sealed record RequestData(string Id, string Family, string Sponsor, IReadOnlyList<string> Voters,
    IReadOnlyList<TieData> Ties);
internal sealed record TieData(string From, string To, int Affection, int Trust, int Respect);
internal sealed record Ballot(string Resident, int Loyalty, int Trust, int Heat, int Values, int Ambition,
    string Item, string Answer, int Support, int Credibility, bool Conflict, bool? KeeperChoice)
{
    public int Total => Loyalty + Trust + Heat + Values + Ambition + Support;
    public bool Yes => KeeperChoice ?? (Total > 0);
}
internal sealed record Motion(string Id, int Year, int Slot, string Event, IReadOnlyList<Ballot> Ballots);

public sealed record DialReadout(string Toward, int Affection, int Trust, int Respect);
public sealed record BallotReadout(string Resident, int Loyalty, int Trust, int Heat, int Values, int Ambition,
    string Item, string Answer, int Support, int Credibility, bool Conflict, bool IsKeeper,
    int Total, bool Yes, string Line);
public sealed record VoteReadout(string Request, string Sponsor, string Proposal, int Slot, bool Held, bool Passed,
    string Line, string Result, IReadOnlyList<BallotReadout> Ballots);

/// <summary>The Keeper can secure a hearing. Only the residents can decide admission.</summary>
internal static class Admissions
{
    public const string Hearing = "call-vote";
    public const string Kind = "admission";

    public static DialReadout Dials(State state, string from, string to)
    {
        TieData? pair = state.Scenario.Request?.Ties.FirstOrDefault(t => t.From == from && t.To == to);
        return new DialReadout(to, pair?.Affection ?? Rules.NeutralDial, pair?.Trust ?? Rules.NeutralDial, pair?.Respect ?? Rules.NeutralDial);
    }

    // Only the current maker's track record known to this voter affects belief.
    internal static int Credibility(State state, string voter)
    {
        int trust = Dials(state, voter, state.Keeper).Trust;
        foreach (PromiseFact p in state.Promises)
        {
            if (p.Maker != state.Keeper || !(p.Beneficiaries.Contains(voter) || p.Witnesses.Contains(voter))) continue;
            if (p.State == Reckoning.Kept) trust += Rules.CredibilityStep;
            if (p.State == Reckoning.Broken) trust -= Rules.CredibilityStep;
        }
        return Math.Clamp(trust, 0, Rules.FullCredibility);
    }

    public static IReadOnlyList<Ballot> Vote(State state, RequestData request, bool keeperYes)
    {
        var votes = new List<Ballot>();
        foreach (ResidentState person in state.Residents)
        {
            if (!request.Voters.Contains(person.Id)) continue;
            if (person.Id == state.Keeper)
            {
                votes.Add(new Ballot(person.Id, 0, 0, 0, 0, 0, "", "", 0, 0, false, keeperYes));
                continue;
            }
            int loyalty = ((Bonds.Loyalty(state, person) ?? Rules.NeutralDial) - Rules.NeutralDial) / Rules.VoteStep;
            int trust = person.Id == request.Sponsor ? Rules.SponsorSupport : (Dials(state, person.Id, request.Sponsor).Trust - Rules.NeutralDial) / Rules.VoteStep;
            int heat = state.HomeOf(person).Fixed == Heat.Cold ? Rules.ColdVote : 0;
            int values = person.Values.Sum(value => value switch
            {
                "fairness" or "merit" or "freedom" => Rules.WelcomingValue,
                "safety" or "tradition" => Rules.CautiousValue,
                _ => 0
            });
            int ambition = person.Ambition is { Strength: Rules.Strong } ? Rules.CompetingWish : 0;
            // The Voss request competes for beds and fuel. A household gets at most one heat demand.
            var item = state.Agenda.Find(i => i.Year == state.Year && i.Slot > 0 &&
                i.Demand == Reckoning.HeatDemand && i.Household == person.Household);
            int support = 0, credibility = 0;
            bool conflict = false;
            if (item is { Answer: Reckoning.Grant })
            {
                support = Rules.RequestSupport;
                if (item.Level == Heat.Warm) ambition = 0;
            }
            else if (item is { Answer: Reckoning.Promise })
            {
                conflict = Reckoning.HeatConflict(state, item, includePromises: true) != null;
                credibility = Credibility(state, person.Id);
                if (!conflict)
                    support = (Rules.RequestSupport * credibility + Rules.FullCredibility / 2) / Rules.FullCredibility;
            }
            votes.Add(new Ballot(person.Id, loyalty, trust, heat, values, ambition,
                item?.Id ?? "", item?.Answer ?? "", support, credibility, conflict, null));
        }
        return votes;
    }

    public static VoteReadout Read(State state, Templates text, RequestData request)
    {
        Motion? motion = state.Motion;
        var lines = new List<BallotReadout>();
        foreach (Ballot vote in motion?.Ballots ?? Array.Empty<Ballot>())
        {
            string name = state.Resident(vote.Resident)!.Name;
            string choice = text.Fill(vote.Yes ? "vote.yes" : "vote.no");
            string line;
            if (vote.KeeperChoice.HasValue)
                line = text.Line("vote.keeper", ("name", name), ("choice", choice));
            else
            {
                string reason = vote.Resident == request.Sponsor ? "vote.sponsor" : "vote.trust";
                line = text.Line(reason, ("name", name), ("sponsor", state.Resident(request.Sponsor)!.Name),
                    ("choice", choice), ("loyalty", Signed(vote.Loyalty)), ("trust", Signed(vote.Trust)),
                    ("heat", Signed(vote.Heat)), ("values", Signed(vote.Values)),
                    ("ambition", Signed(vote.Ambition)), ("total", Signed(vote.Total)));
                if (vote.Answer == Reckoning.Grant)
                    line += " " + text.Line("vote.grant", ("points", Signed(vote.Support)));
                else if (vote.Answer == Reckoning.Promise)
                    line += " " + (vote.Conflict ? text.Fill("vote.conflict") :
                        text.Line("vote.promise", ("points", Signed(vote.Support)), ("belief", Digits.Of(vote.Credibility))));
                if (vote.Total == 0) line += " " + text.Fill("vote.zero");
            }
            lines.Add(new BallotReadout(vote.Resident, vote.Loyalty, vote.Trust, vote.Heat, vote.Values,
                vote.Ambition, vote.Item, vote.Answer, vote.Support, vote.Credibility, vote.Conflict,
                vote.KeeperChoice.HasValue, vote.Total, vote.Yes, line));
        }
        int yes = lines.Count(v => v.Yes), no = lines.Count - yes;
        string outcome = yes > no ? "passed" : yes == no ? "tied" : "failed";
        string result = lines.Count == 0 ? "" : text.Line("vote." + outcome, ("family", request.Family),
            ("yes", Digits.Of(yes)), ("no", Digits.Of(no)));
        return new VoteReadout(request.Id, request.Sponsor, motion?.Id ?? "", motion?.Slot ?? 0, lines.Count > 0,
            yes > no, text.Line("vote.request", ("family", request.Family), ("sponsor", state.Resident(request.Sponsor)!.Name)), result, lines);
    }

    private static string Signed(int number) => (number > 0 ? "+" : "") + Digits.Of(number);
}
