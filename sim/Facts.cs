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

/// <summary>
/// The allocation fixed at one Sealing. It is the player's decision behind that winter's comparisons between
/// households, so it is an event with an ID like any other.
/// </summary>
internal sealed record SealingFact(string Event, int Year);

/// <summary>
/// One memory one resident holds of one event. <see cref="Victim"/> is whom the event befell. <see cref="About"/>
/// is the person it is held against, and is empty when the holder blames nobody. <see cref="Weight"/> is the loyalty
/// its type carries at full strength, kept here so the memory still counts the same if the data is retuned later.
/// </summary>
internal sealed record MemoryFact(
    string Id, string Holder, string Type, int Year, string Event, string Victim, string About,
    int Weight, int Strength, bool Secondhand, bool MadeRight);

/// <summary>
/// A change to one resident's loyalty that is not a memory: how their household's winter compared with another
/// household's, or with what they expected. <see cref="Other"/> is the household compared with and is empty for an
/// expectation, where <see cref="OtherLevel"/> is the level they expected.
/// </summary>
internal sealed record LoyaltyFact(
    string Resident, string Source, string Kind, string Event, int Year, int Amount,
    string Household, Heat Level, string Other, Heat OtherLevel);
