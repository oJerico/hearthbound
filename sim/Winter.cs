namespace InheritTheWinter.Sim;

/// <summary>
/// The winter's rules: what puts a resident at risk, the forecast that shows it without dice, and the one step that
/// runs the winter and records why each harm happened (docs/CONTRACT.md, "Harm").
/// </summary>
internal static class Winter
{
    public const string InsufficientHeat = "insufficient-heat";
    public const string Frailty = "frailty";
    public const string FurnaceFault = "furnace-fault";

    public const string ColdHousehold = "cold-household";
    public const string FrailWithoutWarmPlace = "frail-without-warm-place";
    public const string NoApprentice = "no-apprentice";

    public const string HeatLevelLink = "heat-level";
    public const string EmptyApprenticePlaceLink = "empty-apprentice-place";

    private static readonly WarningReadout[] NoWarnings = Array.Empty<WarningReadout>();

    public static string HouseholdName(Templates text, HouseholdState household) =>
        text.Fill("household.name", ("name", household.Name));

    /// <summary>Everything that adds risk for one resident, in the contract's order. A cause that adds nothing is left out.</summary>
    public static List<CauseReadout> Causes(Templates text, ResidentState resident, Heat level, bool apprenticePlaceFilled)
    {
        var causes = new List<CauseReadout>(3);
        void Add(string kind, int points)
        {
            if (points > 0) causes.Add(new CauseReadout(kind, text.Fill("cause." + kind), points));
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
    public static ForecastReadout Forecast(State state, Templates text, bool stored)
    {
        bool placeFilled = state.DraftApprentice != "";
        bool complete = true;
        var households = new List<HouseholdForecast>();
        foreach (HouseholdState household in state.Households)
        {
            if (household.Draft is not Heat level)
            {
                complete = false;
                households.Add(new HouseholdForecast(
                    household.Id, "", "not-set", 0, text.Line("forecast.household.not-set"), Array.Empty<ResidentRisk>(), NoWarnings));
                continue;
            }

            var members = new List<ResidentRisk>();
            var warnings = new List<WarningReadout>();
            var frailNames = new List<string>();
            int atRisk = 0;
            int highestRisk = 0;
            string highestName = "";
            foreach (string id in household.Members)
            {
                ResidentState resident = state.Resident(id)!;
                List<CauseReadout> causes = Causes(text, resident, level, placeFilled);
                int risk = causes.Sum(cause => cause.Points);
                members.Add(new ResidentRisk(id, risk, causes));
                if (risk > 0) atRisk++;
                // Members are in ID order, so of two equal risks the lower ID is named.
                if (risk > highestRisk)
                {
                    highestRisk = risk;
                    highestName = resident.Name;
                }
                if (!resident.Frail) continue;
                frailNames.Add(resident.Name);
                if (level == Heat.Adequate)
                {
                    warnings.Add(new WarningReadout(FrailWithoutWarmPlace, household.Id, id,
                        text.Line("warning." + FrailWithoutWarmPlace, ("name", resident.Name), ("age", Digits.Of(resident.Age)))));
                }
            }
            if (level == Heat.Cold)
            {
                string name = HouseholdName(text, household);
                warnings.Insert(0, new WarningReadout(ColdHousehold, household.Id, "", frailNames.Count == 0
                    ? text.Line("warning." + ColdHousehold, ("household", name))
                    : text.Line("warning." + ColdHousehold + ".frail", ("household", name), ("frail", text.List(frailNames)))));
            }

            string outcome = highestRisk == 0 ? "safe" : highestRisk >= Rules.DangerRisk ? "in-danger" : "at-risk";
            string line = highestRisk == 0
                ? text.Line("forecast.household.safe")
                : text.Line("forecast.household." + outcome,
                    ("count", Digits.Of(atRisk)), ("members", Digits.Of(household.Members.Count)),
                    ("name", highestName), ("risk", Digits.Of(highestRisk)));
            households.Add(new HouseholdForecast(household.Id, Names.Of(level), outcome, highestRisk, line, members, warnings));
        }

        // An empty apprentice place is only the player's omission when somebody could have held it.
        var forEveryone = new List<WarningReadout>();
        if (!placeFilled && state.AnyoneCanBeApprentice())
        {
            forEveryone.Add(new WarningReadout(NoApprentice, "", "",
                text.Line("warning." + NoApprentice, ("engineer", state.Resident(state.FurnaceEngineer)!.Name))));
        }

        ScenarioData scenario = state.Scenario;
        int need = scenario.CostAdequate * state.Households.Count;
        bool shortage = scenario.HeatBudget < need;
        string shortageLine = shortage
            ? text.Line("forecast.shortage.unavoidable",
                ("households", Digits.Of(state.Households.Count)), ("need", Digits.Of(need)), ("budget", Digits.Of(scenario.HeatBudget)))
            : text.Line("forecast.shortage.none");
        return new ForecastReadout(stored, complete, shortage, shortageLine, households, forEveryone);
    }

    /// <summary>
    /// Runs the winter in one step. Every resident gets one draw from the <c>winter</c> stream, whatever the
    /// allocation, and is harmed when the draw is at or below their risk.
    /// </summary>
    public static void Resolve(State state, Templates text)
    {
        ForecastReadout forecast = state.StoredForecast!;
        bool placeFilled = state.Apprentice != "";
        bool warnedAboutPlace = forecast.Warnings.Any(warning => warning.Kind == NoApprentice);
        List<(Heat[] Levels, bool PlaceFilled)> allowed = AllowedAllocations(state);

        foreach (ResidentState resident in state.Residents)
        {
            int draw = Draws.Winter(state.Seed, state.Year, resident.Id);
            state.WinterDraws++;

            HouseholdState home = state.HomeOf(resident);
            Heat level = home.Fixed!.Value;
            List<CauseReadout> causes = Causes(text, resident, level, placeFilled);
            int risk = causes.Sum(cause => cause.Points);
            if (draw > risk) continue;

            var links = new List<DecisionLink>();
            var warnings = new List<WarningReadout>();
            if (causes.Exists(cause => cause.Kind == InsufficientHeat))
            {
                links.Add(new DecisionLink(HeatLevelLink, home.Id, Names.Of(level),
                    text.Line("link." + HeatLevelLink, ("household", HouseholdName(text, home)), ("level", text.Fill("level." + Names.Of(level))))));
                HouseholdForecast forHome = forecast.Households.First(one => one.Household == home.Id);
                warnings.AddRange(forHome.Warnings.Where(warning =>
                    warning.Kind == ColdHousehold || (warning.Kind == FrailWithoutWarmPlace && warning.Resident == resident.Id)));
            }
            // The empty place is a decision link only if the stored forecast warned about it.
            if (causes.Exists(cause => cause.Kind == FurnaceFault) && warnedAboutPlace)
            {
                links.Add(new DecisionLink(EmptyApprenticePlaceLink, "", "", text.Line("link." + EmptyApprenticePlaceLink)));
                warnings.AddRange(forecast.Warnings.Where(warning => warning.Kind == NoApprentice));
            }

            string kind = HarmKind(causes);
            int days = Rules.HarmDays(risk, draw);
            string avoidability = Avoidability(state, resident, draw, links.Count > 0, allowed);
            state.Harms.Add(new HarmReadout(
                "e" + Digits.Of(state.NextEvent++), resident.Id, kind, text.Fill("harm.kind." + kind), days,
                text.Line("harm.line." + kind, ("name", resident.Name), ("days", Digits.Of(days))),
                risk, draw, text.Line("harm.risk", ("risk", Digits.Of(risk)), ("draw", Digits.Of(draw))), causes,
                links, avoidability, text.Line("avoidability." + avoidability), warnings));
        }
        state.WinterResolved = true;
    }

    /// <summary>The harm follows the cause that added the most. Of equal causes, heat comes first, then the Furnace, then frailty.</summary>
    private static string HarmKind(List<CauseReadout> causes)
    {
        int Points(string kind) => causes.Find(cause => cause.Kind == kind)?.Points ?? 0;
        int heat = Points(InsufficientHeat), furnace = Points(FurnaceFault), frailty = Points(Frailty);
        if (heat >= furnace && heat >= frailty) return "frostbite";
        return furnace >= frailty ? "smoke-sickness" : "winter-fever";
    }

    /// <summary>
    /// Replays one resident's winter under every other allowed allocation with the same draw, and says which of the
    /// four kinds of harm this was. Nothing here draws or changes the state.
    /// </summary>
    private static string Avoidability(
        State state, ResidentState resident, int draw, bool anyDecisionLink, List<(Heat[] Levels, bool PlaceFilled)> allowed)
    {
        if (!anyDecisionLink) return "unavoidable";
        int home = state.Households.IndexOf(state.HomeOf(resident));
        bool preventable = false;
        foreach ((Heat[] levels, bool placeFilled) in allowed)
        {
            if (draw <= Rules.Risk(resident.Frail, levels[home], placeFilled)) continue;
            preventable = true;
            if (LeavesNoOtherHouseholdCold(state, levels)) return "avoidable";
        }
        return preventable ? "shifted" : "forced";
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
    /// Every allocation the Sealing would have accepted: a heat level for each household within the budget and the
    /// warm places, with the apprentice place empty or, where somebody can hold it, filled. Who fills it does not
    /// change anyone's risk, so one filled case stands for them all.
    /// </summary>
    private static List<(Heat[] Levels, bool PlaceFilled)> AllowedAllocations(State state)
    {
        ScenarioData scenario = state.Scenario;
        bool canFill = state.AnyoneCanBeApprentice();
        var allowed = new List<(Heat[] Levels, bool PlaceFilled)>();
        var levels = new Heat[state.Households.Count];

        void Choose(int at, int cost, int warm)
        {
            if (at == levels.Length)
            {
                allowed.Add(((Heat[])levels.Clone(), false));
                if (canFill) allowed.Add(((Heat[])levels.Clone(), true));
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
