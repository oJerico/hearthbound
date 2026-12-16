using InheritTheWinter.Sim;

namespace InheritTheWinter.SimTests;

/// <summary>
/// The Chronicle (docs/CONTRACT.md, "Chronicle"): the year written out from what the run recorded, each entry with
/// the residents involved.
/// </summary>
public static class ChronicleTests
{
    /// <summary>A year is written into the Chronicle at the Turn of the year, and not before.</summary>
    public static void AYearIsWrittenAtTheTurnOfTheYear()
    {
        const string nothing = "Nothing is written in the Chronicle yet. Each year is written into it at the Turn of the year.";
        Check.Same(nothing, new Simulation().Chronicle().Line, "before a run");
        Simulation sim = Play.Start();
        Check.Same(nothing + "|0", $"{sim.Chronicle().Line}|{sim.Chronicle().Years.Count}", "at the Sealing");
        Play.Winter(sim, "warm,cold,adequate");
        Check.Same(0, sim.Chronicle().Years.Count, "at the Reckoning, with the winter passed");
        Play.Reckon(sim, Play.Grant);

        ChronicleReadout chronicle = sim.Chronicle();
        Check.Same("Years in the Chronicle: 1.", chronicle.Line, "at the Turn of the year");
        ChronicleYear year = chronicle.Years.Single();
        Check.Same("9,r1,Year 9, with Ilse Brandt as Keeper.", $"{year.Year},{year.Keeper},{year.Line}", "the year and its Keeper");
        Check.Same(string.Join("\n", new[]
        {
            "sealing|e1||r1|Ilse Brandt sealed the doors with heat short: 5 measures, where adequate heat for every household would take 6. "
                + "The Brandt household was kept warm, the Reyes household went cold and the Lindqvist household had adequate heat.",
            "apprentice|e1||r4|Nobody trained under Tomas Reyes at the Furnace.",
            "harm|e2||r2|Anton Brandt lay sick with winter fever for 28 days. No choice at the Sealing would have prevented it.",
            "harm|e3||r8|Elias Lindqvist lay sick with winter fever for 22 days. Another choice at the Sealing would have prevented it.",
            "demand|e3|a1|r7,r1|At the Reckoning Hanna Lindqvist asked for a warm place beside the Furnace for the Lindqvist household in the winter of year 10. Ilse Brandt granted it.",
        }), Written(year), "the golden run's year, entry by entry");
    }

    /// <summary>The Chronicle holds nothing of its own: every entry is a harm, a demand or a Sealing the other readouts show.</summary>
    public static void TheChronicleSaysWhatTheRecordsSay()
    {
        string[] plans = { "warm,cold,adequate", "cold,adequate,warm", "adequate,adequate,cold", "cold,cold,cold", "cold,warm,adequate" };
        string[] apprentices = { "none", "r5", "r6", "r7" };
        string[] answers = { Play.Grant, Play.Promise, Play.Refuse };
        var kinds = new HashSet<string>();
        for (int seed = 1; seed <= 60; seed++)
        {
            Simulation sim = Play.Start(seed);
            Play.Winter(sim, plans[seed % plans.Length], apprentices[seed % apprentices.Length]);
            Play.Reckon(sim, answers[seed % 3], answers[(seed + 1) % 3], answers[(seed + 2) % 3]);
            string when = $"seed {seed}";
            ChronicleYear year = sim.Chronicle().Years.Single();
            IReadOnlyList<HarmReadout> harms = sim.WinterReport().Harms;
            AgendaReadout agenda = sim.Agenda();
            List<ResidentReadout> residents = sim.Residents().ToList();
            string Name(string id) => residents.Single(one => one.Id == id).Name;

            Check.Same("sealing,apprentice", string.Join(",", year.Entries.Take(2).Select(entry => entry.Kind)), $"{when}: the year opens with the Sealing and the Furnace");
            Check.Same(string.Join(",", harms.Select(harm => harm.Event)),
                string.Join(",", year.Entries.Where(entry => entry.Kind == "harm").Select(entry => entry.Event)), $"{when}: one entry for each harm, in order");
            Check.Same(harms.Count == 0, year.Entries.Any(entry => entry.Kind == "quiet-winter"), $"{when}: a winter without harm is recorded as one");
            List<AgendaItemReadout> items = agenda.Items.Concat(agenda.WithoutSlot).OrderBy(item => int.Parse(item.Id[1..])).ToList();
            Check.Same(string.Join(",", items.Select(item => item.Id)),
                string.Join(",", year.Entries.Where(entry => entry.Kind == "demand").Select(entry => entry.Item)), $"{when}: one entry for each demand, in ID order");
            Check.Same(items.Count == 0, year.Entries.Any(entry => entry.Kind == "quiet-reckoning"), $"{when}: a Reckoning without a demand is recorded as one");

            foreach (ChronicleEntry entry in year.Entries)
            {
                kinds.Add(entry.Kind);
                Play.Finished(entry.Line, $"{when}: a {entry.Kind} entry");
                Check.That(entry.Line.EndsWith('.'), $"{when}: a {entry.Kind} entry ends its sentence: {entry.Line}");
                Check.Same(entry.People.Count, entry.People.Distinct().Count(), $"{when}: nobody is named twice among the people of a {entry.Kind} entry");
                Check.That(entry.People.All(id => residents.Any(one => one.Id == id)), $"{when}: every person of a {entry.Kind} entry is a resident");
            }
            foreach (ChronicleEntry entry in year.Entries.Where(entry => entry.Kind == "harm"))
            {
                HarmReadout harm = harms.Single(one => one.Event == entry.Event);
                Check.Same(harm.Resident, entry.People.Single(), $"{when}: a harm's entry names the resident it befell");
                Check.That(entry.Line.StartsWith(harm.Line, StringComparison.Ordinal), $"{when}: and opens with the harm's own line");
            }
            foreach (ChronicleEntry entry in year.Entries.Where(entry => entry.Kind == "demand"))
            {
                AgendaItemReadout item = items.Single(one => one.Id == entry.Item);
                Check.Same(string.Join(",", new[] { item.Speaker }.Concat(item.Backers.Select(backer => backer.Resident)).Append("r1")),
                    string.Join(",", entry.People), $"{when}: a demand's entry names its speaker, its backers and the Keeper");
                Check.That(entry.Line.Contains(Name(item.Speaker)) && entry.Line.Contains("Ilse Brandt") == (item.Slot > 0), $"{when}: and says who asked and who answered: {entry.Line}");
                string ending = item.Slot == 0 ? "it went unanswered." : item.Answer == Play.Grant ? "granted it." : item.Answer == Play.Promise ? "promised it." : "refused.";
                Check.That(entry.Line.EndsWith(ending, StringComparison.Ordinal), $"{when}: and how it was answered: {entry.Line}");
            }
        }
        Check.Same("apprentice,demand,harm,quiet-reckoning,quiet-winter,sealing", string.Join(",", kinds.OrderBy(kind => kind, StringComparer.Ordinal)),
            "sixty winters bring every kind of entry");
    }

    /// <summary>A year with enough heat, an apprentice at the Furnace and nobody harmed: an empty agenda is allowed, and the Chronicle counts the streak.</summary>
    public static void AQuietYearIsRecordedWithItsStreak()
    {
        var town = new Town { Budget = 7 };
        town.Household(40, 30);
        town.Household(30);
        town.Household(30);
        Simulation sim = town.Start(1);
        Play.Winter(sim, "adequate,adequate,adequate", "r3");
        Play.Reckon(sim);
        Check.Same(string.Join("\n", new[]
        {
            "sealing|e1||r1|Person1 sealed the doors. The House1 household had adequate heat, the House2 household had adequate heat and the House3 household had adequate heat.",
            "apprentice|e1||r3,r2|Person3 trained under Person2 at the Furnace.",
            "quiet-winter||||Everyone came through the winter unharmed.",
            "quiet-reckoning|||r1|Nobody brought a demand to the Reckoning. Years in a row without one: 1.",
        }), Written(sim.Chronicle().Years.Single()), "the quiet year");
    }

    /// <summary>The Chronicle records a refused apprentice place, a demand about the Furnace and each of the three answers.</summary>
    public static void TheChronicleRecordsRefusalsAndAnswers()
    {
        Simulation sim = Play.Start();
        Play.Winter(sim, "warm,cold,adequate", "r5");
        Play.Reckon(sim, Play.Promise);
        ChronicleYear year = sim.Chronicle().Years.Single();
        Check.Same("apprentice|e1||r5,r4|Carmen Reyes was given the apprentice place and refused it, so nobody trained under Tomas Reyes at the Furnace.",
            Written(year).Split('\n')[1], "the refusal");
        Check.That(year.Entries[^1].Line.EndsWith("Ilse Brandt promised it."), "a promise: " + year.Entries[^1].Line);

        // A hardy resident at adequate heat can only have been harmed by the Furnace, and asks for an apprentice there.
        var town = new Town { Budget = 7 };
        town.Household(40, 30);
        town.Household(70, 30);
        town.Household(30, 30);
        int seed = town.SeedWhere(draw => draw("r5") <= 10 && draw("r1") > 10 && draw("r2") > 10 && draw("r3") > 35 && draw("r4") > 10 && draw("r6") > 10);
        foreach ((string answer, string ending) in new[] { (Play.Grant, "Person1 granted it."), (Play.Promise, "Person1 promised it."), (Play.Refuse, "Person1 refused.") })
        {
            sim = town.Start(seed);
            Play.Winter(sim, "adequate,adequate,adequate", "none");
            Play.Reckon(sim, answer);
            ChronicleEntry entry = sim.Chronicle().Years.Single().Entries.Single(one => one.Kind == "demand");
            Check.Same("At the Reckoning Person5 asked that the apprentice place at the Furnace be filled by the Sealing of year 2. " + ending, entry.Line, $"the Furnace demand, answered with {answer}");
        }
    }

    /// <summary>A demand that found no slot is in the Chronicle too, and so are harms of every kind.</summary>
    public static void ADemandWithoutASlotIsRecordedAsUnanswered()
    {
        // The town of ReckoningTests.TheReservedSlotGoesToTheMostSevereAndTheRestGoByBacking: four demands for three slots.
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
        Play.Reckon(sim, Play.Refuse);
        List<ChronicleEntry> demands = sim.Chronicle().Years.Single().Entries.Where(entry => entry.Kind == "demand").ToList();
        Check.Same("a1,a2,a3,a4", string.Join(",", demands.Select(entry => entry.Item)), "all four demands, in ID order");
        Check.Same("At the Reckoning Person9 asked for at least adequate heat for the House4 household in the winter of year 2. No slot was left on the agenda, and it went unanswered.",
            demands[2].Line, "the demand without a slot");
        Check.That(sim.Chronicle().Years.Single().Entries.Where(entry => entry.Kind == "harm").All(entry => entry.Line.EndsWith("It could only have been prevented by moving the cold to another household.")),
            "in a shortage every harm was shifted, and the Chronicle says so");
    }

    private static string Written(ChronicleYear year) =>
        string.Join("\n", year.Entries.Select(entry => $"{entry.Kind}|{entry.Event}|{entry.Item}|{string.Join(",", entry.People)}|{entry.Line}"));
}
