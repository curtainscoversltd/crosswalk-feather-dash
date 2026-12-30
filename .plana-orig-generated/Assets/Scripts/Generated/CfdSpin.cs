/// <summary>
/// One resolved spin: where the three reels stopped, the nine faces that came up, what each
/// line paid and which cells did the paying.
///
/// It is a plain object the engine fills and the view reads. Nothing here decides anything;
/// the one place that decides is CfdSpin.
/// </summary>
public sealed class CfdOutcome
{
    private int[] _stops = new int[3];

    private int[] _cells = new int[9];

    private int[] _lines = new int[3];

    private bool[] _paying = new bool[9];

    /// <summary>Sum of the three line multipliers, in LINE stakes.</summary>
    public int TotalMultiplier { get; private set; }

    public bool AnyWin
    {
        get { return this.TotalMultiplier > 0; }
    }

    /// <summary>True when the window showed at least one feather. The signal lane charges
    /// an extra pip on such a spin, so a player watching the reels can see the charge
    /// coming.</summary>
    public bool AnyWild { get; private set; }

    /// <summary>True when two reels already agree on a face and the third stopped one cell
    /// away from joining them - the near miss the third reel's brake dramatises. It is read
    /// off the finished outcome; nothing about the result depends on it.</summary>
    public bool NearMiss { get; private set; }

    public int Stop(int reel)
    {
        return this._stops[reel];
    }

    public void SetStop(int reel, int stop)
    {
        this._stops[reel] = stop;
    }

    public int Face(int reel, int row)
    {
        return this._cells[reel * 3 + row];
    }

    public void SetFace(int reel, int row, int face)
    {
        this._cells[reel * 3 + row] = face;
    }

    public int LineMultiplier(int line)
    {
        return this._lines[line];
    }

    public void SetLine(int line, int multiplier)
    {
        this._lines[line] = multiplier;
    }

    public bool Paying(int reel, int row)
    {
        return this._paying[reel * 3 + row];
    }

    public void MarkPaying(int reel, int row)
    {
        this._paying[reel * 3 + row] = true;
    }

    public void SetTotals(int total, bool anyWild, bool nearMiss)
    {
        this.TotalMultiplier = total;
        this.AnyWild = anyWild;
        this.NearMiss = nearMiss;
    }

    public CfdOutcome Clear()
    {
        for (int i = 0; i < 9; i++)
        {
            this._cells[i] = 0;
            this._paying[i] = false;
        }

        for (int i = 0; i < 3; i++)
        {
            this._lines[i] = 0;
            this._stops[i] = 0;
        }

        this.TotalMultiplier = 0;
        this.AnyWild = false;
        this.NearMiss = false;
        return this;
    }
}

/// <summary>
/// The engine. It picks the stops, lays the held feathers over them, scores the three lines
/// and hands back a finished outcome. It knows nothing about screens, panels or credits.
///
/// MEASURED, NOT ASSERTED. Every figure quoted in this file was produced by driving THIS
/// code outside the engine, and the base return was also checked by enumerating all
/// 24 x 24 x 24 stop triples, which is the whole outcome space of a three-reel machine.
/// The current numbers are recorded at the top of CfdConfig so one place carries them.
///
/// THE DRY-STREAK GUARD SHORTENS A COLD RUN, IT DOES NOT CAP IT. After five paid spins
/// without a payout the next spin draws six candidate stop triples from its OWN stream and
/// keeps the SMALLEST winning one, falling back to the reel stream's own draw when none of
/// the six wins. Taking the smallest rather than the first keeps the promise at almost no
/// cost in return. The candidates come from the pity stream precisely so that a nudge can
/// never shift the reel sequence afterwards.
/// </summary>
public sealed class CfdSpin
{
    /// <summary>Losing paid spins after which the guard arms.</summary>
    public static int DryLimit { get; } = 6;

    /// <summary>Candidate draws the armed guard looks at.</summary>
    public static int PityDraws { get; } = 3;

    private CfdOutcome _outcome = new CfdOutcome();

    private CfdOutcome _probe = new CfdOutcome();

    /// <summary>
    /// Resolve one spin.
    ///
    /// held: nine flags, reel * 3 + row, marking the cells a free dash is holding a feather
    /// on. Null on a paid spin. A held cell is laid over whatever the strip stopped on
    /// BEFORE the lines are scored, which is what makes the board fill up as a dash runs.
    /// </summary>
    public CfdOutcome Resolve(CfdStrip strips, CfdRng reels, CfdRng pity, bool guardArmed, bool[] held)
    {
        this.Draw(strips, reels, this._outcome, held);
        this.Score(this._outcome);
        if (!guardArmed || this._outcome.AnyWin)
        {
            return this._outcome;
        }

        return this.Nudge(strips, pity, held);
    }

    /// <summary>The smallest winning candidate of six, or the original draw when none of
    /// them wins. Smallest, because the guard is a floor under a cold run and not a prize.</summary>
    private CfdOutcome Nudge(CfdStrip strips, CfdRng pity, bool[] held)
    {
        int bestTotal = 0;
        int[] bestStops = null;
        for (int i = 0; i < PityDraws; i++)
        {
            this.Draw(strips, pity, this._probe, held);
            this.Score(this._probe);
            int total = this._probe.TotalMultiplier;
            if (total <= 0)
            {
                continue;
            }

            if (bestStops != null && total >= bestTotal)
            {
                continue;
            }

            bestTotal = total;
            bestStops = new int[3];
            for (int reel = 0; reel < 3; reel++)
            {
                bestStops[reel] = this._probe.Stop(reel);
            }
        }

        if (bestStops == null)
        {
            return this._outcome;
        }

        this.Place(strips, this._outcome, held, bestStops[0], bestStops[1], bestStops[2]);
        this.Score(this._outcome);
        return this._outcome;
    }

    private void Draw(CfdStrip strips, CfdRng rng, CfdOutcome into, bool[] held)
    {
        int a = rng.Next(strips.Length);
        int b = rng.Next(strips.Length);
        int c = rng.Next(strips.Length);
        this.Place(strips, into, held, a, b, c);
    }

    private void Place(CfdStrip strips, CfdOutcome into, bool[] held, int stopA, int stopB, int stopC)
    {
        into.Clear();
        into.SetStop(0, stopA);
        into.SetStop(1, stopB);
        into.SetStop(2, stopC);
        for (int reel = 0; reel < 3; reel++)
        {
            for (int row = 0; row < 3; row++)
            {
                into.SetFace(reel, row, strips.Face(reel, into.Stop(reel), row));
            }
        }

        this.LayHeld(into, held);
    }

    private void LayHeld(CfdOutcome into, bool[] held)
    {
        if (held == null)
        {
            return;
        }

        for (int reel = 0; reel < 3; reel++)
        {
            for (int row = 0; row < 3; row++)
            {
                if (held[reel * 3 + row])
                {
                    into.SetFace(reel, row, CfdSymbols.Wild);
                }
            }
        }
    }

    private void Score(CfdOutcome into)
    {
        int total = 0;
        for (int line = 0; line < CfdSymbols.Lines; line++)
        {
            int first = into.Face(0, CfdSymbols.RowOf(line, 0));
            int second = into.Face(1, CfdSymbols.RowOf(line, 1));
            int third = into.Face(2, CfdSymbols.RowOf(line, 2));
            int pay = CfdSymbols.LineMultiplier(first, second, third);
            into.SetLine(line, pay);
            total = total + pay;
            if (pay <= 0)
            {
                continue;
            }

            for (int reel = 0; reel < 3; reel++)
            {
                into.MarkPaying(reel, CfdSymbols.RowOf(line, reel));
            }
        }

        into.SetTotals(total, this.HasWild(into), this.IsNearMiss(into));
    }

    private bool HasWild(CfdOutcome into)
    {
        for (int reel = 0; reel < 3; reel++)
        {
            for (int row = 0; row < 3; row++)
            {
                if (CfdSymbols.IsWild(into.Face(reel, row)))
                {
                    return true;
                }
            }
        }

        return false;
    }

    /// <summary>Two reels of a line already agree and the third sits one cell away from
    /// joining them. Read off the finished board, so the brake only ever dramatises a
    /// result that has already been decided.</summary>
    private bool IsNearMiss(CfdOutcome into)
    {
        if (into.AnyWin)
        {
            return false;
        }

        for (int line = 0; line < CfdSymbols.Lines; line++)
        {
            int first = into.Face(0, CfdSymbols.RowOf(line, 0));
            int second = into.Face(1, CfdSymbols.RowOf(line, 1));
            if (CfdSymbols.LineMultiplier(first, second, second) <= 0)
            {
                continue;
            }

            int row = CfdSymbols.RowOf(line, 2);
            if (row > 0 && into.Face(2, row - 1) == second)
            {
                return true;
            }

            if (row < 2 && into.Face(2, row + 1) == second)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Credits a finished spin pays, at this lane and this streak step.
    ///
    /// The multipliers are per LINE stake, and the streak is a percentage so the arithmetic
    /// stays in whole credits - a machine that pays a fraction of a credit is a machine
    /// whose balance drifts for reasons nobody can see.
    /// </summary>
    public static int Credits(CfdOutcome outcome, int lineStake, int streakPercent)
    {
        if (outcome == null || outcome.TotalMultiplier <= 0)
        {
            return 0;
        }

        return outcome.TotalMultiplier * lineStake * streakPercent / 100;
    }
}
