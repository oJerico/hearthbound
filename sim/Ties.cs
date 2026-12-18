namespace InheritTheWinter.Sim;

/// <summary>
/// One resident's regard for another, as a starting state gives it. A tie has a direction: what Hanna makes of
/// Ilse says nothing of what Ilse makes of Hanna.
/// </summary>
internal sealed record TieData(string From, string To, int Affection, int Trust, int Respect);

/// <summary>
/// The three one-way dials between residents (docs/DESIGN.md section 3, "People"): Affection, Trust and Respect.
/// They belong to the settlement, not to any one vote, so the admission vote and the leadership vote read the same
/// numbers. A pair the starting state does not name stands at the middle of each dial.
/// </summary>
internal static class Ties
{
    public static DialReadout Dials(State state, string from, string to)
    {
        TieData? pair = state.Scenario.Ties.FirstOrDefault(tie => tie.From == from && tie.To == to);
        return new DialReadout(to, pair?.Affection ?? Rules.NeutralDial, pair?.Trust ?? Rules.NeutralDial, pair?.Respect ?? Rules.NeutralDial);
    }

    /// <summary>How far one resident trusts another, from 0 to 100.</summary>
    public static int Trust(State state, string from, string to) => Dials(state, from, to).Trust;
}
