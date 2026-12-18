namespace InheritTheWinter.Sim;

/// <summary>
/// One run of Inherit the Winter. Every client drives it the same way, through the commands and readouts that
/// docs/CONTRACT.md lists, and nothing else.
/// <para>A command is accepted or rejected with a reason, and a rejected command changes nothing. A readout never
/// changes the simulation and never draws a random number.</para>
/// </summary>
public sealed class Simulation
{
    private readonly GameData data;
    private readonly Templates text;
    private State? state;

    /// <summary>A simulation on the built-in data, waiting for <see cref="StartRun"/>.</summary>
    public Simulation() : this(GameData.BuiltIn) { }

    internal Simulation(GameData data)
    {
        this.data = data;
        text = data.Templates;
    }

    // ---------------------------------------------------------------- commands

    /// <summary>Loads a starting state and opens its own starting year at the Sealing.</summary>
    public CommandResult StartRun(string scenario, int seed)
    {
        if (state is not null) return Reject("run-already-started");
        ScenarioData? found = data.Scenario(scenario ?? "");
        if (found is null) return Reject("unknown-scenario", ("scenario", scenario ?? ""));
        state = new State(found, seed);
        Bonds.Inherit(state, data.Memories);
        return CommandResult.Ok;
    }

    /// <summary>Drafts a household's winter heat: cold, adequate or warm.</summary>
    public CommandResult SetHeat(string household, string level)
    {
        if (WrongPhase(Phase.Sealing) is CommandResult wrong) return wrong;
        State run = state!;
        HouseholdState? home = run.Household(household ?? "");
        if (home is null) return Reject("unknown-household", ("household", household ?? ""));
        if (!Names.TryLevel(level, out Heat wanted)) return Reject("unknown-level", ("level", level ?? ""));
        if (home.Draft != wanted)
        {
            // The household's own draft is released first, so a warm household can be changed.
            int left = run.Scenario.HeatBudget - run.DraftedHeat(except: home);
            int cost = run.Scenario.Cost(wanted);
            if (cost > left)
            {
                return Reject("budget-exceeded",
                    ("level", text.Fill("level." + Names.Of(wanted))), ("household", Describe.HouseholdName(text, home)),
                    ("cost", Digits.Of(cost)), ("left", Digits.Of(left)), ("budget", Digits.Of(run.Scenario.HeatBudget)));
            }
            if (wanted == Heat.Warm && run.DraftedWarmPlaces(except: home) >= run.Scenario.WarmPlaces) return Reject("no-warm-place");
            home.Draft = wanted;
        }
        return Accept("SetHeat", home.Id, Names.Of(wanted));
    }

    /// <summary>Drafts who trains under the Furnace engineer. Null, the empty string or "none" leaves the place empty.</summary>
    public CommandResult AssignApprentice(string? resident)
    {
        if (WrongPhase(Phase.Sealing) is CommandResult wrong) return wrong;
        State run = state!;
        if (string.IsNullOrEmpty(resident) || resident == "none")
        {
            run.DraftApprentice = "";
            return Accept("AssignApprentice", "none");
        }
        ResidentState? chosen = run.Resident(resident);
        if (chosen is null) return Reject("unknown-resident", ("resident", resident));
        string bar = run.ApprenticeBar(chosen);
        if (bar != "")
        {
            return new CommandResult(false, "cannot-hold-place", text.Line("reject.cannot-hold-place." + bar,
                ("name", chosen.Name), ("age", Digits.Of(chosen.Age)), ("minimum", Digits.Of(Rules.ApprenticeAge))));
        }
        run.DraftApprentice = chosen.Id;
        return Accept("AssignApprentice", chosen.Id);
    }

    /// <summary>Fixes the allocations, records the Sealing as an event, stores a copy of the forecast and moves to Winter.</summary>
    public CommandResult SealDoors()
    {
        if (WrongPhase(Phase.Sealing) is CommandResult wrong) return wrong;
        State run = state!;
        var unset = run.Households.Where(household => household.Draft is null)
            .Select(household => Describe.HouseholdName(text, household)).ToList();
        if (unset.Count > 0) return Reject("household-without-heat", ("households", text.List(unset)));

        // The forecast for the draft is the one that is kept, and it says who would refuse what. A resident given
        // the apprentice place who refuses it does not take it, by the same answer the forecast showed.
        ForecastFact forecast = Winter.Forecast(run);
        string refused = Compliance.Refuser(forecast.Compliance);
        var levels = new List<SealedHeat>(run.Households.Count);
        foreach (HouseholdState household in run.Households)
        {
            household.Fixed = household.Draft;
            levels.Add(new SealedHeat(household.Id, household.Draft!.Value));
        }
        run.Apprentice = refused == "" ? run.DraftApprentice : "";
        run.Sealings.Add(new SealingFact("e" + Digits.Of(run.NextEvent++), run.Year, run.Keeper, run.FurnaceEngineer, levels, run.Apprentice, refused));
        run.StoredForecast = forecast;
        return Finish(Phase.Sealing, Phase.Winter, "SealDoors");
    }

    /// <summary>
    /// Runs the winter in one step and records every harm with its causes. Then it records what the winter leaves
    /// behind, the memories and the changes to loyalty, builds the agenda and moves to the Reckoning.
    /// </summary>
    public CommandResult ResolveWinter()
    {
        if (WrongPhase(Phase.Winter) is CommandResult wrong) return wrong;
        State run = state!;
        List<HarmFact> harms = Winter.Resolve(run);
        Bonds.AfterWinter(run, harms, data.Memories);
        // The sealed doors also settle every promise of heat that named this winter.
        Promises.Settle(run);
        Reckoning.BuildAgenda(run, harms);
        return Finish(Phase.Winter, Phase.Reckoning, "ResolveWinter");
    }

    /// <summary>
    /// Answers an agenda item with grant, promise or refuse. An answer is final. A promise goes into the ledger at
    /// once, and what the answer does to anyone's loyalty is applied when the Reckoning closes.
    /// </summary>
    public CommandResult AnswerItem(string item, string answer)
    {
        if (WrongPhase(Phase.Reckoning) is CommandResult wrong) return wrong;
        State run = state!;
        AgendaItemFact? found = run.Item(item ?? "");
        if (found is null) return Reject("unknown-item", ("item", item ?? ""));
        if (!Reckoning.Answers.Contains(answer)) return Reject("unknown-answer", ("answer", answer ?? ""));
        if (found.Slot == 0) return Reject("item-without-slot", ("item", found.Id));
        if (found.Answer != "") return Reject("already-answered", ("item", found.Id));
        if (answer == Reckoning.Grant && Reckoning.GrantProblem(run, found) is (string kind, int need, int have))
        {
            return new CommandResult(false, "grant-impossible",
                text.Line("reject.grant-impossible." + kind, ("need", Digits.Of(need)), ("have", Digits.Of(have))));
        }
        Reckoning.Answer(run, found, answer);
        return Accept("AnswerItem", found.Id, answer);
    }

    public CommandResult TableProposal(string kind, string target)
    {
        if (WrongPhase(Phase.Reckoning) is CommandResult wrong) return wrong;
        State run = state!;
        if (kind != Admissions.Kind || run.Scenario.Request is not RequestData request || request.Id != target || run.Motion != null)
            return Reject("proposal-unavailable");
        int slot = Reckoning.Seated(run).Count + 1;
        if (slot > Rules.AgendaSlots) return Reject("agenda-full");
        run.Motion = new Motion("a" + Digits.Of(run.NextItem++), run.Year, slot,
            "e" + Digits.Of(run.NextEvent++), Array.Empty<Ballot>());
        return Accept("TableProposal", kind, target);
    }

    /// <summary>
    /// A promise the Keeper makes from the chair without an item to answer. Two kinds exist. <c>call-vote</c>
    /// pledges the sponsor of an admission request a hearing. <c>match-offer</c> matches a challenger's offer:
    /// <paramref name="to"/> is the household the offer names and <paramref name="target"/> the offer.
    /// </summary>
    public CommandResult MakePromise(string to, string kind, string target)
    {
        if (WrongPhase(Phase.Reckoning) is CommandResult wrong) return wrong;
        State run = state!;
        if (kind == Sim.Leadership.Match)
        {
            if (Sim.Leadership.Standing(run) is not ChallengeData challenge
                || challenge.Offers.FirstOrDefault(one => one.Id == target) is not OfferData offer
                || offer.Household != to || Sim.Leadership.MatchOf(run, offer) is not null) return Reject("match-unavailable");
            Sim.Leadership.MakeMatch(run, offer);
            return Accept("MakePromise", to, kind, target);
        }
        if (kind != Admissions.Hearing || run.Scenario.Request is not RequestData request ||
            target != request.Id || to != request.Sponsor || run.Motion != null || run.Promises.Any(p => p.Kind == kind))
            return Reject("hearing-unavailable");
        run.Promises.Add(new PromiseFact("p" + Digits.Of(run.NextPromise++), run.Keeper, Reckoning.Office,
            new[] { to }, kind, "", null, run.Year, run.Year + 1,
            Reckoning.Witnesses(run), Reckoning.Open, 0, "", Reckoning.ByHearing, run.Keeper, ""));
        return Accept("MakePromise", to, kind, target);
    }

    public CommandResult CallVote(string request, string keeperChoice)
    {
        if (WrongPhase(Phase.Reckoning) is CommandResult wrong) return wrong;
        State run = state!;
        if (run.Scenario.Request is not RequestData data || data.Id != request ||
            run.Motion is not Motion motion || motion.Ballots.Count > 0) return Reject("vote-unavailable");
        if (keeperChoice is not ("yes" or "no")) return Reject("invalid-ballot");
        run.Motion = motion with { Ballots = Admissions.Vote(run, data, keeperChoice == "yes") };
        return Accept("CallVote", request, keeperChoice);
    }

    public VoteReadout? VoteResult() => state is State run && run.WinterResolved && run.Scenario.Request is RequestData request
        ? Admissions.Read(run, text, request) : null;

    /// <summary>
    /// This year's challenge for the office of Keeper and, once the Reckoning has closed, the vote on it with
    /// every ballot explained. Null when nobody stands against the Keeper this year.
    /// </summary>
    public LeadershipReadout? Leadership() => state is State run ? Describe.Leadership(run, text) : null;

    /// <summary>The latest change of Keeper: who gave way to whom, the mandate, and the promises that moved with the office. Null when there was none.</summary>
    public SuccessionReadout? Succession() => state is State run ? Describe.Succession(run, text) : null;

    public IReadOnlyList<DialReadout> Dials(string resident) =>
        state is State run && run.Resident(resident ?? "") is ResidentState fromResident
            ? run.Residents.Where(r => r.Id != fromResident.Id).Select(r => Ties.Dials(run, fromResident.Id, r.Id)).ToList()
            : Array.Empty<DialReadout>();

    /// <summary>
    /// Closes the Reckoning: applies what the answers change, a granted demand's memories made right and the
    /// loyalty gained or lost, and moves to the Turn of the year.
    /// </summary>
    public CommandResult CloseReckoning()
    {
        if (WrongPhase(Phase.Reckoning) is CommandResult wrong) return wrong;
        State run = state!;
        int waiting = Reckoning.Seated(run).Count(item => item.Answer == "");
        if (waiting > 0) return Reject("items-unanswered", ("waiting", Digits.Of(waiting)));
        if (run.Motion is { Ballots.Count: 0 }) return Reject("vote-pending");
        // The office promised a hearing. Either result fulfils it, even before the deadline.
        if (run.Motion is { Ballots.Count: > 0 } held && held.Year == run.Year)
        {
            int at = run.Promises.FindIndex(p => p.Kind == Admissions.Hearing && p.State == Reckoning.Open);
            if (at >= 0)
                run.Promises[at] = run.Promises[at] with { State = Reckoning.Kept, YearSettled = run.Year };
        }
        Reckoning.Close(run);
        // Loyalty has moved, so the Hall votes on the meeting that just ended. A lost vote hands over the office.
        Sim.Leadership.Decide(run);
        return Finish(Phase.Reckoning, Phase.TurnOfYear, "CloseReckoning");
    }

    // ---------------------------------------------------------------- readouts

    /// <summary>The starting states that <see cref="StartRun"/> can load.</summary>
    public IReadOnlyList<ScenarioReadout> Scenarios() =>
        data.Scenarios.Select(one => new ScenarioReadout(one.Id, one.Title, one.Year, one.Intro)).ToList();

    public RunReadout Run()
    {
        if (state is not State run)
        {
            return new RunReadout(false, "", "", "", Rules.Version, data.Version, 0, 0,
                Names.Of(Phase.BeforeRun), PhaseName(Phase.BeforeRun), "", Array.Empty<PhaseChecksum>(), false);
        }
        return new RunReadout(true, run.Scenario.Id, run.Scenario.Title, run.Scenario.Intro, Rules.Version, data.Version,
            run.Seed, run.Year, Names.Of(run.Phase), PhaseName(run.Phase), run.Keeper, run.Checksums.ToList(),
            // Every starting state so far ends after its one year. The second year arrives in Part 5.
            run.Phase == Phase.TurnOfYear);
    }

    public SettlementReadout Settlement()
    {
        if (state is not State run)
        {
            return new SettlementReadout(0, 0, 0, Array.Empty<HeatOption>(), 0, 0, false,
                Array.Empty<HouseholdHeat>(), "", "", Array.Empty<string>(), "", "");
        }
        ScenarioData scenario = run.Scenario;
        bool isFixed = run.Phase != Phase.Sealing;
        int used = run.DraftedHeat();
        int warm = run.DraftedWarmPlaces();
        return new SettlementReadout(
            scenario.HeatBudget, used, scenario.HeatBudget - used,
            Names.Levels.Select(level => new HeatOption(Names.Of(level), text.Fill("level." + Names.Of(level)), scenario.Cost(level))).ToList(),
            scenario.WarmPlaces, warm, isFixed,
            run.Households.Select(household => new HouseholdHeat(household.Id, Names.Of(household.Draft))).ToList(),
            run.FurnaceEngineer, isFixed ? run.Apprentice : run.DraftApprentice,
            run.Residents.Where(resident => run.ApprenticeBar(resident) == "").Select(resident => resident.Id).ToList(),
            text.Line(isFixed ? "settlement.heat.fixed" : "settlement.heat.drafted", ("used", Digits.Of(used)), ("budget", Digits.Of(scenario.HeatBudget))),
            text.Line("settlement.warm", ("used", Digits.Of(warm)), ("places", Digits.Of(scenario.WarmPlaces))));
    }

    public IReadOnlyList<HouseholdReadout> Households()
    {
        if (state is not State run) return Array.Empty<HouseholdReadout>();
        return run.Households.Select(household => new HouseholdReadout(
            household.Id, Templates.Sentence(Describe.HouseholdName(text, household)), household.Members.ToList(),
            Names.Of(household.Draft), LevelName(household.Draft),
            Names.Of(household.LastWinter), LevelName(household.LastWinter))).ToList();
    }

    public IReadOnlyList<ResidentReadout> Residents()
    {
        if (state is not State run) return Array.Empty<ResidentReadout>();
        return run.Residents.Select(resident =>
        {
            string post = resident.Id == run.Keeper ? "keeper"
                : resident.Id == run.FurnaceEngineer ? "furnace-engineer"
                : resident.Id == run.Apprentice ? "apprentice" : "";
            return new ResidentReadout(
                resident.Id, resident.Name, resident.Age, resident.Household, post, post == "" ? "" : text.Fill("post." + post),
                resident.Traits.ToList(), resident.Values.ToList(), resident.Values.Select(value => text.Fill("value." + value)).ToList(),
                Bonds.Loyalty(run, resident), resident.Frail, Describe.Ambition(run, text, resident));
        }).ToList();
    }

    /// <summary>
    /// Why a resident's loyalty to the Keeper stands where it does: the total and every part of it, each with its
    /// amount, its source and a finished line. The amounts always add up to the total.
    /// </summary>
    public WhyReadout Why(string resident)
    {
        if (state is not State run) return NoWhy(resident, "no-run");
        return run.Resident(resident ?? "") is ResidentState found
            ? Describe.Why(run, text, found)
            : NoWhy(resident, "unknown-resident", ("resident", resident ?? ""));
    }

    /// <summary>Every memory a resident holds, in the order they formed. Empty for the Keeper and for a resident nobody knows.</summary>
    public IReadOnlyList<MemoryReadout> Memories(string resident)
    {
        if (state is not State run || run.Resident(resident ?? "") is not ResidentState found) return Array.Empty<MemoryReadout>();
        return Describe.Memories(run, text, found);
    }

    /// <summary>
    /// The Reckoning's agenda: the demands that hold a slot, in slot order, each with its speaker, its backers, the
    /// facts behind it and why it has its slot, and the eligible demands that got no slot.
    /// </summary>
    public AgendaReadout Agenda()
    {
        if (state is not State run)
        {
            return new AgendaReadout(false, 0, Rules.AgendaSlots, false, 0, text.Line("agenda.pending"),
                Array.Empty<AgendaItemReadout>(), Array.Empty<AgendaItemReadout>());
        }
        return Describe.Agenda(run, text);
    }

    /// <summary>The promise ledger: every promise the Keeper has made, with its state.</summary>
    public LedgerReadout Ledger()
    {
        if (state is not State run)
        {
            return new LedgerReadout(text.Line("ledger.empty"), text.Line("ledger.due.none"),
                Array.Empty<PromiseReadout>(), Array.Empty<PromiseReadout>(), Array.Empty<PromiseReadout>());
        }
        return Describe.Ledger(run, text);
    }

    /// <summary>The forecast for the current draft, or the stored copy once the doors are sealed.</summary>
    public ForecastReadout Forecast()
    {
        if (state is not State run)
        {
            return new ForecastReadout(false, false, false, "", Array.Empty<HouseholdForecast>(), Array.Empty<WarningReadout>(),
                "", Array.Empty<ComplianceReadout>());
        }
        return run.StoredForecast is ForecastFact kept
            ? Describe.Forecast(run, text, kept, stored: true)
            : Describe.Forecast(run, text, Winter.Forecast(run), stored: false);
    }

    public WinterReportReadout WinterReport()
    {
        if (state is not State run || !run.WinterResolved)
        {
            return new WinterReportReadout(false, state?.Year ?? 0, text.Line("report.pending"), Array.Empty<HarmReadout>(), Array.Empty<string>());
        }
        int harmed = run.Harms.Count;
        string line = harmed == 0 ? text.Line("report.none")
            : text.Line(harmed == 1 ? "report.summary.one" : "report.summary", ("harmed", Digits.Of(harmed)), ("residents", Digits.Of(run.Residents.Count)));
        return new WinterReportReadout(true, run.Year, line, run.Harms.Select(harm => Describe.Harm(run, text, harm)).ToList(),
            run.Residents.Where(resident => !run.Harms.Exists(harm => harm.Resident == resident.Id)).Select(resident => resident.Id).ToList());
    }

    /// <summary>
    /// The Chronicle: every year whose Reckoning has closed, oldest first, each entry with the residents involved.
    /// It is written from what the run recorded and holds nothing of its own.
    /// </summary>
    public ChronicleReadout Chronicle() => state is not State run
        ? new ChronicleReadout(text.Line("chronicle.empty"), Array.Empty<ChronicleYear>())
        : History.Chronicle(run, text);

    /// <summary>The replay record: enough to run this run again exactly.</summary>
    public RunRecord RunRecord() => state is not State run
        ? new RunRecord("", Rules.Version, data.Version, 0, Array.Empty<LoggedCommand>(), Array.Empty<PhaseChecksum>())
        : new RunRecord(run.Scenario.Id, Rules.Version, data.Version, run.Seed, run.Log.ToList(), run.Checksums.ToList());

    // ------------------------------------------------------------------ replay

    /// <summary>
    /// Runs a record's commands on a fresh simulation and compares the checksum after every phase with the record's.
    /// It never touches a run in progress. A record made under other rules or other data is refused.
    /// </summary>
    public static ReplayResult Replay(RunRecord record) => Replay(record, GameData.BuiltIn);

    /// <summary>The same, from the record's text form.</summary>
    public static ReplayResult Replay(string recordText) => Replay(recordText, GameData.BuiltIn);

    internal static ReplayResult Replay(string recordText, GameData data) =>
        Sim.RunRecord.TryParse(recordText, out RunRecord record)
            ? Replay(record, data)
            : Refuse(data.Templates, "unreadable-record");

    internal static ReplayResult Replay(RunRecord record, GameData data)
    {
        Templates text = data.Templates;
        if (record.RulesVersion != Rules.Version)
        {
            return Refuse(text, "rules-version-differs", ("theirs", record.RulesVersion), ("ours", Rules.Version));
        }
        if (record.DataVersion != data.Version)
        {
            return Refuse(text, "data-version-differs", ("theirs", record.DataVersion), ("ours", data.Version));
        }
        var fresh = new Simulation(data);
        CommandResult started = fresh.StartRun(record.Scenario, record.Seed);
        if (!started.Accepted) return new ReplayResult(false, started.Reason, false, started.Line, Array.Empty<ReplayPhase>());

        for (int at = 0; at < record.Commands.Count; at++)
        {
            LoggedCommand command = record.Commands[at];
            CommandResult? result = (command.Name, command.Arguments.Count) switch
            {
                ("SetHeat", 2) => fresh.SetHeat(command.Arguments[0], command.Arguments[1]),
                ("AssignApprentice", 1) => fresh.AssignApprentice(command.Arguments[0]),
                ("SealDoors", 0) => fresh.SealDoors(),
                ("ResolveWinter", 0) => fresh.ResolveWinter(),
                ("AnswerItem", 2) => fresh.AnswerItem(command.Arguments[0], command.Arguments[1]),
                ("TableProposal", 2) => fresh.TableProposal(command.Arguments[0], command.Arguments[1]),
                ("MakePromise", 3) => fresh.MakePromise(command.Arguments[0], command.Arguments[1], command.Arguments[2]),
                ("CallVote", 2) => fresh.CallVote(command.Arguments[0], command.Arguments[1]),
                ("CloseReckoning", 0) => fresh.CloseReckoning(),
                _ => null,
            };
            if (result is null) return Refuse(text, "unreadable-record");
            if (!result.Accepted)
            {
                return Refuse(text, "record-command-rejected", ("number", Digits.Of(at + 1)), ("command", command.Name));
            }
        }

        IReadOnlyList<PhaseChecksum> replayed = fresh.state!.Checksums;
        var phases = new List<ReplayPhase>();
        ReplayPhase? firstDifference = null;
        for (int at = 0; at < Math.Max(record.Checksums.Count, replayed.Count); at++)
        {
            PhaseChecksum? theirs = at < record.Checksums.Count ? record.Checksums[at] : null;
            PhaseChecksum? ours = at < replayed.Count ? replayed[at] : null;
            bool matches = theirs is not null && ours is not null && theirs == ours;
            string id = (theirs ?? ours)!.Phase;
            string name = text.Has("phase." + id) ? Templates.Sentence(text.Fill("phase." + id)) : id;
            var phase = new ReplayPhase((theirs ?? ours)!.Year, id, name, theirs?.Checksum ?? "", ours?.Checksum ?? "", matches);
            phases.Add(phase);
            if (!matches) firstDifference ??= phase;
        }
        string line = firstDifference is ReplayPhase differs
            ? text.Line("replay.differs", ("phase", differs.PhaseName), ("year", Digits.Of(differs.Year)))
            : text.Line(phases.Count == 0 ? "replay.nothing" : "replay.matches");
        return new ReplayResult(true, "", firstDifference is null, line, phases);
    }

    // ----------------------------------------------------------------- helpers

    /// <summary>The state in the fixed form the checksum is taken over. For the tests.</summary>
    internal string CanonicalText() => state?.CanonicalText() ?? "";

    /// <summary>How many draws the <c>winter</c> stream has given. For the tests.</summary>
    internal int WinterDraws => state?.WinterDraws ?? 0;

    private string PhaseName(Phase phase) => Templates.Sentence(text.Fill("phase." + Names.Of(phase)));

    private string LevelName(Heat? level) => Describe.LevelName(text, level);

    /// <summary>Null when the run is in the phase the command needs, and the rejection when it is not.</summary>
    private CommandResult? WrongPhase(Phase needed)
    {
        if (state is null) return Reject("no-run");
        if (state.Phase == needed) return null;
        return Reject("wrong-phase", ("needed", text.Fill("phase." + Names.Of(needed))), ("current", text.Fill("phase." + Names.Of(state.Phase))));
    }

    private CommandResult Reject(string reason, params (string Name, string Value)[] values) =>
        new(false, reason, text.Line("reject." + reason, values));

    private WhyReadout NoWhy(string? resident, string reason, params (string Name, string Value)[] values) =>
        new(false, resident ?? "", false, 0, 0, 0, text.Line("reject." + reason, values), Array.Empty<ContributionReadout>());

    private static ReplayResult Refuse(Templates text, string reason, params (string Name, string Value)[] values) =>
        new(false, reason, false, text.Line("reject." + reason, values), Array.Empty<ReplayPhase>());

    /// <summary>Records an accepted command. Rejected commands never reach here, so they are never recorded.</summary>
    private CommandResult Accept(string name, params string[] arguments)
    {
        state!.Log.Add(new LoggedCommand(name, arguments));
        return CommandResult.Ok;
    }

    /// <summary>Closes a phase: records the command, moves on and takes the checksum of everything that can matter later.</summary>
    private CommandResult Finish(Phase finished, Phase next, string command)
    {
        State run = state!;
        run.Phase = next;
        run.Checksums.Add(new PhaseChecksum(run.Year, Names.Of(finished), Fnv1a64.Hex(run.CanonicalText())));
        return Accept(command);
    }
}
