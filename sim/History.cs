namespace InheritTheWinter.Sim;

/// <summary>
/// The Chronicle (docs/CONTRACT.md, "Chronicle"): the settlement's history, written from the facts the run
/// recorded. It stores nothing of its own, so it can never disagree with them, and it is a readout like any other:
/// it changes nothing. A year is written at the Turn of the year, when its Reckoning has closed.
/// </summary>
internal static class History
{
    // The kinds of entry.
    public const string Sealing = "sealing";
    public const string Apprentice = "apprentice";
    public const string Harm = "harm";
    public const string QuietWinter = "quiet-winter";
    public const string Demand = "demand";
    public const string QuietReckoning = "quiet-reckoning";
    public const string Match = "match";
    public const string LeadershipVote = "leadership";
    public const string Succession = "succession";

    /// <summary>What became of a demand that got no slot.</summary>
    public const string Unheard = "unheard";

    public static ChronicleReadout Chronicle(State state, Templates text)
    {
        var years = new List<ChronicleYear>();
        foreach (SealingFact sealing in state.Sealings)
        {
            if (Closed(state, sealing.Year)) years.Add(Year(state, text, sealing));
        }
        string line = years.Count == 0 ? text.Line("chronicle.empty") : text.Line("chronicle.summary", ("years", Digits.Of(years.Count)));
        return new ChronicleReadout(line, years);
    }

    /// <summary>Whether a year's Reckoning has closed.</summary>
    private static bool Closed(State state, int year) => year < state.Year || state.Phase == Phase.TurnOfYear;

    private static ChronicleYear Year(State state, Templates text, SealingFact sealing)
    {
        string Name(string id) => state.Resident(id)!.Name;
        string keeper = Name(sealing.Keeper);
        string engineer = Name(sealing.Engineer);
        var entries = new List<ChronicleEntry>();
        void Add(string kind, string @event, string item, string line, params string[] people) =>
            entries.Add(new ChronicleEntry(sealing.Year, kind, @event, item, people.Where(id => id != "").Distinct().ToList(), line));

        // The Sealing: who sealed the doors, on how much heat, and what each household was given.
        var kept = new List<string>(sealing.Levels.Count);
        foreach (SealedHeat one in sealing.Levels)
        {
            kept.Add(text.Fill("chronicle.kept",
                ("household", Describe.HouseholdName(text, state.Household(one.Household)!)), ("kept", text.Fill("level.kept." + Names.Of(one.Level)))));
        }
        string allocation = Templates.Sentence(text.List(kept));
        ScenarioData scenario = state.Scenario;
        int need = scenario.CostAdequate * sealing.Levels.Count;
        Add(Sealing, sealing.Event, "", scenario.HeatBudget < need
            ? text.Line("chronicle.sealing.shortage", ("keeper", keeper), ("budget", Digits.Of(scenario.HeatBudget)), ("need", Digits.Of(need)), ("allocation", allocation))
            : text.Line("chronicle.sealing", ("keeper", keeper), ("allocation", allocation)), sealing.Keeper);

        // The apprentice place: held, empty, or given and refused.
        if (sealing.Refused != "")
        {
            Add(Apprentice, sealing.Event, "", text.Line("chronicle.apprentice.refused", ("name", Name(sealing.Refused)), ("engineer", engineer)), sealing.Refused, sealing.Engineer);
        }
        else if (sealing.Apprentice != "")
        {
            Add(Apprentice, sealing.Event, "", text.Line("chronicle.apprentice.held", ("name", Name(sealing.Apprentice)), ("engineer", engineer)), sealing.Apprentice, sealing.Engineer);
        }
        else
        {
            Add(Apprentice, sealing.Event, "", text.Line("chronicle.apprentice.empty", ("engineer", engineer)), sealing.Engineer);
        }

        // The promises of heat this Sealing settled, in ledger order.
        foreach (PromiseFact promise in state.Promises)
        {
            if (promise.Kind != Reckoning.HeatDemand || promise.State == Reckoning.Open || promise.YearSettled != sealing.Year || promise.YearDue != sealing.Year) continue;
            Add(promise.State == Reckoning.Kept ? Promises.KeptSource : Promises.BrokenSource, sealing.Event, "",
                text.Line("chronicle.promise-" + promise.State + (promise.Origin == Leadership.ByMandate ? ".mandate" : ""), ("keeper", keeper),
                    ("household", Describe.HouseholdName(text, state.Household(promise.Household)!)), ("wanted", text.Fill("level.asked." + Names.Of(promise.Level)))),
                new[] { sealing.Keeper }.Concat(promise.Beneficiaries).ToArray());
        }

        // The winter: every harm with whether it could have been prevented, in the order they were recorded.
        List<HarmFact> harms = state.Harms.Where(harm => Follows(state, sealing, harm.Event)).ToList();
        foreach (HarmFact harm in harms)
        {
            string line = text.Line("harm.line." + harm.Kind, ("name", Name(harm.Resident)), ("days", Digits.Of(harm.Days)));
            Add(Harm, harm.Event, "", text.Line("chronicle.harm." + harm.Avoidability, ("harm", line)), harm.Resident);
        }
        if (harms.Count == 0) Add(QuietWinter, "", "", text.Line("chronicle.quiet-winter"));

        // The Reckoning: every demand with its answer, in ID order, or the count of years without one.
        List<AgendaItemFact> items = state.Agenda.Where(item => item.Year == sealing.Year).ToList();
        foreach (AgendaItemFact item in items)
        {
            string outcome = item.Slot == 0 ? Unheard : item.Answer;
            string due = Digits.Of(item.DueYear);
            string line = item.Ground == Reckoning.FamilyStory && state.Scenario.PastHarm(item.Events[0]) is PastHarmData past
                ? text.Line("chronicle.demand.story." + outcome, ("speaker", Name(item.Speaker)), ("keeper", keeper), ("due", due),
                    ("household", Describe.HouseholdName(text, state.Household(item.Household)!)), ("wanted", text.Fill("level.asked." + Names.Of(item.Level))),
                    ("year", Digits.Of(past.Year)), ("victim", Name(past.Resident)))
                : item.Demand == Reckoning.HeatDemand
                ? text.Line("chronicle.demand.heat." + outcome, ("speaker", Name(item.Speaker)), ("keeper", keeper), ("due", due),
                    ("household", Describe.HouseholdName(text, state.Household(item.Household)!)), ("wanted", text.Fill("level.asked." + Names.Of(item.Level))))
                : text.Line("chronicle.demand.apprentice-place." + outcome, ("speaker", Name(item.Speaker)), ("keeper", keeper), ("due", due));
            // A family story heard with this winter's grievance shares its answer.
            if (item.Ground != Reckoning.FamilyStory)
            {
                foreach (string @event in item.Events)
                {
                    if (state.Scenario.PastHarm(@event) is not PastHarmData told) continue;
                    line += " " + text.Line(outcome == Reckoning.Grant ? "chronicle.story.made-right" : "chronicle.story.heard",
                        ("year", Digits.Of(told.Year)), ("victim", Name(told.Resident)));
                }
            }
            var people = new List<string> { item.Speaker };
            foreach (BackerFact backer in item.Backers) people.Add(backer.Resident);
            people.Add(sealing.Keeper);
            Add(Demand, item.LeadEvent, item.Id, line, people.ToArray());
        }
        bool pledged = state.Promises.Exists(p => p.YearMade == sealing.Year && p.Kind == Admissions.Hearing);
        if (pledged)
        {
            RequestData request = state.Scenario.Request!;
            Add("hearing", "", "", text.Line("chronicle.hearing", ("keeper", keeper),
                ("sponsor", Name(request.Sponsor)), ("family", request.Family)), sealing.Keeper, request.Sponsor);
        }
        bool voted = state.Motion is Motion motion && motion.Year == sealing.Year;
        if (voted)
        {
            VoteReadout vote = Admissions.Read(state, text, state.Scenario.Request!);
            Add("admission", state.Motion!.Event, state.Motion.Id, vote.Result, vote.Ballots.Select(b => b.Resident).ToArray());
        }

        // The office: each offer the Keeper matched, then the vote, then the change of Keeper if there was one.
        List<PromiseFact> matches = state.Promises.Where(promise => promise.Origin == Leadership.ByMatch && promise.YearMade == sealing.Year).ToList();
        ElectionFact? election = state.Elections.Find(one => one.Year == sealing.Year);
        foreach (PromiseFact match in matches)
        {
            Add(Match, "", "", text.Line("chronicle.match", ("keeper", Name(match.Maker)), ("due", Digits.Of(match.YearDue)),
                ("household", Describe.HouseholdName(text, state.Household(match.Household)!)), ("wanted", text.Fill("level.asked." + Names.Of(match.Level)))),
                new[] { match.Maker }.Concat(match.Beneficiaries).ToArray());
        }
        if (election is not null)
        {
            string challenger = Name(election.Challenger);
            Add(LeadershipVote, election.Event, "", text.Line(
                election.ChallengerWins ? "chronicle.leadership.falls" : election.ForChallenger == election.ForKeeper ? "chronicle.leadership.tied" : "chronicle.leadership.stays",
                ("keeper", Name(election.Keeper)), ("challenger", challenger),
                ("forKeeper", Digits.Of(election.ForKeeper)), ("forChallenger", Digits.Of(election.ForChallenger))),
                new[] { election.Challenger, election.Keeper }.Concat(election.Ballots.Select(ballot => ballot.Resident)).ToArray());
            if (state.Successions.Find(one => one.Year == sealing.Year && one.Event == election.Event) is SuccessionFact succession)
            {
                Add(Succession, succession.Event, "", text.Line("chronicle.succession", ("old", Name(succession.Old)), ("new", Name(succession.New)),
                    ("year", Digits.Of(succession.Year + 1)), ("count", Digits.Of(succession.Mandate.Count))), succession.New, succession.Old);
            }
        }
        if (!voted && items.Count == 0 && !pledged && matches.Count == 0 && election is null)
        {
            Add(QuietReckoning, "", "", text.Line("chronicle.quiet-reckoning", ("streak", Digits.Of(QuietStreak(state, sealing.Year)))), sealing.Keeper);
        }

        return new ChronicleYear(sealing.Year, sealing.Keeper, text.Line("chronicle.year", ("year", Digits.Of(sealing.Year)), ("keeper", keeper)), entries);
    }

    /// <summary>Whether an event came after this Sealing and before the next one.</summary>
    private static bool Follows(State state, SealingFact sealing, string @event)
    {
        int at = Number(@event), from = Number(sealing.Event);
        if (at <= from) return false;
        foreach (SealingFact later in state.Sealings)
        {
            int next = Number(later.Event);
            if (next > from && next < at) return false;
        }
        return true;
    }

    /// <summary>How many years in a row, ending with this one, brought no demand to the Reckoning.</summary>
    private static int QuietStreak(State state, int year)
    {
        int streak = 0;
        for (int at = state.Sealings.Count - 1; at >= 0; at--)
        {
            int one = state.Sealings[at].Year;
            if (one > year) continue;
            if (state.Promises.Exists(p => p.YearMade == one && (p.Kind == Admissions.Hearing || p.Origin == Leadership.ByMatch)) ||
                state.Motion?.Year == one || state.Agenda.Exists(item => item.Year == one) || state.Elections.Exists(election => election.Year == one)) break;
            streak++;
        }
        return streak;
    }

    private static int Number(string @event) => Ids.TryNumber(@event, 'e', out int number) ? number : 0;
}
