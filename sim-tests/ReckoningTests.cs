using InheritTheWinter.Sim;

namespace InheritTheWinter.SimTests;

/// <summary>
/// The Reckoning (docs/CONTRACT.md, "Agenda item", "Agenda slot", "Answers" and "Promise"): which demands a winter gives rise to, who speaks
/// and who backs, which demands get a slot, what grant, promise and refuse do, the promise ledger and closing the meeting.
/// </summary>
public static class ReckoningTests
{
    private static readonly string[] Plans =
    {
        "warm,cold,adequate", "adequate,warm,cold", "cold,adequate,warm", "cold,cold,cold", "adequate,adequate,cold", "adequate,cold,warm",
    };

    private static readonly string[] Answers = { Play.Grant, Play.Promise, Play.Refuse };

    // ------------------------------------------------------------------ the agenda

    /// <summary>
    /// The checks docs/DESIGN.md section 8 asks of every agenda: every item has a cause, no agenda holds the same
    /// demand twice, none exceeds its slots, and no demand is impossible to meet. Here on 1,800 bad winters.
    /// </summary>
    public static void EveryAgendaKeepsItsRules()
    {
        int items = 0, empty = 0;
        for (int seed = 1; seed <= 300; seed++)
        {
            foreach (string plan in Plans)
            {
                string apprentice = seed % 3 == 0 ? "r6" : "none";
                Simulation sim = Play.Start(seed);
                WinterReportReadout report = Play.Winter(sim, plan, apprentice);
                AgendaReadout agenda = sim.Agenda();
                string where = $"seed {seed}, {plan}";
                IReadOnlyList<ResidentReadout> residents = sim.Residents();
                Check.That(agenda.Set && !agenda.Closed && agenda.Year == 9, $"{where}: the agenda is set for year 9 and open");
                Check.Same(3, agenda.Slots, $"{where}: Step 0 has three slots");
                Check.That(agenda.Items.Count <= agenda.Slots, $"{where}: no agenda exceeds its slots");
                Check.Same(agenda.Items.Count, agenda.Unanswered, $"{where}: nothing is answered yet");
                Check.Same(Math.Min(agenda.Slots, agenda.Items.Count + agenda.WithoutSlot.Count), agenda.Items.Count, $"{where}: every slot is used before a demand goes without one");
                Check.That(agenda.WithoutSlot.All(item => item.Slot == 0 && item.SlotReason == "no-slot-left" && item.Rank >= agenda.Slots),
                    $"{where}: a demand without a slot ranks below every demand with one");
                if (agenda.Items.Count == 0) empty++;

                var all = agenda.Items.Concat(agenda.WithoutSlot).ToList();
                Check.Same(all.Count, all.Select(item => item.Demand + "/" + item.Household).Distinct().Count(), $"{where}: no agenda holds the same demand twice");
                Check.Same(string.Join(",", Enumerable.Range(1, agenda.Items.Count)), string.Join(",", agenda.Items.Select(item => item.Slot)), $"{where}: the items come in slot order");
                for (int at = 0; at < agenda.Items.Count; at++)
                {
                    AgendaItemReadout item = agenda.Items[at];
                    items++;
                    Check.Same(at == 0 ? "most-severe-unresolved" : "backing", item.SlotReason, $"{where}, {item.Id}: why it has its slot");
                    Check.That(item.Severity >= agenda.Items.Max(other => other.Severity) || at > 0, $"{where}: the reserved slot holds the most severe grievance");
                    if (at > 1) Check.That(agenda.Items[at - 1].Backing >= item.Backing, $"{where}: the other slots go by backing");
                    Check.Same("grievance", item.Kind, $"{where}, {item.Id}: the kind");
                    Check.Same(10, item.DueYear, $"{where}, {item.Id}: what is asked for is due next year");

                    // Every item has a cause: harms the Keeper could have prevented or moved, each with a decision behind it.
                    Check.That(item.Harms.Count > 0, $"{where}, {item.Id}: an item has a harm behind it");
                    Check.That(item.Harms.All(harm => harm.Avoidability is "avoidable" or "shifted" && harm.DecisionLinks.Count > 0),
                        $"{where}, {item.Id}: every harm behind an item has a decision among its causes");
                    Check.Same(item.Harms.Any(harm => harm.Avoidability == "avoidable") ? "the-choice" : "who-bore-it", item.Ground, $"{where}, {item.Id}: what the grievance is about");
                    Check.Same(item.Harms.Max(harm => harm.Days), item.Severity, $"{where}, {item.Id}: the severity is the longest harm");
                    Check.Same(item.Severity, item.Harms.Single(harm => harm.Event == item.LeadEvent).Days, $"{where}, {item.Id}: and the lead event is that harm");

                    // Speaker and backers: old enough, never the Keeper, each counted once.
                    var supporters = item.Backers.Select(backer => backer.Resident).Prepend(item.Speaker).ToList();
                    Check.Same(supporters.Count, supporters.Distinct().Count(), $"{where}, {item.Id}: each supporter counts once");
                    Check.Same(supporters.Count, item.Backing, $"{where}, {item.Id}: the backing counts the speaker and the backers");
                    Check.That(supporters.All(id => residents.Single(one => one.Id == id) is { Post: not "keeper", Age: >= 14 }),
                        $"{where}, {item.Id}: everyone behind a demand can speak, and the Keeper never backs");
                    Check.That(item.Backers.All(backer => backer.Ground is "household" or "shared-sealing"), $"{where}, {item.Id}: a backer's ground is one of two");
                    string home = residents.Single(one => one.Id == item.Speaker).Household;
                    Check.That(item.Backers.All(backer => (residents.Single(one => one.Id == backer.Resident).Household == home) == (backer.Ground == "household")),
                        $"{where}, {item.Id}: the household ground is for the speaker's household and nobody else");
                    foreach (string line in new[] { item.Line, item.DemandLine, item.SlotLine }.Concat(item.Backers.Select(backer => backer.Line)))
                    {
                        Play.Finished(line, $"{where}, {item.Id}");
                        Check.That(line.EndsWith('.'), $"{where}, {item.Id}: a line ends its sentence: {line}");
                    }
                    Check.Same("", item.Answer + item.AnswerLine + item.Promise, $"{where}, {item.Id}: unanswered");

                    // No demand is impossible to meet: on the same winter played again, this item alone can be granted.
                    Simulation again = Play.Start(seed);
                    Play.Winter(again, plan, apprentice);
                    Play.Accepted(again.AnswerItem(item.Id, Play.Grant), $"{where}: granting {item.Id} alone");
                }

                // Every harm the Keeper could have prevented or moved is behind exactly one demand, and no other harm is behind any.
                foreach (HarmReadout harm in report.Harms)
                {
                    int cited = all.Count(item => item.Harms.Any(one => one.Event == harm.Event));
                    Check.Same(harm.Avoidability is "avoidable" or "shifted" ? 1 : 0, cited, $"{where}: how many demands cite the {harm.Avoidability} harm {harm.Event}");
                }
            }
        }
        Check.That(items > 1000, $"1,800 winters should bring plenty of demands, and brought {items}");
        Check.That(empty > 100, $"and plenty of empty agendas, which are allowed: {empty}");
    }

    /// <summary>A harm asks for the remedy of the decision that added the most to it: more heat, or an apprentice at the Furnace.</summary>
    public static void TheRemedyAnswersTheDecisionThatAddedMost()
    {
        // A hardy resident harmed in a cold household asks for adequate heat.
        Town town = ThreeHouseholds(6, 30, 33);
        Simulation sim = town.Start(town.SeedWhere(draw => draw("r3") <= 35 && draw("r4") > 35));
        Play.Winter(sim, "adequate,cold,adequate", "r5");
        AgendaItemReadout item = sim.Agenda().Items.Single();
        Check.Same("heat,h2,adequate,2,the-choice,r3", $"{item.Demand},{item.Household},{item.Level},{item.DueYear},{item.Ground},{item.Speaker}", "a cold household asks for adequate heat next winter");
        Check.Same("Person3 speaks for the House2 household, which went cold this winter. Person3 came to harm, and another choice at the Sealing would have prevented it. "
            + "Person3 asks for at least adequate heat for the House2 household in the winter of year 2.", item.Line, "what the speaker says");
        Check.Same("Asked for: at least adequate heat for the House2 household in the winter of year 2.", item.DemandLine, "the demand's line");
        Check.Same("The reserved slot. This is the most severe grievance not yet put right: " + item.Severity + " days of harm.", item.SlotLine, "the slot's line");
        Check.Same("r4:household:Person4 stands with Person3 as one of the House2 household.",
            string.Join(",", item.Backers.Select(backer => $"{backer.Resident}:{backer.Ground}:{backer.Line}")), "the rest of the household stands behind it");

        // A frail resident harmed at adequate heat asks for the warm place.
        town = ThreeHouseholds(7, 70, 30);
        sim = town.Start(town.SeedWhere(draw => draw("r3") > 15 && draw("r3") <= 25));
        Play.Winter(sim, "adequate,adequate,adequate", "r5");
        item = sim.Agenda().Items.Single();
        Check.Same("heat,h2,warm,the-choice,r3", $"{item.Demand},{item.Household},{item.Level},{item.Ground},{item.Speaker}", "a frail resident at adequate heat asks for the warm place");
        Check.That(item.Line.Contains("which had adequate heat this winter") && item.Line.EndsWith("asks for a warm place beside the Furnace for the House2 household in the winter of year 2."), "and says so: " + item.Line);

        // A hardy resident at adequate heat can only have been harmed by the Furnace, and asks for an apprentice there.
        sim = town.Start(town.SeedWhere(draw => draw("r5") <= 10 && draw("r1") > 10 && draw("r2") > 10 && draw("r3") > 35 && draw("r4") > 10 && draw("r6") > 10));
        Play.Winter(sim, "adequate,adequate,adequate", "none");
        item = sim.Agenda().Items.Single();
        Check.Same("apprentice-place,,,2,the-choice,r5", $"{item.Demand},{item.Household},{item.Level},{item.DueYear},{item.Ground},{item.Speaker}", "a Furnace fault after a warning asks for the place to be filled");
        Check.Same("Person5 speaks about the Furnace. Person5 came to harm this winter. The forecast warned that Person2 would have no apprentice, and the place stood empty. "
            + "Person5 asks that the apprentice place be filled by the Sealing of year 2.", item.Line, "what the speaker says");
        Check.Same("Asked for: the apprentice place at the Furnace filled by the Sealing of year 2.", item.DemandLine, "the demand's line");

        // Heat and the Furnace added the same to this frail resident's risk, and heat comes first.
        int tied = town.SeedWhere(draw => draw("r3") > 25 && draw("r3") <= 35 && draw("r1") > 10 && draw("r2") > 10 && draw("r4") > 10 && draw("r5") > 10 && draw("r6") > 10);
        sim = town.Start(tied);
        Play.Winter(sim, "adequate,adequate,adequate", "none");
        Check.Same("heat,warm", $"{sim.Agenda().Items.Single().Demand},{sim.Agenda().Items.Single().Level}", "of two decisions that added the same, heat is the one answered");

        // With no warm place anywhere, a warm place is a remedy nobody could give, so the same harm asks about the Furnace.
        Town noWarmPlace = ThreeHouseholds(7, 70, 30);
        noWarmPlace.WarmPlaces = 0;
        sim = noWarmPlace.Start(tied);
        HarmReadout harm = Play.Winter(sim, "adequate,adequate,adequate", "none").Harms.Single();
        Check.Same("r3,avoidable", $"{harm.Resident},{harm.Avoidability}", "the same harm, still avoidable by filling the place");
        Check.Same("apprentice-place", sim.Agenda().Items.Single().Demand, "a remedy nobody could give is passed over");
    }

    public static void HarmsThatAskForTheSameRemedyShareOneDemand()
    {
        var town = new Town { Budget = 6 };
        town.Household(40, 30);
        town.Household(30, 33, 20);
        town.Household(25, 26);
        Simulation sim = town.Start(town.SeedWhere(draw => draw("r3") <= 35 && draw("r4") < draw("r3") && draw("r5") > 35));
        WinterReportReadout report = Play.Winter(sim, "adequate,cold,adequate", "r6");
        Check.Same("r3,r4", string.Join(",", report.Harms.Select(harm => harm.Resident)), "two of the cold household are harmed");
        AgendaReadout agenda = sim.Agenda();
        AgendaItemReadout item = agenda.Items.Single();
        Check.Same("Demands before the Reckoning: 1. Waiting for an answer: 1.", agenda.Line, "the agenda's line");
        Check.Same("r3,r4", string.Join(",", item.Harms.Select(harm => harm.Resident)), "one demand cites both harms, in the order they were recorded");
        Check.Same(report.Harms[1].Event, item.LeadEvent, "the longer harm leads");
        Check.Same(report.Harms[1].Days, item.Severity, "and gives the severity");
        Check.Same("r4", item.Speaker, "the resident with the longer harm speaks");
        Check.Same("r3,r5", string.Join(",", item.Backers.Select(backer => backer.Resident)), "and the others back, the second victim once");
        Check.Same(3, item.Backing, "three stand behind it");
        Check.That(item.Line.Contains("Person3 and Person4 came to harm"), "the line names both: " + item.Line);
    }

    /// <summary>A child cannot bring a demand and the Keeper brings none, so the eldest of the household speaks for them.</summary>
    public static void SomeoneOldEnoughSpeaksForAChildAndForTheKeeper()
    {
        var town = new Town { Budget = 6 };
        town.Household(40, 30);
        town.Household(30, 45, 10);
        town.Household(25, 26);
        Simulation sim = town.Start(town.SeedWhere(draw => draw("r5") <= 35 && draw("r3") > 35 && draw("r4") > 35));
        Play.Winter(sim, "adequate,cold,adequate", "r6");
        AgendaItemReadout item = sim.Agenda().Items.Single();
        Check.Same("r5", item.Harms.Single().Resident, "the child is the one harmed");
        Check.Same("r4", item.Speaker, "the eldest of the household speaks for the child");
        Check.Same("r3", string.Join(",", item.Backers.Select(backer => backer.Resident)), "the other adult backs, and the child, at 10, does not");

        // The Keeper is harmed in the Keeper's own cold household. The Keeper answers demands and brings none.
        sim = town.Start(town.SeedWhere(draw => draw("r1") <= 35 && draw("r2") > 35));
        HarmReadout harm = Play.Winter(sim, "cold,adequate,adequate", "r6").Harms.Single();
        Check.Same("r1,avoidable", $"{harm.Resident},{harm.Avoidability}", "the Keeper's own harm");
        item = sim.Agenda().Items.Single();
        Check.Same("r2,h1,0", $"{item.Speaker},{item.Household},{item.Backers.Count}", "the Keeper's household speaks, and the Keeper does not back it");

        // A household of the Keeper and a child has nobody to bring the demand, so none is brought.
        var alone = new Town { Budget = 6, Engineer = "r3" };
        alone.Household(40, 10);
        alone.Household(30, 31);
        sim = alone.Start(alone.SeedWhere(draw => draw("r2") <= 35 && draw("r1") > 35));
        harm = Play.Winter(sim, "cold,adequate", "r4").Harms.Single();
        Check.Same("r2,avoidable", $"{harm.Resident},{harm.Avoidability}", "the child's harm could have been prevented");
        AgendaReadout agenda = sim.Agenda();
        Check.Same(0, agenda.Items.Count + agenda.WithoutSlot.Count, "and nobody is old enough to bring it");
        Check.Same("Nobody brings a demand to this Reckoning.", agenda.Line, "an empty agenda says so");
    }

    /// <summary>
    /// A household the same Sealing harmed backs another household's demand, unless that demand comes at its own
    /// expense: two households that both want the one warm place do not back each other.
    /// </summary>
    public static void HouseholdsBackEachOtherUnlessTheirRemediesConflict()
    {
        // The second household went cold and asks for adequate heat. The third had adequate heat and asks for the warm place. Both fit.
        Town town = ThreeHouseholds(7, 30, 33, 70, 28);
        Simulation sim = town.Start(town.SeedWhere(draw => draw("r3") <= 35 && draw("r4") > 35 && draw("r5") > 15 && draw("r5") <= 25));
        Play.Winter(sim, "warm,cold,adequate", "r4");
        AgendaReadout agenda = sim.Agenda();
        Check.Same("a1:heat:h2:adequate,a2:heat:h3:warm", string.Join(",", agenda.Items.OrderBy(item => item.Id).Select(item => $"{item.Id}:{item.Demand}:{item.Household}:{item.Level}")), "two demands that can both be met");
        AgendaItemReadout cold = agenda.Items.Single(item => item.Id == "a1");
        AgendaItemReadout frail = agenda.Items.Single(item => item.Id == "a2");
        Check.Same("r4:household,r5:shared-sealing,r6:shared-sealing", string.Join(",", cold.Backers.Select(backer => $"{backer.Resident}:{backer.Ground}")), "the other harmed household backs the cold household");
        Check.Same("r3:shared-sealing,r4:shared-sealing,r6:household", string.Join(",", frail.Backers.Select(backer => $"{backer.Resident}:{backer.Ground}")), "and is backed in turn");
        Check.Same("Person5 stands with Person3, because the same Sealing harmed the House3 household too.",
            cold.Backers.Single(backer => backer.Resident == "r5").Line, "the reason is shown");
        Check.That(agenda.Items.All(item => item.Backers.All(backer => backer.Resident is not ("r1" or "r2"))), "the unharmed household backs nobody, and the Keeper never does");

        // Two households with a frail member each, and one warm place: each asks for it, and neither backs the other.
        town = ThreeHouseholds(9, 70, 30, 70, 28);
        sim = town.Start(town.SeedWhere(draw => draw("r3") > 15 && draw("r3") <= 25 && draw("r5") > 15 && draw("r5") <= 25));
        Play.Winter(sim, "adequate,adequate,adequate", "r4");
        agenda = sim.Agenda();
        Check.Same("heat:h2:warm:r4:household,heat:h3:warm:r6:household",
            string.Join(",", agenda.Items.OrderBy(item => item.Id).Select(item => $"{item.Demand}:{item.Household}:{item.Level}:" + string.Join("+", item.Backers.Select(backer => $"{backer.Resident}:{backer.Ground}")))),
            "both want the one warm place, so each is backed by its own household alone");

        // And the Keeper cannot grant both: the first grant is a commitment the second would break.
        Play.Accepted(sim.AnswerItem("a1", Play.Grant), "granting the first warm place");
        CommandResult second = sim.AnswerItem("a2", Play.Grant);
        Play.Rejected(second, "grant-impossible", "granting the one warm place twice");
        Check.Same("That cannot be granted. With what is already granted it would take 2 warm places beside the Furnace, and the number of warm places is 1.", second.Line, "the line says what runs out");
        Play.Accepted(sim.AnswerItem("a2", Play.Promise), "a promise is still the Keeper's to make");
    }

    /// <summary>
    /// Four demands for three slots. The first slot is kept for the most severe grievance, which here has the least
    /// support. The others go by backing, then by severity, then by ID, and the demand left over is listed with the reason.
    /// </summary>
    public static void TheReservedSlotGoesToTheMostSevereAndTheRestGoByBacking()
    {
        // Heat for one household only, and the Keeper's has it. Whoever else were given it, the Keeper's would go cold,
        // so no two demands can be met together and no household backs another.
        var town = new Town { Budget = 3 };
        town.Household(40, 30);
        town.Household(30, 31, 32);
        town.Household(33, 34, 35);
        town.Household(36, 37);
        town.Household(38);
        Simulation sim = town.Start(town.SeedWhere(draw =>
            draw("r11") < draw("r6") && draw("r6") < draw("r3") && draw("r3") <= 35 && draw("r9") <= 35 && draw("r9") > draw("r11")
            && draw("r4") > 35 && draw("r5") > 35 && draw("r7") > 35 && draw("r8") > 35 && draw("r10") > 35));
        Play.Winter(sim, "adequate,cold,cold,cold,cold", "r3");
        AgendaReadout agenda = sim.Agenda();
        Check.Same("a4:1:most-severe-unresolved:0:1,a2:2:backing:1:3,a1:3:backing:2:3",
            string.Join(",", agenda.Items.Select(item => $"{item.Id}:{item.Slot}:{item.SlotReason}:{item.Rank}:{item.Backing}")),
            "the lone resident's grievance is the most severe and has the reserved slot, then backing, then the longer harm");
        Check.That(agenda.Items.All(item => item.Ground == "who-bore-it"), "in a shortage each grievance is about who bore the cold");
        Check.That(agenda.Items[0].Line.Contains("Sparing them would have moved the cold to another household"), "and says so: " + agenda.Items[0].Line);
        Check.That(agenda.Items[0].Severity > agenda.Items[1].Severity && agenda.Items[1].Severity > agenda.Items[2].Severity, "the severities are in the order the test asked for");
        Check.Same("Slot 2 of 3, by backing. 3 stand behind it, the speaker included.", agenda.Items[1].SlotLine, "a backing slot's line");

        AgendaItemReadout left = agenda.WithoutSlot.Single();
        Check.Same("a3,0,no-slot-left,3,2,h4", $"{left.Id},{left.Slot},{left.SlotReason},{left.Rank},{left.Backing},{left.Household}", "the fourth demand is listed without a slot, with the reason");
        Check.Same("No slot. The reserved slot went to the most severe grievance, and the other 2 to demands with more backing. 2 stand behind this one, the speaker included.", left.SlotLine, "its line");
        Check.Same("Demands before the Reckoning: 3. Waiting for an answer: 3.", agenda.Line, "only the items with a slot wait for an answer");

        CommandResult answered = sim.AnswerItem("a3", Play.Grant);
        Play.Rejected(answered, "item-without-slot", "answering a demand that has no slot");
        Check.Same("That demand has no slot on the agenda, so it cannot be answered at this Reckoning.", answered.Line, "the line");
        Play.Reckon(sim, Play.Refuse);
        Check.Same("", sim.Agenda().WithoutSlot.Single().Answer, "the Reckoning closes with the unseated demand unanswered");
        Check.Same(0, sim.Why("r9").Contributions.Count(part => part.Source is "demand-granted" or "demand-refused"), "and nobody behind it is moved by an answer");

        // Equal backing and equal severity: the lower ID comes first.
        var equals = new Town { Budget = 3 };
        equals.Household(40, 30);
        equals.Household(30);
        equals.Household(31);
        equals.Household(32);
        equals.Household(33);
        sim = equals.Start(equals.SeedWhere(draw =>
            draw("r6") < draw("r3") && draw("r3") == draw("r4") && draw("r5") > draw("r3") && draw("r5") <= 35));
        Play.Winter(sim, "adequate,cold,cold,cold,cold", "r3");
        agenda = sim.Agenda();
        Check.Same("a4:1,a1:2,a2:3", string.Join(",", agenda.Items.Select(item => $"{item.Id}:{item.Slot}")), "of two equal demands the lower ID comes first");
        Check.Same(agenda.Items[1].Severity, agenda.Items[2].Severity, "the two were equally severe");
        Check.Same("a3", agenda.WithoutSlot.Single().Id, "and the least severe is left without a slot");
        Check.That(agenda.WithoutSlot.Single().SlotLine.Contains($"and a longer harm: {agenda.Items[2].Severity} days against {agenda.WithoutSlot.Single().Severity}."),
            "its line says the last slot went to the longer harm: " + agenda.WithoutSlot.Single().SlotLine);
    }

    /// <summary>
    /// The Build 9 review's case on seed 234: Brandt adequate, Reyes and Lindqvist cold, nobody drafted. Four demands
    /// compete for three slots, and the last slot goes between two that are equal in backing and in harm.
    /// </summary>
    public static void ATieForTheLastSlotIsToldAsATie()
    {
        Simulation sim = Play.Start(234);
        Play.Winter(sim, "adequate,cold,cold", "none");
        AgendaReadout agenda = sim.Agenda();
        Check.Same("a3:1,a4:2,a1:3", string.Join(",", agenda.Items.Select(item => $"{item.Id}:{item.Slot}")), "three demands have slots");
        AgendaItemReadout last = agenda.Items[2], left = agenda.WithoutSlot.Single();
        Check.Same("a2,heat,h1", $"{left.Id},{left.Demand},{left.Household}", "Brandt heat is left without one");
        Check.Same($"5,11", $"{last.Backing},{last.Severity}", "the apprentice place had five behind it and an 11-day harm");
        Check.Same($"5,11", $"{left.Backing},{left.Severity}", "and so did Brandt heat");
        Check.Same("No slot. The reserved slot went to the most severe grievance, and the other 2 to demands ranked above this one. The last of them has the same backing as this one, 5 with the speaker, and a harm as long, 11 days, so the tie went to the demand raised first.",
            left.SlotLine, "the line says the tie went by order, not by backing or harm");
        Unheard(sim, "a2", "Anton Brandt asked for a warm place beside the Furnace for the Brandt household in the winter of year 10. No slot was left on the agenda, and it went unanswered.");

        // Seed 6 with the same plan also raises four demands. There the last slot went to the longer harm.
        sim = Play.Start(6);
        Play.Winter(sim, "adequate,cold,cold", "none");
        agenda = sim.Agenda();
        left = agenda.WithoutSlot.Single();
        Check.Same("a4:1,a3:2,a1:3|a2", string.Join(",", agenda.Items.Select(item => $"{item.Id}:{item.Slot}")) + "|" + left.Id, "seed 6: three slots and the apprentice place left out");
        Check.Same("No slot. The reserved slot went to the most severe grievance, and the other 2 to demands with more backing or a longer harm. The last of them has the same backing as this one, 5 with the speaker, and a longer harm: 22 days against 7.",
            left.SlotLine, "seed 6: the line gives the longer harm");
        Unheard(sim, "a2", "Anton Brandt asked that the apprentice place at the Furnace be filled by the Sealing of year 10. No slot was left on the agenda, and it went unanswered.");
    }

    /// <summary>Only the three seated demands take an answer, and the Chronicle records the fourth as unheard.</summary>
    private static void Unheard(Simulation sim, string item, string said)
    {
        Play.Rejected(sim.AnswerItem(item, Play.Grant), "item-without-slot", $"answering {item}, which has no slot");
        foreach (AgendaItemReadout seated in sim.Agenda().Items) Play.Accepted(sim.AnswerItem(seated.Id, Play.Promise), $"AnswerItem {seated.Id}");
        Check.Same(0, sim.Agenda().Unanswered, "the three seated demands are answered");
        Play.Accepted(sim.CloseReckoning(), "CloseReckoning");
        List<ChronicleEntry> demands = sim.Chronicle().Years.Single().Entries.Where(entry => entry.Kind == "demand").ToList();
        Check.Same(4, demands.Count, "the Chronicle records all four demands");
        ChronicleEntry unheard = demands.Single(entry => entry.Line.Contains("went unanswered"));
        Check.Same(item, unheard.Item, "and the one without a slot as unheard");
        Check.Same("At the Reckoning " + said, unheard.Line, "its line");
    }

    /// <summary>
    /// Across 8,000 bad winters, every no-slot line names the comparison that actually decided the last slot, and
    /// every heat demand's speech names the harms another choice would have prevented apart from the harms that
    /// could only have been moved.
    /// </summary>
    public static void EveryLineMatchesTheFactsBehindIt()
    {
        Templates text = GameData.BuiltIn.Templates;
        var plans = new List<string>();
        foreach (string h1 in new[] { "cold", "adequate", "warm" })
            foreach (string h2 in new[] { "cold", "adequate", "warm" })
                foreach (string h3 in new[] { "cold", "adequate", "warm" })
                {
                    Simulation probe = Play.Start();
                    if (probe.SetHeat("h1", h1).Accepted && probe.SetHeat("h2", h2).Accepted && probe.SetHeat("h3", h3).Accepted) plans.Add($"{h1},{h2},{h3}");
                }
        Check.Same(16, plans.Count, "the bad winter allows 16 heat plans");

        var seen = new Dictionary<string, int> { ["backing"] = 0, ["severity"] = 0, ["order"] = 0, ["mixed"] = 0, ["the-choice"] = 0, ["who-bore-it"] = 0 };
        for (int seed = 1; seed <= 100; seed++)
        {
            foreach (string plan in plans)
            {
                foreach (string apprentice in new[] { "none", "r2", "r5", "r6", "r7" })
                {
                    Simulation sim = Play.Start(seed);
                    Play.Winter(sim, plan, apprentice);
                    AgendaReadout agenda = sim.Agenda();
                    string where = $"seed {seed}, {plan}, {apprentice}";
                    Dictionary<string, string> names = sim.Residents().ToDictionary(one => one.Id, one => one.Name);
                    string Names(IEnumerable<HarmReadout> harms) => text.List(harms.Select(harm => names[harm.Resident]).ToList());

                    foreach (AgendaItemReadout item in agenda.Items.Concat(agenda.WithoutSlot).Where(item => item.Demand == "heat"))
                    {
                        var avoidable = item.Harms.Where(harm => harm.Avoidability == "avoidable").ToList();
                        var shifted = item.Harms.Where(harm => harm.Avoidability == "shifted").ToList();
                        string speech = avoidable.Count > 0 && shifted.Count > 0 ? "mixed" : item.Ground;
                        seen[speech]++;
                        string prevented = " came to harm, and another choice at the Sealing would have prevented it.";
                        string moved = speech == "mixed" ? " came to harm too, and sparing them would have moved the cold to another household" : " came to harm. Sparing them would have moved the cold to another household";
                        if (avoidable.Count > 0) Check.That(item.Line.Contains(". " + Names(avoidable) + prevented), $"{where}, {item.Id}: the speech says another choice would have prevented exactly these harms: {item.Line}");
                        else Check.That(!item.Line.Contains(prevented), $"{where}, {item.Id}: and never when none could: {item.Line}");
                        if (shifted.Count > 0) Check.That(item.Line.Contains(". " + Names(shifted) + moved), $"{where}, {item.Id}: the speech says these could only have been moved: {item.Line}");
                        else Check.That(!item.Line.Contains("moved the cold"), $"{where}, {item.Id}: and never when none had to be: {item.Line}");
                    }

                    if (agenda.WithoutSlot.Count == 0) continue;
                    AgendaItemReadout last = agenda.Items.Last();
                    Check.Same("backing", last.SlotReason, $"{where}: the last slot went by backing");
                    foreach (AgendaItemReadout left in agenda.WithoutSlot)
                    {
                        string why = last.Backing > left.Backing ? "backing" : last.Severity > left.Severity ? "severity" : "order";
                        seen[why]++;
                        Check.That(last.Backing >= left.Backing && (last.Backing > left.Backing || last.Severity >= left.Severity)
                            && (last.Backing > left.Backing || last.Severity > left.Severity || string.CompareOrdinal(last.Id, left.Id) < 0), $"{where}: {last.Id} ranks above {left.Id}");
                        foreach (AgendaItemReadout seated in agenda.Items.Skip(1))
                        {
                            Check.That(seated.Backing > left.Backing || (seated.Backing == left.Backing && seated.Severity >= left.Severity),
                                $"{where}: what the line says of every slot holds for {seated.Id} against {left.Id}");
                        }
                        string expected = why switch
                        {
                            "backing" => "the other 2 to demands with more backing.",
                            "severity" => $"and a longer harm: {last.Severity} days against {left.Severity}.",
                            _ => $"and a harm as long, {left.Severity} days, so the tie went to the demand raised first.",
                        };
                        Check.That(left.SlotLine.Contains(expected), $"{where}, {left.Id}: the line names what decided it ({why}): {left.SlotLine}");
                    }
                }
            }
        }
        // The bad winter never leaves a demand out on backing alone, and its tie by order is on seed 234, outside this
        // sweep. The town in TheReservedSlotGoesToTheMostSevereAndTheRestGoByBacking and ATieForTheLastSlotIsToldAsATie reach those two.
        Check.Same("backing 0, severity 8, order 0, mixed 134, the-choice 6300, who-bore-it 3091", string.Join(", ", seen.Select(one => $"{one.Key} {one.Value}")),
            "how often each kind of line turns up, as the Build 9 review counted: 134 runs with mixed harms and 8 with a demand left out");
    }

    public static void AnEmptyAgendaIsAllowed()
    {
        // Nobody is at risk at all: warm for the frail, adequate for the rest, and an apprentice at the Furnace.
        Town town = ThreeHouseholds(9, 30, 33);
        Simulation sim = town.Start(3);
        Check.Same("The agenda is set when the winter has passed.", sim.Agenda().Line, "before the winter there is no agenda");
        Check.That(!sim.Agenda().Set, "and the readout says it is not set");
        Check.Same(0, Play.Winter(sim, "adequate,adequate,adequate", "r5").Harms.Count, "a winter with no risk harms nobody");
        AgendaReadout agenda = sim.Agenda();
        Check.That(agenda.Set && agenda.Items.Count == 0 && agenda.WithoutSlot.Count == 0 && agenda.Unanswered == 0, "the agenda is set and empty");
        Check.Same("Nobody brings a demand to this Reckoning.", agenda.Line, "its line");
        Play.Accepted(sim.CloseReckoning(), "closing a Reckoning with nothing on it");
        Check.Same("The Reckoning of year 1 is closed.", sim.Agenda().Line, "and then it is closed");

        var before = new Simulation();
        Check.That(!before.Agenda().Set && before.Agenda().Items.Count == 0, "before a run there is no agenda");
        Check.Same("No promise has been made.", before.Ledger().Line, "and an empty ledger");
    }

    // ------------------------------------------------------------------ the answers

    /// <summary>A promise goes into the ledger at once, with everything the contract says a promise record holds.</summary>
    public static void APromiseGoesIntoTheLedgerAtOnce()
    {
        Simulation sim = GoldenWinter();
        LedgerReadout empty = sim.Ledger();
        Check.Same("No promise has been made.|No promise came due this year.|0", $"{empty.Line}|{empty.DueLine}|{empty.Promises.Count}", "the ledger before any promise");
        string loyalties = Loyalties(sim);

        Play.Accepted(sim.AnswerItem("a1", Play.Promise), "AnswerItem a1 promise");
        LedgerReadout ledger = sim.Ledger();
        PromiseReadout promise = ledger.Promises.Single();
        Check.Same("p1,r1,office,heat,h3,warm,9,10,open,0,a1",
            $"{promise.Id},{promise.Maker},{promise.Binds},{promise.Kind},{promise.Household},{promise.Level},{promise.YearMade},{promise.YearDue},{promise.State},{promise.YearSettled},{promise.Item}",
            "the promise record");
        Check.Same("r7,r8", string.Join(",", promise.Beneficiaries), "it is made to the household it names");
        Check.Same("r2,r4,r5,r6,r7", string.Join(",", promise.Witnesses), "everyone old enough to speak at the Reckoning witnessed it");
        Check.Same("At the Reckoning of year 9, Ilse Brandt promised that the Lindqvist household will have a warm place beside the Furnace in the winter of year 10.",
            promise.Line, "the promise names what was promised and the winter it covers");
        Check.Same("Binds the office of Keeper,Open", $"{promise.BindsName},{promise.StateName}", "the names of what it binds and its state");
        Check.Same("Promises in the ledger: 1. Still open: 1.", ledger.Line, "the ledger's line");
        Check.Same(0, ledger.Due.Count + ledger.Pending.Count, "no promise comes due inside one year");

        AgendaItemReadout item = sim.Agenda().Items.Single();
        Check.Same("promise,p1,Promised. It is in the ledger as p1 and comes due in year 10.", $"{item.Answer},{item.Promise},{item.AnswerLine}", "the item shows its answer");
        Check.Same("Demands before the Reckoning: 1. Waiting for an answer: 0.", sim.Agenda().Line, "nothing waits any more");
        Check.Same(loyalties, Loyalties(sim), "a promise moves nobody when it is made");

        Play.Accepted(sim.CloseReckoning(), "CloseReckoning");
        Check.Same(loyalties, Loyalties(sim), "nor when the Reckoning closes: it is judged when it comes due");
        Check.That(sim.Memories("r8").All(memory => !memory.MadeRight), "and the memory behind it is not made right by a promise");
        Check.Same("open", sim.Ledger().Promises.Single().State, "the promise stays open");
    }

    /// <summary>A granted demand is met: the memories behind it stay, are marked made right and stop costing loyalty.</summary>
    public static void AGrantMakesTheMemoriesRightWhenTheReckoningCloses()
    {
        Simulation sim = GoldenWinter();
        Check.Same("m4:-12:False", string.Join(",", sim.Memories("r8").Select(memory => $"{memory.Id}:{memory.Loyalty}:{memory.MadeRight}")), "the child's memory of the avoidable harm");
        string before = Loyalties(sim);
        Play.Accepted(sim.AnswerItem("a1", Play.Grant), "AnswerItem a1 grant");
        Check.Same("Granted: a warm place beside the Furnace for the Lindqvist household in the winter of year 10. The next Sealing is held to it.",
            sim.Agenda().Items.Single().AnswerLine, "the item shows the grant");
        Check.Same(0, sim.Ledger().Promises.Count, "a grant is not a promise, so the ledger stays empty");
        Check.Same(before, Loyalties(sim), "the answer moves nobody until the Reckoning closes");

        Play.Accepted(sim.CloseReckoning(), "CloseReckoning");
        Check.Same("m4:0:True", string.Join(",", sim.Memories("r8").Select(memory => $"{memory.Id}:{memory.Loyalty}:{memory.MadeRight}")), "the memory stays, made right, and adds nothing");
        Check.That(sim.Memories("r7").Single().MadeRight, "and so does the mother's memory of the same harm");
        Check.That(sim.Memories("r2").All(memory => !memory.MadeRight), "a memory of another harm is untouched");

        WhyReadout speaker = sim.Why("r7");
        ContributionReadout granted = speaker.Contributions.Single(part => part.Source == "demand-granted");
        Check.Same("Granted,demand-granted,e3,9,2", $"{granted.SourceName},{granted.Kind},{granted.Event},{granted.Year},{granted.Amount}", "the speaker gains for the grant");
        Check.Same("At the Reckoning of year 9 the Keeper granted a warm place beside the Furnace for the Lindqvist household, as Hanna Lindqvist asked.", granted.Line, "and the Why says why");
        Check.Same(62, speaker.Total, "Hanna Lindqvist: 54 after the winter, 6 back from the memory and 2 for the grant");
        Check.Same(44, sim.Why("r8").Total, "Elias Lindqvist: 32 after the winter and 12 back from the memory. At 3 he stood behind no demand");
        Check.Same(0, sim.Why("r8").Contributions.Count(part => part.Source == "demand-granted"), "so the grant itself adds nothing for him");
        Check.Same(Loyalties(sim, "r2", "r3", "r4", "r5", "r6"), string.Join(",", before.Split(',').Take(5)), "nobody else is moved");
        AllAddUp(sim, "after a grant");
    }

    public static void ARefusalCostsTheKeeperWithEveryoneBehindTheDemand()
    {
        Simulation sim = GoldenWinter();
        string before = Loyalties(sim);
        Play.Accepted(sim.AnswerItem("a1", Play.Refuse), "AnswerItem a1 refuse");
        Check.Same("Refused.", sim.Agenda().Items.Single().AnswerLine, "the item shows the refusal");
        Check.Same(before, Loyalties(sim), "the answer moves nobody until the Reckoning closes");
        Play.Accepted(sim.CloseReckoning(), "CloseReckoning");

        ContributionReadout refused = sim.Why("r7").Contributions.Single(part => part.Source == "demand-refused");
        Check.Same("Refused,demand-refused,e3,-4", $"{refused.SourceName},{refused.Kind},{refused.Event},{refused.Amount}", "the speaker loses for the refusal");
        Check.Same("At the Reckoning of year 9 the Keeper refused a warm place beside the Furnace for the Lindqvist household, which Hanna Lindqvist asked for.", refused.Line, "and the Why says why");
        Check.Same(50, sim.Why("r7").Total, "Hanna Lindqvist: 54 after the winter, less 4");
        Check.That(sim.Memories("r7").Concat(sim.Memories("r8")).All(memory => !memory.MadeRight), "the memories still count");
        Check.Same(Loyalties(sim, "r2", "r3", "r4", "r5", "r6", "r8"), string.Join(",", before.Split(',').Where((_, at) => at != 5)), "nobody who stood behind no demand is moved");
        AllAddUp(sim, "after a refusal");

        // Backers from another household lose with the speaker. Every household went cold here, and each backs the others.
        sim = Play.Start(Seeds.Where(9, draw => draw("r2") <= 35 && draw("r4") <= 35 && draw("r7") <= 35));
        Play.Winter(sim, "cold,cold,cold", "r6");
        AgendaItemReadout first = sim.Agenda().Items[0];
        Check.Same(5, first.Backing, "all five who can speak stand behind the first demand");
        string afterWinter = Loyalties(sim);
        Play.Reckon(sim, Play.Refuse, Play.Promise);
        Check.Same(string.Join(",", afterWinter.Split(',').Select((loyalty, at) => at is 1 or 6 ? int.Parse(loyalty) : Math.Max(0, int.Parse(loyalty) - 4))), Loyalties(sim),
            "one refusal costs each of the five 4, and the two children nothing");
        Check.That(sim.Residents().Skip(1).All(resident => sim.Why(resident.Id).Contributions.Count(part => part.Source == "demand-refused") <= 1),
            "one refused demand moves a resident once");
        AllAddUp(sim, "after a refusal that five stood behind");
    }

    /// <summary>A demand about the Furnace takes the same three answers, with its own lines, and its promise is made to those who asked.</summary>
    public static void ADemandAboutTheFurnaceTakesTheSameThreeAnswers()
    {
        Town town = ThreeHouseholds(7, 70, 30);
        int seed = town.SeedWhere(draw => draw("r5") <= 10 && draw("r1") > 10 && draw("r2") > 10 && draw("r3") > 35 && draw("r4") > 10 && draw("r6") > 10);
        Simulation Winter()
        {
            Simulation sim = town.Start(seed);
            Play.Winter(sim, "adequate,adequate,adequate", "none");
            AgendaItemReadout item = sim.Agenda().Items.Single();
            Check.Same("a1,apprentice-place,r5,r6", $"{item.Id},{item.Demand},{item.Speaker}," + string.Join("+", item.Backers.Select(backer => backer.Resident)), "the demand about the Furnace");
            return sim;
        }

        Simulation granted = Winter();
        Play.Accepted(granted.AnswerItem("a1", Play.Grant), "granting an apprentice");
        Check.Same("Granted. The apprentice place will be filled by the Sealing of year 2, and that Sealing is held to it.", granted.Agenda().Items.Single().AnswerLine, "the grant's line");
        Play.Accepted(granted.CloseReckoning(), "CloseReckoning");
        Check.Same("At the Reckoning of year 1 the Keeper granted that the apprentice place will be filled, as Person5 asked.",
            granted.Why("r6").Contributions.Single(part => part.Source == "demand-granted").Line, "a backer's Why after the grant");
        Check.That(granted.Memories("r5").Single().MadeRight, "and the memory is made right");

        Simulation promised = Winter();
        Play.Accepted(promised.AnswerItem("a1", Play.Promise), "promising an apprentice");
        PromiseReadout promise = promised.Ledger().Promises.Single();
        Check.Same("p1,apprentice-place,,,1,2,r5+r6", $"{promise.Id},{promise.Kind},{promise.Household},{promise.Level},{promise.YearMade},{promise.YearDue}," + string.Join("+", promise.Beneficiaries),
            "the promise is made to the speaker and the backer, and names no household");
        Check.Same("At the Reckoning of year 1, Person1 promised that the apprentice place at the Furnace will be filled by the Sealing of year 2.", promise.Line, "the promise's line");

        Simulation refused = Winter();
        Play.Reckon(refused, Play.Refuse);
        Check.Same("At the Reckoning of year 1 the Keeper refused to commit to filling the apprentice place, which Person5 asked for.",
            refused.Why("r5").Contributions.Single(part => part.Source == "demand-refused").Line, "the speaker's Why after the refusal");
        AllAddUp(refused, "after refusing an apprentice");
    }

    /// <summary>A grant is a commitment the next Sealing is held to, so it must fit next winter's heat with everything already granted.</summary>
    public static void AGrantMustFitNextWintersHeat()
    {
        Simulation sim = Play.Start(Seeds.Where(9, draw => draw("r2") <= 35 && draw("r4") <= 35 && draw("r7") <= 35));
        Play.Winter(sim, "cold,cold,cold", "r6");
        AgendaReadout agenda = sim.Agenda();
        Check.Same("h1:adequate,h2:adequate,h3:adequate", string.Join(",", agenda.Items.OrderBy(item => item.Household).Select(item => $"{item.Household}:{item.Level}")),
            "three cold households each ask for adequate heat, and there is heat for two");
        Check.That(agenda.Items.Single(i => i.Household == "h1").Line.Contains("Keeper’s own household"), "own grievance");
        Play.Accepted(sim.AnswerItem(agenda.Items[0].Id, Play.Grant), "the first grant");
        Play.Accepted(sim.AnswerItem(agenda.Items[1].Id, Play.Grant), "the second grant");
        string before = Play.Snapshot(sim);
        Check.That(sim.Agenda().Items[2].Line.Contains("cannot cover this request"), "heat warning before promising");
        CommandResult third = sim.AnswerItem(agenda.Items[2].Id, Play.Grant);
        Play.Rejected(third, "grant-impossible", "the third grant");
        Check.Same("That cannot be granted. With what is already granted, next winter's heat would take 6 measures, and there are 5.", third.Line, "the line gives the sum");
        Check.Same(before, Play.Snapshot(sim), "and the rejected grant changed nothing");
        Play.Accepted(sim.AnswerItem(agenda.Items[2].Id, Play.Promise), "the Keeper can still promise it, and will have to break one or the other");
        Play.Accepted(sim.CloseReckoning(), "CloseReckoning");
        AllAddUp(sim, "after two grants and a promise");

        // A promise is no commitment of heat: after two promises all three can still be answered as the Keeper likes.
        sim = Play.Start(Seeds.Where(9, draw => draw("r2") <= 35 && draw("r4") <= 35 && draw("r7") <= 35));
        Play.Winter(sim, "cold,cold,cold", "r6");
        Play.Accepted(sim.AnswerItem(agenda.Items[0].Id, Play.Promise), "a promise");
        Play.Accepted(sim.AnswerItem(agenda.Items[1].Id, Play.Promise), "a second promise");
        Play.Accepted(sim.AnswerItem(agenda.Items[2].Id, Play.Promise), "a third promise, which cannot be kept with the other two");
        Check.Same("p1,p2,p3", string.Join(",", sim.Ledger().Promises.Select(promise => promise.Id)), "all three are in the ledger, in the order they were made");
        Check.Same("Promises in the ledger: 3. Still open: 3.", sim.Ledger().Line, "the ledger's line");
    }

    public static void AnAnswerIsFinalAndTheReckoningNeedsThemAll()
    {
        Simulation sim = Play.Start(Seeds.Where(9, draw => draw("r2") <= 35 && draw("r4") <= 35 && draw("r7") <= 35));
        Play.Winter(sim, "cold,cold,cold", "r6");
        IReadOnlyList<AgendaItemReadout> items = sim.Agenda().Items;
        CommandResult early = sim.CloseReckoning();
        Play.Rejected(early, "items-unanswered", "closing with nothing answered");
        Check.Same("Every item on the agenda needs an answer before the Reckoning can close. Still waiting: 3.", early.Line, "the line counts what waits");

        Play.Accepted(sim.AnswerItem(items[0].Id, Play.Refuse), "an answer");
        CommandResult changed = sim.AnswerItem(items[0].Id, Play.Grant);
        Play.Rejected(changed, "already-answered", "answering the same item again");
        Check.Same("That item is already answered, and an answer is final.", changed.Line, "the line");
        Check.Same("refuse", sim.Agenda().Items[0].Answer, "the first answer stands");
        Play.Rejected(sim.AnswerItem("a7", Play.Grant), "unknown-item", "an item nobody brought");
        CommandResult shrug = sim.AnswerItem(items[1].Id, "shrug");
        Play.Rejected(shrug, "unknown-answer", "an answer that is not one of the three");
        Check.Same("There is no answer called \"shrug\". The answers are grant, promise and refuse.", shrug.Line, "the line");
        Check.Same("Still waiting: 2.", sim.CloseReckoning().Line[^17..], "two still wait");

        Play.Accepted(sim.AnswerItem(items[1].Id, Play.Promise), "the second answer");
        Play.Accepted(sim.AnswerItem(items[2].Id, Play.Grant), "the third answer");
        Play.Accepted(sim.CloseReckoning(), "CloseReckoning");

        RunReadout run = sim.Run();
        Check.Same("turn-of-year,The Turn of the year,True", $"{run.Phase},{run.PhaseName},{run.Complete}", "the year has turned and the one-year scenario is complete");
        Check.Same("9 sealing,9 winter,9 reckoning", string.Join(",", run.Checksums.Select(one => $"{one.Year} {one.Phase}")), "a checksum after each finished phase");
        AgendaReadout closed = sim.Agenda();
        Check.That(closed.Closed && closed.Unanswered == 0, "the agenda is closed");
        Check.Same("The Reckoning of year 9 is closed.", closed.Line, "and says so");
        Check.Same("refuse,promise,grant", string.Join(",", closed.Items.Select(item => item.Answer)), "the answers stay on the record");
        Play.Rejected(sim.AnswerItem(items[0].Id, Play.Grant), "wrong-phase", "answering after the Reckoning has closed");
        Play.Rejected(sim.CloseReckoning(), "wrong-phase", "closing twice");
    }

    // ------------------------------------------------------------------ replay and the checksum

    /// <summary>The Part 2 loop, replayed: the same commands give the same checksums after all three phases, whatever the answers.</summary>
    public static void AReplayThroughTheReckoningMatches()
    {
        int answered = 0;
        var reckonings = new SortedSet<string>(StringComparer.Ordinal);
        for (int seed = 1; seed <= 120; seed++)
        {
            Simulation sim = Play.Start(seed);
            Play.Winter(sim, Plans[seed % Plans.Length], seed % 3 == 0 ? "r7" : "none");
            foreach (AgendaItemReadout item in sim.Agenda().Items)
            {
                // Each of the three answers in turn, with some mistakes thrown in. A rejected command is never recorded.
                string answer = Answers[(seed + item.Slot) % Answers.Length];
                if (seed % 4 == 0) sim.AnswerItem(item.Id, "perhaps");
                if (!sim.AnswerItem(item.Id, answer).Accepted) Play.Accepted(sim.AnswerItem(item.Id, Play.Refuse), "AnswerItem refuse");
                if (seed % 5 == 0) sim.AnswerItem(item.Id, Play.Grant);
                answered++;
            }
            Play.Accepted(sim.CloseReckoning(), "CloseReckoning");

            RunRecord record = sim.RunRecord();
            Check.Same(sim.Agenda().Items.Count + 1, record.Commands.Count(command => command.Name is "AnswerItem" or "CloseReckoning"),
                $"seed {seed}: the record holds one answer for each item and the close, and no rejected command");
            ReplayResult replay = Simulation.Replay(record.ToText());
            Check.That(replay.Accepted && replay.Matches, $"seed {seed}: the replay matches: {replay.Line}");
            Check.Same("9 sealing,9 winter,9 reckoning", string.Join(",", replay.Phases.Select(phase => $"{phase.Year} {phase.Phase}")), $"seed {seed}: all three phases are compared");
            Check.Same("The Reckoning", replay.Phases[2].PhaseName, "the third phase has its name");
            reckonings.Add(replay.Phases[2].Replayed);

            // The long way round: a second simulation fed the record's commands ends up identical in every readout.
            Simulation again = Play.Start(seed);
            foreach (LoggedCommand command in record.Commands)
            {
                CommandResult result = command.Name switch
                {
                    "SetHeat" => again.SetHeat(command.Arguments[0], command.Arguments[1]),
                    "AssignApprentice" => again.AssignApprentice(command.Arguments[0]),
                    "SealDoors" => again.SealDoors(),
                    "ResolveWinter" => again.ResolveWinter(),
                    "AnswerItem" => again.AnswerItem(command.Arguments[0], command.Arguments[1]),
                    _ => again.CloseReckoning(),
                };
                Play.Accepted(result, $"seed {seed}: {command.Name} on the second simulation");
            }
            Check.Same(Play.Snapshot(sim), Play.Snapshot(again), $"seed {seed}: the original and the run rebuilt from its record");
            AllAddUp(sim, $"seed {seed}, after the Reckoning");
        }
        Check.That(answered > 100, $"120 winters should bring plenty of items to answer, and brought {answered}");
        Check.Same(120, reckonings.Count, "120 seeds give 120 Reckoning checksums");
    }

    /// <summary>The agenda, the answers and the ledger can all matter later, so all of them are in the checksum.</summary>
    public static void TheAgendaTheAnswersAndTheLedgerAreInTheChecksum()
    {
        var checksums = new SortedSet<string>(StringComparer.Ordinal);
        foreach (string answer in Answers)
        {
            Simulation sim = GoldenWinter();
            Play.Reckon(sim, answer);
            checksums.Add(sim.Run().Checksums[2].Checksum);
        }
        Check.Same(3, checksums.Count, "three different answers to the same item give three different Reckoning checksums");

        Simulation promised = GoldenWinter();
        string unanswered = promised.CanonicalText();
        Check.That(unanswered.Contains("\nitem a1 year=9 kind=grievance demand=heat household=h3 level=warm due=10 ground=the-choice speaker=r7 backers=- events=e3 lead=e3 severity=22"
            + " slot=1 reason=most-severe-unresolved rank=0 answer=- promise=-\n"), "an item is written out in full: " + unanswered);
        Check.That(unanswered.Contains("\ncounter item=2\ncounter promise=1\n"), "with the two counters");
        Play.Accepted(promised.AnswerItem("a1", Play.Promise), "AnswerItem");
        string answered = promised.CanonicalText();
        Check.That(answered.Contains(" answer=promise promise=p1\n"), "the answer is on the item");
        Check.That(answered.Contains("\npromise p1 maker=r1 binds=office beneficiaries=r7,r8 kind=heat household=h3 level=warm made=9 due=10 witnesses=r2,r4,r5,r6,r7 state=open settled=0 item=a1 origin=answer bound=r1 offer=-\n"),
            "and the promise is written out in full: " + answered);
        Check.That(answered.Contains("\ncounter promise=2\n"), "the promise counter moved on");

        Simulation refused = GoldenWinter();
        Play.Reckon(refused, Play.Refuse);
        Check.That(refused.CanonicalText().Contains("\nloyalty-change resident=r7 source=demand-refused kind=demand-refused event=e3 year=9 amount=-4 household=- level=- other=- other-level=- item=a1 toward=r1 promise=-\n"),
            "the change a refusal makes names its item");
    }

    // ----------------------------------------------------------------- helpers

    /// <summary>
    /// The golden winter: seed 1, the Keeper's household warm, the Reyes cold and the Lindqvists at adequate heat,
    /// with no apprentice. It leaves one demand: Hanna Lindqvist asks for the warm place, for her son's avoidable fever.
    /// </summary>
    private static Simulation GoldenWinter()
    {
        Simulation sim = Play.Start(1);
        Play.Winter(sim, "warm,cold,adequate", "none");
        AgendaItemReadout item = sim.Agenda().Items.Single();
        Check.Same("a1,heat,h3,warm,r7,the-choice,1,1", $"{item.Id},{item.Demand},{item.Household},{item.Level},{item.Speaker},{item.Ground},{item.Slot},{item.Backing}", "the golden winter's one demand");
        return sim;
    }

    /// <summary>
    /// The Keeper and the Furnace engineer in the first household, and two more households with the ages given: the
    /// first two ages are the second household's, and the third household is 25 and 26 unless two more ages are given.
    /// </summary>
    private static Town ThreeHouseholds(int budget, params int[] ages)
    {
        var town = new Town { Budget = budget };
        town.Household(40, 30);
        town.Household(ages[0], ages[1]);
        town.Household(ages.Length > 2 ? ages[2] : 25, ages.Length > 3 ? ages[3] : 26);
        return town;
    }

    /// <summary>The loyalty of each resident but the Keeper, or of the residents named, in ID order.</summary>
    private static string Loyalties(Simulation sim, params string[] only) => string.Join(",",
        sim.Residents().Where(resident => resident.Loyalty is not null && (only.Length == 0 || only.Contains(resident.Id))).Select(resident => resident.Loyalty));

    private static void AllAddUp(Simulation sim, string when)
    {
        foreach (ResidentReadout resident in sim.Residents().Where(one => one.Loyalty is not null))
        {
            WhyReadout why = sim.Why(resident.Id);
            Check.Same(why.Total, why.Contributions.Sum(part => part.Amount), $"{when}, {resident.Id}: the contributions add up to the total");
            Check.Same(resident.Loyalty, why.Total, $"{when}, {resident.Id}: the total is the loyalty the Residents readout shows");
            Check.That(why.Total >= 0 && why.Total <= 100, $"{when}, {resident.Id}: loyalty runs from 0 to 100");
            Check.That(why.Contributions.All(part => part.Line.EndsWith('.') && part.SourceName.Length > 0), $"{when}, {resident.Id}: every part has its line and its source's name");
        }
    }
}
