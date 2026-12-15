namespace InheritTheWinter.Sim;

// What the simulation records. A fact holds IDs, kinds and whole numbers, and never a sentence. The rules write
// facts, the checksum is taken over facts, and a readout builds its sentences from them when a client asks
// (Describe.cs). So a screen can be reworded without touching a rule, and a command never needs a template.
//
// A fact also holds whatever its sentence needs that could change later, such as an age, so that the sentence still
// says what was true when the fact was recorded. Names are read from the resident by ID, because an ID never changes
// hands.

/// <summary>One thing that added risk, with the points it added in the simulation's own sum.</summary>
internal sealed record CauseFact(string Kind, int Points);

/// <summary>
/// A warning the forecast showed. <see cref="Household"/> and <see cref="Resident"/> say whom it concerns and are
/// empty when it concerns everyone. The last three fields are what its sentence needs.
/// </summary>
internal sealed record WarningFact(
    string Kind, string Household, string Resident, int Age, IReadOnlyList<string> Frail, string Engineer);

/// <summary>What the forecast expected for one resident.</summary>
internal sealed record RiskFact(string Resident, int Risk, IReadOnlyList<CauseFact> Causes);

/// <summary>What the forecast expected for one household. A null level means none was set yet.</summary>
internal sealed record HouseholdForecastFact(
    string Household, Heat? Level, IReadOnlyList<RiskFact> Members, IReadOnlyList<WarningFact> Warnings);

/// <summary>The forecast for one draft: the copy kept at the Sealing is one of these.</summary>
internal sealed record ForecastFact(
    bool Complete, bool ShortageUnavoidable, int Need, int Budget,
    IReadOnlyList<HouseholdForecastFact> Households, IReadOnlyList<WarningFact> Warnings);

/// <summary>A decision of the player's that added to a harm.</summary>
internal sealed record LinkFact(string Kind, string Household, string Level);

/// <summary>One harm and everything that explains it.</summary>
internal sealed record HarmFact(
    string Event, string Resident, string Kind, int Days, int Risk, int Draw,
    IReadOnlyList<CauseFact> Causes, IReadOnlyList<LinkFact> Links, string Avoidability,
    IReadOnlyList<WarningFact> Warnings);
