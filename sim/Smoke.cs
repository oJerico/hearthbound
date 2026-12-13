namespace Hearthbound.Sim;

/// <summary>
/// Part 0b's one method, with no game rules in it. The browser page calls it to prove that the simulation
/// library runs inside the page, and the test runner calls it to prove the same library runs here.
/// Both must get the same answer. It goes when Part 1 gives the page real commands to call.
/// </summary>
public static class Smoke
{
    /// <summary>Adds the whole numbers from 1 to <paramref name="last"/>. SumTo(100) is 5050.</summary>
    public static long SumTo(int last)
    {
        if (last < 1) return 0;
        long count = last;
        return count * (count + 1) / 2;
    }
}
