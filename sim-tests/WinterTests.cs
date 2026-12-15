using InheritTheWinter.Sim;

namespace InheritTheWinter.SimTests;

/// <summary>ResolveWinter and the harm record: causes, decision links, avoidability and warnings (docs/CONTRACT.md, "Harm").</summary>
public static class WinterTests
{
    public static void ResolveWinterMovesToTheReckoning()
    {
        Simulation sim = Play.Start();
        Check.That(!sim.WinterReport().Resolved, "no report before the winter");
        Play.Rejected(sim.ResolveWinter(), "wrong-phase", "ResolveWinter during the Sealing");
        Play.Heat(sim, "warm,cold,adequate");
        Play.Accepted(sim.SealDoors(), "SealDoors");
        Check.That(!sim.WinterReport().Resolved, "no report until the winter is run");
        Play.Accepted(sim.ResolveWinter(), "ResolveWinter");

        RunReadout run = sim.Run();
        Check.Same("reckoning", run.Phase, "the phase");
        Check.Same("9 sealing,9 winter", string.Join(",", run.Checksums.Select(one => $"{one.Year} {one.Phase}")), "a checksum after each finished phase");
        Check.That(run.Checksums[0].Checksum != run.Checksums[1].Checksum, "the two checksums differ");
        WinterReportReadout report = sim.WinterReport();
        Check.That(report.Resolved, "the report is there");
        Check.Same(9, report.Year, "the report's year");
        Check.Same(8, report.Harms.Count + report.Unharmed.Count, "every resident is either harmed or unharmed");
        Play.Rejected(sim.ResolveWinter(), "wrong-phase", "ResolveWinter twice");
        Play.Rejected(sim.SetHeat("h1", "cold"), "wrong-phase", "SetHeat at the Reckoning");
    }

    /// <summary>Over many winters: harm exactly when the draw is at or below the risk, with the record holding both numbers.</summary>
    public static void HarmComesExactlyWhenTheDrawIsAtOrBelowTheRisk()
    {
        string[] plans = { "warm,cold,adequate", "adequate,warm,cold", "cold,adequate,warm", "cold,cold,cold", "adequate,adequate,cold" };
        int harms = 0;
        for (int seed = 1; seed <= 200; seed++)
        {
            Simulation sim = Play.Start(seed);
            Play.Heat(sim, plans[seed % plans.Length]);
            Play.Accepted(sim.AssignApprentice(seed % 2 == 0 ? "r6" : "none"), "AssignApprentice");
            Play.Accepted(sim.SealDoors(), "SealDoors");
            ForecastReadout forecast = sim.Forecast();
            Play.Accepted(sim.ResolveWinter(), "ResolveWinter");
            WinterReportReadout report = sim.WinterReport();

            // The Sealing took e1, so the winter's first harm is e2.
            int next = 2;
            foreach (ResidentRisk member in forecast.Households.SelectMany(household => household.Members).OrderBy(member => int.Parse(member.Resident[1..])))
            {
                int draw = Draws.Winter(seed, 9, member.Resident);
                HarmReadout? harm = report.Harms.SingleOrDefault(one => one.Resident == member.Resident);
                Check.Same(draw <= member.Risk, harm is not null, $"seed {seed}, {member.Resident}: draw {draw} against risk {member.Risk}");
                Check.Same(harm is null, report.Unharmed.Contains(member.Resident), $"seed {seed}, {member.Resident}: the unharmed list");
                if (harm is null) continue;
                harms++;
                Check.Same("e" + next++, harm.Event, $"seed {seed}: events are numbered in resident order");
                Check.Same(draw, harm.Draw, "the record holds the draw that decided it");
                Check.Same(member.Risk, harm.Risk, "the record holds the risk the forecast showed");
                Check.Same(member.Risk, harm.Causes.Sum(cause => cause.Points), "the causes add up to the risk");
                Check.Same(string.Join(",", member.Causes.Select(cause => $"{cause.Kind}:{cause.Points}")),
                    string.Join(",", harm.Causes.Select(cause => $"{cause.Kind}:{cause.Points}")), "the causes are the ones the forecast showed");
                Check.Same(5 + member.Risk - draw, harm.Days, "five days, and one more for each point the draw fell below the risk");
            }
            Check.Same(report.Harms.Count == 0 ? "Everyone came through the winter unharmed."
                : report.Harms.Count == 1 ? "1 of 8 residents was harmed this winter."
                : $"{report.Harms.Count} of 8 residents were harmed this winter.", report.Line, $"seed {seed}: the report's line");
        }
        Check.That(harms > 100, $"200 winters should hold plenty of harm to check, and held {harms}");
    }

    public static void EveryResidentGetsOneDrawWhateverTheAllocation()
    {
        foreach (string plan in new[] { "warm,cold,adequate", "cold,cold,cold" })
        {
            Simulation sim = Play.Start(3);
            Play.Heat(sim, plan);
            Check.Same(0, sim.WinterDraws, "the Sealing draws nothing");
            Play.Accepted(sim.SealDoors(), "SealDoors");
            Check.Same(0, sim.WinterDraws, "sealing the doors draws nothing");
            Play.Accepted(sim.ResolveWinter(), "ResolveWinter");
            Check.Same(8, sim.WinterDraws, $"{plan}: one draw each, and working out avoidability takes none");
        }
    }

    public static void ADrawDependsOnlyOnTheSeedTheYearAndTheResident()
    {
        // The same seed under two allocations: anyone harmed in both was harmed by the same draw.
        int compared = 0;
        for (int seed = 1; seed <= 40; seed++)
        {
            WinterReportReadout first = Play.Winter(Play.Start(seed), "cold,cold,cold");
            WinterReportReadout second = Play.Winter(Play.Start(seed), "warm,adequate,cold", "r6");
            foreach (HarmReadout harm in second.Harms)
            {
                HarmReadout? same = first.Harms.SingleOrDefault(one => one.Resident == harm.Resident);
                Check.That(same is not null, $"seed {seed}: {harm.Resident} was harmed at lower risk, so must be harmed at higher risk");
                Check.Same(same!.Draw, harm.Draw, $"seed {seed}: {harm.Resident}'s draw");
                compared++;
            }
        }
        Check.That(compared > 10, "enough residents were harmed under both allocations to compare");
        Check.That(Draws.Winter(1, 9, "r1") != Draws.Winter(2, 9, "r1") || Draws.Winter(1, 9, "r1") != Draws.Winter(3, 9, "r1"), "the seed matters");
        Check.That(Enumerable.Range(1, 50).Any(seed => Draws.Winter(seed, 9, "r1") != Draws.Winter(seed, 10, "r1")), "the year matters");
        Check.That(Enumerable.Range(1, 50).Any(seed => Draws.Winter(seed, 9, "r1") != Draws.Winter(seed, 9, "r2")), "the resident matters");
    }

    public static void DrawsAreSpreadEvenlyFromOneToAHundred()
    {
        var counts = new int[101];
        const int draws = 100000;
        for (int seed = 0; seed < draws / 10; seed++)
        {
            for (int resident = 1; resident <= 10; resident++)
            {
                int draw = Draws.Winter(seed, 1 + seed % 7, "r" + resident);
                Check.That(draw >= 1 && draw <= 100, $"a draw of {draw} is outside 1 to 100");
                counts[draw]++;
            }
        }
        // Each value is expected 1000 times, give or take about 32. Six times that is far beyond chance.
        for (int value = 1; value <= 100; value++)
        {
            Check.That(counts[value] > 800 && counts[value] < 1200, $"the draw {value} came up {counts[value]} times in {draws}");
        }
    }

    public static void HarmIsAsCommonAsTheRiskSays()
    {
        // A hardy resident in a cold household with no apprentice at the Furnace: 45 in 100.
        int harmed = 0;
        const int winters = 4000;
        for (int seed = 1; seed <= winters; seed++)
        {
            if (Draws.Winter(seed, 9, "r4") <= 45) harmed++;
        }
        Check.That(harmed > winters * 41 / 100 && harmed < winters * 49 / 100, $"{harmed} of {winters} winters harmed a resident at a risk of 45 in 100");
    }

    public static void TheHarmFollowsTheCauseThatAddedMost()
    {
        // Heat leads: a hardy resident in a cold household.
        int seed = Seeds.Where(9, draw => draw("r4") <= 35);
        HarmReadout heat = Play.Winter(Play.Start(seed), "warm,cold,adequate", "r6").Harms.Single(one => one.Resident == "r4");
        Check.Same("frostbite", heat.Kind, "heat leads");
        Check.Same($"Tomas Reyes suffered frostbite and was laid up for {heat.Days} days.", heat.Line, "the frostbite line");
        Check.Same($"The risk was 35 in 100. The draw was {heat.Draw}, and a draw at or below the risk means harm.", heat.RiskLine, "the risk line");

        // Frailty leads: a frail resident in the warm place.
        seed = Seeds.Where(9, draw => draw("r2") <= 15);
        HarmReadout frailty = Play.Winter(Play.Start(seed), "warm,cold,adequate", "r6").Harms.Single(one => one.Resident == "r2");
        Check.Same("winter-fever", frailty.Kind, "frailty leads");
        Check.Same("winter fever", frailty.KindName, "its name");
        Check.Same($"Anton Brandt lay sick with winter fever for {frailty.Days} days.", frailty.Line, "the winter fever line");

        // The Furnace leads: a hardy resident at adequate heat, with nobody training at the Furnace.
        seed = Seeds.Where(9, draw => draw("r7") <= 10);
        HarmReadout furnace = Play.Winter(Play.Start(seed), "warm,cold,adequate").Harms.Single(one => one.Resident == "r7");
        Check.Same("smoke-sickness", furnace.Kind, "the Furnace leads");
        Check.Same($"Hanna Lindqvist was sick from the Furnace's smoke for {furnace.Days} days.", furnace.Line, "the smoke sickness line");
    }

    // ------------------------------------------------------------ avoidability

    public static void AHarmNoDecisionAddedToIsUnavoidable()
    {
        // Anton is frail, in the warm place, with an apprentice at the Furnace. Only his frailty is left.
        int seed = Seeds.Where(9, draw => draw("r2") <= 15);
        HarmReadout harm = Play.Winter(Play.Start(seed), "warm,cold,adequate", "r6").Harms.Single(one => one.Resident == "r2");
        Check.Same("frailty:15", Causes(harm), "the causes");
        Check.Same(0, harm.DecisionLinks.Count, "no decision added to it");
        Check.Same("unavoidable", harm.Avoidability, "avoidability");
        Check.Same("Unavoidable. No decision of yours added to the risk.", harm.AvoidabilityLine, "its line");
        Check.Same(0, harm.Warnings.Count, "the forecast had no warning to give");
    }

    public static void AColdHouseholdThatNeedNotHaveBeenColdIsAvoidable()
    {
        // Six measures keep all three households adequate, and the player leaves one cold anyway.
        var town = new Town { Budget = 6 };
        town.Household(40, 30);
        string[] cold = town.Household(30, 33);
        string[] third = town.Household(25);
        int seed = town.SeedWhere(draw => draw(cold[0]) <= 35);
        Simulation sim = town.Start(seed);
        HarmReadout harm = Play.Winter(sim, "adequate,cold,adequate", third[0]).Harms.Single(one => one.Resident == cold[0]);
        Check.Same("insufficient-heat:35", Causes(harm), "the causes");
        Check.Same("heat-level", Links(harm), "the decision link");
        Check.Same("h2 cold", $"{harm.DecisionLinks[0].Household} {harm.DecisionLinks[0].Level}", "the link names the household and its level");
        Check.Same("You set the House2 household to cold.", harm.DecisionLinks[0].Line, "the link's line");
        Check.Same("avoidable", harm.Avoidability, "avoidability");
        Check.Same("Avoidable. Another allowed choice would have prevented this without making any other household go cold.", harm.AvoidabilityLine, "its line");
        Check.Same("cold-household", string.Join(",", harm.Warnings.Select(warning => warning.Kind)), "the warning the stored forecast showed");
        Check.Same("The House2 household will be cold, and everyone in it risks harm from the cold.", harm.Warnings[0].Line, "the warning's line");
    }

    public static void InAShortageTheColdCanOnlyBeShifted()
    {
        // Five measures, three households: someone is cold. Sparing the Reyes household means chilling another.
        int seed = Seeds.Where(9, draw => draw("r5") <= 35);
        HarmReadout harm = Play.Winter(Play.Start(seed), "warm,cold,adequate", "r6").Harms.Single(one => one.Resident == "r5");
        Check.Same("insufficient-heat:35", Causes(harm), "the causes");
        Check.Same("heat-level", Links(harm), "the decision link");
        Check.Same("shifted", harm.Avoidability, "avoidability");
        Check.Same("Shifted. This could only have been prevented by moving the cold to another household.", harm.AvoidabilityLine, "its line");
    }

    public static void AnEmptyApprenticePlaceIsAvoidableEvenInAShortage()
    {
        // Risk 45: the cold adds 35 and the empty place adds 10. A draw from 36 to 45 only harms because of the place,
        // and filling it would have left the same household cold and no other.
        int seed = Seeds.Where(9, draw => draw("r5") > 35 && draw("r5") <= 45);
        HarmReadout harm = Play.Winter(Play.Start(seed), "warm,cold,adequate").Harms.Single(one => one.Resident == "r5");
        Check.Same("insufficient-heat:35,furnace-fault:10", Causes(harm), "the causes");
        Check.Same("heat-level,empty-apprentice-place", Links(harm), "both decisions are linked");
        Check.Same("You left the apprentice place empty.", harm.DecisionLinks[1].Line, "the empty place's line");
        Check.Same("avoidable", harm.Avoidability, "avoidability");
        Check.Same("cold-household,no-apprentice", string.Join(",", harm.Warnings.Select(warning => warning.Kind)), "both warnings the stored forecast showed");

        // The same winter with a draw of 35 or less: an apprentice would not have been enough, so the cold had to move.
        seed = Seeds.Where(9, draw => draw("r5") <= 35);
        harm = Play.Winter(Play.Start(seed), "warm,cold,adequate").Harms.Single(one => one.Resident == "r5");
        Check.Same("shifted", harm.Avoidability, "a deeper draw can only be shifted");
    }

    public static void AHarmNoAllowedChoiceWouldHavePreventedIsForced()
    {
        // Anton is frail and at adequate heat: 10 from the heat and 15 from frailty. A draw of 15 or less would have
        // harmed him in the warm place too. The heat added to the risk, and nothing allowed would have saved him.
        int seed = Seeds.Where(9, draw => draw("r2") <= 15);
        HarmReadout harm = Play.Winter(Play.Start(seed), "adequate,cold,warm", "r6").Harms.Single(one => one.Resident == "r2");
        Check.Same("insufficient-heat:10,frailty:15", Causes(harm), "the causes");
        Check.Same("heat-level", Links(harm), "the decision link");
        Check.Same("forced", harm.Avoidability, "avoidability");
        Check.Same("Forced. Your decision added to the risk, but no allowed choice would have prevented this.", harm.AvoidabilityLine, "its line");
        Check.Same("frail-without-warm-place", string.Join(",", harm.Warnings.Select(warning => warning.Kind)), "the warning about him");

        // A draw from 16 to 25 is the other case: the warm place would have saved him, and swapping it chills nobody new.
        seed = Seeds.Where(9, draw => draw("r2") > 15 && draw("r2") <= 25);
        harm = Play.Winter(Play.Start(seed), "adequate,cold,warm", "r6").Harms.Single(one => one.Resident == "r2");
        Check.Same("avoidable", harm.Avoidability, "the warm place would have prevented it");
    }

    public static void AnEmptyPlaceNobodyCouldFillIsNoDecision()
    {
        // Two adults hold the two offices and the others are children, so nobody can be the apprentice.
        var town = new Town { Budget = 4 };
        town.Household(40, 50);
        string[] children = town.Household(10, 12);
        int seed = town.SeedWhere(draw => draw(children[0]) <= 10);
        Simulation sim = town.Start(seed);
        HarmReadout harm = Play.Winter(sim, "adequate,adequate").Harms.Single(one => one.Resident == children[0]);
        Check.Same("furnace-fault:10", Causes(harm), "the Furnace is the only cause");
        Check.Same(0, harm.DecisionLinks.Count, "the forecast gave no warning, so the empty place is no decision link");
        Check.Same("unavoidable", harm.Avoidability, "avoidability");
        Check.Same(0, harm.Warnings.Count, "no warning");
    }

    public static void AvoidabilityIsOneOfFourAndAgreesWithTheLinks()
    {
        var seen = new SortedSet<string>(StringComparer.Ordinal);
        string[] plans = { "warm,cold,adequate", "adequate,warm,cold", "cold,adequate,warm", "cold,cold,cold", "adequate,adequate,cold", "adequate,cold,warm" };
        for (int seed = 1; seed <= 300; seed++)
        {
            WinterReportReadout report = Play.Winter(Play.Start(seed), plans[seed % plans.Length], seed % 3 == 0 ? "r7" : "none");
            foreach (HarmReadout harm in report.Harms)
            {
                seen.Add(harm.Avoidability);
                Check.Same(harm.DecisionLinks.Count == 0, harm.Avoidability == "unavoidable", $"seed {seed}, {harm.Resident}: unavoidable means exactly that no decision is linked");
                Check.Same(harm.Causes.Any(cause => cause.Kind == "insufficient-heat"), harm.DecisionLinks.Any(link => link.Kind == "heat-level"), $"seed {seed}, {harm.Resident}: the heat link goes with the heat cause");
                Check.Same(harm.DecisionLinks.Count, harm.Warnings.Count, $"seed {seed}, {harm.Resident}: each linked decision was warned about");
            }
        }
        Check.Same("avoidable,forced,shifted,unavoidable", string.Join(",", seen), "the bad winter can show all four");
    }

    private static string Causes(HarmReadout harm) => string.Join(",", harm.Causes.Select(cause => $"{cause.Kind}:{cause.Points}"));

    private static string Links(HarmReadout harm) => string.Join(",", harm.DecisionLinks.Select(link => link.Kind));
}
