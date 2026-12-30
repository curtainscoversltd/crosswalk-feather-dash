/// <summary>
/// The four stake lanes of the same machine family, and everything that differs between
/// them.
///
/// The REELS and the PAYTABLE are identical on all four - that is deliberate. A lane built
/// by skewing the composition pays MORE often, not less, because a run of three is cubic in
/// a face's frequency, so "rarer and richer" cannot be built that way and a lane card
/// promising it would be a lie. What a higher lane really buys is a bigger stake on the same
/// odds, a signal that charges in fewer spins, and - at the top - one extra free dash.
///
/// The line stake is what a single pay line is wagered for; the stake a player spends is
/// three times it, because the stake buys all three lines. Every payout in CfdSymbols is a
/// multiple of the LINE stake, which is the only arrangement in which a machine with a top
/// prize in the hundreds can still return less than it takes.
/// </summary>
public static class CfdLanes
{
    public static int Count { get; } = 4;

    public static string[] Names { get; } = new string[]
    {
        "DAWN CROSSING",
        "RUSH HOUR",
        "NIGHT LANE",
        "GOLDEN OVERPASS"
    };

    /// <summary>What one pay line is wagered for. The spend is three times this.</summary>
    public static int[] LineStakes { get; } = new int[] { 10, 20, 40, 80 };

    /// <summary>Pips the signal lane holds before it turns green.</summary>
    public static int[] MeterCaps { get; } = new int[] { 25, 25, 24, 35 };

    /// <summary>Free spins one dash is worth. The top lane holds its feathers for one spin
    /// longer, which is the whole of its "sticky feathers" promise.</summary>
    public static int[] FreeSpins { get; } = new int[] { 4, 4, 4, 5 };

    /// <summary>Paid spins this install must have played before the lane opens.</summary>
    public static int[] UnlockSpins { get; } = new int[] { 0, 25, 60, 120 };

    /// <summary>Completed collection sets the lane also asks for.</summary>
    public static int[] UnlockSets { get; } = new int[] { 0, 0, 1, 2 };

    /// <summary>The one line of copy a locked card keeps at full readability: previewing
    /// the feature is the point of showing a lane nobody has opened yet.</summary>
    public static string[] Features { get; } = new string[]
    {
        "SIGNAL 16 - FREE DASH 4",
        "LOUDER TEASE - LONGER BRAKE",
        "SIGNAL 14 - QUICKER CHARGE",
        "STICKY FEATHERS HOLD ONE SPIN MORE"
    };

    public static int Clamp(int lane)
    {
        if (lane < 0)
        {
            return 0;
        }

        if (lane >= Count)
        {
            return Count - 1;
        }

        return lane;
    }

    public static int LineStake(int lane)
    {
        return LineStakes[Clamp(lane)];
    }

    /// <summary>What one press of SPIN costs: the line stake across all three lines.</summary>
    public static int Stake(int lane)
    {
        return LineStakes[Clamp(lane)] * CfdSymbols.Lines;
    }

    public static int MeterCap(int lane)
    {
        return MeterCaps[Clamp(lane)];
    }

    public static int FreeSpinCount(int lane)
    {
        return FreeSpins[Clamp(lane)];
    }

    /// <summary>The second lane dramatises a near miss for longer. It changes the timing of
    /// a stop and nothing about the outcome, which is decided before the brake starts.</summary>
    public static bool LongBrake(int lane)
    {
        return Clamp(lane) == 1;
    }
}
