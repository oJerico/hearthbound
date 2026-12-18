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
    int? Loyalty, bool Frail, AmbitionReadout? Ambition);

/// <summary>One resident's regard for another: the three one-way dials, each from 0 to 100.</summary>
public sealed record DialReadout(string Toward, int Affection, int Trust, int Respect);

/// <summary>A resident's wish, whom it is for and whether they intend to speak.</summary>
public sealed record AmbitionReadout(string Kind, string For, string Strength, string Line);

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
/// How one resident would answer what the draft asks of them. <see cref="Order"/> is <c>winter-work</c>, the
/// survival minimum that nobody refuses, or <c>apprentice-place</c>, which <see cref="CanRefuse"/> marks as an order
/// a resident can refuse. <see cref="Answer"/> is <c>gladly</c>, <c>grudgingly</c> or <c>refuses</c>.
/// <see cref="Loyalty"/> is their loyalty now, and <see cref="Outlook"/> is where it would stand once the doors
/// were sealed on this draft, before anyone knows the winter's harms. <see cref="Reason"/> is <c>loyal</c>,
/// <c>best-treated</c>, <c>keepers-own</c>, <c>expectation</c> or <c>standing</c>. <see cref="Demand"/> is
/// <c>heat</c> when <see cref="DemandLevel"/> for <see cref="DemandHousehold"/> would change the answer, and is
/// empty when the resident is glad or no heat would change it.
/// </summary>
public sealed record ComplianceReadout(
    string Resident, string Order, string OrderName, bool CanRefuse, string Answer, string AnswerName,
    int Loyalty, int Outlook, string Reason, string ReasonLine,
    string Demand, string DemandHousehold, string DemandLevel, string DemandLine, string Line);

/// <summary>
/// The forecast for the current draft, or the stored copy once the doors are sealed. It uses no dice:
/// it shows each resident's risk, never who will be harmed. <see cref="Compliance"/> has one entry for each
/// resident the Sealing asks something of, in ID order, and is empty until every household has a heat level.
/// </summary>
public sealed record ForecastReadout(
    bool Stored, bool Complete, bool ShortageUnavoidable, string ShortageLine,
    IReadOnlyList<HouseholdForecast> Households, IReadOnlyList<WarningReadout> Warnings,
    string ComplianceLine, IReadOnlyList<ComplianceReadout> Compliance)
{
    /// <summary>How many promises come due this winter and what the draft does to them. Empty when none comes due.</summary>
    public string PromisesLine { get; init; } = "";

    /// <summary>Each promise of heat that this winter's Sealing settles, in ledger order.</summary>
    public IReadOnlyList<PromiseForecast> Promises { get; init; } = Array.Empty<PromiseForecast>();
}

/// <summary>What settling a promise does to one resident's loyalty.</summary>
public sealed record PromiseEffect(string Resident, int Amount);

/// <summary>
/// A promise of heat that this winter's Sealing settles, under the current draft. <see cref="Outcome"/> is
/// <c>kept</c>, <c>broken</c> or <c>undecided</c> while <see cref="Household"/> has no heat level, and
/// <see cref="Given"/> is the level drafted for it. <see cref="PromiseLine"/> is the promise as the ledger has it,
/// <see cref="Line"/> says what the draft does to it, and <see cref="StakeLine"/> what keeping and breaking it
/// are worth. <see cref="Effects"/> are the loyalty changes this draft would bring through this promise. A
/// resident moved by several promises at once counts the heaviest kept and the heaviest broken, so the effects
/// listed across all promises add up to what sealing the doors would do.
/// </summary>
public sealed record PromiseForecast(
    string Promise, string Origin, string Household, string Level, string Given, string Outcome,
    string PromiseLine, string Line, string StakeLine, IReadOnlyList<PromiseEffect> Effects);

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
/// <c>memory</c>, <c>comparison</c>, <c>expectation</c>, <c>demand-granted</c>, <c>demand-refused</c>, or <c>limit</c>
/// when the sum fell outside 0 to 100. <see cref="Kind"/> says which memory type or which comparison.
/// <see cref="Event"/> is the event behind it and <see cref="Memory"/> the memory, where there is one.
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
    int Strength, bool Secondhand, bool MadeRight, int Loyalty, string Line)
{
    /// <summary>
    /// How far the blame reaches: <c>person</c>, <c>descendants</c> for the person and everyone descended from
    /// them, or <c>policy</c> for the way the heat was shared and no person at all. Only a family story lands
    /// anywhere but on the person.
    /// </summary>
    public string Landing { get; init; } = "person";
}

/// <summary>
/// One resident who stands behind a demand beside its speaker. <see cref="Ground"/> is <c>household</c> for a member
/// of the speaker's household and <c>shared-sealing</c> for a resident of another household that the same Sealing harmed.
/// </summary>
public sealed record BackerReadout(string Resident, string Ground, string Line);

/// <summary>
/// One demand brought to the Reckoning. <see cref="Demand"/> is <c>heat</c>, for <see cref="Household"/> at
/// <see cref="Level"/> or better in the winter of <see cref="DueYear"/>, or <c>apprentice-place</c>, to be filled by
/// the Sealing of that year. <see cref="Ground"/> is <c>the-choice</c> when another choice would have prevented a harm
/// behind it, <c>who-bore-it</c> when the cold could only have been moved, or <c>place</c> for an ambition.
/// An ambition has a lead event of its own, no harms and zero severity. <see cref="Harms"/> are the facts
/// behind it, and <see cref="Severity"/> is the longest of them in days. <see cref="Backing"/> counts the speaker
/// and the backers. <see cref="Slot"/> is 0 for a demand without a slot, and <see cref="SlotReason"/> is
/// <c>most-severe-unresolved</c>, <c>backing</c> or <c>no-slot-left</c>. <see cref="Answer"/> is empty until the
/// Keeper answers with <c>grant</c>, <c>promise</c> or <c>refuse</c>.
/// </summary>
public sealed record AgendaItemReadout(
    string Id, int Year, int Slot, string SlotReason, int Rank, string SlotLine,
    string Kind, string Demand, string Household, string Level, int DueYear, string DemandLine,
    string Ground, string Speaker, IReadOnlyList<BackerReadout> Backers, int Backing,
    int Severity, string LeadEvent, IReadOnlyList<HarmReadout> Harms,
    string Line, string Answer, string AnswerLine, string Promise);

/// <summary>
/// The Reckoning's agenda. <see cref="Items"/> hold a slot and come in slot order, the reserved slot first.
/// <see cref="WithoutSlot"/> are the eligible demands that got none, in ID order. <see cref="Set"/> is false until
/// the winter has passed. An empty agenda is allowed.
/// </summary>
public sealed record AgendaReadout(
    bool Set, int Year, int Slots, bool Closed, int Unanswered, string Line,
    IReadOnlyList<AgendaItemReadout> Items, IReadOnlyList<AgendaItemReadout> WithoutSlot)
{
    public IReadOnlyList<string> Notices { get; init; } = Array.Empty<string>();
}

/// <summary>
/// One promise in the ledger. <see cref="Kind"/> names what counts as keeping it: <c>heat</c> means
/// <see cref="Household"/> has <see cref="Level"/> or better in the winter of <see cref="YearDue"/>, and
/// <c>apprentice-place</c> means the place is held at the Sealing of that year. <see cref="State"/> is
/// <c>open</c>, <c>kept</c> or <c>broken</c>, and <see cref="YearSettled"/> is 0 while it is open.
/// <see cref="Origin"/> is <c>answer</c>, <c>hearing</c>, <c>match</c> or <c>mandate</c>, and <see cref="Offer"/>
/// is the challenger's offer a match or a mandate promise repeats. <see cref="Bound"/> is who answers for it now:
/// the maker, or the Keeper a promise that binds the office has passed to.
/// </summary>
public sealed record PromiseReadout(
    string Id, string Maker, string Binds, string BindsName, IReadOnlyList<string> Beneficiaries,
    string Kind, string Household, string Level, int YearMade, int YearDue, IReadOnlyList<string> Witnesses,
    string State, string StateName, int YearSettled, string Item, string Line)
{
    public string Origin { get; init; } = "";
    public string Bound { get; init; } = "";
    public string Offer { get; init; } = "";
}

/// <summary>
/// What a voter makes of somebody's word. <see cref="Credibility"/> is <see cref="Trust"/>, the voter's trust in
/// them, raised for each promise they answered for and kept where the voter could see, and lowered for each they
/// broke, kept within 0 to 100.
/// </summary>
public sealed record BeliefReadout(string Person, int Trust, int Kept, int Broken, int Credibility, string Line);

/// <summary>
/// One public promise a challenger makes: <see cref="Level"/> or better for <see cref="Household"/> in the winter
/// of <see cref="DueYear"/>. <see cref="Match"/> is the ledger entry by which the Keeper matched it, and is empty
/// until the Keeper does. <see cref="CanMatch"/> says whether <c>MakePromise</c> would accept a match now.
/// </summary>
public sealed record OfferReadout(
    string Id, string Household, string Level, int DueYear, string Match, bool CanMatch, string Line, string MatchLine)
{
    /// <summary>
    /// Empty unless a match of this offer is caught in a clash: more heat owed for that winter than can be given.
    /// On a matched offer it says the match counts for nothing. On an offer that can still be matched it says a
    /// match would. A client shows it as a warning, and shows a matched offer's again where the Reckoning is closed.
    /// </summary>
    public string ClashLine { get; init; } = "";
}

/// <summary>
/// One ballot in a leadership vote. <see cref="Role"/> is <c>keeper</c>, <c>challenger</c> or <c>voter</c>. Every
/// amount counts toward a change of Keeper when it is above zero. <see cref="Total"/> is
/// <see cref="Loyalty"/>, <see cref="Trust"/>, <see cref="Tenure"/> and <see cref="OfferPoints"/> added, less
/// <see cref="MatchPoints"/>. A voter votes for the challenger only when it is above zero.
/// </summary>
public sealed record LeaderBallotReadout(
    string Resident, string Role, int Loyalty, int Trust, int Tenure,
    string Offer, int OfferPoints, BeliefReadout? OfferBelief,
    string Match, int MatchPoints, BeliefReadout? MatchBelief, bool MatchConflict,
    int Total, bool ForChallenger, string Line);

/// <summary>
/// A challenge for the office of Keeper and, once the Reckoning has closed, the vote on it. <see cref="Held"/> is
/// false until then, and the ballots are empty. A tie leaves the Keeper in office.
/// </summary>
public sealed record LeadershipReadout(
    int Year, string Keeper, string Challenger, int Tenure, IReadOnlyList<string> Voters,
    string Line, string TenureLine, string ScoreLine, IReadOnlyList<OfferReadout> Offers,
    bool Held, bool KeeperStays, int ForKeeper, int ForChallenger, string Result,
    IReadOnlyList<LeaderBallotReadout> Ballots);

/// <summary>
/// The latest change of Keeper. <see cref="Year"/> is the year whose Reckoning decided it.
/// <see cref="Mandate"/> are the promises the new Keeper won the office on, and <see cref="Moved"/> the open
/// promises that bind the office and passed to the new Keeper with it. <see cref="ShortfallLine"/> is said in the
/// year of the change, and only when the mandate and everything else owed the coming winter cannot all be given.
/// </summary>
public sealed record SuccessionReadout(
    int Year, string OldKeeper, string NewKeeper, string Line, string MandateLine, string MovedLine,
    IReadOnlyList<PromiseReadout> Mandate, IReadOnlyList<PromiseReadout> Moved)
{
    public string ShortfallLine { get; init; } = "";
}

/// <summary>
/// The promise ledger: every promise, the ones that came due this year with how each was judged, and the ones
/// that are due at this meeting and still open. None of them takes an agenda slot.
/// </summary>
public sealed record LedgerReadout(
    string Line, string DueLine, IReadOnlyList<PromiseReadout> Promises,
    IReadOnlyList<PromiseReadout> Due, IReadOnlyList<PromiseReadout> Pending);

/// <summary>
/// One entry in the Chronicle. <see cref="Kind"/> is <c>sealing</c>, <c>apprentice</c>, <c>harm</c>,
/// <c>quiet-winter</c>, <c>demand</c> or <c>quiet-reckoning</c>. <see cref="Event"/> is the event behind it, where
/// there is one, and <see cref="Item"/> the agenda item. <see cref="People"/> are the residents involved, each
/// once, in the order the entry names them.
/// </summary>
public sealed record ChronicleEntry(int Year, string Kind, string Event, string Item, IReadOnlyList<string> People, string Line);

/// <summary>One year of the Chronicle, with who was Keeper at its Sealing.</summary>
public sealed record ChronicleYear(int Year, string Keeper, string Line, IReadOnlyList<ChronicleEntry> Entries);

/// <summary>
/// The Chronicle: the settlement's history, written by the simulation from what it recorded. A year is written
/// into it at the Turn of the year, when its Reckoning has closed, and the years come oldest first.
/// </summary>
public sealed record ChronicleReadout(string Line, IReadOnlyList<ChronicleYear> Years);

/// <summary>One accepted command, as the replay record keeps it.</summary>
public sealed record LoggedCommand(string Name, IReadOnlyList<string> Arguments);

/// <summary>One phase of a replay: the checksum the record holds beside the one the replay reached.</summary>
public sealed record ReplayPhase(int Year, string Phase, string PhaseName, string Recorded, string Replayed, bool Matches);

/// <summary>
/// The result of replaying a record on a fresh simulation. A record this build cannot run is refused with a reason.
/// A record it can run either matches after every phase or does not.
/// </summary>
public sealed record ReplayResult(bool Accepted, string Reason, bool Matches, string Line, IReadOnlyList<ReplayPhase> Phases);
