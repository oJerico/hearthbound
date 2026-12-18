using System;
using System.Buffers;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using InheritTheWinter.Sim;

namespace InheritTheWinter.Browser;

/// <summary>
/// The page's side of the contract. It exposes exactly the commands and readouts that docs/CONTRACT.md lists, each
/// as JSON text, and adds no rule and no line of its own. The page holds one run at a time.
/// <para>This file has no browser code in it, so the simulation's tests compile it too and check what the page is sent.</para>
/// </summary>
public sealed class Bridge
{
    private Simulation sim = new();

    // ---------------------------------------------------------------- commands

    /// <summary>Starts a new run in place of the current one. If the start is rejected, the current run stays.</summary>
    public string StartRun(string scenario, int seed)
    {
        var fresh = new Simulation();
        CommandResult result = fresh.StartRun(scenario, seed);
        if (result.Accepted) sim = fresh;
        return Result(result);
    }

    public string SetHeat(string household, string level) => Result(sim.SetHeat(household, level));

    public string AssignApprentice(string resident) => Result(sim.AssignApprentice(resident));

    public string SealDoors() => Result(sim.SealDoors());

    public string ResolveWinter() => Result(sim.ResolveWinter());

    public string AnswerItem(string item, string answer) => Result(sim.AnswerItem(item, answer));

    public string TableProposal(string kind, string target) => Result(sim.TableProposal(kind, target));
    public string MakePromise(string to, string kind, string target) => Result(sim.MakePromise(to, kind, target));
    public string CallVote(string request, string keeperChoice) => Result(sim.CallVote(request, keeperChoice));

    public string CloseReckoning() => Result(sim.CloseReckoning());

    // ---------------------------------------------------------------- readouts

    public string Dials(string resident) => Json(json =>
    {
        json.WriteStartArray();
        foreach (var tie in sim.Dials(resident))
        {
            json.WriteStartObject();
            json.WriteString("toward", tie.Toward);
            json.WriteNumber("affection", tie.Affection);
            json.WriteNumber("trust", tie.Trust);
            json.WriteNumber("respect", tie.Respect);
            json.WriteEndObject();
        }
        json.WriteEndArray();
    });

    public string VoteResult() => Json(json =>
    {
        if (sim.VoteResult() is not VoteReadout vote) { json.WriteNullValue(); return; }
        json.WriteStartObject();
        json.WriteString("request", vote.Request);
        json.WriteString("sponsor", vote.Sponsor);
        json.WriteString("proposal", vote.Proposal);
        json.WriteNumber("slot", vote.Slot);
        json.WriteBoolean("held", vote.Held);
        json.WriteBoolean("passed", vote.Passed);
        json.WriteString("line", vote.Line);
        json.WriteString("result", vote.Result);
        json.WriteStartArray("ballots");
        foreach (var b in vote.Ballots)
        {
            json.WriteStartObject();
            json.WriteString("resident", b.Resident);
            json.WriteNumber("loyalty", b.Loyalty);
            json.WriteNumber("trust", b.Trust);
            json.WriteNumber("heat", b.Heat);
            json.WriteNumber("values", b.Values);
            json.WriteNumber("ambition", b.Ambition);
            json.WriteString("item", b.Item);
            json.WriteString("answer", b.Answer);
            json.WriteNumber("support", b.Support);
            json.WriteNumber("credibility", b.Credibility);
            json.WriteBoolean("conflict", b.Conflict);
            json.WriteBoolean("isKeeper", b.IsKeeper);
            json.WriteNumber("total", b.Total);
            json.WriteBoolean("yes", b.Yes);
            json.WriteString("line", b.Line);
            json.WriteEndObject();
        }
        json.WriteEndArray();
        json.WriteEndObject();
    });

    /// <summary>This year's challenge for the office of Keeper and, once the Reckoning has closed, every ballot. Null without one.</summary>
    public string Leadership() => Json(json =>
    {
        if (sim.Leadership() is not LeadershipReadout vote) { json.WriteNullValue(); return; }
        json.WriteStartObject();
        json.WriteNumber("year", vote.Year);
        json.WriteString("keeper", vote.Keeper);
        json.WriteString("challenger", vote.Challenger);
        json.WriteNumber("tenure", vote.Tenure);
        Words(json, "voters", vote.Voters);
        json.WriteString("line", vote.Line);
        json.WriteString("tenureLine", vote.TenureLine);
        json.WriteString("scoreLine", vote.ScoreLine);
        json.WriteStartArray("offers");
        foreach (OfferReadout offer in vote.Offers)
        {
            json.WriteStartObject();
            json.WriteString("id", offer.Id);
            json.WriteString("household", offer.Household);
            json.WriteString("level", offer.Level);
            json.WriteNumber("dueYear", offer.DueYear);
            json.WriteString("match", offer.Match);
            json.WriteBoolean("canMatch", offer.CanMatch);
            json.WriteString("line", offer.Line);
            json.WriteString("matchLine", offer.MatchLine);
            json.WriteString("clashLine", offer.ClashLine);
            json.WriteEndObject();
        }
        json.WriteEndArray();
        json.WriteBoolean("held", vote.Held);
        json.WriteBoolean("keeperStays", vote.KeeperStays);
        json.WriteNumber("forKeeper", vote.ForKeeper);
        json.WriteNumber("forChallenger", vote.ForChallenger);
        json.WriteString("result", vote.Result);
        json.WriteStartArray("ballots");
        foreach (LeaderBallotReadout ballot in vote.Ballots)
        {
            json.WriteStartObject();
            json.WriteString("resident", ballot.Resident);
            json.WriteString("role", ballot.Role);
            json.WriteNumber("loyalty", ballot.Loyalty);
            json.WriteNumber("trust", ballot.Trust);
            json.WriteNumber("tenure", ballot.Tenure);
            json.WriteString("offer", ballot.Offer);
            json.WriteNumber("offerPoints", ballot.OfferPoints);
            Belief(json, "offerBelief", ballot.OfferBelief);
            json.WriteString("match", ballot.Match);
            json.WriteNumber("matchPoints", ballot.MatchPoints);
            Belief(json, "matchBelief", ballot.MatchBelief);
            json.WriteBoolean("matchConflict", ballot.MatchConflict);
            json.WriteNumber("total", ballot.Total);
            json.WriteBoolean("forChallenger", ballot.ForChallenger);
            json.WriteString("line", ballot.Line);
            json.WriteEndObject();
        }
        json.WriteEndArray();
        json.WriteEndObject();
    });

    /// <summary>The latest change of Keeper, with the mandate and the promises that passed with the office. Null when there was none.</summary>
    public string Succession() => Json(json =>
    {
        if (sim.Succession() is not SuccessionReadout succession) { json.WriteNullValue(); return; }
        json.WriteStartObject();
        json.WriteNumber("year", succession.Year);
        json.WriteString("oldKeeper", succession.OldKeeper);
        json.WriteString("newKeeper", succession.NewKeeper);
        json.WriteString("line", succession.Line);
        json.WriteString("mandateLine", succession.MandateLine);
        json.WriteString("movedLine", succession.MovedLine);
        json.WriteString("shortfallLine", succession.ShortfallLine);
        Promises(json, "mandate", succession.Mandate);
        Promises(json, "moved", succession.Moved);
        json.WriteEndObject();
    });

    public string Scenarios() => Json(json =>
    {
        json.WriteStartArray();
        foreach (ScenarioReadout one in sim.Scenarios())
        {
            json.WriteStartObject();
            json.WriteString("id", one.Id);
            json.WriteString("title", one.Title);
            json.WriteNumber("year", one.Year);
            json.WriteString("intro", one.Intro);
            json.WriteEndObject();
        }
        json.WriteEndArray();
    });

    public string Run() => Json(json =>
    {
        RunReadout run = sim.Run();
        json.WriteStartObject();
        json.WriteBoolean("started", run.Started);
        json.WriteString("scenario", run.Scenario);
        json.WriteString("title", run.Title);
        json.WriteString("intro", run.Intro);
        json.WriteString("rulesVersion", run.RulesVersion);
        json.WriteString("dataVersion", run.DataVersion);
        json.WriteNumber("seed", run.Seed);
        json.WriteNumber("year", run.Year);
        json.WriteString("phase", run.Phase);
        json.WriteString("phaseName", run.PhaseName);
        json.WriteString("keeper", run.Keeper);
        json.WriteStartArray("checksums");
        foreach (PhaseChecksum one in run.Checksums)
        {
            json.WriteStartObject();
            json.WriteNumber("year", one.Year);
            json.WriteString("phase", one.Phase);
            json.WriteString("checksum", one.Checksum);
            json.WriteEndObject();
        }
        json.WriteEndArray();
        json.WriteBoolean("complete", run.Complete);
        json.WriteEndObject();
    });

    public string Settlement() => Json(json =>
    {
        SettlementReadout settlement = sim.Settlement();
        json.WriteStartObject();
        json.WriteNumber("heatBudget", settlement.HeatBudget);
        json.WriteNumber("heatUsed", settlement.HeatUsed);
        json.WriteNumber("heatLeft", settlement.HeatLeft);
        json.WriteStartArray("levels");
        foreach (HeatOption one in settlement.Levels)
        {
            json.WriteStartObject();
            json.WriteString("level", one.Level);
            json.WriteString("name", one.Name);
            json.WriteNumber("cost", one.Cost);
            json.WriteEndObject();
        }
        json.WriteEndArray();
        json.WriteNumber("warmPlaces", settlement.WarmPlaces);
        json.WriteNumber("warmPlacesUsed", settlement.WarmPlacesUsed);
        json.WriteBoolean("fixed", settlement.Fixed);
        json.WriteStartArray("allocation");
        foreach (HouseholdHeat one in settlement.Allocation)
        {
            json.WriteStartObject();
            json.WriteString("household", one.Household);
            json.WriteString("level", one.Level);
            json.WriteEndObject();
        }
        json.WriteEndArray();
        json.WriteString("furnaceEngineer", settlement.FurnaceEngineer);
        json.WriteString("apprentice", settlement.Apprentice);
        Words(json, "apprenticeCandidates", settlement.ApprenticeCandidates);
        json.WriteString("heatLine", settlement.HeatLine);
        json.WriteString("warmLine", settlement.WarmLine);
        json.WriteEndObject();
    });

    public string Households() => Json(json =>
    {
        json.WriteStartArray();
        foreach (HouseholdReadout one in sim.Households())
        {
            json.WriteStartObject();
            json.WriteString("id", one.Id);
            json.WriteString("name", one.Name);
            Words(json, "members", one.Members);
            json.WriteString("level", one.Level);
            json.WriteString("levelName", one.LevelName);
            json.WriteString("lastWinter", one.LastWinter);
            json.WriteString("lastWinterName", one.LastWinterName);
            json.WriteEndObject();
        }
        json.WriteEndArray();
    });

    public string Residents() => Json(json =>
    {
        json.WriteStartArray();
        foreach (ResidentReadout one in sim.Residents())
        {
            json.WriteStartObject();
            json.WriteString("id", one.Id);
            json.WriteString("name", one.Name);
            json.WriteNumber("age", one.Age);
            json.WriteString("household", one.Household);
            json.WriteString("post", one.Post);
            json.WriteString("postName", one.PostName);
            Words(json, "traits", one.Traits);
            Words(json, "values", one.Values);
            Words(json, "valueNames", one.ValueNames);
            if (one.Loyalty is int loyalty) json.WriteNumber("loyalty", loyalty);
            else json.WriteNull("loyalty");
            json.WriteBoolean("frail", one.Frail);
            if (one.Ambition is AmbitionReadout ambition)
            {
                json.WriteStartObject("ambition");
                json.WriteString("kind", ambition.Kind);
                json.WriteString("for", ambition.For);
                json.WriteString("strength", ambition.Strength);
                json.WriteString("line", ambition.Line);
                json.WriteEndObject();
            }
            else json.WriteNull("ambition");
            json.WriteEndObject();
        }
        json.WriteEndArray();
    });

    public string Forecast() => Json(json =>
    {
        ForecastReadout forecast = sim.Forecast();
        json.WriteStartObject();
        json.WriteBoolean("stored", forecast.Stored);
        json.WriteBoolean("complete", forecast.Complete);
        json.WriteBoolean("shortageUnavoidable", forecast.ShortageUnavoidable);
        json.WriteString("shortageLine", forecast.ShortageLine);
        json.WriteStartArray("households");
        foreach (HouseholdForecast one in forecast.Households)
        {
            json.WriteStartObject();
            json.WriteString("household", one.Household);
            json.WriteString("level", one.Level);
            json.WriteString("outcome", one.Outcome);
            json.WriteNumber("highestRisk", one.HighestRisk);
            json.WriteString("line", one.Line);
            json.WriteStartArray("members");
            foreach (ResidentRisk member in one.Members)
            {
                json.WriteStartObject();
                json.WriteString("resident", member.Resident);
                json.WriteNumber("risk", member.Risk);
                Causes(json, member.Causes);
                json.WriteEndObject();
            }
            json.WriteEndArray();
            Warnings(json, one.Warnings);
            json.WriteEndObject();
        }
        json.WriteEndArray();
        Warnings(json, forecast.Warnings);
        json.WriteString("complianceLine", forecast.ComplianceLine);
        json.WriteStartArray("compliance");
        foreach (ComplianceReadout one in forecast.Compliance)
        {
            json.WriteStartObject();
            json.WriteString("resident", one.Resident);
            json.WriteString("order", one.Order);
            json.WriteString("orderName", one.OrderName);
            json.WriteBoolean("canRefuse", one.CanRefuse);
            json.WriteString("answer", one.Answer);
            json.WriteString("answerName", one.AnswerName);
            json.WriteNumber("loyalty", one.Loyalty);
            json.WriteNumber("outlook", one.Outlook);
            json.WriteString("reason", one.Reason);
            json.WriteString("reasonLine", one.ReasonLine);
            json.WriteString("demand", one.Demand);
            json.WriteString("demandHousehold", one.DemandHousehold);
            json.WriteString("demandLevel", one.DemandLevel);
            json.WriteString("demandLine", one.DemandLine);
            json.WriteString("line", one.Line);
            json.WriteEndObject();
        }
        json.WriteEndArray();
        json.WriteString("promisesLine", forecast.PromisesLine);
        json.WriteStartArray("promises");
        foreach (PromiseForecast one in forecast.Promises)
        {
            json.WriteStartObject();
            json.WriteString("promise", one.Promise);
            json.WriteString("origin", one.Origin);
            json.WriteString("household", one.Household);
            json.WriteString("level", one.Level);
            json.WriteString("given", one.Given);
            json.WriteString("outcome", one.Outcome);
            json.WriteString("promiseLine", one.PromiseLine);
            json.WriteString("line", one.Line);
            json.WriteString("stakeLine", one.StakeLine);
            json.WriteStartArray("effects");
            foreach (PromiseEffect effect in one.Effects)
            {
                json.WriteStartObject();
                json.WriteString("resident", effect.Resident);
                json.WriteNumber("amount", effect.Amount);
                json.WriteEndObject();
            }
            json.WriteEndArray();
            json.WriteEndObject();
        }
        json.WriteEndArray();
        json.WriteEndObject();
    });

    public string WinterReport() => Json(json =>
    {
        WinterReportReadout report = sim.WinterReport();
        json.WriteStartObject();
        json.WriteBoolean("resolved", report.Resolved);
        json.WriteNumber("year", report.Year);
        json.WriteString("line", report.Line);
        Harms(json, report.Harms);
        Words(json, "unharmed", report.Unharmed);
        json.WriteEndObject();
    });

    /// <summary>The Reckoning's agenda: the items that hold a slot, in slot order, and the demands that got none.</summary>
    public string Agenda() => Json(json =>
    {
        AgendaReadout agenda = sim.Agenda();
        json.WriteStartObject();
        json.WriteBoolean("set", agenda.Set);
        json.WriteNumber("year", agenda.Year);
        json.WriteNumber("slots", agenda.Slots);
        json.WriteBoolean("closed", agenda.Closed);
        json.WriteNumber("unanswered", agenda.Unanswered);
        json.WriteString("line", agenda.Line);
        Words(json, "notices", agenda.Notices);
        Items(json, "items", agenda.Items);
        Items(json, "withoutSlot", agenda.WithoutSlot);
        json.WriteEndObject();
    });

    /// <summary>The promise ledger.</summary>
    public string Ledger() => Json(json =>
    {
        LedgerReadout ledger = sim.Ledger();
        json.WriteStartObject();
        json.WriteString("line", ledger.Line);
        json.WriteString("dueLine", ledger.DueLine);
        Promises(json, "promises", ledger.Promises);
        Promises(json, "due", ledger.Due);
        Promises(json, "pending", ledger.Pending);
        json.WriteEndObject();
    });

    /// <summary>The Chronicle: each closed year with its entries, and the residents each entry involves.</summary>
    public string Chronicle() => Json(json =>
    {
        ChronicleReadout chronicle = sim.Chronicle();
        json.WriteStartObject();
        json.WriteString("line", chronicle.Line);
        json.WriteStartArray("years");
        foreach (ChronicleYear year in chronicle.Years)
        {
            json.WriteStartObject();
            json.WriteNumber("year", year.Year);
            json.WriteString("keeper", year.Keeper);
            json.WriteString("line", year.Line);
            json.WriteStartArray("entries");
            foreach (ChronicleEntry entry in year.Entries)
            {
                json.WriteStartObject();
                json.WriteNumber("year", entry.Year);
                json.WriteString("kind", entry.Kind);
                json.WriteString("event", entry.Event);
                json.WriteString("item", entry.Item);
                Words(json, "people", entry.People);
                json.WriteString("line", entry.Line);
                json.WriteEndObject();
            }
            json.WriteEndArray();
            json.WriteEndObject();
        }
        json.WriteEndArray();
        json.WriteEndObject();
    });

    /// <summary>Why one resident's loyalty stands where it does. The amounts add up to the total.</summary>
    public string Why(string resident) => Json(json =>
    {
        WhyReadout why = sim.Why(resident);
        json.WriteStartObject();
        json.WriteBoolean("found", why.Found);
        json.WriteString("resident", why.Resident);
        json.WriteBoolean("hasLoyalty", why.HasLoyalty);
        json.WriteNumber("standing", why.Standing);
        json.WriteNumber("total", why.Total);
        json.WriteNumber("moved", why.Moved);
        json.WriteString("line", why.Line);
        json.WriteStartArray("contributions");
        foreach (ContributionReadout one in why.Contributions)
        {
            json.WriteStartObject();
            json.WriteString("source", one.Source);
            json.WriteString("sourceName", one.SourceName);
            json.WriteString("kind", one.Kind);
            json.WriteString("event", one.Event);
            json.WriteNumber("year", one.Year);
            json.WriteString("memory", one.Memory);
            json.WriteNumber("amount", one.Amount);
            json.WriteString("line", one.Line);
            json.WriteEndObject();
        }
        json.WriteEndArray();
        json.WriteEndObject();
    });

    /// <summary>Every memory one resident holds.</summary>
    public string Memories(string resident) => Json(json =>
    {
        json.WriteStartArray();
        foreach (MemoryReadout one in sim.Memories(resident))
        {
            json.WriteStartObject();
            json.WriteString("id", one.Id);
            json.WriteString("resident", one.Resident);
            json.WriteNumber("year", one.Year);
            json.WriteString("event", one.Event);
            json.WriteString("type", one.Type);
            json.WriteString("victim", one.Victim);
            json.WriteString("about", one.About);
            json.WriteString("landing", one.Landing);
            json.WriteNumber("strength", one.Strength);
            json.WriteBoolean("secondhand", one.Secondhand);
            json.WriteBoolean("madeRight", one.MadeRight);
            json.WriteNumber("loyalty", one.Loyalty);
            json.WriteString("line", one.Line);
            json.WriteEndObject();
        }
        json.WriteEndArray();
    });

    /// <summary>The replay record, as its fields and as the one text that <see cref="Replay"/> reads back.</summary>
    public string RunRecord() => Json(json =>
    {
        RunRecord record = sim.RunRecord();
        json.WriteStartObject();
        json.WriteString("scenario", record.Scenario);
        json.WriteString("rulesVersion", record.RulesVersion);
        json.WriteString("dataVersion", record.DataVersion);
        json.WriteNumber("seed", record.Seed);
        json.WriteStartArray("commands");
        foreach (LoggedCommand command in record.Commands)
        {
            json.WriteStartObject();
            json.WriteString("name", command.Name);
            Words(json, "arguments", command.Arguments);
            json.WriteEndObject();
        }
        json.WriteEndArray();
        json.WriteStartArray("checksums");
        foreach (PhaseChecksum one in record.Checksums)
        {
            json.WriteStartObject();
            json.WriteNumber("year", one.Year);
            json.WriteString("phase", one.Phase);
            json.WriteString("checksum", one.Checksum);
            json.WriteEndObject();
        }
        json.WriteEndArray();
        json.WriteString("text", record.ToText());
        json.WriteEndObject();
    });

    /// <summary>Replays a record's text on a fresh simulation. The current run is not touched.</summary>
    public string Replay(string recordText) => Json(json =>
    {
        ReplayResult replay = Simulation.Replay(recordText);
        json.WriteStartObject();
        json.WriteBoolean("accepted", replay.Accepted);
        json.WriteString("reason", replay.Reason);
        json.WriteBoolean("matches", replay.Matches);
        json.WriteString("line", replay.Line);
        json.WriteStartArray("phases");
        foreach (ReplayPhase phase in replay.Phases)
        {
            json.WriteStartObject();
            json.WriteNumber("year", phase.Year);
            json.WriteString("phase", phase.Phase);
            json.WriteString("phaseName", phase.PhaseName);
            json.WriteString("recorded", phase.Recorded);
            json.WriteString("replayed", phase.Replayed);
            json.WriteBoolean("matches", phase.Matches);
            json.WriteEndObject();
        }
        json.WriteEndArray();
        json.WriteEndObject();
    });

    // ----------------------------------------------------------------- helpers

    private static string Result(CommandResult result) => Json(json =>
    {
        json.WriteStartObject();
        json.WriteBoolean("accepted", result.Accepted);
        json.WriteString("reason", result.Reason);
        json.WriteString("line", result.Line);
        json.WriteEndObject();
    });

    private static void Words(Utf8JsonWriter json, string name, IReadOnlyList<string> words)
    {
        json.WriteStartArray(name);
        foreach (string word in words) json.WriteStringValue(word);
        json.WriteEndArray();
    }

    private static void Harms(Utf8JsonWriter json, IReadOnlyList<HarmReadout> harms)
    {
        json.WriteStartArray("harms");
        foreach (HarmReadout harm in harms)
        {
            json.WriteStartObject();
            json.WriteString("event", harm.Event);
            json.WriteString("resident", harm.Resident);
            json.WriteString("kind", harm.Kind);
            json.WriteString("kindName", harm.KindName);
            json.WriteNumber("days", harm.Days);
            json.WriteString("line", harm.Line);
            json.WriteNumber("risk", harm.Risk);
            json.WriteNumber("draw", harm.Draw);
            json.WriteString("riskLine", harm.RiskLine);
            Causes(json, harm.Causes);
            json.WriteStartArray("decisionLinks");
            foreach (DecisionLink link in harm.DecisionLinks)
            {
                json.WriteStartObject();
                json.WriteString("kind", link.Kind);
                json.WriteString("household", link.Household);
                json.WriteString("level", link.Level);
                json.WriteString("line", link.Line);
                json.WriteEndObject();
            }
            json.WriteEndArray();
            json.WriteString("avoidability", harm.Avoidability);
            json.WriteString("avoidabilityLine", harm.AvoidabilityLine);
            Warnings(json, harm.Warnings);
            json.WriteEndObject();
        }
        json.WriteEndArray();
    }

    private static void Items(Utf8JsonWriter json, string name, IReadOnlyList<AgendaItemReadout> items)
    {
        json.WriteStartArray(name);
        foreach (AgendaItemReadout item in items)
        {
            json.WriteStartObject();
            json.WriteString("id", item.Id);
            json.WriteNumber("year", item.Year);
            json.WriteNumber("slot", item.Slot);
            json.WriteString("slotReason", item.SlotReason);
            json.WriteNumber("rank", item.Rank);
            json.WriteString("slotLine", item.SlotLine);
            json.WriteString("kind", item.Kind);
            json.WriteString("demand", item.Demand);
            json.WriteString("household", item.Household);
            json.WriteString("level", item.Level);
            json.WriteNumber("dueYear", item.DueYear);
            json.WriteString("demandLine", item.DemandLine);
            json.WriteString("ground", item.Ground);
            json.WriteString("speaker", item.Speaker);
            json.WriteStartArray("backers");
            foreach (BackerReadout backer in item.Backers)
            {
                json.WriteStartObject();
                json.WriteString("resident", backer.Resident);
                json.WriteString("ground", backer.Ground);
                json.WriteString("line", backer.Line);
                json.WriteEndObject();
            }
            json.WriteEndArray();
            json.WriteNumber("backing", item.Backing);
            json.WriteNumber("severity", item.Severity);
            json.WriteString("leadEvent", item.LeadEvent);
            Harms(json, item.Harms);
            json.WriteString("line", item.Line);
            json.WriteString("answer", item.Answer);
            json.WriteString("answerLine", item.AnswerLine);
            json.WriteString("promise", item.Promise);
            json.WriteEndObject();
        }
        json.WriteEndArray();
    }

    private static void Promises(Utf8JsonWriter json, string name, IReadOnlyList<PromiseReadout> promises)
    {
        json.WriteStartArray(name);
        foreach (PromiseReadout promise in promises)
        {
            json.WriteStartObject();
            json.WriteString("id", promise.Id);
            json.WriteString("maker", promise.Maker);
            json.WriteString("binds", promise.Binds);
            json.WriteString("bindsName", promise.BindsName);
            Words(json, "beneficiaries", promise.Beneficiaries);
            json.WriteString("kind", promise.Kind);
            json.WriteString("household", promise.Household);
            json.WriteString("level", promise.Level);
            json.WriteNumber("yearMade", promise.YearMade);
            json.WriteNumber("yearDue", promise.YearDue);
            Words(json, "witnesses", promise.Witnesses);
            json.WriteString("state", promise.State);
            json.WriteString("stateName", promise.StateName);
            json.WriteNumber("yearSettled", promise.YearSettled);
            json.WriteString("item", promise.Item);
            json.WriteString("origin", promise.Origin);
            json.WriteString("bound", promise.Bound);
            json.WriteString("offer", promise.Offer);
            json.WriteString("line", promise.Line);
            json.WriteEndObject();
        }
        json.WriteEndArray();
    }

    private static void Belief(Utf8JsonWriter json, string name, BeliefReadout? belief)
    {
        if (belief is null) { json.WriteNull(name); return; }
        json.WriteStartObject(name);
        json.WriteString("person", belief.Person);
        json.WriteNumber("trust", belief.Trust);
        json.WriteNumber("kept", belief.Kept);
        json.WriteNumber("broken", belief.Broken);
        json.WriteNumber("credibility", belief.Credibility);
        json.WriteString("line", belief.Line);
        json.WriteEndObject();
    }

    private static void Causes(Utf8JsonWriter json, IReadOnlyList<CauseReadout> causes)
    {
        json.WriteStartArray("causes");
        foreach (CauseReadout cause in causes)
        {
            json.WriteStartObject();
            json.WriteString("kind", cause.Kind);
            json.WriteString("name", cause.Name);
            json.WriteNumber("points", cause.Points);
            json.WriteEndObject();
        }
        json.WriteEndArray();
    }

    private static void Warnings(Utf8JsonWriter json, IReadOnlyList<WarningReadout> warnings)
    {
        json.WriteStartArray("warnings");
        foreach (WarningReadout warning in warnings)
        {
            json.WriteStartObject();
            json.WriteString("kind", warning.Kind);
            json.WriteString("household", warning.Household);
            json.WriteString("resident", warning.Resident);
            json.WriteString("line", warning.Line);
            json.WriteEndObject();
        }
        json.WriteEndArray();
    }

    private static string Json(Action<Utf8JsonWriter> write)
    {
        var buffer = new ArrayBufferWriter<byte>();
        using (var json = new Utf8JsonWriter(buffer)) write(json);
        return Encoding.UTF8.GetString(buffer.WrittenSpan);
    }
}
