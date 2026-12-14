using Hearthbound.Sim;

namespace Hearthbound.SimTests;

/// <summary>Part 0b: the runner finds tests and the simulation library links. No game rules.</summary>
public static class SmokeTests
{
    public static void SumToGivesTheKnownAnswers()
    {
        Check.Same(0L, Smoke.SumTo(0), "SumTo(0)");
        Check.Same(0L, Smoke.SumTo(-5), "SumTo(-5)");
        Check.Same(1L, Smoke.SumTo(1), "SumTo(1)");
        Check.Same(5050L, Smoke.SumTo(100), "SumTo(100), the number the browser page shows");
    }

    public static void SumToHandlesTheLargestInputWithoutOverflow()
    {
        Check.Same(2305843008139952128L, Smoke.SumTo(int.MaxValue), "SumTo(int.MaxValue)");
    }
}
