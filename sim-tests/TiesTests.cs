using InheritTheWinter.Sim;

namespace InheritTheWinter.SimTests;

/// <summary>
/// The one-way dials between residents (docs/CONTRACT.md, "Ties"). They belong to the starting state itself, so
/// every vote reads the same numbers and a settlement needs no admission request to have them.
/// </summary>
public static class TiesTests
{
    private const string OneTie = "\"ties\": [ { \"source\": \"r3\", \"target\": \"r1\", \"affection\": 20, \"trust\": 85, \"respect\": 40 } ],";

    private static Town Three(string extra)
    {
        var town = new Town { Extra = extra };
        town.Household(40);
        town.Household(40);
        town.Household(40);
        return town;
    }

    public static void ASettlementHasTiesWithoutAnyAdmissionRequest()
    {
        Simulation sim = Three(OneTie).Start(1);
        Check.That(sim.VoteResult() is null, "this town has no admission request");
        DialReadout named = sim.Dials("r3").Single(tie => tie.Toward == "r1");
        Check.That(named is { Affection: 20, Trust: 85, Respect: 40 }, "the tie the starting state names is read as written");
        DialReadout back = sim.Dials("r1").Single(tie => tie.Toward == "r3");
        Check.That(back is { Affection: 50, Trust: 50, Respect: 50 }, "a tie has a direction, and the other way stands at the middle");
        Check.Same(2, sim.Dials("r2").Count, "a resident has a tie toward each other resident and none toward themselves");
        Check.That(sim.Dials("r2").All(tie => tie is { Affection: 50, Trust: 50, Respect: 50 }), "a pair nobody names stands at the middle");
    }

    public static void TheBuiltInStatesKeepTheirTiesBesideTheResidents()
    {
        foreach (string scenario in new[] { "good-winter", "peaceful-year" })
        {
            Simulation sim = Play.Start(1, scenario);
            Check.That(sim.Dials("r7").Single(tie => tie.Toward == "r1").Trust == 80, scenario + ": Hanna's trust in the Keeper is still read");
            Check.That(sim.Dials("r5").Single(tie => tie.Toward == "r6").Affection == 75, scenario + ": and Carmen's affection for Nico");
        }
    }

    public static void ATieThatMakesNoSenseIsRefusedBeforePlay()
    {
        Refused(OneTie.Replace("\"r3\"", "\"r1\""), "invalid or duplicate directed tie");
        Refused(OneTie.Replace("\"r3\"", "\"r9\""), "invalid or duplicate directed tie");
        Refused(OneTie.Replace(" ],", ", { \"source\": \"r3\", \"target\": \"r1\", \"affection\": 1, \"trust\": 1, \"respect\": 1 } ],"), "invalid or duplicate directed tie");
        Refused(OneTie.Replace("85", "101"), "trust must be a whole number from 0 to 100");
        Refused(OneTie.Replace("\"respect\": 40", "\"respect\": 4.5"), "respect must be a whole number from 0 to 100");
        Refused("\"ties\": {},", "ties is missing or of the wrong kind");
    }

    /// <summary>The ties used to live inside the admission request. A file that still keeps them there is told so.</summary>
    public static void TiesLeftInsideARequestAreRefusedByName()
    {
        List<(string Name, string Text)> files = GameData.BuiltInFiles();
        var old = files.Select(file => (file.Name, file.Name.EndsWith("good-winter.json")
            ? file.Text.Replace("\"family\": \"Voss\",", "\"family\": \"Voss\", \"ties\": [],") : file.Text)).ToList();
        try
        {
            GameData.FromFiles(old);
        }
        catch (InvalidDataException refused)
        {
            Check.That(refused.Message.Contains("ties belong to the starting state"), "the refusal says where ties go: " + refused.Message);
            return;
        }
        throw new Exception("a request that still holds ties should be refused");
    }

    private static void Refused(string extra, string because)
    {
        try
        {
            Three(extra).Data();
        }
        catch (InvalidDataException refused)
        {
            Check.That(refused.Message.Contains(because), $"the refusal should say \"{because}\", and said: {refused.Message}");
            return;
        }
        throw new Exception($"these ties should be refused because {because}");
    }
}
