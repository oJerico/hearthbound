using System.Collections;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using InheritTheWinter.Sim;

namespace InheritTheWinter.SimTests;

/// <summary>Shorthand the tests share: starting runs, asserting on command results and taking snapshots.</summary>
internal static class Play
{
    public const string BadWinter = "bad-winter";

    /// <summary>The built-in bad winter, started and waiting at the Sealing.</summary>
    public static Simulation Start(int seed = 1, string scenario = BadWinter)
    {
        var sim = new Simulation();
        Accepted(sim.StartRun(scenario, seed), "StartRun");
        return sim;
    }

    public static void Accepted(CommandResult result, string what)
    {
        Check.That(result.Accepted, $"{what} should be accepted, but was rejected as {result.Reason}: {result.Line}");
        Check.Same("", result.Reason, $"{what}: an accepted command carries no reason");
    }

    public static void Rejected(CommandResult result, string reason, string what)
    {
        Check.That(!result.Accepted, $"{what} should be rejected as {reason}, but was accepted");
        Check.Same(reason, result.Reason, $"{what}: the reason");
        Check.That(result.Line.Length > 0, $"{what}: a rejection comes with a finished line");
        Finished(result.Line, what);
    }

    /// <summary>Sets a heat level for each household in turn, h1 first. "warm,cold,adequate" is the usual bad winter.</summary>
    public static void Heat(Simulation sim, string levels)
    {
        string[] each = levels.Split(',');
        for (int at = 0; at < each.Length; at++) Accepted(sim.SetHeat("h" + (at + 1), each[at]), $"SetHeat h{at + 1} {each[at]}");
    }

    /// <summary>Drafts the heat and the apprentice, seals the doors and runs the winter.</summary>
    public static WinterReportReadout Winter(Simulation sim, string levels, string apprentice = "none")
    {
        Heat(sim, levels);
        Accepted(sim.AssignApprentice(apprentice), "AssignApprentice " + apprentice);
        Accepted(sim.SealDoors(), "SealDoors");
        Accepted(sim.ResolveWinter(), "ResolveWinter");
        return sim.WinterReport();
    }

    public const string Grant = "grant", Promise = "promise", Refuse = "refuse";

    /// <summary>
    /// Answers every item on the agenda that still waits, in slot order, and closes the Reckoning. The answers are
    /// taken in turn from the list and the last one is repeated. A grant that does not fit next winter's heat becomes a promise.
    /// </summary>
    public static void Reckon(Simulation sim, params string[] answers)
    {
        List<AgendaItemReadout> items = sim.Agenda().Items.Where(item => item.Answer == "").ToList();
        for (int at = 0; at < items.Count; at++)
        {
            string answer = answers.Length == 0 ? Refuse : answers[Math.Min(at, answers.Length - 1)];
            CommandResult result = sim.AnswerItem(items[at].Id, answer);
            if (!result.Accepted && result.Reason == "grant-impossible") result = sim.AnswerItem(items[at].Id, Promise);
            Accepted(result, $"AnswerItem {items[at].Id} {answer}");
        }
        Accepted(sim.CloseReckoning(), "CloseReckoning");
    }

    /// <summary>A finished line has no template brace left in it and starts with a capital letter or a digit.</summary>
    public static void Finished(string line, string where)
    {
        Check.That(!line.Contains('{') && !line.Contains('}'), $"{where}: the line still has a brace in it: {line}");
        Check.That(line.Length == 0 || char.IsUpper(line[0]) || char.IsDigit(line[0]), $"{where}: the line does not start a sentence: {line}");
    }

    /// <summary>
    /// Everything ground rule 1 says a rejected command must leave alone: the state, the random streams, the ID
    /// counters, the command log, the phase, the drafts and the checksums, with every readout beside them.
    /// </summary>
    public static string Snapshot(Simulation sim)
    {
        var text = new StringBuilder();
        text.Append(sim.CanonicalText());
        text.Append("draws ").Append(sim.WinterDraws).Append('\n');
        text.Append(sim.RunRecord().ToText());
        text.Append(Readouts(sim));
        return text.ToString();
    }

    /// <summary>The same without the readouts: only what the run holds. It needs no template, so it works on any data.</summary>
    public static string Facts(Simulation sim) =>
        sim.CanonicalText() + "draws " + sim.WinterDraws + "\n" + sim.RunRecord().ToText();

    /// <summary>
    /// The built-in data with every template taken away. Any line of text now fails, so a run on this data shows
    /// which steps depend on the wording. It skips the check that <see cref="GameData.FromFiles"/> makes.
    /// </summary>
    public static GameData DataWithoutTemplates() =>
        new(GameData.BuiltIn.Version, new Templates(new Dictionary<string, string>(StringComparer.Ordinal)),
            GameData.BuiltIn.Memories, GameData.BuiltIn.Scenarios);

    /// <summary>The built-in data files without the starting states, for a test that brings its own.</summary>
    public static List<(string Name, string Text)> FilesWithoutScenarios() =>
        GameData.BuiltInFiles().Where(file => !file.Name.StartsWith("data/scenarios/", StringComparison.Ordinal)).ToList();

    /// <summary>Every readout, written out field by field.</summary>
    public static string Readouts(Simulation sim)
    {
        var text = new StringBuilder();
        Dump(text, "Scenarios", sim.Scenarios());
        Dump(text, "Run", sim.Run());
        Dump(text, "Settlement", sim.Settlement());
        Dump(text, "Households", sim.Households());
        Dump(text, "Residents", sim.Residents());
        Dump(text, "Forecast", sim.Forecast());
        Dump(text, "WinterReport", sim.WinterReport());
        Dump(text, "Agenda", sim.Agenda());
        Dump(text, "Ledger", sim.Ledger());
        if (sim.VoteResult() is VoteReadout vote) Dump(text, "VoteResult", vote);
        if (sim.Leadership() is LeadershipReadout leadership) Dump(text, "Leadership", leadership);
        if (sim.Succession() is SuccessionReadout succession) Dump(text, "Succession", succession);
        foreach (var person in sim.Residents()) Dump(text, "Dials", sim.Dials(person.Id));
        Dump(text, "Chronicle", sim.Chronicle());
        // One Why and one list of memories for each resident, and one for a resident nobody knows.
        foreach (string resident in sim.Residents().Select(one => one.Id).Append("r0"))
        {
            Dump(text, $"Why({resident})", sim.Why(resident));
            Dump(text, $"Memories({resident})", sim.Memories(resident));
        }
        Dump(text, "RunRecord", sim.RunRecord());
        return text.ToString();
    }

    /// <summary>Every string in every readout, for checks that apply to all the text a client can be shown.</summary>
    public static List<(string Where, string Text)> Lines(Simulation sim)
    {
        var lines = new List<(string, string)>();
        foreach (string row in Readouts(sim).Split('\n'))
        {
            int at = row.IndexOf(" = \"", StringComparison.Ordinal);
            if (at > 0 && (row[..at].EndsWith("Line") || row[..at].EndsWith("Name") || row[..at].EndsWith("Intro") || row[..at].EndsWith("Title")))
            {
                lines.Add((row[..at], row[(at + 4)..^1]));
            }
        }
        return lines;
    }

    private static void Dump(StringBuilder text, string path, object? value)
    {
        switch (value)
        {
            case null:
                text.Append(path).Append(" = null\n");
                break;
            case string words:
                // One physical row per property, including multi-line warnings on demand cards.
                string escaped = words.Replace("\\", "\\\\").Replace("\n", "\\n").Replace("\r", "\\r");
                text.Append(path).Append(" = \"").Append(escaped).Append("\"\n");
                break;
            case int or bool:
                text.Append(path).Append(" = ").Append(value).Append('\n');
                break;
            case IEnumerable list:
                int at = 0;
                foreach (object? item in list) Dump(text, $"{path}[{at++}]", item);
                text.Append(path).Append(".Count = ").Append(at).Append('\n');
                break;
            default:
                foreach (PropertyInfo property in value.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance)
                    .Where(property => property.Name != "EqualityContract").OrderBy(property => property.Name, StringComparer.Ordinal))
                {
                    Dump(text, path + "." + property.Name, property.GetValue(value));
                }
                break;
        }
    }
}

/// <summary>
/// A small settlement a test builds for itself, so that each rule can be shown on the simplest state that needs it.
/// It goes through the same data reader as the built-in starting states.
/// </summary>
internal sealed class Town
{
    private readonly List<string> households = new();
    private readonly List<string> residents = new();
    private int residentCount;

    public int Budget = 6;
    public int Cold = 0, Adequate = 2, Warm = 3;
    public int WarmPlaces = 1;
    public int Year = 1;
    public string Keeper = "r1";
    public string Engineer = "r2";
    public string Apprentice = "";

    /// <summary>
    /// More of the starting state, as JSON members that each end in a comma: ties, a challenge, promises already in
    /// the ledger or family stories. It goes in before the households.
    /// </summary>
    public string Extra = "";

    /// <summary>The loyalty the residents added next will start with.</summary>
    public int Loyalty = 50;

    /// <summary>The values the residents added next will hold, as the inside of a JSON list.</summary>
    public string Values = "\"fairness\"";

    /// <summary>The parents the residents added next will have, as the inside of a JSON list. Empty means none are named.</summary>
    public string Parents = "";

    /// <summary>The heat the households added next had last winter. The empty string means they have no winter behind them.</summary>
    public string LastWinter = "adequate";

    /// <summary>Adds a household with one member for each age given. Returns the new members' IDs.</summary>
    public string[] Household(params int[] ages)
    {
        string id = "h" + (households.Count + 1);
        households.Add($"{{ \"id\": \"{id}\", \"name\": \"House{households.Count + 1}\", \"lastWinter\": \"{LastWinter}\" }}");
        var ids = new List<string>();
        foreach (int age in ages)
        {
            string resident = "r" + ++residentCount;
            ids.Add(resident);
            residents.Add($"{{ \"id\": \"{resident}\", \"name\": \"Person{residentCount}\", \"age\": {age}, \"household\": \"{id}\", "
                + "\"traits\": [\"a\", \"b\", \"c\"], \"values\": [" + Values + "], \"loyalty\": " + Loyalty
                + (Parents == "" ? "" : ", \"parents\": [" + Parents + "]") + " }");
        }
        return ids.ToArray();
    }

    public string ScenarioText(string id = "town")
    {
        // The Keeper has no loyalty to the Keeper, so that field is taken off their line.
        var people = residents.Select(line => line.Contains($"\"id\": \"{Keeper}\"") ? Regex.Replace(line, ", \"loyalty\": [0-9]+", "") : line);
        return "{ \"id\": \"" + id + "\", \"title\": \"A test town\", \"intro\": \"A town for one test.\", \"year\": " + Year + ",\n"
            + "  \"heat\": { \"budget\": " + Budget + ", \"cost\": { \"cold\": " + Cold + ", \"adequate\": " + Adequate + ", \"warm\": " + Warm + " }, \"warmPlaces\": " + WarmPlaces + " },\n"
            + "  \"keeper\": \"" + Keeper + "\", \"furnaceEngineer\": \"" + Engineer + "\", \"apprentice\": \"" + Apprentice + "\",\n"
            + (Extra == "" ? "" : "  " + Extra + "\n")
            + "  \"households\": [\n    " + string.Join(",\n    ", households) + "\n  ],\n"
            + "  \"residents\": [\n    " + string.Join(",\n    ", people) + "\n  ]\n}\n";
    }

    public GameData Data()
    {
        List<(string Name, string Text)> files = Play.FilesWithoutScenarios();
        files.Add(("data/scenarios/town.json", ScenarioText()));
        return GameData.FromFiles(files);
    }

    public Simulation Start(int seed)
    {
        var sim = new Simulation(Data());
        Play.Accepted(sim.StartRun("town", seed), "StartRun town");
        return sim;
    }

    /// <summary>
    /// The first seed whose draws meet a test's condition. A draw depends only on the seed, the year and the
    /// resident, so a test can ask for the winter it needs instead of hoping for it.
    /// </summary>
    public int SeedWhere(Func<Func<string, int>, bool> condition) => Seeds.Where(Year, condition);
}

internal static class Seeds
{
    public static int Where(int year, Func<Func<string, int>, bool> condition)
    {
        for (int seed = 1; seed <= 100000; seed++)
        {
            int at = seed;
            if (condition(resident => Draws.Winter(at, year, resident))) return seed;
        }
        throw new Exception("no seed up to 100000 gives the draws this test asks for");
    }
}
