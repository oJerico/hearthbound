namespace InheritTheWinter.Sim;

/// <summary>
/// The numbers behind the winter and behind loyalty. Every one is a whole number. Change any of them and
/// <see cref="Version"/> goes up, because an old run record would no longer replay to the same result.
/// </summary>
internal static class Rules
{
    /// <summary>Goes up with every change that can alter an outcome.</summary>
    public const string Version = "9";

    public const string Strong = "strong", Weak = "weak", Place = "place";
    public const int NeutralDial = 50, VoteStep = 10;
    public const int SponsorSupport = 2, ColdVote = -3, CompetingWish = -2;
    public const int RequestSupport = 2, CredibilityStep = 25, FullCredibility = 100;
    public const int WelcomingValue = 2, CautiousValue = -2;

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

    // ------------------------------------------------------------------ loyalty

    /// <summary>Loyalty runs from this.</summary>
    public const int LeastLoyalty = 0;

    /// <summary>Loyalty runs to this.</summary>
    public const int MostLoyalty = 100;

    /// <summary>The strength of a memory just formed at first hand. A memory's loyalty is counted in hundredths of this.</summary>
    public const int FullStrength = 100;

    /// <summary>A family story is told at half the strength of a memory at first hand (docs/DESIGN.md section 3, "Inheritance").</summary>
    public const int StoryStrength = 50;

    /// <summary>Loyalty lost for each heat level a household had below the best-treated household.</summary>
    public const int BestTreatedPoints = 3;

    /// <summary>Loyalty lost for each heat level a household had below the Keeper's own, and gained for each level above it.</summary>
    public const int KeepersOwnPoints = 3;

    /// <summary>
    /// Loyalty lost for each heat level below what a household expected, and gained for each level above it.
    /// It is the smallest of the three, because unfairness counts more than discomfort (docs/DESIGN.md section 3).
    /// </summary>
    public const int ExpectationPoints = 2;

    /// <summary>Loyalty a kept promise adds for each resident it was made to. A witness is not moved by a promise kept.</summary>
    public const int PromiseKeptPoints = 2;

    /// <summary>Loyalty a broken promise takes from each resident it was made to, and from each resident who heard it made.</summary>
    public const int PromiseBrokenPoints = 8, PromiseBrokenWitnessPoints = 2;

    /// <summary>
    /// The same for a promise a Keeper won the office on. A mandate is the reason the Hall chose this Keeper, so
    /// going against it costs more than breaking any other promise (docs/DESIGN.md section 7, test C).
    /// </summary>
    public const int MandateBrokenPoints = 12, MandateBrokenWitnessPoints = 4;

    /// <summary>Expectations stop rising here: nobody comes to expect a warm place.</summary>
    public const Heat MostExpected = Heat.Adequate;

    /// <summary>What a household expects after the winter it last had.</summary>
    public static Heat Expected(Heat lastWinter) => lastWinter > MostExpected ? MostExpected : lastWinter;

    /// <summary>How many levels one heat level stands above another. Below zero means it stands below.</summary>
    public static int LevelsAbove(Heat level, Heat other) => (int)level - (int)other;

    // ---------------------------------------------------------------- the Reckoning

    /// <summary>How many demands a Reckoning hears. The first slot is kept for the most severe grievance.</summary>
    public const int AgendaSlots = 3;

    /// <summary>The youngest age at which a resident can bring a demand to the Reckoning or stand behind one.</summary>
    public const int SpeakingAge = 14;

    /// <summary>Loyalty gained by the speaker and each backer of a demand the Keeper grants.</summary>
    public const int GrantedPoints = 2;

    /// <summary>Loyalty lost by the speaker and each backer of a demand the Keeper refuses.</summary>
    public const int RefusedPoints = 4;

    /// <summary>The heat a household asks for after a winter that harmed it: one level above what it was given.</summary>
    public static Heat LevelAbove(Heat level) => level == Heat.Cold ? Heat.Adequate : Heat.Warm;

    // ---------------------------------------------------------------- the leadership vote

    /// <summary>A challenger makes at most this many public promises, and they become the mandate (docs/DESIGN.md section 3).</summary>
    public const int MostOffers = 3;

    /// <summary>A leadership ballot counts one point for every this many points of loyalty away from the middle.</summary>
    public const int LeadershipLoyaltyStep = 5;

    /// <summary>A Keeper who has held the office this many years has held it long.</summary>
    public const int LongTenure = 8;

    /// <summary>What long tenure is worth to a voter who holds to Freedom, against the Keeper, and to Tradition, for the Keeper.</summary>
    public const int TenurePoints = 2;

    /// <summary>What an offer of heat is worth to the household it names, for each level above cold, at full credibility.</summary>
    public const int OfferPointsPerLevel = 2;

    /// <summary>What a promise is worth at a credibility from 0 to 100, to the nearest point with halves up.</summary>
    public static int AtCredibility(int worth, int credibility) => (worth * credibility + FullCredibility / 2) / FullCredibility;

    // ---------------------------------------------------------------- compliance

    /// <summary>The youngest age at which a Sealing asks a resident for the winter's work.</summary>
    public const int WorkingAge = 14;

    /// <summary>A resident whose loyalty would stand at this or above does what is asked gladly.</summary>
    public const int GladLoyalty = 50;

    /// <summary>A resident whose loyalty would stand below this refuses an order that can be refused.</summary>
    public const int RefusalLoyalty = 40;

    /// <summary>
    /// What a memory adds to its holder's loyalty now: its type's loyalty in proportion to its strength, with any
    /// part of a point dropped. A memory that was made right stays and adds nothing.
    /// </summary>
    public static int MemoryLoyalty(int weight, int strength, bool madeRight) => madeRight ? 0 : weight * strength / FullStrength;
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
