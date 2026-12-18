using System.Text.Json;
using InheritTheWinter.Sim;

namespace InheritTheWinter.SimTests;

/// <summary>
/// Memories, loyalty and the Why readout (docs/CONTRACT.md, "Loyalty change"): what a winter leaves behind, that one
/// event moves a resident once, and that the parts of a resident's loyalty always add up to the total.
/// </summary>
public static class BondsTests
{
    private static readonly string[] Plans =
    {
        "warm,cold,adequate", "adequate,warm,cold", "cold,adequate,warm", "cold,cold,cold", "adequate,adequate,cold", "adequate,cold,warm",
    };

    /// <summary>The Part 2 checkpoint: open any resident, at any time, and the numbers add up to their loyalty.</summary>
    public static void WhyAlwaysAddsUpToTheLoyalty()
    {
        int moved = 0;
        for (int seed = 1; seed <= 300; seed++)
        {
            Simulation sim = Play.Start(seed);
            AddsUp(sim, $"seed {seed}, at the start");
            Play.Heat(sim, Plans[seed % Plans.Length]);
            Play.Accepted(sim.AssignApprentice(seed % 3 == 0 ? "r7" : "none"), "AssignApprentice");
            AddsUp(sim, $"seed {seed}, with a draft");
            Play.Accepted(sim.SealDoors(), "SealDoors");
            AddsUp(sim, $"seed {seed}, in Winter");
            foreach (ResidentReadout resident in sim.Residents().Skip(1))
            {
                WhyReadout before = sim.Why(resident.Id);
                Check.Same(1, before.Contributions.Count, $"seed {seed}, {resident.Id}: until the winter has run there is only where they stood");
                Check.Same(0, before.Moved, $"seed {seed}, {resident.Id}: and their loyalty has not moved");
                Check.Same(0, sim.Memories(resident.Id).Count, $"seed {seed}, {resident.Id}: and they hold no memory yet");
            }
            Play.Accepted(sim.ResolveWinter(), "ResolveWinter");
            AddsUp(sim, $"seed {seed}, at the Reckoning");
            moved += sim.Residents().Skip(1).Count(resident => sim.Why(resident.Id).Moved != 0);
        }
        Check.That(moved > 1000, $"300 winters should move plenty of loyalties, and moved {moved}");
    }

    public static void TheKeeperHasNoLoyaltyAndNobodyUnknownHasAWhy()
    {
        Simulation sim = Play.Start(4);
        Play.Winter(sim, "cold,cold,cold");
        WhyReadout keeper = sim.Why("r1");
        Check.That(keeper.Found && !keeper.HasLoyalty, "the Keeper is found and has no loyalty to the Keeper");
        Check.Same(0, keeper.Contributions.Count, "so there is nothing to add up");
        Check.Same("Ilse Brandt is the Keeper, and loyalty is what the others feel toward the Keeper.", keeper.Line, "the Keeper's line");
        Check.Same(0, sim.Memories("r1").Count, "the Keeper holds no memories, even of a cold winter at home");

        WhyReadout nobody = sim.Why("r99");
        Check.That(!nobody.Found && !nobody.HasLoyalty && nobody.Contributions.Count == 0, "a resident nobody knows is not found");
        Check.Same("There is no resident called \"r99\".", nobody.Line, "and the line says so");
        Check.Same(0, sim.Memories("r99").Count, "and has no memories");
        Check.Same("No run has started.", new Simulation().Why("r2").Line, "before a run there is nobody to ask about");
        Check.Same(0, new Simulation().Memories("r2").Count, "and no memories");
    }

    /// <summary>Each harm is remembered by the resident it befell and by their household, and by nobody else.</summary>
    public static void AHarmIsRememberedByTheVictimAndTheirHousehold()
    {
        var seen = new SortedSet<string>(StringComparer.Ordinal);
        for (int seed = 1; seed <= 300; seed++)
        {
            Simulation sim = Play.Start(seed);
            WinterReportReadout report = Play.Winter(sim, Plans[seed % Plans.Length], seed % 3 == 0 ? "r7" : "none");
            IReadOnlyList<ResidentReadout> residents = sim.Residents();
            var all = new List<MemoryReadout>();
            foreach (ResidentReadout resident in residents)
            {
                IReadOnlyList<MemoryReadout> held = sim.Memories(resident.Id);
                all.AddRange(held);
                Check.That(held.All(memory => memory.Resident == resident.Id), $"seed {seed}, {resident.Id}: every memory listed is theirs");
                foreach (HarmReadout harm in report.Harms)
                {
                    ResidentReadout victim = residents.Single(one => one.Id == harm.Resident);
                    var ofThis = held.Where(memory => memory.Event == harm.Event).ToList();
                    bool remembers = resident.Post != "keeper" && resident.Household == victim.Household;
                    Check.Same(remembers ? 1 : 0, ofThis.Count, $"seed {seed}: {resident.Id}'s memories of {harm.Event}, which befell {victim.Id}");
                    if (!remembers) continue;

                    MemoryReadout memory = ofThis[0];
                    string type = (resident.Id == victim.Id ? "own-harm." : "kin-harm.") + harm.Avoidability;
                    seen.Add(type);
                    Check.Same(type, memory.Type, $"seed {seed}, {memory.Id}: the type says whose harm it was and what could have been done");
                    Check.Same(victim.Id, memory.Victim, $"seed {seed}, {memory.Id}: whom it befell");
                    Check.Same(harm.Avoidability is "avoidable" or "shifted" ? "r1" : "", memory.About,
                        $"seed {seed}, {memory.Id}: held against the Keeper exactly when the Keeper could have prevented it");
                    Check.Same(9, memory.Year, "the year");
                    Check.Same(100, memory.Strength, "a memory forms at full strength");
                    Check.That(!memory.Secondhand && !memory.MadeRight, "at first hand, and not yet made right");
                    Check.Same(Weights()[type], memory.Loyalty, $"seed {seed}, {memory.Id}: it weighs what data/memories.json gives its type");
                    Check.That(memory.Line.Contains(harm.Days + " days of " + harm.KindName), $"seed {seed}, {memory.Id}: the line says what the harm record holds: {memory.Line}");
                }
            }
            int expected = report.Harms.Sum(harm => residents.Count(one => one.Post != "keeper" && one.Household == residents.Single(victim => victim.Id == harm.Resident).Household));
            Check.Same(expected, all.Count, $"seed {seed}: no memory of anything else");
            Check.Same(string.Join(",", Enumerable.Range(1, all.Count).Select(number => "m" + number)),
                string.Join(",", all.Select(memory => memory.Id).OrderBy(id => int.Parse(id[1..]))), $"seed {seed}: memories are numbered m1, m2 and on, with no gap");
        }
        // A family story is handed over by a starting state and never forms in a winter (StoryTests).
        Check.Same(string.Join(",", Weights().Keys.Where(key => !key.StartsWith("family-story.", StringComparison.Ordinal)).OrderBy(key => key, StringComparer.Ordinal)),
            string.Join(",", seen), "the bad winter can form every memory type of a harm at first hand in data/memories.json");
    }

    public static void AMemorySaysWhatHappenedAndWhatCouldHaveBeenDone()
    {
        // Carmen is harmed in the cold Reyes household, in a shortage: the cold could only have been moved.
        int seed = Seeds.Where(9, draw => draw("r5") <= 35 && draw("r4") > 35 && draw("r6") > 35);
        Simulation sim = Play.Start(seed);
        HarmReadout harm = Play.Winter(sim, "warm,cold,adequate", "r6").Harms.Single(one => one.Resident == "r5");
        Check.Same("shifted", harm.Avoidability, "the harm");
        MemoryReadout own = sim.Memories("r5").Single();
        Check.Same($"Carmen Reyes remembers {harm.Days} days of frostbite in the winter of year 9, and that it could only have been prevented by moving the cold to another household.", own.Line, "her own memory");
        MemoryReadout kin = sim.Memories("r4").Single();
        Check.Same($"Tomas Reyes remembers that Carmen Reyes had {harm.Days} days of frostbite in the winter of year 9, and that it could only have been prevented by moving the cold to another household.", kin.Line, "her household's memory");
        Check.That(own.Loyalty < kin.Loyalty && kin.Loyalty < 0, $"it costs her more than it costs them: {own.Loyalty} and {kin.Loyalty}");
        Check.Same("own-harm.shifted:-6,kin-harm.shifted:-3", $"{own.Type}:{own.Loyalty},{kin.Type}:{kin.Loyalty}", "the first tuning");

        // The same household with the apprentice place left empty and a draw the place alone decided: avoidable.
        seed = Seeds.Where(9, draw => draw("r5") > 35 && draw("r5") <= 45 && draw("r4") > 45 && draw("r6") > 45);
        sim = Play.Start(seed);
        harm = Play.Winter(sim, "warm,cold,adequate").Harms.Single(one => one.Resident == "r5");
        Check.Same($"Carmen Reyes remembers {harm.Days} days of frostbite in the winter of year 9, and that another choice at the Sealing would have prevented it.", sim.Memories("r5").Single().Line, "an avoidable harm, her own");
        Check.Same($"Nico Reyes remembers that Carmen Reyes had {harm.Days} days of frostbite in the winter of year 9, and that another choice at the Sealing would have prevented it.", sim.Memories("r6").Single().Line, "and her household's");
        Check.Same("own-harm.avoidable:-12,kin-harm.avoidable:-6", $"{sim.Memories("r5").Single().Type}:{sim.Memories("r5").Single().Loyalty},{sim.Memories("r6").Single().Type}:{sim.Memories("r6").Single().Loyalty}", "the first tuning");

        // Anton, frail, at adequate heat, with a draw that would have harmed him in the warm place too: forced.
        seed = Seeds.Where(9, draw => draw("r2") <= 15 && draw("r1") > 10 && draw("r3") > 10);
        sim = Play.Start(seed);
        harm = Play.Winter(sim, "adequate,cold,warm", "r6").Harms.Single(one => one.Resident == "r2");
        Check.Same($"Anton Brandt remembers {harm.Days} days of {harm.KindName} in the winter of year 9. No choice at the Sealing would have prevented it.", sim.Memories("r2").Single().Line, "a forced harm, his own");
        Check.Same($"Mila Brandt remembers that Anton Brandt had {harm.Days} days of {harm.KindName} in the winter of year 9. No choice at the Sealing would have prevented it.", sim.Memories("r3").Single().Line, "and his household's");
        Check.Same("0,0,,", $"{sim.Memories("r2").Single().Loyalty},{sim.Memories("r3").Single().Loyalty},{sim.Memories("r2").Single().About},{sim.Memories("r3").Single().About}", "it is remembered, costs no loyalty and is held against nobody");

        // Anton in the warm place with an apprentice at the Furnace: only his frailty is left. Unavoidable.
        seed = Seeds.Where(9, draw => draw("r2") <= 15 && draw("r1") > 10 && draw("r3") > 10);
        sim = Play.Start(seed);
        harm = Play.Winter(sim, "warm,cold,adequate", "r6").Harms.Single(one => one.Resident == "r2");
        Check.Same($"Anton Brandt remembers {harm.Days} days of winter fever in the winter of year 9. No decision of the Keeper's added to the risk.", sim.Memories("r2").Single().Line, "an unavoidable harm, his own");
        Check.Same($"Mila Brandt remembers that Anton Brandt had {harm.Days} days of winter fever in the winter of year 9. No decision of the Keeper's added to the risk.", sim.Memories("r3").Single().Line, "and his household's");
        Check.Same(0, sim.Memories("r2").Single().Loyalty + sim.Memories("r3").Single().Loyalty, "it costs no loyalty");
        WhyReadout why = sim.Why("r2");
        Check.Same("standing:78,expectation:2,own-harm.unavoidable:0", Parts(why), "the Why panel still lists the memory, with nothing against it");
    }

    /// <summary>Blame follows what the Keeper could have done: nothing for what no choice would have prevented, and most for what one easily would.</summary>
    public static void TheWeightsFollowWhatTheKeeperCouldHaveDone()
    {
        Dictionary<string, int> weights = Weights();
        Check.Same(12, weights.Count, "three kinds of harm memory, each with the four kinds of harm");
        foreach (string whose in new[] { "own-harm.", "kin-harm.", "family-story." })
        {
            Check.That(weights[whose + "avoidable"] < weights[whose + "shifted"], $"{whose}: an avoidable harm costs more than a shifted one");
            Check.That(weights[whose + "shifted"] < 0, $"{whose}: a shifted harm still costs loyalty");
            Check.Same(0, weights[whose + "forced"], $"{whose}: a forced harm costs none");
            Check.Same(0, weights[whose + "unavoidable"], $"{whose}: an unavoidable harm costs none");
        }
        Check.That(weights["own-harm.avoidable"] < weights["kin-harm.avoidable"] && weights["own-harm.shifted"] < weights["kin-harm.shifted"], "a harm of one's own costs more than a harm in the household");
    }

    public static void AMemoryCountsInProportionToItsStrength()
    {
        Check.Same(-12, Rules.MemoryLoyalty(-12, 100, false), "at full strength a memory counts in full");
        Check.Same(-6, Rules.MemoryLoyalty(-12, 50, false), "at half strength, half");
        Check.Same(-5, Rules.MemoryLoyalty(-12, 49, false), "part of a point is dropped, toward nothing");
        Check.Same(3, Rules.MemoryLoyalty(7, 50, false), "the same for a memory in the Keeper's favour");
        Check.Same(0, Rules.MemoryLoyalty(-12, 0, false), "a memory with no strength left counts for nothing");
        Check.Same(0, Rules.MemoryLoyalty(-12, 100, true), "a memory that was made right stays and costs nothing");
        Check.Same(100, Rules.FullStrength, "full strength");
    }

    /// <summary>A household compares itself with the best-treated household and with the Keeper's own (docs/DESIGN.md section 3).</summary>
    public static void HouseholdsCompareTheirHeat()
    {
        // The Keeper's household takes the warm place and the Reyes household goes cold.
        Simulation sim = Play.Start(2);
        Play.Winter(sim, "warm,cold,adequate", "r6");
        Check.Same("expectation:2", Fairness(sim, "r2"), "the Keeper's household was kept warm and expected adequate heat");
        Check.Same("best-treated:-6,keepers-own:-6,expectation:-2", Fairness(sim, "r5"), "the cold household, two levels below the best and below the Keeper's own");
        Check.Same("best-treated:-3,keepers-own:-3", Fairness(sim, "r7"), "the adequate household, one level below both, got what it expected");
        Check.Same(Fairness(sim, "r5"), Fairness(sim, "r4"), "everyone in a household makes the same comparison");
        WhyReadout carmen = sim.Why("r5");
        Check.Same("In year 9 the Brandt household was kept warm, the best any household had, and the Reyes household went cold.", carmen.Contributions[1].Line, "the best-treated line");
        Check.Same("In year 9 the Keeper's own household was kept warm, and the Reyes household went cold.", carmen.Contributions[2].Line, "the Keeper's own line");
        Check.Same("In year 9 the Reyes household expected adequate heat and went cold.", carmen.Contributions[3].Line, "the expectation line");
        Check.Same("Fairness,Fairness,Expectation", string.Join(",", carmen.Contributions.Skip(1).Take(3).Select(one => one.SourceName)), "the sources' names");
        Check.Same("e1,e1,e1", string.Join(",", carmen.Contributions.Skip(1).Take(3).Select(one => one.Event)), "the event behind all three is the Sealing");
        Check.Same("In year 9 the Brandt household expected adequate heat and was kept warm.", sim.Why("r2").Contributions[1].Line, "a household that got more than it expected");

        // The Keeper's household goes cold and the Lindqvist household takes the warm place.
        sim = Play.Start(2);
        Play.Winter(sim, "cold,adequate,warm", "r6");
        Check.Same("best-treated:-6,expectation:-2", Fairness(sim, "r2"), "the Keeper's own household, cold: it has nothing to say about itself");
        Check.Same("best-treated:-3,keepers-own:3", Fairness(sim, "r5"), "one level below the best and one above the Keeper's own");
        Check.Same("keepers-own:6,expectation:2", Fairness(sim, "r7"), "the best-treated household, two levels above the Keeper's own");
        Check.Same("In year 9 the Keeper's own household went cold, and the Reyes household had adequate heat.", sim.Why("r5").Contributions[2].Line, "a household that did better than the Keeper's own");
        Check.Same("In year 9 the Lindqvist household was kept warm, the best any household had, and the Brandt household went cold.", sim.Why("r2").Contributions[1].Line, "the best-treated household is named");

        // Two households share the best heat. The one that is not the Keeper's is named, so the two comparisons differ where they can.
        sim = Play.Start(2);
        Play.Winter(sim, "adequate,adequate,cold", "r6");
        Check.Same("", Fairness(sim, "r2"), "nothing to compare, and what was expected");
        Check.Same("", Fairness(sim, "r5"), "the same next door");
        Check.Same("best-treated:-3,keepers-own:-3,expectation:-2", Fairness(sim, "r7"), "the one cold household");
        Check.Same("In year 9 the Reyes household had adequate heat, the best any household had, and the Lindqvist household went cold.", sim.Why("r7").Contributions[1].Line, "the Reyes household is named as the best treated");

        // Everyone cold alike: nobody was treated better, so only the expectation is left.
        sim = Play.Start(2);
        Play.Winter(sim, "cold,cold,cold", "r6");
        foreach (string resident in new[] { "r2", "r5", "r7" }) Check.Same("expectation:-2", Fairness(sim, resident), $"{resident}: cold with everyone else");
    }

    /// <summary>docs/DESIGN.md section 3: unfairness counts more than discomfort.</summary>
    public static void UnfairnessCountsMoreThanDiscomfort()
    {
        Check.That(Rules.BestTreatedPoints > Rules.ExpectationPoints, "a level below the best-treated household costs more than a level below what was expected");
        Check.That(Rules.KeepersOwnPoints > Rules.ExpectationPoints, "and so does a level below the Keeper's own");

        // One household is a level below the best and has what it expected. Another town is cold alike, a level below what it expected.
        Town Three()
        {
            var town = new Town { Budget = 9 };
            town.Household(40, 30);
            town.Household(31, 32);
            town.Household(33, 34);
            return town;
        }
        Simulation unfair = Three().Start(1);
        Play.Winter(unfair, "adequate,warm,adequate", "r3");
        Simulation cold = Three().Start(1);
        Play.Winter(cold, "cold,cold,cold", "r3");
        Check.Same("best-treated:-3", Fairness(unfair, "r5"), "unfairness alone");
        Check.Same("expectation:-2", Fairness(cold, "r5"), "discomfort alone");
    }

    /// <summary>docs/DESIGN.md section 3: expectations stop rising at adequate.</summary>
    public static void ExpectationsStopRisingAtAdequate()
    {
        Check.Same(Heat.Cold, Rules.Expected(Heat.Cold), "a household that was cold expects to be cold");
        Check.Same(Heat.Adequate, Rules.Expected(Heat.Adequate), "a household that had adequate heat expects it again");
        Check.Same(Heat.Adequate, Rules.Expected(Heat.Warm), "a household that was kept warm expects adequate heat, never a warm place");

        Simulation Town(string keepers, string others, string none, string plan)
        {
            var town = new Town { Budget = 9 };
            town.LastWinter = keepers;
            town.Household(40, 30);
            town.LastWinter = others;
            town.Household(31, 32);
            town.LastWinter = none;
            town.Household(33, 34);
            Simulation sim = town.Start(1);
            Play.Winter(sim, plan, "r3");
            return sim;
        }
        string Expectation(Simulation sim, string resident) =>
            string.Join(",", sim.Why(resident).Contributions.Where(one => one.Source == "expectation").Select(one => one.Amount));

        Simulation sim = Town("warm", "cold", "", "adequate,adequate,adequate");
        Check.Same("", Expectation(sim, "r2"), "warm last winter and adequate now: as expected");
        Check.Same("2", Expectation(sim, "r3"), "cold last winter and adequate now: better than expected");
        Check.Same("In year 1 the House2 household expected to go cold and had adequate heat.", sim.Why("r3").Contributions.Single(one => one.Source == "expectation").Line, "the line");
        Check.Same("", Expectation(sim, "r5"), "a household with no winter behind it expects nothing");

        sim = Town("warm", "cold", "", "warm,cold,cold");
        Check.Same("2", Expectation(sim, "r2"), "warm again: still one better than the adequate heat they expected");
        Check.Same("", Expectation(sim, "r3"), "cold again: as expected");
        Check.Same("", Expectation(sim, "r5"), "and still no expectation for the third");
    }

    /// <summary>Ground rule 4: loyalty runs from 0 to 100, and a line named limit carries the difference.</summary>
    public static void LoyaltyStaysWithinItsLimits()
    {
        var low = new Town { Budget = 6, Loyalty = 3 };
        low.Household(40, 30);
        low.Household(31, 32);
        low.Household(33);
        Simulation sim = low.Start(low.SeedWhere(draw => draw("r3") > 35));
        Play.Winter(sim, "warm,cold,adequate", "r5");
        WhyReadout why = sim.Why("r3");
        Check.Same("standing:3,best-treated:-6,keepers-own:-6,expectation:-2,limit:11", Parts(why), "what would be 11 below nothing is held at 0");
        Check.Same(0, why.Total, "the total");
        Check.Same(-3, why.Moved, "it could only fall by the 3 there were");
        Check.Same("Loyalty cannot go below 0 or above 100.", why.Contributions[^1].Line, "the limit's line");
        Check.Same("Limit", why.Contributions[^1].SourceName, "its name");
        Check.Same(0, sim.Residents().Single(one => one.Id == "r3").Loyalty, "the Residents readout agrees");

        var high = new Town { Budget = 6, Loyalty = 99 };
        high.Household(40, 30);
        high.Household(31, 32);
        high.Household(33);
        sim = high.Start(1);
        Play.Winter(sim, "cold,warm,adequate", "r5");
        why = sim.Why("r3");
        Check.Same("standing:99,keepers-own:6,expectation:2,limit:-7", Parts(why), "what would be 7 above the most is held at 100");
        Check.Same(100, why.Total, "the total");
        Check.Same("Person3's loyalty to the Keeper is 100. It was 99 at the start of year 1 and has risen by 1.", why.Line, "the summary counts what it really rose by");
        Check.That(sim.Why("r5").Contributions.All(one => one.Source != "limit"), "a loyalty inside the limits has no limit line");
    }

    public static void TheSummarySaysWhichWayLoyaltyMoved()
    {
        int seed = Seeds.Where(9, draw => draw("r5") <= 35 && draw("r4") > 35 && draw("r6") > 35 && draw("r7") > 10 && draw("r8") > 35);
        Simulation sim = Play.Start(seed);
        Check.Same("Carmen Reyes's loyalty to the Keeper is 48, the same as at the start of year 9.", sim.Why("r5").Line, "before the winter");
        Check.Same("Where Carmen Reyes stood at the start of year 9.", sim.Why("r5").Contributions[0].Line, "the first line is where she stood");
        Check.Same("Before", sim.Why("r5").Contributions[0].SourceName, "its name");
        Play.Winter(sim, "warm,cold,adequate", "r6");
        WhyReadout why = sim.Why("r5");
        Check.Same("standing:48,best-treated:-6,keepers-own:-6,expectation:-2,own-harm.shifted:-6", Parts(why), "everything behind Carmen's loyalty, in the order it happened");
        Check.Same("Carmen Reyes's loyalty to the Keeper is 28. It was 48 at the start of year 9 and has fallen by 20.", why.Line, "after it");
        Check.Same("48,28,-20", $"{why.Standing},{why.Total},{why.Moved}", "the numbers");
        Check.Same(sim.Memories("r5").Single().Id, why.Contributions[^1].Memory, "the memory's part names the memory");
        Check.Same(sim.Memories("r5").Single().Line, why.Contributions[^1].Line, "and carries its line");
        Check.Same("Memory", why.Contributions[^1].SourceName, "its name");
        Check.Same("standing:66,best-treated:-3,keepers-own:-3", Parts(sim.Why("r7")), "Hanna, unharmed in the adequate household");

        sim = Play.Start(seed);
        Play.Winter(sim, "cold,adequate,warm", "r6");
        Check.Same("Hanna Lindqvist's loyalty to the Keeper is 74. It was 66 at the start of year 9 and has risen by 8.", sim.Why("r7").Line, "a loyalty that rose");
    }

    /// <summary>docs/CONTRACT.md: one event changes one resident's loyalty once.</summary>
    public static void OneEventMovesAResidentOnce()
    {
        for (int seed = 1; seed <= 150; seed++)
        {
            Simulation sim = Play.Start(seed);
            Play.Winter(sim, Plans[seed % Plans.Length], seed % 2 == 0 ? "r6" : "none");
            foreach (ResidentReadout resident in sim.Residents())
            {
                var memories = sim.Memories(resident.Id).Select(memory => memory.Event).ToList();
                Check.Same(memories.Count, memories.Distinct().Count(), $"seed {seed}, {resident.Id}: one memory of one event");
                var parts = sim.Why(resident.Id).Contributions.Where(one => one.Event != "").Select(one => $"{one.Event} {one.Kind}").ToList();
                Check.Same(parts.Count, parts.Distinct().Count(), $"seed {seed}, {resident.Id}: one change for one event and kind");
                var memoryParts = sim.Why(resident.Id).Contributions.Where(one => one.Source == "memory").Select(one => one.Event).ToList();
                Check.Same(memoryParts.Count, memoryParts.Distinct().Count(), $"seed {seed}, {resident.Id}: one memory part for one event");
            }
        }

        // And the rule itself: a second memory of the same event, or a second change of the same kind, is refused and changes nothing.
        var state = new State(GameData.BuiltIn.Scenario(Play.BadWinter)!, 1);
        ResidentState carmen = state.Resident("r5")!;
        Check.That(Bonds.Remember(state, "r5", "own-harm.avoidable", "e7", "r5", "r1", -12), "the first memory of an event forms");
        string once = state.CanonicalText();
        Check.Same(36, Bonds.Loyalty(state, carmen), "and counts");
        Check.That(!Bonds.Remember(state, "r5", "kin-harm.shifted", "e7", "r4", "r1", -3), "a second memory of the same event is refused");
        Check.Same(once, state.CanonicalText(), "and changes nothing, the memory counter included");
        Check.That(Bonds.Remember(state, "r4", "kin-harm.avoidable", "e7", "r5", "r1", -6), "another resident can remember the same event");
        Check.That(Bonds.Remember(state, "r5", "own-harm.avoidable", "e8", "r5", "r1", -12), "and the same resident another event");
        Check.Same("m1,m2,m3", string.Join(",", state.Memories.Select(memory => memory.Id)), "each takes the next ID");

        Check.That(Bonds.Change(state, "r5", Bonds.Comparison, Bonds.BestTreated, "e1", -6, "h2", Heat.Cold, "h1", Heat.Warm, "", ""), "the first change of a kind is recorded");
        once = state.CanonicalText();
        Check.That(!Bonds.Change(state, "r5", Bonds.Comparison, Bonds.BestTreated, "e1", -3, "h2", Heat.Cold, "h3", Heat.Adequate, "", ""), "a second of the same kind for the same event is refused");
        Check.That(!Bonds.Change(state, "r5", Bonds.Comparison, Bonds.KeepersOwn, "e1", 0, "h2", Heat.Cold, "h1", Heat.Cold, "", ""), "a change of nothing is not recorded");
        Check.Same(once, state.CanonicalText(), "and neither changes anything");
        Check.That(Bonds.Change(state, "r5", Bonds.Comparison, Bonds.KeepersOwn, "e1", -6, "h2", Heat.Cold, "h1", Heat.Warm, "", ""), "another kind for the same event is its own change");
        Check.Same(48 - 12 - 12 - 6 - 6, Bonds.Loyalty(state, carmen), "everything recorded counts once");
    }

    /// <summary>The checksum is taken over memories and loyalty, so a replay that remembered differently would not match.</summary>
    public static void MemoriesAndLoyaltyAreInTheChecksum()
    {
        int seed = Seeds.Where(9, draw => draw("r5") <= 35);
        Simulation sim = Play.Start(seed);
        Check.That(sim.CanonicalText().Contains("\nresident r5 age=50 household=h2 standing=48 loyalty=48 "), "a resident's line holds where they stood and their loyalty now");
        Check.That(sim.CanonicalText().Contains("\nresident r1 age=41 household=h1 standing=- loyalty=- "), "the Keeper has neither");
        Check.That(sim.CanonicalText().Contains("\ncounter event=1\ncounter memory=1\n"), "both counters start at 1");
        Play.Heat(sim, "warm,cold,adequate");
        Play.Accepted(sim.SealDoors(), "SealDoors");
        Check.That(sim.CanonicalText().Contains("\nsealing e1 year=9 keeper=r1 engineer=r4 levels=h1:warm,h2:cold,h3:adequate apprentice=- refused=-\n"), "the Sealing is an event");
        Check.That(sim.CanonicalText().Contains("\ncounter event=2\n"), "and took the first event ID");
        Play.Accepted(sim.ResolveWinter(), "ResolveWinter");
        string text = sim.CanonicalText();
        MemoryReadout memory = sim.Memories("r5").Single(one => one.Victim == "r5");
        Check.That(text.Contains($"\nmemory {memory.Id} holder=r5 type={memory.Type} year=9 event={memory.Event} victim=r5 about=r1 weight={memory.Loyalty} strength=100 secondhand=no made-right=no\n"), "a memory is written out in full: " + text);
        Check.That(text.Contains("\nloyalty-change resident=r5 source=comparison kind=best-treated event=e1 year=9 amount=-6 household=h2 level=cold other=h1 other-level=warm item=- toward=r1 promise=-\n"), "a comparison is written out in full: " + text);
        Check.That(text.Contains("\nloyalty-change resident=r5 source=expectation kind=expectation event=e1 year=9 amount=-2 household=h2 level=cold other=- other-level=adequate item=- toward=r1 promise=-\n"), "and an expectation");
        Check.That(text.Contains($" standing=48 loyalty={sim.Why("r5").Total} "), "the resident's line follows their loyalty");
        Check.That(text.Contains($"\ncounter memory={sim.Residents().Sum(resident => sim.Memories(resident.Id).Count) + 1}\n"), "the memory counter moved on");

        // Anything that changes a memory or a loyalty changes the text the checksum is taken over.
        var state = new State(GameData.BuiltIn.Scenario(Play.BadWinter)!, 1);
        string empty = state.CanonicalText();
        Bonds.Remember(state, "r5", "own-harm.forced", "e2", "r5", "", 0);
        string remembered = state.CanonicalText();
        Check.That(empty != remembered, "a memory that costs nothing still changes the state");
        Bonds.Change(state, "r7", Bonds.Expectation, Bonds.Expectation, "e1", 2, "h3", Heat.Warm, "", Heat.Adequate, "", "");
        Check.That(remembered != state.CanonicalText(), "and so does a change to loyalty");
    }

    /// <summary>Memory types live in a data file, and the file is checked before any run starts, as the templates are.</summary>
    public static void TheMemoryTypesFileIsCheckedBeforePlay()
    {
        RefusedMemories(text => text.Replace("\"own-harm.shifted\": { \"loyalty\": -6 },", ""), "data/memories.json: the memory type own-harm.shifted is missing.");
        RefusedMemories(text => text.Replace("kin-harm.forced", "kin-harm.forgiven"), "data/memories.json: kin-harm.forgiven is not a memory type the simulation asks for.");
        RefusedMemories(text => text.Replace("-12", "-12.5"), "data/memories.json: own-harm.avoidable: loyalty must be a whole number from -100 to 100.");
        RefusedMemories(text => text.Replace("-12", "-101"), "data/memories.json: own-harm.avoidable: loyalty must be a whole number from -100 to 100.");
        RefusedMemories(text => text.Replace("-12", "\"a lot\""), "data/memories.json: own-harm.avoidable: loyalty must be a whole number from -100 to 100.");
        RefusedMemories(text => text.Replace("{ \"loyalty\": -12 }", "-12"), "data/memories.json: own-harm.avoidable must be an object with a loyalty.");
        RefusedMemories(text => text.Replace("\"kin-harm.avoidable\"", "\"own-harm.avoidable\""), "data/memories.json: own-harm.avoidable appears twice.");
        RefusedMemories(text => "[]", "data/memories.json: it must be one JSON object.");
        RefusedMemories(text => null, "data/memories.json is missing.");

        // The weights can be retuned in the file alone. The data version follows, so an old record is refused instead of replaying wrongly.
        GameData retuned = GameData.FromFiles(MemoryFiles(text => text.Replace("-12", "-20"))!);
        Check.That(retuned.Version != GameData.BuiltIn.Version, "a retuned weight changes the data version");
        int seed = Seeds.Where(9, draw => draw("r5") > 35 && draw("r5") <= 45);
        var sim = new Simulation(retuned);
        Play.Accepted(sim.StartRun(Play.BadWinter, seed), "StartRun");
        Play.Winter(sim, "warm,cold,adequate");
        Check.Same("own-harm.avoidable:-20", string.Join(",", sim.Memories("r5").Where(memory => memory.Victim == "r5").Select(memory => $"{memory.Type}:{memory.Loyalty}")), "and the memory weighs what the file now says");
    }

    // ----------------------------------------------------------------- helpers

    private static void AddsUp(Simulation sim, string when)
    {
        foreach (ResidentReadout resident in sim.Residents())
        {
            WhyReadout why = sim.Why(resident.Id);
            Check.That(why.Found && why.Resident == resident.Id, $"{when}, {resident.Id}: the Why is theirs");
            Check.Same(resident.Post != "keeper", why.HasLoyalty, $"{when}, {resident.Id}: everyone but the Keeper has a loyalty");
            if (!why.HasLoyalty)
            {
                Check.That(resident.Loyalty is null && why.Contributions.Count == 0, $"{when}, {resident.Id}: the Keeper has no loyalty and no parts");
                continue;
            }
            Check.Same(why.Total, why.Contributions.Sum(one => one.Amount), $"{when}, {resident.Id}: the contributions add up to the total");
            Check.Same(resident.Loyalty, why.Total, $"{when}, {resident.Id}: the total is the loyalty the Residents readout shows");
            Check.That(why.Total >= 0 && why.Total <= 100, $"{when}, {resident.Id}: loyalty runs from 0 to 100, and is {why.Total}");
            Check.Same(why.Total - why.Standing, why.Moved, $"{when}, {resident.Id}: how far it moved");
            Check.Same("standing", why.Contributions[0].Source, $"{when}, {resident.Id}: the first part is where they stood");
            Check.Same(why.Standing, why.Contributions[0].Amount, $"{when}, {resident.Id}: and its amount");
            Check.Same(1, why.Contributions.Count(one => one.Source == "standing"), $"{when}, {resident.Id}: listed once");
            foreach (ContributionReadout part in why.Contributions)
            {
                Check.That(part.Line.EndsWith('.') && part.SourceName.Length > 0, $"{when}, {resident.Id}: every part has its line and its source's name");
                Check.Same(part.Source == "memory", part.Memory != "", $"{when}, {resident.Id}: a part names a memory exactly when it comes from one");
            }
            // Every memory is listed, whatever it weighs, with the amount the Memories readout gives it.
            Check.Same(string.Join(",", sim.Memories(resident.Id).Select(memory => $"{memory.Id}:{memory.Loyalty}")),
                string.Join(",", why.Contributions.Where(one => one.Source == "memory").Select(one => $"{one.Memory}:{one.Amount}")),
                $"{when}, {resident.Id}: the memory parts are the resident's memories");
        }
    }

    /// <summary>A Why written short: each part's kind and amount.</summary>
    private static string Parts(WhyReadout why) => string.Join(",", why.Contributions.Select(one => $"{one.Kind}:{one.Amount}"));

    /// <summary>The parts that come from comparing heat and from expectation, leaving out memories of harm.</summary>
    private static string Fairness(Simulation sim, string resident) => string.Join(",",
        sim.Why(resident).Contributions.Where(one => one.Source is "comparison" or "expectation").Select(one => $"{one.Kind}:{one.Amount}"));

    /// <summary>The weights in the built-in data/memories.json, read here straight from the file.</summary>
    private static Dictionary<string, int> Weights()
    {
        string file = GameData.BuiltInFiles().Single(one => one.Name == "data/memories.json").Text;
        using JsonDocument document = JsonDocument.Parse(file);
        return document.RootElement.EnumerateObject().ToDictionary(one => one.Name, one => one.Value.GetProperty("loyalty").GetInt32());
    }

    /// <summary>The built-in files with the memory types file changed, or taken away when the change gives null.</summary>
    private static List<(string Name, string Text)> MemoryFiles(Func<string, string?> change)
    {
        var files = new List<(string Name, string Text)>();
        foreach ((string name, string text) in GameData.BuiltInFiles())
        {
            if (name != "data/memories.json")
            {
                files.Add((name, text));
                continue;
            }
            Check.That(change(text) != text, "the test's change to data/memories.json changed nothing");
            if (change(text) is string changed) files.Add((name, changed));
        }
        return files;
    }

    private static void RefusedMemories(Func<string, string?> change, string expected)
    {
        string? problem = null;
        try
        {
            GameData.FromFiles(MemoryFiles(change));
        }
        catch (InvalidDataException refused)
        {
            problem = refused.Message;
        }
        Check.That(problem is not null, $"memory types that should be refused ({expected}) were accepted");
        Check.That(problem!.StartsWith(expected, StringComparison.Ordinal) || problem.Contains(expected), $"the message should say \"{expected}\", and says: {problem}");
    }
}
