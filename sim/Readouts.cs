namespace InheritTheWinter.Sim;

// What a client gets back from the simulation (docs/CONTRACT.md). Every record here is a finished copy: holding one
// or reading it again never changes the simulation. Kinds, levels and phases are the contract's own names, such as
// "cold" or "insufficient-heat". An empty string means "none". A field called Line or Name is finished text built
// from the templates, and a client shows it as it is.

/// <summary>The answer to a command: accepted, or rejected with a reason. A rejected command has changed nothing.</summary>
public sealed record CommandResult(bool Accepted, string Reason, string Line)
{
    internal static readonly CommandResult Ok = new(true, "", "");
}

/// <summary>A starting state that <c>StartRun</c> can load.</summary>
public sealed record ScenarioReadout(string Id, string Title, int Year, string Intro);

/// <summary>The checksum taken when a phase finished.</summary>
public sealed record PhaseChecksum(int Year, string Phase, string Checksum);

public sealed record RunReadout(
    bool Started, string Scenario, string Title, string Intro, string RulesVersion, string DataVersion,
    int Seed, int Year, string Phase, string PhaseName, string Keeper,
    IReadOnlyList<PhaseChecksum> Checksums, bool Complete);

public sealed record HeatOption(string Level, string Name, int Cost);

public sealed record HouseholdHeat(string Household, string Level);

/// <summary>The heat there is to share out, and how it is shared in the draft or, once the doors are sealed, for good.</summary>
public sealed record SettlementReadout(
    int HeatBudget, int HeatUsed, int HeatLeft, IReadOnlyList<HeatOption> Levels,
    int WarmPlaces, int WarmPlacesUsed, bool Fixed, IReadOnlyList<HouseholdHeat> Allocation,
    string FurnaceEngineer, string Apprentice, IReadOnlyList<string> ApprenticeCandidates,
    string HeatLine, string WarmLine);

public sealed record HouseholdReadout(
    string Id, string Name, IReadOnlyList<string> Members,
    string Level, string LevelName, string LastWinter, string LastWinterName);

/// <summary>Loyalty is the resident's loyalty to the Keeper now. The Keeper has none, so theirs is null.</summary>
public sealed record ResidentReadout(
    string Id, string Name, int Age, string Household, string Post, string PostName,
    IReadOnlyList<string> Traits, IReadOnlyList<string> Values, IReadOnlyList<string> ValueNames,
    int? Loyalty, bool Frail);

/// <summary>One thing that added risk, with the points it added in the simulation's own sum.</summary>
public sealed record CauseReadout(string Kind, string Name, int Points);

/// <summary>What the forecast expects for one resident: their risk out of 100 and what it is made of.</summary>
public sealed record ResidentRisk(string Resident, int Risk, IReadOnlyList<CauseReadout> Causes);

/// <summary>A warning the forecast shows. It names a household, a resident, or neither when it concerns everyone.</summary>
public sealed record WarningReadout(string Kind, string Household, string Resident, string Line);

public sealed record HouseholdForecast(
    string Household, string Level, string Outcome, int HighestRisk, string Line,
    IReadOnlyList<ResidentRisk> Members, IReadOnlyList<WarningReadout> Warnings);

/// <summary>
/// The forecast for the current draft, or the stored copy once the doors are sealed. It uses no dice:
/// it shows each resident's risk, never who will be harmed.
/// </summary>
public sealed record ForecastReadout(
    bool Stored, bool Complete, bool ShortageUnavoidable, string ShortageLine,
    IReadOnlyList<HouseholdForecast> Households, IReadOnlyList<WarningReadout> Warnings);

/// <summary>A decision of the player's that added to a harm: a household's heat level, or the empty apprentice place.</summary>
public sealed record DecisionLink(string Kind, string Household, string Level, string Line);

/// <summary>One harm and everything that explains it.</summary>
public sealed record HarmReadout(
    string Event, string Resident, string Kind, string KindName, int Days, string Line,
    int Risk, int Draw, string RiskLine, IReadOnlyList<CauseReadout> Causes,
    IReadOnlyList<DecisionLink> DecisionLinks,
    string Avoidability, string AvoidabilityLine,
    IReadOnlyList<WarningReadout> Warnings);

public sealed record WinterReportReadout(
    bool Resolved, int Year, string Line, IReadOnlyList<HarmReadout> Harms, IReadOnlyList<string> Unharmed);

/// <summary>
/// One part of a resident's loyalty. <see cref="Source"/> is <c>standing</c> for where they stood when the run began,
/// <c>memory</c>, <c>comparison</c>, <c>expectation</c>, or <c>limit</c> when the sum fell outside 0 to 100.
/// <see cref="Kind"/> says which memory type or which comparison. <see cref="Event"/> is the event behind it and
/// <see cref="Memory"/> the memory, where there is one.
/// </summary>
public sealed record ContributionReadout(
    string Source, string SourceName, string Kind, string Event, int Year, string Memory, int Amount, string Line);

/// <summary>
/// Why a resident's loyalty stands where it does. The amounts of <see cref="Contributions"/> always add up to
/// <see cref="Total"/>. <see cref="Moved"/> is how far the total is from <see cref="Standing"/>, where the resident
/// stood when the run began. <see cref="Found"/> is false for a resident nobody knows, and
/// <see cref="HasLoyalty"/> is false for the Keeper, who has no loyalty to the Keeper.
/// </summary>
public sealed record WhyReadout(
    bool Found, string Resident, bool HasLoyalty, int Standing, int Total, int Moved, string Line,
    IReadOnlyList<ContributionReadout> Contributions);

/// <summary>
/// One memory a resident holds. <see cref="Victim"/> is whom the event befell. <see cref="About"/> is the person the
/// memory is held against, and is empty when the resident blames nobody. <see cref="Loyalty"/> is what the memory
/// adds to the resident's loyalty now: nothing once it is made right.
/// </summary>
public sealed record MemoryReadout(
    string Id, string Resident, int Year, string Event, string Type, string Victim, string About,
    int Strength, bool Secondhand, bool MadeRight, int Loyalty, string Line);

/// <summary>One accepted command, as the replay record keeps it.</summary>
public sealed record LoggedCommand(string Name, IReadOnlyList<string> Arguments);

/// <summary>One phase of a replay: the checksum the record holds beside the one the replay reached.</summary>
public sealed record ReplayPhase(int Year, string Phase, string PhaseName, string Recorded, string Replayed, bool Matches);

/// <summary>
/// The result of replaying a record on a fresh simulation. A record this build cannot run is refused with a reason.
/// A record it can run either matches after every phase or does not.
/// </summary>
public sealed record ReplayResult(bool Accepted, string Reason, bool Matches, string Line, IReadOnlyList<ReplayPhase> Phases);
