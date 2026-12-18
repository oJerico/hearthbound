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

    public static void RivalRequestsAreRealDecisionsWithoutInventedHarm()
    {
        foreach (int winner in new[] { 0, 1 })
        {
            Simulation sim = Play.Start(1, Good);
            Play.Winter(sim, Adequate, "r6");
            var items = sim.Agenda().Items;
            Check.Same("r2,r7", string.Join(",", items.Select(i => i.Speaker)), "equal backing goes by ID");
            Check.Same("1,2", string.Join(",", items.Select(i => i.Slot)), "no empty reserved seat");
            Check.That(items.All(i => i.Kind == "ambition" && i.Ground == "place" && i.SlotReason == "backing"
                && i.DueYear == 12 && i.Level == "warm" && i.Harms.Count == 0 && i.Severity == 0), "two wishes without a grievance");
            Check.That(items[0].Line.Contains("72") && items[1].Line.Contains("Elias Lindqvist"), "each side explains its stake");
            Check.That(items[0].LeadEvent != items[1].LeadEvent, "independent causes");
            var yes = items[winner];
            var no = items[1 - winner];
            int beforeYes = sim.Why(yes.Speaker).Total, beforeNo = sim.Why(no.Speaker).Total;
            Play.Accepted(sim.AnswerItem(yes.Id, Play.Grant), "grant one warm place");
            string unchanged = sim.CanonicalText();
            Play.Rejected(sim.AnswerItem(no.Id, Play.Grant), "grant-impossible", "no second place");
            Check.Same(unchanged, sim.CanonicalText(), "a failed grant changes nothing");
            Play.Rejected(sim.CloseReckoning(), "items-unanswered", "second speaker still needs an answer");
            Play.Reckon(sim, Play.Refuse);
            Check.Same(beforeYes + 2, sim.Why(yes.Speaker).Total, "grant");
            Check.Same(beforeNo - 4, sim.Why(no.Speaker).Total, "refusal");
            Check.That(sim.Residents().All(r => sim.Memories(r.Id).Count == 0), "no fabricated memories");
            var entries = sim.Chronicle().Years.Single().Entries.Where(e => e.Kind == "demand").ToList();
            Check.Same(2, entries.Count, "both answers recorded");
            Check.That(items.All(i => entries.Any(e => e.Item == i.Id && e.Event == i.LeadEvent)), "source event survives");
            Check.That(Simulation.Replay(sim.RunRecord()).Matches, "replay either winner");
        }
    }

    public static void WeakWishesLeaveTheMeetingQuietAndStrongOnesCanBePromised()
    {
        Simulation quiet = Play.Start(1, Peace);
        Play.Winter(quiet, Adequate, "r6");
        Check.Same(0, quiet.Agenda().Items.Count + quiet.Agenda().WithoutSlot.Count, "no invented crisis");
        Play.Reckon(quiet);
        Check.That(quiet.Chronicle().Years.Single().Entries.Any(e => e.Kind == "quiet-reckoning"), "quiet year recorded");
        Simulation good = Play.Start(1, Good);
        Play.Winter(good, Adequate, "r6");
        Play.Reckon(good, Play.Refuse, Play.Promise);
        var p = good.Ledger().Promises.Single();
        Check.Same("h3", p.Household, "Hanna's household");
        Check.Same("r7,r8", string.Join(",", p.Beneficiaries), "includes Elias");
        Check.Same(12, p.YearDue, "next winter");
        Check.That(Simulation.Replay(good.RunRecord()).Matches, "ledger replays");
    }

    public static void ThanksAndMilestonesAreGroundedAndTakeNoSlot()
    {
        var sim = Play.Start(1, Peace);
        Check.Same(0, sim.Agenda().Notices.Count, "nothing before winter");
        Play.Winter(sim, Adequate, "r6");
        Check.Same(2, sim.Agenda().Notices.Count, "one thank you and one milestone");
        Check.That(sim.Agenda().Notices[0].Contains("Nico Reyes"), "the actual apprentice is thanked");
        Play.Accepted(sim.TableProposal("admission", "q1"), "use the first slot");
        Check.Same(1, sim.VoteResult()!.Slot, "both notices are free");
        sim = Play.Start(1, Peace);
        Play.Winter(sim, "cold,cold,cold", "none");
        Check.Same(0, sim.Agenda().Notices.Count, "no watch shared and no mild winter");
    }

    public static void GrievancesKeepPriorityInBothNewScenarios()
    {
        int mixed = 0, overflow = 0, replaced = 0;
        foreach (string id in new[] { Good, Peace })
        for (int seed = 1; seed <= 150; seed++)
        foreach (string plan in new[] { Adequate, "cold,cold,cold", "warm,cold,adequate", "adequate,cold,cold" })
        {
            var sim = Play.Start(seed, id);
            Play.Winter(sim, plan);
            var agenda = sim.Agenda();
            var all = agenda.Items.Concat(agenda.WithoutSlot).ToList();
            var grievances = all.Where(i => i.Kind == "grievance").ToList();
            var wishes = all.Where(i => i.Kind == "ambition").ToList();
            if (id == Peace) Check.Same(0, wishes.Count, "weak wishes stay private even when there is harm");
            if (grievances.Count > 0)
            {
                Check.Same(grievances.OrderByDescending(i => i.Severity).ThenBy(i => i.Id).First().Id, agenda.Items[0].Id, "first seat");
                if (wishes.Count > 0) mixed++;
            }
            var heat = all.Where(i => i.Demand == "heat").ToList();
            Check.Same(heat.Count, heat.Select(i => i.Household).Distinct().Count(), "only one claim per household");
            if (id == Good && grievances.Any(i => i.Household is "h1" or "h3")) replaced++;
            Check.That(wishes.All(i => i.Backers.All(b => b.Ground == "household")), "shared harm never backs a wish");
            foreach (var left in agenda.WithoutSlot)
            {
                overflow++;
                Check.Same(3, agenda.Items.Count, "full agenda before an item is passed over");
                Play.Rejected(sim.AnswerItem(left.Id, Play.Promise), "item-without-slot", "unheard demand");
            }
            Play.Reckon(sim, Play.Refuse);
            Check.That(Simulation.Replay(sim.RunRecord()).Matches, "a mixed meeting replays");
        }
        Check.That(mixed > 0 && overflow > 0 && replaced > 0, $"mixed {mixed}, overflow {overflow}, replaced {replaced}");
    }

    public static void ConflictingPromisesStayLegalAndVisibleInEitherOrder()
    {
        foreach (bool grantFirst in new[] { true, false })
        {
            var sim = Play.Start(1, Good);
            Play.Winter(sim, Adequate, "r6");
            var items = sim.Agenda().Items;
            Check.That(items[0].Line.Contains("Keeper’s own household") && !items[1].Line.Contains("Keeper’s own household"), "own household identified");
            if (grantFirst)
            {
                Play.Accepted(sim.AnswerItem(items[0].Id, "grant"), "grant");
                Check.That(sim.Agenda().Items[1].Line.Contains("already granted"), "warn before the choice");
            }
            Play.Accepted(sim.AnswerItem(items[1].Id, "promise"), "allow a risky promise");
            if (!grantFirst)
            {
                Check.That(!sim.Agenda().Items[1].AnswerLine.Contains("already granted"), "no false warning");
                Play.Accepted(sim.AnswerItem(items[0].Id, "grant"), "later grant");
            }
            Check.That(sim.Agenda().Items[1].AnswerLine.Contains("already granted"), "show the conflict");
            Play.Accepted(sim.CloseReckoning(), "close");
            Check.Same("open", sim.Ledger().Promises.Single().State, "not judged early");
            Check.That(Simulation.Replay(sim.RunRecord()).Matches, "both orders replay");
        }
    }

    public static void AnUnvoicedDraftDoesNotReserveAPlaceOnTheAgenda()
    {
        // Synthetic cross-household link isolates a dropped draft. Regular heat harms concern the victim’s own home.
        var scenario = GameData.BuiltIn.Scenario(Good)!;
        var state = new State(scenario with { Residents = scenario.Residents.Select(r =>
            r.Household == "h3" ? r with { Age = 10 } : r).ToList() }, 1);
        var harm = new HarmFact("e90", "r8", "frostbite", 6, 10, 9,
            new[] { new CauseFact(Winter.InsufficientHeat, 10) },
            new[] { new LinkFact(Winter.HeatLevelLink, "h1", "adequate") }, Winter.Avoidable, Array.Empty<WarningFact>());
        Reckoning.BuildAgenda(state, new[] { harm });
        Check.That(state.Agenda.Single() is { Speaker: "r2", Kind: "ambition" }, "only a spoken demand preempts a wish");
    }
}
