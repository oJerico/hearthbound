using System.Globalization;
using System.Text;

namespace InheritTheWinter.Sim;

/// <summary>The three heat levels a household can be given for the winter, from least to most.</summary>
internal enum Heat { Cold = 0, Adequate = 1, Warm = 2 }

/// <summary>The four phases of a year, in their one order (docs/CONTRACT.md, ground rule 6).</summary>
internal enum Phase { BeforeRun = 0, Sealing = 1, Winter = 2, Reckoning = 3, TurnOfYear = 4 }

/// <summary>The names the contract uses for levels and phases. Clients send and receive these, never the numbers.</summary>
internal static class Names
{
    public static readonly Heat[] Levels = { Heat.Cold, Heat.Adequate, Heat.Warm };

    public static string Of(Heat level) => level switch
    {
        Heat.Cold => "cold",
        Heat.Adequate => "adequate",
        _ => "warm",
    };

    /// <summary>An unset level is the empty string.</summary>
    public static string Of(Heat? level) => level is Heat set ? Of(set) : "";

    public static bool TryLevel(string? text, out Heat level)
    {
        foreach (Heat candidate in Levels)
        {
            if (Of(candidate) == text)
            {
                level = candidate;
                return true;
            }
        }
        level = Heat.Cold;
        return false;
    }

    public static string Of(Phase phase) => phase switch
    {
        Phase.BeforeRun => "before-run",
        Phase.Sealing => "sealing",
        Phase.Winter => "winter",
        Phase.Reckoning => "reckoning",
        _ => "turn-of-year",
    };
}

/// <summary>Whole numbers as plain digits, the same in every language setting.</summary>
internal static class Digits
{
    public static string Of(int value) => value.ToString(CultureInfo.InvariantCulture);
}

/// <summary>
/// IDs are a letter and a number: residents r1, households h1, events e1 (docs/CONTRACT.md, ground rule 5).
/// Lists are ordered by the number, so r2 comes before r10.
/// </summary>
internal static class Ids
{
    public static bool TryNumber(string id, char letter, out int number)
    {
        number = 0;
        if (id.Length < 2 || id.Length > 9 || id[0] != letter || id[1] == '0') return false;
        for (int at = 1; at < id.Length; at++)
        {
            if (id[at] < '0' || id[at] > '9') return false;
            number = number * 10 + (id[at] - '0');
        }
        return true;
    }
}

/// <summary>
/// FNV-1a, 64-bit: the one named algorithm behind every checksum and every draw (docs/LEARNED.md).
/// It is written out here so that the browser build and the tests cannot disagree, and it never uses the
/// language's built-in hash codes.
/// </summary>
internal static class Fnv1a64
{
    private const ulong OffsetBasis = 14695981039346656037UL;
    private const ulong Prime = 1099511628211UL;

    public static ulong Hash(string text)
    {
        ulong hash = OffsetBasis;
        foreach (byte one in Encoding.UTF8.GetBytes(text))
        {
            hash ^= one;
            hash = unchecked(hash * Prime);
        }
        return hash;
    }

    /// <summary>Sixteen lowercase hexadecimal digits.</summary>
    public static string Hex(string text) => Hash(text).ToString("x16", CultureInfo.InvariantCulture);
}
