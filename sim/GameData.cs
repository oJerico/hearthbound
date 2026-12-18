using System.Text.Json;

namespace InheritTheWinter.Sim;

/// <summary>One household as a starting state describes it.</summary>
internal sealed record HouseholdData(string Id, int Number, string Name, Heat? LastWinter);

/// <summary>A wish for a place beside the Furnace for a named member of the speaker’s household.</summary>
internal sealed record PlaceAmbition(string For, string Strength);

/// <summary>One resident as a starting state describes them. The Keeper has no loyalty to the Keeper.</summary>
internal sealed record ResidentData(
    string Id, int Number, string Name, int Age, string Household,
    IReadOnlyList<string> Traits, IReadOnlyList<string> Values, int? Loyalty, PlaceAmbition? Ambition = null)
{
    /// <summary>The resident's parents who live in the settlement, in the order the starting state names them. Blame can follow them.</summary>
    public IReadOnlyList<string> Parents { get; init; } = Array.Empty<string>();
}

/// <summary>
/// A harm from a winter before a starting state opens, told as the run would have recorded it: who was Keeper,
/// whom it befell, the heat their household had, and whether another choice at that Sealing would have prevented it.
/// It is an event with an ID, so memories and demands can cite it like any other.
/// </summary>
internal sealed record PastHarmData(
    string Event, int Year, string Keeper, string Resident, string Kind, string Household, Heat Level,
    int Risk, int Draw, string Avoidability);

/// <summary>
/// A memory a resident already holds when a starting state opens, of a harm from an earlier winter. At first hand
/// it is the resident's own memory. At second hand it is a family story they were told.
/// </summary>
internal sealed record MemoryData(string Holder, string Event, bool Secondhand);

/// <summary>
/// A promise that is already in the ledger when a starting state opens: one made, and perhaps judged, in a year
/// before the run. <see cref="Bound"/> is who answers for it now.
/// </summary>
internal sealed record PromiseData(
    string Id, string Maker, string Bound, string Origin, string Household, Heat Level,
    int Made, int Due, string State, int Settled, IReadOnlyList<string> Witnesses);

/// <summary>What a challenger offers the Hall: heat for one household next winter.</summary>
internal sealed record OfferData(string Id, string Household, Heat Level);

/// <summary>
/// A challenge for the office of Keeper that stands in a starting state's own year: who stands, who can vote, and
/// the public promises the challenger makes. If the challenger wins, the offers become the mandate.
/// </summary>
internal sealed record ChallengeData(string Challenger, IReadOnlyList<string> Voters, IReadOnlyList<OfferData> Offers);

/// <summary>A change of Keeper that happened before a starting state opens: the year it was decided and who held the office.</summary>
internal sealed record SuccessionData(int Year, string Old);

/// <summary>A hand-written starting state, read from <c>data/scenarios/</c>.</summary>
internal sealed record ScenarioData(
    string Id, string Title, string Intro, int Year,
    int HeatBudget, int CostCold, int CostAdequate, int CostWarm, int WarmPlaces,
    string Keeper, string FurnaceEngineer, string Apprentice,
    IReadOnlyList<HouseholdData> Households, IReadOnlyList<ResidentData> Residents, IReadOnlyList<TieData> Ties,
    RequestData? Request = null)
{
    /// <summary>The first year the Keeper sealed the doors. A state that does not say takes it to be its own year.</summary>
    public int KeeperSince { get; init; }

    /// <summary>The ledger as it stands when the state opens, in ID order.</summary>
    public IReadOnlyList<PromiseData> Promises { get; init; } = Array.Empty<PromiseData>();

    public ChallengeData? Challenge { get; init; }

    public SuccessionData? Succession { get; init; }

    /// <summary>Harms from winters before the state opens, in event ID order.</summary>
    public IReadOnlyList<PastHarmData> PastHarms { get; init; } = Array.Empty<PastHarmData>();

    /// <summary>The memories of those harms that residents hold when the state opens, in the order the memories take their IDs.</summary>
    public IReadOnlyList<MemoryData> Memories { get; init; } = Array.Empty<MemoryData>();

    public PastHarmData? PastHarm(string @event)
    {
        foreach (PastHarmData one in PastHarms)
        {
            if (one.Event == @event) return one;
        }
        return null;
    }

    public int Cost(Heat level) => level switch
    {
        Heat.Cold => CostCold,
        Heat.Adequate => CostAdequate,
        _ => CostWarm,
    };
}

/// <summary>
/// The kinds of memory a resident can hold, read from <c>data/memories.json</c>. Each has the loyalty it carries at
/// full strength: below zero it is held against the Keeper, above zero it is held in the Keeper's favour, and at
/// zero the resident remembers the event and blames nobody.
/// </summary>
internal sealed class MemoryTypes
{
    private readonly List<(string Id, int Loyalty)> types;

    public MemoryTypes(List<(string Id, int Loyalty)> types) => this.types = types;

    /// <summary>The loyalty a memory of this type carries at full strength.</summary>
    public int Loyalty(string type)
    {
        foreach ((string id, int loyalty) in types)
        {
            if (id == type) return loyalty;
        }
        throw new InvalidDataException($"data/memories.json has no memory type called {type}.");
    }
}

/// <summary>
/// The data files the simulation runs on: the text templates, the memory types and the starting states. They live in
/// <c>sim/data/</c> and are built into the library, so the browser page, the tests and the game read one copy.
/// </summary>
internal sealed class GameData
{
    /// <summary>The six values a resident can hold (docs/DESIGN.md section 3).</summary>
    public static readonly string[] Values = { "fairness", "loyalty", "safety", "freedom", "tradition", "merit" };

    private const string TemplatesFile = "data/templates.json";
    private const string MemoriesFile = "data/memories.json";
    private const string ScenarioFolder = "data/scenarios/";

    private static GameData? builtIn;

    /// <summary>
    /// <see cref="FromFiles"/> is the way in, and it checks everything first. The tests also build data by hand here,
    /// to show what a run does when its templates are missing.
    /// </summary>
    internal GameData(string version, Templates templates, MemoryTypes memories, IReadOnlyList<ScenarioData> scenarios)
    {
        Version = version;
        Templates = templates;
        Memories = memories;
        Scenarios = scenarios;
    }

    /// <summary>Changes whenever any data file changes. A run record made on other data is refused.</summary>
    public string Version { get; }

    public Templates Templates { get; }

    public MemoryTypes Memories { get; }

    /// <summary>Every starting state, in the order of their IDs.</summary>
    public IReadOnlyList<ScenarioData> Scenarios { get; }

    public ScenarioData? Scenario(string id)
    {
        foreach (ScenarioData one in Scenarios)
        {
            if (one.Id == id) return one;
        }
        return null;
    }

    /// <summary>The data built into the library.</summary>
    public static GameData BuiltIn => builtIn ??= FromFiles(BuiltInFiles());

    /// <summary>The built-in files as name and text. The tests start from these to make their own small states.</summary>
    public static List<(string Name, string Text)> BuiltInFiles()
    {
        var files = new List<(string Name, string Text)>();
        var library = typeof(GameData).Assembly;
        foreach (string resource in library.GetManifestResourceNames())
        {
            string name = resource.Replace('\\', '/');
            if (!name.StartsWith("data/", StringComparison.Ordinal)) continue;
            using Stream stream = library.GetManifestResourceStream(resource)!;
            using var reader = new StreamReader(stream);
            files.Add((name, reader.ReadToEnd()));
        }
        return files;
    }

    /// <summary>Reads and checks a set of data files. A mistake in a file stops here, with the file and the field named.</summary>
    public static GameData FromFiles(IReadOnlyList<(string Name, string Text)> files)
    {
        var ordered = new List<(string Name, string Text)>(files);
        ordered.Sort((left, right) => string.CompareOrdinal(left.Name, right.Name));

        Templates? templates = null;
        MemoryTypes? memories = null;
        var scenarios = new List<ScenarioData>();
        var fingerprint = new System.Text.StringBuilder();
        foreach ((string name, string raw) in ordered)
        {
            // A checkout on Windows may add carriage returns. They must not change the data version.
            string text = raw.Replace("\r", "");
            fingerprint.Append(name).Append('\n').Append(text).Append('\n');
            if (name == TemplatesFile)
            {
                templates = ReadTemplates(name, text);
            }
            else if (name == MemoriesFile)
            {
                memories = ReadMemoryTypes(name, text);
            }
            else if (name.StartsWith(ScenarioFolder, StringComparison.Ordinal))
            {
                ScenarioData scenario = ReadScenario(name, text);
                if (scenarios.Exists(other => other.Id == scenario.Id)) throw Wrong(name, $"the ID {scenario.Id} is used twice");
                scenarios.Add(scenario);
            }
            else
            {
                throw Wrong(name, "it is not the templates file, the memory types file or a starting state");
            }
        }
        if (templates is null) throw new InvalidDataException($"{TemplatesFile} is missing.");
        if (memories is null) throw new InvalidDataException($"{MemoriesFile} is missing.");
        scenarios.Sort((left, right) => string.CompareOrdinal(left.Id, right.Id));
        return new GameData(Fnv1a64.Hex(fingerprint.ToString()), templates, memories, scenarios);
    }

    private static Templates ReadTemplates(string file, string text)
    {
        using JsonDocument document = Parse(file, text);
        var byKey = new Dictionary<string, string>(StringComparer.Ordinal);
        var inFileOrder = new List<(string Key, string Template)>();
        foreach (JsonProperty one in document.RootElement.EnumerateObject())
        {
            if (one.Value.ValueKind != JsonValueKind.String) throw Wrong(file, $"{one.Name} must be text");
            if (!byKey.TryAdd(one.Name, one.Value.GetString()!)) throw Wrong(file, $"{one.Name} appears twice");
            inFileOrder.Add((one.Name, one.Value.GetString()!));
        }
        // Checked before any run can start: every template the simulation asks for is here and asks only for facts
        // it is given, so no line can fail in the middle of play.
        if (TemplateCatalogue.Mistake(inFileOrder) is string mistake) throw Wrong(file, mistake);
        return new Templates(byKey);
    }

    /// <summary>
    /// Checked before any run can start, as the templates are: every memory type the simulation asks for is here
    /// with a whole number, and the file holds no type the simulation never asks for.
    /// </summary>
    private static MemoryTypes ReadMemoryTypes(string file, string text)
    {
        using JsonDocument document = Parse(file, text);
        var types = new List<(string Id, int Loyalty)>();
        foreach (JsonProperty one in document.RootElement.EnumerateObject())
        {
            if (types.Exists(other => other.Id == one.Name)) throw Wrong(file, $"{one.Name} appears twice");
            if (!Bonds.MemoryTypeIds.Contains(one.Name)) throw Wrong(file, $"{one.Name} is not a memory type the simulation asks for");
            if (one.Value.ValueKind != JsonValueKind.Object) throw Wrong(file, $"{one.Name} must be an object with a loyalty");
            if (!one.Value.TryGetProperty("loyalty", out JsonElement loyalty) || loyalty.ValueKind != JsonValueKind.Number
                || !loyalty.TryGetInt32(out int points) || points < -Rules.MostLoyalty || points > Rules.MostLoyalty)
            {
                throw Wrong(file, $"{one.Name}: loyalty must be a whole number from -{Rules.MostLoyalty} to {Rules.MostLoyalty}");
            }
            types.Add((one.Name, points));
        }
        foreach (string id in Bonds.MemoryTypeIds)
        {
            if (!types.Exists(one => one.Id == id)) throw Wrong(file, $"the memory type {id} is missing");
        }
        return new MemoryTypes(types);
    }

    private static ScenarioData ReadScenario(string file, string text)
    {
        using JsonDocument document = Parse(file, text);
        JsonElement root = document.RootElement;
        JsonElement heat = Part(file, root, "heat", JsonValueKind.Object);
        JsonElement cost = Part(file, heat, "cost", JsonValueKind.Object);

        var households = new List<HouseholdData>();
        foreach (JsonElement one in Part(file, root, "households", JsonValueKind.Array).EnumerateArray())
        {
            string id = Words(file, one, "id");
            if (!Ids.TryNumber(id, 'h', out int number)) throw Wrong(file, $"household ID {id} must be h and a number, like h1");
            if (households.Exists(other => other.Id == id)) throw Wrong(file, $"household {id} appears twice");
            string last = Words(file, one, "lastWinter", allowEmpty: true);
            Heat? lastWinter = null;
            if (last != "")
            {
                if (!Names.TryLevel(last, out Heat level)) throw Wrong(file, $"household {id}: {last} is not a heat level");
                lastWinter = level;
            }
            households.Add(new HouseholdData(id, number, Words(file, one, "name"), lastWinter));
        }
        households.Sort((left, right) => left.Number.CompareTo(right.Number));

        var residents = new List<ResidentData>();
        foreach (JsonElement one in Part(file, root, "residents", JsonValueKind.Array).EnumerateArray())
        {
            string id = Words(file, one, "id");
            if (!Ids.TryNumber(id, 'r', out int number)) throw Wrong(file, $"resident ID {id} must be r and a number, like r1");
            if (residents.Exists(other => other.Id == id)) throw Wrong(file, $"resident {id} appears twice");
            string home = Words(file, one, "household");
            if (!households.Exists(household => household.Id == home)) throw Wrong(file, $"resident {id} lives in {home}, which is not a household");
            int age = Number(file, one, "age", 0, 120);
            List<string> traits = WordList(file, one, "traits");
            if (traits.Count != 3) throw Wrong(file, $"resident {id} needs exactly three traits");
            List<string> values = WordList(file, one, "values");
            if (values.Count > 2) throw Wrong(file, $"resident {id} has more than two values");
            foreach (string value in values)
            {
                if (Array.IndexOf(Values, value) < 0) throw Wrong(file, $"resident {id}: {value} is not one of the six values");
            }
            int? loyalty = one.TryGetProperty("loyalty", out _) ? Number(file, one, "loyalty", 0, 100) : null;
            PlaceAmbition? ambition = null;
            if (one.TryGetProperty("ambition", out JsonElement wish))
            {
                if (Words(file, wish, "kind") != Rules.Place) throw Wrong(file, $"resident {id}: only a place ambition is supported");
                string strength = Words(file, wish, "strength");
                if (strength is not (Rules.Strong or Rules.Weak)) throw Wrong(file, $"resident {id}: ambition strength must be strong or weak");
                ambition = new PlaceAmbition(Words(file, wish, "for"), strength);
            }
            residents.Add(new ResidentData(id, number, Words(file, one, "name"), age, home, traits, values, loyalty, ambition)
            {
                Parents = one.TryGetProperty("parents", out _) ? WordList(file, one, "parents") : new List<string>(),
            });
        }
        residents.Sort((left, right) => left.Number.CompareTo(right.Number));

        int year = Number(file, root, "year", 1, 1000);
        var scenario = new ScenarioData(
            Words(file, root, "id"), Words(file, root, "title"), Words(file, root, "intro"), year,
            Number(file, heat, "budget", 0, 10000),
            Number(file, cost, "cold", 0, 1000), Number(file, cost, "adequate", 0, 1000), Number(file, cost, "warm", 0, 1000),
            Number(file, heat, "warmPlaces", 0, 1000),
            Words(file, root, "keeper"), Words(file, root, "furnaceEngineer"), Words(file, root, "apprentice", allowEmpty: true),
            households, residents, ReadTies(file, root, residents), ReadRequest(file, root, residents))
        {
            KeeperSince = root.TryGetProperty("keeperSince", out _) ? Number(file, root, "keeperSince", 1, year) : year,
            Promises = ReadPromises(file, root, year, households, residents),
            Challenge = ReadChallenge(file, root, households, residents),
            Succession = ReadSuccession(file, root, residents),
            PastHarms = ReadPastHarms(file, root, year, households, residents),
        };
        scenario = scenario with { Memories = ReadMemories(file, root, scenario) };
        Check(file, scenario);
        return scenario;
    }

    /// <summary>
    /// Reads the promises already in the ledger. Each is a promise of heat, the one kind a starting state can
    /// carry, made in a year before the run. Its IDs run p1, p2 and on, so the run's own promises follow them.
    /// </summary>
    private static List<PromiseData> ReadPromises(
        string file, JsonElement root, int year, List<HouseholdData> households, List<ResidentData> people)
    {
        var promises = new List<PromiseData>();
        if (!root.TryGetProperty("promises", out _)) return promises;
        foreach (JsonElement one in Part(file, root, "promises", JsonValueKind.Array).EnumerateArray())
        {
            string id = Words(file, one, "id");
            if (id != "p" + Digits.Of(promises.Count + 1)) throw Wrong(file, $"promise {id} must be p{Digits.Of(promises.Count + 1)}: promises are numbered in order from p1");
            string maker = Words(file, one, "maker");
            if (!people.Exists(person => person.Id == maker)) throw Wrong(file, $"promise {id}: the maker, {maker}, is not a resident");
            string bound = one.TryGetProperty("bound", out _) ? Words(file, one, "bound") : maker;
            if (!people.Exists(person => person.Id == bound)) throw Wrong(file, $"promise {id}: {bound}, who answers for it, is not a resident");
            string origin = one.TryGetProperty("origin", out _) ? Words(file, one, "origin") : Reckoning.ByAnswer;
            if (origin is not (Reckoning.ByAnswer or Leadership.ByMatch or Leadership.ByMandate))
                throw Wrong(file, $"promise {id}: origin must be {Reckoning.ByAnswer}, {Leadership.ByMatch} or {Leadership.ByMandate}");
            string home = Words(file, one, "household");
            if (!households.Exists(household => household.Id == home)) throw Wrong(file, $"promise {id}: {home} is not a household");
            if (!Names.TryLevel(Words(file, one, "level"), out Heat level) || level == Heat.Cold)
                throw Wrong(file, $"promise {id}: a promise of heat names adequate or warm");
            int made = Number(file, one, "made", 1, 1000), due = Number(file, one, "due", 1, 1001);
            if (made >= year) throw Wrong(file, $"promise {id}: a promise in the starting ledger was made before year {Digits.Of(year)}");
            if (due <= made) throw Wrong(file, $"promise {id}: it comes due after the year it was made");
            string state = Words(file, one, "state");
            if (state is not (Reckoning.Open or Reckoning.Kept or Reckoning.Broken)) throw Wrong(file, $"promise {id}: state must be open, kept or broken");
            int settled = one.TryGetProperty("settled", out _) ? Number(file, one, "settled", 1, 1000) : 0;
            if (state == Reckoning.Open && (settled != 0 || due < year)) throw Wrong(file, $"promise {id}: an open promise is not settled and is not overdue");
            if (state != Reckoning.Open && (settled < made || settled >= year)) throw Wrong(file, $"promise {id}: a settled promise was settled between the year it was made and the year before this one");
            // Whoever was old enough to speak when it was made saw it made, the maker aside.
            List<string> witnesses = one.TryGetProperty("witnesses", out _)
                ? WordList(file, one, "witnesses")
                : people.Where(person => person.Id != maker && person.Age - (year - made) >= Rules.SpeakingAge).Select(person => person.Id).ToList();
            if (witnesses.Any(witness => !people.Exists(person => person.Id == witness)) || witnesses.Distinct(StringComparer.Ordinal).Count() != witnesses.Count)
                throw Wrong(file, $"promise {id}: the witnesses must be residents, each named once");
            promises.Add(new PromiseData(id, maker, bound, origin, home, level, made, due, state, settled, witnesses));
        }
        return promises;
    }

    /// <summary>
    /// Reads the harms of earlier winters. Each came of too little heat, the one kind a starting state can tell.
    /// Their IDs run e1, e2 and on, in the order of their years, so the run's own events follow them.
    /// </summary>
    private static List<PastHarmData> ReadPastHarms(
        string file, JsonElement root, int year, List<HouseholdData> households, List<ResidentData> people)
    {
        var harms = new List<PastHarmData>();
        if (!root.TryGetProperty("pastHarms", out _)) return harms;
        foreach (JsonElement one in Part(file, root, "pastHarms", JsonValueKind.Array).EnumerateArray())
        {
            string id = Words(file, one, "event");
            if (id != "e" + Digits.Of(harms.Count + 1)) throw Wrong(file, $"past harm {id} must be e{Digits.Of(harms.Count + 1)}: past harms are numbered in order from e1");
            int then = Number(file, one, "year", 1, 1000);
            if (then >= year) throw Wrong(file, $"past harm {id}: it happened before year {Digits.Of(year)}");
            if (harms.Count > 0 && then < harms[^1].Year) throw Wrong(file, $"past harm {id}: past harms are listed in the order of their years");
            string keeper = Words(file, one, "keeper");
            if (!people.Exists(person => person.Id == keeper)) throw Wrong(file, $"past harm {id}: the Keeper of that year, {keeper}, is not a resident");
            string resident = Words(file, one, "resident");
            ResidentData? victim = people.Find(person => person.Id == resident);
            if (victim is null) throw Wrong(file, $"past harm {id}: {resident} is not a resident");
            if (victim.Age - (year - then) < 0) throw Wrong(file, $"past harm {id}: {resident} was not yet born in year {Digits.Of(then)}");
            if (resident == keeper) throw Wrong(file, $"past harm {id}: the Keeper holds no memories, so a past harm befell somebody else");
            string home = Words(file, one, "household");
            if (!households.Exists(household => household.Id == home)) throw Wrong(file, $"past harm {id}: {home} is not a household");
            if (!Names.TryLevel(Words(file, one, "level"), out Heat level) || level == Heat.Warm)
                throw Wrong(file, $"past harm {id}: a harm from too little heat came at cold or adequate");
            int risk = Number(file, one, "risk", 1, Rules.DrawSides), draw = Number(file, one, "draw", 1, Rules.DrawSides);
            if (draw > risk) throw Wrong(file, $"past harm {id}: a harm happens when the draw is at or below the risk");
            string kind = Words(file, one, "kind");
            if (kind != Winter.Frostbite) throw Wrong(file, $"past harm {id}: a harm from too little heat is {Winter.Frostbite}");
            string avoidability = Words(file, one, "avoidability");
            if (avoidability is not (Winter.Avoidable or Winter.Shifted or Winter.Forced or Winter.Unavoidable))
                throw Wrong(file, $"past harm {id}: {avoidability} is not one of the four kinds of avoidability");
            harms.Add(new PastHarmData(id, then, keeper, resident, kind, home, level, risk, draw, avoidability));
        }
        return harms;
    }

    /// <summary>
    /// Reads the memories residents hold of the past harms. One resident holds one memory of one event. A memory at
    /// first hand needs a holder who was alive that winter. The Keeper holds none.
    /// </summary>
    private static List<MemoryData> ReadMemories(string file, JsonElement root, ScenarioData scenario)
    {
        var memories = new List<MemoryData>();
        if (!root.TryGetProperty("memories", out _)) return memories;
        foreach (JsonElement one in Part(file, root, "memories", JsonValueKind.Array).EnumerateArray())
        {
            string holder = Words(file, one, "holder"), @event = Words(file, one, "event");
            ResidentData? person = null;
            foreach (ResidentData resident in scenario.Residents)
            {
                if (resident.Id == holder) person = resident;
            }
            if (person is null) throw Wrong(file, $"memory of {@event}: the holder, {holder}, is not a resident");
            if (holder == scenario.Keeper) throw Wrong(file, $"memory of {@event}: the Keeper holds no memories");
            PastHarmData? past = scenario.PastHarm(@event);
            if (past is null) throw Wrong(file, $"memory of {@event}: it is not one of the past harms");
            if (memories.Exists(other => other.Holder == holder && other.Event == @event)) throw Wrong(file, $"{holder} holds two memories of {@event}");
            bool secondhand = one.TryGetProperty("secondhand", out JsonElement told) && told.ValueKind == JsonValueKind.True;
            if (one.TryGetProperty("secondhand", out told) && told.ValueKind is not (JsonValueKind.True or JsonValueKind.False))
                throw Wrong(file, $"memory of {@event}: secondhand must be true or false");
            if (!secondhand && person.Age - (scenario.Year - past.Year) < 0)
                throw Wrong(file, $"memory of {@event}: {holder} was not yet born, so the memory can only be secondhand");
            if (secondhand && holder == past.Resident) throw Wrong(file, $"memory of {@event}: {holder} is whom it befell, so the memory is their own");
            memories.Add(new MemoryData(holder, @event, secondhand));
        }
        return memories;
    }

    /// <summary>Reads the optional challenge for the office of Keeper: who stands, who can vote and what is offered.</summary>
    private static ChallengeData? ReadChallenge(string file, JsonElement root, List<HouseholdData> households, List<ResidentData> people)
    {
        if (!root.TryGetProperty("challenge", out JsonElement challenge)) return null;
        string keeper = Words(file, root, "keeper");
        string challenger = Words(file, challenge, "challenger");
        if (challenger == keeper || !people.Exists(person => person.Id == challenger && person.Age >= Rules.SpeakingAge))
            throw Wrong(file, "the challenger must be a resident old enough to speak, and not the Keeper");
        List<string> voters = WordList(file, challenge, "voters");
        if (!voters.Contains(keeper) || !voters.Contains(challenger) || voters.Distinct(StringComparer.Ordinal).Count() != voters.Count ||
            voters.Any(voter => !people.Exists(person => person.Id == voter && person.Age >= Rules.SpeakingAge)))
            throw Wrong(file, "challenge voters must be distinct residents old enough to speak, including the Keeper and the challenger");
        var offers = new List<OfferData>();
        foreach (JsonElement one in Part(file, challenge, "offers", JsonValueKind.Array).EnumerateArray())
        {
            string id = Words(file, one, "id");
            if (id != "o" + Digits.Of(offers.Count + 1)) throw Wrong(file, $"offer {id} must be o{Digits.Of(offers.Count + 1)}: offers are numbered in order from o1");
            string home = Words(file, one, "household");
            if (!households.Exists(household => household.Id == home)) throw Wrong(file, $"offer {id}: {home} is not a household");
            if (offers.Exists(other => other.Household == home)) throw Wrong(file, $"offer {id}: {home} already has an offer");
            if (!Names.TryLevel(Words(file, one, "level"), out Heat level) || level == Heat.Cold)
                throw Wrong(file, $"offer {id}: an offer of heat names adequate or warm");
            offers.Add(new OfferData(id, home, level));
        }
        if (offers.Count < 1 || offers.Count > Rules.MostOffers) throw Wrong(file, $"a challenge makes from one to {Digits.Of(Rules.MostOffers)} offers");
        if (!root.TryGetProperty("keeperSince", out _)) throw Wrong(file, "a state with a challenge says since which year the Keeper has held the office, as keeperSince");
        return new ChallengeData(challenger, voters, offers);
    }

    /// <summary>Reads the optional record of how the Keeper came to the office before this state opens.</summary>
    private static SuccessionData? ReadSuccession(string file, JsonElement root, List<ResidentData> people)
    {
        if (!root.TryGetProperty("succession", out JsonElement succession)) return null;
        string old = Words(file, succession, "old");
        if (old == Words(file, root, "keeper") || !people.Exists(person => person.Id == old))
            throw Wrong(file, "the former Keeper must be a resident, and not the Keeper");
        return new SuccessionData(Number(file, succession, "year", 1, 1000), old);
    }

    /// <summary>
    /// Reads the one-way ties between residents. A starting state may leave them out, and every pair it does not
    /// name stands at the middle of each dial.
    /// </summary>
    private static List<TieData> ReadTies(string file, JsonElement root, List<ResidentData> people)
    {
        var ties = new List<TieData>();
        if (!root.TryGetProperty("ties", out _)) return ties;
        foreach (JsonElement pair in Part(file, root, "ties", JsonValueKind.Array).EnumerateArray())
        {
            string from = Words(file, pair, "source"), to = Words(file, pair, "target");
            if (from == to || !people.Exists(r => r.Id == from) || !people.Exists(r => r.Id == to)
                || ties.Exists(t => t.From == from && t.To == to)) throw Wrong(file, "invalid or duplicate directed tie");
            ties.Add(new TieData(from, to, Number(file, pair, "affection", 0, 100), Number(file, pair, "trust", 0, 100), Number(file, pair, "respect", 0, 100)));
        }
        return ties;
    }

    /// <summary>Reads the optional admission request, its sponsor and who can vote on it.</summary>
    private static RequestData? ReadRequest(string file, JsonElement root, List<ResidentData> people)
    {
        if (!root.TryGetProperty("request", out JsonElement request)) return null;
        string id = Words(file, request, "id");
        if (!Ids.TryNumber(id, 'q', out _)) throw Wrong(file, "invalid request ID");
        string sponsor = Words(file, request, "sponsor");
        List<string> voters = WordList(file, request, "voters");
        if (!voters.Contains(sponsor) || !voters.Contains(Words(file, root, "keeper")) ||
            voters.Distinct(StringComparer.Ordinal).Count() != voters.Count ||
            voters.Any(v => !people.Exists(person => person.Id == v && person.Age >= Rules.SpeakingAge)))
            throw Wrong(file, "request voters must be distinct eligible residents including the Keeper and sponsor");
        // The ties moved out of the request in Part 4. A file that still keeps them there would lose them silently.
        if (request.TryGetProperty("ties", out _)) throw Wrong(file, "ties belong to the starting state, beside the residents, and not inside the request");
        return new RequestData(id, Words(file, request, "family"), sponsor, voters);
    }

    private static void Check(string file, ScenarioData scenario)
    {
        if (file != ScenarioFolder + scenario.Id + ".json") throw Wrong(file, $"the file name and the ID {scenario.Id} must match");
        if (scenario.Households.Count == 0) throw Wrong(file, "there are no households");
        foreach (HouseholdData household in scenario.Households)
        {
            if (!scenario.Residents.Any(resident => resident.Household == household.Id)) throw Wrong(file, $"household {household.Id} has no members");
        }
        ResidentData Find(string id, string role) =>
            scenario.Residents.FirstOrDefault(resident => resident.Id == id) ?? throw Wrong(file, $"the {role}, {id}, is not a resident");

        ResidentData keeper = Find(scenario.Keeper, "Keeper");
        ResidentData engineer = Find(scenario.FurnaceEngineer, "Furnace engineer");
        if (keeper.Id == engineer.Id) throw Wrong(file, "the Keeper cannot also be the Furnace engineer");
        foreach (ResidentData resident in scenario.Residents)
        {
            bool isKeeper = resident.Id == keeper.Id;
            if (isKeeper && scenario.Request?.Sponsor == resident.Id) throw Wrong(file, "the Keeper cannot sponsor their own hearing");
            if (resident.Ambition is PlaceAmbition wish)
            {
                if (isKeeper || resident.Age < Rules.SpeakingAge) throw Wrong(file, $"resident {resident.Id} cannot bring a place ambition");
                if (Find(wish.For, "ambition beneficiary").Household != resident.Household)
                    throw Wrong(file, $"resident {resident.Id}: a place ambition must name their own household member");
            }
            if (resident.Parents.Count > 2 || resident.Parents.Distinct(StringComparer.Ordinal).Count() != resident.Parents.Count)
                throw Wrong(file, $"resident {resident.Id} has at most two parents, each named once");
            foreach (string parent in resident.Parents)
            {
                // A parent is older than their child, so nobody can be their own ancestor.
                if (Find(parent, "parent of " + resident.Id).Age <= resident.Age) throw Wrong(file, $"resident {resident.Id}: a parent, {parent}, must be older than their child");
            }
            if (isKeeper && resident.Loyalty is not null) throw Wrong(file, $"the Keeper, {resident.Id}, has no loyalty to the Keeper");
            if (!isKeeper && resident.Loyalty is null) throw Wrong(file, $"resident {resident.Id} needs a loyalty from 0 to 100");
        }
        if (scenario.Apprentice != "")
        {
            ResidentData apprentice = Find(scenario.Apprentice, "apprentice");
            if (apprentice.Id == keeper.Id || apprentice.Id == engineer.Id || apprentice.Age < Rules.ApprenticeAge)
            {
                throw Wrong(file, $"the apprentice, {apprentice.Id}, cannot hold the place");
            }
        }
        if (scenario.CostCold > scenario.CostAdequate || scenario.CostAdequate > scenario.CostWarm)
        {
            throw Wrong(file, "cold must cost no more than adequate, and adequate no more than warm");
        }
        // The Sealing can always be finished: every household can at least be left cold.
        if (scenario.HeatBudget < scenario.CostCold * scenario.Households.Count)
        {
            throw Wrong(file, "the heat budget cannot keep every household even at cold");
        }
        // docs/DESIGN.md section 6: warm places are fewer than households in every scenario.
        if (scenario.WarmPlaces >= scenario.Households.Count) throw Wrong(file, "warm places must be fewer than households");

        if (scenario.Challenge is ChallengeData challenge)
        {
            // A mandate nobody could keep is no offer: together the offers must fit one winter's heat.
            int cost = 0, warm = 0;
            foreach (OfferData offer in challenge.Offers)
            {
                cost += scenario.Cost(offer.Level);
                if (offer.Level == Heat.Warm) warm++;
            }
            cost += scenario.CostCold * (scenario.Households.Count - challenge.Offers.Count);
            if (cost > scenario.HeatBudget || warm > scenario.WarmPlaces) throw Wrong(file, "the challenger's offers cannot all be kept in one winter");
        }
        if (scenario.Succession is SuccessionData succession && succession.Year != scenario.KeeperSince - 1)
            throw Wrong(file, "a succession is decided in the year before the new Keeper first seals the doors, so its year is keeperSince less one");
        foreach (PromiseData promise in scenario.Promises)
        {
            if (promise.Origin == Leadership.ByMandate && (promise.Maker != scenario.Keeper || scenario.Succession is null || promise.Made != scenario.Succession.Year))
                throw Wrong(file, $"promise {promise.Id}: a mandate promise is made by the Keeper in the year of the succession");
        }
    }

    private static JsonDocument Parse(string file, string text)
    {
        try
        {
            JsonDocument document = JsonDocument.Parse(text);
            if (document.RootElement.ValueKind == JsonValueKind.Object) return document;
            document.Dispose();
        }
        catch (JsonException problem)
        {
            throw Wrong(file, "it is not valid JSON: " + problem.Message);
        }
        throw Wrong(file, "it must be one JSON object");
    }

    private static JsonElement Part(string file, JsonElement inside, string name, JsonValueKind kind)
    {
        if (inside.ValueKind != JsonValueKind.Object || !inside.TryGetProperty(name, out JsonElement part) || part.ValueKind != kind)
        {
            throw Wrong(file, $"{name} is missing or of the wrong kind");
        }
        return part;
    }

    private static string Words(string file, JsonElement inside, string name, bool allowEmpty = false)
    {
        string text = Part(file, inside, name, JsonValueKind.String).GetString()!;
        if (text == "" && !allowEmpty) throw Wrong(file, $"{name} is empty");
        return text;
    }

    private static int Number(string file, JsonElement inside, string name, int least, int most)
    {
        JsonElement part = Part(file, inside, name, JsonValueKind.Number);
        if (!part.TryGetInt32(out int number) || number < least || number > most)
        {
            throw Wrong(file, $"{name} must be a whole number from {least} to {most}");
        }
        return number;
    }

    private static List<string> WordList(string file, JsonElement inside, string name)
    {
        var words = new List<string>();
        foreach (JsonElement one in Part(file, inside, name, JsonValueKind.Array).EnumerateArray())
        {
            if (one.ValueKind != JsonValueKind.String || one.GetString() == "") throw Wrong(file, $"{name} must hold words");
            words.Add(one.GetString()!);
        }
        return words;
    }

    private static InvalidDataException Wrong(string file, string what) => new($"{file}: {what}.");
}
