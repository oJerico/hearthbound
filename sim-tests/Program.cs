using System.Diagnostics;
using System.Reflection;

namespace InheritTheWinter.SimTests;

/// <summary>
/// The test runner, carried over from Hollow Ground. Every public static method in a class whose name ends in
/// "Tests" is a test. Classes and methods run in name order, so every workspace runs them in the same order.
///   dotnet run --project sim-tests              runs them all
///   dotnet run --project sim-tests -- Smoke     runs the tests whose name contains "Smoke"
/// It exits with 0 when everything passed and 1 when anything failed or nothing matched.
/// </summary>
public static class Program
{
    public static int Main(string[] args)
    {
        string only = args.FirstOrDefault(arg => !arg.StartsWith("--")) ?? "";
        int passed = 0, failed = 0;
        var clock = Stopwatch.StartNew();
        foreach (MethodInfo test in FindTests())
        {
            string name = $"{test.DeclaringType!.Name}.{test.Name}";
            if (!name.Contains(only, StringComparison.OrdinalIgnoreCase)) continue;
            var timer = Stopwatch.StartNew();
            try
            {
                test.Invoke(null, null);
                passed++;
                Console.WriteLine($"ok    {name}  ({timer.ElapsedMilliseconds} ms)");
            }
            catch (TargetInvocationException problem)
            {
                failed++;
                Console.WriteLine($"FAIL  {name}: {problem.InnerException?.Message}");
            }
        }
        Console.WriteLine($"{passed} passed, {failed} failed, {clock.ElapsedMilliseconds} ms");
        if (passed + failed == 0) Console.WriteLine($"FAIL  no test matched \"{only}\"");
        return failed == 0 && passed > 0 ? 0 : 1;
    }

    private static IEnumerable<MethodInfo> FindTests() =>
        typeof(Program).Assembly.GetTypes()
            .Where(type => type.Name.EndsWith("Tests"))
            .OrderBy(type => type.Name, StringComparer.Ordinal)
            .SelectMany(type => type.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly)
                .OrderBy(method => method.Name, StringComparer.Ordinal));
}

public static class Check
{
    public static void That(bool condition, string what)
    {
        if (!condition) throw new Exception(what);
    }

    public static void Same<T>(T expected, T actual, string what)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
        {
            throw new Exception($"{what}: expected {expected}, got {actual}");
        }
    }
}
