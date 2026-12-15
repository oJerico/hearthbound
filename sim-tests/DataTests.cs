using System.Text.Json;
using InheritTheWinter.Sim;

namespace InheritTheWinter.SimTests;

/// <summary>The data files: the starting states and the templates, and the checks every one of them must pass.</summary>
public static class DataTests
{
    public static void TheBadWinterIsTheStepZeroSettlement()
    {
        Simulation sim = Play.Start();
        IReadOnlyList<ResidentReadout> residents = sim.Residents();
        Check.Same(8, residents.Count, "eight residents");
        Check.Same(3, sim.Households().Count, "three households");
        Check.Same("r1", residents.Single(resident => resident.Post == "keeper").Id, "one resident is the Keeper");
        Check.Same("r4", residents.Single(resident => resident.Post == "furnace-engineer").Id, "one post, Furnace engineer");
        Check.Same("Keeper", residents[0].PostName, "the Keeper's post has its name");
        Check.That(residents[0].Loyalty is null, "the Keeper has no loyalty to the Keeper");
        Check.That(residents.Skip(1).All(resident => resident.Loyalty is >= 0 and <= 100), "everyone else has a loyalty from 0 to 100");
        Check.That(residents.All(resident => resident.Traits.Count == 3), "three traits each");
        Check.That(residents.All(resident => resident.Values.Count <= 2 && resident.Values.Count == resident.ValueNames.Count), "at most two values each, with their names");
        Check.Same("Fairness,Safety", string.Join(",", residents[0].ValueNames), "values have display names");
        Check.Same("r2,r8", string.Join(",", residents.Where(resident => resident.Frail).Select(resident => resident.Id)), "the old man and the small child are frail");
        Check.That(sim.Settlement().WarmPlaces < sim.Households().Count, "warm places are fewer than households");
        Check.Same("The Brandt household", sim.Households()[0].Name, "a household's name");
    }

    public static void TheDataVersionIgnoresWindowsLineEndings()
    {
        List<(string Name, string Text)> files = GameData.BuiltInFiles();
        string plain = GameData.FromFiles(files).Version;
        string windows = GameData.FromFiles(files.Select(file => (file.Name, file.Text.Replace("\r", "").Replace("\n", "\r\n"))).ToList()).Version;
        Check.Same(plain, windows, "the data version");
        Check.Same(plain, new Simulation().Run().DataVersion, "the Run readout shows the built-in data version");
        Check.Same(16, plain.Length, "sixteen characters");
    }

    public static void TheDataVersionChangesWithAnyDataFile()
    {
        List<(string Name, string Text)> files = GameData.BuiltInFiles();
        string before = GameData.FromFiles(files).Version;
        var edited = files.Select(file => (file.Name, file.Name.EndsWith("bad-winter.json") ? file.Text.Replace("\"budget\": 5", "\"budget\": 4") : file.Text)).ToList();
        Check.That(before != GameData.FromFiles(edited).Version, "a changed starting state changes the data version");
        edited = files.Select(file => (file.Name, file.Name.EndsWith("templates.json") ? file.Text.Replace("Heat is short.", "Heat is scarce.") : file.Text)).ToList();
        Check.That(before != GameData.FromFiles(edited).Version, "a changed template changes the data version");
        edited = files.Select(file => (file.Name, file.Name.EndsWith("memories.json") ? file.Text.Replace("-12", "-11") : file.Text)).ToList();
        Check.That(before != GameData.FromFiles(edited).Version, "a changed memory type changes the data version");
    }

    public static void TheDataFilesDoNotDependOnTheOrderTheyAreReadIn()
    {
        List<(string Name, string Text)> files = GameData.BuiltInFiles();
        var reversed = Enumerable.Reverse(files).ToList();
        Check.Same(GameData.FromFiles(files).Version, GameData.FromFiles(reversed).Version, "the data version");
    }

    public static void AStartingStateThatBreaksARuleIsRefusedByName()
    {
        Refused(town => town.WarmPlaces = 3, "warm places must be fewer than households");
        Refused(town => town.Keeper = "r9", "the Keeper, r9, is not a resident");
        Refused(town => town.Engineer = "r1", "the Keeper cannot also be the Furnace engineer");
        Refused(town => town.Apprentice = "r1", "the apprentice, r1, cannot hold the place");
        Refused(town => town.Apprentice = "r6", "the apprentice, r6, cannot hold the place");
        Refused(town => { town.Adequate = 4; town.Warm = 3; }, "cold must cost no more than adequate");
        Refused(town => { town.Cold = 2; town.Adequate = 2; town.Budget = 5; }, "the heat budget cannot keep every household even at cold");
        Refused(town => town.Year = 0, "year must be a whole number from 1 to 1000");
    }

    public static void ABrokenDataFileIsRefusedByName()
    {
        string good = BaseTown().ScenarioText();
        RefusedText(good.Replace("\"age\": 30", "\"age\": 30.5"), "age must be a whole number");
        RefusedText(good.Replace("\"age\": 30", "\"age\": -1"), "age must be a whole number from 0 to 120");
        RefusedText(good.Replace("[\"a\", \"b\", \"c\"]", "[\"a\", \"b\"]"), "needs exactly three traits");
        RefusedText(good.Replace("[\"fairness\"]", "[\"greed\"]"), "greed is not one of the six values");
        RefusedText(good.Replace("[\"fairness\"]", "[\"fairness\", \"merit\", \"safety\"]"), "has more than two values");
        RefusedText(good.Replace("\"household\": \"h2\"", "\"household\": \"h7\""), "lives in h7, which is not a household");
        RefusedText(good.Replace("\"id\": \"r3\"", "\"id\": \"r1\""), "resident r1 appears twice");
        RefusedText(good.Replace("\"id\": \"r3\"", "\"id\": \"x3\""), "resident ID x3 must be r and a number");
        RefusedText(good.Replace("\"id\": \"r3\"", "\"id\": \"r03\""), "resident ID r03 must be r and a number");
        RefusedText(good.Replace("\"lastWinter\": \"adequate\"", "\"lastWinter\": \"tepid\""), "tepid is not a heat level");
        RefusedText(good.Replace("\"id\": \"town\"", "\"id\": \"village\""), "the file name and the ID village must match");
        RefusedText(good.Replace("\"loyalty\": 50", "\"loyalty\": 101"), "loyalty must be a whole number from 0 to 100");
        RefusedText(good.Replace("\"budget\": 6", "\"budget\": \"six\""), "budget is missing or of the wrong kind");
        RefusedText(good[..(good.Length / 2)], "it is not valid JSON");

        // A household nobody lives in.
        string empty = good.Replace("\"household\": \"h3\"", "\"household\": \"h2\"");
        RefusedText(empty, "household h3 has no members");
    }

    /// <summary>The templates are checked when the data is read, so a mistake in the wording is found before any run starts.</summary>
    public static void AMistakeInTheTemplatesIsRefusedBeforePlay()
    {
        RefusedTemplates(all => Set(all, "reject.no-warm-place", "{nothing} Every warm place beside the Furnace is taken."),
            "the template reject.no-warm-place asks for {nothing}, which the simulation does not supply there");
        RefusedTemplates(all => Set(all, "harm.risk", "The risk was {risk} in 100. The draw was {draw"),
            "the template harm.risk opens a brace and never closes it");
        RefusedTemplates(all => Set(all, "report.none", "Everyone came through} the winter unharmed."),
            "the template report.none closes a brace it never opened");
        RefusedTemplates(all => all.RemoveAll(one => one.Key == "avoidability.shifted"),
            "the template avoidability.shifted is missing");
        RefusedTemplates(all => all.Add(("harm.line.chilblains", "{name} had chilblains for {days} days.")),
            "harm.line.chilblains is not a template the simulation asks for");

        // A template may leave out a fact it is offered, and may use one more than once.
        var fine = Templates();
        Set(fine, "harm.risk", "The draw was {draw}. A draw of {draw} against a risk of {risk} means harm.");
        Set(fine, "warning.no-apprentice", "The Furnace engineer has no apprentice.");
        GameData.FromFiles(Files(fine));
    }

    /// <summary>Not one template escapes the check: break any of them and the data is refused with that template named.</summary>
    public static void EveryTemplateIsCheckedBeforePlay()
    {
        Check.That(TemplateCatalogue.Entries.Count > 60, "the catalogue lists the simulation's templates");
        Check.Same(TemplateCatalogue.Entries.Count, Templates().Count, "the catalogue and data/templates.json hold the same number of templates");
        foreach ((string key, string[] _) in TemplateCatalogue.Entries)
        {
            RefusedTemplates(all => Set(all, key, "{nothing}"), $"the template {key} asks for {{nothing}}");
            RefusedTemplates(all => all.RemoveAll(one => one.Key == key), $"the template {key} is missing");
        }
    }

    /// <summary>The built-in templates, in the file's order, for a test to change.</summary>
    private static List<(string Key, string Text)> Templates()
    {
        string file = GameData.BuiltInFiles().Single(one => one.Name == "data/templates.json").Text;
        using JsonDocument document = JsonDocument.Parse(file);
        return document.RootElement.EnumerateObject().Select(one => (one.Name, one.Value.GetString()!)).ToList();
    }

    private static void Set(List<(string Key, string Text)> all, string key, string text)
    {
        int at = all.FindIndex(one => one.Key == key);
        Check.That(at >= 0, $"the test changes {key}, which data/templates.json does not have");
        all[at] = (key, text);
    }

    /// <summary>The built-in data files with the templates file written again from a list.</summary>
    private static List<(string Name, string Text)> Files(List<(string Key, string Text)> templates)
    {
        string text = "{\n" + string.Join(",\n", templates.Select(one => $"  {JsonSerializer.Serialize(one.Key)}: {JsonSerializer.Serialize(one.Text)}")) + "\n}\n";
        return GameData.BuiltInFiles().Select(file => (file.Name, file.Name == "data/templates.json" ? text : file.Text)).ToList();
    }

    private static void RefusedTemplates(Action<List<(string Key, string Text)>> mistake, string expected)
    {
        List<(string Key, string Text)> templates = Templates();
        mistake(templates);
        string? problem = Throws(() => GameData.FromFiles(Files(templates)));
        Check.That(problem is not null, $"templates that should be refused ({expected}) were accepted");
        Check.That(problem!.StartsWith("data/templates.json: ", StringComparison.Ordinal), "the message names the file: " + problem);
        Check.That(problem.Contains(expected), $"the message should say \"{expected}\", and says: {problem}");
    }

    private static Town BaseTown()
    {
        var town = new Town { Budget = 6 };
        town.Household(40, 30);
        town.Household(30, 33);
        town.Household(25, 5);
        return town;
    }

    private static void Refused(Action<Town> mistake, string expected)
    {
        Town town = BaseTown();
        mistake(town);
        RefusedText(town.ScenarioText(), expected);
    }

    private static void RefusedText(string scenario, string expected)
    {
        List<(string Name, string Text)> files = Play.FilesWithoutScenarios();
        files.Add(("data/scenarios/town.json", scenario));
        string? problem = Throws(() => GameData.FromFiles(files));
        Check.That(problem is not null, $"data that should be refused ({expected}) was accepted");
        Check.That(problem!.StartsWith("data/scenarios/town.json: ", StringComparison.Ordinal), "the message names the file: " + problem);
        Check.That(problem.Contains(expected), $"the message should say \"{expected}\", and says: {problem}");
    }

    private static string? Throws(Action action)
    {
        try
        {
            action();
            return null;
        }
        catch (InvalidDataException problem)
        {
            return problem.Message;
        }
    }
}
