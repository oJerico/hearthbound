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

    /// <summary>Every memory type the simulation can form. <c>data/memories.json</c> must hold exactly these.</summary>
    public static readonly IReadOnlyList<string> MemoryTypeIds = new[]
    {
        OwnHarm + "." + Winter.Avoidable, OwnHarm + "." + Winter.Shifted, OwnHarm + "." + Winter.Forced, OwnHarm + "." + Winter.Unavoidable,
        KinHarm + "." + Winter.Avoidable, KinHarm + "." + Winter.Shifted, KinHarm + "." + Winter.Forced, KinHarm + "." + Winter.Unavoidable,
    };

    // The sources a part of a resident's loyalty can have.
    public const string Standing = "standing";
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
        HouseholdState best = BestTreatedHousehold(state);
        HouseholdState keepers = state.HomeOf(state.Resident(state.Keeper)!);
        Heat bestLevel = best.Fixed!.Value;
        Heat keepersLevel = keepers.Fixed!.Value;
        foreach (HouseholdState home in state.Households)
        {
            Heat level = home.Fixed!.Value;
            foreach (string member in home.Members)
            {
                if (member == state.Keeper) continue;
                Change(state, member, Comparison, BestTreated, sealing,
                    Rules.LevelsAbove(level, bestLevel) * Rules.BestTreatedPoints, home.Id, level, best.Id, bestLevel, "");
                Change(state, member, Comparison, KeepersOwn, sealing,
                    Rules.LevelsAbove(level, keepersLevel) * Rules.KeepersOwnPoints, home.Id, level, keepers.Id, keepersLevel, "");
                if (home.LastWinter is Heat last)
                {
                    Heat expected = Rules.Expected(last);
                    Change(state, member, Expectation, Expectation, sealing,
                        Rules.LevelsAbove(level, expected) * Rules.ExpectationPoints, home.Id, level, "", expected, "");
                }
            }
        }
    }

    /// <summary>
    /// The household with the most heat. Of equal households one that is not the Keeper's is named, so that the two
    /// comparisons name two households where they can, and then the lowest ID.
    /// </summary>
    public static HouseholdState BestTreatedHousehold(State state)
    {
        string keepers = state.Resident(state.Keeper)!.Household;
        HouseholdState? best = null;
        foreach (HouseholdState home in state.Households)
        {
            if (best is null || home.Fixed > best.Fixed || (home.Fixed == best.Fixed && best.Id == keepers)) best = home;
        }
        return best!;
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
        string household, Heat? level, string other, Heat? otherLevel, string item)
    {
        if (amount == 0) return false;
        if (state.LoyaltyChanges.Exists(change => change.Resident == resident && change.Event == @event && change.Kind == kind)) return false;
        state.LoyaltyChanges.Add(new LoyaltyFact(resident, source, kind, @event, state.Year, amount, household, level, other, otherLevel, item));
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
    public static bool HasLoyalty(State state, ResidentState resident) =>
        resident.Id != state.Keeper && resident.StartingLoyalty is not null;

    /// <summary>
    /// Every part of a resident's loyalty: where they stood at the start, then each memory and each recorded change
    /// in the order of the events behind them, and last the limit when the sum falls outside 0 to 100. The amounts
    /// always add up to <see cref="Loyalty"/>. Empty for the Keeper.
    /// </summary>
    public static List<Share> Shares(State state, ResidentState resident)
    {
        var shares = new List<Share>();
        if (!HasLoyalty(state, resident)) return shares;
        shares.Add(new Share(Standing, Standing, "", state.Scenario.Year, resident.StartingLoyalty!.Value, null, null));

        // A memory of an event comes before the Keeper's answer about it.
        var since = new List<(int Event, Share Share)>();
        foreach (MemoryFact memory in state.Memories)
        {
            if (memory.Holder != resident.Id) continue;
            int amount = Rules.MemoryLoyalty(memory.Weight, memory.Strength, memory.MadeRight);
            since.Add((EventNumber(memory.Event), new Share(Memory, memory.Type, memory.Event, memory.Year, amount, memory, null)));
        }
        foreach (LoyaltyFact change in state.LoyaltyChanges)
        {
            if (change.Resident != resident.Id) continue;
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
