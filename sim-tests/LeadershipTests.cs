using System.Text.RegularExpressions;
using InheritTheWinter.Sim;

namespace InheritTheWinter.SimTests;

/// <summary>
/// The leadership vote and the change of Keeper (docs/CONTRACT.md, "Leadership vote" and "Succession"): who stands,
/// what each ballot adds up, how the Keeper can match an offer, and what passes to the winner with the office.
/// </summary>
public static class LeadershipTests
{
    private const string Challenge = "election-challenge";

    // ---------------------------------------------------------------- a town for the arithmetic

    /// <summary>
    /// Six households of one adult each in year 10. Person1 is the Keeper since year 1, Person2 the Furnace
    /// engineer, Person3 the challenger, who offers House6 a warm place. Person4 stands at loyalty 20, Person5 at
    /// 73 and Person6 at 50.
    /// </summary>
    private static Town Six(string since = "1", string more = "")
    {
        var town = new Town { Year = 10 };
        town.Household(40);
        town.Household(40);
        town.Household(40);
        town.Loyalty = 20;
        town.Household(40);
        town.Loyalty = 73;
        town.Household(40);
        town.Loyalty = 50;
        town.Household(40);
        town.Extra = (since == "" ? "" : "\"keeperSince\": " + since + ", ")
            + "\"challenge\": { \"challenger\": \"r3\", \"voters\": [\"r1\", \"r2\", \"r3\", \"r4\", \"r5\", \"r6\"], "
            + "\"offers\": [ { \"id\": \"o1\", \"household\": \"h6\", \"level\": \"warm\" } ] }, "
            + "\"ties\": [ { \"source\": \"r4\", \"target\": \"r3\", \"affection\": 50, \"trust\": 95, \"respect\": 50 }, "
            + "{ \"source\": \"r5\", \"target\": \"r3\", \"affection\": 50, \"trust\": 44, \"respect\": 50 }, "
            + "{ \"source\": \"r6\", \"target\": \"r3\", \"affection\": 50, \"trust\": 70, \"respect\": 50 } ], " + more;
        return town;
    }

    /// <summary>The town's data, with the values of some residents changed: "r2=freedom" and the like.</summary>
    private static GameData Data(Town town, params string[] values)
    {
        string text = town.ScenarioText();
        foreach (string one in values)
        {
            string[] parts = one.Split('=');
            string list = string.Join(", ", parts[1].Split('+', StringSplitOptions.RemoveEmptyEntries).Select(value => "\"" + value + "\""));
            text = Regex.Replace(text, "(\"id\": \"" + parts[0] + "\",[^\\n]*\"values\": )\\[[^\\]]*\\]", "$1[" + list + "]");
        }
        List<(string Name, string Text)> files = Play.FilesWithoutScenarios();
        files.Add(("data/scenarios/town.json", text));
        return GameData.FromFiles(files);
    }

    private static State Open(GameData data) => new(data.Scenario("town")!, 1);

    private static LeaderBallot Ballot(State state, string resident) =>
        Leadership.Ballots(state, state.Scenario.Challenge!).Single(ballot => ballot.Resident == resident);

    // ---------------------------------------------------------------- the ballot

    public static void ABallotAddsLoyaltyTrustTenureAndTheOffer()
    {
        State state = Open(Data(Six(), "r2=freedom", "r5=tradition", "r6=freedom+tradition"));
        Check.Same(9, Leadership.Tenure(state), "year 10 under a Keeper since year 1 is nine winters sealed");
        Check.Same(6, Leadership.Ballots(state, state.Scenario.Challenge!).Count, "one ballot for each listed voter");

        LeaderBallot keeper = Ballot(state, "r1"), challenger = Ballot(state, "r3");
        Check.That(keeper is { Role: Leadership.KeeperRole, Total: 0, ForChallenger: false }, "the Keeper votes for the Keeper, whatever the sum");
        Check.That(challenger is { Role: Leadership.Challenger, Total: 0, ForChallenger: true }, "the challenger votes for the change, whatever the sum");

        LeaderBallot second = Ballot(state, "r2");
        Check.That(second is { Loyalty: 0, Trust: 0, Tenure: 2, Total: 2, ForChallenger: true }, "Freedom counts a long tenure against the Keeper: " + second);
        LeaderBallot fourth = Ballot(state, "r4");
        Check.That(fourth is { Loyalty: 6, Trust: 4, Tenure: 0, Offer: "", Total: 10, ForChallenger: true }, "loyalty 20 is +6 and trust 95 is +4: " + fourth);
        LeaderBallot fifth = Ballot(state, "r5");
        Check.That(fifth is { Loyalty: -4, Trust: 0, Tenure: -2, Total: -6, ForChallenger: false },
            "loyalty 73 is -4 and trust 44 is 0, both rounded toward zero, and Tradition counts the tenure for the Keeper: " + fifth);
        LeaderBallot sixth = Ballot(state, "r6");
        Check.That(sixth is { Loyalty: 0, Trust: 2, Tenure: 0, Offer: "o1", OfferPoints: 3, Match: "", MatchPoints: 0, Total: 5, ForChallenger: true },
            "a warm place is worth 4, believed at 70 in 100 that is 2.8 and rounds to 3, and Freedom and Tradition together cancel: " + sixth);
        Check.That(sixth.OfferBelief is { Person: "r3", Trust: 70, Kept: 0, Broken: 0, Credibility: 70 }, "the belief behind the offer is on the ballot");
    }

    public static void AShortTenureCountsForNobody()
    {
        State state = Open(Data(Six("3"), "r2=freedom", "r5=tradition"));
        Check.Same(7, Leadership.Tenure(state), "seven winters");
        Check.Same(0, Ballot(state, "r2").Tenure, "Freedom does not count seven years as long");
        Check.Same(0, Ballot(state, "r5").Tenure, "and Tradition gives nothing for it");
        State eight = Open(Data(Six("2"), "r2=freedom"));
        Check.Same(2, Ballot(eight, "r2").Tenure, "eight years is long");
    }

    public static void AMatchCountsAtTheKeepersOwnCredibility()
    {
        // The Keeper once kept a promise to House6, so Person6 believes the Keeper at 75 in 100.
        const string kept = "\"promises\": [ { \"id\": \"p1\", \"maker\": \"r1\", \"household\": \"h6\", \"level\": \"adequate\", \"made\": 8, \"due\": 9, \"state\": \"kept\", \"settled\": 9 } ],";
        State state = Open(Data(Six("1", kept)));
        Check.That(Leadership.Belief(state, "r6", "r1") is { Trust: 50, Kept: 1, Broken: 0, Credibility: 75 }, "a kept promise the voter gained from adds 25");
        Check.That(Leadership.Belief(state, "r5", "r1") is { Kept: 1, Credibility: 75 }, "and so it does for a witness");
        Leadership.MakeMatch(state, state.Scenario.Challenge!.Offers[0]);
        LeaderBallot sixth = Ballot(state, "r6");
        Check.That(sixth is { OfferPoints: 3, Match: "p2", MatchPoints: 3, MatchConflict: false, Total: 2, ForChallenger: true },
            "the match is worth 4 at 75 in 100, which is 3, and it is taken off the sum: " + sixth);
        Check.That(sixth.MatchBelief is { Person: "r1", Credibility: 75 }, "the belief behind the match is on the ballot");
        Check.Same(0, Ballot(state, "r4").MatchPoints, "a match speaks only to the household the offer names");

        PromiseFact match = state.Promises[^1];
        Check.That(match is { Id: "p2", Maker: "r1", Bound: "r1", Binds: "office", Origin: Leadership.ByMatch, Offer: "o1", Household: "h6", YearMade: 10, YearDue: 11, State: "open" },
            "the match is a promise from the chair for next winter: " + match);
        Check.That(match.Level == Heat.Warm && match.Beneficiaries.SequenceEqual(new[] { "r6" }), "the same heat for the same household");
    }

    public static void BeliefFollowsWhoAnswersForAPromiseAndStaysWithinBounds()
    {
        State state = Open(Data(Six()));
        PromiseFact Past(string id, string bound, string how) => new(id, "r1", "office", new[] { "r6" }, "heat", "h6", Heat.Adequate,
            8, 9, new[] { "r4" }, how, 9, "", "answer", bound, "");
        state.Promises.Add(Past("p1", "r3", "broken"));
        Check.That(Leadership.Belief(state, "r6", "r3") is { Trust: 70, Broken: 1, Credibility: 45 }, "a breach counts against whoever answered for the promise");
        Check.That(Leadership.Belief(state, "r6", "r1") is { Broken: 0, Credibility: 50 }, "and not against the one who first made it");
        Check.That(Leadership.Belief(state, "r5", "r3") is { Broken: 0, Credibility: 44 }, "a resident who neither gained nor witnessed knows nothing of it");
        state.Promises.Add(Past("p2", "r3", "broken"));
        state.Promises.Add(Past("p3", "r3", "broken"));
        Check.Same(0, Leadership.Belief(state, "r6", "r3").Credibility, "belief never falls below zero");
        state.Promises.Clear();
        state.Promises.Add(Past("p1", "r3", "kept"));
        state.Promises.Add(Past("p2", "r3", "kept"));
        Check.Same(100, Leadership.Belief(state, "r6", "r3").Credibility, "and never rises above 100");
    }

    // ---------------------------------------------------------------- the vote

    /// <summary>Plays the town's year with adequate heat for all and refuses whatever comes to the agenda.</summary>
    private static Simulation Voted(Town town, params string[] values)
    {
        var sim = new Simulation(Data(town, values));
        Play.Accepted(sim.StartRun("town", 1), "StartRun town");
        Play.Winter(sim, string.Join(",", Enumerable.Repeat("adequate", sim.Households().Count)));
        Play.Reckon(sim);
        return sim;
    }

    private static Town Four(int third, int fourth)
    {
        var town = new Town { Year = 10, Budget = 8 };
        town.Household(40);
        town.Household(40);
        town.Loyalty = third;
        town.Household(40);
        town.Loyalty = fourth;
        town.Household(40);
        town.Extra = "\"keeperSince\": 9, \"challenge\": { \"challenger\": \"r2\", \"voters\": [\"r1\", \"r2\", \"r3\", \"r4\"], "
            + "\"offers\": [ { \"id\": \"o1\", \"household\": \"h3\", \"level\": \"adequate\" } ] },";
        town.Engineer = "r3";
        return town;
    }

    public static void ATieLeavesTheKeeperInOffice()
    {
        Simulation sim = Voted(Four(5, 95));
        LeadershipReadout vote = sim.Leadership()!;
        Check.That(vote is { Held: true, KeeperStays: true, ForKeeper: 2, ForChallenger: 2, Keeper: "r1", Challenger: "r2" }, "two against two: " + vote.Result);
        Check.Same("The vote tied, 2 for Person1 and 2 for Person2. A tie leaves Person1 in office.", vote.Result, "the result says a tie keeps the Keeper");
        Check.Same("r1", sim.Run().Keeper, "the Keeper is still the Keeper");
        Check.That(sim.Succession() is null, "and there is no succession");
        Check.That(sim.Ledger().Promises.Count == 0, "the challenger's offers bind nobody when the challenger loses");
        ChronicleEntry entry = sim.Chronicle().Years.Single().Entries.Single(one => one.Kind == "leadership");
        Check.Same("Person2 stood against Person1 for the office of Keeper. The vote tied, 2 to 2, and the tie left Person1 in office.", entry.Line, "the Chronicle keeps the tie");
        Check.That(!sim.Chronicle().Years.Single().Entries.Any(one => one.Kind == "succession"), "and records no succession");
    }

    public static void AVoterAtZeroKeepsTheKeeper()
    {
        // Loyalty 50 and trust 50 with no offer for House4 add up to nothing at all.
        Simulation sim = Voted(Four(95, 50));
        LeadershipReadout vote = sim.Leadership()!;
        LeaderBallotReadout fourth = vote.Ballots.Single(ballot => ballot.Resident == "r4");
        Check.That(fourth is { Total: 0, ForChallenger: false }, "a score of zero is a vote for the Keeper: " + fourth.Line);
        Check.That(fourth.Line.EndsWith("A score of zero keeps the Keeper.", StringComparison.Ordinal), "and the ballot says so: " + fourth.Line);
        Check.That(vote is { KeeperStays: true, ForKeeper: 3, ForChallenger: 1 }, "three to one");
        Check.Same("Person1 remains Keeper. The Hall voted 3 for Person1 and 1 for Person2.", vote.Result, "the result");
    }

    public static void AStrictMajorityHandsOverTheOffice()
    {
        Simulation sim = Voted(Four(5, 5));
        LeadershipReadout vote = sim.Leadership()!;
        Check.That(vote is { Held: true, KeeperStays: false, ForKeeper: 1, ForChallenger: 3, Keeper: "r1", Challenger: "r2" }, "three against one: " + vote.Result);
        Check.Same("Person2 takes the office of Keeper from year 11. The Hall voted 3 for Person2 and 1 for Person1.", vote.Result, "the result");
        Check.Same("r2", sim.Run().Keeper, "the run has a new Keeper");
        Check.That(sim.CanonicalText().Contains("\nkeeper r2 since=11\n"), "who holds the office from next year");
        LeaderBallotReadout third = vote.Ballots.Single(ballot => ballot.Resident == "r3");
        Check.That(third is { Loyalty: 9, Offer: "o1", OfferPoints: 1 }, "an adequate winter is worth 2, and at 50 in 100 that is 1: " + third.Line);
        foreach (LeaderBallotReadout ballot in vote.Ballots)
        {
            Check.Same(ballot.Loyalty + ballot.Trust + ballot.Tenure + ballot.OfferPoints - ballot.MatchPoints, ballot.Total, ballot.Resident + ": the parts add up to the total");
            Play.Finished(ballot.Line, "ballot " + ballot.Resident);
        }
    }

    public static void TheVoteNeedsNoLuck()
    {
        Simulation one = Voted(Four(5, 5));
        var other = new Simulation(Data(Four(5, 5)));
        Play.Accepted(other.StartRun("town", 1), "StartRun town");
        Play.Winter(other, "adequate,adequate,adequate,adequate");
        int before = other.WinterDraws;
        Play.Reckon(other);
        Check.Same(before, other.WinterDraws, "closing the Reckoning and holding the vote draws nothing");
        Check.Same(one.CanonicalText(), other.CanonicalText(), "the same year gives the same vote");
    }

    // ---------------------------------------------------------------- the built-in challenge

    public static void TheChallengeStandsFromTheSealing()
    {
        Check.That(Play.Start().Leadership() is null, "nobody stands against the Keeper in the bad winter");
        Simulation sim = Play.Start(1, Challenge);
        LeadershipReadout standing = sim.Leadership()!;
        Check.That(standing is { Year: 10, Keeper: "r1", Challenger: "r5", Tenure: 9, Held: false, KeeperStays: true, Result: "" }, "Carmen Reyes stands against Ilse Brandt");
        Check.Same("r1,r2,r4,r5,r6,r7", string.Join(",", standing.Voters), "the voters, in resident order");
        Check.Same(0, standing.Ballots.Count, "no ballot is shown before the vote is held");
        Check.Same("o1:h3:warm:11,o2:h1:adequate:11", string.Join(",", standing.Offers.Select(offer => $"{offer.Id}:{offer.Household}:{offer.Level}:{offer.DueYear}")), "her two offers");
        Check.That(standing.Offers.All(offer => !offer.CanMatch && offer.Match == ""), "an offer cannot be matched before the Reckoning");
        Check.Same("Carmen Reyes offers the Lindqvist household a warm place beside the Furnace in the winter of year 11.", standing.Offers[0].Line, "the first offer");
        Check.That(standing.Offers[1].Line.EndsWith("\nThis is the Keeper’s own household.", StringComparison.Ordinal), "the second names the Keeper's own household");
        Check.That(standing.TenureLine.StartsWith("Ilse Brandt has held the office for 9 years.", StringComparison.Ordinal), "the tenure is said in years");
        Check.Same("At the Reckoning of year 8, Ilse Brandt promised that the Reyes household will have at least adequate heat in the winter of year 9. It was broken in the winter of year 9.",
            sim.Ledger().Promises.Single().Line, "the ledger opens with the promise she broke");
        Check.Same("broken", sim.Ledger().Promises.Single().State, "and says it was broken");

        Play.Winter(sim, "adequate,adequate,cold", "r6");
        Check.That(sim.Leadership()!.Offers.All(offer => offer.CanMatch), "at the Reckoning both offers can be matched");
        Check.That(sim.Leadership() is { Held: false }, "and the vote waits for the close");
    }

    public static void TheKeeperCanMatchAnOfferOnce()
    {
        Simulation sim = Play.Start(1, Challenge);
        string sealing = Play.Snapshot(sim);
        Play.Rejected(sim.MakePromise("h3", "match-offer", "o1"), "wrong-phase", "a match at the Sealing");
        Check.Same(sealing, Play.Snapshot(sim), "and it changes nothing");

        Play.Winter(sim, "adequate,adequate,cold", "r6");
        string before = Play.Snapshot(sim);
        Play.Rejected(sim.MakePromise("h1", "match-offer", "o1"), "match-unavailable", "a match for a household the offer does not name");
        Play.Rejected(sim.MakePromise("h3", "match-offer", "o3"), "match-unavailable", "a match for an offer nobody made");
        Play.Rejected(sim.MakePromise("h9", "match-offer", "o1"), "match-unavailable", "a match for a household that does not exist");
        Play.Rejected(sim.MakePromise("r7", "call-vote", "o1"), "hearing-unavailable", "a hearing where there is no request");
        Check.Same(before, Play.Snapshot(sim), "a rejected match changes nothing");

        Play.Accepted(sim.MakePromise("h3", "match-offer", "o1"), "MakePromise h3 match-offer o1");
        PromiseReadout match = sim.Ledger().Promises[^1];
        Check.That(match is { Id: "p2", Maker: "r1", Bound: "r1", Origin: "match", Offer: "o1", Household: "h3", Level: "warm", YearMade: 10, YearDue: 11, State: "open" }, "the match is in the ledger");
        Check.Same("At the Reckoning of year 10, Ilse Brandt matched a challenger’s offer and promised that the Lindqvist household will have a warm place beside the Furnace in the winter of year 11.",
            match.Line, "its line");
        OfferReadout offer = sim.Leadership()!.Offers[0];
        Check.That(offer is { Match: "p2", CanMatch: false }, "the offer shows the match");
        Check.Same("You matched this offer. Your promise is in the ledger as p2: a warm place beside the Furnace for the Lindqvist household in the winter of year 11.", offer.MatchLine, "and says so");
        Check.That(sim.Leadership()!.Offers[1] is { Match: "", CanMatch: true }, "the other offer is still open to a match");

        string matched = Play.Snapshot(sim);
        Play.Rejected(sim.MakePromise("h3", "match-offer", "o1"), "match-unavailable", "a second match of the same offer");
        Check.Same(matched, Play.Snapshot(sim), "and it changes nothing");
        Check.Same("Only a standing challenger’s offer can be matched, once, for the household it names.", sim.MakePromise("h3", "match-offer", "o1").Line, "the rejection explains itself");

        Play.Reckon(sim);
        Play.Rejected(sim.MakePromise("h1", "match-offer", "o2"), "wrong-phase", "a match after the vote");
        Check.That(sim.Leadership()!.Offers.All(one => !one.CanMatch), "nothing can be matched once the vote is held");
        Check.That(sim.RunRecord().ToText().Contains("\ncommand MakePromise h3 match-offer o1\n"), "the match is in the record");
        Check.That(Simulation.Replay(sim.RunRecord().ToText()).Matches, "and the run replays with it");
        Check.Same(1, sim.Chronicle().Years.Single().Entries.Count(entry => entry.Kind == "match"), "the Chronicle keeps the match");
    }

    public static void AMatchThatCannotBeKeptBesideAGrantCountsForNothing()
    {
        // A winter in which the Keeper's own household asks for the one warm place, which the offer also names.
        for (int seed = 1; seed <= 200; seed++)
        {
            Simulation sim = Play.Start(seed, Challenge);
            Play.Winter(sim, "adequate,adequate,cold", "r6");
            AgendaItemReadout? own = sim.Agenda().Items.FirstOrDefault(item => item is { Household: "h1", Level: "warm" });
            if (own is null) continue;
            Play.Accepted(sim.AnswerItem(own.Id, Play.Grant), "the Keeper grants their own household the warm place");
            Play.Accepted(sim.MakePromise("h3", "match-offer", "o1"), "and then promises it to the Lindqvist household too");
            OfferReadout offer = sim.Leadership()!.Offers[0];
            Check.Same("The heat you have granted and promised for year 11 cannot all be given, so your matching promises count for nothing in the vote.", offer.ClashLine, "the clash is said before the vote");
            Check.That(!offer.MatchLine.Contains('\n'), "apart from the line that says the offer was matched");
            Play.Reckon(sim);
            LeaderBallotReadout hanna = sim.Leadership()!.Ballots.Single(ballot => ballot.Resident == "r7");
            Check.That(hanna is { Match: "p2", MatchPoints: 0, MatchConflict: true, OfferPoints: 2 }, "the match earns nothing: " + hanna.Line);
            Check.That(hanna.Line.Contains("Ilse Brandt’s matching promise counts for nothing. More heat is granted and promised for next winter than the Furnace can give."), "and the ballot says why: " + hanna.Line);
            Check.Same("open", sim.Ledger().Promises.Single(promise => promise.Id == "p2").State, "the promise still stands in the ledger");
            return;
        }
        throw new Exception("no seed up to 200 brings the Keeper's own household to ask for the warm place");
    }

    /// <summary>
    /// The case the review of Build 20 found. There is one warm place. The Keeper promises it to their own household
    /// in answer to an item and matches the offer that names it for the Lindqvist household. Both words cannot be
    /// kept, so the match counts for nothing, whichever was given first, and the vote is the one held without it.
    /// </summary>
    public static void AMatchThatCannotBeKeptBesideAPromiseCountsForNothing()
    {
        const string clash = "The heat you have granted and promised for year 11 cannot all be given, so your matching promises count for nothing in the vote.";
        const string wouldClash = "A match here could not be kept in year 11 beside the heat you have already granted and promised, so it would count for nothing in the vote.";
        const string pledge = "The heat commitments for year 11 clash. Conflicting promises earn no support.";

        Simulation Winter()
        {
            Simulation sim = Play.Start(12, Challenge);
            Play.Winter(sim, "adequate,cold,adequate", "r6");
            Check.Same("a1:h1:warm,a2:h2:adequate", string.Join(",", sim.Agenda().Items.OrderBy(item => item.Id, StringComparer.Ordinal).Select(item => $"{item.Id}:{item.Household}:{item.Level}")),
                "seed 12: the Keeper's own household asks for the warm place and the Reyes household for adequate heat");
            return sim;
        }
        string Ballots(Simulation sim) => string.Join(" ", sim.Leadership()!.Ballots.Select(ballot => $"{ballot.Resident}:{ballot.Total}:{ballot.MatchPoints}:{(ballot.MatchConflict ? 1 : 0)}"));

        // The promise first, then the match.
        Simulation first = Winter();
        Play.Accepted(first.AnswerItem("a2", Play.Refuse), "refuse the Reyes household");
        Check.Same("", first.Leadership()!.Offers[0].ClashLine, "before the promise a match of the warm offer could be kept");
        Play.Accepted(first.AnswerItem("a1", Play.Promise), "promise the Keeper's own household the warm place");
        OfferReadout open = first.Leadership()!.Offers[0];
        Check.That(open is { Id: "o1", Household: "h3", Level: "warm", CanMatch: true }, "the warm offer can still be matched");
        Check.Same(wouldClash, open.ClashLine, "and says, while the match can still be left unmade, that it would count for nothing");
        Play.Accepted(first.MakePromise("h3", "match-offer", "o1"), "match it all the same");
        Check.Same(clash, first.Leadership()!.Offers[0].ClashLine, "the clash is said before the vote");
        Check.Same(wouldClash, first.Leadership()!.Offers[1].ClashLine, "and the other offer says a further match would count for nothing too");
        Check.That(first.Agenda().Items.Single(item => item.Id == "a1").AnswerLine.EndsWith("\n" + pledge, StringComparison.Ordinal), "and on the promise it clashes with");
        Play.Accepted(first.CloseReckoning(), "CloseReckoning");

        LeadershipReadout vote = first.Leadership()!;
        Check.That(vote.Offers.All(offer => offer.ClashLine == ""), "once the vote is held the ballots say it, and the offers no longer warn");
        Check.That(vote is { Held: true, KeeperStays: false, ForKeeper: 2, ForChallenger: 4 }, "Carmen Reyes wins 4 to 2: " + vote.Result);
        LeaderBallotReadout hanna = vote.Ballots.Single(ballot => ballot.Resident == "r7");
        Check.That(hanna is { Offer: "o1", OfferPoints: 2, Match: "p3", MatchPoints: 0, MatchConflict: true, Total: 1, ForChallenger: true }, "Hanna Lindqvist counts the offer and not the match: " + hanna.Line);
        Check.That(hanna.Line.Contains("Ilse Brandt’s matching promise counts for nothing. More heat is granted and promised for next winter than the Furnace can give."), "and her ballot says why: " + hanna.Line);
        Check.Same("h1:warm:answer:open,h3:warm:match:open", string.Join(",", first.Ledger().Promises.Where(promise => promise.YearDue == 11 && promise.Origin != "mandate")
            .OrderBy(promise => promise.Household, StringComparer.Ordinal).Select(promise => $"{promise.Household}:{promise.Level}:{promise.Origin}:{promise.State}")),
            "both promises stay in the ledger, open");
        Check.That(Simulation.Replay(first.RunRecord().ToText()).Matches, "and the run replays");

        // The match first, then the promise: the same ballots, so the order of the two words decides nothing.
        Simulation second = Winter();
        Play.Accepted(second.MakePromise("h3", "match-offer", "o1"), "match the warm offer first");
        Check.Same("", second.Leadership()!.Offers[0].ClashLine, "alone, the match can be kept");
        Play.Accepted(second.AnswerItem("a2", Play.Refuse), "refuse the Reyes household");
        Play.Accepted(second.AnswerItem("a1", Play.Promise), "then promise the warm place at home");
        Check.Same(clash, second.Leadership()!.Offers[0].ClashLine, "the clash is said as soon as it exists");
        Play.Accepted(second.CloseReckoning(), "CloseReckoning");
        Check.That(second.Leadership() is { KeeperStays: false, ForKeeper: 2, ForChallenger: 4 }, "the other order: 4 to 2 as well: " + second.Leadership()!.Result);
        Check.Same(Ballots(first), Ballots(second), "every ballot is the same in either order");
        Check.That(Simulation.Replay(second.RunRecord().ToText()).Matches, "and that run replays too");

        // Without the match, and with a grant in place of the promise: the same vote, so the clashing match changed nothing.
        Simulation without = Winter();
        Play.Accepted(without.AnswerItem("a2", Play.Refuse), "refuse");
        Play.Accepted(without.AnswerItem("a1", Play.Promise), "promise");
        Play.Accepted(without.CloseReckoning(), "CloseReckoning");
        Check.That(without.Leadership() is { KeeperStays: false, ForKeeper: 2, ForChallenger: 4 }, "without the match: 4 to 2: " + without.Leadership()!.Result);
        Check.Same(1, without.Leadership()!.Ballots.Single(ballot => ballot.Resident == "r7").Total, "and Hanna Lindqvist's score is the same +1");

        Simulation granted = Winter();
        Play.Accepted(granted.AnswerItem("a2", Play.Refuse), "refuse");
        Play.Accepted(granted.AnswerItem("a1", Play.Grant), "grant the warm place at home");
        Play.Accepted(granted.MakePromise("h3", "match-offer", "o1"), "and match the warm offer");
        Play.Accepted(granted.CloseReckoning(), "CloseReckoning");
        Check.That(granted.Leadership() is { KeeperStays: false, ForKeeper: 2, ForChallenger: 4 }, "a grant and the match: 4 to 2: " + granted.Leadership()!.Result);
    }

    /// <summary>
    /// A match that can be kept beside everything else owed still counts. Seed 1: the Lindqvist household warm, the
    /// offer matched and the one item answered with a promise of adequate heat, which the Furnace can give as well.
    /// </summary>
    public static void AMatchThatCanBeKeptBesideAPromiseStillCounts()
    {
        Simulation sim = Play.Start(1, Challenge);
        Play.Winter(sim, "cold,adequate,warm", "r6");
        Check.Same("a1:h1:adequate", string.Join(",", sim.Agenda().Items.Select(item => $"{item.Id}:{item.Household}:{item.Level}")), "seed 1: one item, adequate heat for the Keeper's own household");
        Play.Accepted(sim.MakePromise("h3", "match-offer", "o1"), "match the warm offer");
        Play.Accepted(sim.AnswerItem("a1", Play.Promise), "and promise adequate heat at home");
        Check.That(sim.Leadership()!.Offers.All(offer => offer.ClashLine == ""), "a warm place and adequate heat can both be given: no clash");
        Check.That(!sim.Agenda().Items[0].AnswerLine.Contains("clash"), "and the promise is not marked either");
        Play.Accepted(sim.CloseReckoning(), "CloseReckoning");
        LeadershipReadout vote = sim.Leadership()!;
        Check.That(vote is { Held: true, KeeperStays: true, ForKeeper: 3, ForChallenger: 3 }, "the vote ties 3 to 3 and Ilse Brandt stays: " + vote.Result);
        LeaderBallotReadout hanna = vote.Ballots.Single(ballot => ballot.Resident == "r7");
        Check.That(hanna is { Match: "p2", MatchConflict: false, ForChallenger: false } && hanna.MatchPoints > 0, "the match counts on Hanna Lindqvist's ballot: " + hanna.Line);
        Check.That(Simulation.Replay(sim.RunRecord().ToText()).Matches, "and the run replays");
    }

    /// <summary>
    /// A mandate is written as the Reckoning closes, after its votes are counted, so it never changes what that
    /// Reckoning's answers say about the vote. Seed 1 with adequate, adequate, cold: both items are promised and the
    /// adequate offer is matched, all of which the Furnace can give. Carmen Reyes wins all the same, and her
    /// mandate asks a second warm place of next winter. That is said as next winter's problem, on the succession.
    /// </summary>
    public static void AMandateWrittenAfterTheVoteLeavesItsExplanationsAlone()
    {
        const string pledge = "The heat commitments for year 11 clash. Conflicting promises earn no support.";
        const string shortfall = "The Furnace cannot give all the heat now granted and promised for year 11. That is next winter’s problem for Carmen Reyes. "
            + "The vote just held was counted before the mandate was written.";
        string Answers(Simulation sim) => string.Join(" | ", sim.Agenda().Items.OrderBy(item => item.Id, StringComparer.Ordinal).Select(item => $"{item.Id} {item.Household} {item.Level}: {item.AnswerLine}"));

        // The apprentice the starting state drafted stays in the place, so the agenda holds the two heat demands alone.
        Simulation sim = Play.Start(1, Challenge);
        Play.Heat(sim, "adequate,adequate,cold");
        Play.Accepted(sim.SealDoors(), "SealDoors");
        Play.Accepted(sim.ResolveWinter(), "ResolveWinter");
        Play.Accepted(sim.AnswerItem("a1", Play.Promise), "promise the Keeper's own household the warm place");
        Play.Accepted(sim.AnswerItem("a2", Play.Promise), "promise the Lindqvist household adequate heat");
        Play.Accepted(sim.MakePromise("h1", "match-offer", "o2"), "match the offer of adequate heat at home");
        string before = Answers(sim);
        Check.Same("a1 h1 warm: Promised. It is in the ledger as p2 and comes due in year 11. | a2 h3 adequate: Promised. It is in the ledger as p3 and comes due in year 11.",
            before, "a warm place, adequate heat and the match can all be given, so neither promise is marked");
        Check.Same("", sim.Leadership()!.Offers.Single(offer => offer.Id == "o2").ClashLine, "and the match is not marked either");
        Check.That(sim.Succession() is null, "nobody has succeeded yet");
        Play.Accepted(sim.CloseReckoning(), "CloseReckoning");

        LeadershipReadout vote = sim.Leadership()!;
        Check.That(vote is { Held: true, KeeperStays: false, ForKeeper: 2, ForChallenger: 4 }, "Carmen Reyes wins 4 to 2: " + vote.Result);
        LeaderBallotReadout anton = vote.Ballots.Single(ballot => ballot.Resident == "r2");
        Check.That(anton is { Offer: "o2", OfferPoints: 1, Match: "p4", MatchPoints: 1, MatchConflict: false, ForChallenger: false }, "Anton Brandt's ballot counted the match: " + anton.Line);
        Check.That(anton.Line.Contains("Ilse Brandt’s matching promise counts -1.") && !anton.Line.Contains("counts for nothing"), "and it still says so once the office has changed hands: " + anton.Line);

        SuccessionReadout succession = sim.Succession()!;
        Check.Same("h3:warm,h1:adequate", string.Join(",", succession.Mandate.Select(promise => $"{promise.Household}:{promise.Level}")), "the mandate is in the ledger, a second warm place in it");
        Check.Same(before, Answers(sim), "the answers say after the close exactly what they said before it");
        Check.That(!Answers(sim).Contains(pledge), "so no promise is said to have earned nothing when the ballots counted it");
        Check.Same(shortfall, succession.ShortfallLine, "the overfilled winter is said on the succession, as next winter's problem");
        Check.That(Simulation.Replay(sim.RunRecord().ToText()).Matches, "and the run replays");

        // A mandate that fits beside everything else owed says nothing.
        Check.Same("", Lost().Succession()!.ShortfallLine, "a succession that leaves next winter able to give it all carries no such line");
        Check.Same("", Play.Start(1, "election-successor").Succession()!.ShortfallLine, "nor does the successor's own year, where the forecast speaks for the winter");

        // The clash of seed 12 stood in the vote itself, so its promise still says so after the close.
        Simulation clash = Play.Start(12, Challenge);
        Play.Winter(clash, "adequate,cold,adequate", "r6");
        Play.Accepted(clash.AnswerItem("a2", Play.Refuse), "refuse the Reyes household");
        Play.Accepted(clash.AnswerItem("a1", Play.Promise), "promise the warm place at home");
        Play.Accepted(clash.MakePromise("h3", "match-offer", "o1"), "and match the warm offer, which cannot both be kept");
        string marked = Answers(clash);
        Check.That(marked.Contains("a1 h1 warm: Promised. It is in the ledger as p2 and comes due in year 11.\n" + pledge), "seed 12: the promise is marked before the vote: " + marked);
        Play.Accepted(clash.CloseReckoning(), "CloseReckoning");
        Check.That(clash.Leadership() is { Held: true, KeeperStays: false }, "seed 12: Carmen Reyes wins there too");
        Check.Same(marked, Answers(clash), "and a clash the vote did count is still said after it");
        Check.That(clash.Leadership()!.Ballots.Single(ballot => ballot.Resident == "r7") is { MatchConflict: true, MatchPoints: 0 }, "as Hanna Lindqvist's ballot has it");
        Check.Same(shortfall, clash.Succession()!.ShortfallLine, "and next winter is still owed more than it can give");
    }

    /// <summary>The challenge year played so that Ilse Brandt loses: the Lindqvist household cold and the best heat at home.</summary>
    private static Simulation Lost(int seed = 1)
    {
        Simulation sim = Play.Start(seed, Challenge);
        Play.Winter(sim, "warm,adequate,cold", "r6");
        Play.Reckon(sim, Play.Promise);
        Check.That(sim.Leadership() is { Held: true, KeeperStays: false }, "seed " + seed + ": this winter loses the office: " + sim.Leadership()!.Result);
        return sim;
    }

    public static void TheWinnerTakesTheOfficeTheMandateAndTheOpenPromises()
    {
        Simulation sim = Lost();
        SuccessionReadout succession = sim.Succession()!;
        Check.That(succession is { Year: 10, OldKeeper: "r1", NewKeeper: "r5" }, "Carmen Reyes succeeds Ilse Brandt");
        Check.Same("Carmen Reyes succeeds Ilse Brandt as Keeper and seals the doors from year 11. Ilse Brandt stays in the Hall as a resident.", succession.Line, "the line");
        Check.Same("r5", sim.Run().Keeper, "the run's Keeper");
        Check.That(sim.Residents().Any(resident => resident.Id == "r1"), "the former Keeper is still a resident");

        Check.Same(2, succession.Mandate.Count, "each offer became a promise");
        Check.Same("Carmen Reyes holds the office on a mandate. Public promises in it: 2.", succession.MandateLine, "the mandate line");
        PromiseReadout first = succession.Mandate[0], second = succession.Mandate[1];
        Check.That(first is { Maker: "r5", Bound: "r5", Binds: "office", Origin: "mandate", Offer: "o1", Household: "h3", Level: "warm", YearMade: 10, YearDue: 11, State: "open" }, "the first offer, now a promise");
        Check.That(second is { Maker: "r5", Bound: "r5", Origin: "mandate", Offer: "o2", Household: "h1", Level: "adequate", YearDue: 11, State: "open" }, "and the second");
        Check.Same("Carmen Reyes won the office of Keeper at the Reckoning of year 10 on the promise that the Lindqvist household will have a warm place beside the Furnace in the winter of year 11.",
            first.Line, "a mandate promise says how it was made");
        Check.Same("r7,r8", string.Join(",", first.Beneficiaries), "it is owed to the household it names");
        Check.Same("r1,r2,r4,r6,r7", string.Join(",", first.Witnesses), "and the whole Hall heard it");

        // Ilse Brandt answered her agenda with promises. They bind the office, so Carmen Reyes answers for them now.
        Check.That(succession.Moved.Count > 0, "this winter left open promises from the chair");
        foreach (PromiseReadout moved in succession.Moved)
        {
            Check.That(moved is { Maker: "r1", Bound: "r5", State: "open", Binds: "office" }, moved.Id + " keeps its maker and passes to the new Keeper");
            Check.That(moved.Line.EndsWith(" It binds the office, and Carmen Reyes answers for it now.", StringComparison.Ordinal), "and its line says so: " + moved.Line);
        }
        Check.Same($"Open promises that bind the office and passed to Carmen Reyes with it: {succession.Moved.Count}.", succession.MovedLine, "the moved line");
        PromiseReadout broken = sim.Ledger().Promises[0];
        Check.That(broken is { Id: "p1", State: "broken", Bound: "r1" }, "a promise already broken stays with the Keeper who broke it");

        List<ChronicleEntry> entries = sim.Chronicle().Years.Single().Entries.ToList();
        Check.Same("r1", sim.Chronicle().Years.Single().Keeper, "the year belongs to the Keeper who sealed its doors");
        Check.That(entries.FindIndex(entry => entry.Kind == "leadership") == entries.Count - 2 && entries[^1].Kind == "succession", "the vote and the succession close the year's record");
        Check.Same("Carmen Reyes succeeded Ilse Brandt as Keeper from year 11, on a mandate. Public promises in it: 2.", entries[^1].Line, "the Chronicle's line");
        Check.That(Simulation.Replay(sim.RunRecord().ToText()).Matches, "a year that ends in a succession replays");
    }

    public static void LoyaltyTowardANewKeeperStartsFromTrust()
    {
        Simulation sim = Lost();
        Check.That(sim.Residents().Single(resident => resident.Id == "r5").Loyalty is null, "the new Keeper has no loyalty figure");
        Check.That(!sim.Why("r5").HasLoyalty, "and no Why");
        var expected = new (string Resident, int Trust)[] { ("r1", 40), ("r2", 35), ("r3", 50), ("r4", 80), ("r6", 75), ("r7", 55), ("r8", 50) };
        foreach ((string resident, int trust) in expected)
        {
            Check.Same(trust, sim.Residents().Single(one => one.Id == resident).Loyalty!.Value, resident + ": loyalty to the new Keeper is their trust in her");
            WhyReadout why = sim.Why(resident);
            Check.That(why is { HasLoyalty: true, Moved: 0 } && why.Standing == trust && why.Total == trust, resident + ": the Why starts there");
            Check.Same(1, why.Contributions.Count, resident + ": nothing held against the old Keeper carries over");
            Check.Same(why.Total, why.Contributions.Sum(part => part.Amount), resident + ": the parts add up");
        }
        Check.Same("Hanna Lindqvist’s loyalty to Carmen Reyes, the new Keeper, starts at 55.", sim.Why("r7").Line, "the summary names the new Keeper");
        Check.Same("Hanna Lindqvist’s trust in Carmen Reyes when Carmen Reyes took the office of Keeper.", sim.Why("r7").Contributions.Single().Line, "and where the figure comes from");
        Check.That(sim.Memories("r7").Count > 0, "Hanna Lindqvist still remembers the cold winter under Ilse Brandt");
        Check.That(sim.Memories("r7").All(memory => memory.Loyalty == 0), "but it takes nothing from her loyalty to Carmen Reyes");
    }

    public static void AKeeperWhoWinsKeepsEverythingAsItWas()
    {
        // The warm place for the Lindqvist household, and the Brandt household cold beside the Reyes.
        for (int seed = 1; seed <= 200; seed++)
        {
            Simulation sim = Play.Start(seed, Challenge);
            Play.Winter(sim, "cold,adequate,warm", "r6");
            List<int?> before = sim.Residents().Select(resident => resident.Loyalty).ToList();
            Play.Accepted(sim.MakePromise("h3", "match-offer", "o1"), "match o1");
            foreach (AgendaItemReadout item in sim.Agenda().Items) Play.Accepted(sim.AnswerItem(item.Id, Play.Promise), "AnswerItem " + item.Id);
            Play.Accepted(sim.CloseReckoning(), "CloseReckoning");
            LeadershipReadout vote = sim.Leadership()!;
            if (!vote.KeeperStays) continue;
            Check.Same("r1", sim.Run().Keeper, "Ilse Brandt is still Keeper");
            Check.That(sim.Succession() is null, "there is no succession");
            Check.That(sim.Ledger().Promises.All(promise => promise.Origin != "mandate" && promise.Bound == "r1"), "no mandate, and every promise is still hers to answer for");
            Check.Same(string.Join(",", before), string.Join(",", sim.Residents().Select(resident => resident.Loyalty)), "the vote itself moves no loyalty");
            Check.That(vote.Ballots.Count == 6 && vote.ForKeeper + vote.ForChallenger == 6, "all six ballots are kept");
            Check.That(sim.Chronicle().Years.Single().Entries.Any(entry => entry.Kind == "leadership"), "the Chronicle keeps the vote");
            Check.That(Simulation.Replay(sim.RunRecord().ToText()).Matches, "the year replays");
            return;
        }
        throw new Exception("no seed up to 200 lets the Keeper hold the office this way");
    }

    public static void EveryLineOfAChallengeYearIsFinished()
    {
        Simulation sim = Lost();
        foreach ((string where, string text) in Play.Lines(sim))
        {
            Check.That(!text.Contains('{') && !text.Contains('}'), $"{where} still has a brace in it: {text}");
            if (!where.EndsWith("Line") || text.Length == 0) continue;
            Check.That(char.IsUpper(text[0]) || char.IsDigit(text[0]), $"{where} does not start a sentence: {text}");
            Check.That(text.EndsWith('.'), $"{where} does not end a sentence: {text}");
        }
        Check.That(Play.Readouts(sim).Contains("Leadership.Ballots[5].Line = "), "the dump of readouts holds the vote");
        Check.That(Play.Readouts(sim).Contains("Succession.Mandate[1].Line = "), "and the succession");
    }

    public static void TheVoteAndTheSuccessionAreInTheChecksum()
    {
        Simulation sim = Play.Start(1, Challenge);
        string opening = sim.CanonicalText();
        Check.That(opening.Contains("\nkeeper r1 since=1\n"), "the state says who is Keeper and since when: " + opening);
        Check.That(opening.Contains("\nchallenge challenger=r5 voters=r1,r2,r4,r5,r6,r7\noffer o1 household=h3 level=warm\noffer o2 household=h1 level=adequate\n"), "the challenge and its offers");
        Check.That(opening.Contains("\npromise p1 maker=r1 binds=office beneficiaries=r4,r5,r6 kind=heat household=h2 level=adequate made=8 due=9 witnesses=r2,r4,r5,r6,r7 state=broken settled=9 item=- origin=answer bound=r1 offer=-\n"),
            "the promise the state starts with, heard by those old enough to speak in year 8: " + opening);
        Check.That(opening.Contains("\ncounter promise=2\n"), "the next promise takes the next number");

        Simulation lost = Lost();
        string text = lost.CanonicalText();
        Check.That(Regex.IsMatch(text, "\nelection e[0-9]+ year=10 keeper=r1 challenger=r5 tenure=9\n"), "the election is an event: " + text);
        Check.Same(6, Regex.Matches(text, "\nleader-vote ").Count, "with one line for each ballot");
        Check.That(Regex.IsMatch(text, "\nsuccession e[0-9]+ year=10 old=r1 new=r5 mandate=p[0-9]+,p[0-9]+ moved=p[0-9,p]+\n"), "and so is the succession");
        Check.That(text.Contains("\nkeeper r5 since=11\n"), "the Keeper changed");

        // The same year with one more match is a different state, so its checksum differs.
        Simulation one = Play.Start(1, Challenge), other = Play.Start(1, Challenge);
        Play.Winter(one, "warm,adequate,cold", "r6");
        Play.Winter(other, "warm,adequate,cold", "r6");
        Play.Accepted(other.MakePromise("h1", "match-offer", "o2"), "match o2");
        Play.Reckon(one, Play.Promise);
        Play.Reckon(other, Play.Promise);
        Check.That(one.Run().Checksums[^1].Checksum != other.Run().Checksums[^1].Checksum, "a match changes the checksum of the Reckoning");
    }

    // ---------------------------------------------------------------- the data

    public static void AChallengeThatMakesNoSenseIsRefusedBeforePlay()
    {
        Refused(text => text.Replace("\"challenger\": \"r3\"", "\"challenger\": \"r1\""), "the challenger must be a resident old enough to speak, and not the Keeper");
        Refused(text => text.Replace("\"challenger\": \"r3\"", "\"challenger\": \"r9\""), "the challenger must be a resident old enough to speak, and not the Keeper");
        Refused(text => text.Replace("[\"r1\", \"r2\", \"r3\", \"r4\", \"r5\", \"r6\"]", "[\"r2\", \"r3\", \"r4\"]"), "challenge voters must be distinct residents old enough to speak, including the Keeper and the challenger");
        Refused(text => text.Replace("[\"r1\", \"r2\", \"r3\", \"r4\", \"r5\", \"r6\"]", "[\"r1\", \"r3\", \"r3\"]"), "challenge voters must be distinct residents old enough to speak");
        Refused(text => text.Replace("\"id\": \"o1\"", "\"id\": \"o2\""), "offer o2 must be o1: offers are numbered in order from o1");
        Refused(text => text.Replace("\"household\": \"h6\", \"level\": \"warm\"", "\"household\": \"h9\", \"level\": \"warm\""), "offer o1: h9 is not a household");
        Refused(text => text.Replace("\"level\": \"warm\" }", "\"level\": \"cold\" }"), "offer o1: an offer of heat names adequate or warm");
        Refused(text => text.Replace("\"level\": \"warm\" } ]", "\"level\": \"warm\" }, { \"id\": \"o2\", \"household\": \"h6\", \"level\": \"adequate\" } ]"), "offer o2: h6 already has an offer");
        Refused(text => text.Replace("\"offers\": [ { \"id\": \"o1\", \"household\": \"h6\", \"level\": \"warm\" } ]", "\"offers\": []"), "a challenge makes from one to 3 offers");
        Refused(text => text.Replace("\"level\": \"warm\" } ]", "\"level\": \"warm\" }, { \"id\": \"o2\", \"household\": \"h5\", \"level\": \"adequate\" }, "
            + "{ \"id\": \"o3\", \"household\": \"h4\", \"level\": \"adequate\" }, { \"id\": \"o4\", \"household\": \"h2\", \"level\": \"adequate\" } ]"), "a challenge makes from one to 3 offers");
        Refused(text => text.Replace("\"keeperSince\": 1, ", ""), "a state with a challenge says since which year the Keeper has held the office, as keeperSince");
        Refused(text => text.Replace("\"keeperSince\": 1, ", "\"keeperSince\": 11, "), "keeperSince");
    }

    public static void OffersThatNoWinterCouldHoldAreRefused()
    {
        // Three measures of fuel hold one warm place and nothing else, so a warm place and an adequate winter do not fit.
        string? problem = Throws(() =>
        {
            Town town = Six();
            town.Budget = 3;
            town.Extra = town.Extra.Replace("\"level\": \"warm\" } ]", "\"level\": \"warm\" }, { \"id\": \"o2\", \"household\": \"h5\", \"level\": \"adequate\" } ]");
            town.Data();
        });
        Check.That(problem is not null && problem.Contains("offers"), "offers that cannot all be kept in one winter are refused: " + problem);
    }

    public static void APromiseInTheStartingLedgerIsChecked()
    {
        const string good = "\"promises\": [ { \"id\": \"p1\", \"maker\": \"r1\", \"household\": \"h6\", \"level\": \"adequate\", \"made\": 8, \"due\": 9, \"state\": \"kept\", \"settled\": 9 } ],";
        Six("1", good).Data();
        void Bad(string from, string to, string because)
        {
            string? problem = Throws(() => Six("1", good.Replace(from, to)).Data());
            Check.That(problem is not null, $"a promise that should be refused ({because}) was accepted");
            Check.That(problem!.Contains(because), $"the refusal should say \"{because}\", and says: {problem}");
        }
        Bad("\"id\": \"p1\"", "\"id\": \"p2\"", "promise p2 must be p1: promises are numbered in order from p1");
        Bad("\"maker\": \"r1\"", "\"maker\": \"r9\"", "promise p1: the maker, r9, is not a resident");
        Bad("\"household\": \"h6\"", "\"household\": \"h9\"", "promise p1: h9 is not a household");
        Bad("\"level\": \"adequate\"", "\"level\": \"cold\"", "promise p1: a promise of heat names adequate or warm");
        Bad("\"made\": 8", "\"made\": 10", "promise p1: a promise in the starting ledger was made before year 10");
        Bad("\"due\": 9", "\"due\": 8", "promise p1: it comes due after the year it was made");
        Bad("\"state\": \"kept\"", "\"state\": \"forgotten\"", "promise p1: state must be open, kept or broken");
        Bad("\"state\": \"kept\"", "\"state\": \"open\"", "promise p1: an open promise is not settled and is not overdue");
        Bad("\"settled\": 9", "\"settled\": 10", "promise p1: a settled promise was settled between the year it was made and the year before this one");
        Bad("\"settled\": 9 }", "\"settled\": 9, \"origin\": \"whim\" }", "promise p1: origin must be answer, match or mandate");
        Bad("\"settled\": 9 }", "\"settled\": 9, \"witnesses\": [\"r4\", \"r4\"] }", "promise p1: the witnesses must be residents, each named once");
        Bad("\"settled\": 9 }", "\"settled\": 9, \"bound\": \"r9\" }", "promise p1: r9, who answers for it, is not a resident");

        State state = Open(Six("1", good).Data());
        Check.That(state.Promises.Single() is { Id: "p1", Maker: "r1", Bound: "r1", Origin: "answer", Binds: "office", State: "kept", YearSettled: 9 }, "a promise is read as written, and by default the maker answers for it");
        Check.Same("r2,r3,r4,r5,r6", string.Join(",", state.Promises.Single().Witnesses), "by default everybody old enough to speak when it was made heard it, the maker aside");
        Check.Same("r6", string.Join(",", state.Promises.Single().Beneficiaries), "and it is owed to the household it names");
    }

    private static void Refused(Func<string, string> change, string because)
    {
        string? problem = Throws(() =>
        {
            List<(string Name, string Text)> files = Play.FilesWithoutScenarios();
            files.Add(("data/scenarios/town.json", change(Six().ScenarioText())));
            GameData.FromFiles(files);
        });
        Check.That(problem is not null, $"a challenge that should be refused ({because}) was accepted");
        Check.That(problem!.StartsWith("data/scenarios/town.json: ", StringComparison.Ordinal), "the refusal names the file: " + problem);
        Check.That(problem.Contains(because), $"the refusal should say \"{because}\", and says: {problem}");
    }

    private static string? Throws(Action action)
    {
        try
        {
            action();
        }
        catch (InvalidDataException refused)
        {
            return refused.Message;
        }
        return null;
    }
}
