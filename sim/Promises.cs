namespace InheritTheWinter.Sim;

/// <summary>
/// Judging a promise when it comes due (docs/CONTRACT.md, "Promise"). A promise of heat is settled by the Sealing
/// of the year it names: kept when the household has the heat promised or better, and broken otherwise. Keeping
/// and breaking both move loyalty, and both are counted by every resident who weighs the Keeper's word afterwards.
/// <para>The forecast asks the same questions of a draft that the winter answers for the sealed doors, so the two
/// cannot disagree. Everything here works in facts. No sentence is built in this file, and nothing here draws.</para>
/// </summary>
internal static class Promises
{
    // The two ways a settled promise moves loyalty. Each is a source and a kind of loyalty change.
    public const string KeptSource = "promise-kept";
    public const string BrokenSource = "promise-broken";

    /// <summary>What a draft does to a promise before every household has a heat level.</summary>
    public const string Undecided = "undecided";

    /// <summary>What settling one promise does to one resident's loyalty.</summary>
    public sealed record Effect(string Promise, string Source, string Resident, int Amount);

    /// <summary>
    /// One due promise under a set of heat levels: whether they keep it, the heat its household is given, and what
    /// that does to whom. <see cref="Effects"/> holds only what counts, as <see cref="Forecast"/> says.
    /// </summary>
    public sealed record Outlook(string Promise, string Outcome, Heat? Given, IReadOnlyList<Effect> Effects);

    /// <summary>The promises of heat that this year's Sealing settles, in ledger order.</summary>
    public static List<PromiseFact> Due(State state) =>
        state.Promises.Where(promise => promise.State == Reckoning.Open && promise.Kind == Reckoning.HeatDemand && promise.YearDue == state.Year).ToList();

    /// <summary>
    /// What breaking a promise takes from a resident it was made to, or from one who heard it made. A promise the
    /// Keeper won the office on weighs more than any other.
    /// </summary>
    public static int BrokenPoints(PromiseFact promise, bool beneficiary) =>
        promise.Origin == Leadership.ByMandate
            ? beneficiary ? Rules.MandateBrokenPoints : Rules.MandateBrokenWitnessPoints
            : beneficiary ? Rules.PromiseBrokenPoints : Rules.PromiseBrokenWitnessPoints;

    /// <summary>
    /// Every due promise under these heat levels, one level for each household in order and null where none is
    /// set. A promise whose household has no level is undecided and moves nobody.
    /// <para>Keeping a promise adds to the loyalty of those it was made to. Breaking one takes from them, and less
    /// from each witness. A Sealing can settle several promises at once, and a resident counts each way once:
    /// the kept promise that adds most and the broken promise that takes most, the earlier of two equal ones.
    /// The effects listed are only those that count, so they add up to what the Sealing does.</para>
    /// </summary>
    public static List<Outlook> Forecast(State state, IReadOnlyList<Heat?> levels)
    {
        List<PromiseFact> due = Due(state);
        var all = new List<Effect>();
        var outcomes = new List<(PromiseFact Promise, string Outcome, Heat? Given)>();
        foreach (PromiseFact promise in due)
        {
            Heat? given = levels[state.Households.FindIndex(home => home.Id == promise.Household)];
            if (given is not Heat level)
            {
                outcomes.Add((promise, Undecided, null));
                continue;
            }
            bool kept = level >= promise.Level!.Value;
            outcomes.Add((promise, kept ? Reckoning.Kept : Reckoning.Broken, level));
            foreach (ResidentState resident in state.Residents)
            {
                if (!Bonds.HasLoyalty(state, resident)) continue;
                bool beneficiary = promise.Beneficiaries.Contains(resident.Id);
                if (!beneficiary && !promise.Witnesses.Contains(resident.Id)) continue;
                int amount = kept ? (beneficiary ? Rules.PromiseKeptPoints : 0) : -BrokenPoints(promise, beneficiary);
                if (amount != 0) all.Add(new Effect(promise.Id, kept ? KeptSource : BrokenSource, resident.Id, amount));
            }
        }

        // Of several effects of one source on one resident, the first of the largest counts.
        var counted = new List<Effect>();
        foreach (Effect effect in all)
        {
            Effect best = effect;
            foreach (Effect other in all)
            {
                if (other.Resident == effect.Resident && other.Source == effect.Source && Math.Abs(other.Amount) > Math.Abs(best.Amount)) best = other;
            }
            Effect first = all.First(other => other.Resident == best.Resident && other.Source == best.Source && other.Amount == best.Amount);
            if (ReferenceEquals(first, effect)) counted.Add(effect);
        }
        return outcomes.Select(one => new Outlook(one.Promise.Id, one.Outcome, one.Given,
            counted.Where(effect => effect.Promise == one.Promise.Id).ToList())).ToList();
    }

    /// <summary>The same for heat levels that are all set.</summary>
    public static List<Outlook> Forecast(State state, IReadOnlyList<Heat> levels) => Forecast(state, levels.Select(level => (Heat?)level).ToList());

    /// <summary>The same for the current draft.</summary>
    public static List<Outlook> ForDraft(State state) => Forecast(state, state.Households.Select(home => home.Draft).ToList());

    /// <summary>What settling the due promises under these levels would do to one resident's loyalty, in ledger order.</summary>
    public static List<Effect> EffectsOn(State state, ResidentState resident, IReadOnlyList<Heat> levels)
    {
        var effects = new List<Effect>();
        foreach (Outlook outlook in Forecast(state, levels))
        {
            foreach (Effect effect in outlook.Effects)
            {
                if (effect.Resident == resident.Id) effects.Add(effect);
            }
        }
        return effects;
    }

    /// <summary>
    /// Settles every promise of heat that is due this year against the sealed doors, and records what that does
    /// to loyalty. The changes cite the Sealing, and each names the promise behind it. Called once the winter has
    /// run, with the other changes the Sealing leaves behind.
    /// </summary>
    public static void Settle(State state)
    {
        var levels = new List<Heat>(state.Households.Count);
        foreach (HouseholdState home in state.Households) levels.Add(home.Fixed!.Value);
        string sealing = state.Sealings[^1].Event;
        foreach (Outlook outlook in Forecast(state, levels))
        {
            int at = state.Promises.FindIndex(promise => promise.Id == outlook.Promise);
            PromiseFact promise = state.Promises[at];
            state.Promises[at] = promise with { State = outlook.Outcome, YearSettled = state.Year };
            foreach (Effect effect in outlook.Effects)
            {
                Bonds.Change(state, effect.Resident, effect.Source, effect.Source, sealing, effect.Amount,
                    promise.Household, outlook.Given, "", promise.Level, "", promise.Id);
            }
        }
    }
}
