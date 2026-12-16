using System.Text.Json;
using InheritTheWinter.Browser;
using InheritTheWinter.Sim;

namespace InheritTheWinter.SimTests;

/// <summary>The page's bridge: what it sends is valid JSON, and it says what the simulation says.</summary>
public static class BridgeTests
{
    public static void EveryAnswerIsValidJsonInEveryPhase()
    {
        var bridge = new Bridge();
        ReadAll(bridge, "before a run");
        Accepted(bridge.StartRun(Play.BadWinter, 1), "StartRun");
        ReadAll(bridge, "at the Sealing");
        Accepted(bridge.SetHeat("h1", "warm"), "SetHeat");
        Accepted(bridge.SetHeat("h2", "cold"), "SetHeat");
        Accepted(bridge.SetHeat("h3", "adequate"), "SetHeat");
        Accepted(bridge.AssignApprentice("none"), "AssignApprentice");
        ReadAll(bridge, "with a draft");
        Accepted(bridge.SealDoors(), "SealDoors");
        ReadAll(bridge, "in Winter");
        Accepted(bridge.ResolveWinter(), "ResolveWinter");
        ReadAll(bridge, "at the Reckoning");
        using JsonDocument agenda = JsonDocument.Parse(bridge.Agenda());
        string item = agenda.RootElement.GetProperty("items")[0].GetProperty("id").GetString()!;
        Accepted(bridge.AnswerItem(item, "promise"), "AnswerItem");
        ReadAll(bridge, "with an item answered");
        Accepted(bridge.CloseReckoning(), "CloseReckoning");
        ReadAll(bridge, "at the Turn of the year");
    }

    public static void TheBridgeSaysWhatTheSimulationSays()
    {
        var bridge = new Bridge();
        Simulation sim = Play.Start(1);
        Accepted(bridge.StartRun(Play.BadWinter, 1), "StartRun");
        foreach ((string household, string level) in new[] { ("h1", "warm"), ("h2", "cold"), ("h3", "adequate") })
        {
            Accepted(bridge.SetHeat(household, level), "SetHeat");
            Play.Accepted(sim.SetHeat(household, level), "SetHeat");
        }
        Accepted(bridge.SealDoors(), "SealDoors");
        Accepted(bridge.ResolveWinter(), "ResolveWinter");
        Play.Accepted(sim.SealDoors(), "SealDoors");
        Play.Accepted(sim.ResolveWinter(), "ResolveWinter");

        using JsonDocument run = JsonDocument.Parse(bridge.Run());
        Check.Same("reckoning", run.RootElement.GetProperty("phase").GetString(), "the phase");
        Check.Same(sim.Run().Checksums[1].Checksum, run.RootElement.GetProperty("checksums")[1].GetProperty("checksum").GetString(), "the Winter checksum");

        using JsonDocument record = JsonDocument.Parse(bridge.RunRecord());
        string text = record.RootElement.GetProperty("text").GetString()!;
        Check.Same(sim.RunRecord().ToText(), text, "the record's text");

        using JsonDocument report = JsonDocument.Parse(bridge.WinterReport());
        WinterReportReadout expected = sim.WinterReport();
        Check.Same(expected.Harms.Count, report.RootElement.GetProperty("harms").GetArrayLength(), "the number of harms");
        JsonElement first = report.RootElement.GetProperty("harms")[0];
        Check.Same(expected.Harms[0].Line, first.GetProperty("line").GetString(), "the first harm's line, apostrophes and all");
        Check.Same(expected.Harms[0].AvoidabilityLine, first.GetProperty("avoidabilityLine").GetString(), "its avoidability line");
        Check.Same(expected.Harms[0].Causes[0].Points, first.GetProperty("causes")[0].GetProperty("points").GetInt32(), "its first cause's points");

        using JsonDocument people = JsonDocument.Parse(bridge.Residents());
        Check.Same(JsonValueKind.Null, people.RootElement[0].GetProperty("loyalty").ValueKind, "the Keeper's loyalty is null");
        Check.Same(sim.Residents()[1].Loyalty, people.RootElement[1].GetProperty("loyalty").GetInt32(), "another resident's loyalty is the simulation's number");

        // Why and Memories, for everyone and for nobody: the page is sent the simulation's own numbers and lines.
        foreach (string resident in sim.Residents().Select(one => one.Id).Append("r0"))
        {
            WhyReadout expectedWhy = sim.Why(resident);
            using JsonDocument why = JsonDocument.Parse(bridge.Why(resident));
            Check.Same(expectedWhy.Found, why.RootElement.GetProperty("found").GetBoolean(), $"{resident}: found");
            Check.Same(expectedWhy.HasLoyalty, why.RootElement.GetProperty("hasLoyalty").GetBoolean(), $"{resident}: whether there is a loyalty");
            Check.Same($"{expectedWhy.Resident},{expectedWhy.Standing},{expectedWhy.Total},{expectedWhy.Moved},{expectedWhy.Line}",
                $"{why.RootElement.GetProperty("resident").GetString()},{why.RootElement.GetProperty("standing").GetInt32()},{why.RootElement.GetProperty("total").GetInt32()},"
                + $"{why.RootElement.GetProperty("moved").GetInt32()},{why.RootElement.GetProperty("line").GetString()}", $"{resident}: the Why's own fields");
            Check.Same(string.Join("|", expectedWhy.Contributions.Select(one => $"{one.Source},{one.SourceName},{one.Kind},{one.Event},{one.Year},{one.Memory},{one.Amount},{one.Line}")),
                string.Join("|", why.RootElement.GetProperty("contributions").EnumerateArray().Select(one =>
                    $"{one.GetProperty("source").GetString()},{one.GetProperty("sourceName").GetString()},{one.GetProperty("kind").GetString()},{one.GetProperty("event").GetString()},"
                    + $"{one.GetProperty("year").GetInt32()},{one.GetProperty("memory").GetString()},{one.GetProperty("amount").GetInt32()},{one.GetProperty("line").GetString()}")),
                $"{resident}: every contribution");
            if (expectedWhy.HasLoyalty)
            {
                Check.Same(why.RootElement.GetProperty("total").GetInt32(), why.RootElement.GetProperty("contributions").EnumerateArray().Sum(one => one.GetProperty("amount").GetInt32()),
                    $"{resident}: what the page is sent adds up");
            }

            using JsonDocument memories = JsonDocument.Parse(bridge.Memories(resident));
            Check.Same(string.Join("|", sim.Memories(resident).Select(one =>
                    $"{one.Id},{one.Resident},{one.Year},{one.Event},{one.Type},{one.Victim},{one.About},{one.Strength},{one.Secondhand},{one.MadeRight},{one.Loyalty},{one.Line}")),
                string.Join("|", memories.RootElement.EnumerateArray().Select(one =>
                    $"{one.GetProperty("id").GetString()},{one.GetProperty("resident").GetString()},{one.GetProperty("year").GetInt32()},{one.GetProperty("event").GetString()},"
                    + $"{one.GetProperty("type").GetString()},{one.GetProperty("victim").GetString()},{one.GetProperty("about").GetString()},{one.GetProperty("strength").GetInt32()},"
                    + $"{one.GetProperty("secondhand").GetBoolean()},{one.GetProperty("madeRight").GetBoolean()},{one.GetProperty("loyalty").GetInt32()},{one.GetProperty("line").GetString()}")),
                $"{resident}: every memory");
        }
        Check.That(sim.Residents().Sum(resident => sim.Memories(resident.Id).Count) > 0, "the winter compared here left memories to compare");

        using JsonDocument replay = JsonDocument.Parse(bridge.Replay(text));
        Check.That(replay.RootElement.GetProperty("matches").GetBoolean(), "the bridge's replay of its own record matches");
        Check.Same(2, replay.RootElement.GetProperty("phases").GetArrayLength(), "after both phases");

        // The agenda and the ledger, before an answer and after: the page is sent the simulation's own facts and lines.
        SameAgendaAndLedger(bridge, sim, "at the Reckoning");
        string item = sim.Agenda().Items[0].Id;
        Accepted(bridge.AnswerItem(item, "promise"), "AnswerItem");
        Play.Accepted(sim.AnswerItem(item, "promise"), "AnswerItem");
        SameAgendaAndLedger(bridge, sim, "with a promise made");
        using JsonDocument again = JsonDocument.Parse(bridge.AnswerItem(item, "grant"));
        Check.Same("already-answered", again.RootElement.GetProperty("reason").GetString(), "a second answer is rejected through the bridge too");
        Check.Same(sim.AnswerItem(item, "grant").Line, again.RootElement.GetProperty("line").GetString(), "with the simulation's line");
        Accepted(bridge.CloseReckoning(), "CloseReckoning");
        Play.Accepted(sim.CloseReckoning(), "CloseReckoning");
        SameAgendaAndLedger(bridge, sim, "after the Reckoning");
        using JsonDocument closed = JsonDocument.Parse(bridge.Run());
        Check.Same("turn-of-year", closed.RootElement.GetProperty("phase").GetString(), "the phase after the Reckoning");
        Check.That(closed.RootElement.GetProperty("complete").GetBoolean(), "and the scenario is complete");
        Check.Same(sim.RunRecord().ToText(), JsonDocument.Parse(bridge.RunRecord()).RootElement.GetProperty("text").GetString(), "the record after the Reckoning");
    }

    private static void SameAgendaAndLedger(Bridge bridge, Simulation sim, string when)
    {
        AgendaReadout expected = sim.Agenda();
        using JsonDocument agenda = JsonDocument.Parse(bridge.Agenda());
        JsonElement root = agenda.RootElement;
        Check.Same($"{expected.Set},{expected.Year},{expected.Slots},{expected.Closed},{expected.Unanswered},{expected.Line}",
            $"{root.GetProperty("set").GetBoolean()},{root.GetProperty("year").GetInt32()},{root.GetProperty("slots").GetInt32()},"
            + $"{root.GetProperty("closed").GetBoolean()},{root.GetProperty("unanswered").GetInt32()},{root.GetProperty("line").GetString()}", $"{when}: the agenda's own fields");
        Check.That(expected.Items.Count > 0, $"{when}: the run compared here has an agenda item to compare");
        foreach ((string name, IReadOnlyList<AgendaItemReadout> items) in new[] { ("items", expected.Items), ("withoutSlot", expected.WithoutSlot) })
        {
            Check.Same(string.Join("|", items.Select(one =>
                    $"{one.Id},{one.Year},{one.Slot},{one.SlotReason},{one.Rank},{one.SlotLine},{one.Kind},{one.Demand},{one.Household},{one.Level},{one.DueYear},{one.DemandLine},"
                    + $"{one.Ground},{one.Speaker},{one.Backing},{one.Severity},{one.LeadEvent},{one.Line},{one.Answer},{one.AnswerLine},{one.Promise},"
                    + string.Join(";", one.Backers.Select(backer => $"{backer.Resident}:{backer.Ground}:{backer.Line}")) + ","
                    + string.Join(";", one.Harms.Select(harm => $"{harm.Event}:{harm.Line}:{harm.AvoidabilityLine}")))),
                string.Join("|", root.GetProperty(name).EnumerateArray().Select(one =>
                    $"{one.GetProperty("id").GetString()},{one.GetProperty("year").GetInt32()},{one.GetProperty("slot").GetInt32()},{one.GetProperty("slotReason").GetString()},"
                    + $"{one.GetProperty("rank").GetInt32()},{one.GetProperty("slotLine").GetString()},{one.GetProperty("kind").GetString()},{one.GetProperty("demand").GetString()},"
                    + $"{one.GetProperty("household").GetString()},{one.GetProperty("level").GetString()},{one.GetProperty("dueYear").GetInt32()},{one.GetProperty("demandLine").GetString()},"
                    + $"{one.GetProperty("ground").GetString()},{one.GetProperty("speaker").GetString()},{one.GetProperty("backing").GetInt32()},{one.GetProperty("severity").GetInt32()},"
                    + $"{one.GetProperty("leadEvent").GetString()},{one.GetProperty("line").GetString()},{one.GetProperty("answer").GetString()},{one.GetProperty("answerLine").GetString()},"
                    + $"{one.GetProperty("promise").GetString()},"
                    + string.Join(";", one.GetProperty("backers").EnumerateArray().Select(backer =>
                        $"{backer.GetProperty("resident").GetString()}:{backer.GetProperty("ground").GetString()}:{backer.GetProperty("line").GetString()}")) + ","
                    + string.Join(";", one.GetProperty("harms").EnumerateArray().Select(harm =>
                        $"{harm.GetProperty("event").GetString()}:{harm.GetProperty("line").GetString()}:{harm.GetProperty("avoidabilityLine").GetString()}")))),
                $"{when}: every agenda item under {name}");
        }

        LedgerReadout expectedLedger = sim.Ledger();
        using JsonDocument ledger = JsonDocument.Parse(bridge.Ledger());
        Check.Same($"{expectedLedger.Line},{expectedLedger.DueLine}",
            $"{ledger.RootElement.GetProperty("line").GetString()},{ledger.RootElement.GetProperty("dueLine").GetString()}", $"{when}: the ledger's lines");
        foreach ((string name, IReadOnlyList<PromiseReadout> promises) in new[] { ("promises", expectedLedger.Promises), ("due", expectedLedger.Due), ("pending", expectedLedger.Pending) })
        {
            Check.Same(string.Join("|", promises.Select(one =>
                    $"{one.Id},{one.Maker},{one.Binds},{one.BindsName},{string.Join(";", one.Beneficiaries)},{one.Kind},{one.Household},{one.Level},{one.YearMade},{one.YearDue},"
                    + $"{string.Join(";", one.Witnesses)},{one.State},{one.StateName},{one.YearSettled},{one.Item},{one.Line}")),
                string.Join("|", ledger.RootElement.GetProperty(name).EnumerateArray().Select(one =>
                    $"{one.GetProperty("id").GetString()},{one.GetProperty("maker").GetString()},{one.GetProperty("binds").GetString()},{one.GetProperty("bindsName").GetString()},"
                    + $"{string.Join(";", one.GetProperty("beneficiaries").EnumerateArray().Select(who => who.GetString()))},{one.GetProperty("kind").GetString()},"
                    + $"{one.GetProperty("household").GetString()},{one.GetProperty("level").GetString()},{one.GetProperty("yearMade").GetInt32()},{one.GetProperty("yearDue").GetInt32()},"
                    + $"{string.Join(";", one.GetProperty("witnesses").EnumerateArray().Select(who => who.GetString()))},{one.GetProperty("state").GetString()},"
                    + $"{one.GetProperty("stateName").GetString()},{one.GetProperty("yearSettled").GetInt32()},{one.GetProperty("item").GetString()},{one.GetProperty("line").GetString()}")),
                $"{when}: every promise under {name}");
        }
    }

    public static void ARejectedStartKeepsTheRunThePageHas()
    {
        var bridge = new Bridge();
        Accepted(bridge.StartRun(Play.BadWinter, 5), "StartRun");
        Accepted(bridge.SetHeat("h1", "warm"), "SetHeat");
        string before = bridge.Run() + bridge.Households() + bridge.RunRecord();
        using JsonDocument rejected = JsonDocument.Parse(bridge.StartRun("nowhere", 6));
        Check.That(!rejected.RootElement.GetProperty("accepted").GetBoolean(), "an unknown scenario is rejected");
        Check.Same("unknown-scenario", rejected.RootElement.GetProperty("reason").GetString(), "the reason");
        Check.Same(before, bridge.Run() + bridge.Households() + bridge.RunRecord(), "the run the page had is untouched");

        Accepted(bridge.StartRun(Play.BadWinter, 6), "a new run replaces the old one");
        using JsonDocument run = JsonDocument.Parse(bridge.Run());
        Check.Same(6, run.RootElement.GetProperty("seed").GetInt32(), "the new seed");
        Check.Same(0, JsonDocument.Parse(bridge.RunRecord()).RootElement.GetProperty("commands").GetArrayLength(), "and a fresh record");
    }

    private static void Accepted(string json, string what)
    {
        using JsonDocument document = JsonDocument.Parse(json);
        Check.That(document.RootElement.GetProperty("accepted").GetBoolean(), $"{what} should be accepted: {json}");
    }

    private static void ReadAll(Bridge bridge, string when)
    {
        (string Name, Func<string> Read)[] readouts =
        {
            ("Scenarios", bridge.Scenarios), ("Run", bridge.Run), ("Settlement", bridge.Settlement), ("Households", bridge.Households),
            ("Residents", bridge.Residents), ("Forecast", bridge.Forecast), ("WinterReport", bridge.WinterReport), ("RunRecord", bridge.RunRecord),
            ("Agenda", bridge.Agenda), ("Ledger", bridge.Ledger),
            ("Why of a resident", () => bridge.Why("r5")), ("Why of the Keeper", () => bridge.Why("r1")), ("Why of nobody", () => bridge.Why("r0")),
            ("Memories of a resident", () => bridge.Memories("r5")), ("Memories of nobody", () => bridge.Memories("r0")),
        };
        foreach ((string name, Func<string> read) in readouts)
        {
            string json = read();
            try
            {
                using JsonDocument document = JsonDocument.Parse(json);
            }
            catch (JsonException problem)
            {
                throw new Exception($"{name} {when} is not valid JSON: {problem.Message}");
            }
            Check.Same(json, read(), $"{name} {when} reads the same twice");
        }
    }
}
