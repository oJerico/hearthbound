using System.Text.Json;
using InheritTheWinter.Browser;
using InheritTheWinter.Sim;

namespace InheritTheWinter.SimTests;

/// <summary>
/// Judging a promise of heat when it comes due (docs/CONTRACT.md, "Promise"), and the year after the lost election,
/// in which the new Keeper's mandate comes due (docs/DESIGN.md section 7, test C).
/// </summary>
public static class PromiseTests
{
    private const string Successor = "election-successor";

    // ---------------------------------------------------------------- a town for the arithmetic

    /// <summary>
    /// Four households of one adult each in year 10, with heat enough for all. Person1 is the Keeper and Person2
    /// the Furnace engineer. The ledger holds what the test gives it, each promise made in year 9 and due now.
    /// </summary>
    private static State Town(params string[] promises)
    {
        var town = new Town { Year = 10, Budget = 8 };
        for (int at = 0; at < 4; at++) town.Household(40);
        var entries = new List<string>();
        foreach (string one in promises)
        {
            string[] parts = one.Split(':');
            entries.Add($"{{ \"id\": \"p{entries.Count + 1}\", \"maker\": \"r1\", \"origin\": \"{parts[0]}\", \"household\": \"{parts[1]}\", \"level\": \"{parts[2]}\", "
                + "\"made\": 9, \"due\": 10, \"state\": \"open\" }");
        }
        // A mandate needs the succession it was won in: Person1 took the office from Person2 at the Reckoning of year 9.
        string won = promises.Any(one => one.StartsWith("mandate", StringComparison.Ordinal)) ? "\"keeperSince\": 10, \"succession\": { \"year\": 9, \"old\": \"r2\" }, " : "";
        town.Extra = won + "\"promises\": [ " + string.Join(", ", entries) + " ],";
        return new State(town.Data().Scenario("town")!, 1);
    }

    /// <summary>Seals the doors on these levels, h1 first, without a winter, and settles what is due.</summary>
    private static void Seal(State state, params Heat[] levels)
    {
        var kept = new List<SealedHeat>();
        for (int at = 0; at < levels.Length; at++)
        {
            state.Households[at].Draft = levels[at];
            state.Households[at].Fixed = levels[at];
            kept.Add(new SealedHeat(state.Households[at].Id, levels[at]));
        }
        state.Sealings.Add(new SealingFact("e" + state.NextEvent++, state.Year, state.Keeper, state.FurnaceEngineer, kept, "", ""));
        Promises.Settle(state);
    }

    private static string Changes(State state) => string.Join(" ", state.LoyaltyChanges.Select(change =>
        $"{change.Resident}:{change.Kind}:{change.Amount}:{change.Promise}"));

    public static void AKeptPromiseAddsForThoseItWasMadeTo()
    {
        State state = Town("answer:h3:adequate");
        Check.Same("r3", string.Join(",", state.Promises[0].Beneficiaries), "the promise is owed to House3");
        Check.Same("r2,r3,r4", string.Join(",", state.Promises[0].Witnesses), "and the Hall heard it");
        Seal(state, Heat.Adequate, Heat.Adequate, Heat.Warm, Heat.Adequate);
        Check.That(state.Promises[0] is { State: "kept", YearSettled: 10 }, "more heat than promised keeps the promise");
        Check.Same("r3:promise-kept:2:p1", Changes(state), "it adds 2 for the one it was made to, and a witness is not moved");
        Check.That(state.LoyaltyChanges.Single() is { Source: "promise-kept", Event: "e1", Household: "h3", Level: Heat.Warm, OtherLevel: Heat.Adequate, Toward: "r1" },
            "the change cites the Sealing and holds the heat given and the heat promised");
    }

    public static void ABrokenPromiseTakesFromThoseItWasMadeToAndFromItsWitnesses()
    {
        State state = Town("answer:h3:adequate");
        Seal(state, Heat.Adequate, Heat.Adequate, Heat.Cold, Heat.Adequate);
        Check.That(state.Promises[0] is { State: "broken", YearSettled: 10 }, "less heat than promised breaks it");
        Check.Same("r2:promise-broken:-2:p1 r3:promise-broken:-8:p1 r4:promise-broken:-2:p1", Changes(state), "8 from the one it was made to and 2 from each witness");
        Check.Same(42, Bonds.Loyalty(state, state.Resident("r3")!)!.Value, "and their loyalty falls by it");
        Check.That(Leadership.Belief(state, "r3", "r1") is { Broken: 1, Credibility: 25 }, "the one it was made to believes the Keeper's word less");
        Check.That(Leadership.Belief(state, "r4", "r1") is { Broken: 1, Credibility: 25 }, "and so does a witness");
    }

    public static void AMandatePromiseWeighsMoreWhenItIsBroken()
    {
        State state = Town("mandate:h3:warm");
        Seal(state, Heat.Adequate, Heat.Adequate, Heat.Adequate, Heat.Adequate);
        Check.Same("r2:promise-broken:-4:p1 r3:promise-broken:-12:p1 r4:promise-broken:-4:p1", Changes(state), "12 and 4, where any other promise takes 8 and 2");
        State kept = Town("mandate:h3:warm");
        Seal(kept, Heat.Adequate, Heat.Adequate, Heat.Warm, Heat.Adequate);
        Check.Same("r3:promise-kept:2:p1", Changes(kept), "kept, it adds what any kept promise adds");
    }

    public static void AResidentCountsTheHeaviestPromiseOnceEachWay()
    {
        // Two promises to House3 and one to House4. House3 is left cold and House4 gets its heat.
        State state = Town("answer:h3:adequate", "mandate:h3:warm", "answer:h4:adequate");
        List<Promises.Outlook> forecast = Promises.Forecast(state, new[] { Heat.Adequate, Heat.Adequate, Heat.Cold, Heat.Adequate });
        Check.Same("p1:broken: p2:broken:r2=-4,r3=-12,r4=-4 p3:kept:r4=2",
            string.Join(" ", forecast.Select(one => $"{one.Promise}:{one.Outcome}:" + string.Join(",", one.Effects.Select(effect => $"{effect.Resident}={effect.Amount}")))),
            "of two broken promises the heavier is the one that counts, and a kept one counts beside it");
        Seal(state, Heat.Adequate, Heat.Adequate, Heat.Cold, Heat.Adequate);
        Check.Same("broken,broken,kept", string.Join(",", state.Promises.Select(promise => promise.State)), "all three are settled");
        Check.Same("r2:promise-broken:-4:p2 r3:promise-broken:-12:p2 r4:promise-broken:-4:p2 r4:promise-kept:2:p3", Changes(state), "each resident is moved once each way");
        Check.That(Leadership.Belief(state, "r3", "r1") is { Kept: 1, Broken: 2, Credibility: 25 }, "but belief counts every promise the resident saw broken or kept");
        Check.That(Leadership.Belief(state, "r4", "r1") is { Kept: 1, Broken: 2, Credibility: 25 }, "for a witness as for the one it was made to");

        // Two equal breaches: the earlier promise is the one named.
        State equal = Town("answer:h3:adequate", "answer:h3:warm");
        Seal(equal, Heat.Adequate, Heat.Adequate, Heat.Cold, Heat.Adequate);
        Check.Same("r2:promise-broken:-2:p1 r3:promise-broken:-8:p1 r4:promise-broken:-2:p1", Changes(equal), "of two equal ones, the earlier");
    }

    public static void OnlyAPromiseDueThisYearIsSettled()
    {
        State state = Town("answer:h3:adequate");
        state.Promises.Add(state.Promises[0] with { Id = "p2", YearDue = 11 });
        state.Promises.Add(state.Promises[0] with { Id = "p3", Kind = Admissions.Hearing, Household = "", Level = null });
        Check.Same("p1", string.Join(",", Promises.Due(state).Select(promise => promise.Id)), "one promise of heat is due");
        Seal(state, Heat.Adequate, Heat.Adequate, Heat.Adequate, Heat.Adequate);
        Check.Same("kept,open,open", string.Join(",", state.Promises.Select(promise => promise.State)), "a promise for a later winter and a promise of a hearing stay open");
        Check.That(Promises.Due(state).Count == 0, "and nothing is due twice");
    }

    public static void ADraftWithoutEveryLevelLeavesAPromiseUndecided()
    {
        State state = Town("mandate:h3:warm", "answer:h4:adequate");
        List<Promises.Outlook> none = Promises.ForDraft(state);
        Check.That(none.All(one => one is { Outcome: Promises.Undecided, Given: null, Effects.Count: 0 }), "before any heat is set nothing is decided");
        state.Households[3].Draft = Heat.Cold;
        List<Promises.Outlook> some = Promises.ForDraft(state);
        Check.That(some[0] is { Outcome: Promises.Undecided } && some[1] is { Outcome: "broken", Given: Heat.Cold }, "each promise is judged by its own household's level");
        Check.Same(0, state.LoyaltyChanges.Count, "and a forecast records nothing");
        Check.Same("open,open", string.Join(",", state.Promises.Select(promise => promise.State)), "nor settles anything");
    }

    // ---------------------------------------------------------------- the year after the election

    public static void TheSuccessorOpensWithAMandateDueThisWinter()
    {
        Simulation sim = Play.Start(1, Successor);
        Check.Same("r5", sim.Run().Keeper, "Carmen Reyes is Keeper");
        Check.That(sim.Leadership() is null, "nobody stands against her this year");
        SuccessionReadout succession = sim.Succession()!;
        Check.That(succession is { Year: 10, OldKeeper: "r1", NewKeeper: "r5" }, "the starting state says how she came to the office");
        Check.Same("p2,p3", string.Join(",", succession.Mandate.Select(promise => promise.Id)), "and which promises she won it on");
        Check.Same(0, succession.Moved.Count, "no promise passed to her from Ilse Brandt");
        Check.Same("Promises that come due this winter: 2. The Sealing decides each of them.", sim.Ledger().DueLine, "the ledger says two promises come due");
        Check.Same("p2,p3", string.Join(",", sim.Ledger().Due.Select(promise => promise.Id)), "and which");
        Check.Same(40, sim.Residents().Single(resident => resident.Id == "r1").Loyalty!.Value, "Ilse Brandt has a loyalty to the new Keeper");
        Check.That(sim.Residents().Single(resident => resident.Id == "r5").Loyalty is null, "and the new Keeper has none");

        ForecastReadout forecast = sim.Forecast();
        Check.Same("Promises that come due this winter: 2. Give every household a heat level to see which of them this draft keeps. Each resident counts their largest gain and their largest loss once each. Both can apply in the same winter.", forecast.PromisesLine, "the forecast, before any heat is set");
        Check.That(forecast.Promises.All(promise => promise is { Outcome: "undecided", Origin: "mandate", Given: "", Effects.Count: 0 }), "nothing is decided yet");
        Check.Same("The Lindqvist household has no heat level yet.", forecast.Promises[0].Line, "and the line says why");
        Check.Same("It is part of the mandate, so breaking it weighs more. Kept, it adds 2 to the loyalty of each person it was made to. Broken, it takes 12 from each of them and 4 from each "
            + "resident who heard it made, and all of them will believe the Keeper’s word less.", forecast.Promises[0].StakeLine, "what is at stake is said before the choice");
        Check.That(forecast.Promises[0].PromiseLine.StartsWith("Carmen Reyes won the office of Keeper at the Reckoning of year 10 on the promise that the Lindqvist household", StringComparison.Ordinal),
            "with the promise as the ledger has it");

        Check.Same("", Play.Start().Forecast().PromisesLine, "a winter with no promise due says nothing about promises");
        Check.Same(0, Play.Start().Forecast().Promises.Count, "and lists none");
    }

    public static void KeepingTheWholeMandateLeavesTheKeepersOwnHouseholdCold()
    {
        // Every Sealing five measures allow. The mandate is kept whole in exactly one of them.
        string[] levels = { "cold", "adequate", "warm" };
        var keeping = new List<string>();
        int drafts = 0;
        foreach (string first in levels) foreach (string second in levels) foreach (string third in levels)
        {
            Simulation sim = Play.Start(1, Successor);
            if (!sim.SetHeat("h1", first).Accepted || !sim.SetHeat("h2", second).Accepted || !sim.SetHeat("h3", third).Accepted) continue;
            drafts++;
            ForecastReadout forecast = sim.Forecast();
            Check.That(forecast.Promises.All(promise => promise.Outcome is "kept" or "broken"), "a whole draft decides every promise");
            if (forecast.Promises.All(promise => promise.Outcome == "kept")) keeping.Add($"{first},{second},{third}");
        }
        Check.That(drafts > 5, "five measures allow several Sealings");
        Check.Same("adequate,cold,warm", string.Join(" ", keeping), "only one of them keeps both promises, and it leaves the Reyes household cold");
    }

    public static void TheForecastSaysWhatTheDraftDoesToEachPromise()
    {
        Simulation sim = Play.Start(1, Successor);
        Play.Heat(sim, "cold,adequate,warm");
        ForecastReadout forecast = sim.Forecast();
        Check.Same("Promises that come due this winter: 2. This draft keeps 1 and breaks 1. Each resident counts their largest gain and their largest loss once each. Both can apply in the same winter.", forecast.PromisesLine, "the summary");
        PromiseForecast lindqvist = forecast.Promises[0], brandt = forecast.Promises[1];
        Check.That(lindqvist is { Promise: "p2", Household: "h3", Level: "warm", Given: "warm", Outcome: "kept" }, "the warm place is kept");
        Check.Same("This draft keeps it: the Lindqvist household is set to warm.", lindqvist.Line, "its line");
        Check.Same("r7:2,r8:2", string.Join(",", lindqvist.Effects.Select(effect => $"{effect.Resident}:{effect.Amount}")), "it adds 2 for each Lindqvist");
        Check.That(brandt is { Promise: "p3", Household: "h1", Level: "adequate", Given: "cold", Outcome: "broken" }, "the Brandt household's heat is not");
        Check.Same("This draft breaks it: the Brandt household is set to cold.", brandt.Line, "its line");
        Check.Same("r1:-12,r2:-12,r3:-12,r4:-4,r6:-4,r7:-4", string.Join(",", brandt.Effects.Select(effect => $"{effect.Resident}:{effect.Amount}")),
            "it takes 12 from each Brandt and 4 from everyone else who heard it, the Keeper aside");

        ComplianceReadout ilse = forecast.Compliance.Single(one => one.Resident == "r1");
        Check.That(ilse is { Loyalty: 40, Outlook: 17, Reason: "promise-broken", Answer: "grudgingly" }, "the broken promise is what weighs most with Ilse Brandt: " + ilse.ReasonLine);
        Check.Same("This draft breaks the promise that the Brandt household will have at least adequate heat. Loyalty would stand at 17.", ilse.ReasonLine, "and her reason says so");
        ComplianceReadout hanna = forecast.Compliance.Single(one => one.Resident == "r7");
        Check.That(hanna is { Loyalty: 55, Outlook: 60, Reason: "loyal" }, "Hanna Lindqvist gains from her own promise and loses as a witness to the other");
    }

    /// <summary>
    /// The sentence the forecast says once, held to the two cases it has to cover. A gain on one card and a loss on
    /// another both reach the same resident. Two losses do not: only the larger is counted, on one card.
    /// </summary>
    public static void AGainAndALossBothApplyAndTwoLossesCountOnce()
    {
        const string once = " Each resident counts their largest gain and their largest loss once each. Both can apply in the same winter.";
        string OnTheCards(ForecastReadout forecast, string resident) =>
            string.Join(",", forecast.Promises.SelectMany(promise => promise.Effects).Where(effect => effect.Resident == resident).Select(effect => effect.Amount));
        int FromPromises(Simulation sim, string resident) =>
            sim.Why(resident).Contributions.Where(part => part.Year == 11 && part.Source is "promise-kept" or "promise-broken").Sum(part => part.Amount);
        (ForecastReadout Forecast, Simulation After) Sealed(string levels)
        {
            Simulation sim = Play.Start(1, Successor);
            Play.Heat(sim, levels);
            ForecastReadout forecast = sim.Forecast();
            Check.That(forecast.PromisesLine.EndsWith(once, StringComparison.Ordinal), levels + ": the summary ends with the sentence: " + forecast.PromisesLine);
            Play.Accepted(sim.AssignApprentice("r6"), "AssignApprentice");
            Play.Accepted(sim.SealDoors(), "SealDoors");
            Play.Accepted(sim.ResolveWinter(), "ResolveWinter");
            return (forecast, sim);
        }

        // One kept and one broken. Hanna Lindqvist gains 2 from the promise kept to her and loses 4 as a witness to the other.
        (ForecastReadout mixed, Simulation afterMixed) = Sealed("cold,adequate,warm");
        Check.Same("kept,broken", string.Join(",", mixed.Promises.Select(promise => promise.Outcome)), "the first draft keeps one promise and breaks one");
        Check.Same("2,-4", OnTheCards(mixed, "r7"), "Hanna Lindqvist is on both cards, with a gain and a loss");
        Check.Same(-2, FromPromises(afterMixed, "r7"), "and the winter applies both: 2 gained and 4 lost");

        // Both broken. Each resident is on one card only, with their larger loss, and loses that much and no more.
        (ForecastReadout both, Simulation afterBoth) = Sealed("cold,warm,adequate");
        Check.Same("broken,broken", string.Join(",", both.Promises.Select(promise => promise.Outcome)), "the second draft breaks both");
        foreach ((string resident, int loss) in new[] { ("r4", -4), ("r6", -4), ("r7", -12), ("r1", -12) })
        {
            Check.Same(Digits.Of(loss), OnTheCards(both, resident), resident + " is on one card only");
            Check.Same(loss, FromPromises(afterBoth, resident), resident + " loses that once, not once for each broken promise");
        }
    }

    public static void TheOutlookIsTheLoyaltyTheWinterLeavesBeforeItsHarms()
    {
        string[] levels = { "cold", "adequate", "warm" };
        int compared = 0;
        foreach (string first in levels) foreach (string second in levels) foreach (string third in levels)
        {
            Simulation sim = Play.Start(3, Successor);
            if (!sim.SetHeat("h1", first).Accepted || !sim.SetHeat("h2", second).Accepted || !sim.SetHeat("h3", third).Accepted) continue;
            ForecastReadout forecast = sim.Forecast();
            Play.Accepted(sim.SealDoors(), "SealDoors");
            Check.Same("open,open", string.Join(",", sim.Ledger().Due.Select(promise => promise.State)), "sealing the doors alone settles nothing");
            Play.Accepted(sim.ResolveWinter(), "ResolveWinter");
            foreach (ComplianceReadout one in forecast.Compliance)
            {
                int sum = sim.Why(one.Resident).Contributions.Where(part => part.Source is not ("memory" or "limit")).Sum(part => part.Amount);
                Check.Same(one.Outlook, Math.Clamp(sum, 0, 100), $"{first},{second},{third}: {one.Resident}'s outlook is where the Sealing left them");
                compared++;
            }
            foreach (PromiseForecast promise in forecast.Promises)
            {
                Check.Same(promise.Outcome, sim.Ledger().Promises.Single(one => one.Id == promise.Promise).State, promise.Promise + " was settled as the forecast said");
                foreach (PromiseEffect effect in promise.Effects)
                {
                    Check.That(sim.Why(effect.Resident).Contributions.Any(part => part.Source == "promise-" + promise.Outcome && part.Amount == effect.Amount),
                        $"{first},{second},{third}: {effect.Resident} was moved by {promise.Promise} as the forecast said");
                }
            }
        }
        Check.That(compared > 20, "several Sealings were compared");
    }

    public static void ABrokenMandateIsJudgedAndRemembered()
    {
        Simulation sim = Play.Start(1, Successor);
        Play.Winter(sim, "cold,adequate,warm", "r6");
        LedgerReadout ledger = sim.Ledger();
        Check.Same("Promises that came due this year: 2. Kept: 1. Broken: 1.", ledger.DueLine, "the ledger sums up what came due");
        PromiseReadout kept = ledger.Promises.Single(promise => promise.Id == "p2"), broken = ledger.Promises.Single(promise => promise.Id == "p3");
        Check.That(kept is { State: "kept", YearSettled: 11 } && broken is { State: "broken", YearSettled: 11 }, "each is settled in year 11");
        Check.That(kept.Line.EndsWith(" It was kept in the winter of year 11.", StringComparison.Ordinal), "the kept promise says so: " + kept.Line);
        Check.That(broken.Line.EndsWith(" It was broken in the winter of year 11.", StringComparison.Ordinal), "and the broken one: " + broken.Line);
        Check.Same("broken", sim.Ledger().Promises[0].State, "the promise Ilse Brandt broke is still in the ledger");

        ContributionReadout part = sim.Why("r1").Contributions.Single(one => one.Source == "promise-broken");
        Check.That(part is { Amount: -12, SourceName: "Promise broken", Year: 11 }, "Ilse Brandt holds the breach against the new Keeper");
        Check.Same("In year 11 Carmen Reyes broke a promise of the mandate: the Brandt household was to have at least adequate heat, and it went cold.", part.Line, "her Why says what was promised and what was given");
        ContributionReadout gain = sim.Why("r7").Contributions.Single(one => one.Source == "promise-kept");
        Check.That(gain is { Amount: 2, SourceName: "Promise kept" }, "Hanna Lindqvist counts the promise kept to her");
        Check.Same("In year 11 Carmen Reyes kept a promise of the mandate: the Lindqvist household was to have a warm place beside the Furnace, and it was kept warm.", gain.Line, "and her Why says so");
        Check.Same(-4, sim.Why("r7").Contributions.Single(one => one.Source == "promise-broken").Amount, "and, as a witness, the one broken to the Brandt household");
        foreach (ResidentReadout resident in sim.Residents().Where(one => one.Loyalty is not null))
        {
            WhyReadout why = sim.Why(resident.Id);
            Check.Same(why.Total, why.Contributions.Sum(one => one.Amount), resident.Id + ": the parts still add up");
        }

        string text = sim.CanonicalText();
        Check.That(text.Contains("\nforesees p2 outcome=kept given=warm effects=r7:2,r8:2\nforesees p3 outcome=broken given=cold effects=r1:-12,r2:-12,r3:-12,r4:-4,r6:-4,r7:-4\n"),
            "the stored forecast keeps what it said about the promises: " + text);
        Check.That(text.Contains("\nloyalty-change resident=r1 source=promise-broken kind=promise-broken event=e1 year=11 amount=-12 household=h1 level=cold other=- other-level=adequate item=- toward=r5 promise=p3\n"),
            "and the change names its promise");
        Check.That(text.Contains(" state=broken settled=11 item=- origin=mandate bound=r5 offer=-\n"), "the promise is settled in the state");

        Play.Reckon(sim, Play.Promise);
        List<ChronicleEntry> entries = sim.Chronicle().Years.Single().Entries.ToList();
        Check.Same("r5", sim.Chronicle().Years.Single().Keeper, "the year is Carmen Reyes's");
        Check.Same("Carmen Reyes kept a promise of the mandate: the Lindqvist household had a warm place beside the Furnace this winter.",
            entries.Single(entry => entry.Kind == "promise-kept").Line, "the Chronicle keeps the promise kept");
        Check.Same("Carmen Reyes broke a promise of the mandate: the Brandt household was to have at least adequate heat this winter.",
            entries.Single(entry => entry.Kind == "promise-broken").Line, "and the promise broken");
        Check.Same("r5,r1,r2,r3", string.Join(",", entries.Single(entry => entry.Kind == "promise-broken").People), "with the people it was broken to");
        Check.That(entries.FindIndex(entry => entry.Kind == "promise-kept") > entries.FindIndex(entry => entry.Kind == "apprentice")
            && entries.FindIndex(entry => entry.Kind == "promise-broken") < entries.FindIndex(entry => entry.Kind is "harm" or "quiet-winter"), "the judgement stands with the Sealing, before the winter's harms");
        Check.That(Simulation.Replay(sim.RunRecord().ToText()).Matches, "the year replays");
        foreach ((string where, string line) in Play.Lines(sim))
        {
            Check.That(!line.Contains('{') && !line.Contains('}'), $"{where} still has a brace in it: {line}");
            if (where.EndsWith("Line") && line.Length > 0) Check.That(line.EndsWith('.'), $"{where} does not end a sentence: {line}");
        }
    }

    public static void TheMandateChangesWhatTheSameSealingCosts()
    {
        // The same heat in the same Hall, once under Ilse Brandt with nothing due and once under Carmen Reyes with her mandate.
        Simulation before = Play.Start(1, "election-challenge"), after = Play.Start(1, Successor);
        Play.Heat(before, "cold,adequate,warm");
        Play.Heat(after, "cold,adequate,warm");
        Check.Same(0, before.Forecast().Promises.Count, "under the old Keeper this Sealing breaks no promise");
        Check.Same(1, after.Forecast().Promises.Count(promise => promise.Outcome == "broken"), "under the successor it breaks one");
        ComplianceReadout old = before.Forecast().Compliance.Single(one => one.Resident == "r2"), now = after.Forecast().Compliance.Single(one => one.Resident == "r2");
        Check.That(old.Reason != "promise-broken" && now.Reason == "promise-broken", "the broken promise is what weighs most with Anton Brandt now, and it was not there before");
        Check.That(now.Loyalty - now.Outlook >= old.Loyalty - old.Outlook + 12, "so the same heat costs him at least 12 more loyalty than it did");
    }

    public static void ThePageIsSentTheForecastOfPromises()
    {
        var bridge = new Bridge();
        using (JsonDocument start = JsonDocument.Parse(bridge.StartRun(Successor, 1))) Check.That(start.RootElement.GetProperty("accepted").GetBoolean(), "StartRun");
        Simulation sim = Play.Start(1, Successor);
        foreach ((string household, string level) in new[] { ("h1", "cold"), ("h2", "adequate"), ("h3", "warm") })
        {
            bridge.SetHeat(household, level);
            Play.Accepted(sim.SetHeat(household, level), "SetHeat");
        }
        ForecastReadout expected = sim.Forecast();
        using JsonDocument forecast = JsonDocument.Parse(bridge.Forecast());
        Check.Same(expected.PromisesLine, forecast.RootElement.GetProperty("promisesLine").GetString(), "the summary line");
        Check.Same(string.Join("|", expected.Promises.Select(one => $"{one.Promise},{one.Origin},{one.Household},{one.Level},{one.Given},{one.Outcome},{one.PromiseLine},{one.Line},{one.StakeLine},"
                + string.Join(";", one.Effects.Select(effect => $"{effect.Resident}:{effect.Amount}")))),
            string.Join("|", forecast.RootElement.GetProperty("promises").EnumerateArray().Select(one =>
                $"{one.GetProperty("promise").GetString()},{one.GetProperty("origin").GetString()},{one.GetProperty("household").GetString()},{one.GetProperty("level").GetString()},"
                + $"{one.GetProperty("given").GetString()},{one.GetProperty("outcome").GetString()},{one.GetProperty("promiseLine").GetString()},{one.GetProperty("line").GetString()},"
                + $"{one.GetProperty("stakeLine").GetString()},"
                + string.Join(";", one.GetProperty("effects").EnumerateArray().Select(effect => $"{effect.GetProperty("resident").GetString()}:{effect.GetProperty("amount").GetInt32()}")))),
            "every promise in the forecast");
        Check.That(expected.Promises.Count == 2 && expected.Promises.Any(one => one.Effects.Count > 3), "the forecast compared here has promises and effects to compare");
    }
}
