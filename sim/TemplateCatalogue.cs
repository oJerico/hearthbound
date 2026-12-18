namespace InheritTheWinter.Sim;

/// <summary>
/// Every template the simulation asks for, with the facts it supplies there. <c>data/templates.json</c> is checked
/// against this list when the data is read, before any run starts: a template that is missing, that asks for a fact
/// it is not given, or that nothing asks for, is refused with its name. So the wording can be edited freely and a
/// mistake in it is found before play, never in the middle of a winter.
/// <para>A new line of text needs an entry here and a template in the file. Leave either out and the data is refused.</para>
/// </summary>
internal static class TemplateCatalogue
{
    private static readonly string[] None = Array.Empty<string>();

    /// <summary>Each template's key with the names of the facts the simulation supplies for it.</summary>
    public static readonly IReadOnlyList<(string Key, string[] Facts)> Entries = new (string, string[])[]
    {
        ("phase.before-run", None), ("phase.sealing", None), ("phase.winter", None), ("phase.reckoning", None), ("phase.turn-of-year", None),
        ("level.cold", None), ("level.adequate", None), ("level.warm", None), ("level.none", None),
        ("post.keeper", None), ("post.furnace-engineer", None), ("post.apprentice", None),
        ("value.fairness", None), ("value.loyalty", None), ("value.safety", None),
        ("value.freedom", None), ("value.tradition", None), ("value.merit", None),
        ("household.name", new[] { "name" }),
        ("list.and", None), ("list.comma", None),

        ("settlement.heat.drafted", new[] { "used", "budget" }),
        ("settlement.heat.fixed", new[] { "used", "budget" }),
        ("settlement.warm", new[] { "used", "places" }),

        ("forecast.shortage.unavoidable", new[] { "households", "need", "budget" }),
        ("forecast.shortage.none", None),
        ("forecast.household.not-set", None),
        ("forecast.household.safe", None),
        ("forecast.household.at-risk", new[] { "count", "members", "name", "risk" }),
        ("forecast.household.in-danger", new[] { "count", "members", "name", "risk" }),

        ("warning.cold-household", new[] { "household" }),
        ("warning.cold-household.frail", new[] { "household", "frail" }),
        ("warning.frail-without-warm-place", new[] { "name", "age" }),
        ("warning.no-apprentice", new[] { "engineer" }),
        ("warning.no-apprentice.refused", new[] { "engineer", "name" }),
        ("warning.no-apprentice.unanswered", new[] { "engineer", "name" }),

        ("order.winter-work", None), ("order.apprentice-place", None),
        ("compliance.name.gladly", None), ("compliance.name.grudgingly", None), ("compliance.name.refuses", None),
        ("compliance.pending", None),
        ("compliance.summary", new[] { "asked", "gladly", "grudgingly", "refusing" }),
        ("compliance.gladly", new[] { "name", "order" }),
        ("compliance.grudgingly", new[] { "name", "order" }),
        ("compliance.refuses", new[] { "name", "order" }),
        ("compliance.reason.loyal", new[] { "name", "outlook" }),
        ("compliance.reason.standing", new[] { "name", "loyalty", "outlook" }),
        ("compliance.reason.best-treated", new[] { "household", "level", "other", "otherLevel", "outlook" }),
        ("compliance.reason.keepers-own", new[] { "household", "level", "other", "otherLevel", "outlook" }),
        ("compliance.reason.expectation", new[] { "household", "level", "expected", "outlook" }),
        ("compliance.reason.promise-broken", new[] { "promised", "wanted", "outlook" }),
        ("forecast.promises.pending", new[] { "due" }),
        ("forecast.promises.summary", new[] { "due", "kept", "broken" }),
        ("forecast.promises.once", None),
        ("forecast.promise.kept", new[] { "household", "level" }),
        ("forecast.promise.broken", new[] { "household", "level" }),
        ("forecast.promise.undecided", new[] { "household" }),
        ("forecast.promise.stake", new[] { "kept", "broken", "witness" }),
        ("forecast.promise.stake.mandate", new[] { "kept", "broken", "witness" }),
        ("compliance.demand.heat", new[] { "wanted", "household" }),
        ("compliance.demand.none", new[] { "household" }),

        ("cause.insufficient-heat", None), ("cause.frailty", None), ("cause.furnace-fault", None),

        ("harm.kind.frostbite", None), ("harm.kind.winter-fever", None), ("harm.kind.smoke-sickness", None),
        ("harm.line.frostbite", new[] { "name", "days" }),
        ("harm.line.winter-fever", new[] { "name", "days" }),
        ("harm.line.smoke-sickness", new[] { "name", "days" }),
        ("harm.risk", new[] { "risk", "draw" }),

        ("link.heat-level", new[] { "household", "level" }),
        ("link.empty-apprentice-place", None),
        ("link.empty-apprentice-place.refused", new[] { "name" }),

        ("avoidability.avoidable", None), ("avoidability.shifted", None), ("avoidability.forced", None), ("avoidability.unavoidable", None),

        ("report.pending", None), ("report.none", None),
        ("report.summary", new[] { "harmed", "residents" }),
        ("report.summary.one", new[] { "harmed", "residents" }),

        ("level.kept.cold", None), ("level.kept.adequate", None), ("level.kept.warm", None),
        ("level.expected.cold", None), ("level.expected.adequate", None),

        ("level.asked.adequate", None), ("level.asked.warm", None),

        ("source.standing", None), ("source.memory", None), ("source.comparison", None), ("source.expectation", None), ("source.limit", None),
        ("source.demand-granted", None), ("source.demand-refused", None),
        ("source.promise-kept", None), ("source.promise-broken", None),

        ("why.summary.down", new[] { "name", "total", "change", "before", "year" }),
        ("why.summary.up", new[] { "name", "total", "change", "before", "year" }),
        ("why.summary.level", new[] { "name", "total", "change", "before", "year" }),
        ("why.keeper", new[] { "name" }),
        ("why.standing", new[] { "name", "year", "loyalty" }),
        ("why.standing.carries", new[] { "name", "year", "loyalty" }),
        ("why.summary.carried", new[] { "name", "year", "cost" }),
        ("why.comparison.best-treated", new[] { "household", "kept", "other", "otherKept", "year" }),
        ("why.comparison.keepers-own", new[] { "household", "kept", "other", "otherKept", "year" }),
        ("why.expectation", new[] { "household", "kept", "expected", "year" }),
        ("why.promise-kept", new[] { "year", "keeper", "household", "wanted", "kept" }),
        ("why.promise-kept.mandate", new[] { "year", "keeper", "household", "wanted", "kept" }),
        ("why.promise-broken", new[] { "year", "keeper", "household", "wanted", "kept" }),
        ("why.promise-broken.mandate", new[] { "year", "keeper", "household", "wanted", "kept" }),
        ("why.limit", new[] { "least", "most" }),

        ("memory.own-harm.avoidable", new[] { "name", "victim", "harm", "days", "year" }),
        ("memory.own-harm.shifted", new[] { "name", "victim", "harm", "days", "year" }),
        ("memory.own-harm.forced", new[] { "name", "victim", "harm", "days", "year" }),
        ("memory.own-harm.unavoidable", new[] { "name", "victim", "harm", "days", "year" }),
        ("memory.kin-harm.avoidable", new[] { "name", "victim", "harm", "days", "year" }),
        ("memory.kin-harm.shifted", new[] { "name", "victim", "harm", "days", "year" }),
        ("memory.kin-harm.forced", new[] { "name", "victim", "harm", "days", "year" }),
        ("memory.kin-harm.unavoidable", new[] { "name", "victim", "harm", "days", "year" }),
        ("memory.family-story.avoidable", new[] { "name", "victim", "harm", "days", "year" }),
        ("memory.family-story.shifted", new[] { "name", "victim", "harm", "days", "year" }),
        ("memory.family-story.forced", new[] { "name", "victim", "harm", "days", "year" }),
        ("memory.family-story.unavoidable", new[] { "name", "victim", "harm", "days", "year" }),
        ("memory.landing.person", new[] { "name", "about" }),
        ("memory.landing.descendants", new[] { "name", "about" }),
        ("memory.landing.policy", new[] { "name", "about" }),
        ("memory.made-right", None),

        ("why.demand-granted.heat", new[] { "year", "speaker", "household", "wanted" }),
        ("why.demand-refused.heat", new[] { "year", "speaker", "household", "wanted" }),
        ("why.demand-granted.apprentice-place", new[] { "year", "speaker" }),
        ("why.demand-refused.apprentice-place", new[] { "year", "speaker" }),

        ("ambition.place.self.strong", new[] { "speaker", "name", "age" }),
        ("ambition.place.other.strong", new[] { "speaker", "name", "age" }),
        ("ambition.place.self.weak", new[] { "speaker", "name", "age" }),
        ("ambition.place.other.weak", new[] { "speaker", "name", "age" }),
        ("agenda.place.self", new[] { "speaker", "name", "age", "household", "due" }),
        ("agenda.place.other", new[] { "speaker", "name", "age", "household", "due" }),
        ("agenda.slot.alone", new[] { "slot", "slots", "backing", "days" }),
        ("agenda.place.unheard.backing", new[] { "speaker", "backing", "days" }),
        ("agenda.place.unheard.harm", new[] { "speaker", "backing", "days" }),
        ("agenda.place.unheard.order", new[] { "speaker", "backing", "days" }),
        ("vote.request", new[] { "family", "sponsor" }),
        ("vote.trust", new[] { "name", "sponsor", "choice", "loyalty", "trust", "heat", "values", "ambition", "total" }),
        ("vote.sponsor", new[] { "name", "sponsor", "choice", "loyalty", "trust", "heat", "values", "ambition", "total" }),
        ("vote.passed", new[] { "family", "yes", "no" }),
        ("vote.failed", new[] { "family", "yes", "no" }),
        ("vote.tied", new[] { "family", "yes", "no" }),
        ("agenda.own", None),
        ("agenda.conflict.warm", new[] { "due" }),
        ("agenda.conflict.heat", new[] { "due" }),
        ("vote.keeper", new[] { "name", "choice" }),
        ("vote.grant", new[] { "points" }),
        ("vote.promise", new[] { "points", "belief" }),
        ("vote.conflict", None),
        ("reject.invalid-ballot", None),
        ("agenda.conflict.pledge", new[] { "due" }),
        ("vote.zero", None),
        ("promise.state.kept", None),
        ("promise.heard", new[] { "family", "year" }),
        ("chronicle.hearing", new[] { "keeper", "sponsor", "family" }),
        ("promise.vote", new[] { "maker", "family", "due" }),
        ("vote.yes", None),
        ("vote.no", None),
        ("reject.proposal-unavailable", None),
        ("reject.agenda-full", None),
        ("reject.hearing-unavailable", None),
        ("reject.vote-unavailable", None),
        ("reject.vote-pending", None),
        ("agenda.motion", None),
        ("meeting.thanks", new[] { "engineer", "apprentice" }),
        ("meeting.milestone", new[] { "year" }),
        ("agenda.pending", None), ("agenda.empty", None),
        ("agenda.summary", new[] { "items", "waiting" }),
        ("agenda.closed", new[] { "year" }),
        ("agenda.speak.heat.the-choice", new[] { "speaker", "household", "kept", "victims", "wanted", "due" }),
        ("agenda.speak.heat.who-bore-it", new[] { "speaker", "household", "kept", "victims", "wanted", "due" }),
        ("agenda.speak.heat.family-story.avoidable", new[] { "speaker", "household", "wanted", "due", "year", "keeper", "victim", "then", "kept", "days", "harm" }),
        ("agenda.speak.heat.family-story.shifted", new[] { "speaker", "household", "wanted", "due", "year", "keeper", "victim", "then", "kept", "days", "harm" }),
        ("agenda.story.joined", new[] { "year", "keeper", "victim", "then", "kept", "days", "harm" }),
        ("agenda.speak.heat.mixed", new[] { "speaker", "household", "kept", "avoidable", "shifted", "wanted", "due" }),
        ("agenda.speak.apprentice-place", new[] { "speaker", "victims", "engineer", "due" }),
        ("agenda.demand.heat", new[] { "household", "wanted", "due" }),
        ("agenda.demand.apprentice-place", new[] { "due" }),
        ("agenda.backer.household", new[] { "name", "speaker", "household" }),
        ("agenda.backer.shared-sealing", new[] { "name", "speaker", "household" }),
        ("agenda.slot.most-severe-unresolved", new[] { "slot", "slots", "backing", "days" }),
        ("agenda.slot.most-severe-unresolved.story", new[] { "slot", "slots", "backing", "days" }),
        ("agenda.slot.backing", new[] { "slot", "slots", "backing", "days" }),
        ("agenda.slot.no-slot-left.backing", new[] { "others", "backing", "days", "lastDays" }),
        ("agenda.slot.no-slot-left.severity", new[] { "others", "backing", "days", "lastDays" }),
        ("agenda.slot.no-slot-left.order", new[] { "others", "backing", "days", "lastDays" }),
        ("agenda.answer.grant.heat", new[] { "household", "wanted", "due" }),
        ("agenda.answer.grant.apprentice-place", new[] { "due" }),
        ("agenda.answer.promise", new[] { "promise", "due" }),
        ("agenda.answer.refuse", None),

        ("promise.heat", new[] { "maker", "household", "wanted", "made", "due" }),
        ("promise.apprentice-place", new[] { "maker", "made", "due" }),
        ("promise.binds.office", None), ("promise.state.open", None),
        ("ledger.empty", None), ("ledger.due.none", None),
        ("ledger.summary", new[] { "promises", "open" }),
        ("ledger.due.pending", new[] { "due" }),
        ("ledger.due.summary", new[] { "due", "kept", "broken" }),
        ("promise.settled.kept", new[] { "year" }), ("promise.settled.broken", new[] { "year" }),

        ("chronicle.empty", None),
        ("chronicle.summary", new[] { "years" }),
        ("chronicle.year", new[] { "year", "keeper" }),
        ("chronicle.sealing", new[] { "keeper", "allocation" }),
        ("chronicle.sealing.shortage", new[] { "keeper", "budget", "need", "allocation" }),
        ("chronicle.kept", new[] { "household", "kept" }),
        ("chronicle.apprentice.held", new[] { "name", "engineer" }),
        ("chronicle.apprentice.empty", new[] { "engineer" }),
        ("chronicle.apprentice.refused", new[] { "name", "engineer" }),
        ("chronicle.harm.avoidable", new[] { "harm" }), ("chronicle.harm.shifted", new[] { "harm" }),
        ("chronicle.harm.forced", new[] { "harm" }), ("chronicle.harm.unavoidable", new[] { "harm" }),
        ("chronicle.quiet-winter", None),
        ("chronicle.demand.story.grant", new[] { "speaker", "keeper", "due", "household", "wanted", "year", "victim" }),
        ("chronicle.demand.story.promise", new[] { "speaker", "keeper", "due", "household", "wanted", "year", "victim" }),
        ("chronicle.demand.story.refuse", new[] { "speaker", "keeper", "due", "household", "wanted", "year", "victim" }),
        ("chronicle.demand.story.unheard", new[] { "speaker", "keeper", "due", "household", "wanted", "year", "victim" }),
        ("chronicle.story.made-right", new[] { "year", "victim" }),
        ("chronicle.story.heard", new[] { "year", "victim" }),
        ("chronicle.demand.heat.grant", new[] { "speaker", "keeper", "due", "household", "wanted" }),
        ("chronicle.demand.heat.promise", new[] { "speaker", "keeper", "due", "household", "wanted" }),
        ("chronicle.demand.heat.refuse", new[] { "speaker", "keeper", "due", "household", "wanted" }),
        ("chronicle.demand.heat.unheard", new[] { "speaker", "keeper", "due", "household", "wanted" }),
        ("chronicle.demand.apprentice-place.grant", new[] { "speaker", "keeper", "due" }),
        ("chronicle.demand.apprentice-place.promise", new[] { "speaker", "keeper", "due" }),
        ("chronicle.demand.apprentice-place.refuse", new[] { "speaker", "keeper", "due" }),
        ("chronicle.demand.apprentice-place.unheard", new[] { "speaker", "keeper", "due" }),
        ("chronicle.quiet-reckoning", new[] { "streak" }),

        // The leadership vote and the change of Keeper (Part 4).
        ("promise.state.broken", None),
        ("promise.match.heat", new[] { "maker", "household", "wanted", "made", "due" }),
        ("promise.mandate.heat", new[] { "maker", "household", "wanted", "made", "due" }),
        ("promise.passed", new[] { "bound" }),
        ("why.summary.new", new[] { "name", "keeper", "total" }),
        ("why.standing.successor", new[] { "name", "keeper", "loyalty" }),
        ("leader.challenge", new[] { "challenger", "keeper" }),
        ("leader.tenure.long", new[] { "keeper", "years" }),
        ("leader.tenure.short", new[] { "keeper", "years" }),
        ("leader.score", new[] { "challenger", "keeper" }),
        ("offer.heat", new[] { "challenger", "household", "wanted", "due" }),
        ("offer.own", None),
        ("offer.theirs", new[] { "challenger" }),
        ("offer.matched", new[] { "promise", "household", "wanted", "due" }),
        ("offer.match.clash", new[] { "due" }),
        ("offer.match.would-clash", new[] { "due" }),
        ("leader.vote.keeper", new[] { "name" }),
        ("leader.vote.challenger", new[] { "name" }),
        ("leader.vote.voter", new[] { "name", "choice", "total", "loyalty", "challenger", "trust", "tenure" }),
        ("leader.vote.offer", new[] { "challenger", "household", "points", "belief" }),
        ("leader.vote.match", new[] { "keeper", "points", "belief" }),
        ("leader.vote.match.clash", new[] { "keeper" }),
        ("leader.vote.zero", None),
        ("leader.belief.plain", new[] { "name", "person", "credibility" }),
        ("leader.belief.record", new[] { "name", "person", "trust", "kept", "broken", "credibility" }),
        ("leader.result.stays", new[] { "keeper", "challenger", "forKeeper", "forChallenger", "year" }),
        ("leader.result.tied", new[] { "keeper", "challenger", "forKeeper", "forChallenger", "year" }),
        ("leader.result.falls", new[] { "keeper", "challenger", "forKeeper", "forChallenger", "year" }),
        ("succession.line", new[] { "old", "new", "year" }),
        ("succession.mandate", new[] { "new", "count" }),
        ("succession.moved", new[] { "new", "count" }),
        ("succession.moved.none", new[] { "new" }),
        ("succession.shortfall", new[] { "new", "due" }),
        ("chronicle.match", new[] { "keeper", "household", "wanted", "due" }),
        ("chronicle.promise-kept", new[] { "keeper", "household", "wanted" }),
        ("chronicle.promise-kept.mandate", new[] { "keeper", "household", "wanted" }),
        ("chronicle.promise-broken", new[] { "keeper", "household", "wanted" }),
        ("chronicle.promise-broken.mandate", new[] { "keeper", "household", "wanted" }),
        ("chronicle.leadership.stays", new[] { "keeper", "challenger", "forKeeper", "forChallenger" }),
        ("chronicle.leadership.tied", new[] { "keeper", "challenger", "forKeeper", "forChallenger" }),
        ("chronicle.leadership.falls", new[] { "keeper", "challenger", "forKeeper", "forChallenger" }),
        ("chronicle.succession", new[] { "old", "new", "year", "count" }),
        ("reject.match-unavailable", None),

        ("replay.matches", None), ("replay.nothing", None),
        ("replay.differs", new[] { "phase", "year" }),

        ("reject.no-run", None), ("reject.run-already-started", None),
        ("reject.unknown-scenario", new[] { "scenario" }),
        ("reject.wrong-phase", new[] { "needed", "current" }),
        ("reject.unknown-household", new[] { "household" }),
        ("reject.unknown-level", new[] { "level" }),
        ("reject.budget-exceeded", new[] { "level", "household", "cost", "left", "budget" }),
        ("reject.no-warm-place", None),
        ("reject.unknown-resident", new[] { "resident" }),
        ("reject.cannot-hold-place.keeper", new[] { "name", "age", "minimum" }),
        ("reject.cannot-hold-place.engineer", new[] { "name", "age", "minimum" }),
        ("reject.cannot-hold-place.too-young", new[] { "name", "age", "minimum" }),
        ("reject.household-without-heat", new[] { "households" }),
        ("reject.unknown-item", new[] { "item" }),
        ("reject.unknown-answer", new[] { "answer" }),
        ("reject.item-without-slot", new[] { "item" }),
        ("reject.already-answered", new[] { "item" }),
        ("reject.grant-impossible.heat", new[] { "need", "have" }),
        ("reject.grant-impossible.warm-places", new[] { "need", "have" }),
        ("reject.items-unanswered", new[] { "waiting" }),
        ("reject.unreadable-record", None),
        ("reject.rules-version-differs", new[] { "theirs", "ours" }),
        ("reject.data-version-differs", new[] { "theirs", "ours" }),
        ("reject.record-command-rejected", new[] { "number", "command" }),
    };

    // Looked up by key and never walked through, so its order cannot reach an outcome.
    private static readonly Dictionary<string, string[]> ByKey = Index();

    /// <summary>The facts the simulation supplies for a template, or null when it asks for no such template.</summary>
    public static string[]? Facts(string key) => ByKey.TryGetValue(key, out string[]? facts) ? facts : null;

    /// <summary>
    /// What is wrong with a set of templates, or null when they fit the list above. The first mistake is named, in
    /// the order of the list and then of the file.
    /// </summary>
    public static string? Mistake(IReadOnlyList<(string Key, string Template)> templates)
    {
        var given = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach ((string key, string template) in templates) given[key] = template;

        foreach ((string key, string[] facts) in Entries)
        {
            if (!given.TryGetValue(key, out string? template)) return $"the template {key} is missing";
            int at = 0;
            while (at < template.Length)
            {
                int open = template.IndexOf('{', at);
                int stray = template.IndexOf('}', at);
                if (stray >= 0 && (open < 0 || stray < open)) return $"the template {key} closes a brace it never opened";
                if (open < 0) break;
                int close = template.IndexOf('}', open);
                if (close < 0) return $"the template {key} opens a brace and never closes it";
                string name = template.Substring(open + 1, close - open - 1);
                if (Array.IndexOf(facts, name) < 0) return $"the template {key} asks for {{{name}}}, which the simulation does not supply there";
                at = close + 1;
            }
        }
        foreach ((string key, string _) in templates)
        {
            if (!ByKey.ContainsKey(key)) return $"{key} is not a template the simulation asks for";
        }
        return null;
    }

    private static Dictionary<string, string[]> Index()
    {
        var index = new Dictionary<string, string[]>(StringComparer.Ordinal);
        foreach ((string key, string[] facts) in Entries) index.Add(key, facts);
        return index;
    }
}
