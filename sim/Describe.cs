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
        return new ForecastReadout(
            stored, forecast.Complete, forecast.ShortageUnavoidable, shortageLine, households, Warnings(state, text, forecast.Warnings));
    }

    public static HarmReadout Harm(State state, Templates text, HarmFact harm)
    {
        var links = new List<DecisionLink>();
        foreach (LinkFact link in harm.Links)
        {
            string line = link.Kind == Winter.HeatLevelLink
                ? text.Line("link." + link.Kind,
                    ("household", HouseholdName(text, state.Household(link.Household)!)), ("level", text.Fill("level." + link.Level)))
                : text.Line("link." + link.Kind);
            links.Add(new DecisionLink(link.Kind, link.Household, link.Level, line));
        }
        return new HarmReadout(
            harm.Event, harm.Resident, harm.Kind, text.Fill("harm.kind." + harm.Kind), harm.Days,
            text.Line("harm.line." + harm.Kind, ("name", state.Resident(harm.Resident)!.Name), ("days", Digits.Of(harm.Days))),
            harm.Risk, harm.Draw, text.Line("harm.risk", ("risk", Digits.Of(harm.Risk)), ("draw", Digits.Of(harm.Draw))),
            Causes(text, harm.Causes), links, harm.Avoidability, text.Line("avoidability." + harm.Avoidability),
            Warnings(state, text, harm.Warnings));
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
                return text.Line("warning." + Winter.NoApprentice, ("engineer", state.Resident(warning.Engineer)!.Name));
        }
    }
}
