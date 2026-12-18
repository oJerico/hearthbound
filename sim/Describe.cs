namespace InheritTheWinter.Sim;

/// <summary>
/// Turns recorded facts into what a client is shown: the same facts, with their finished lines built from the
/// templates (docs/CONTRACT.md, ground rule 7). Only readouts call this, and a readout changes nothing. A rule never
/// does, so no command depends on the wording.
/// </summary>
internal static class Describe
{
    public static string HouseholdName(Templates text, HouseholdState household) =>
        text.Fill("household.name", ("name", household.Name));

    public static string LevelName(Templates text, Heat? level) =>
        text.Fill("level." + (level is Heat set ? Names.Of(set) : "none"));

    public static ForecastReadout Forecast(State state, Templates text, ForecastFact forecast, bool stored)
    {
        var households = new List<HouseholdForecast>();
        foreach (HouseholdForecastFact one in forecast.Households)
        {
            if (one.Level is not Heat level)
            {
                households.Add(new HouseholdForecast(
                    one.Household, "", "not-set", 0, text.Line("forecast.household.not-set"),
                    Array.Empty<ResidentRisk>(), Array.Empty<WarningReadout>()));
                continue;
            }

            int atRisk = 0;
            int highestRisk = 0;
            string highestName = "";
            var members = new List<ResidentRisk>();
            foreach (RiskFact member in one.Members)
            {
                members.Add(new ResidentRisk(member.Resident, member.Risk, Causes(text, member.Causes)));
                if (member.Risk > 0) atRisk++;
                // Members are in ID order, so of two equal risks the lower ID is named.
                if (member.Risk > highestRisk)
                {
                    highestRisk = member.Risk;
                    highestName = state.Resident(member.Resident)!.Name;
                }
            }

            string outcome = highestRisk == 0 ? "safe" : highestRisk >= Rules.DangerRisk ? "in-danger" : "at-risk";
            string line = highestRisk == 0
                ? text.Line("forecast.household.safe")
                : text.Line("forecast.household." + outcome,
                    ("count", Digits.Of(atRisk)), ("members", Digits.Of(one.Members.Count)),
                    ("name", highestName), ("risk", Digits.Of(highestRisk)));
            households.Add(new HouseholdForecast(
                one.Household, Names.Of(level), outcome, highestRisk, line, members, Warnings(state, text, one.Warnings)));
        }

        string shortageLine = forecast.ShortageUnavoidable
            ? text.Line("forecast.shortage.unavoidable",
                ("households", Digits.Of(forecast.Households.Count)), ("need", Digits.Of(forecast.Need)), ("budget", Digits.Of(forecast.Budget)))
            : text.Line("forecast.shortage.none");
        var promises = new List<PromiseForecast>();
        foreach (Promises.Outlook one in forecast.Promises)
        {
            PromiseFact promise = state.Promises.Find(other => other.Id == one.Promise)!;
            string household = HouseholdName(text, state.Household(promise.Household)!);
            string line = one.Given is Heat given
                ? text.Line("forecast.promise." + one.Outcome, ("household", household), ("level", text.Fill("level." + Names.Of(given))))
                : text.Line("forecast.promise.undecided", ("household", household));
            string stake = text.Line(promise.Origin == Sim.Leadership.ByMandate ? "forecast.promise.stake.mandate" : "forecast.promise.stake",
                ("kept", Digits.Of(Rules.PromiseKeptPoints)), ("broken", Digits.Of(Sim.Promises.BrokenPoints(promise, true))),
                ("witness", Digits.Of(Sim.Promises.BrokenPoints(promise, false))));
            promises.Add(new PromiseForecast(promise.Id, promise.Origin, promise.Household, Names.Of(promise.Level), Names.Of(one.Given), one.Outcome,
                Promise(state, text, promise).Line, line, stake,
                one.Effects.Select(effect => new PromiseEffect(effect.Resident, effect.Amount)).ToList()));
        }
        int Settled(string outcome) => forecast.Promises.Count(one => one.Outcome == outcome);
        string promisesLine = promises.Count == 0 ? ""
            : Settled(Sim.Promises.Undecided) > 0 ? text.Line("forecast.promises.pending", ("due", Digits.Of(promises.Count)))
            : text.Line("forecast.promises.summary", ("due", Digits.Of(promises.Count)),
                ("kept", Digits.Of(Settled(Reckoning.Kept))), ("broken", Digits.Of(Settled(Reckoning.Broken))));
        // Each card names what its own promise would do. Said once, so that two cards are not read as two losses.
        if (promises.Count > 1) promisesLine += " " + text.Fill("forecast.promises.once");
        return new ForecastReadout(
            stored, forecast.Complete, forecast.ShortageUnavoidable, shortageLine, households, Warnings(state, text, forecast.Warnings),
            ComplianceLine(text, forecast), forecast.Compliance.Select(one => Complies(state, text, one)).ToList())
            { PromisesLine = promisesLine, Promises = promises };
    }

    private static string ComplianceLine(Templates text, ForecastFact forecast)
    {
        if (!forecast.Complete) return text.Line("compliance.pending");
        int Count(string answer) => forecast.Compliance.Count(one => one.Answer == answer);
        return text.Line("compliance.summary", ("asked", Digits.Of(forecast.Compliance.Count)), ("gladly", Digits.Of(Count(Compliance.Gladly))),
            ("grudgingly", Digits.Of(Count(Compliance.Grudgingly))), ("refusing", Digits.Of(Count(Compliance.Refuses))));
    }

    private static ComplianceReadout Complies(State state, Templates text, ComplianceFact fact)
    {
        string name = state.Resident(fact.Resident)!.Name;
        string household = HouseholdName(text, state.Household(fact.Household)!);
        string level = text.Fill("level." + Names.Of(fact.Level));
        string order = text.Fill("order." + fact.Order);

        string reasonLine = fact.Reason switch
        {
            Compliance.Loyal => text.Line("compliance.reason.loyal", ("name", name), ("outlook", Digits.Of(fact.Outlook))),
            Compliance.Standing => text.Line("compliance.reason.standing", ("name", name), ("loyalty", Digits.Of(fact.Loyalty)), ("outlook", Digits.Of(fact.Outlook))),
            Sim.Promises.BrokenSource => text.Line("compliance.reason.promise-broken", ("promised", HouseholdName(text, state.Household(fact.Other)!)),
                ("wanted", text.Fill("level.asked." + Names.Of(fact.OtherLevel))), ("outlook", Digits.Of(fact.Outlook))),
            Bonds.Expectation => text.Line("compliance.reason.expectation", ("household", household), ("level", level),
                ("expected", text.Fill("level.expected." + Names.Of(fact.OtherLevel))), ("outlook", Digits.Of(fact.Outlook))),
            _ => text.Line("compliance.reason." + fact.Reason, ("household", household), ("level", level),
                ("other", HouseholdName(text, state.Household(fact.Other)!)), ("otherLevel", text.Fill("level." + Names.Of(fact.OtherLevel))),
                ("outlook", Digits.Of(fact.Outlook))),
        };

        string demandLine = fact.Answer == Compliance.Gladly ? ""
            : fact.Wanted is Heat wanted
                ? text.Line("compliance.demand.heat", ("wanted", text.Fill("level.asked." + Names.Of(wanted))), ("household", household))
                : text.Line("compliance.demand.none", ("household", household));
        string line = text.Line("compliance." + fact.Answer, ("name", name), ("order", order));
        return new ComplianceReadout(
            fact.Resident, fact.Order, Templates.Sentence(order), fact.Order == Compliance.ApprenticePlace,
            fact.Answer, text.Fill("compliance.name." + fact.Answer), fact.Loyalty, fact.Outlook, fact.Reason, reasonLine,
            fact.Wanted is null ? "" : Reckoning.HeatDemand, fact.Wanted is null ? "" : fact.Household, Names.Of(fact.Wanted), demandLine, line);
    }

    public static HarmReadout Harm(State state, Templates text, HarmFact harm)
    {
        var links = new List<DecisionLink>();
        foreach (LinkFact link in harm.Links)
        {
            // The place stood empty either because nobody was given it or because the resident given it refused.
            string refuser = harm.Warnings.FirstOrDefault(warning => warning.Kind == Winter.NoApprentice)?.Refuser ?? "";
            string line = link.Kind == Winter.HeatLevelLink
                ? text.Line("link." + link.Kind,
                    ("household", HouseholdName(text, state.Household(link.Household)!)), ("level", text.Fill("level." + link.Level)))
                : refuser == "" ? text.Line("link." + link.Kind)
                : text.Line("link." + link.Kind + ".refused", ("name", state.Resident(refuser)!.Name));
            links.Add(new DecisionLink(link.Kind, link.Household, link.Level, line));
        }
        return new HarmReadout(
            harm.Event, harm.Resident, harm.Kind, text.Fill("harm.kind." + harm.Kind), harm.Days,
            text.Line("harm.line." + harm.Kind, ("name", state.Resident(harm.Resident)!.Name), ("days", Digits.Of(harm.Days))),
            harm.Risk, harm.Draw, text.Line("harm.risk", ("risk", Digits.Of(harm.Risk)), ("draw", Digits.Of(harm.Draw))),
            Causes(text, harm.Causes), links, harm.Avoidability, text.Line("avoidability." + harm.Avoidability),
            Warnings(state, text, harm.Warnings));
    }

    public static WhyReadout Why(State state, Templates text, ResidentState resident)
    {
        if (!Bonds.HasLoyalty(state, resident))
        {
            return new WhyReadout(true, resident.Id, false, 0, 0, 0, text.Line("why.keeper", ("name", resident.Name)), Array.Empty<ContributionReadout>());
        }

        int standing = Bonds.Standing(state, resident)!.Value;
        int total = 0;
        var contributions = new List<ContributionReadout>();
        foreach (Bonds.Share share in Bonds.Shares(state, resident))
        {
            total += share.Amount;
            contributions.Add(new ContributionReadout(
                share.Source, text.Fill("source." + share.Source), share.Kind, share.Event, share.Year,
                share.Memory?.Id ?? "", share.Amount, ShareLine(state, text, resident, share)));
        }

        // Where the resident stood when the Keeper's time in this run began: the standing, with every older memory
        // they already carried counted as it stood then, not yet made right.
        bool first = Bonds.UnderFirstKeeper(state);
        int opening = first ? state.Scenario.Year : state.KeeperSince;
        int before = standing;
        foreach (MemoryFact memory in state.Memories)
        {
            if (memory.Holder == resident.Id && memory.Year < opening && Bonds.CountsToward(state, memory))
                before += Rules.MemoryLoyalty(memory.Weight, memory.Strength, false);
        }
        before = Math.Clamp(before, Rules.LeastLoyalty, Rules.MostLoyalty);
        int moved = total - before;
        string line = !first && moved == 0
            ? text.Line("why.summary.new", ("name", resident.Name), ("keeper", state.Resident(state.Keeper)!.Name), ("total", Digits.Of(total)))
            : text.Line(moved < 0 ? "why.summary.down" : moved > 0 ? "why.summary.up" : "why.summary.level",
                ("name", resident.Name), ("total", Digits.Of(total)), ("change", Digits.Of(Math.Abs(moved))),
                ("before", Digits.Of(before)), ("year", Digits.Of(opening)));
        // What the older memories still cost is said beside the total, so a grudge from before the run is never unexplained.
        int carried = 0;
        foreach (Bonds.Share share in Bonds.Shares(state, resident))
        {
            if (share.Memory is MemoryFact old && old.Year < opening) carried += share.Amount;
        }
        if (carried != 0) line += " " + text.Line("why.summary.carried", ("name", resident.Name), ("year", Digits.Of(opening)), ("cost", Digits.Of(Math.Abs(carried))));
        return new WhyReadout(true, resident.Id, true, standing, total, moved, line, contributions);
    }

    public static List<MemoryReadout> Memories(State state, Templates text, ResidentState resident)
    {
        var shown = new List<MemoryReadout>();
        foreach (MemoryFact memory in state.Memories)
        {
            if (memory.Holder != resident.Id) continue;
            shown.Add(new MemoryReadout(
                memory.Id, memory.Holder, memory.Year, memory.Event, memory.Type, memory.Victim, memory.About,
                memory.Strength, memory.Secondhand, memory.MadeRight,
                Bonds.CountsToward(state, memory) ? Rules.MemoryLoyalty(memory.Weight, memory.Strength, memory.MadeRight) : 0, Memory(state, text, memory))
            { Landing = memory.Landing });
        }
        return shown;
    }

    public static AmbitionReadout? Ambition(State state, Templates text, ResidentState speaker)
    {
        if (speaker.Ambition is not PlaceAmbition wish) return null;
        ResidentState person = state.Resident(wish.For)!;
        string key = "ambition.place." + (speaker.Id == person.Id ? "self." : "other.") + wish.Strength;
        return new AmbitionReadout(Rules.Place, wish.For, wish.Strength, text.Line(key,
            ("speaker", speaker.Name), ("name", person.Name), ("age", Digits.Of(person.Age))));
    }

    public static AgendaReadout Agenda(State state, Templates text)
    {
        if (!state.WinterResolved)
        {
            return new AgendaReadout(false, state.Year, Rules.AgendaSlots, false, 0, text.Line("agenda.pending"),
                Array.Empty<AgendaItemReadout>(), Array.Empty<AgendaItemReadout>());
        }
        List<AgendaItemFact> seated = Reckoning.Seated(state);
        var withoutSlot = state.Agenda.Where(item => item.Year == state.Year && item.Slot == 0).ToList();
        int unanswered = seated.Count(item => item.Answer == "");
        bool closed = state.Phase != Phase.Reckoning;
        string line = closed ? text.Line("agenda.closed", ("year", Digits.Of(state.Year)))
            : seated.Count == 0 && state.Motion != null ? text.Line("agenda.motion")
            : seated.Count == 0 ? text.Line("agenda.empty")
            : text.Line("agenda.summary", ("items", Digits.Of(seated.Count)), ("waiting", Digits.Of(unanswered)));
        var notices = new List<string>();
        if (state.Apprentice != "")
            notices.Add(text.Line("meeting.thanks", ("engineer", state.Resident(state.FurnaceEngineer)!.Name),
                ("apprentice", state.Resident(state.Apprentice)!.Name)));
        if (state.Harms.Count == 0 && state.Households.All(h => h.Fixed is Heat.Warm or Heat.Adequate))
            notices.Add(text.Line("meeting.milestone", ("year", Digits.Of(state.Year))));
        return new AgendaReadout(true, state.Year, Rules.AgendaSlots, closed, unanswered, line,
            seated.Select(item => Item(state, text, item)).ToList(), withoutSlot.Select(item => Item(state, text, item)).ToList())
            { Notices = notices };
    }

    private static AgendaItemReadout Item(State state, Templates text, AgendaItemFact item)
    {
        string speaker = state.Resident(item.Speaker)!.Name;
        string due = Digits.Of(item.DueYear);
        // The harms of this winter, and the family stories of earlier winters heard with them.
        var harms = new List<HarmFact>();
        var stories = new List<PastHarmData>();
        foreach (string @event in item.Events)
        {
            if (state.Scenario.PastHarm(@event) is PastHarmData past) stories.Add(past);
            else harms.Add(state.Harm(@event)!);
        }
        (string, string)[] Story(PastHarmData past) => new[]
        {
            ("year", Digits.Of(past.Year)), ("keeper", state.Resident(past.Keeper)!.Name), ("victim", state.Resident(past.Resident)!.Name),
            ("then", HouseholdName(text, state.Household(past.Household)!)), ("kept", text.Fill("level.kept." + Names.Of(past.Level))),
            ("days", Digits.Of(Rules.HarmDays(past.Risk, past.Draw))), ("harm", text.Fill("harm.kind." + past.Kind)),
        };
        string Victims(IEnumerable<HarmFact> some) => text.List(some.Select(harm => state.Resident(harm.Resident)!.Name).ToList());
        string victims = Victims(harms);

        string line, demandLine, answerLine;
        if (item.Demand == Reckoning.HeatDemand)
        {
            string household = HouseholdName(text, state.Household(item.Household)!);
            string wanted = text.Fill("level.asked." + Names.Of(item.Level));
            if (item.Kind == Reckoning.Ambition)
            {
                string target = state.Resident(item.Speaker)!.Ambition!.For;
                ResidentState person = state.Resident(target)!;
                line = text.Line(target == item.Speaker ? "agenda.place.self" : "agenda.place.other",
                    ("speaker", speaker), ("name", person.Name), ("age", Digits.Of(person.Age)),
                    ("household", household), ("due", due));
            }
            else if (item.Ground == Reckoning.FamilyStory)
            {
                PastHarmData past = stories[0];
                line = text.Line("agenda.speak.heat.family-story." + past.Avoidability, Story(past).Concat(new[]
                    { ("speaker", speaker), ("household", household), ("wanted", wanted), ("due", due) }).ToArray());
            }
            else
            {
                string given = state.Harm(item.LeadEvent)!.Links.First(link => link.Kind == Winter.HeatLevelLink).Level;
                // Harms another choice would have prevented and harms that could only have been moved can share one
                // demand. The speech then names each group with what was true of it.
                List<HarmFact> avoidable = harms.Where(harm => harm.Avoidability == Winter.Avoidable).ToList();
                List<HarmFact> shifted = harms.Where(harm => harm.Avoidability == Winter.Shifted).ToList();
                line = avoidable.Count > 0 && shifted.Count > 0
                    ? text.Line("agenda.speak.heat.mixed",
                        ("speaker", speaker), ("household", household), ("kept", text.Fill("level.kept." + given)),
                        ("avoidable", Victims(avoidable)), ("shifted", Victims(shifted)), ("wanted", wanted), ("due", due))
                    : text.Line("agenda.speak.heat." + item.Ground,
                        ("speaker", speaker), ("household", household), ("kept", text.Fill("level.kept." + given)),
                        ("victims", victims), ("wanted", wanted), ("due", due));
            }
            // A family story heard with this winter's grievance: one grant answers both.
            if (item.Ground != Reckoning.FamilyStory)
            {
                foreach (PastHarmData past in stories) line += "\n" + text.Line("agenda.story.joined", Story(past));
            }
            if (item.Household == state.Resident(state.KeeperOf(item.Year))!.Household)
                line += "\n" + text.Fill("agenda.own");
            demandLine = text.Line("agenda.demand.heat", ("household", household), ("wanted", wanted), ("due", due));
            answerLine = item.Answer == Reckoning.Grant
                ? text.Line("agenda.answer.grant.heat", ("household", household), ("wanted", wanted), ("due", due))
                : "";
        }
        else
        {
            WarningFact? warned = harms.SelectMany(harm => harm.Warnings).FirstOrDefault(warning => warning.Kind == Winter.NoApprentice);
            string engineer = state.Resident(warned?.Engineer ?? state.FurnaceEngineer)!.Name;
            line = text.Line("agenda.speak.apprentice-place", ("speaker", speaker), ("victims", victims), ("engineer", engineer), ("due", due));
            demandLine = text.Line("agenda.demand.apprentice-place", ("due", due));
            answerLine = item.Answer == Reckoning.Grant ? text.Line("agenda.answer.grant.apprentice-place", ("due", due)) : "";
        }
        if (item.Answer == Reckoning.Promise) answerLine = text.Line("agenda.answer.promise", ("promise", item.Promise), ("due", due));
        if (item.Answer == Reckoning.Refuse) answerLine = text.Line("agenda.answer.refuse");

        if (item.Slot > 0 && item.Answer is "" or Reckoning.Promise &&
            Reckoning.GrantProblem(state, item) is { } conflict)
        {
            string warning = text.Line(conflict.Kind == Reckoning.WarmPlaces
                ? "agenda.conflict.warm" : "agenda.conflict.heat", ("due", due));
            if (item.Answer == Reckoning.Promise) answerLine += "\n" + warning;
            else line += "\n" + warning;
        }

        else if (item.Answer == Reckoning.Promise && Reckoning.HeatConflict(state, item, includePromises: true) != null)
            answerLine += "\n" + text.Line("agenda.conflict.pledge", ("due", due));

        var backers = new List<BackerReadout>(item.Backers.Count);
        foreach (BackerFact backer in item.Backers)
        {
            ResidentState resident = state.Resident(backer.Resident)!;
            backers.Add(new BackerReadout(backer.Resident, backer.Ground, text.Line("agenda.backer." + backer.Ground,
                ("name", resident.Name), ("speaker", speaker), ("household", HouseholdName(text, state.HomeOf(resident))))));
        }

        int backing = item.Backers.Count + 1;
        string slotLine = item.SlotReason == Reckoning.NoSlotLeft
            ? NoSlotLine(state, text, item, backing)
            : text.Line(item.SlotReason == Reckoning.ByBacking && backing == 1 ? "agenda.slot.alone"
                : "agenda.slot." + item.SlotReason + (item.SlotReason == Reckoning.MostSevere && item.Ground == Reckoning.FamilyStory ? ".story" : ""),
                ("slot", Digits.Of(item.Slot)), ("slots", Digits.Of(Rules.AgendaSlots)),
                ("backing", Digits.Of(backing)), ("days", Digits.Of(item.Severity)));
        return new AgendaItemReadout(
            item.Id, item.Year, item.Slot, item.SlotReason, item.Rank, slotLine,
            item.Kind, item.Demand, item.Household, Names.Of(item.Level), item.DueYear, demandLine,
            item.Ground, item.Speaker, backers, backing, item.Severity, item.LeadEvent,
            item.Events.Select(@event => Harm(state, text, state.Harm(@event)!)).ToList(), line, item.Answer, answerLine, item.Promise);
    }

    /// <summary>
    /// Why a demand got no slot, told from the comparison that decided it: with the last demand that got a slot by
    /// backing. That demand ranks above this one by more backing, by the same backing and a longer harm, or, with
    /// both the same, by having been raised first. Every demand with a slot by backing ranks at least as high, so
    /// what is said of the slots as a whole is true of each.
    /// </summary>
    private static string NoSlotLine(State state, Templates text, AgendaItemFact item, int backing)
    {
        AgendaItemFact last = state.Agenda.Where(other => other.Year == item.Year && other.SlotReason == Reckoning.ByBacking)
            .OrderByDescending(other => other.Rank).First();
        int lastBacking = last.Backers.Count + 1;
        if (item.Kind == Reckoning.Ambition)
        {
            string reason = lastBacking > backing ? "backing" : last.Severity > 0 ? "harm" : "order";
            return text.Line("agenda.place.unheard." + reason,
                ("speaker", state.Resident(last.Speaker)!.Name), ("backing", Digits.Of(lastBacking)), ("days", Digits.Of(last.Severity)));
        }
        string why = lastBacking > backing ? "backing" : last.Severity > item.Severity ? "severity" : "order";
        return text.Line("agenda.slot.no-slot-left." + why,
            ("others", Digits.Of(Rules.AgendaSlots - 1)), ("backing", Digits.Of(backing)),
            ("days", Digits.Of(item.Severity)), ("lastDays", Digits.Of(last.Severity)));
    }

    public static LedgerReadout Ledger(State state, Templates text)
    {
        List<PromiseReadout> promises = state.Promises.Select(promise => Promise(state, text, promise)).ToList();
        int open = state.Promises.Count(promise => promise.State == Reckoning.Open);
        string line = promises.Count == 0 ? text.Line("ledger.empty")
            : text.Line("ledger.summary", ("promises", Digits.Of(promises.Count)), ("open", Digits.Of(open)));
        // What this winter's Sealing settles. An early hearing is settled but is not due this year.
        List<PromiseFact> due = state.Promises.Where(promise => promise.Kind == Reckoning.HeatDemand && promise.YearDue == state.Year).ToList();
        int still = due.Count(promise => promise.State == Reckoning.Open);
        string dueLine = due.Count == 0 ? text.Line("ledger.due.none")
            : still > 0 ? text.Line("ledger.due.pending", ("due", Digits.Of(due.Count)))
            : text.Line("ledger.due.summary", ("due", Digits.Of(due.Count)),
                ("kept", Digits.Of(due.Count(promise => promise.State == Reckoning.Kept))), ("broken", Digits.Of(due.Count(promise => promise.State == Reckoning.Broken))));
        return new LedgerReadout(line, dueLine, promises, due.Select(promise => Promise(state, text, promise)).ToList(), Array.Empty<PromiseReadout>());
    }

    private static PromiseReadout Promise(State state, Templates text, PromiseFact promise)
    {
        string maker = state.Resident(promise.Maker)!.Name;
        string line = promise.Kind == Admissions.Hearing
            ? text.Line("promise.vote", ("maker", maker), ("family", state.Scenario.Request!.Family), ("due", Digits.Of(promise.YearDue)))
            : promise.Kind == Reckoning.HeatDemand
            ? text.Line("promise.heat", ("maker", maker), ("household", HouseholdName(text, state.Household(promise.Household)!)),
                ("wanted", text.Fill("level.asked." + Names.Of(promise.Level))), ("made", Digits.Of(promise.YearMade)), ("due", Digits.Of(promise.YearDue)))
            : text.Line("promise.apprentice-place", ("maker", maker), ("made", Digits.Of(promise.YearMade)), ("due", Digits.Of(promise.YearDue)));
        if (promise.Kind == Admissions.Hearing && promise.State == Reckoning.Kept)
            line = text.Line("promise.heard", ("family", state.Scenario.Request!.Family), ("year", Digits.Of(promise.YearSettled)));
        if (promise.Kind == Reckoning.HeatDemand && promise.Origin is Sim.Leadership.ByMatch or Sim.Leadership.ByMandate)
        {
            line = text.Line("promise." + promise.Origin + ".heat", ("maker", maker), ("household", HouseholdName(text, state.Household(promise.Household)!)),
                ("wanted", text.Fill("level.asked." + Names.Of(promise.Level))), ("made", Digits.Of(promise.YearMade)), ("due", Digits.Of(promise.YearDue)));
        }
        // A promise that binds the office outlasts the Keeper who made it. The ledger says who answers for it now.
        if (promise.Bound != promise.Maker) line += " " + text.Line("promise.passed", ("bound", state.Resident(promise.Bound)!.Name));
        if (promise.Kind == Reckoning.HeatDemand && promise.State != Reckoning.Open)
            line += " " + text.Line("promise.settled." + promise.State, ("year", Digits.Of(promise.YearSettled)));
        return new PromiseReadout(
            promise.Id, promise.Maker, promise.Binds, text.Fill("promise.binds." + promise.Binds), promise.Beneficiaries.ToList(),
            promise.Kind, promise.Household, Names.Of(promise.Level), promise.YearMade, promise.YearDue, promise.Witnesses.ToList(),
            promise.State, text.Fill("promise.state." + promise.State), promise.YearSettled, promise.Item, line)
            { Origin = promise.Origin, Bound = promise.Bound, Offer = promise.Offer };
    }

    // ---------------------------------------------------------------- leadership

    /// <summary>
    /// This year's challenge for the office of Keeper: who stands, what they offer and, once the Reckoning has
    /// closed, every ballot with its reasons. Null in a year without a challenge.
    /// </summary>
    public static LeadershipReadout? Leadership(State state, Templates text)
    {
        ElectionFact? held = state.Elections.Find(election => election.Year == state.Year);
        ChallengeData? standing = Sim.Leadership.Standing(state);
        if (held is null && standing is null) return null;
        ChallengeData challenge = state.Scenario.Challenge!;
        string keeperId = held?.Keeper ?? state.Keeper;
        string keeper = state.Resident(keeperId)!.Name, challenger = state.Resident(challenge.Challenger)!.Name;
        int tenure = held?.Tenure ?? Sim.Leadership.Tenure(state);
        string due = Digits.Of(state.Year + 1);
        bool open = standing is not null && state.Phase == Phase.Reckoning;
        bool clash = standing is not null && Sim.Leadership.MatchesClash(state);

        var offers = new List<OfferReadout>();
        foreach (OfferData offer in challenge.Offers)
        {
            string household = HouseholdName(text, state.Household(offer.Household)!);
            string wanted = text.Fill("level.asked." + Names.Of(offer.Level));
            PromiseFact? match = state.Promises.Find(promise => promise.Origin == Sim.Leadership.ByMatch && promise.Offer == offer.Id && promise.YearMade == state.Year);
            string matchLine = match is null ? ""
                : text.Line("offer.matched", ("promise", match.Id), ("household", household), ("wanted", wanted), ("due", due));
            string line = text.Line("offer.heat", ("challenger", challenger), ("household", household), ("wanted", wanted), ("due", due));
            if (offer.Household == state.Resident(keeperId)!.Household) line += "\n" + text.Fill("offer.own");
            if (offer.Household == state.Resident(challenge.Challenger)!.Household) line += "\n" + text.Line("offer.theirs", ("challenger", challenger));
            // Said while the match can still be left unmade, because a match cannot be taken back, and said again once it is made.
            string clashLine = match is not null && clash ? text.Line("offer.match.clash", ("due", due))
                : open && match is null && Sim.Leadership.MatchWouldClash(state, offer) ? text.Line("offer.match.would-clash", ("due", due))
                : "";
            offers.Add(new OfferReadout(offer.Id, offer.Household, Names.Of(offer.Level), state.Year + 1, match?.Id ?? "", open && match is null, line, matchLine) { ClashLine = clashLine });
        }

        var ballots = new List<LeaderBallotReadout>();
        foreach (LeaderBallot ballot in held?.Ballots ?? Array.Empty<LeaderBallot>())
        {
            ResidentState voter = state.Resident(ballot.Resident)!;
            BeliefReadout? offerBelief = Belief(state, text, voter, ballot.OfferBelief);
            BeliefReadout? matchBelief = Belief(state, text, voter, ballot.MatchBelief);
            string line;
            if (ballot.Role != Sim.Leadership.Voter)
            {
                line = text.Line("leader.vote." + ballot.Role, ("name", voter.Name));
            }
            else
            {
                line = text.Line("leader.vote.voter", ("name", voter.Name), ("choice", ballot.ForChallenger ? challenger : keeper),
                    ("total", Signed(ballot.Total)), ("loyalty", Signed(ballot.Loyalty)), ("challenger", challenger),
                    ("trust", Signed(ballot.Trust)), ("tenure", Signed(ballot.Tenure)));
                if (ballot.Offer != "")
                {
                    line += " " + text.Line("leader.vote.offer", ("challenger", challenger),
                        ("household", HouseholdName(text, state.HomeOf(voter))), ("points", Signed(ballot.OfferPoints)), ("belief", offerBelief!.Line));
                }
                if (ballot.Match != "")
                {
                    line += " " + (ballot.MatchConflict
                        ? text.Line("leader.vote.match.clash", ("keeper", keeper))
                        : text.Line("leader.vote.match", ("keeper", keeper), ("points", Signed(-ballot.MatchPoints)), ("belief", matchBelief!.Line)));
                }
                if (ballot.Total == 0) line += " " + text.Fill("leader.vote.zero");
            }
            ballots.Add(new LeaderBallotReadout(ballot.Resident, ballot.Role, ballot.Loyalty, ballot.Trust, ballot.Tenure,
                ballot.Offer, ballot.OfferPoints, offerBelief, ballot.Match, ballot.MatchPoints, matchBelief, ballot.MatchConflict,
                ballot.Total, ballot.ForChallenger, line));
        }

        string result = held is null ? "" : text.Line(
            held.ChallengerWins ? "leader.result.falls" : held.ForChallenger == held.ForKeeper ? "leader.result.tied" : "leader.result.stays",
            ("keeper", keeper), ("challenger", challenger), ("forKeeper", Digits.Of(held.ForKeeper)), ("forChallenger", Digits.Of(held.ForChallenger)),
            ("year", Digits.Of(state.Year + 1)));
        return new LeadershipReadout(
            state.Year, keeperId, challenge.Challenger, tenure,
            state.Residents.Where(resident => challenge.Voters.Contains(resident.Id)).Select(resident => resident.Id).ToList(),
            text.Line("leader.challenge", ("challenger", challenger), ("keeper", keeper)),
            text.Line(tenure >= Rules.LongTenure ? "leader.tenure.long" : "leader.tenure.short", ("keeper", keeper), ("years", Digits.Of(tenure))),
            text.Line("leader.score", ("challenger", challenger), ("keeper", keeper)),
            offers, held is not null, held is null || !held.ChallengerWins, held?.ForKeeper ?? 0, held?.ForChallenger ?? 0, result, ballots);
    }

    private static BeliefReadout? Belief(State state, Templates text, ResidentState voter, BeliefFact? belief)
    {
        if (belief is null) return null;
        string person = state.Resident(belief.Person)!.Name;
        string line = belief.Kept == 0 && belief.Broken == 0
            ? text.Line("leader.belief.plain", ("name", voter.Name), ("person", person), ("credibility", Digits.Of(belief.Credibility)))
            : text.Line("leader.belief.record", ("name", voter.Name), ("person", person), ("trust", Digits.Of(belief.Trust)),
                ("kept", Digits.Of(belief.Kept)), ("broken", Digits.Of(belief.Broken)), ("credibility", Digits.Of(belief.Credibility)));
        return new BeliefReadout(belief.Person, belief.Trust, belief.Kept, belief.Broken, belief.Credibility, line);
    }

    /// <summary>The latest change of Keeper, with the mandate and the promises that moved with the office. Null when there was none.</summary>
    public static SuccessionReadout? Succession(State state, Templates text)
    {
        if (state.Successions.Count == 0) return null;
        SuccessionFact succession = state.Successions[^1];
        string old = state.Resident(succession.Old)!.Name, next = state.Resident(succession.New)!.Name;
        List<PromiseReadout> Listed(IReadOnlyList<string> ids) =>
            state.Promises.Where(promise => ids.Contains(promise.Id)).Select(promise => Promise(state, text, promise)).ToList();
        List<PromiseReadout> mandate = Listed(succession.Mandate), moved = Listed(succession.Moved);
        // The vote was counted before the mandate was written, so what the mandate overfills belongs to the coming winter.
        string shortfall = state.Year == succession.Year && Reckoning.Overcommitted(state, succession.Year + 1) is not null
            ? text.Line("succession.shortfall", ("new", next), ("due", Digits.Of(succession.Year + 1)))
            : "";
        return new SuccessionReadout(succession.Year, succession.Old, succession.New,
            text.Line("succession.line", ("old", old), ("new", next), ("year", Digits.Of(succession.Year + 1))),
            text.Line("succession.mandate", ("new", next), ("count", Digits.Of(mandate.Count))),
            moved.Count == 0 ? text.Line("succession.moved.none", ("new", next)) : text.Line("succession.moved", ("new", next), ("count", Digits.Of(moved.Count))),
            mandate, moved) { ShortfallLine = shortfall };
    }

    private static string Signed(int number) => (number > 0 ? "+" : "") + Digits.Of(number);

    /// <summary>
    /// What a memory says. Every memory in Step 0 is of a harm, and says what the harm record holds. A family story
    /// also says where its blame lands, and a memory that was made right says that it stays.
    /// </summary>
    private static string Memory(State state, Templates text, MemoryFact memory)
    {
        HarmFact harm = state.Harm(memory.Event)!;
        string name = state.Resident(memory.Holder)!.Name;
        string line = text.Line("memory." + memory.Type,
            ("name", name), ("victim", state.Resident(memory.Victim)!.Name),
            ("harm", text.Fill("harm.kind." + harm.Kind)), ("days", Digits.Of(harm.Days)), ("year", Digits.Of(memory.Year)));
        if (memory.Secondhand && harm.Avoidability is Winter.Avoidable or Winter.Shifted)
        {
            string keeper = state.Resident(state.Scenario.PastHarm(memory.Event)!.Keeper)!.Name;
            line += " " + text.Line("memory.landing." + memory.Landing, ("name", name), ("about", keeper));
        }
        if (memory.MadeRight) line += " " + text.Line("memory.made-right");
        return line;
    }

    private static string ShareLine(State state, Templates text, ResidentState resident, Bonds.Share share)
    {
        if (share.Memory is MemoryFact memory) return Memory(state, text, memory);
        if (share.Change is LoyaltyFact { Item: not "" } answered)
        {
            // The Keeper's answer to a demand this resident stood behind.
            AgendaItemFact item = state.Agenda.Find(one => one.Id == answered.Item)!;
            string speaker = state.Resident(item.Speaker)!.Name;
            return item.Demand == Reckoning.HeatDemand
                ? text.Line("why." + answered.Kind + ".heat", ("year", Digits.Of(answered.Year)), ("speaker", speaker),
                    ("household", HouseholdName(text, state.Household(item.Household)!)), ("wanted", text.Fill("level.asked." + Names.Of(item.Level))))
                : text.Line("why." + answered.Kind + ".apprentice-place", ("year", Digits.Of(answered.Year)), ("speaker", speaker));
        }
        if (share.Change is LoyaltyFact { Promise: not "" } judged)
        {
            // A promise the Keeper kept or broke when it came due.
            PromiseFact promise = state.Promises.Find(one => one.Id == judged.Promise)!;
            return text.Line("why." + judged.Source + (promise.Origin == Sim.Leadership.ByMandate ? ".mandate" : ""),
                ("year", Digits.Of(judged.Year)), ("keeper", state.Resident(judged.Toward)!.Name),
                ("household", HouseholdName(text, state.Household(promise.Household)!)),
                ("wanted", text.Fill("level.asked." + Names.Of(promise.Level))), ("kept", text.Fill("level.kept." + Names.Of(judged.Level))));
        }
        if (share.Change is LoyaltyFact change)
        {
            string household = HouseholdName(text, state.Household(change.Household)!);
            string kept = text.Fill("level.kept." + Names.Of(change.Level));
            string year = Digits.Of(change.Year);
            if (change.Source == Bonds.Expectation)
            {
                return text.Line("why.expectation", ("household", household), ("kept", kept),
                    ("expected", text.Fill("level.expected." + Names.Of(change.OtherLevel))), ("year", year));
            }
            return text.Line("why.comparison." + change.Kind, ("household", household), ("kept", kept),
                ("other", HouseholdName(text, state.Household(change.Other)!)),
                ("otherKept", text.Fill("level.kept." + Names.Of(change.OtherLevel))), ("year", year));
        }
        if (share.Source == Bonds.Limit) return text.Line("why.limit", ("least", Digits.Of(Rules.LeastLoyalty)), ("most", Digits.Of(Rules.MostLoyalty)));
        bool carries = state.Memories.Exists(old => old.Holder == resident.Id && old.Year < state.Scenario.Year && Bonds.CountsToward(state, old));
        return Bonds.UnderFirstKeeper(state)
            ? text.Line(carries ? "why.standing.carries" : "why.standing", ("name", resident.Name), ("year", Digits.Of(share.Year)), ("loyalty", Digits.Of(share.Amount)))
            : text.Line("why.standing.successor", ("name", resident.Name), ("keeper", state.Resident(state.Keeper)!.Name), ("loyalty", Digits.Of(share.Amount)));
    }

    private static List<CauseReadout> Causes(Templates text, IReadOnlyList<CauseFact> causes)
    {
        var shown = new List<CauseReadout>(causes.Count);
        foreach (CauseFact cause in causes) shown.Add(new CauseReadout(cause.Kind, text.Fill("cause." + cause.Kind), cause.Points));
        return shown;
    }

    private static List<WarningReadout> Warnings(State state, Templates text, IReadOnlyList<WarningFact> warnings)
    {
        var shown = new List<WarningReadout>(warnings.Count);
        foreach (WarningFact warning in warnings) shown.Add(new WarningReadout(warning.Kind, warning.Household, warning.Resident, Warning(state, text, warning)));
        return shown;
    }

    private static string Warning(State state, Templates text, WarningFact warning)
    {
        switch (warning.Kind)
        {
            case Winter.ColdHousehold:
                string household = HouseholdName(text, state.Household(warning.Household)!);
                if (warning.Frail.Count == 0) return text.Line("warning." + Winter.ColdHousehold, ("household", household));
                var frail = new List<string>(warning.Frail.Count);
                foreach (string id in warning.Frail) frail.Add(state.Resident(id)!.Name);
                return text.Line("warning." + Winter.ColdHousehold + ".frail", ("household", household), ("frail", text.List(frail)));
            case Winter.FrailWithoutWarmPlace:
                return text.Line("warning." + Winter.FrailWithoutWarmPlace,
                    ("name", state.Resident(warning.Resident)!.Name), ("age", Digits.Of(warning.Age)));
            default:
                string engineer = state.Resident(warning.Engineer)!.Name;
                if (warning.Unanswered != "")
                {
                    return text.Line("warning." + Winter.NoApprentice + ".unanswered", ("engineer", engineer), ("name", state.Resident(warning.Unanswered)!.Name));
                }
                return warning.Refuser == "" ? text.Line("warning." + Winter.NoApprentice, ("engineer", engineer))
                    : text.Line("warning." + Winter.NoApprentice + ".refused", ("engineer", engineer), ("name", state.Resident(warning.Refuser)!.Name));
        }
    }
}
