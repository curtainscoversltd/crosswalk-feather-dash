/// <summary>
/// The written content of the crossing: the twelve collection cards, the pool the day's
/// three missions are drawn from, the seven rungs of the reward ladder and the simulated
/// board on the hub.
///
/// None of it touches Unity, so all of it can be read and checked outside the engine. All
/// of it is DATA about the same five faces the reels use - a collection card names a face
/// from CfdSymbols rather than carrying a picture of its own, so a card and a reel cell can
/// never disagree about what a golden egg looks like.
/// </summary>
public static class CfdCatalog
{
    // -- the collection --------------------------------------------------------

    public static string[] SetNames { get; } = new string[]
    {
        "DAWN CROSSING",
        "RUSH HOUR",
        "NIGHT LANE"
    };

    /// <summary>Which reel face each collection card shows.</summary>
    public static int[] CardFaces { get; } = new int[]
    {
        0, 1, 2, 3,
        1, 2, 3, 4,
        0, 2, 3, 4
    };

    public static string[] CardNames { get; } = new string[]
    {
        "FIRST MARKER", "DAWN SIGN", "AMBER LAMP", "DAWN EGG",
        "RUSH SIGN", "RUSH LAMP", "RUSH EGG", "RUSH FEATHER",
        "NIGHT MARKER", "NIGHT LAMP", "NIGHT EGG", "NIGHT FEATHER"
    };

    /// <summary>Credits a completed set pays once. A set grant is credits and a frame colour
    /// and nothing else: a collection reward never touches the reels, the weights or the
    /// paytable, so completing one cannot change what the machine pays.</summary>
    public static int[] SetGrants { get; } = new int[] { 600, 900, 1400 };

    public static int SetOf(int card)
    {
        return card / CfdConfig.CollectionSetSize;
    }

    // -- the missions ----------------------------------------------------------

    /// <summary>What a mission counts: paid spins, feathers landed, dashes finished, paying
    /// spins, or lines paid.</summary>
    public static int KindSpins { get; } = 0;

    public static int KindFeathers { get; } = 1;

    public static int KindDashes { get; } = 2;

    public static int KindWins { get; } = 3;

    public static int KindLines { get; } = 4;

    private static int[] PoolKind { get; } = new int[] { 0, 1, 2, 3, 4, 1, 0 };

    private static int[] PoolTarget { get; } = new int[] { 20, 5, 1, 8, 12, 9, 40 };

    private static int[] PoolGrant { get; } = new int[] { 250, 300, 500, 300, 350, 450, 450 };

    private static string[] PoolTitle { get; } = new string[]
    {
        "SPIN TWENTY TIMES",
        "LAND FIVE FEATHERS",
        "FINISH ONE FREE DASH",
        "WIN EIGHT SPINS",
        "PAY TWELVE LINES",
        "LAND NINE FEATHERS",
        "SPIN FORTY TIMES"
    };

    public static int PoolSize { get; } = 7;

    /// <summary>
    /// Which mission of the pool sits in a given slot today.
    ///
    /// The day number walks the pool with a stride that is coprime with its size, so the
    /// three slots can never land on the same mission and the set really does change from
    /// one day to the next instead of rotating between two arrangements.
    /// </summary>
    public static int MissionOfDay(int day, int slot)
    {
        int at = ((day * 3) + slot * 2) % PoolSize;
        if (at < 0)
        {
            at = at + PoolSize;
        }

        return at;
    }

    public static int MissionKind(int pooled)
    {
        return PoolKind[pooled % PoolSize];
    }

    public static int MissionTarget(int pooled)
    {
        return PoolTarget[pooled % PoolSize];
    }

    public static int MissionGrant(int pooled)
    {
        return PoolGrant[pooled % PoolSize];
    }

    public static string MissionTitle(int pooled)
    {
        return PoolTitle[pooled % PoolSize];
    }

    // -- the reward ladder -----------------------------------------------------

    public static int[] RewardCredits { get; } = new int[] { 150, 200, 260, 320, 400, 520, 750 };

    /// <summary>The last rung also hands over a collection card, which is why the ladder is
    /// worth finishing rather than just worth touching.</summary>
    public static bool RewardGivesCard(int step)
    {
        return step >= CfdConfig.RewardDays;
    }

    // -- the simulated board ---------------------------------------------------

    /// <summary>
    /// The rivals on the hub's weekly board.
    ///
    /// They are GENERATED from the week number and live entirely on the device. There is no
    /// network anywhere in this app, no account and nothing uploaded; the strip says so in
    /// words under its own heading, because a board that looks online and is not would be a
    /// lie told by a layout.
    /// </summary>
    public static string[] RivalNames { get; } = new string[]
    {
        "KERB RUNNER", "NIGHT HEN", "LAMP WALKER", "AMBER BEAK",
        "SIGNAL FOX", "AMBER CHICK", "LANE PILOT", "DUSK FEATHER",
        "ZEBRA RIDER", "COOP KING", "ROAD SPARROW", "HALO WING"
    };

    public static string RivalName(int week, int rank)
    {
        int at = ((week * 5) + rank * 7) % RivalNames.Length;
        if (at < 0)
        {
            at = at + RivalNames.Length;
        }

        return RivalNames[at];
    }

    /// <summary>A rival's best win for the week. It is derived from the week number and the
    /// rank, so the board is stable for seven days and the three rows are always in order.</summary>
    public static int RivalScore(int week, int rank)
    {
        int spread = ((week * 131 + rank * 17) % 9) * 140;
        int baseScore = 5200 - rank * 1300;
        return baseScore + spread;
    }
}
