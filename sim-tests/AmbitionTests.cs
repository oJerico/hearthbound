using System.Text.Json;
using InheritTheWinter.Browser;
using InheritTheWinter.Sim;

namespace InheritTheWinter.SimTests;

public static class AmbitionTests
{
    private const string Good = "good-winter", Peace = "peaceful-year";
    private const string Adequate = "adequate,adequate,adequate";

    public static void SameWinterDifferentWishes()
    {
        Simulation good = Play.Start(1, Good), peace = Play.Start(1, Peace);
        Check.That(Play.Start().Residents().All(r => r.Ambition is null), "the bad winter keeps its old starting state");
        foreach (Simulation sim in new[] { good, peace })
        {
            string before = sim.CanonicalText();
            Check.Same(8, sim.Residents().Count, "eight residents");
            Check.Same(3, sim.Households().Count, "three households");
            Check.Same(7, sim.Settlement().HeatBudget, "enough for one warm and two adequate");
            Check.Same(1, sim.Settlement().WarmPlaces, "one warm place");
            Check.Same("r6", sim.Settlement().Apprentice, "Nico starts as apprentice");
            var wishes = sim.Residents().Where(r => r.Ambition != null).ToList();
            Check.Same("r2:r2,r7:r8", string.Join(",", wishes.Select(r => r.Id + ":" + r.Ambition!.For)), "Anton for himself and Hanna for Elias");
            foreach (ResidentReadout r in wishes)
            {
                AmbitionReadout wish = r.Ambition!;
                Check.Same("place", wish.Kind, "a place");
                Check.Same(sim == good ? "strong" : "weak", wish.Strength, "the two strengths");
                Check.That(wish.Line.Contains(sim.Residents().Single(p => p.Id == wish.For).Name), "names whom the place is for");
                Check.That(before.Contains($"ambition {r.Id} place for={wish.For} strength={wish.Strength}"), "checksummed ambition");
            }
            Check.Same(before, sim.CanonicalText(), "reading the residents changed nothing");
            Check.Same(0, Play.Winter(sim, Adequate, "r6").Harms.Count, "seed 1 with a staffed Furnace is safe");
            Play.Reckon(sim);
            Check.That(Simulation.Replay(sim.RunRecord().ToText()).Matches, "all phases replay");
        }
        Check.Same(good.Run().Year, peace.Run().Year, "same year");
        Check.That(peace.Residents().Where(r => r.Loyalty.HasValue).All(r => r.Loyalty >= 70), "trusted Keeper");
    }

    public static void ThePageSeesTheSameAmbitions()
    {
        var bridge = new Bridge();
        foreach (string id in new[] { Good, Peace, Play.BadWinter })
        {
            bridge.StartRun(id, 1);
            using JsonDocument doc = JsonDocument.Parse(bridge.Residents());
            foreach (ResidentReadout r in Play.Start(1, id).Residents())
            {
                JsonElement wish = doc.RootElement.EnumerateArray().Single(p => p.GetProperty("id").GetString() == r.Id).GetProperty("ambition");
                if (r.Ambition is null) Check.Same(JsonValueKind.Null, wish.ValueKind, "absent");
                else
                {
                    Check.Same(r.Ambition.Kind, wish.GetProperty("kind").GetString(), "kind");
                    Check.Same(r.Ambition.For, wish.GetProperty("for").GetString(), "beneficiary");
                    Check.Same(r.Ambition.Strength, wish.GetProperty("strength").GetString(), "strength");
                    Check.Same(r.Ambition.Line, wish.GetProperty("line").GetString(), "line");
                }
            }
        }
    }

    public static void BadWishesFailBeforePlay()
    {
        foreach (var (field, value) in new[] { ("kind", "unknown"), ("strength", "maybe"), ("for", "r99"), ("for", "r8") })
        {
            var files = GameData.BuiltInFiles();
            int i = files.FindIndex(f => f.Name.EndsWith("/good-winter.json", StringComparison.Ordinal));
            var root = System.Text.Json.Nodes.JsonNode.Parse(files[i].Text)!;
            root["residents"]![1]!["ambition"]![field] = value;
            files[i] = (files[i].Name, root.ToJsonString());
            try { GameData.FromFiles(files); }
            catch (InvalidDataException ex) when (ex.Message.Contains(files[i].Name) && ex.Message.Contains("ambition")) { continue; }
            throw new Exception($"Invalid {field} accepted: {value}");
        }
    }
}
