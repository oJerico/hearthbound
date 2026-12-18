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
/// empty when it concerns everyone. The last five fields are what its sentence needs. <see cref="Refuser"/> is the
/// resident drafted for the apprentice place who would refuse it, and is empty when the place was drafted empty.
/// <see cref="Unanswered"/> is the resident drafted for the apprentice place whose answer is not known yet, because
/// some household has no heat level. A draft is complete before the doors are sealed, so the stored forecast never has one.
/// </summary>
internal sealed record WarningFact(
    string Kind, string Household, string Resident, int Age, IReadOnlyList<string> Frail, string Engineer, string Refuser, string Unanswered);

/// <summary>What the forecast expected for one resident.</summary>
internal sealed record RiskFact(string Resident, int Risk, IReadOnlyList<CauseFact> Causes);

/// <summary>What the forecast expected for one household. A null level means none was set yet.</summary>
internal sealed record HouseholdForecastFact(
    string Household, Heat? Level, IReadOnlyList<RiskFact> Members, IReadOnlyList<WarningFact> Warnings);

/// <summary>
/// How one resident would answer what a draft asks of them (docs/CONTRACT.md, "Compliance"). <see cref="Answer"/> is
/// gladly, grudgingly or refuses. <see cref="Loyalty"/> is their loyalty as it stood, and <see cref="Outlook"/> is
/// where it would stand once the doors were sealed on this draft. <see cref="Reason"/> names what weighs most.
/// <see cref="Household"/> is their own and <see cref="Level"/> its drafted heat. For a comparison,
/// <see cref="Other"/> is the household compared with and <see cref="OtherLevel"/> its heat. For an expectation,
/// <see cref="OtherLevel"/> is what they expected. <see cref="Wanted"/> is the heat for their household that would
/// change their answer, and is null when no heat would.
/// </summary>
internal sealed record ComplianceFact(
    string Resident, string Order, string Answer, int Loyalty, int Outlook, string Reason,
    string Household, Heat Level, string Other, Heat? OtherLevel, Heat? Wanted);

/// <summary>
/// The forecast for one draft: the copy kept at the Sealing is one of these. <see cref="Compliance"/> is empty
/// until every household has a heat level.
/// </summary>
internal sealed record ForecastFact(
    bool Complete, bool ShortageUnavoidable, int Need, int Budget,
    IReadOnlyList<HouseholdForecastFact> Households, IReadOnlyList<WarningFact> Warnings,
    IReadOnlyList<ComplianceFact> Compliance);

/// <summary>A decision of the player's that added to a harm.</summary>
internal sealed record LinkFact(string Kind, string Household, string Level);

/// <summary>One harm and everything that explains it.</summary>
internal sealed record HarmFact(
    string Event, string Resident, string Kind, int Days, int Risk, int Draw,
    IReadOnlyList<CauseFact> Causes, IReadOnlyList<LinkFact> Links, string Avoidability,
    IReadOnlyList<WarningFact> Warnings);

/// <summary>The heat one household was given at one Sealing.</summary>
internal sealed record SealedHeat(string Household, Heat Level);

/// <summary>
/// The allocation fixed at one Sealing. It is the player's decision behind that winter's comparisons between
/// households, so it is an event with an ID like any other. It keeps who was Keeper and who was Furnace engineer,
/// every household's heat, who held the apprentice place, and who was given the place and refused it, so that the
/// Chronicle still says what was true in a later year.
/// </summary>
internal sealed record SealingFact(
    string Event, int Year, string Keeper, string Engineer, IReadOnlyList<SealedHeat> Levels, string Apprentice, string Refused);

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
/// household's or with what they expected, or the Keeper's answer to a demand they stood behind.
/// <see cref="Other"/> is the household compared with and is empty for an expectation, where
/// <see cref="OtherLevel"/> is the level they expected. For an answer, <see cref="Item"/> is the agenda item and the
/// household fields are empty.
/// </summary>
internal sealed record LoyaltyFact(
    string Resident, string Source, string Kind, string Event, int Year, int Amount,
    string Household, Heat? Level, string Other, Heat? OtherLevel, string Item);

/// <summary>
/// One resident who stands behind a demand beside its speaker, and on what ground. <see cref="Event"/> is the harm
/// to their own household that a backer from another household answers for, and is empty for a member of the
/// speaker's household.
/// </summary>
internal sealed record BackerFact(string Resident, string Ground, string Event);

/// <summary>
/// One demand brought to a Reckoning. <see cref="Demand"/> says what is asked for: heat for
/// <see cref="Household"/> at <see cref="Level"/> or better in the winter of <see cref="DueYear"/>, or the
/// apprentice place filled by the Sealing of that year. <see cref="Events"/> are the harms behind it, in the order
/// they were recorded, and <see cref="LeadEvent"/> is the longest of them, whose days are the
/// <see cref="Severity"/>. <see cref="Slot"/> is 0 for a demand that got no slot. <see cref="Answer"/> is empty
/// until the Keeper answers, and <see cref="Promise"/> is the ledger entry a promise made.
/// </summary>
internal sealed record AgendaItemFact(
    string Id, int Year, string Kind, string Demand, string Household, Heat? Level, int DueYear, string Ground,
    string Speaker, IReadOnlyList<BackerFact> Backers, IReadOnlyList<string> Events, string LeadEvent, int Severity,
    int Slot, string SlotReason, int Rank, string Answer, string Promise);

/// <summary>
/// One promise in the ledger (docs/CONTRACT.md, "Promise"). <see cref="Kind"/> names what counts as keeping it:
/// <see cref="Household"/> has <see cref="Level"/> or better in the winter of <see cref="YearDue"/>, or the
/// apprentice place is held at the Sealing of that year. <see cref="Item"/> is the agenda item it answered.
/// </summary>
internal sealed record PromiseFact(
    string Id, string Maker, string Binds, IReadOnlyList<string> Beneficiaries, string Kind, string Household, Heat? Level,
    int YearMade, int YearDue, IReadOnlyList<string> Witnesses, string State, int YearSettled, string Item);
