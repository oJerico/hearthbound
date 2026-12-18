namespace InheritTheWinter.Sim;

/// <summary>
/// Who will do what a Sealing asks of them, and how (docs/CONTRACT.md, "Compliance"). A resident answers from where
/// their loyalty would stand once the doors were sealed on the draft: their loyalty now, with what the draft's heat
/// would do to it by the same rule the winter records (<see cref="Bonds.SealingChanges"/>). So the forecast shows
/// a refusal before the order is committed, and sealing the doors applies that same answer.
/// <para>Nothing here draws, and nothing here changes the state. No sentence is built in this file.</para>
/// </summary>
internal static class Compliance
{
    // The three answers.
    public const string Gladly = "gladly";
    public const string Grudgingly = "grudgingly";
    public const string Refuses = "refuses";

    // What a Sealing asks of a resident. The winter's work is the survival minimum, which nobody refuses. The
    // apprentice place is training, which a resident can refuse (docs/DESIGN.md section 3, "Loyalty and work").
    public const string WinterWork = "winter-work";
    public const string ApprenticePlace = "apprentice-place";

    // What weighs most with a resident. Between these two come the kinds of Bonds.SealingChanges and a broken promise.
    public const string Loyal = "loyal";
    public const string Standing = "standing";

    /// <summary>Whether a Sealing asks anything of this resident. It asks nothing of a child, and the Keeper gives the orders.</summary>
    public static bool IsAsked(State state, ResidentState resident) =>
        resident.Id != state.Keeper && resident.Age >= Rules.WorkingAge && Bonds.HasLoyalty(state, resident);

    /// <summary>
    /// Where a resident's loyalty would stand once the doors were sealed on these heat levels, one for each
    /// household in order. The winter's harms are left out, because nobody knows them before the winter.
    /// </summary>
    public static int Outlook(State state, ResidentState resident, IReadOnlyList<Heat> levels)
    {
        int outlook = Bonds.Loyalty(state, resident) ?? 0;
        foreach (Bonds.SealingChange change in Bonds.SealingChanges(state, state.HomeOf(resident), levels)) outlook += change.Amount;
        // A promise that comes due this winter is judged by the same doors, so its judgement is part of the outlook.
        foreach (Promises.Effect effect in Promises.EffectsOn(state, resident, levels)) outlook += effect.Amount;
        return Math.Clamp(outlook, Rules.LeastLoyalty, Rules.MostLoyalty);
    }

    /// <summary>The answer a resident gives at this outlook to an order they can or cannot refuse.</summary>
    public static string Answer(int outlook, bool canRefuse) =>
        outlook >= Rules.GladLoyalty ? Gladly : canRefuse && outlook < Rules.RefusalLoyalty ? Refuses : Grudgingly;

    /// <summary>Whether a resident given the apprentice place would refuse it under these heat levels.</summary>
    public static bool RefusesPlace(State state, ResidentState resident, IReadOnlyList<Heat> levels) =>
        IsAsked(state, resident) && Answer(Outlook(state, resident, levels), canRefuse: true) == Refuses;

    /// <summary>The resident these answers show refusing the apprentice place, or the empty string when nobody does.</summary>
    public static string Refuser(IReadOnlyList<ComplianceFact> answers)
    {
        foreach (ComplianceFact one in answers)
        {
            if (one.Order == ApprenticePlace && one.Answer == Refuses) return one.Resident;
        }
        return "";
    }

    /// <summary>The drafted heat levels in household order, or null while any household has none.</summary>
    public static List<Heat>? DraftLevels(State state)
    {
        var levels = new List<Heat>(state.Households.Count);
        foreach (HouseholdState home in state.Households)
        {
            if (home.Draft is not Heat level) return null;
            levels.Add(level);
        }
        return levels;
    }

    /// <summary>
    /// Every asked resident's answer to the current draft, in ID order. Empty while any household has no heat
    /// level, because the comparisons between households need them all.
    /// </summary>
    public static List<ComplianceFact> Forecast(State state)
    {
        var answers = new List<ComplianceFact>();
        if (DraftLevels(state) is not List<Heat> levels) return answers;
        foreach (ResidentState resident in state.Residents)
        {
            if (!IsAsked(state, resident)) continue;
            HouseholdState home = state.HomeOf(resident);
            int at = state.Households.IndexOf(home);
            bool canRefuse = resident.Id == state.DraftApprentice;
            int loyalty = Bonds.Loyalty(state, resident) ?? 0;
            int outlook = Outlook(state, resident, levels);
            string answer = Answer(outlook, canRefuse);

            // What weighs most: for a willing resident their loyalty, and otherwise the most this draft takes from
            // them. When the Keeper's own household is also the best treated the two comparisons take the same, and
            // the Keeper's own is the one named. A resident the draft takes nothing from was unwilling before it.
            string reason = Loyal, other = "";
            Heat? otherLevel = null;
            if (answer != Gladly)
            {
                reason = Standing;
                int most = 0;
                foreach (Bonds.SealingChange change in Bonds.SealingChanges(state, home, levels))
                {
                    if (change.Amount > most || (change.Amount == most && change.Kind != Bonds.KeepersOwn)) continue;
                    most = change.Amount;
                    reason = change.Kind;
                    other = change.Other;
                    otherLevel = change.OtherLevel;
                }
                // A broken promise is named only when it takes more than any comparison does.
                foreach (Promises.Effect effect in Promises.EffectsOn(state, resident, levels))
                {
                    if (effect.Amount >= most) continue;
                    PromiseFact promise = state.Promises.Find(one => one.Id == effect.Promise)!;
                    most = effect.Amount;
                    reason = Promises.BrokenSource;
                    other = promise.Household;
                    otherLevel = promise.Level;
                }
            }
            answers.Add(new ComplianceFact(
                resident.Id, canRefuse ? ApprenticePlace : WinterWork, answer, loyalty, outlook, reason,
                home.Id, levels[at], other, otherLevel, answer == Gladly ? null : Wanted(state, resident, levels, at, answer, canRefuse)));
        }
        return answers;
    }

    /// <summary>
    /// The least heat for a resident's own household, above what the draft gives it and with every other household
    /// as drafted, at which their answer would be a better one. A level no Sealing could give that household alone
    /// is passed over. Null when no heat would change the answer.
    /// </summary>
    private static Heat? Wanted(State state, ResidentState resident, List<Heat> levels, int at, string answer, bool canRefuse)
    {
        var tried = new List<Heat>(levels);
        foreach (Heat level in Names.Levels)
        {
            if (level <= levels[at]) continue;
            if (Reckoning.HeatProblem(state, new[] { (state.Households[at].Id, level) }) is not null) continue;
            tried[at] = level;
            if (Answer(Outlook(state, resident, tried), canRefuse) != answer) return level;
        }
        return null;
    }
}
