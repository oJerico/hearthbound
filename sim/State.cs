using System.Text;

namespace InheritTheWinter.Sim;

internal sealed class ResidentState
{
    public ResidentState(ResidentData data)
    {
        Id = data.Id;
        Name = data.Name;
        Age = data.Age;
        Household = data.Household;
        Traits = data.Traits;
        Values = data.Values;
        StartingLoyalty = data.Loyalty;
        Ambition = data.Ambition;
    }

    public string Id { get; }
    public string Name { get; }
    public int Age { get; }
    public string Household { get; }
    public IReadOnlyList<string> Traits { get; }
    public IReadOnlyList<string> Values { get; }

    /// <summary>
    /// Where the resident stood when the run began. Null for the scenario's Keeper, who has no loyalty to the Keeper.
    /// Loyalty now is this with everything since added on, which <see cref="Bonds.Loyalty"/> works out.
    /// </summary>
    public int? StartingLoyalty { get; }
    public PlaceAmbition? Ambition { get; }
    public bool Frail => Rules.IsFrail(Age);
}

internal sealed class HouseholdState
{
    public HouseholdState(HouseholdData data, List<string> members)
    {
        Id = data.Id;
        Name = data.Name;
        Members = members;
        LastWinter = data.LastWinter;
    }

    public string Id { get; }
    public string Name { get; }

    /// <summary>Resident IDs, in ID order.</summary>
    public List<string> Members { get; }
    public Heat? LastWinter { get; }

    /// <summary>What the player has drafted for the coming winter. Null until they choose.</summary>
    public Heat? Draft { get; set; }

    /// <summary>What the winter is run on. Set when the doors are sealed.</summary>
    public Heat? Fixed { get; set; }
}

/// <summary>
/// Everything one run holds. Residents and households are kept in lists in ID order, and nothing here is ever
/// walked through in an order the simulation did not choose.
/// </summary>
internal sealed class State
{
    public State(ScenarioData scenario, int seed)
    {
        Scenario = scenario;
        Seed = seed;
        Year = scenario.Year;
        Phase = Phase.Sealing;
        Keeper = scenario.Keeper;
        FurnaceEngineer = scenario.FurnaceEngineer;
        Apprentice = scenario.Apprentice;
        DraftApprentice = scenario.Apprentice;
        foreach (ResidentData resident in scenario.Residents) Residents.Add(new ResidentState(resident));
        foreach (HouseholdData household in scenario.Households)
        {
            var members = new List<string>();
            foreach (ResidentState resident in Residents)
            {
                if (resident.Household == household.Id) members.Add(resident.Id);
            }
            Households.Add(new HouseholdState(household, members));
        }
    }

    public ScenarioData Scenario { get; }
    public int Seed { get; }
    public int Year { get; set; }
    public Phase Phase { get; set; }
    public string Keeper { get; }
    public string FurnaceEngineer { get; }

    /// <summary>Who holds the apprentice place, or the empty string. Set when the doors are sealed.</summary>
    public string Apprentice { get; set; }

    /// <summary>Who the player has drafted for the apprentice place, or the empty string.</summary>
    public string DraftApprentice { get; set; }

    public List<ResidentState> Residents { get; } = new();
    public List<HouseholdState> Households { get; } = new();

    /// <summary>The forecast as it stood when the doors were sealed, kept as facts.</summary>
    public ForecastFact? StoredForecast { get; set; }

    public bool WinterResolved { get; set; }
    public List<HarmFact> Harms { get; } = new();

    /// <summary>One for each Sealing the run has closed, in order.</summary>
    public List<SealingFact> Sealings { get; } = new();

    /// <summary>Every memory any resident holds, in the order they formed. Only <see cref="Bonds"/> adds to it.</summary>
    public List<MemoryFact> Memories { get; } = new();

    /// <summary>Every change to loyalty that is not a memory, in the order they were recorded. Only <see cref="Bonds"/> adds to it.</summary>
    public List<LoyaltyFact> LoyaltyChanges { get; } = new();

    /// <summary>
    /// Every demand brought to a Reckoning, with or without a slot, in ID order. Only <see cref="Reckoning"/> changes it.
    /// </summary>
    public List<AgendaItemFact> Agenda { get; } = new();

    /// <summary>The Keeper's optional admission proposal and the votes actually cast.</summary>
    public Motion? Motion { get; set; }

    /// <summary>The promise ledger, in the order the promises were made. Only <see cref="Reckoning"/> adds to it.</summary>
    public List<PromiseFact> Promises { get; } = new();

    /// <summary>The number the next event's ID will carry.</summary>
    public int NextEvent { get; set; } = 1;

    /// <summary>The number the next memory's ID will carry.</summary>
    public int NextMemory { get; set; } = 1;

    /// <summary>The number the next agenda item's ID will carry.</summary>
    public int NextItem { get; set; } = 1;

    /// <summary>The number the next promise's ID will carry.</summary>
    public int NextPromise { get; set; } = 1;

    /// <summary>How many draws the <c>winter</c> stream has given this run.</summary>
    public int WinterDraws { get; set; }

    public List<PhaseChecksum> Checksums { get; } = new();
    public List<LoggedCommand> Log { get; } = new();

    public ResidentState? Resident(string id) => Residents.Find(resident => resident.Id == id);

    public HouseholdState? Household(string id) => Households.Find(household => household.Id == id);

    public HouseholdState HomeOf(ResidentState resident) => Household(resident.Household)!;

    public HarmFact? Harm(string @event) => Harms.Find(harm => harm.Event == @event);

    /// <summary>An item of this year's agenda, with or without a slot.</summary>
    public AgendaItemFact? Item(string id) => Agenda.Find(item => item.Id == id && item.Year == Year);

    /// <summary>Heat drafted so far. A household with no level yet counts for nothing.</summary>
    public int DraftedHeat(HouseholdState? except = null)
    {
        int total = 0;
        foreach (HouseholdState household in Households)
        {
            if (household != except && household.Draft is Heat level) total += Scenario.Cost(level);
        }
        return total;
    }

    public int DraftedWarmPlaces(HouseholdState? except = null) =>
        Households.Count(household => household != except && household.Draft == Heat.Warm);

    /// <summary>Why a resident cannot hold the apprentice place, or the empty string when they can.</summary>
    public string ApprenticeBar(ResidentState resident)
    {
        if (resident.Id == Keeper) return "keeper";
        if (resident.Id == FurnaceEngineer) return "engineer";
        return resident.Age < Rules.ApprenticeAge ? "too-young" : "";
    }

    public bool AnyoneCanBeApprentice() => Residents.Exists(resident => ApprenticeBar(resident) == "");

    /// <summary>
    /// The state written out in one fixed form, for the checksum (docs/CONTRACT.md, "Replay record"): everything that
    /// can affect a later outcome, in ID order, with numbers in plain digits. Text made only for display is left out.
    /// </summary>
    public string CanonicalText()
    {
        var text = new StringBuilder();
        void Line(string line) => text.Append(line).Append('\n');

        Line("inherit-the-winter-state 1");
        Line($"scenario {Scenario.Id}");
        Line($"seed {Digits.Of(Seed)}");
        Line($"year {Digits.Of(Year)}");
        Line($"phase {Names.Of(Phase)}");
        Line($"keeper {Keeper}");
        Line($"heat budget={Digits.Of(Scenario.HeatBudget)} cold={Digits.Of(Scenario.CostCold)} adequate={Digits.Of(Scenario.CostAdequate)} warm={Digits.Of(Scenario.CostWarm)} warm-places={Digits.Of(Scenario.WarmPlaces)}");
        Line($"furnace-engineer {FurnaceEngineer}");
        Line($"apprentice held={Dash(Apprentice)} drafted={Dash(DraftApprentice)}");
        foreach (ResidentState one in Residents)
        {
            Line($"resident {one.Id} age={Digits.Of(one.Age)} household={one.Household} standing={Whole(one.StartingLoyalty)} loyalty={Whole(Bonds.Loyalty(this, one))} traits={Dash(string.Join(",", one.Traits))} values={Dash(string.Join(",", one.Values))}");
            if (one.Ambition is PlaceAmbition wish)
                Line($"ambition {one.Id} place for={wish.For} strength={wish.Strength}");
        }
        foreach (HouseholdState one in Households)
        {
            Line($"household {one.Id} members={string.Join(",", one.Members)} last={Dash(Names.Of(one.LastWinter))} drafted={Dash(Names.Of(one.Draft))} fixed={Dash(Names.Of(one.Fixed))}");
        }
        if (StoredForecast is ForecastFact forecast)
        {
            Line($"forecast shortage-unavoidable={(forecast.ShortageUnavoidable ? "yes" : "no")}");
            foreach (HouseholdForecastFact household in forecast.Households)
            {
                foreach (WarningFact warning in household.Warnings) Line($"warned {warning.Kind} household={Dash(warning.Household)} resident={Dash(warning.Resident)}");
            }
            foreach (WarningFact warning in forecast.Warnings) Line($"warned {warning.Kind} household={Dash(warning.Household)} resident={Dash(warning.Resident)} refuser={Dash(warning.Refuser)}");
            foreach (ComplianceFact one in forecast.Compliance)
            {
                Line($"complies {one.Resident} order={one.Order} answer={one.Answer} loyalty={Digits.Of(one.Loyalty)} outlook={Digits.Of(one.Outlook)}"
                    + $" reason={one.Reason} household={one.Household} level={Names.Of(one.Level)} other={Dash(one.Other)}"
                    + $" other-level={Dash(Names.Of(one.OtherLevel))} wanted={Dash(Names.Of(one.Wanted))}");
            }
        }
        Line($"winter resolved={(WinterResolved ? "yes" : "no")}");
        foreach (HarmFact harm in Harms)
        {
            Line($"harm {harm.Event} resident={harm.Resident} kind={harm.Kind} days={Digits.Of(harm.Days)} risk={Digits.Of(harm.Risk)} draw={Digits.Of(harm.Draw)}"
                + $" causes={string.Join(",", harm.Causes.Select(cause => cause.Kind + ":" + Digits.Of(cause.Points)))}"
                + $" links={Dash(string.Join(",", harm.Links.Select(link => link.Kind)))}"
                + $" avoidability={harm.Avoidability}"
                + $" warned={Dash(string.Join(",", harm.Warnings.Select(warning => warning.Kind)))}");
        }
        foreach (SealingFact sealing in Sealings)
        {
            Line($"sealing {sealing.Event} year={Digits.Of(sealing.Year)} keeper={sealing.Keeper} engineer={sealing.Engineer}"
                + $" levels={string.Join(",", sealing.Levels.Select(one => one.Household + ":" + Names.Of(one.Level)))}"
                + $" apprentice={Dash(sealing.Apprentice)} refused={Dash(sealing.Refused)}");
        }
        foreach (MemoryFact memory in Memories)
        {
            Line($"memory {memory.Id} holder={memory.Holder} type={memory.Type} year={Digits.Of(memory.Year)} event={memory.Event}"
                + $" victim={memory.Victim} about={Dash(memory.About)} weight={Digits.Of(memory.Weight)} strength={Digits.Of(memory.Strength)}"
                + $" secondhand={YesNo(memory.Secondhand)} made-right={YesNo(memory.MadeRight)}");
        }
        foreach (LoyaltyFact change in LoyaltyChanges)
        {
            Line($"loyalty-change resident={change.Resident} source={change.Source} kind={change.Kind} event={change.Event}"
                + $" year={Digits.Of(change.Year)} amount={Digits.Of(change.Amount)} household={Dash(change.Household)} level={Dash(Names.Of(change.Level))}"
                + $" other={Dash(change.Other)} other-level={Dash(Names.Of(change.OtherLevel))} item={Dash(change.Item)}");
        }
        foreach (AgendaItemFact item in Agenda)
        {
            Line($"item {item.Id} year={Digits.Of(item.Year)} kind={item.Kind} demand={item.Demand} household={Dash(item.Household)}"
                + $" level={Dash(Names.Of(item.Level))} due={Digits.Of(item.DueYear)} ground={item.Ground} speaker={item.Speaker}"
                + $" backers={Dash(string.Join(",", item.Backers.Select(backer => backer.Resident + ":" + backer.Ground + ":" + Dash(backer.Event))))}"
                + $" events={string.Join(",", item.Events)} lead={item.LeadEvent} severity={Digits.Of(item.Severity)}"
                + $" slot={Digits.Of(item.Slot)} reason={item.SlotReason} rank={Digits.Of(item.Rank)}"
                + $" answer={Dash(item.Answer)} promise={Dash(item.Promise)}");
        }
        if (Scenario.Request is RequestData request)
        {
            Line($"request {request.Id} sponsor={request.Sponsor}");
            foreach (ResidentState voter in Residents)
            {
                if (request.Voters.Contains(voter.Id)) Line($"voter {voter.Id}");
                foreach (ResidentState other in Residents)
                {
                    if (voter == other) continue;
                    DialReadout tie = Admissions.Dials(this, voter.Id, other.Id);
                    Line($"tie {voter.Id} {other.Id} {Digits.Of(tie.Affection)} {Digits.Of(tie.Trust)} {Digits.Of(tie.Respect)}");
                }
            }
        }
        if (Motion is Motion motion)
        {
            Line($"proposal {motion.Id} year={Digits.Of(motion.Year)} slot={Digits.Of(motion.Slot)} event={motion.Event}");
            foreach (Ballot vote in motion.Ballots)
                Line($"vote {vote.Resident} {Digits.Of(vote.Loyalty)} {Digits.Of(vote.Trust)} {Digits.Of(vote.Heat)} {Digits.Of(vote.Values)} {Digits.Of(vote.Ambition)}"
                    + $" item={Dash(vote.Item)} answer={Dash(vote.Answer)} support={Digits.Of(vote.Support)} credibility={Digits.Of(vote.Credibility)}"
                    + $" conflict={(vote.Conflict ? 1 : 0)} keeper={(vote.KeeperChoice.HasValue ? 1 : 0)} yes={(vote.Yes ? 1 : 0)}");
        }
        foreach (PromiseFact promise in Promises)
        {
            Line($"promise {promise.Id} maker={promise.Maker} binds={promise.Binds} beneficiaries={Dash(string.Join(",", promise.Beneficiaries))}"
                + $" kind={promise.Kind} household={Dash(promise.Household)} level={Dash(Names.Of(promise.Level))}"
                + $" made={Digits.Of(promise.YearMade)} due={Digits.Of(promise.YearDue)} witnesses={Dash(string.Join(",", promise.Witnesses))}"
                + $" state={promise.State} settled={Digits.Of(promise.YearSettled)} item={Dash(promise.Item)}");
        }
        Line($"stream winter draws={Digits.Of(WinterDraws)}");
        Line($"counter event={Digits.Of(NextEvent)}");
        Line($"counter memory={Digits.Of(NextMemory)}");
        Line($"counter item={Digits.Of(NextItem)}");
        Line($"counter promise={Digits.Of(NextPromise)}");
        return text.ToString();
    }

    private static string Dash(string text) => text == "" ? "-" : text;

    private static string Whole(int? number) => number is int value ? Digits.Of(value) : "-";

    private static string YesNo(bool yes) => yes ? "yes" : "no";
}
