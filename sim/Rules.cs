namespace InheritTheWinter.Sim;

/// <summary>
/// The numbers behind the winter. Every one is a whole number. Change any of them and <see cref="Version"/>
/// goes up, because an old run record would no longer replay to the same result.
/// </summary>
internal static class Rules
{
    /// <summary>Goes up with every change that can alter an outcome.</summary>
    public const string Version = "1";

    /// <summary>A resident this young or younger is frail.</summary>
    public const int FrailChildAge = 5;

    /// <summary>A resident this old or older is frail.</summary>
    public const int FrailElderAge = 65;

    /// <summary>Risk a frail resident carries through any winter, whatever the heat.</summary>
    public const int FrailtyPoints = 15;

    /// <summary>Risk a hardy resident takes from a cold household.</summary>
    public const int ColdPoints = 35;

    /// <summary>Risk a frail resident takes from a cold household.</summary>
    public const int ColdPointsFrail = 50;

    /// <summary>Risk a frail resident takes from adequate heat. Only a warm place removes it.</summary>
    public const int AdequatePointsFrail = 10;

    /// <summary>Risk every resident takes when the Furnace engineer has no apprentice.</summary>
    public const int FurnaceFaultPoints = 10;

    /// <summary>The youngest age at which a resident can hold the apprentice place.</summary>
    public const int ApprenticeAge = 14;

    /// <summary>A draw is a whole number from 1 to this. A draw at or below the risk means harm.</summary>
    public const int DrawSides = 100;

    /// <summary>A harm lasts this many days, plus one for every point the draw fell below the risk.</summary>
    public const int HarmBaseDays = 5;

    /// <summary>A household whose highest risk reaches this is forecast as in danger.</summary>
    public const int DangerRisk = 30;

    public static bool IsFrail(int age) => age <= FrailChildAge || age >= FrailElderAge;

    public static int HeatPoints(Heat level, bool frail) => level switch
    {
        Heat.Cold => frail ? ColdPointsFrail : ColdPoints,
        Heat.Adequate => frail ? AdequatePointsFrail : 0,
        _ => 0,
    };

    public static int FrailtyRisk(bool frail) => frail ? FrailtyPoints : 0;

    public static int FurnaceFaultRisk(bool apprenticePlaceFilled) => apprenticePlaceFilled ? 0 : FurnaceFaultPoints;

    /// <summary>The whole risk, from 0 to 100, of one resident for one winter.</summary>
    public static int Risk(bool frail, Heat level, bool apprenticePlaceFilled) =>
        HeatPoints(level, frail) + FrailtyRisk(frail) + FurnaceFaultRisk(apprenticePlaceFilled);

    public static int HarmDays(int risk, int draw) => HarmBaseDays + (risk - draw);
}

/// <summary>
/// The simulation's seeded random streams. Step 0 has one, <c>winter</c>, used for harm.
/// A draw depends only on the seed, the year and the resident. So the same winter can be replayed under another
/// allocation with the same draws, and working out what else could have happened never moves the live stream.
/// </summary>
internal static class Draws
{
    /// <summary>A whole number from 1 to <see cref="Rules.DrawSides"/>.</summary>
    public static int Winter(int seed, int year, string resident)
    {
        ulong key = Fnv1a64.Hash($"winter/{Digits.Of(seed)}/{Digits.Of(year)}/{resident}");
        // 2 to the 64th is not a multiple of 100, so the low draws are favoured by less than one part in 10 to the 17th.
        return (int)(Mix(key) % Rules.DrawSides) + 1;
    }

    /// <summary>The finishing step of SplitMix64. It spreads keys that differ by one character across the whole range.</summary>
    private static ulong Mix(ulong value)
    {
        unchecked
        {
            value = (value ^ (value >> 30)) * 0xBF58476D1CE4E5B9UL;
            value = (value ^ (value >> 27)) * 0x94D049BB133111EBUL;
            return value ^ (value >> 31);
        }
    }
}
