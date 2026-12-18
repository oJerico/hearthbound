using InheritTheWinter.Sim;

namespace InheritTheWinter.SimTests;

/// <summary>
/// Compliance in the forecast (docs/CONTRACT.md, "Compliance"): who will do what the Sealing asks gladly, who
/// grudgingly and who will refuse, each with the reason and the heat that would change it.
/// </summary>
public static class ComplianceTests
{
    /// <summary>The comparisons need every household's heat, so compliance waits for the last one.</summary>
    public static void ComplianceWaitsForEveryHouseholdsHeat()
    {
        Simulation sim = Play.Start();
        Check.Same("Who will comply shows once every household has a heat level.", sim.Forecast().ComplianceLine, "the line before any heat is set");
        Play.Accepted(sim.SetHeat("h1", "warm"), "SetHeat h1");
        Play.Accepted(sim.SetHeat("h2", "cold"), "SetHeat h2");
        Check.Same(0, sim.Forecast().Compliance.Count, "nobody's answer shows while a household has no heat level");
        Play.Accepted(sim.SetHeat("h3", "adequate"), "SetHeat h3");

        ForecastReadout forecast = sim.Forecast();
        Check.Same("r2,r4,r5,r6,r7", string.Join(",", forecast.Compliance.Select(one => one.Resident)),
            "everyone of 14 or older is asked, in ID order: not the Keeper, and not the children r3 and r8");
        Check.Same("Asked to work this winter: 5. Gladly: 2. Grudgingly: 3. Refusing: 0.", forecast.ComplianceLine, "the summary");
        Check.That(forecast.Compliance.All(one => one.Order == "winter-work" && !one.CanRefuse && one.OrderName == "The winter's work"),
            "with no apprentice drafted, everyone is asked for the winter's work, which nobody can refuse");
    }

    /// <summary>The three answers follow where the resident's loyalty would stand: 50 and above, 40 to 49, and below 40.</summary>
    public static void TheAnswerFollowsWhereLoyaltyWouldStand()
    {
        // Every household at the heat it expects, and the same as the Keeper's, so the draft moves nobody.
        Town Build(int loyalty)
        {
            var town = new Town { Budget = 9 };
            town.Household(40, 30);
            town.Loyalty = loyalty;
            town.Household(30);
            town.Household(30);
            return town;
        }

        foreach ((int loyalty, string atWork, string atThePlace) in new[]
        {
            (50, "gladly", "gladly"), (49, "grudgingly", "grudgingly"), (40, "grudgingly", "grudgingly"), (39, "grudgingly", "refuses"), (0, "grudgingly", "refuses"),
        })
        {
            Simulation sim = Build(loyalty).Start(1);
            Play.Heat(sim, "adequate,adequate,adequate");
            Play.Accepted(sim.AssignApprentice("r3"), "AssignApprentice r3");
            ForecastReadout forecast = sim.Forecast();
            ComplianceReadout apprentice = forecast.Compliance.Single(one => one.Resident == "r3");
            ComplianceReadout worker = forecast.Compliance.Single(one => one.Resident == "r4");
            Check.Same($"{loyalty},{loyalty}", $"{worker.Loyalty},{worker.Outlook}", $"loyalty {loyalty}: this draft moves nobody");
            Check.Same(atWork, worker.Answer, $"loyalty {loyalty}: the winter's work is the survival minimum, and nobody refuses it");
            Check.Same(atThePlace, apprentice.Answer, $"loyalty {loyalty}: the apprentice place can be refused");
            Check.That(apprentice.CanRefuse && apprentice.Order == "apprentice-place", "the apprentice place is marked as an order that can be refused");
            Check.Same(loyalty >= 50 ? "loyal" : "standing", worker.Reason, $"loyalty {loyalty}: the reason when the draft takes nothing");
        }

        // A willing resident has no demand. An unwilling one names the heat that would change the answer.
        Simulation low = Build(49).Start(1);
        Play.Heat(low, "adequate,adequate,adequate");
        ComplianceReadout grudging = low.Forecast().Compliance.Single(one => one.Resident == "r4");
        Check.Same("Person4 will take on the winter's work, but grudgingly.", grudging.Line, "the line");
        Check.Same("Person4's loyalty to the Keeper is 49, and this draft takes nothing from it.", grudging.ReasonLine, "the reason");
        Check.Same("heat,h3,warm", $"{grudging.Demand},{grudging.DemandHousehold},{grudging.DemandLevel}", "a warm place would put them above the Keeper's own household, and that is enough");
        Check.Same("A warm place beside the Furnace for the House3 household would change that.", grudging.DemandLine, "the demand's line");

        Simulation willing = Build(50).Start(1);
        Play.Heat(willing, "adequate,adequate,adequate");
        ComplianceReadout glad = willing.Forecast().Compliance.Single(one => one.Resident == "r4");
        Check.Same("Person4 will take on the winter's work gladly.|Person4's loyalty to the Keeper would stand at 50 once the doors are sealed.||",
            $"{glad.Line}|{glad.ReasonLine}|{glad.Demand}|{glad.DemandLine}", "a willing resident's lines, and no demand");

        // Nothing the Sealing could give changes the answer of a resident whose loyalty is very low.
        Simulation lost = Build(5).Start(1);
        Play.Heat(lost, "adequate,adequate,adequate");
        ComplianceReadout far = lost.Forecast().Compliance.Single(one => one.Resident == "r4");
        Check.Same("|No heat for the House3 household would change that.", $"{far.Demand}|{far.DemandLine}", "no heat would change it");
    }

    /// <summary>
    /// The outlook is not a guess: it is the resident's loyalty with exactly what the Sealing goes on to record.
    /// Every allocation of the bad winter is sealed and run, and each forecast is compared with the Why readout.
    /// </summary>
    public static void TheOutlookIsWhatTheSealingGoesOnToRecord()
    {
        string[] levels = { "cold", "adequate", "warm" };
        int sealedRuns = 0, unwilling = 0;
        foreach (string first in levels)
        foreach (string second in levels)
        foreach (string third in levels)
        {
            Simulation sim = Play.Start(seed: 3);
            if (!sim.SetHeat("h1", first).Accepted || !sim.SetHeat("h2", second).Accepted || !sim.SetHeat("h3", third).Accepted) continue;
            IReadOnlyList<ComplianceReadout> forecast = sim.Forecast().Compliance;
            Play.Accepted(sim.SealDoors(), "SealDoors");
            Play.Accepted(sim.ResolveWinter(), "ResolveWinter");
            sealedRuns++;
            foreach (ComplianceReadout one in forecast)
            {
                WhyReadout why = sim.Why(one.Resident);
                int fromTheSealing = why.Contributions.Where(part => part.Source is "comparison" or "expectation").Sum(part => part.Amount);
                Check.Same(why.Standing + fromTheSealing, one.Outlook, $"{first},{second},{third}: {one.Resident}'s outlook is their loyalty with what the Sealing recorded");
                Check.Same(why.Standing, one.Loyalty, $"{first},{second},{third}: {one.Resident}'s loyalty before the Sealing");
                if (one.Answer == "gladly") continue;
                unwilling++;
                if (one.Reason == "standing") continue;
                ContributionReadout worst = why.Contributions.Where(part => part.Source is "comparison" or "expectation").OrderBy(part => part.Amount).First();
                Check.Same(worst.Amount, why.Contributions.First(part => part.Kind == one.Reason).Amount, $"{first},{second},{third}: {one.Resident}'s reason is the most the Sealing took");
            }
        }
        Check.That(sealedRuns >= 10, $"the bad winter allows many allocations, and {sealedRuns} were sealed");
        Check.That(unwilling > 10, $"and plenty of them leave somebody unwilling: {unwilling}");
    }

    /// <summary>
    /// A resident given the apprentice place who refuses it does not take it. The forecast says so before the doors
    /// are sealed, counts the Furnace's risk as if the place were empty, and the Sealing applies that same answer.
    /// </summary>
    public static void ARefusedApprenticePlaceStaysEmpty()
    {
        Simulation sim = Play.Start();
        Play.Heat(sim, "warm,cold,adequate");
        Play.Accepted(sim.AssignApprentice("r5"), "AssignApprentice r5");
        ForecastReadout forecast = sim.Forecast();
        ComplianceReadout carmen = forecast.Compliance.Single(one => one.Resident == "r5");
        Check.Same("refuses,48,34,keepers-own", $"{carmen.Answer},{carmen.Loyalty},{carmen.Outlook},{carmen.Reason}", "Carmen Reyes would refuse");
        Check.Same("Carmen Reyes will refuse the apprentice place at the Furnace.", carmen.Line, "her line");
        Check.Same("This draft sets the Reyes household to cold and the Keeper's own household to warm. Loyalty would stand at 34.", carmen.ReasonLine, "her reason");
        Check.Same("heat,h2,adequate|At least adequate heat for the Reyes household would change that.",
            $"{carmen.Demand},{carmen.DemandHousehold},{carmen.DemandLevel}|{carmen.DemandLine}", "her demand");
        Check.Same("Asked to work this winter: 5. Gladly: 2. Grudgingly: 2. Refusing: 1.", forecast.ComplianceLine, "the summary counts the refusal");
        Check.Same("Carmen Reyes will refuse the apprentice place, so Tomas Reyes will have no apprentice at the Furnace. A fault this winter would take longer to mend, and everyone would share the risk.",
            forecast.Warnings.Single().Line, "the warning about the Furnace names the refusal");
        Check.That(forecast.Households.SelectMany(home => home.Members).All(member => member.Causes.Any(cause => cause.Kind == "furnace-fault")),
            "everyone carries the Furnace's risk, as with an empty place");
        Check.Same("r5", sim.Settlement().Apprentice, "the draft still names her until the doors are sealed");

        Play.Accepted(sim.SealDoors(), "SealDoors");
        Check.Same("", sim.Settlement().Apprentice, "sealed, the place is empty");
        Check.Same("", sim.Residents().Single(one => one.Id == "r5").Post, "and she does not hold the post");
        Check.That(sim.CanonicalText().Contains("\nsealing e1 year=9 keeper=r1 engineer=r4 levels=h1:warm,h2:cold,h3:adequate apprentice=- refused=r5\n"), "the Sealing records who refused");
        Check.That(sim.CanonicalText().Contains("\ncomplies r5 order=apprentice-place answer=refuses loyalty=48 outlook=34 reason=keepers-own household=h2 level=cold other=h1 other-level=warm wanted=adequate\n"),
            "and the stored forecast holds her answer, so it is in the checksum");
        Check.That(sim.CanonicalText().Contains("\nwarned no-apprentice household=- resident=- refuser=r5\n"), "with the warning that named her");

        // The winter runs as with an empty place, and a harm from the Furnace says whose refusal left it empty.
        Play.Accepted(sim.ResolveWinter(), "ResolveWinter");
        Simulation empty = Play.Start();
        Play.Winter(empty, "warm,cold,adequate", "none");
        Check.Same(string.Join(";", empty.WinterReport().Harms.Select(harm => $"{harm.Resident}:{harm.Kind}:{harm.Days}:{harm.Avoidability}")),
            string.Join(";", sim.WinterReport().Harms.Select(harm => $"{harm.Resident}:{harm.Kind}:{harm.Days}:{harm.Avoidability}")),
            "the same harms as the same winter with nobody drafted");
        DecisionLink link = sim.WinterReport().Harms.SelectMany(harm => harm.DecisionLinks).First(one => one.Kind == "empty-apprentice-place");
        Check.Same("You gave the apprentice place to Carmen Reyes, who refused it, and it stood empty.", link.Line, "the decision link says what the Keeper did");
        Check.Same("You left the apprentice place empty.",
            empty.WinterReport().Harms.SelectMany(harm => harm.DecisionLinks).First(one => one.Kind == "empty-apprentice-place").Line, "and with nobody drafted it says that");

        // The stored forecast is the one that stood at the Sealing, whatever the winter did to anyone's loyalty.
        Check.Same(Lines(forecast), Lines(sim.Forecast()), "the stored copy says what the forecast said");
        Check.That(sim.Residents().Single(one => one.Id == "r5").Loyalty == 34, "her loyalty now stands where the forecast said it would");
    }

    /// <summary>
    /// The Build 9 review's case on seed 1: Brandt warm, Reyes cold, Lindqvist not set yet, Carmen Reyes drafted. Either
    /// way of finishing the draft makes her refuse, so the unfinished draft must not show the place as filled.
    /// </summary>
    public static void AnUnansweredApprenticeCountsAsAnEmptyPlace()
    {
        Simulation sim = Play.Start();
        Play.Accepted(sim.SetHeat("h1", "warm"), "SetHeat h1");
        Play.Accepted(sim.SetHeat("h2", "cold"), "SetHeat h2");
        Play.Accepted(sim.AssignApprentice("r5"), "AssignApprentice r5");
        ForecastReadout unfinished = sim.Forecast();
        Check.Same(0, unfinished.Compliance.Count, "her answer is not known yet");
        Check.Same("Whether Carmen Reyes will take the apprentice place shows once every household has a heat level. Until then the forecast counts the place as empty: Tomas Reyes would have no apprentice at the Furnace, and a fault this winter would take longer to mend.",
            unfinished.Warnings.Single().Line, "the warning says the answer is pending and what the forecast assumes");
        Check.Same("r1=10,r2=25,r3=10,r4=45,r5=45,r6=45", Risks(unfinished), "Ilse and Mila Brandt carry the Furnace's risk");

        foreach (string lindqvist in new[] { "cold", "adequate" })
        {
            Simulation finished = Play.Start();
            Play.Heat(finished, "warm,cold," + lindqvist);
            Play.Accepted(finished.AssignApprentice("r5"), "AssignApprentice r5");
            ForecastReadout forecast = finished.Forecast();
            Check.Same("refuses", forecast.Compliance.Single(one => one.Resident == "r5").Answer, $"Lindqvist {lindqvist}: she refuses");
            Check.Same(Risks(unfinished), string.Join(",", Risks(forecast).Split(',').Where(one => !one.StartsWith("r7") && !one.StartsWith("r8"))),
                $"Lindqvist {lindqvist}: finishing the draft leaves the Brandt and Reyes risks where the unfinished draft showed them");
            Check.That(!forecast.Warnings.Single().Line.StartsWith("Whether ", StringComparison.Ordinal), $"Lindqvist {lindqvist}: the warning now names the refusal");
            Play.Accepted(finished.SealDoors(), "SealDoors");
            ForecastReadout stored = finished.Forecast();
            Check.That(stored.Stored, $"Lindqvist {lindqvist}: sealed, the forecast is the stored copy");
            Check.Same(Risks(forecast) + "\n" + Lines(forecast), Risks(stored) + "\n" + Lines(stored), $"Lindqvist {lindqvist}: and it matches the live forecast at the Sealing");
            Check.That(!finished.CanonicalText().Contains("Whether"), "the stored forecast never waits for an answer");
        }
    }

    /// <summary>
    /// For every unfinished draft of the bad winter, with each apprentice or nobody, no resident's risk is lower than
    /// in any way of finishing it. The warning waits for an answer exactly when a resident is drafted and a household has no heat.
    /// </summary>
    public static void AnUnfinishedDraftNeverShowsLessRiskThanFinishingIt()
    {
        string[] levels = { "", "cold", "adequate", "warm" };
        string[] apprentices = { "none", "r2", "r5", "r6", "r7" };
        int unfinished = 0, waiting = 0;
        foreach (string apprentice in apprentices)
        {
            foreach (string[] draft in Drafts(levels))
            {
                Simulation? sim = Draft(draft, apprentice);
                if (sim is null) continue;
                ForecastReadout forecast = sim.Forecast();
                bool waits = forecast.Warnings.Any(warning => warning.Line.StartsWith("Whether ", StringComparison.Ordinal));
                string where = $"{string.Join(",", draft.Select(one => one == "" ? "unset" : one))}, apprentice {apprentice}";
                Check.Same(!forecast.Complete && apprentice != "none", waits, $"{where}: the warning waits for an answer only while it is unknown");
                if (forecast.Complete) continue;
                unfinished++;
                if (waits) waiting++;
                foreach (string[] finish in Drafts(levels.Skip(1).ToArray()))
                {
                    // A way of finishing it keeps every level already set.
                    if (!draft.Select((one, at) => one == "" || one == finish[at]).All(same => same)) continue;
                    Simulation? done = Draft(finish, apprentice);
                    if (done is null) continue;
                    Dictionary<string, int> after = done.Forecast().Households.SelectMany(home => home.Members).ToDictionary(member => member.Resident, member => member.Risk);
                    foreach (ResidentRisk member in forecast.Households.SelectMany(home => home.Members))
                    {
                        Check.That(member.Risk >= after[member.Resident],
                            $"{where}: {member.Resident} shows {member.Risk} in 100, and finishing the draft as {string.Join(",", finish)} gives {after[member.Resident]}");
                    }
                }
            }
        }
        Check.That(unfinished > 100 && waiting > 50, $"the sweep covers many unfinished drafts: {unfinished}, {waiting} waiting for an answer");
    }

    /// <summary>Every combination of the given levels for the bad winter's three households.</summary>
    private static IEnumerable<string[]> Drafts(string[] levels)
    {
        foreach (string h1 in levels)
            foreach (string h2 in levels)
                foreach (string h3 in levels)
                    yield return new[] { h1, h2, h3 };
    }

    /// <summary>The bad winter with this draft, households left empty unset, or null when the Sealing would not take it.</summary>
    private static Simulation? Draft(string[] draft, string apprentice)
    {
        Simulation sim = Play.Start();
        for (int at = 0; at < draft.Length; at++)
        {
            if (draft[at] != "" && !sim.SetHeat("h" + (at + 1), draft[at]).Accepted) return null;
        }
        return sim.AssignApprentice(apprentice).Accepted ? sim : null;
    }

    private static string Risks(ForecastReadout forecast) =>
        string.Join(",", forecast.Households.SelectMany(home => home.Members).Select(member => $"{member.Resident}={member.Risk}"));

    /// <summary>Meeting the demand the forecast names changes the answer, and the place is then filled.</summary>
    public static void MeetingTheDemandChangesTheAnswer()
    {
        Simulation sim = Play.Start();
        Play.Heat(sim, "warm,cold,adequate");
        Play.Accepted(sim.AssignApprentice("r5"), "AssignApprentice r5");
        Check.Same("refuses", sim.Forecast().Compliance.Single(one => one.Resident == "r5").Answer, "with the Reyes household cold she refuses");

        Play.Accepted(sim.SetHeat("h3", "cold"), "SetHeat h3 cold");
        Play.Accepted(sim.SetHeat("h2", "adequate"), "SetHeat h2 adequate");
        ForecastReadout forecast = sim.Forecast();
        ComplianceReadout carmen = forecast.Compliance.Single(one => one.Resident == "r5");
        Check.Same("grudgingly,42", $"{carmen.Answer},{carmen.Outlook}", "with adequate heat she takes the place, grudgingly");
        Check.Same("Carmen Reyes will take on the apprentice place at the Furnace, but grudgingly.", carmen.Line, "her line");
        Check.Same(0, forecast.Warnings.Count, "so the Furnace has its apprentice and the warning is gone");
        Check.That(!forecast.Households.SelectMany(home => home.Members).Any(member => member.Causes.Any(cause => cause.Kind == "furnace-fault")),
            "and nobody carries the Furnace's risk");
        Play.Accepted(sim.SealDoors(), "SealDoors");
        Check.Same("r5", sim.Settlement().Apprentice, "sealed, she holds the place");
        Check.That(sim.CanonicalText().Contains(" apprentice=r5 refused=-\n"), "and the Sealing records it");
    }

    /// <summary>
    /// A harm is avoidable only by a plan the Sealing could have ended in. When the one resident who can hold the
    /// apprentice place would refuse it under every allocation, a Furnace fault could not have been prevented.
    /// </summary>
    public static void AnApprenticeWhoWouldRefuseIsNoWayOut()
    {
        Town Build(int loyalty)
        {
            var town = new Town { Budget = 6 };
            town.Household(40, 30);
            town.Loyalty = loyalty;
            town.Household(30);
            return town;
        }

        // Only r3 can hold the place: r1 is the Keeper and r2 the engineer. At adequate heat only the Furnace can harm r3.
        Town unwilling = Build(10);
        int seed = unwilling.SeedWhere(draw => draw("r3") <= 10 && draw("r1") > 10 && draw("r2") > 10);
        Simulation sim = unwilling.Start(seed);
        Play.Winter(sim, "adequate,adequate", "r3");
        HarmReadout harm = sim.WinterReport().Harms.Single();
        Check.Same("r3,smoke-sickness,forced", $"{harm.Resident},{harm.Kind},{harm.Avoidability}", "nobody would have taken the place, so no allowed choice would have prevented it");
        Check.Same("You gave the apprentice place to Person3, who refused it, and it stood empty.", harm.DecisionLinks.Single().Line, "the decision behind it");
        Check.Same(0, sim.Agenda().Items.Count, "and a forced harm brings no demand");

        // The same winter with the place left empty is judged the same way: the place could not have been filled.
        sim = unwilling.Start(seed);
        Play.Winter(sim, "adequate,adequate", "none");
        Check.Same("forced", sim.WinterReport().Harms.Single().Avoidability, "leaving it empty changes nothing");

        // Where the resident would have taken it, leaving it empty was the Keeper's choice.
        Town willing = Build(60);
        sim = willing.Start(seed);
        Play.Winter(sim, "adequate,adequate", "none");
        Check.Same("avoidable", sim.WinterReport().Harms.Single().Avoidability, "a willing apprentice would have prevented it");
        sim = willing.Start(seed);
        Play.Winter(sim, "adequate,adequate", "r3");
        Check.Same(0, sim.WinterReport().Harms.Count, "and with them at the Furnace nobody is harmed");
    }

    /// <summary>Each of the three things a Sealing does to loyalty can be the reason, and the forecast names the one that weighs most.</summary>
    public static void TheReasonIsWhatTheDraftTakesMost()
    {
        // The Keeper's household is warm and another is kept as well: the best-treated household is not the Keeper's.
        var town = new Town { Budget = 12, WarmPlaces = 2, Loyalty = 45 };
        town.Household(40, 30);
        town.Household(30);
        town.Household(30);
        Simulation sim = town.Start(1);
        Play.Heat(sim, "adequate,cold,warm");
        ComplianceReadout cold = sim.Forecast().Compliance.Single(one => one.Resident == "r3");
        Check.Same("best-treated", cold.Reason, "two levels below the best-treated household weighs more than one below the Keeper's");
        Check.Same("This draft sets the House2 household to cold and the House3 household to warm, the most any household has. Loyalty would stand at 34.", cold.ReasonLine, "the line");

        // Nobody has more than the Keeper's household, and this one is a level below what it expected too.
        sim = town.Start(1);
        Play.Heat(sim, "cold,cold,cold");
        ComplianceReadout expecting = sim.Forecast().Compliance.Single(one => one.Resident == "r3");
        Check.Same("expectation", expecting.Reason, "with every household alike, only the expectation is disappointed");
        Check.Same("This draft sets the House2 household to cold, and it expects adequate heat. Loyalty would stand at 43.", expecting.ReasonLine, "the line");

        // A household with no winter behind it expects nothing, and is kept below the Keeper's own.
        var fresh = new Town { Budget = 12, WarmPlaces = 1, Loyalty = 45, LastWinter = "" };
        fresh.Household(40, 30);
        fresh.Household(30);
        sim = fresh.Start(1);
        Play.Heat(sim, "adequate,adequate");
        Check.Same("standing", sim.Forecast().Compliance.Single(one => one.Resident == "r3").Reason, "a draft that takes nothing leaves the resident where they stood");
        Play.Accepted(sim.SetHeat("h2", "cold"), "SetHeat h2 cold");
        Play.Accepted(sim.SetHeat("h1", "warm"), "SetHeat h1 warm");
        ComplianceReadout below = sim.Forecast().Compliance.Single(one => one.Resident == "r3");
        Check.Same("keepers-own", below.Reason, "the Keeper's household is also the best treated, and the Keeper's own is the comparison named");
        Check.Same("This draft sets the House2 household to cold and the Keeper's own household to warm. Loyalty would stand at 33.", below.ReasonLine, "the line");
        Play.Accepted(sim.SetHeat("h1", "adequate"), "SetHeat h1 adequate");
        below = sim.Forecast().Compliance.Single(one => one.Resident == "r3");
        Check.Same("keepers-own,39", $"{below.Reason},{below.Outlook}", "one level below both");
    }

    /// <summary>The Keeper's own household is asked too, and the Keeper never is.</summary>
    public static void TheKeepersHouseholdAnswersLikeAnyOther()
    {
        Simulation sim = Play.Start();
        Play.Heat(sim, "cold,adequate,warm");
        ForecastReadout forecast = sim.Forecast();
        Check.That(!forecast.Compliance.Any(one => one.Resident == "r1"), "the Keeper gives the orders and has no answer");
        ComplianceReadout anton = forecast.Compliance.Single(one => one.Resident == "r2");
        Check.Same("gladly,78,70", $"{anton.Answer},{anton.Loyalty},{anton.Outlook}", "Anton Brandt loses a little with the Keeper's household cold, and is still glad");
    }

    private static string Lines(ForecastReadout forecast) =>
        forecast.ComplianceLine + "\n" + string.Join("\n", forecast.Compliance.Select(one => $"{one.Resident}|{one.Answer}|{one.Line}|{one.ReasonLine}|{one.DemandLine}"))
        + "\n" + string.Join("\n", forecast.Warnings.Select(warning => warning.Line));
}
