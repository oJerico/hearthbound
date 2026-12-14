using InheritTheWinter.Sim;

namespace InheritTheWinter.SimTests;

/// <summary>The forecast: each household's expected outcome and warnings, and whether a shortage is unavoidable.</summary>
public static class ForecastTests
{
    public static void TheBadWinterCannotKeepEveryHouseholdAdequate()
    {
        ForecastReadout forecast = Play.Start().Forecast();
        Check.That(forecast.ShortageUnavoidable, "five measures cannot pay for three households at two each");
        Check.Same("Heat is short. Keeping all 3 households at adequate heat would take 6 measures, and there are 5. At least one household must go cold.",
            forecast.ShortageLine, "the shortage line");
        Check.That(!forecast.Complete, "no household is set yet");
        Check.That(forecast.Households.All(one => one.Outcome == "not-set" && one.Members.Count == 0), "a household with no level has no forecast yet");
    }

    public static void ATownWithEnoughHeatHasNoUnavoidableShortage()
    {
        var town = new Town { Budget = 6 };
        town.Household(40, 30);
        town.Household(30);
        town.Household(30);
        ForecastReadout forecast = town.Start(1).Forecast();
        Check.That(!forecast.ShortageUnavoidable, "six measures pay for three households at two each");
        Check.Same("There is heat enough to keep every household at adequate heat.", forecast.ShortageLine, "the line");
    }

    /// <summary>The whole risk table, read back through the forecast: hardy and frail, at each level, with and without an apprentice.</summary>
    public static void RiskIsTheSumOfHeatFrailtyAndTheFurnace()
    {
        var town = new Town { Budget = 9, WarmPlaces = 2 };
        town.Household(40, 30);              // r1 Keeper, r2 engineer
        string[] pair = town.Household(30, 70); // r3 hardy, r4 frail by age
        string[] child = town.Household(25, 5); // r5 hardy, r6 frail by age
        Simulation sim = town.Start(1);
        Play.Heat(sim, "adequate,adequate,adequate");

        void Expect(string level, bool apprentice, int hardy, int frail, string frailCauses)
        {
            Play.Accepted(sim.SetHeat("h2", level), $"SetHeat h2 {level}");
            Play.Accepted(sim.AssignApprentice(apprentice ? "r5" : "none"), "AssignApprentice");
            HouseholdForecast home = sim.Forecast().Households[1];
            Check.Same(hardy, home.Members[0].Risk, $"hardy, {level}, apprentice {apprentice}");
            Check.Same(frail, home.Members[1].Risk, $"frail, {level}, apprentice {apprentice}");
            Check.Same(frailCauses, string.Join(",", home.Members[1].Causes.Select(cause => $"{cause.Kind}:{cause.Points}")), $"the frail resident's causes, {level}, apprentice {apprentice}");
            Check.Same(home.Members[1].Risk, home.Members[1].Causes.Sum(cause => cause.Points), "the causes add up to the risk");
        }

        Expect("cold", true, 35, 65, "insufficient-heat:50,frailty:15");
        Expect("adequate", true, 0, 25, "insufficient-heat:10,frailty:15");
        Expect("warm", true, 0, 15, "frailty:15");
        Expect("cold", false, 45, 75, "insufficient-heat:50,frailty:15,furnace-fault:10");
        Expect("adequate", false, 10, 35, "insufficient-heat:10,frailty:15,furnace-fault:10");
        Expect("warm", false, 10, 25, "frailty:15,furnace-fault:10");
        Check.That(pair.Length == 2 && child.Length == 2, "the town is as built");
    }

    public static void FrailtyComesFromAge()
    {
        var town = new Town { Budget = 20 };
        town.Household(40, 30);
        town.Household(5, 6, 64, 65);
        IReadOnlyList<ResidentReadout> residents = town.Start(1).Residents();
        Check.That(!residents[0].Frail && !residents[1].Frail, "adults of 40 and 30 are not frail");
        Check.That(residents[2].Frail, "a child of five is frail");
        Check.That(!residents[3].Frail, "a child of six is not");
        Check.That(!residents[4].Frail, "an adult of 64 is not");
        Check.That(residents[5].Frail, "an elder of 65 is frail");
    }

    public static void AHouseholdsOutcomeFollowsItsHighestRisk()
    {
        Simulation sim = Play.Start();
        Play.Heat(sim, "warm,cold,adequate");
        Play.Accepted(sim.AssignApprentice("r6"), "AssignApprentice r6");
        ForecastReadout forecast = sim.Forecast();
        Check.That(forecast.Complete, "every household has a level");

        HouseholdForecast brandt = forecast.Households[0];
        Check.Same("at-risk", brandt.Outcome, "warm, with one frail member");
        Check.Same(15, brandt.HighestRisk, "the frail member's risk");
        Check.Same("At risk this winter: 1 of 3. Anton Brandt is at the highest risk, 15 in 100.", brandt.Line, "the Brandt line");

        HouseholdForecast reyes = forecast.Households[1];
        Check.Same("in-danger", reyes.Outcome, "cold");
        Check.Same("In danger this winter: 3 of 3 at risk. Tomas Reyes is at the highest risk, 35 in 100.", reyes.Line, "the Reyes line: of equal risks the lower ID is named");

        Play.Accepted(sim.SetHeat("h3", "cold"), "SetHeat h3 cold");
        Play.Accepted(sim.SetHeat("h2", "adequate"), "SetHeat h2 adequate");
        HouseholdForecast safe = sim.Forecast().Households[1];
        Check.Same("safe", safe.Outcome, "adequate, hardy, with an apprentice at the Furnace");
        Check.Same("Nobody here is at risk this winter.", safe.Line, "the safe line");
        Check.Same(0, safe.Warnings.Count, "no warning for a safe household");
    }

    public static void TheForecastWarnsAboutEveryRiskAChoiceCouldRemove()
    {
        Simulation sim = Play.Start();
        Play.Heat(sim, "adequate,cold,warm");
        ForecastReadout forecast = sim.Forecast();

        WarningReadout frail = forecast.Households[0].Warnings.Single();
        Check.Same("frail-without-warm-place", frail.Kind, "a frail resident at adequate heat");
        Check.Same("r2", frail.Resident, "it names the resident");
        Check.Same("Anton Brandt, 70, is frail. Adequate heat still leaves a risk that a warm place beside the Furnace would remove.", frail.Line, "its line");

        WarningReadout cold = forecast.Households[1].Warnings.Single();
        Check.Same("cold-household", cold.Kind, "a cold household");
        Check.Same("h2", cold.Household, "it names the household");
        Check.Same("The Reyes household will be cold, and everyone in it risks harm from the cold.", cold.Line, "its line");

        Check.Same(0, forecast.Households[2].Warnings.Count, "a frail resident in the warm place needs no warning");

        WarningReadout place = forecast.Warnings.Single();
        Check.Same("no-apprentice", place.Kind, "the empty apprentice place");
        Check.Same("Tomas Reyes has no apprentice at the Furnace. A fault this winter would take longer to mend, and everyone would share the risk.", place.Line, "its line");

        Play.Accepted(sim.AssignApprentice("r6"), "AssignApprentice r6");
        Check.Same(0, sim.Forecast().Warnings.Count, "with an apprentice the warning goes");

        Play.Accepted(sim.SetHeat("h1", "cold"), "SetHeat h1 cold");
        Play.Accepted(sim.SetHeat("h2", "adequate"), "SetHeat h2 adequate");
        WarningReadout coldAndFrail = sim.Forecast().Households[0].Warnings.Single();
        Check.Same("The Brandt household will be cold, and everyone in it risks harm from the cold. The cold is most dangerous for the frail: Anton Brandt.", coldAndFrail.Line, "a cold household names its frail members");
    }

    public static void NoWarningAboutTheApprenticePlaceWhenNobodyCouldHoldIt()
    {
        var town = new Town { Budget = 4 };
        town.Household(40, 50);
        town.Household(10, 12);
        Simulation sim = town.Start(1);
        Check.Same(0, sim.Settlement().ApprenticeCandidates.Count, "nobody can hold the place");
        Play.Heat(sim, "adequate,adequate");
        ForecastReadout forecast = sim.Forecast();
        Check.Same(0, forecast.Warnings.Count, "so the empty place is not the player's omission, and there is no warning");
        Check.Same(10, forecast.Households[1].Members[0].Risk, "the risk from the Furnace is still shown");
    }
}
