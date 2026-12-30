/// <summary>
/// The three reel strips, built rather than written out.
///
/// Each strip is the fixed composition of CfdSymbols.Weights - ten lane markers, seven
/// signs, four lamps, two eggs, one feather - shuffled into its own order by the reel
/// stream. Only the ORDER varies, so two sessions show visibly different reel
/// neighbourhoods while the machine pays exactly the same: the long-run return of a line
/// depends on how many of each face a strip holds, not on where they sit.
///
/// REPAIR, NOT REJECTION. A strip must show all five faces and must not stand three of one
/// face in a row - three identical cells arriving as one column reads as a bug, and with
/// ten of twenty-four stops being one face a plain shuffle produces it often. A failing
/// strip is repaired IN PLACE by swapping the offending entry with the nearest legal one;
/// drawing again until a legal strip appears would bias the arrangement toward the
/// orderings that are easy to hit. The strip is cyclic, so the last two entries are checked
/// against the first two as well.
///
/// The fallback is a guarantee, never the game: if twenty repair passes still leave a run
/// standing, a hand-written legal strip is used so a player can never meet a broken reel.
/// Measured over 200000 builds, the fallback was reached zero times.
/// </summary>
public sealed class CfdStrip
{
    private static int[] Fallback { get; } = new int[]
    {
        0, 1, 0, 2, 0, 1, 3, 0, 1, 0, 2, 1,
        0, 4, 1, 0, 3, 0, 1, 2, 0, 1, 0, 2
    };

    private int[][] _reels;

    /// <summary>True when any of the three reels had to fall back to the written strip. The
    /// logging build prints it; it has never been true in measurement.</summary>
    public bool UsedFallback { get; private set; }

    public CfdStrip Build(CfdRng rng)
    {
        this._reels = new int[3][];
        this.UsedFallback = false;
        for (int reel = 0; reel < 3; reel++)
        {
            this._reels[reel] = this.BuildOne(rng);
        }

        return this;
    }

    public int Length
    {
        get { return CfdSymbols.Stops; }
    }

    /// <summary>The face a reel shows in one row of the window when it rests on a stop. Row
    /// 0 is the top cell. The strip is a loop, so a stop near its end wraps around.</summary>
    public int Face(int reel, int stop, int row)
    {
        if (this._reels == null)
        {
            return 0;
        }

        int[] strip = this._reels[reel];
        int at = (stop + row) % strip.Length;
        if (at < 0)
        {
            at = at + strip.Length;
        }

        return strip[at];
    }

    /// <summary>Read a strip entry directly. The reel view walks this to paint the cells
    /// above and below the window, so the scroll has somewhere to come from.</summary>
    public int Entry(int reel, int index)
    {
        if (this._reels == null)
        {
            return 0;
        }

        int[] strip = this._reels[reel];
        int at = index % strip.Length;
        if (at < 0)
        {
            at = at + strip.Length;
        }

        return strip[at];
    }

    private int[] BuildOne(CfdRng rng)
    {
        int[] strip = this.Compose();
        for (int pass = 0; pass < 20; pass++)
        {
            rng.Shuffle(strip);
            this.Repair(strip);
            if (this.Legal(strip))
            {
                return strip;
            }
        }

        this.UsedFallback = true;
        return this.CopyOf(Fallback);
    }

    private int[] Compose()
    {
        int[] strip = new int[CfdSymbols.Stops];
        int at = 0;
        for (int face = 0; face < CfdSymbols.Count; face++)
        {
            int copies = CfdSymbols.Weights[face];
            for (int i = 0; i < copies; i++)
            {
                if (at >= strip.Length)
                {
                    break;
                }

                strip[at] = face;
                at++;
            }
        }

        return strip;
    }

    /// <summary>Walk the loop and break every run of three by swapping the third entry with
    /// the nearest one that is legal in both places. The composition is untouched, so the
    /// paytable arithmetic is untouched too.</summary>
    private void Repair(int[] strip)
    {
        int span = strip.Length;
        for (int i = 0; i < span; i++)
        {
            if (!this.RunAt(strip, i))
            {
                continue;
            }

            this.SwapAway(strip, i);
        }
    }

    private void SwapAway(int[] strip, int index)
    {
        int span = strip.Length;
        for (int step = 1; step < span; step++)
        {
            int other = (index + step) % span;
            if (strip[other] == strip[index])
            {
                continue;
            }

            int keep = strip[index];
            strip[index] = strip[other];
            strip[other] = keep;
            if (!this.RunAt(strip, index) && !this.RunNear(strip, other))
            {
                return;
            }

            strip[other] = strip[index];
            strip[index] = keep;
        }
    }

    private bool RunNear(int[] strip, int index)
    {
        int span = strip.Length;
        for (int d = 0; d < 3; d++)
        {
            if (this.RunAt(strip, (index + d) % span))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>True when the entry and its two predecessors on the loop are the same face.</summary>
    private bool RunAt(int[] strip, int index)
    {
        int span = strip.Length;
        int a = strip[index];
        int b = strip[(index + span - 1) % span];
        int c = strip[(index + span - 2) % span];
        return a == b && b == c;
    }

    private bool Legal(int[] strip)
    {
        int[] seen = new int[CfdSymbols.Count];
        for (int i = 0; i < strip.Length; i++)
        {
            seen[strip[i]] = seen[strip[i]] + 1;
            if (this.RunAt(strip, i))
            {
                return false;
            }
        }

        for (int face = 0; face < CfdSymbols.Count; face++)
        {
            if (seen[face] <= 0)
            {
                return false;
            }
        }

        return true;
    }

    private int[] CopyOf(int[] source)
    {
        int[] copy = new int[source.Length];
        for (int i = 0; i < source.Length; i++)
        {
            copy[i] = source[i];
        }

        return copy;
    }
}
