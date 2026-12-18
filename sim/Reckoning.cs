namespace InheritTheWinter.Sim;

/// <summary>
/// The Reckoning's rules (docs/CONTRACT.md, "Agenda item", "Agenda slot", "Answers" and "Promise"): which demands the winter's harms give
/// rise to, who speaks for each and who stands behind it, which of them get a slot, and what the Keeper's three
/// answers do. Everything here works in facts. No sentence is built in this file.
/// </summary>
internal static class Reckoning
{
    /// <summary>Grievances cite harms. Ambitions have their own event and no victim.</summary>
    public const string Grievance = "grievance";
    public const string Ambition = "ambition";

    // What a demand asks for.
    public const string HeatDemand = "heat";
    public const string ApprenticeDemand = "apprentice-place";

    // What a grievance is about: a choice that could have gone otherwise, or who bore a cold that had to fall somewhere.
    public const string TheChoice = "the-choice";
    public const string WhoBoreIt = "who-bore-it";

    /// <summary>The ground of a demand that answers a family story: a harm from an earlier winter that was never made right.</summary>
    public const string FamilyStory = "family-story";

    // The two grounds on which a resident stands behind another's demand.
    public const string ByHousehold = "household";
    public const string BySharedSealing = "shared-sealing";

    // Why an item has its slot, or has none.
    public const string MostSevere = "most-severe-unresolved";
    public const string ByBacking = "backing";
    public const string NoSlotLeft = "no-slot-left";

    // The Keeper's three answers.
    public const string Grant = "grant";
    public const string Promise = "promise";
    public const string Refuse = "refuse";
    public static readonly IReadOnlyList<string> Answers = new[] { Grant, Promise, Refuse };

    public const string Open = "open", Kept = "kept", Broken = "broken";
    public const string Office = "office";

    // How a promise came to be made: by answering an item, or by pledging a hearing. Leadership has two more.
    public const string ByAnswer = "answer";
    public const string ByHearing = "hearing";

    /// <summary>What stands in the way of a grant of heat: too little heat, or too few warm places.</summary>
    public const string WarmPlaces = "warm-places";

    /// <summary>A demand while the agenda is being built, before it has a speaker, an ID or a slot.</summary>
    private sealed class Draft
    {
        public Draft(string demand, string household, Heat? level)
        {
            Demand = demand;
            Household = household;
            Level = level;
        }

        public string Demand { get; }
        public string Household { get; }
        public Heat? Level { get; }
        public List<HarmFact> Harms { get; } = new();
    }

    /// <summary>
    /// Builds the agenda from the winter's harms. A harm the Keeper could have prevented, or could only have moved
    /// to another household, gives rise to one demand: the remedy for the decision that added most to it. Harms
    /// that ask for the same remedy share one demand, so no agenda holds the same demand twice. Every demand is
    /// listed, and at most <see cref="Rules.AgendaSlots"/> of them get a slot.
    /// </summary>
    public static void BuildAgenda(State state, IReadOnlyList<HarmFact> harms)
    {
        var drafts = new List<Draft>();
        foreach (HarmFact harm in harms)
        {
            if (harm.Avoidability is not (Winter.Avoidable or Winter.Shifted)) continue;
            if (Remedy(state, harm) is not { } remedy) continue;
            Draft? draft = drafts.Find(one => one.Demand == remedy.Demand && one.Household == remedy.Household);
            if (draft is null)
            {
                draft = new Draft(remedy.Demand, remedy.Household, remedy.Level);
                drafts.Add(draft);
            }
            draft.Harms.Add(harm);
        }

        // Each demand gets its speaker and its ID in the order the demands arose, so the IDs are stable.
        var items = new List<(AgendaItemFact Item, Draft Draft)>();
        foreach (Draft draft in drafts)
        {
            // The longest harm leads. OrderBy keeps equal harms in the order they were recorded.
            List<HarmFact> bySeverity = draft.Harms.OrderByDescending(harm => harm.Days).ToList();
            string speaker = "";
            foreach (HarmFact harm in bySeverity)
            {
                speaker = SpeakerFor(state, harm);
                if (speaker != "") break;
            }
            // A demand nobody is old enough to bring is not brought.
            if (speaker == "") continue;

            string ground = draft.Harms.Exists(harm => harm.Avoidability == Winter.Avoidable) ? TheChoice : WhoBoreIt;
            items.Add((new AgendaItemFact(
                "a" + Digits.Of(state.NextItem++), state.Year, Grievance, draft.Demand, draft.Household, draft.Level, state.Year + 1, ground,
                speaker, Array.Empty<BackerFact>(), draft.Harms.Select(harm => harm.Event).ToList(), bySeverity[0].Event, bySeverity[0].Days,
                0, NoSlotLeft, 0, "", ""), draft));
        }

        // Family stories follow this winter's grievances, in the order of the events behind them.
        foreach (PastHarmData past in state.Scenario.PastHarms)
        {
            if (Storyteller(state, past) is not ResidentState teller) continue;
            Heat wanted = Rules.LevelAbove(past.Level);
            // A household with a heat grievance already has its hearing, and the story is heard with it: a grant
            // makes both right. No agenda holds the same demand twice.
            int heard = items.FindIndex(other => other.Item.Demand == HeatDemand && other.Item.Household == teller.Household);
            if (heard >= 0)
            {
                AgendaItemFact first = items[heard].Item;
                items[heard] = (first with { Events = first.Events.Append(past.Event).ToList() }, items[heard].Draft);
                continue;
            }
            // A remedy nobody could give is passed over, as for any harm. The bringing of the story is an event of
            // this year, so what the Keeper answers is dated to this Reckoning and not to the old winter.
            if (HeatProblem(state, new[] { (teller.Household, wanted) }) is not null) continue;
            MemoryFact story = Story(state, teller, past)!;
            items.Add((new AgendaItemFact(
                "a" + Digits.Of(state.NextItem++), state.Year, Grievance, HeatDemand, teller.Household, wanted, state.Year + 1, FamilyStory,
                teller.Id, Array.Empty<BackerFact>(), new[] { past.Event }, "e" + Digits.Of(state.NextEvent++),
                Rules.HarmDays(past.Risk, past.Draw) * story.Strength / Rules.FullStrength,
                0, NoSlotLeft, 0, "", ""), new Draft(HeatDemand, teller.Household, wanted)));
        }

        // A household with a heat grievance already has its hearing. Asking twice could charge loyalty twice.
        // New requests follow grievances, in resident ID order, and carry their own events for the Chronicle.
        foreach (ResidentState speaker in state.Residents)
        {
            if (speaker.Ambition is not { Strength: Rules.Strong } || !CanSpeak(state, speaker)) continue;
            string home = speaker.Household;
            if (items.Exists(other => other.Item.Demand == HeatDemand && other.Item.Household == home)) continue;
            if (HeatProblem(state, new[] { (home, Heat.Warm) }) is not null) continue;
            var draft = new Draft(HeatDemand, home, Heat.Warm);
            items.Add((new AgendaItemFact(
                "a" + Digits.Of(state.NextItem++), state.Year, Ambition, HeatDemand, home, Heat.Warm, state.Year + 1, Rules.Place,
                speaker.Id, Array.Empty<BackerFact>(), Array.Empty<string>(), "e" + Digits.Of(state.NextEvent++), 0,
                0, NoSlotLeft, 0, "", ""), draft));
        }

        var brought = items.Select(pair => pair.Draft).ToList();
        for (int at = 0; at < items.Count; at++)
        {
            (AgendaItemFact item, Draft draft) = items[at];
            items[at] = (item with { Backers = Backers(state, item, draft, brought) }, draft);
        }

        // The first slot is kept for the most severe grievance, whatever its backing. Of equals, the lower ID.
        int reserved = -1;
        for (int at = 0; at < items.Count; at++)
        {
            if (items[at].Item.Kind != Grievance) continue;
            if (reserved < 0 || items[at].Item.Severity > items[reserved].Item.Severity) reserved = at;
        }
        // The rest go by backing, then by severity, then by ID. OrderBy keeps equals in ID order.
        List<int> ranked = Enumerable.Range(0, items.Count).Where(at => at != reserved)
            .OrderByDescending(at => items[at].Item.Backers.Count)
            .ThenByDescending(at => items[at].Item.Severity).ToList();

        for (int at = 0; at < items.Count; at++)
        {
            AgendaItemFact item = items[at].Item;
            if (at == reserved)
            {
                state.Agenda.Add(item with { Slot = 1, SlotReason = MostSevere });
                continue;
            }
            int rank = ranked.IndexOf(at) + 1;
            int slot = reserved < 0 ? rank : rank + 1;
            bool seated = slot <= Rules.AgendaSlots;
            state.Agenda.Add(item with { Slot = seated ? slot : 0, SlotReason = seated ? ByBacking : NoSlotLeft, Rank = rank });
        }
    }

    /// <summary>
    /// The family story of a past harm that one resident carries, when it still asks for an answer: it was told at
    /// second hand, it is not made right, and it costs the Keeper loyalty now. Null when there is none.
    /// </summary>
    public static MemoryFact? Story(State state, ResidentState holder, PastHarmData past) =>
        state.Memories.Find(memory => memory.Holder == holder.Id && memory.Event == past.Event && memory.Secondhand && !memory.MadeRight
            && Bonds.CountsToward(state, memory) && Rules.MemoryLoyalty(memory.Weight, memory.Strength, false) != 0);

    /// <summary>
    /// Who brings the family story of a past harm to this Reckoning: the first resident in ID order who carries it,
    /// still unanswered, and is old enough to speak. A story is brought once. Null when no Reckoning of this run has
    /// yet to hear it, or nobody can bring it.
    /// </summary>
    private static ResidentState? Storyteller(State state, PastHarmData past)
    {
        if (state.Agenda.Exists(item => item.Events.Contains(past.Event))) return null;
        foreach (ResidentState resident in state.Residents)
        {
            if (CanSpeak(state, resident) && Story(state, resident, past) is not null) return resident;
        }
        return null;
    }

    /// <summary>
    /// The remedy a harm asks for: the answer to the decision that added the most risk to it. Insufficient heat
    /// asks for the level above the one the household was given, and a Furnace fault after a warning asks for the
    /// apprentice place to be filled. Of equal decisions heat comes first. A remedy nobody could give is passed
    /// over, so no demand is impossible to meet. Null when the harm asks for nothing.
    /// </summary>
    private static (string Demand, string Household, Heat? Level)? Remedy(State state, HarmFact harm)
    {
        (string Demand, string Household, Heat? Level)? best = null;
        int bestPoints = 0;
        foreach (LinkFact link in harm.Links)
        {
            bool heat = link.Kind == Winter.HeatLevelLink;
            string cause = heat ? Winter.InsufficientHeat : Winter.FurnaceFault;
            int points = harm.Causes.FirstOrDefault(one => one.Kind == cause)?.Points ?? 0;
            (string Demand, string Household, Heat? Level) remedy;
            if (heat)
            {
                if (!Names.TryLevel(link.Level, out Heat given)) continue;
                Heat wanted = Rules.LevelAbove(given);
                if (HeatProblem(state, new[] { (link.Household, wanted) }) is not null) continue;
                remedy = (HeatDemand, link.Household, wanted);
            }
            else
            {
                if (!state.AnyoneCanBeApprentice()) continue;
                remedy = (ApprenticeDemand, "", null);
            }
            if (best is null || points > bestPoints)
            {
                best = remedy;
                bestPoints = points;
            }
        }
        return best;
    }

    /// <summary>Whether a resident can bring a demand or stand behind one. The Keeper answers demands and brings none.</summary>
    public static bool CanSpeak(State state, ResidentState resident) =>
        resident.Id != state.Keeper && resident.Age >= Rules.SpeakingAge;

    /// <summary>
    /// Who speaks about a harm: the resident it befell, or for one too young, and for the Keeper, the eldest of
    /// their household who can speak. Of equal ages, the lower ID. Empty when nobody can.
    /// </summary>
    private static string SpeakerFor(State state, HarmFact harm)
    {
        ResidentState victim = state.Resident(harm.Resident)!;
        if (CanSpeak(state, victim)) return victim.Id;
        ResidentState? eldest = null;
        foreach (string id in state.HomeOf(victim).Members)
        {
            ResidentState member = state.Resident(id)!;
            if (CanSpeak(state, member) && (eldest is null || member.Age > eldest.Age)) eldest = member;
        }
        return eldest?.Id ?? "";
    }

    /// <summary>
    /// Everyone who stands behind a demand beside its speaker, in ID order, each counted once. A member of the
    /// speaker's household does. So does a resident of another household that the same Sealing harmed, unless the
    /// demand comes at their own household's expense: unless their household asks for heat of its own that could
    /// not be given together with this.
    /// </summary>
    private static List<BackerFact> Backers(State state, AgendaItemFact item, Draft draft, List<Draft> drafts)
    {
        var backers = new List<BackerFact>();
        string speakersHome = state.Resident(item.Speaker)!.Household;
        foreach (ResidentState resident in state.Residents)
        {
            if (resident.Id == item.Speaker || !CanSpeak(state, resident)) continue;
            if (resident.Household == speakersHome)
            {
                backers.Add(new BackerFact(resident.Id, ByHousehold, ""));
                continue;
            }
            // A memory of harm explains shared grievances only. A wish has no shared harm, and a family story is
            // older than this Sealing.
            if (item.Kind == Ambition || item.Ground == FamilyStory) continue;
            MemoryFact? shared = state.Memories.Find(memory =>
                memory.Holder == resident.Id && memory.Year == state.Year && memory.About == state.Keeper);
            if (shared is null) continue;
            bool atTheirExpense = draft.Demand == HeatDemand && drafts.Exists(own =>
                own != draft && own.Demand == HeatDemand && own.Household == resident.Household
                && HeatProblem(state, new[] { (draft.Household, draft.Level!.Value), (own.Household, own.Level!.Value) }) is not null);
            if (!atTheirExpense) backers.Add(new BackerFact(resident.Id, BySharedSealing, shared.Event));
        }
        return backers;
    }

    /// <summary>
    /// Whether next winter's heat could give these households at least these levels, with every other household
    /// left cold. Null when it could, and otherwise what runs out, how much would be needed and how much there is.
    /// Step 0's second year has the first year's heat.
    /// </summary>
    public static (string Kind, int Need, int Have)? HeatProblem(State state, IReadOnlyList<(string Household, Heat Level)> wanted)
    {
        ScenarioData scenario = state.Scenario;
        int cost = 0, warm = 0;
        foreach (HouseholdState home in state.Households)
        {
            Heat level = Heat.Cold;
            foreach ((string household, Heat asked) in wanted)
            {
                if (household == home.Id && asked > level) level = asked;
            }
            cost += scenario.Cost(level);
            if (level == Heat.Warm) warm++;
        }
        if (warm > scenario.WarmPlaces) return (WarmPlaces, warm, scenario.WarmPlaces);
        if (cost > scenario.HeatBudget) return (HeatDemand, cost, scenario.HeatBudget);
        return null;
    }

    /// <summary>
    /// What stands in the way of granting an item, or null when it can be granted. A grant is a commitment the
    /// next Sealing is held to, so it must fit next winter's heat together with everything already granted.
    /// </summary>
    public static (string Kind, int Need, int Have)? GrantProblem(State state, AgendaItemFact item) =>
        HeatConflict(state, item, includePromises: false);

    // A promise can lose credibility, but it never reserves fuel or bars a later grant.
    public static (string Kind, int Need, int Have)? HeatConflict(State state, AgendaItemFact item, bool includePromises)
    {
        if (item.Demand != HeatDemand) return null;
        if (includePromises) return Overcommitted(state, item.DueYear, (item.Household, item.Level!.Value), votedIn: item.Year);
        var wanted = new List<(string Household, Heat Level)> { (item.Household, item.Level!.Value) };
        foreach (AgendaItemFact other in state.Agenda)
        {
            if (other.Id == item.Id || other.DueYear != item.DueYear || other.Demand != HeatDemand) continue;
            if (other.Answer == Grant) wanted.Add((other.Household, other.Level!.Value));
        }
        return HeatProblem(state, wanted);
    }

    /// <summary>
    /// Every level of heat the office owes a winter, however it came to owe it: each grant this Hall has given for
    /// that winter, and each open promise of heat that falls due in it, whether it answered an item, matched a
    /// challenger's offer, came with a mandate or stood in the ledger before. One list, so that a grant, a promise
    /// and a match are all held to the same Furnace.
    /// <para>With <paramref name="votedIn"/>, the list is what the votes of that year's Reckoning weighed. A mandate
    /// is written as that Reckoning closes, after its votes are counted, so it is left out: a vote already held
    /// is never explained by a promise it could not have seen.</para>
    /// </summary>
    public static List<(string Household, Heat Level)> HeatOwed(State state, int year, int? votedIn = null)
    {
        var owed = new List<(string Household, Heat Level)>();
        foreach (AgendaItemFact item in state.Agenda)
        {
            if (item.DueYear == year && item.Demand == HeatDemand && item.Answer == Grant) owed.Add((item.Household, item.Level!.Value));
        }
        foreach (PromiseFact promise in state.Promises)
        {
            if (promise.YearDue != year || promise.Kind != HeatDemand || promise.State != Open) continue;
            if (promise.Origin == Leadership.ByMandate && promise.YearMade == votedIn) continue;
            owed.Add((promise.Household, promise.Level!.Value));
        }
        return owed;
    }

    /// <summary>
    /// What runs out when everything owed for a winter is given together, with <paramref name="more"/> beside it
    /// when something further is being weighed. Null when it can all be given. A word that is part of more than
    /// the Furnace can give earns nothing in a vote, because nobody can tell which word will be the one broken.
    /// </summary>
    public static (string Kind, int Need, int Have)? Overcommitted(
        State state, int year, (string Household, Heat Level)? more = null, int? votedIn = null)
    {
        List<(string Household, Heat Level)> owed = HeatOwed(state, year, votedIn);
        if (more is (string, Heat) further) owed.Add(further);
        return HeatProblem(state, owed);
    }

    /// <summary>
    /// Records the Keeper's answer to an item. A promise goes into the ledger at once. What the answer does to
    /// anyone's loyalty waits for <see cref="Close"/>.
    /// </summary>
    public static void Answer(State state, AgendaItemFact item, string answer)
    {
        string promise = "";
        if (answer == Promise)
        {
            promise = "p" + Digits.Of(state.NextPromise++);
            // A promise given from the chair about an allocation binds the office, so it would outlast this Keeper.
            state.Promises.Add(new PromiseFact(
                promise, state.Keeper, Office, Beneficiaries(state, item), item.Demand, item.Household, item.Level,
                state.Year, item.DueYear, Witnesses(state), Open, 0, item.Id, ByAnswer, state.Keeper, ""));
        }
        state.Agenda[state.Agenda.FindIndex(one => one.Id == item.Id)] = item with { Answer = answer, Promise = promise };
    }

    /// <summary>
    /// Whom a promise is made to, in ID order: for heat, the household it names, and for the apprentice place,
    /// everyone who asked for it. The Keeper is never a beneficiary of the Keeper's own promise.
    /// </summary>
    private static List<string> Beneficiaries(State state, AgendaItemFact item)
    {
        var named = new List<string>();
        foreach (ResidentState resident in state.Residents)
        {
            if (resident.Id == state.Keeper) continue;
            bool included = item.Demand == HeatDemand
                ? resident.Household == item.Household
                : resident.Id == item.Speaker || item.Backers.Any(backer => backer.Resident == resident.Id);
            if (included) named.Add(resident.Id);
        }
        return named;
    }

    /// <summary>Who sees a promise made from the chair: every resident old enough to speak, the Keeper aside.</summary>
    public static List<string> Witnesses(State state) =>
        state.Residents.Where(resident => CanSpeak(state, resident)).Select(resident => resident.Id).ToList();

    /// <summary>The members of a household a promise of heat is made to, in ID order, its maker aside.</summary>
    public static List<string> HouseholdOf(State state, string household, string maker) =>
        state.Residents.Where(resident => resident.Household == household && resident.Id != maker).Select(resident => resident.Id).ToList();

    /// <summary>This year's items that hold a slot, in slot order.</summary>
    public static List<AgendaItemFact> Seated(State state) =>
        state.Agenda.Where(item => item.Year == state.Year && item.Slot > 0).OrderBy(item => item.Slot).ToList();

    /// <summary>
    /// Applies what the Reckoning changes, item by item in slot order. A granted demand is met: every memory of the
    /// harms behind it is marked made right, and its speaker and backers gain a little. A refused demand costs the
    /// Keeper with its speaker and backers. A promise changes nothing now: it is judged when it comes due.
    /// </summary>
    public static void Close(State state)
    {
        foreach (AgendaItemFact item in Seated(state))
        {
            if (item.Answer == Grant) Bonds.MakeRight(state, item.Events);
            if (item.Answer is not (Grant or Refuse)) continue;
            string kind = item.Answer == Grant ? Bonds.DemandGranted : Bonds.DemandRefused;
            int amount = item.Answer == Grant ? Rules.GrantedPoints : -Rules.RefusedPoints;
            foreach (ResidentState resident in state.Residents)
            {
                if (resident.Id != item.Speaker && !item.Backers.Any(backer => backer.Resident == resident.Id)) continue;
                Bonds.Change(state, resident.Id, kind, kind, item.LeadEvent, amount, "", null, "", null, item.Id, "");
            }
        }
    }
}
