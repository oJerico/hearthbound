namespace InheritTheWinter.Sim;

/// <summary>
/// The winter's rules: what puts a resident at risk, the forecast that shows it without dice, and the one step that
/// runs the winter and records why each harm happened (docs/CONTRACT.md, "Harm"). Everything here works in facts.
/// No sentence is built in this file, so no rule can be stopped half-way by a mistake in the wording.
/// </summary>
internal static class Winter
{
    public const string InsufficientHeat = "insufficient-heat";
    public const string Frailty = "frailty";
    public const string FurnaceFault = "furnace-fault";

    public const string ColdHousehold = "cold-household";
    public const string FrailWithoutWarmPlace = "frail-without-warm-place";
    public const string NoApprentice = "no-apprentice";

    /// <summary>The harm that too little heat brings.</summary>
    public const string Frostbite = "frostbite";

    public const string HeatLevelLink = "heat-level";
    public const string EmptyApprenticePlaceLink = "empty-apprentice-place";

    // The four kinds of harm, by what the player could have done about it (docs/CONTRACT.md, "Harm").
    public const string Avoidable = "avoidable";
    public const string Shifted = "shifted";
    public const string Forced = "forced";
    public const string Unavoidable = "unavoidable";

    private static readonly WarningFact[] NoWarnings = Array.Empty<WarningFact>();
    private static readonly string[] Nobody = Array.Empty<string>();

    /// <summary>Everything that adds risk for one resident, in the contract's order. A cause that adds nothing is left out.</summary>
    public static List<CauseFact> Causes(ResidentState resident, Heat level, bool apprenticePlaceFilled)
    {
        var causes = new List<CauseFact>(3);
        void Add(string kind, int points)
        {
            if (points > 0) causes.Add(new CauseFact(kind, points));
        }
        Add(InsufficientHeat, Rules.HeatPoints(level, resident.Frail));
        Add(Frailty, Rules.FrailtyRisk(resident.Frail));
        Add(FurnaceFault, Rules.FurnaceFaultRisk(apprenticePlaceFilled));
        return causes;
    }

    /// <summary>
    /// The forecast for the current draft. It never draws: it shows each resident's risk, and warns about every
    /// risk a choice at the Sealing could still remove.
    /// </summary>
    public static ForecastFact Forecast(State state)
    {
        // A resident drafted for the apprentice place who would refuse it leaves the place empty. Until every household
        // has a heat level nobody's answer is known, and the place counts as empty, so an unfinished draft never shows
        // less risk than finishing it could bring.
        List<ComplianceFact> compliance = Compliance.Forecast(state);
        string refuser = Compliance.Refuser(compliance);
        string unanswered = state.DraftApprentice != "" && !compliance.Exists(one => one.Resident == state.DraftApprentice) ? state.DraftApprentice : "";
        bool placeFilled = state.DraftApprentice != "" && refuser == "" && unanswered == "";
        bool complete = true;
        var households = new List<HouseholdForecastFact>();
        foreach (HouseholdState household in state.Households)
        {
            if (household.Draft is not Heat level)
            {
                complete = false;
                households.Add(new HouseholdForecastFact(household.Id, null, Array.Empty<RiskFact>(), NoWarnings));
                continue;
            }

            var members = new List<RiskFact>();
            var warnings = new List<WarningFact>();
            var frail = new List<string>();
            foreach (string id in household.Members)
            {
                ResidentState resident = state.Resident(id)!;
                List<CauseFact> causes = Causes(resident, level, placeFilled);
                members.Add(new RiskFact(id, causes.Sum(cause => cause.Points), causes));
                if (!resident.Frail) continue;
                frail.Add(id);
                if (level == Heat.Adequate)
                {
                    warnings.Add(new WarningFact(FrailWithoutWarmPlace, household.Id, id, resident.Age, Nobody, "", "", ""));
                }
            }
            if (level == Heat.Cold) warnings.Insert(0, new WarningFact(ColdHousehold, household.Id, "", 0, frail, "", "", ""));
            households.Add(new HouseholdForecastFact(household.Id, level, members, warnings));
        }

        // An empty apprentice place is only the player's omission when somebody could have held it. A place whose
        // answer is not known yet is warned about too, and the warning says why.
        var forEveryone = new List<WarningFact>();
        if (!placeFilled && state.AnyoneCanBeApprentice())
        {
            forEveryone.Add(new WarningFact(NoApprentice, "", "", 0, Nobody, state.FurnaceEngineer, refuser, unanswered));
        }

        ScenarioData scenario = state.Scenario;
        int need = scenario.CostAdequate * state.Households.Count;
        return new ForecastFact(complete, scenario.HeatBudget < need, need, scenario.HeatBudget, households, forEveryone, compliance, Promises.ForDraft(state));
    }

    /// <summary>
    /// Runs the winter in one step. Every resident gets one draw from the <c>winter</c> stream, whatever the
    /// allocation, and is harmed when the draw is at or below their risk. Returns the harms it recorded, in resident order.
    /// </summary>
    public static List<HarmFact> Resolve(State state)
    {
        var recorded = new List<HarmFact>();
        ForecastFact forecast = state.StoredForecast!;
        bool placeFilled = state.Apprentice != "";
        bool warnedAboutPlace = forecast.Warnings.Any(warning => warning.Kind == NoApprentice);
        List<(Heat[] Levels, bool PlaceFilled)> allowed = AllowedAllocations(state);

        foreach (ResidentState resident in state.Residents)
        {
            int draw = Draws.Winter(state.Seed, state.Year, resident.Id);
            state.WinterDraws++;

            HouseholdState home = state.HomeOf(resident);
            Heat level = home.Fixed!.Value;
            List<CauseFact> causes = Causes(resident, level, placeFilled);
            int risk = causes.Sum(cause => cause.Points);
            if (draw > risk) continue;

            var links = new List<LinkFact>();
            var warnings = new List<WarningFact>();
            if (causes.Exists(cause => cause.Kind == InsufficientHeat))
            {
                links.Add(new LinkFact(HeatLevelLink, home.Id, Names.Of(level)));
                HouseholdForecastFact forHome = forecast.Households.First(one => one.Household == home.Id);
                warnings.AddRange(forHome.Warnings.Where(warning =>
                    warning.Kind == ColdHousehold || (warning.Kind == FrailWithoutWarmPlace && warning.Resident == resident.Id)));
            }
            // The empty place is a decision link only if the stored forecast warned about it.
            if (causes.Exists(cause => cause.Kind == FurnaceFault) && warnedAboutPlace)
            {
                links.Add(new LinkFact(EmptyApprenticePlaceLink, "", ""));
                warnings.AddRange(forecast.Warnings.Where(warning => warning.Kind == NoApprentice));
            }

            string kind = HarmKind(causes);
            int days = Rules.HarmDays(risk, draw);
            string avoidability = Avoidability(state, resident, draw, links.Count > 0, allowed);
            var harm = new HarmFact(
                "e" + Digits.Of(state.NextEvent++), resident.Id, kind, days, risk, draw, causes, links, avoidability, warnings);
            state.Harms.Add(harm);
            recorded.Add(harm);
        }
        state.WinterResolved = true;
        return recorded;
    }

    /// <summary>The harm follows the cause that added the most. Of equal causes, heat comes first, then the Furnace, then frailty.</summary>
    private static string HarmKind(List<CauseFact> causes)
    {
        int Points(string kind) => causes.Find(cause => cause.Kind == kind)?.Points ?? 0;
        int heat = Points(InsufficientHeat), furnace = Points(FurnaceFault), frailty = Points(Frailty);
        if (heat >= furnace && heat >= frailty) return Frostbite;
        return furnace >= frailty ? "smoke-sickness" : "winter-fever";
    }

    /// <summary>
    /// Replays one resident's winter under every other allowed allocation with the same draw, and says which of the
    /// four kinds of harm this was. Nothing here draws or changes the state.
    /// </summary>
    private static string Avoidability(
        State state, ResidentState resident, int draw, bool anyDecisionLink, List<(Heat[] Levels, bool PlaceFilled)> allowed)
    {
        if (!anyDecisionLink) return Unavoidable;
        int home = state.Households.IndexOf(state.HomeOf(resident));
        bool preventable = false;
        foreach ((Heat[] levels, bool placeFilled) in allowed)
        {
            if (draw <= Rules.Risk(resident.Frail, levels[home], placeFilled)) continue;
            preventable = true;
            if (LeavesNoOtherHouseholdCold(state, levels)) return Avoidable;
        }
        return preventable ? Shifted : Forced;
    }

    /// <summary>True when every household that would be cold under these levels was cold in the sealed allocation too.</summary>
    private static bool LeavesNoOtherHouseholdCold(State state, Heat[] levels)
    {
        for (int at = 0; at < levels.Length; at++)
        {
            if (levels[at] == Heat.Cold && state.Households[at].Fixed != Heat.Cold) return false;
        }
        return true;
    }

    /// <summary>
    /// Every allocation the Sealing could have ended in: a heat level for each household within the budget and the
    /// warm places, with the apprentice place empty or, where somebody who can hold it would take it under those
    /// levels, filled. Who fills it does not change anyone's risk, so one filled case stands for them all.
    /// </summary>
    private static List<(Heat[] Levels, bool PlaceFilled)> AllowedAllocations(State state)
    {
        ScenarioData scenario = state.Scenario;
        List<ResidentState> candidates = state.Residents.Where(resident => state.ApprenticeBar(resident) == "").ToList();
        var allowed = new List<(Heat[] Levels, bool PlaceFilled)>();
        var levels = new Heat[state.Households.Count];

        void Choose(int at, int cost, int warm)
        {
            if (at == levels.Length)
            {
                allowed.Add(((Heat[])levels.Clone(), false));
                if (candidates.Exists(candidate => !Compliance.RefusesPlace(state, candidate, levels))) allowed.Add(((Heat[])levels.Clone(), true));
                return;
            }
            foreach (Heat level in Names.Levels)
            {
                int nextCost = cost + scenario.Cost(level);
                int nextWarm = warm + (level == Heat.Warm ? 1 : 0);
                if (nextCost > scenario.HeatBudget || nextWarm > scenario.WarmPlaces) continue;
                levels[at] = level;
                Choose(at + 1, nextCost, nextWarm);
            }
        }

        Choose(0, 0, 0);
        return allowed;
    }
}
