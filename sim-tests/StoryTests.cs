using System.Text.Json;
using InheritTheWinter.Browser;
using InheritTheWinter.Sim;

namespace InheritTheWinter.SimTests;

/// <summary>
/// The inherited story (docs/CONTRACT.md, "Family story", and docs/DESIGN.md section 7, test D): a harm from an
/// earlier winter that a child carries as the family tells it, where its blame lands, how it comes to the
/// Reckoning, and the one remedy that makes it right while the memory stays.
/// </summary>
public static class StoryTests
{
    private const string Grudge = "inherited-grudge";

    /// <summary>A seed whose winter of year 20 harms nobody under adequate, cold, warm, so the story comes to the Reckoning alone.</summary>
    private static int Quiet() => Seeds.Where(20, draw => draw("r2") > 25 && draw("r4") > 65 && draw("r5") > 35 && draw("r6") > 35);

    /// <summary>A seed whose winter of year 20 harms Elias Lindqvist and nobody else when the Lindqvist household goes cold again.</summary>
    private static int ColdAgain() => Seeds.Where(20, draw => draw("r8") <= 35 && draw("r7") > 35 && draw("r4") > 25);

    private static Simulation QuietWinter()
    {
        Simulation sim = Play.Start(Quiet(), Grudge);
        Check.Same(0, Play.Winter(sim, "adequate,cold,warm", "r6").Harms.Count, "the winter the seed was chosen for harms nobody");
        return sim;
    }

    // ---------------------------------------------------------------- what the starting state hands over

    public static void TheStartingStateHandsOverItsMemories()
    {
        Simulation sim = Play.Start(1, Grudge);
        MemoryReadout own = sim.Memories("r7").Single();
        Check.Same("m1 own-harm.avoidable 9 e1 r7 r1 100 False False -12 person",
            $"{own.Id} {own.Type} {own.Year} {own.Event} {own.Victim} {own.About} {own.Strength} {own.Secondhand} {own.MadeRight} {own.Loyalty} {own.Landing}",
            "Hanna Lindqvist's own memory, at first hand and at full strength");
        MemoryReadout story = sim.Memories("r8").Single();
        Check.Same("m2 family-story.avoidable 9 e1 r7 r1 50 True False -6 person",
            $"{story.Id} {story.Type} {story.Year} {story.Event} {story.Victim} {story.About} {story.Strength} {story.Secondhand} {story.MadeRight} {story.Loyalty} {story.Landing}",
            "her son's family story: the same harm at half strength, marked secondhand");
        Check.Same("Elias Lindqvist carries a family story of the winter of year 9: Hanna Lindqvist had 9 days of frostbite, and another choice at the Sealing would have prevented it. "
            + "Elias Lindqvist knows it from the family’s telling, so it weighs half as much. "
            + "Elias Lindqvist holds it against Ilse Brandt, who sealed the doors that year, and against nobody else.", story.Line, "the story says what happened, how he knows it and whom he blames");
        Check.Same(0, sim.Memories("r1").Count + sim.Memories("r3").Count, "nobody else holds a memory, and the Keeper never does");

        Check.Same(48, sim.Residents().Single(one => one.Id == "r7").Loyalty, "Hanna Lindqvist: 60 less 12");
        Check.Same(44, sim.Residents().Single(one => one.Id == "r8").Loyalty, "Elias Lindqvist: 50 less 6");
        WhyReadout why = sim.Why("r8");
        Check.Same("standing:50,family-story.avoidable:-6", string.Join(",", why.Contributions.Select(part => part.Kind + ":" + part.Amount)), "the Why panel lists the story as a part");
        Check.Same(44, why.Total, "and the parts add up");
        Check.Same(0, why.Moved, "nothing has moved since the run began: he came into it carrying the story");
        Check.Same("Elias Lindqvist's loyalty to the Keeper is 44, the same as at the start of year 20. "
            + "Memories from before year 20 that were never made right cost the Keeper 6 of Elias Lindqvist’s loyalty.", why.Line, "the summary says what the old story costs");
        Check.That(sim.CanonicalText().Contains("past e1 year=9 keeper=r1 resident=r7 kind=frostbite household=h3 level=cold risk=35 draw=31 avoidability=avoidable\n"), "the past harm is in the state");
        Check.That(sim.CanonicalText().Contains("memory m2 holder=r8 type=family-story.avoidable year=9 event=e1 victim=r7 about=r1 weight=-12 strength=50 secondhand=yes made-right=no\n"), "and so is the story");
        Check.That(sim.CanonicalText().Contains("counter event=2\n") && sim.CanonicalText().Contains("counter memory=3\n"), "the run's own events and memories are numbered after them");
    }

    // ---------------------------------------------------------------- where the blame lands

    public static void TheFirstValueThatSaysDecidesWhereBlameLands()
    {
        Check.Same("descendants", Bonds.Landing(new[] { "tradition" }), "Tradition: the person and their descendants");
        Check.Same("descendants", Bonds.Landing(new[] { "loyalty" }), "Loyalty: the person and their descendants");
        Check.Same("person", Bonds.Landing(new[] { "fairness" }), "Fairness: the person only");
        Check.Same("policy", Bonds.Landing(new[] { "safety" }), "Safety: the policy");
        Check.Same("person", Bonds.Landing(new[] { "merit", "freedom" }), "neither Merit nor Freedom says, so the person only");
        Check.Same("person", Bonds.Landing(Array.Empty<string>()), "and so for a holder with no values");
        Check.Same("policy", Bonds.Landing(new[] { "merit", "safety" }), "the first value that says decides");
        Check.Same("policy", Bonds.Landing(new[] { "safety", "tradition" }), "in the order the values are held");
    }

    /// <summary>
    /// A town in year 20. Person2 was Keeper in year 9 and left House4 cold, and Person4 came to harm. Person5 of
    /// House4 carries the story and holds these values. Person1 is Person2's child. The Keeper now is as given.
    /// </summary>
    private static Town Line(string values, string keeper)
    {
        var town = new Town { Year = 20, Budget = 8, Keeper = keeper, Engineer = "r3", Parents = "\"r2\"" };
        town.Household(30);
        town.Parents = "";
        town.Household(60);
        town.Household(40);
        town.Household(45);
        town.Values = values;
        town.Household(20);
        town.Extra = "\"keeperSince\": 15, "
            + "\"pastHarms\": [ { \"event\": \"e1\", \"year\": 9, \"keeper\": \"r2\", \"resident\": \"r4\", \"kind\": \"frostbite\", \"household\": \"h4\", \"level\": \"cold\", \"risk\": 35, \"draw\": 31, \"avoidability\": \"avoidable\" } ], "
            + "\"memories\": [ { \"holder\": \"r4\", \"event\": \"e1\" }, { \"holder\": \"r5\", \"event\": \"e1\", \"secondhand\": true } ],";
        return town;
    }

    private static Simulation LineRun(string values, string keeper)
    {
        var sim = new Simulation(Line(values, keeper).Data());
        Play.Accepted(sim.StartRun("town", 1), "StartRun");
        return sim;
    }

    private static int Loyalty(Simulation sim, string resident) => sim.Residents().Single(one => one.Id == resident).Loyalty!.Value;

    public static void BlameFollowsThePersonTheLineOrThePolicy()
    {
        // Under the Keeper who did it, the story costs loyalty unless its holder blames the policy.
        Check.Same(44, Loyalty(LineRun("\"fairness\"", "r2"), "r5"), "Fairness, under the Keeper of that winter: 50 less 6");
        Check.Same(44, Loyalty(LineRun("\"tradition\"", "r2"), "r5"), "Tradition, under the Keeper of that winter");
        Check.Same(50, Loyalty(LineRun("\"safety\"", "r2"), "r5"), "Safety blames the policy, and no Keeper pays for it");
        Check.Same(38, Loyalty(LineRun("\"safety\"", "r2"), "r4"), "the one it befell remembers at first hand and blames the Keeper who did it: 50 less 12");

        // Under that Keeper's child, only a holder who blames the descendants holds it against the Keeper.
        Check.Same(50, Loyalty(LineRun("\"fairness\"", "r1"), "r5"), "Fairness blames the person only, and the child of the old Keeper starts clean");
        Check.Same(44, Loyalty(LineRun("\"tradition\"", "r1"), "r5"), "Tradition holds it against the old Keeper's child too");
        Check.Same(44, Loyalty(LineRun("\"loyalty\"", "r1"), "r5"), "and so does Loyalty");
        Check.Same(50, Loyalty(LineRun("\"tradition\"", "r1"), "r4"), "a memory at first hand lands on the person only, whatever its holder values");

        Simulation line = LineRun("\"tradition\"", "r1");
        MemoryReadout story = line.Memories("r5").Single();
        Check.Same("r2 descendants -6", $"{story.About} {story.Landing} {story.Loyalty}", "the story names the old Keeper and reaches the descendants");
        Check.That(story.Line.EndsWith("Person5 holds it against Person2, who sealed the doors that year, and against everyone descended from Person2.", StringComparison.Ordinal), "and says so: " + story.Line);
        Check.That(line.CanonicalText().Contains(" about=r2 weight=-12 strength=50 secondhand=yes made-right=no landing=descendants\n"), "the landing is in the state");
        Check.That(line.CanonicalText().Contains("resident r1 age=30 household=h1 standing=- loyalty=- traits=a,b,c values=fairness parents=r2\n"), "and so is who descends from whom");

        Simulation policy = LineRun("\"safety\"", "r2");
        story = policy.Memories("r5").Single();
        Check.Same(" policy 0", $"{story.About} {story.Landing} {story.Loyalty}", "a story that blames the policy names no person");
        Check.That(story.Line.EndsWith("Person5 holds it against the way the heat was shared that year, and against no person.", StringComparison.Ordinal), "and says so: " + story.Line);
        Check.Same(0, LineRun("\"fairness\"", "r1").Memories("r5").Single().Loyalty, "a story held against somebody else adds nothing to loyalty to this Keeper");
    }

    public static void OnlyAStoryHeldAgainstTheKeeperComesToTheReckoning()
    {
        // Every household has adequate heat, so the winter harms nobody and brings no demand of its own.
        string Brought(string values, string keeper)
        {
            Simulation sim = LineRun(values, keeper);
            Check.Same(0, Play.Winter(sim, "adequate,adequate,adequate,adequate,cold").Harms.Count, "nobody is harmed");
            return string.Join(",", sim.Agenda().Items.Select(item => item.Ground + ":" + item.Speaker));
        }
        Check.Same("family-story:r5", Brought("\"tradition\"", "r1"), "held against the old Keeper's line, it is brought to the old Keeper's child");
        Check.Same("", Brought("\"fairness\"", "r1"), "held against the old Keeper only, it is not this Keeper's to answer");
        Check.Same("", Brought("\"safety\"", "r2"), "held against the policy, it is brought to nobody");
        Check.Same("family-story:r5", Brought("\"fairness\"", "r2"), "held against the Keeper who did it, it is brought to them");
    }

    // ---------------------------------------------------------------- the story at the Reckoning

    public static void TheChildBringsTheStoryToTheReckoning()
    {
        Simulation sim = QuietWinter();
        AgendaItemReadout item = sim.Agenda().Items.Single();
        Check.Same("a1 grievance heat h3 adequate 21 family-story r8", $"{item.Id} {item.Kind} {item.Demand} {item.Household} {item.Level} {item.DueYear} {item.Ground} {item.Speaker}",
            "Elias Lindqvist asks for the heat his household went without, for next winter");
        Check.Same("r7:household", string.Join(",", item.Backers.Select(backer => backer.Resident + ":" + backer.Ground)), "his mother stands with him, as one of the household");
        Check.Same("e1", string.Join(",", item.Harms.Select(harm => harm.Event)), "the harm behind it is the one from year 9");
        Check.Same(4, item.Severity, "a story counts for half the days of its harm: 9 days, halved, with the part of a day dropped");
        Check.Same("e3", item.LeadEvent, "bringing the story is an event of this year, after the Sealing");
        Check.Same("Elias Lindqvist speaks for the Lindqvist household and brings a family story to the Reckoning. In the winter of year 9, when Ilse Brandt sealed the doors, "
            + "the Lindqvist household went cold and Hanna Lindqvist had 9 days of frostbite. Another choice at that Sealing would have prevented it, and no Reckoning has answered for it. "
            + "Elias Lindqvist asks for at least adequate heat for the Lindqvist household in the winter of year 21.", item.Line, "the speech tells the story");
        Check.Same("The reserved slot. This is the most severe grievance not yet put right. A family story counts for half the days of its harm: 4.", item.SlotLine, "and the slot says how it was weighed");
    }

    public static void AStoryNeedsSomebodyOldEnoughToBringIt()
    {
        // Elias Lindqvist a year younger: his mother's own memory was heard in its year, and he cannot speak yet.
        ScenarioData scenario = GameData.BuiltIn.Scenario(Grudge)!;
        var state = new State(scenario with { Residents = scenario.Residents.Select(one => one.Id == "r8" ? one with { Age = 13 } : one).ToList() }, 1);
        Bonds.Inherit(state, GameData.BuiltIn.Memories);
        Reckoning.BuildAgenda(state, Array.Empty<HarmFact>());
        Check.Same(0, state.Agenda.Count, "nobody brings the story");
        Check.Same(44, Bonds.Loyalty(state, state.Resident("r8")!)!.Value, "and it still costs the Keeper his loyalty");

        state = new State(scenario, 1);
        Bonds.Inherit(state, GameData.BuiltIn.Memories);
        Reckoning.BuildAgenda(state, Array.Empty<HarmFact>());
        Check.Same("family-story:r8", string.Join(",", state.Agenda.Select(item => item.Ground + ":" + item.Speaker)), "at fourteen he brings it");
    }

    public static void ARemedyNobodyCouldGiveIsNotAsked()
    {
        // Heat enough for nothing but cold: no demand is impossible to meet, a family story included.
        Town town = Line("\"fairness\"", "r2");
        town.Budget = 1;
        var sim = new Simulation(town.Data());
        Play.Accepted(sim.StartRun("town", Seeds.Where(20, draw => Enumerable.Range(1, 5).All(number => draw("r" + number) > 35))), "StartRun");
        Check.Same(0, Play.Winter(sim, "cold,cold,cold,cold,cold", "r1").Harms.Count, "the seed was chosen for a winter without harm");
        Check.Same(0, sim.Agenda().Items.Count + sim.Agenda().WithoutSlot.Count, "the story is not brought");
    }

    // ---------------------------------------------------------------- the three answers

    public static void GrantingMakesItRightAndTheMemoryRemains()
    {
        Simulation sim = QuietWinter();
        Play.Reckon(sim, Play.Grant);

        MemoryReadout story = sim.Memories("r8").Single();
        Check.That(story.MadeRight, "the story is made right");
        Check.Same("m2 9 50 True 0", $"{story.Id} {story.Year} {story.Strength} {story.Secondhand} {story.Loyalty}", "the memory remains as it was, and costs nothing now");
        Check.That(story.Line.EndsWith("It has been made right and costs the Keeper nothing now. The memory stays.", StringComparison.Ordinal), "its line says so: " + story.Line);
        MemoryReadout own = sim.Memories("r7").Single();
        Check.That(own.MadeRight && own.Loyalty == 0, "one remedy answers every memory of that harm, the mother's own included");

        WhyReadout why = sim.Why("r8");
        Check.Same("standing:50,family-story.avoidable:0,keepers-own:3,expectation:2,demand-granted:2", string.Join(",", why.Contributions.Select(part => part.Kind + ":" + part.Amount)),
            "the Why panel still lists the story, with nothing against it, and the grant after this year's Sealing");
        Check.Same(57, why.Total, "his loyalty: 50, the warm winter, and the grant");
        Check.Same(13, why.Moved, "which is 13 above the 44 he came into the year with");
        Check.That(!why.Line.Contains("never made right"), "nothing from before the run costs the Keeper now: " + why.Line);
        Check.Same("At the Reckoning of year 20 the Keeper granted at least adequate heat for the Lindqvist household, as Elias Lindqvist asked.", why.Contributions[^1].Line, "the grant is explained");
        Check.Same(60 + 3 + 2 + 2, Loyalty(sim, "r7"), "Hanna Lindqvist gains the twelve points back, and two for standing behind a demand that was granted");

        ChronicleEntry entry = sim.Chronicle().Years.Single().Entries.Single(one => one.Kind == "demand");
        Check.Same("At the Reckoning Elias Lindqvist brought the family’s story of the winter of year 9, when Hanna Lindqvist came to harm, and asked for at least adequate heat for the Lindqvist household in the winter of year 21. "
            + "Ilse Brandt granted it. The story was made right, and it is still remembered.", entry.Line, "the Chronicle records it");
        Check.That(sim.CanonicalText().Contains("memory m2 holder=r8 type=family-story.avoidable year=9 event=e1 victim=r7 about=r1 weight=-12 strength=50 secondhand=yes made-right=yes\n"), "the state keeps the memory, made right");
    }

    public static void RefusingCostsLoyaltyAndTheStoryStays()
    {
        Simulation sim = QuietWinter();
        Play.Reckon(sim, Play.Refuse);
        MemoryReadout story = sim.Memories("r8").Single();
        Check.That(!story.MadeRight && story.Loyalty == -6, "the story is not made right and still costs six");
        Check.Same(50 - 6 + 3 + 2 - 4, Loyalty(sim, "r8"), "Elias Lindqvist loses four more for the refusal");
        Check.Same(60 - 12 + 3 + 2 - 4, Loyalty(sim, "r7"), "and so does his mother, who stood behind him");
        Check.That(sim.Why("r8").Line.Contains("Memories from before year 20 that were never made right cost the Keeper 6"), "the Why panel still says what the story costs: " + sim.Why("r8").Line);
        Check.That(sim.Chronicle().Years.Single().Entries.Single(one => one.Kind == "demand").Line.EndsWith("Ilse Brandt refused.", StringComparison.Ordinal), "the Chronicle records the refusal");
    }

    public static void APromiseLeavesTheStoryOpen()
    {
        Simulation sim = QuietWinter();
        Play.Reckon(sim, Play.Promise);
        Check.That(!sim.Memories("r8").Single().MadeRight, "a promise makes nothing right yet");
        PromiseReadout promise = sim.Ledger().Promises.Single();
        Check.Same("heat h3 adequate 21 open", $"{promise.Kind} {promise.Household} {promise.Level} {promise.YearDue} {promise.State}", "the promise is in the ledger and comes due next winter");
        Check.Same(50 - 6 + 3 + 2, Loyalty(sim, "r8"), "and nobody's loyalty moves for it now");
    }

    // ---------------------------------------------------------------- the story beside this winter's grievance

    public static void AStoryIsHeardWithTheHouseholdsOwnGrievance()
    {
        Simulation sim = Play.Start(ColdAgain(), Grudge);
        Check.Same("r8", string.Join(",", Play.Winter(sim, "warm,adequate,cold", "r6").Harms.Select(harm => harm.Resident)), "the Lindqvist household goes cold again and Elias Lindqvist is harmed");
        AgendaItemReadout item = sim.Agenda().Items.Single();
        Check.Same("heat h3 adequate r8", $"{item.Demand} {item.Household} {item.Level} {item.Speaker}", "one demand for the household: no agenda holds the same demand twice");
        Check.That(item.Ground != "family-story", "it is this winter's grievance");
        Check.Same("e3,e1", string.Join(",", item.Harms.Select(harm => harm.Event)), "and the story is heard with it");
        Check.That(item.Line.Contains("\nA family story is heard with this demand. In the winter of year 9, when Ilse Brandt sealed the doors, the Lindqvist household went cold and Hanna Lindqvist had 9 days of frostbite, "
            + "and no Reckoning has answered for it. Granting this demand answers that too."), "the speech says so: " + item.Line);
        Check.That(!item.Line.Split('\n')[0].Contains("Hanna Lindqvist"), "this winter's speech names only this winter's harmed: " + item.Line);

        Play.Reckon(sim, Play.Grant);
        Check.That(sim.Memories("r8").All(memory => memory.MadeRight) && sim.Memories("r7").All(memory => memory.MadeRight), "one grant makes this winter's harm and the old story right");
        Check.Same(2, sim.Memories("r8").Count, "and both memories remain");
        Check.That(sim.Chronicle().Years.Single().Entries.Single(one => one.Kind == "demand").Line.EndsWith(
            "The family’s story of the winter of year 9, when Hanna Lindqvist came to harm, was heard with it and made right. It is still remembered.", StringComparison.Ordinal), "the Chronicle records the story with the demand");
    }

    // ---------------------------------------------------------------- the whole test, the page and the record

    public static void TestDPlaysFromStartToFinishAndReplays()
    {
        Simulation sim = QuietWinter();
        Play.Reckon(sim, Play.Grant);
        foreach ((string where, string line) in Play.Lines(sim))
        {
            Check.That(!line.Contains('{') && !line.Contains('}'), $"{where} still has a brace in it: {line}");
            if (where.EndsWith("Line") && line.Length > 0) Check.That(line.EndsWith('.'), $"{where} does not end a sentence: {line}");
        }
        ReplayResult replay = Simulation.Replay(sim.RunRecord().ToText());
        Check.That(replay.Matches, "the run replays to the same checksums: " + replay.Line);

        var bridge = new Bridge();
        JsonElement Read(string json) => JsonDocument.Parse(json).RootElement.Clone();
        Check.That(Read(bridge.StartRun(Grudge, Quiet())).GetProperty("accepted").GetBoolean(), "the page can start the state");
        JsonElement story = Read(bridge.Memories("r8"))[0];
        Check.Same("person True 50 -6", $"{story.GetProperty("landing").GetString()} {story.GetProperty("secondhand").GetBoolean()} {story.GetProperty("strength").GetInt32()} {story.GetProperty("loyalty").GetInt32()}",
            "the page is sent where the blame lands, with the rest of the memory");
        Check.Same(sim.Scenarios().Single(one => one.Id == Grudge).Title, "The inherited grudge", "the state is listed for the start screen");
    }

    // ---------------------------------------------------------------- data the reader refuses

    public static void AStoryThatMakesNoSenseIsRefusedBeforePlay()
    {
        Refused(text => text.Replace("\"event\": \"e1\", \"year\": 9", "\"event\": \"e2\", \"year\": 9"), "past harm e2 must be e1: past harms are numbered in order from e1");
        Refused(text => text.Replace("\"year\": 9, \"keeper\"", "\"year\": 20, \"keeper\""), "past harm e1: it happened before year 20");
        Refused(text => text.Replace("\"keeper\": \"r2\", \"resident\"", "\"keeper\": \"r9\", \"resident\""), "past harm e1: the Keeper of that year, r9, is not a resident");
        Refused(text => text.Replace("\"resident\": \"r4\"", "\"resident\": \"r9\""), "past harm e1: r9 is not a resident");
        Refused(text => text.Replace("\"resident\": \"r4\"", "\"resident\": \"r2\""), "past harm e1: the Keeper holds no memories, so a past harm befell somebody else");
        Refused(text => text.Replace("\"age\": 20", "\"age\": 5").Replace("\"resident\": \"r4\"", "\"resident\": \"r5\""), "past harm e1: r5 was not yet born in year 9");
        Refused(text => text.Replace("\"household\": \"h4\", \"level\": \"cold\"", "\"household\": \"h9\", \"level\": \"cold\""), "past harm e1: h9 is not a household");
        Refused(text => text.Replace("\"level\": \"cold\", \"risk\"", "\"level\": \"warm\", \"risk\""), "past harm e1: a harm from too little heat came at cold or adequate");
        Refused(text => text.Replace("\"draw\": 31", "\"draw\": 36"), "past harm e1: a harm happens when the draw is at or below the risk");
        Refused(text => text.Replace("\"kind\": \"frostbite\"", "\"kind\": \"winter-fever\""), "past harm e1: a harm from too little heat is frostbite");
        Refused(text => text.Replace("\"avoidability\": \"avoidable\"", "\"avoidability\": \"careless\""), "past harm e1: careless is not one of the four kinds of avoidability");
        Refused(text => text.Replace("{ \"holder\": \"r4\", \"event\": \"e1\" }", "{ \"holder\": \"r9\", \"event\": \"e1\" }"), "memory of e1: the holder, r9, is not a resident");
        Refused(text => text.Replace("{ \"holder\": \"r4\", \"event\": \"e1\" }", "{ \"holder\": \"r2\", \"event\": \"e1\" }"), "memory of e1: the Keeper holds no memories");
        Refused(text => text.Replace("{ \"holder\": \"r4\", \"event\": \"e1\" }", "{ \"holder\": \"r4\", \"event\": \"e7\" }"), "memory of e7: it is not one of the past harms");
        Refused(text => text.Replace("{ \"holder\": \"r4\", \"event\": \"e1\" }", "{ \"holder\": \"r5\", \"event\": \"e1\" }"), "r5 holds two memories of e1");
        Refused(text => text.Replace("{ \"holder\": \"r4\", \"event\": \"e1\" }", "{ \"holder\": \"r4\", \"event\": \"e1\", \"secondhand\": true }"), "memory of e1: r4 is whom it befell, so the memory is their own");
        Refused(text => text.Replace("\"secondhand\": true", "\"secondhand\": \"yes\""), "memory of e1: secondhand must be true or false");
        Refused(text => text.Replace("\"age\": 20", "\"age\": 5").Replace(", \"secondhand\": true", ""),
            "memory of e1: r5 was not yet born, so the memory can only be secondhand");
        Refused(text => text.Replace("\"parents\": [\"r2\"]", "\"parents\": [\"r9\"]"), "the parent of r1, r9, is not a resident");
        Refused(text => text.Replace("\"parents\": [\"r2\"]", "\"parents\": [\"r5\"]"), "resident r1: a parent, r5, must be older than their child");
        Refused(text => text.Replace("\"parents\": [\"r2\"]", "\"parents\": [\"r2\", \"r2\"]"), "resident r1 has at most two parents, each named once");
    }

    private static void Refused(Func<string, string> change, string because)
    {
        string? problem = null;
        try
        {
            List<(string Name, string Text)> files = Play.FilesWithoutScenarios();
            files.Add(("data/scenarios/town.json", change(Line("\"fairness\"", "r2").ScenarioText())));
            GameData.FromFiles(files);
        }
        catch (InvalidDataException refusal)
        {
            problem = refusal.Message;
        }
        Check.That(problem is not null, $"a story that should be refused ({because}) was accepted");
        Check.That(problem!.StartsWith("data/scenarios/town.json: ", StringComparison.Ordinal), "the refusal names the file: " + problem);
        Check.That(problem.Contains(because), $"the refusal should say \"{because}\", and says: {problem}");
    }
}
