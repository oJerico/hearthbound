using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using InheritTheWinter.Sim;

namespace InheritTheWinter.SimTests;

/// <summary>The contract's ground rules and the code rules in docs/RULES.md, checked on the whole simulation.</summary>
public static class GroundRuleTests
{
    /// <summary>Ground rule 1: a rejected command changes nothing, in any phase.</summary>
    public static void ARejectedCommandChangesNothing()
    {
        var sim = new Simulation();
        Unchanged(sim, () => sim.SetHeat("h1", "warm"), "no-run");
        Unchanged(sim, () => sim.AssignApprentice("r6"), "no-run");
        Unchanged(sim, () => sim.SealDoors(), "no-run");
        Unchanged(sim, () => sim.ResolveWinter(), "no-run");
        Unchanged(sim, () => sim.AnswerItem("a1", "grant"), "no-run");
        Unchanged(sim, () => sim.CloseReckoning(), "no-run");
        Unchanged(sim, () => sim.StartRun("nowhere", 5), "unknown-scenario");

        Play.Accepted(sim.StartRun(Play.BadWinter, 11), "StartRun");
        Unchanged(sim, () => sim.SealDoors(), "household-without-heat");
        Play.Heat(sim, "warm,adequate");
        Play.Accepted(sim.AssignApprentice("r7"), "AssignApprentice r7");
        Unchanged(sim, () => sim.StartRun(Play.BadWinter, 12), "run-already-started");
        Unchanged(sim, () => sim.SetHeat("h3", "adequate"), "budget-exceeded");
        Unchanged(sim, () => sim.SetHeat("h3", "warm"), "budget-exceeded");
        Unchanged(sim, () => sim.SetHeat("h4", "cold"), "unknown-household");
        Unchanged(sim, () => sim.SetHeat("h3", "tepid"), "unknown-level");
        Unchanged(sim, () => sim.AssignApprentice("r1"), "cannot-hold-place");
        Unchanged(sim, () => sim.AssignApprentice("r4"), "cannot-hold-place");
        Unchanged(sim, () => sim.AssignApprentice("r8"), "cannot-hold-place");
        Unchanged(sim, () => sim.AssignApprentice("nobody"), "unknown-resident");
        Unchanged(sim, () => sim.SealDoors(), "household-without-heat");
        Unchanged(sim, () => sim.ResolveWinter(), "wrong-phase");
        Unchanged(sim, () => sim.AnswerItem("a1", "grant"), "wrong-phase");
        Unchanged(sim, () => sim.CloseReckoning(), "wrong-phase");

        Play.Accepted(sim.SetHeat("h3", "cold"), "SetHeat h3 cold");
        Play.Accepted(sim.SealDoors(), "SealDoors");
        Unchanged(sim, () => sim.StartRun(Play.BadWinter, 12), "run-already-started");
        Unchanged(sim, () => sim.SetHeat("h3", "cold"), "wrong-phase");
        Unchanged(sim, () => sim.AssignApprentice("none"), "wrong-phase");
        Unchanged(sim, () => sim.SealDoors(), "wrong-phase");
        Unchanged(sim, () => sim.AnswerItem("a1", "grant"), "wrong-phase");
        Unchanged(sim, () => sim.CloseReckoning(), "wrong-phase");

        Play.Accepted(sim.ResolveWinter(), "ResolveWinter");
        Unchanged(sim, () => sim.SetHeat("h1", "cold"), "wrong-phase");
        Unchanged(sim, () => sim.AssignApprentice("r6"), "wrong-phase");
        Unchanged(sim, () => sim.SealDoors(), "wrong-phase");
        Unchanged(sim, () => sim.ResolveWinter(), "wrong-phase");
        Unchanged(sim, () => sim.StartRun(Play.BadWinter, 12), "run-already-started");

        // The Reckoning. Seed 11 with this allocation brings a demand, so there is an item to answer wrongly.
        string item = sim.Agenda().Items[0].Id;
        Unchanged(sim, () => sim.AnswerItem("a9", "grant"), "unknown-item");
        Unchanged(sim, () => sim.AnswerItem("", "grant"), "unknown-item");
        Unchanged(sim, () => sim.AnswerItem(item, "shrug"), "unknown-answer");
        Unchanged(sim, () => sim.AnswerItem(item, ""), "unknown-answer");
        Unchanged(sim, () => sim.CloseReckoning(), "items-unanswered");
        Play.Accepted(sim.AnswerItem(item, "promise"), "AnswerItem");
        Unchanged(sim, () => sim.AnswerItem(item, "refuse"), "already-answered");
        Unchanged(sim, () => sim.AnswerItem(item, "promise"), "already-answered");
        foreach (AgendaItemReadout other in sim.Agenda().Items.Where(one => one.Answer == "")) Play.Accepted(sim.AnswerItem(other.Id, "refuse"), "AnswerItem");

        Play.Accepted(sim.CloseReckoning(), "CloseReckoning");
        Unchanged(sim, () => sim.AnswerItem(item, "grant"), "wrong-phase");
        Unchanged(sim, () => sim.CloseReckoning(), "wrong-phase");
        Unchanged(sim, () => sim.SetHeat("h1", "cold"), "wrong-phase");
        Unchanged(sim, () => sim.SealDoors(), "wrong-phase");
        Unchanged(sim, () => sim.ResolveWinter(), "wrong-phase");
        Unchanged(sim, () => sim.StartRun(Play.BadWinter, 12), "run-already-started");
    }

    public static void ARejectedWarmPlaceChangesNothing()
    {
        var town = new Town { Budget = 9, WarmPlaces = 1 };
        town.Household(40, 30);
        town.Household(30);
        town.Household(30);
        Simulation sim = town.Start(4);
        Play.Accepted(sim.SetHeat("h1", "warm"), "SetHeat h1 warm");
        Unchanged(sim, () => sim.SetHeat("h2", "warm"), "no-warm-place");
    }

    /// <summary>
    /// The rules record facts and never sentences, so an accepted command needs no template. A run on data with no
    /// templates at all goes the same way as the usual run, checksum for checksum.
    /// </summary>
    public static void AnAcceptedCommandNeedsNoTemplate()
    {
        int answered = 0;
        for (int seed = 1; seed <= 10; seed++)
        {
            Simulation usual = Play.Start(seed);
            var bare = new Simulation(Play.DataWithoutTemplates());
            Play.Accepted(bare.StartRun(Play.BadWinter, seed), "StartRun without templates");
            foreach (Simulation sim in new[] { usual, bare })
            {
                Play.Heat(sim, "warm,cold,adequate");
                Play.Accepted(sim.SetHeat("h3", "cold"), "SetHeat h3 cold");
                Play.Accepted(sim.SetHeat("h2", "adequate"), "SetHeat h2 adequate");
                Play.Accepted(sim.AssignApprentice(seed % 2 == 0 ? "r6" : "none"), "AssignApprentice");
                Play.Accepted(sim.SealDoors(), "SealDoors");
                Play.Accepted(sim.ResolveWinter(), "ResolveWinter");
            }
            // The Reckoning too. The usual run says which items there are, and the bare run is given the same answers.
            string[] answers = { Play.Grant, Play.Promise, Play.Refuse };
            foreach (AgendaItemReadout item in usual.Agenda().Items)
            {
                string answer = answers[(seed + item.Slot) % answers.Length];
                if (!usual.AnswerItem(item.Id, answer).Accepted) Play.Accepted(usual.AnswerItem(item.Id, answer = Play.Promise), "AnswerItem");
                Play.Accepted(bare.AnswerItem(item.Id, answer), "AnswerItem without templates");
                answered++;
            }
            Play.Accepted(usual.CloseReckoning(), "CloseReckoning");
            Play.Accepted(bare.CloseReckoning(), "CloseReckoning without templates");
            Check.Same(Play.Facts(usual), Play.Facts(bare), $"seed {seed}: the run with templates and the run without");
            Check.That(Simulation.Replay(bare.RunRecord()).Matches, $"seed {seed}: the record made without templates replays on the built-in data");
        }
        Check.That(answered >= 5, $"ten winters should bring demands to answer, and brought {answered}");
    }

    /// <summary>
    /// A command that fails outright, not one that is rejected, still leaves the run as it was. Here every rejection
    /// fails, because its line has no template to be built from. The run is unchanged each time and can be finished.
    /// </summary>
    public static void ACommandThatFailsLeavesTheRunIntact()
    {
        Simulation usual = Play.Start(7);
        var bare = new Simulation(Play.DataWithoutTemplates());
        Fails(bare, () => bare.SetHeat("h1", "warm"), "a command before the run starts");
        Fails(bare, () => bare.StartRun("nowhere", 7), "an unknown starting state");
        Play.Accepted(bare.StartRun(Play.BadWinter, 7), "StartRun");

        Fails(bare, () => bare.SealDoors(), "sealing with no heat set");
        Play.Heat(bare, "warm,adequate");
        Fails(bare, () => bare.SetHeat("h3", "warm"), "heat over the budget");
        Fails(bare, () => bare.SetHeat("h9", "cold"), "an unknown household");
        Fails(bare, () => bare.AssignApprentice("r1"), "the Keeper as apprentice");
        Fails(bare, () => bare.ResolveWinter(), "the winter before the doors are sealed");
        Play.Accepted(bare.SetHeat("h3", "cold"), "SetHeat h3 cold");
        Play.Accepted(bare.AssignApprentice("none"), "AssignApprentice none");
        Play.Accepted(bare.SealDoors(), "SealDoors");
        Fails(bare, () => bare.SealDoors(), "sealing twice");
        Play.Accepted(bare.ResolveWinter(), "ResolveWinter");
        Fails(bare, () => bare.ResolveWinter(), "the winter twice");

        Play.Winter(usual, "warm,adequate,cold");
        string item = usual.Agenda().Items[0].Id;
        Fails(bare, () => bare.AnswerItem("a9", "grant"), "an unknown item");
        Fails(bare, () => bare.AnswerItem(item, "shrug"), "an unknown answer");
        Fails(bare, () => bare.CloseReckoning(), "closing with an item unanswered");
        foreach (AgendaItemReadout one in usual.Agenda().Items)
        {
            Play.Accepted(usual.AnswerItem(one.Id, "refuse"), "AnswerItem");
            Play.Accepted(bare.AnswerItem(one.Id, "refuse"), "AnswerItem without templates");
        }
        Fails(bare, () => bare.AnswerItem(item, "grant"), "a second answer");
        Play.Accepted(usual.CloseReckoning(), "CloseReckoning");
        Play.Accepted(bare.CloseReckoning(), "CloseReckoning");
        Fails(bare, () => bare.CloseReckoning(), "closing twice");
        Check.Same(Play.Facts(usual), Play.Facts(bare), "the run that met fourteen failures ends where the usual run ends");

        static void Fails(Simulation sim, Func<CommandResult> command, string what)
        {
            string before = Play.Facts(sim);
            bool failed = false;
            try
            {
                command();
            }
            catch (InvalidDataException)
            {
                failed = true;
            }
            Check.That(failed, $"{what}: with no templates the rejection cannot be put into words, so the command fails");
            Check.Same(before, Play.Facts(sim), $"{what}: everything after the command failed");
        }
    }

    /// <summary>Ground rule 2: a readout never changes the simulation and can be called any number of times, in any order.</summary>
    public static void AReadoutNeverChangesTheSimulation()
    {
        var sim = new Simulation();
        ReadEverythingTwiceAndCompare(sim, "before a run");
        Play.Accepted(sim.StartRun(Play.BadWinter, 21), "StartRun");
        ReadEverythingTwiceAndCompare(sim, "at the start of the Sealing");
        Play.Heat(sim, "cold,warm,adequate");
        ReadEverythingTwiceAndCompare(sim, "with a draft");
        Play.Accepted(sim.SealDoors(), "SealDoors");
        ReadEverythingTwiceAndCompare(sim, "in Winter");
        Play.Accepted(sim.ResolveWinter(), "ResolveWinter");
        ReadEverythingTwiceAndCompare(sim, "at the Reckoning");
        Check.That(sim.Agenda().Items.Count > 0, "seed 21 brings a demand to the Reckoning");
        Play.Accepted(sim.AnswerItem(sim.Agenda().Items[0].Id, "promise"), "AnswerItem");
        ReadEverythingTwiceAndCompare(sim, "with a promise in the ledger");
        Play.Reckon(sim, Play.Grant);
        ReadEverythingTwiceAndCompare(sim, "at the Turn of the year");
    }

    /// <summary>The forecast uses no dice, and looking at it, or at anything else, cannot change what the winter does.</summary>
    public static void LookingAtTheForecastNeverChangesTheWinter()
    {
        for (int seed = 1; seed <= 25; seed++)
        {
            Simulation looked = Play.Start(seed);
            Simulation blind = Play.Start(seed);
            foreach ((string household, string level) in new[] { ("h1", "cold"), ("h2", "warm"), ("h3", "adequate") })
            {
                for (int times = 0; times < 3; times++) looked.Forecast();
                Play.Readouts(looked);
                Play.Accepted(looked.SetHeat(household, level), "SetHeat");
                Play.Accepted(blind.SetHeat(household, level), "SetHeat");
            }
            Check.Same(0, looked.WinterDraws, "viewing the forecast draws nothing");
            looked.Forecast();
            Play.Accepted(looked.SealDoors(), "SealDoors");
            Play.Accepted(blind.SealDoors(), "SealDoors");
            for (int times = 0; times < 3; times++) looked.Forecast();
            Play.Accepted(looked.ResolveWinter(), "ResolveWinter");
            Play.Accepted(blind.ResolveWinter(), "ResolveWinter");
            Check.Same(Play.Snapshot(blind), Play.Snapshot(looked), $"seed {seed}: the run that looked and the run that did not");
        }
    }

    /// <summary>Ground rule 3: every list comes back in ID order, whatever order the data file uses, and r2 comes before r10.</summary>
    public static void ListsComeBackInIdOrder()
    {
        var town = new Town { Budget = 20 };
        town.Household(40, 30, 20, 21, 22);
        town.Household(23, 24, 25, 26, 27, 28, 29);
        // Turn the data file upside down: the last resident and the last household come first.
        string[] lines = town.ScenarioText().Split('\n');
        var residents = lines.Where(line => line.Contains("\"id\": \"r")).Reverse().Select(line => line.TrimEnd(',')).ToList();
        var households = lines.Where(line => line.Contains("\"id\": \"h")).Reverse().Select(line => line.TrimEnd(',')).ToList();
        string shuffled = string.Join("\n", lines.Where(line => !line.Contains("\"id\": \"r") && !line.Contains("\"id\": \"h")))
            .Replace("\"households\": [", "\"households\": [\n" + string.Join(",\n", households))
            .Replace("\"residents\": [", "\"residents\": [\n" + string.Join(",\n", residents));
        List<(string Name, string Text)> files = Play.FilesWithoutScenarios();
        files.Add(("data/scenarios/town.json", shuffled));
        var sim = new Simulation(GameData.FromFiles(files));
        Play.Accepted(sim.StartRun("town", 1), "StartRun");

        Check.Same("r1,r2,r3,r4,r5,r6,r7,r8,r9,r10,r11,r12", string.Join(",", sim.Residents().Select(resident => resident.Id)), "residents");
        Check.Same("h1,h2", string.Join(",", sim.Households().Select(household => household.Id)), "households");
        Check.Same("r6,r7,r8,r9,r10,r11,r12", string.Join(",", sim.Households()[1].Members), "a household's members");
        Check.Same("r3,r4,r5,r6,r7,r8,r9,r10,r11,r12", string.Join(",", sim.Settlement().ApprenticeCandidates), "apprentice candidates");
        WinterReportReadout report = Play.Winter(sim, "cold,cold");
        Check.Same(string.Join(",", report.Harms.Select(harm => harm.Resident).OrderBy(id => int.Parse(id[1..]))),
            string.Join(",", report.Harms.Select(harm => harm.Resident)), "harms");
        Check.That(report.Harms.Count >= 2, "twelve residents in the cold give harms to put in order");
        Check.Same(string.Join(",", report.Unharmed.OrderBy(id => int.Parse(id[1..]))), string.Join(",", report.Unharmed), "the unharmed");
    }

    /// <summary>Ground rule 7: every line a client is given is finished text.</summary>
    public static void EveryLineIsFinishedText()
    {
        int checkedLines = 0;
        for (int seed = 1; seed <= 30; seed++)
        {
            Simulation sim = Play.Start(seed);
            checkedLines += CheckLines(sim);
            Play.Heat(sim, seed % 2 == 0 ? "cold,adequate,warm" : "adequate,cold");
            checkedLines += CheckLines(sim);
            if (seed % 2 == 1) Play.Accepted(sim.SetHeat("h3", "cold"), "SetHeat h3 cold");
            Play.Accepted(sim.AssignApprentice(seed % 3 == 0 ? "r5" : "none"), "AssignApprentice");
            Play.Accepted(sim.SealDoors(), "SealDoors");
            checkedLines += CheckLines(sim);
            Play.Accepted(sim.ResolveWinter(), "ResolveWinter");
            checkedLines += CheckLines(sim);
            Play.Reckon(sim, Play.Grant, Play.Promise, Play.Refuse);
            checkedLines += CheckLines(sim);
        }
        Check.That(checkedLines > 1000, "the readouts hold plenty of text to check");
    }

    /// <summary>Ground rule 4 and docs/RULES.md: whole numbers only. No fraction is stored, passed, returned or worked with.</summary>
    public static void TheSimulationUsesWholeNumbersOnly()
    {
        Type[] fractions = { typeof(float), typeof(double), typeof(decimal), typeof(Half) };
        const BindingFlags all = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
        int looked = 0;
        foreach (Type type in typeof(Simulation).Assembly.GetTypes())
        {
            foreach (FieldInfo field in type.GetFields(all)) Whole(field.FieldType, $"{type.Name}.{field.Name}");
            foreach (MethodBase method in type.GetMethods(all).Cast<MethodBase>().Concat(type.GetConstructors(all)))
            {
                foreach (ParameterInfo parameter in method.GetParameters()) Whole(parameter.ParameterType, $"{type.Name}.{method.Name}({parameter.Name})");
                if (method is MethodInfo returns) Whole(returns.ReturnType, $"{type.Name}.{method.Name} returns");
                foreach (LocalVariableInfo local in method.GetMethodBody()?.LocalVariables ?? Array.Empty<LocalVariableInfo>())
                {
                    Whole(local.LocalType, $"a local in {type.Name}.{method.Name}");
                }
                looked++;
            }
        }
        Check.That(looked > 100, "the check looked at the simulation's methods");

        void Whole(Type used, string where)
        {
            Type plain = Nullable.GetUnderlyingType(used) ?? (used.HasElementType ? used.GetElementType()! : used);
            Check.That(Array.IndexOf(fractions, plain) < 0, $"{where} is a {plain.Name}, and the simulation uses whole numbers only");
        }
    }

    /// <summary>
    /// docs/RULES.md: the simulation contains no Godot code and no browser code, uses no downloaded packages, never
    /// reads the clock, and takes every random draw from its own seeded streams. This reads what the built library
    /// refers to, so a forbidden call anywhere in it fails here.
    /// </summary>
    public static void TheSimulationRefersToNothingForbidden()
    {
        Assembly library = typeof(Simulation).Assembly;
        foreach (AssemblyName other in library.GetReferencedAssemblies())
        {
            Check.That(other.Name!.StartsWith("System.", StringComparison.Ordinal), $"the simulation refers to {other.Name}, which is not part of .NET itself");
        }

        string[] forbiddenTypes =
        {
            "System.DateTime", "System.DateTimeOffset", "System.TimeProvider", "System.Diagnostics.Stopwatch", "System.Environment",
            "System.Random", "System.Guid", "System.HashCode", "System.Security.Cryptography.RandomNumberGenerator",
            "System.Single", "System.Double", "System.Decimal", "System.Half", "System.Math" + "F",
            "System.Threading.Thread", "System.Threading.Tasks.Task", "System.Threading.Tasks.Parallel",
        };
        string[] forbiddenNamespaces = { "Godot", "System.Runtime.InteropServices.JavaScript", "Microsoft.JSInterop", "System.Net", "System.Threading.Tasks" };

        using FileStream file = File.OpenRead(library.Location);
        using var portable = new PEReader(file);
        MetadataReader reader = portable.GetMetadataReader();
        int seen = 0;
        foreach (TypeReferenceHandle handle in reader.TypeReferences)
        {
            TypeReference reference = reader.GetTypeReference(handle);
            string space = reader.GetString(reference.Namespace);
            string name = space + "." + reader.GetString(reference.Name);
            seen++;
            Check.That(Array.IndexOf(forbiddenTypes, name) < 0, $"the simulation refers to {name}");
            foreach (string forbidden in forbiddenNamespaces)
            {
                Check.That(space != forbidden && !space.StartsWith(forbidden + ".", StringComparison.Ordinal), $"the simulation refers to {name}");
            }
        }
        Check.That(seen > 20, "the check read the library's references");
    }

    private static void Unchanged(Simulation sim, Func<CommandResult> command, string reason)
    {
        string before = Play.Snapshot(sim);
        Play.Rejected(command(), reason, "a command that must be rejected");
        Check.Same(before, Play.Snapshot(sim), $"everything after a command rejected as {reason}");
    }

    private static void ReadEverythingTwiceAndCompare(Simulation sim, string when)
    {
        string state = sim.CanonicalText();
        int draws = sim.WinterDraws;
        string first = Play.Readouts(sim);
        // Again, in another order, and some of them several times.
        sim.WinterReport();
        sim.Ledger();
        sim.Agenda();
        sim.Agenda();
        sim.Memories("r7");
        sim.Why("r8");
        sim.Why("r7");
        sim.Why("r7");
        sim.Forecast();
        sim.Forecast();
        sim.RunRecord();
        sim.Residents();
        sim.Households();
        sim.Settlement();
        sim.Run();
        sim.Scenarios();
        Check.Same(first, Play.Readouts(sim), $"{when}: the readouts say the same the second time");
        Check.Same(state, sim.CanonicalText(), $"{when}: the state");
        Check.Same(draws, sim.WinterDraws, $"{when}: the random stream");
    }

    private static int CheckLines(Simulation sim)
    {
        List<(string Where, string Text)> lines = Play.Lines(sim);
        foreach ((string where, string text) in lines)
        {
            Check.That(!text.Contains('{') && !text.Contains('}'), $"{where} still has a brace in it: {text}");
            if (where.EndsWith("Line") && text.Length > 0)
            {
                Check.That(char.IsUpper(text[0]) || char.IsDigit(text[0]), $"{where} does not start a sentence: {text}");
                Check.That(text.EndsWith('.'), $"{where} does not end a sentence: {text}");
            }
        }
        return lines.Count;
    }
}
