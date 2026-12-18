using InheritTheWinter.Sim;

namespace InheritTheWinter.SimTests;

/// <summary>StartRun and the three Sealing commands: SetHeat, AssignApprentice and SealDoors (docs/CONTRACT.md).</summary>
public static class SealingTests
{
    public static void ScenariosListsTheStartingStates()
    {
        IReadOnlyList<ScenarioReadout> scenarios = new Simulation().Scenarios();
        ScenarioReadout bad = scenarios.Single(one => one.Id == Play.BadWinter);
        Check.Same("The bad winter", bad.Title, "the title");
        Check.Same(9, bad.Year, "the starting year");
        Check.That(bad.Intro.Length > 0, "the opening line");
    }

    public static void StartRunOpensTheScenarioAtTheSealing()
    {
        var sim = new Simulation();
        Check.That(!sim.Run().Started, "nothing has started yet");
        Check.Same("before-run", sim.Run().Phase, "the phase before a run");
        Check.Same(0, sim.Residents().Count, "no residents before a run");

        Play.Accepted(sim.StartRun(Play.BadWinter, 7), "StartRun");
        RunReadout run = sim.Run();
        Check.That(run.Started, "the run has started");
        Check.Same(Play.BadWinter, run.Scenario, "the scenario");
        Check.Same(7, run.Seed, "the seed");
        Check.Same(9, run.Year, "the scenario's own starting year");
        Check.Same("sealing", run.Phase, "the phase");
        Check.Same("The Sealing", run.PhaseName, "the phase's name");
        Check.Same("r1", run.Keeper, "the Keeper");
        Check.Same(0, run.Checksums.Count, "no phase has finished");
        Check.That(!run.Complete, "the scenario is not complete");
        Check.Same(8, sim.Residents().Count, "eight residents");
        Check.Same(3, sim.Households().Count, "three households");
        Check.That(sim.Households().All(household => household.Level == ""), "no heat level is drafted at the start");
        Check.That(sim.Households().All(household => household.LastWinter == "adequate"), "last winter every household was adequate");
    }

    public static void StartRunRejectsAnUnknownScenario()
    {
        var sim = new Simulation();
        Play.Rejected(sim.StartRun("no-such-place", 1), "unknown-scenario", "StartRun with an unknown scenario");
        Check.That(!sim.Run().Started, "a rejected StartRun starts nothing");
        Play.Accepted(sim.StartRun(Play.BadWinter, 1), "StartRun after the rejection");
    }

    public static void StartRunTwiceIsRejected()
    {
        Simulation sim = Play.Start();
        Play.Rejected(sim.StartRun(Play.BadWinter, 2), "run-already-started", "a second StartRun");
        Check.Same(1, sim.Run().Seed, "the first run's seed stays");
    }

    public static void CommandsBeforeARunAreRejected()
    {
        var sim = new Simulation();
        Play.Rejected(sim.SetHeat("h1", "cold"), "no-run", "SetHeat before a run");
        Play.Rejected(sim.AssignApprentice("r6"), "no-run", "AssignApprentice before a run");
        Play.Rejected(sim.SealDoors(), "no-run", "SealDoors before a run");
        Play.Rejected(sim.ResolveWinter(), "no-run", "ResolveWinter before a run");
    }

    public static void SetHeatDraftsALevelAndSpendsTheBudget()
    {
        Simulation sim = Play.Start();
        SettlementReadout before = sim.Settlement();
        Check.Same(5, before.HeatBudget, "the heat budget");
        Check.Same(0, before.HeatUsed, "nothing is drafted yet");
        Check.Same("cold:0,adequate:2,warm:3", string.Join(",", before.Levels.Select(level => $"{level.Level}:{level.Cost}")), "the cost of each level");
        Check.Same(1, before.WarmPlaces, "one warm place");

        Play.Accepted(sim.SetHeat("h1", "warm"), "SetHeat h1 warm");
        Play.Accepted(sim.SetHeat("h2", "adequate"), "SetHeat h2 adequate");
        SettlementReadout after = sim.Settlement();
        Check.Same(5, after.HeatUsed, "warm and adequate cost five");
        Check.Same(0, after.HeatLeft, "nothing is left");
        Check.Same(1, after.WarmPlacesUsed, "the warm place is taken");
        Check.That(!after.Fixed, "a draft is not fixed");
        Check.Same("h1:warm,h2:adequate,h3:", string.Join(",", after.Allocation.Select(one => $"{one.Household}:{one.Level}")), "the drafted allocation");
        Check.Same("warm", sim.Households()[0].Level, "the household readout shows the draft");
    }

    public static void SetHeatRejectsWhatTheBudgetCannotPay()
    {
        Simulation sim = Play.Start();
        Play.Heat(sim, "warm,adequate");
        Play.Rejected(sim.SetHeat("h3", "adequate"), "budget-exceeded", "a third household at adequate, with nothing left");
        Play.Rejected(sim.SetHeat("h2", "warm"), "budget-exceeded", "raising adequate to warm, with nothing left");
        Play.Accepted(sim.SetHeat("h3", "cold"), "cold costs nothing");
    }

    public static void SetHeatRejectsMoreWarmHouseholdsThanWarmPlaces()
    {
        var town = new Town { Budget = 9, WarmPlaces = 1 };
        town.Household(40, 30);
        town.Household(30);
        town.Household(30);
        Simulation sim = town.Start(1);
        Play.Accepted(sim.SetHeat("h1", "warm"), "the first warm household");
        Play.Rejected(sim.SetHeat("h2", "warm"), "no-warm-place", "a second warm household with one warm place");
        Check.Same("", sim.Households()[1].Level, "the rejected household is still not set");
    }

    public static void SetHeatReleasesTheHouseholdsOwnDraftFirst()
    {
        // The budget is full and the one warm place is taken, both by the household being changed.
        Simulation sim = Play.Start();
        Play.Heat(sim, "warm,adequate,cold");
        Play.Accepted(sim.SetHeat("h1", "adequate"), "warm down to adequate");
        Play.Accepted(sim.SetHeat("h1", "warm"), "back up to warm: its own two measures are released first");
        Play.Accepted(sim.SetHeat("h1", "warm"), "warm again: it holds the warm place itself");
        Play.Accepted(sim.SetHeat("h1", "cold"), "down to cold");
        Play.Accepted(sim.SetHeat("h3", "warm"), "the warm place is free for another household");
        Check.Same(5, sim.Settlement().HeatUsed, "warm and adequate");
    }

    public static void SetHeatToTheLevelAlreadySetIsAcceptedAndChangesNoState()
    {
        Simulation sim = Play.Start();
        Play.Heat(sim, "warm,adequate,cold");
        string before = sim.CanonicalText();
        int logged = sim.RunRecord().Commands.Count;
        Play.Accepted(sim.SetHeat("h2", "adequate"), "the level it already has");
        Check.Same(before, sim.CanonicalText(), "the state");
        Check.Same(logged + 1, sim.RunRecord().Commands.Count, "it is recorded, like every accepted command");
    }

    public static void SetHeatRejectsUnknownHouseholdsAndLevels()
    {
        Simulation sim = Play.Start();
        Play.Rejected(sim.SetHeat("h9", "cold"), "unknown-household", "a household that does not exist");
        Play.Rejected(sim.SetHeat("r1", "cold"), "unknown-household", "a resident's ID in place of a household's");
        Play.Rejected(sim.SetHeat("h1", "hot"), "unknown-level", "a level that does not exist");
        Play.Rejected(sim.SetHeat("h1", "Warm"), "unknown-level", "a level with a capital letter");
        Play.Rejected(sim.SetHeat("h1", ""), "unknown-level", "an empty level");
    }

    public static void AssignApprenticeDraftsWhoTrainsAtTheFurnace()
    {
        Simulation sim = Play.Start();
        SettlementReadout start = sim.Settlement();
        Check.Same("r4", start.FurnaceEngineer, "the Furnace engineer");
        Check.Same("", start.Apprentice, "the place starts empty");
        Check.Same("r2,r5,r6,r7", string.Join(",", start.ApprenticeCandidates), "who can hold the place");

        Play.Accepted(sim.AssignApprentice("r6"), "AssignApprentice r6");
        Check.Same("r6", sim.Settlement().Apprentice, "the drafted apprentice");
        Check.Same("", sim.Residents()[5].Post, "a drafted apprentice does not hold the place until the doors are sealed");
        Play.Accepted(sim.AssignApprentice("r7"), "a different apprentice");
        Check.Same("r7", sim.Settlement().Apprentice, "the draft follows the last choice");
        Play.Accepted(sim.AssignApprentice("none"), "AssignApprentice none");
        Check.Same("", sim.Settlement().Apprentice, "the place is empty again");
        Play.Accepted(sim.AssignApprentice(null), "null also means nobody");
        Play.Accepted(sim.AssignApprentice(""), "the empty string also means nobody");
        Check.Same("AssignApprentice none", string.Join(" ", new[] { sim.RunRecord().Commands[^1].Name }.Concat(sim.RunRecord().Commands[^1].Arguments)), "nobody is recorded as none");
    }

    public static void AssignApprenticeRejectsThoseWhoCannotHoldThePlace()
    {
        Simulation sim = Play.Start();
        Play.Accepted(sim.AssignApprentice("r6"), "AssignApprentice r6");
        Play.Rejected(sim.AssignApprentice("r1"), "cannot-hold-place", "the Keeper");
        Play.Rejected(sim.AssignApprentice("r4"), "cannot-hold-place", "the Furnace engineer");
        Play.Rejected(sim.AssignApprentice("r3"), "cannot-hold-place", "a child of 11");
        Play.Rejected(sim.AssignApprentice("r8"), "cannot-hold-place", "a child of 3");
        Play.Rejected(sim.AssignApprentice("r99"), "unknown-resident", "a resident who does not exist");
        Check.Same("r6", sim.Settlement().Apprentice, "the earlier draft stands after every rejection");
    }

    public static void TheApprenticeMustBeFourteen()
    {
        var town = new Town();
        town.Household(40, 30);
        string[] young = town.Household(13, 14);
        Simulation sim = town.Start(1);
        Play.Rejected(sim.AssignApprentice(young[0]), "cannot-hold-place", "thirteen is too young");
        Play.Accepted(sim.AssignApprentice(young[1]), "fourteen is old enough");
        Check.Same(young[1], string.Join(",", sim.Settlement().ApprenticeCandidates), "only the fourteen-year-old is a candidate");
    }

    public static void SealDoorsNeedsAHeatLevelForEveryHousehold()
    {
        Simulation sim = Play.Start();
        CommandResult none = sim.SealDoors();
        Play.Rejected(none, "household-without-heat", "SealDoors with nothing set");
        Check.Same("No heat level is set for the Brandt household, the Reyes household and the Lindqvist household.", none.Line, "the line names every household");
        Play.Heat(sim, "warm,adequate");
        CommandResult one = sim.SealDoors();
        Play.Rejected(one, "household-without-heat", "SealDoors with one household not set");
        Check.Same("No heat level is set for the Lindqvist household.", one.Line, "the line names the one household");
        Check.Same("sealing", sim.Run().Phase, "the Sealing is still open");
        Play.Accepted(sim.SetHeat("h3", "cold"), "SetHeat h3 cold");
        Play.Accepted(sim.SealDoors(), "SealDoors");
    }

    public static void SealDoorsFixesTheAllocationAndMovesToWinter()
    {
        Simulation sim = Play.Start();
        Play.Heat(sim, "warm,cold,adequate");
        Play.Accepted(sim.AssignApprentice("r6"), "AssignApprentice r6");
        ForecastReadout draft = sim.Forecast();
        Check.That(!draft.Stored && draft.Complete, "the draft forecast is complete and not yet stored");
        Play.Accepted(sim.SealDoors(), "SealDoors");

        RunReadout run = sim.Run();
        Check.Same("winter", run.Phase, "the phase");
        Check.Same("9 sealing", string.Join(",", run.Checksums.Select(one => $"{one.Year} {one.Phase}")), "the Sealing has its checksum");
        Check.Same(16, run.Checksums[0].Checksum.Length, "a checksum is sixteen characters");
        SettlementReadout settlement = sim.Settlement();
        Check.That(settlement.Fixed, "the allocation is fixed");
        Check.Same("h1:warm,h2:cold,h3:adequate", string.Join(",", settlement.Allocation.Select(one => $"{one.Household}:{one.Level}")), "the fixed allocation");
        Check.Same("r6", settlement.Apprentice, "the apprentice");
        Check.Same("apprentice", sim.Residents()[5].Post, "the apprentice now holds the place");

        ForecastReadout stored = sim.Forecast();
        Check.That(stored.Stored, "the forecast is the stored copy");
        Check.Same(Describe(draft), Describe(stored), "the stored copy says what the draft said");

        Play.Rejected(sim.SetHeat("h1", "cold"), "wrong-phase", "SetHeat after the doors are sealed");
        Play.Rejected(sim.AssignApprentice("none"), "wrong-phase", "AssignApprentice after the doors are sealed");
        Play.Rejected(sim.SealDoors(), "wrong-phase", "SealDoors twice");
        Check.Same(Describe(stored), Describe(sim.Forecast()), "the stored copy does not change");
    }

    public static void AnApprenticeCarriedInFromTheStartingStateIsAlreadyDrafted()
    {
        var town = new Town();
        town.Household(40, 30);
        string[] others = town.Household(20, 22);
        town.Apprentice = others[0];
        Simulation sim = town.Start(1);
        Check.Same(others[0], sim.Settlement().Apprentice, "the carried apprentice is the draft");
        Check.Same("apprentice", sim.Residents()[2].Post, "and holds the place");
        // Until every household has heat the apprentice's answer is not known, and the forecast says so.
        Check.Same("no-apprentice", string.Join(",", sim.Forecast().Warnings.Select(warning => warning.Kind)), "before the heat is set, one warning");
        Check.That(sim.Forecast().Warnings[0].Line.StartsWith("Whether ", StringComparison.Ordinal), "which waits for the apprentice's answer");
        Play.Heat(sim, "adequate,adequate");
        Check.Same("gladly", sim.Forecast().Compliance.Single(one => one.Resident == others[0]).Answer, "the carried apprentice stays on");
        Check.That(sim.Forecast().Warnings.Count == 0, "so the forecast has no warning about an empty place");
    }

    private static string Describe(ForecastReadout forecast) =>
        string.Join(" | ", forecast.Households.Select(one =>
            $"{one.Household} {one.Level} {one.Outcome} {one.HighestRisk} {one.Line} "
            + string.Join(";", one.Members.Select(member => $"{member.Resident}={member.Risk}"))
            + " " + string.Join(";", one.Warnings.Select(warning => warning.Line))))
        + " || " + forecast.ShortageLine + " || " + string.Join(";", forecast.Warnings.Select(warning => warning.Line));
}
