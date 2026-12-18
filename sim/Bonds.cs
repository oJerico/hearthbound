namespace InheritTheWinter.Sim;

/// <summary>
/// What residents remember and what it does to their loyalty to the Keeper (docs/CONTRACT.md, "Loyalty change").
/// <para>Loyalty is never stored. It is where the resident stood when the run began, with every memory they hold and
/// every recorded change added on, kept within 0 to 100. So the parts the Why panel lists cannot disagree with the
/// total: the total is those parts, added.</para>
/// <para>Everything here works in facts. No sentence is built in this file.</para>
/// </summary>
internal static class Bonds
{
    /// <summary>
    /// One part of a resident's loyalty, as the Why readout lists it. It is worked out when asked for and never
    /// stored. A part comes from a memory, from a recorded change, or from neither: where the resident stood at the
    /// start, and the limit.
    /// </summary>
    public sealed record Share(string Source, string Kind, string Event, int Year, int Amount, MemoryFact? Memory, LoyaltyFact? Change);

    // Memory types. The avoidability of the harm is the second half of the name, so a type is "own-harm.avoidable".
    public const string OwnHarm = "own-harm";
    public const string KinHarm = "kin-harm";

    /// <summary>A harm the holder knows only as their family tells it.</summary>
    public const string FamilyStory = "family-story";

    // Where a memory's blame lands (docs/DESIGN.md section 3, "Inheritance").
    public const string OnPerson = "person";
    public const string OnDescendants = "descendants";
    public const string OnPolicy = "policy";

    /// <summary>Every memory type the simulation can form. <c>data/memories.json</c> must hold exactly these.</summary>
    public static readonly IReadOnlyList<string> MemoryTypeIds = new[]
    {
        OwnHarm + "." + Winter.Avoidable, OwnHarm + "." + Winter.Shifted, OwnHarm + "." + Winter.Forced, OwnHarm + "." + Winter.Unavoidable,
        KinHarm + "." + Winter.Avoidable, KinHarm + "." + Winter.Shifted, KinHarm + "." + Winter.Forced, KinHarm + "." + Winter.Unavoidable,
        FamilyStory + "." + Winter.Avoidable, FamilyStory + "." + Winter.Shifted, FamilyStory + "." + Winter.Forced, FamilyStory + "." + Winter.Unavoidable,
    };

    // The sources a part of a resident's loyalty can have.
    public const string StandingSource = "standing";
    public const string Memory = "memory";
    public const string Comparison = "comparison";
    public const string Expectation = "expectation";
    public const string Limit = "limit";
    public const string DemandGranted = "demand-granted";
    public const string DemandRefused = "demand-refused";

    // The two comparisons a household makes (docs/DESIGN.md section 3).
    public const string BestTreated = "best-treated";
    public const string KeepersOwn = "keepers-own";

    /// <summary>
    /// What the winter leaves behind, recorded as soon as it has run: a memory of each harm for the resident it
    /// befell and for their household, and what each household makes of its heat beside the others' and beside what
    /// it expected. The Keeper holds no memories and has no loyalty to the Keeper, so the Keeper is passed over.
    /// </summary>
    public static void AfterWinter(State state, IReadOnlyList<HarmFact> harms, MemoryTypes types)
    {
        foreach (HarmFact harm in harms)
        {
            ResidentState victim = state.Resident(harm.Resident)!;
            // A harm the Keeper could have prevented is held against the Keeper. The others are remembered and blamed on nobody.
            string about = harm.Avoidability is Winter.Avoidable or Winter.Shifted ? state.Keeper : "";
            foreach (string member in state.HomeOf(victim).Members)
            {
                if (member == state.Keeper) continue;
                string type = (member == victim.Id ? OwnHarm : KinHarm) + "." + harm.Avoidability;
                Remember(state, member, type, harm.Event, victim.Id, about, types.Loyalty(type));
            }
        }

        string sealing = state.Sealings[^1].Event;
        var levels = new List<Heat>(state.Households.Count);
        foreach (HouseholdState home in state.Households) levels.Add(home.Fixed!.Value);
        foreach (HouseholdState home in state.Households)
        {
            List<SealingChange> changes = SealingChanges(state, home, levels);
            foreach (string member in home.Members)
            {
                if (member == state.Keeper) continue;
                foreach (SealingChange change in changes)
                {
                    Change(state, member, change.Source, change.Kind, sealing, change.Amount, home.Id, home.Fixed, change.Other, change.OtherLevel, "", "");
                }
            }
        }
    }

    /// <summary>
    /// Where the blame of a family story lands, by the values of whoever carries it. Tradition or Loyalty holds it
    /// against the person and everyone descended from them. Fairness holds it against the person only. Safety holds
    /// it against the policy and against no person. The first of the holder's values that says decides, and a
    /// holder with none of the four blames the person only.
    /// </summary>
    public static string Landing(IReadOnlyList<string> values)
    {
        foreach (string value in values)
        {
            if (value is "tradition" or "loyalty") return OnDescendants;
            if (value == "fairness") return OnPerson;
            if (value == "safety") return OnPolicy;
        }
        return OnPerson;
    }

    /// <summary>
    /// Gives the residents the memories the starting state says they already hold, of harms from earlier winters.
    /// A memory at first hand is what that winter's own run would have left. A family story is the same harm told
    /// on: it has half the strength, is marked secondhand, and its blame lands where its holder's values put it.
    /// A harm nobody could have prevented is blamed on nobody, however it is told.
    /// </summary>
    public static void Inherit(State state, MemoryTypes types)
    {
        foreach (MemoryData told in state.Scenario.Memories)
        {
            PastHarmData past = state.Scenario.PastHarm(told.Event)!;
            string kind = told.Secondhand ? FamilyStory : told.Holder == past.Resident ? OwnHarm : KinHarm;
            string type = kind + "." + past.Avoidability;
            bool blamed = past.Avoidability is Winter.Avoidable or Winter.Shifted;
            string landing = told.Secondhand && blamed ? Landing(state.Resident(told.Holder)!.Values) : OnPerson;
            string about = blamed && landing != OnPolicy ? past.Keeper : "";
            state.Memories.Add(new MemoryFact(
                "m" + Digits.Of(state.NextMemory++), told.Holder, type, past.Year, past.Event, past.Resident, about,
                types.Loyalty(type), told.Secondhand ? Rules.StoryStrength : Rules.FullStrength, told.Secondhand, false, landing));
        }
    }

    /// <summary>
    /// One thing a Sealing does to the loyalty of everyone in a household. For a comparison, <see cref="Other"/> is
    /// the household compared with and <see cref="OtherLevel"/> its heat. For an expectation, <see cref="Other"/>
    /// is empty and <see cref="OtherLevel"/> is the heat the household expected.
    /// </summary>
    public sealed record SealingChange(string Source, string Kind, int Amount, string Other, Heat? OtherLevel);

    /// <summary>
    /// What a set of heat levels, one for each household in order, does to the loyalty of one household's members:
    /// the two comparisons and the gap from what they expected, in that order. A change of nothing is left out.
    /// The winter records these for the sealed levels, and the forecast asks the same question of a draft, so the
    /// two can never disagree.
    /// </summary>
    public static List<SealingChange> SealingChanges(State state, HouseholdState home, IReadOnlyList<Heat> levels)
    {
        Heat level = levels[state.Households.IndexOf(home)];
        int best = BestTreatedAt(state, levels);
        int keepers = state.Households.IndexOf(state.HomeOf(state.Resident(state.Keeper)!));
        var changes = new List<SealingChange>(3);
        void Add(string source, string kind, int amount, string other, Heat otherLevel)
        {
            if (amount != 0) changes.Add(new SealingChange(source, kind, amount, other, otherLevel));
        }
        Add(Comparison, BestTreated, Rules.LevelsAbove(level, levels[best]) * Rules.BestTreatedPoints, state.Households[best].Id, levels[best]);
        Add(Comparison, KeepersOwn, Rules.LevelsAbove(level, levels[keepers]) * Rules.KeepersOwnPoints, state.Households[keepers].Id, levels[keepers]);
        if (home.LastWinter is Heat last)
        {
            Heat expected = Rules.Expected(last);
            Add(Expectation, Expectation, Rules.LevelsAbove(level, expected) * Rules.ExpectationPoints, "", expected);
        }
        return changes;
    }

    /// <summary>
    /// Which household has the most heat under these levels, as its place in the list. Of equal households one that
    /// is not the Keeper's is named, so that the two comparisons name two households where they can, and then the lowest ID.
    /// </summary>
    public static int BestTreatedAt(State state, IReadOnlyList<Heat> levels)
    {
        string keepers = state.Resident(state.Keeper)!.Household;
        int best = 0;
        for (int at = 1; at < levels.Count; at++)
        {
            if (levels[at] > levels[best] || (levels[at] == levels[best] && state.Households[best].Id == keepers)) best = at;
        }
        return best;
    }

    /// <summary>
    /// Gives a resident a memory of an event, at full strength and at first hand. One resident holds one memory of
    /// one event: a second is refused and changes nothing. Returns whether the memory formed.
    /// </summary>
    public static bool Remember(State state, string holder, string type, string @event, string victim, string about, int weight)
    {
        if (state.Memories.Exists(memory => memory.Holder == holder && memory.Event == @event)) return false;
        state.Memories.Add(new MemoryFact(
            "m" + Digits.Of(state.NextMemory++), holder, type, state.Year, @event, victim, about, weight, Rules.FullStrength, false, false));
        return true;
    }

    /// <summary>
    /// Records a change to a resident's loyalty that is not a memory. One event changes a resident's loyalty once
    /// for each kind: a second is refused and changes nothing, and so is a change of nothing. Returns whether it was recorded.
    /// </summary>
    public static bool Change(
        State state, string resident, string source, string kind, string @event, int amount,
        string household, Heat? level, string other, Heat? otherLevel, string item, string promise)
    {
        if (amount == 0) return false;
        if (state.LoyaltyChanges.Exists(change => change.Resident == resident && change.Event == @event && change.Kind == kind)) return false;
        // The change is toward whoever is Keeper now. A later Keeper starts without it.
        state.LoyaltyChanges.Add(new LoyaltyFact(
            resident, source, kind, @event, state.Year, amount, household, level, other, otherLevel, item, state.Keeper, promise));
        return true;
    }

    /// <summary>
    /// Marks every memory of these events as made right. The memories stay, and from now on they add nothing to
    /// their holders' loyalty (docs/DESIGN.md section 3, "The Reckoning").
    /// </summary>
    public static void MakeRight(State state, IReadOnlyList<string> events)
    {
        for (int at = 0; at < state.Memories.Count; at++)
        {
            MemoryFact memory = state.Memories[at];
            if (!memory.MadeRight && events.Contains(memory.Event)) state.Memories[at] = memory with { MadeRight = true };
        }
    }

    /// <summary>Whether this resident has a loyalty to the Keeper at all. The Keeper has none.</summary>
    public static bool HasLoyalty(State state, ResidentState resident) => resident.Id != state.Keeper;

    /// <summary>Whether the Keeper now is the one the starting state opened under, and not a successor chosen in the run.</summary>
    public static bool UnderFirstKeeper(State state) => state.Keeper == state.Scenario.Keeper;

    /// <summary>
    /// Where a resident stands toward the Keeper before anything the Keeper has done is counted. Under the Keeper
    /// the starting state opened with, it is what that state says. Toward a Keeper who took the office during the
    /// run, it is the resident's trust in them: the Hall knows them as a neighbour and not yet as a Keeper. Null
    /// for the Keeper.
    /// </summary>
    public static int? Standing(State state, ResidentState resident)
    {
        if (!HasLoyalty(state, resident)) return null;
        return UnderFirstKeeper(state) && resident.StartingLoyalty is int given ? given : Ties.Trust(state, resident.Id, state.Keeper);
    }

    /// <summary>
    /// Every part of a resident's loyalty: where they stood at the start, then each memory and each recorded change
    /// in the order of the events behind them, and last the limit when the sum falls outside 0 to 100. The amounts
    /// always add up to <see cref="Loyalty"/>. Empty for the Keeper.
    /// </summary>
    public static List<Share> Shares(State state, ResidentState resident)
    {
        var shares = new List<Share>();
        if (!HasLoyalty(state, resident)) return shares;
        shares.Add(new Share(StandingSource, StandingSource, "", UnderFirstKeeper(state) ? state.Scenario.Year : state.KeeperSince,
            Standing(state, resident)!.Value, null, null));

        // A memory of an event comes before the Keeper's answer about it.
        var since = new List<(int Event, Share Share)>();
        foreach (MemoryFact memory in state.Memories)
        {
            if (memory.Holder != resident.Id || !CountsToward(state, memory)) continue;
            int amount = Rules.MemoryLoyalty(memory.Weight, memory.Strength, memory.MadeRight);
            since.Add((EventNumber(memory.Event), new Share(Memory, memory.Type, memory.Event, memory.Year, amount, memory, null)));
        }
        foreach (LoyaltyFact change in state.LoyaltyChanges)
        {
            if (change.Resident != resident.Id || change.Toward != state.Keeper) continue;
            since.Add((EventNumber(change.Event), new Share(change.Source, change.Kind, change.Event, change.Year, change.Amount, null, change)));
        }
        // OrderBy keeps equal events in the order they stand in, so the whole order is fixed.
        shares.AddRange(since.OrderBy(one => one.Event).Select(one => one.Share));

        int sum = 0;
        foreach (Share share in shares) sum += share.Amount;
        int kept = Math.Clamp(sum, Rules.LeastLoyalty, Rules.MostLoyalty);
        if (kept != sum) shares.Add(new Share(Limit, Limit, "", state.Year, kept - sum, null, null));
        return shares;
    }

    /// <summary>
    /// Whether a memory is part of its holder's loyalty to the Keeper now. One held against the Keeper is. So is a
    /// family story held against a person and their descendants, when the Keeper descends from that person. One
    /// held against the policy is held against no Keeper. One held against nobody is while the Keeper it formed
    /// under still holds the office. One held against somebody else, a former Keeper among them, stays with its
    /// holder and says nothing about this Keeper.
    /// </summary>
    public static bool CountsToward(State state, MemoryFact memory)
    {
        if (memory.Landing == OnPolicy) return false;
        if (memory.About == state.Keeper) return true;
        if (memory.About != "") return memory.Landing == OnDescendants && state.Descends(state.Keeper, memory.About);
        return UnderFirstKeeper(state) || memory.Year >= state.KeeperSince;
    }

    /// <summary>A resident's loyalty to the Keeper now, from 0 to 100. Null for the Keeper.</summary>
    public static int? Loyalty(State state, ResidentState resident)
    {
        if (!HasLoyalty(state, resident)) return null;
        int sum = 0;
        foreach (Share share in Shares(state, resident)) sum += share.Amount;
        return sum;
    }

    private static int EventNumber(string @event) => Ids.TryNumber(@event, 'e', out int number) ? number : 0;
}
