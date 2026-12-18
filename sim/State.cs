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
        Parents = data.Parents;
    }

    public string Id { get; }
    public string Name { get; }
    public int Age { get; }
    public string Household { get; }
    public IReadOnlyList<string> Traits { get; }
    public IReadOnlyList<string> Values { get; }

    /// <summary>The resident's parents who live in the settlement.</summary>
    public IReadOnlyList<string> Parents { get; }

    /// <summary>
    /// Where the resident stood toward the starting state's Keeper when the run began. Null for that Keeper, who
    /// has no loyalty to the Keeper. Loyalty now is this with everything since added on, which
    /// <see cref="Bonds.Loyalty"/> works out. Toward a later Keeper a resident starts from their trust in them.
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
        KeeperSince = scenario.KeeperSince;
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

        // The harms of earlier winters, as that winter's own run would have recorded them. They take the first event IDs.
        foreach (PastHarmData past in scenario.PastHarms)
        {
            Past.Add(new HarmFact(
                past.Event, past.Resident, past.Kind, Rules.HarmDays(past.Risk, past.Draw), past.Risk, past.Draw,
                new[] { new CauseFact(Winter.InsufficientHeat, past.Risk) },
                new[] { new LinkFact(Winter.HeatLevelLink, past.Household, Names.Of(past.Level)) },
                past.Avoidability, Array.Empty<WarningFact>()));
        }
        NextEvent = Past.Count + 1;

        // The ledger as the starting state hands it over: promises made, and perhaps judged, before the run.
        foreach (PromiseData promise in scenario.Promises)
        {
            Promises.Add(new PromiseFact(
                promise.Id, promise.Maker, Reckoning.Office, Reckoning.HouseholdOf(this, promise.Household, promise.Maker),
                Reckoning.HeatDemand, promise.Household, promise.Level, promise.Made, promise.Due, promise.Witnesses,
                promise.State, promise.Settled, "", promise.Origin, promise.Bound, ""));
        }
        NextPromise = Promises.Count + 1;
        if (scenario.Succession is SuccessionData succession)
        {
            Successions.Add(new SuccessionFact("", succession.Year, succession.Old, scenario.Keeper,
                Promises.Where(promise => promise.Origin == Leadership.ByMandate).Select(promise => promise.Id).ToList(),
                Promises.Where(promise => promise.Bound != promise.Maker).Select(promise => promise.Id).ToList()));
        }
    }

    public ScenarioData Scenario { get; }
    public int Seed { get; }
    public int Year { get; set; }
    public Phase Phase { get; set; }
    /// <summary>Who holds the office of Keeper now. It changes hands only at a succession.</summary>
    public string Keeper { get; set; }

    /// <summary>The first year the Keeper seals the doors.</summary>
    public int KeeperSince { get; set; }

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

    /// <summary>
    /// Harms from winters before the run, which the starting state tells. They never change. The winter report and
    /// the Chronicle are about the run's own years and pass them over.
    /// </summary>
    public List<HarmFact> Past { get; } = new();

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

    /// <summary>
    /// The promise ledger, in the order the promises were made. <see cref="Reckoning"/> and
    /// <see cref="Leadership"/> add to it.
    /// </summary>
    public List<PromiseFact> Promises { get; } = new();

    /// <summary>Every leadership vote held, in order.</summary>
    public List<ElectionFact> Elections { get; } = new();

    /// <summary>Every change of Keeper, in order, with any the starting state says came before the run.</summary>
    public List<SuccessionFact> Successions { get; } = new();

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

    /// <summary>The harm behind an event, from this run or from before it.</summary>
    public HarmFact? Harm(string @event) => Harms.Find(harm => harm.Event == @event) ?? Past.Find(harm => harm.Event == @event);

    /// <summary>
    /// Who was Keeper in a year: whoever sealed its doors. A year's own records say what was true in it, so they
    /// read this and not the Keeper of today, who may have taken the office since.
    /// </summary>
    public string KeeperOf(int year) => Sealings.Find(sealing => sealing.Year == year)?.Keeper ?? Keeper;

    /// <summary>Whether one resident descends from another, through the parents the starting state names.</summary>
    public bool Descends(string who, string from)
    {
        foreach (string parent in Resident(who)?.Parents ?? Array.Empty<string>())
        {
            if (parent == from || Descends(parent, from)) return true;
        }
        return false;
    }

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
        Line($"keeper {Keeper} since={Digits.Of(KeeperSince)}");
        Line($"heat budget={Digits.Of(Scenario.HeatBudget)} cold={Digits.Of(Scenario.CostCold)} adequate={Digits.Of(Scenario.CostAdequate)} warm={Digits.Of(Scenario.CostWarm)} warm-places={Digits.Of(Scenario.WarmPlaces)}");
        Line($"furnace-engineer {FurnaceEngineer}");
        Line($"apprentice held={Dash(Apprentice)} drafted={Dash(DraftApprentice)}");
        foreach (ResidentState one in Residents)
        {
            Line($"resident {one.Id} age={Digits.Of(one.Age)} household={one.Household} standing={Whole(Bonds.Standing(this, one))} loyalty={Whole(Bonds.Loyalty(this, one))} traits={Dash(string.Join(",", one.Traits))} values={Dash(string.Join(",", one.Values))}"
                + (one.Parents.Count > 0 ? $" parents={string.Join(",", one.Parents)}" : ""));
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
            foreach (Promises.Outlook one in forecast.Promises)
            {
                Line($"foresees {one.Promise} outcome={one.Outcome} given={Dash(Names.Of(one.Given))}"
                    + $" effects={Dash(string.Join(",", one.Effects.Select(effect => effect.Resident + ":" + Digits.Of(effect.Amount))))}");
            }
        }
        foreach (PastHarmData past in Scenario.PastHarms)
        {
            Line($"past {past.Event} year={Digits.Of(past.Year)} keeper={past.Keeper} resident={past.Resident} kind={past.Kind}"
                + $" household={past.Household} level={Names.Of(past.Level)} risk={Digits.Of(past.Risk)} draw={Digits.Of(past.Draw)} avoidability={past.Avoidability}");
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
                + $" secondhand={YesNo(memory.Secondhand)} made-right={YesNo(memory.MadeRight)}"
                + (memory.Landing == Bonds.OnPerson ? "" : $" landing={memory.Landing}"));
        }
        foreach (LoyaltyFact change in LoyaltyChanges)
        {
            Line($"loyalty-change resident={change.Resident} source={change.Source} kind={change.Kind} event={change.Event}"
                + $" year={Digits.Of(change.Year)} amount={Digits.Of(change.Amount)} household={Dash(change.Household)} level={Dash(Names.Of(change.Level))}"
                + $" other={Dash(change.Other)} other-level={Dash(Names.Of(change.OtherLevel))} item={Dash(change.Item)}"
                + $" toward={change.Toward} promise={Dash(change.Promise)}");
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
        // Only the ties a starting state names are written. Every other pair stands at the middle by rule.
        foreach (ResidentState from in Residents)
        {
            foreach (ResidentState to in Residents)
            {
                if (from == to || !Scenario.Ties.Any(tie => tie.From == from.Id && tie.To == to.Id)) continue;
                DialReadout tie = Ties.Dials(this, from.Id, to.Id);
                Line($"tie {from.Id} {to.Id} {Digits.Of(tie.Affection)} {Digits.Of(tie.Trust)} {Digits.Of(tie.Respect)}");
            }
        }
        if (Scenario.Request is RequestData request)
        {
            Line($"request {request.Id} sponsor={request.Sponsor} voters={string.Join(",", Residents.Where(voter => request.Voters.Contains(voter.Id)).Select(voter => voter.Id))}");
        }
        if (Scenario.Challenge is ChallengeData challenge)
        {
            Line($"challenge challenger={challenge.Challenger} voters={string.Join(",", Residents.Where(voter => challenge.Voters.Contains(voter.Id)).Select(voter => voter.Id))}");
            foreach (OfferData offer in challenge.Offers) Line($"offer {offer.Id} household={offer.Household} level={Names.Of(offer.Level)}");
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
                + $" state={promise.State} settled={Digits.Of(promise.YearSettled)} item={Dash(promise.Item)}"
                + $" origin={promise.Origin} bound={promise.Bound} offer={Dash(promise.Offer)}");
        }
        foreach (ElectionFact election in Elections)
        {
            Line($"election {Dash(election.Event)} year={Digits.Of(election.Year)} keeper={election.Keeper} challenger={election.Challenger} tenure={Digits.Of(election.Tenure)}");
            foreach (LeaderBallot ballot in election.Ballots)
            {
                Line($"leader-vote {ballot.Resident} role={ballot.Role} {Digits.Of(ballot.Loyalty)} {Digits.Of(ballot.Trust)} {Digits.Of(ballot.Tenure)}"
                    + $" offer={Dash(ballot.Offer)} {Digits.Of(ballot.OfferPoints)} {Belief(ballot.OfferBelief)}"
                    + $" match={Dash(ballot.Match)} {Digits.Of(ballot.MatchPoints)} {Belief(ballot.MatchBelief)} conflict={(ballot.MatchConflict ? 1 : 0)}"
                    + $" for-challenger={(ballot.ForChallenger ? 1 : 0)}");
            }
        }
        foreach (SuccessionFact succession in Successions)
        {
            Line($"succession {Dash(succession.Event)} year={Digits.Of(succession.Year)} old={succession.Old} new={succession.New}"
                + $" mandate={Dash(string.Join(",", succession.Mandate))} moved={Dash(string.Join(",", succession.Moved))}");
        }
        Line($"stream winter draws={Digits.Of(WinterDraws)}");
        Line($"counter event={Digits.Of(NextEvent)}");
        Line($"counter memory={Digits.Of(NextMemory)}");
        Line($"counter item={Digits.Of(NextItem)}");
        Line($"counter promise={Digits.Of(NextPromise)}");
        return text.ToString();
    }

    private static string Dash(string text) => text == "" ? "-" : text;

    private static string Belief(BeliefFact? belief) => belief is null ? "-"
        : $"{Digits.Of(belief.Trust)}/{Digits.Of(belief.Kept)}/{Digits.Of(belief.Broken)}/{Digits.Of(belief.Credibility)}";

    private static string Whole(int? number) => number is int value ? Digits.Of(value) : "-";

    private static string YesNo(bool yes) => yes ? "yes" : "no";
}
