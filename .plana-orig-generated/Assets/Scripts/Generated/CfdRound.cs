/// <summary>
/// Everything a lane remembers between one press of SPIN and the next: the signal charge,
/// the lane streak, how long the machine has been cold, and - while one is running - the
/// free dash.
///
/// It is deliberately a plain object with no Unity type in it, so the whole economy of this
/// machine can be compiled and RUN outside the engine. The return figures quoted in
/// CfdConfig were measured by driving this class together with CfdSpin for two million
/// spins a lane; none of them is an estimate.
///
/// THE METER IS THE REAL DIAL, NOT THE PAYTABLE. A free dash costs the player nothing and
/// holds feathers while it runs, so it is worth several ordinary spins; how OFTEN it
/// arrives therefore moves the long-run return far more than any single payout row. The cap
/// in CfdLanes is the number that was tuned to land the machine where it belongs, and the
/// paytable was left to express how the game feels.
///
/// The FIRST dash of an install is unlocked after three pips instead of the lane's full
/// cap. It is a feature preview - a player meets the best thing the machine does inside
/// their first minute - and after it the lane charges normally for the rest of the install.
/// </summary>
public sealed class CfdRound
{
    /// <summary>Pips the lane holds before the very first dash of an install.</summary>
    public static int PreviewCap { get; } = 3;

    /// <summary>Held feathers a dash may carry at once. Each one turns every line through
    /// its cell into a near-certain payout, so this is the ceiling that keeps a dash a
    /// feature rather than a jackpot.</summary>
    public static int StickyCap { get; } = 2;

    /// <summary>The three steps of the lane streak, as whole percentages of a win.</summary>
    public static int[] StreakSteps { get; } = new int[] { 100, 110, 120 };

    private bool[] _held = new bool[9];

    private int _lane;

    private bool _previewUsed;

    public int Pips { get; private set; }

    public int Cap { get; private set; }

    /// <summary>The lane is green: the next press of SPIN opens a free dash instead of
    /// buying a paid spin.</summary>
    public bool Armed
    {
        get { return this.Pips >= this.Cap; }
    }

    public int StreakStep { get; private set; }

    public int StreakPercent
    {
        get { return StreakSteps[this.StreakStep]; }
    }

    /// <summary>Paid spins in a row that paid nothing.</summary>
    public int DrySpins { get; private set; }

    public bool GuardArmed
    {
        get { return this.DrySpins >= CfdSpin.DryLimit; }
    }

    public bool InDash { get; private set; }

    public int DashLeft { get; private set; }

    /// <summary>Which spin of the dash is running, counting from one, for the banner.</summary>
    public int DashIndex { get; private set; }

    public int DashTotal { get; private set; }

    public int DashLength { get; private set; }

    public int HeldCount { get; private set; }

    public CfdRound Init(int lane, bool previewUsed)
    {
        this._lane = CfdLanes.Clamp(lane);
        this._previewUsed = previewUsed;
        this.Pips = 0;
        this.Cap = this.CapFor();
        this.StreakStep = 0;
        this.DrySpins = 0;
        this.ClearDash();
        return this;
    }

    /// <summary>Move to another stake lane without losing the charge the player earned: the
    /// pips carry over and are clipped to whatever the new lane asks for.</summary>
    public void Retune(int lane)
    {
        this._lane = CfdLanes.Clamp(lane);
        this.Cap = this.CapFor();
        if (this.Pips > this.Cap)
        {
            this.Pips = this.Cap;
        }
    }

    public int Lane
    {
        get { return this._lane; }
    }

    private int CapFor()
    {
        if (!this._previewUsed)
        {
            return PreviewCap;
        }

        return CfdLanes.MeterCap(this._lane);
    }

    public bool PreviewPending
    {
        get { return !this._previewUsed; }
    }

    /// <summary>The nine held flags, or null when nothing is held - which is what a paid
    /// spin hands the engine.</summary>
    public bool[] Held()
    {
        if (this.HeldCount <= 0)
        {
            return null;
        }

        return this._held;
    }

    public bool HeldAt(int reel, int row)
    {
        return this._held[reel * 3 + row];
    }

    // -- paid spins -------------------------------------------------------------

    /// <summary>Book a finished paid spin: charge the lane, step or reset the streak, and
    /// count the cold run.</summary>
    public void BookPaid(CfdOutcome outcome)
    {
        this.Charge(outcome);
        this.StepStreak(outcome);
        this.CountDry(outcome);
    }

    /// <summary>
    /// One pip for the spin, and a second one when the window showed a feather - so a player
    /// watching the reels can see the charge coming rather than only the bar moving.
    ///
    /// The FIRST dash of an install charges at one pip a spin flat. That makes the preview
    /// exactly three spins away whatever the reels do, which is what a new player is told,
    /// and it is also what makes the review walkthrough reach the bonus on the step it says
    /// it will instead of on a coin toss.
    /// </summary>
    private void Charge(CfdOutcome outcome)
    {
        int pips = this.Pips + 1;
        if (this._previewUsed && outcome != null && outcome.AnyWild)
        {
            pips = pips + 1;
        }

        if (pips > this.Cap)
        {
            pips = this.Cap;
        }

        this.Pips = pips;
    }

    private void StepStreak(CfdOutcome outcome)
    {
        if (outcome == null || !outcome.AnyWin)
        {
            this.StreakStep = 0;
            return;
        }

        if (this.StreakStep < StreakSteps.Length - 1)
        {
            this.StreakStep = this.StreakStep + 1;
        }
    }

    private void CountDry(CfdOutcome outcome)
    {
        if (outcome != null && outcome.AnyWin)
        {
            this.DrySpins = 0;
            return;
        }

        this.DrySpins = this.DrySpins + 1;
    }

    // -- the free dash ----------------------------------------------------------

    /// <summary>Spend the green lane and open a dash. The preview cap is spent with it, so
    /// every later dash of this install is earned at the lane's full charge.</summary>
    public void OpenDash()
    {
        this._previewUsed = true;
        this.Pips = 0;
        this.Cap = this.CapFor();
        this.InDash = true;
        this.DashLength = CfdLanes.FreeSpinCount(this._lane);
        this.DashLeft = this.DashLength;
        this.DashIndex = 0;
        this.DashTotal = 0;
        this.ClearHeld();
    }

    /// <summary>Book a finished dash spin: bank its credits, hold every feather it landed,
    /// and count the spin off. Returns true when that was the last one.</summary>
    public bool BookDash(CfdOutcome outcome, int credits)
    {
        this.DashTotal = this.DashTotal + credits;
        this.HoldFeathers(outcome);
        this.DashLeft = this.DashLeft - 1;
        if (this.DashLeft > 0)
        {
            return false;
        }

        this.DashLeft = 0;
        return true;
    }

    public void BeginDashSpin()
    {
        this.DashIndex = this.DashIndex + 1;
    }

    public void CloseDash()
    {
        this.ClearDash();
    }

    private void ClearDash()
    {
        this.InDash = false;
        this.DashLeft = 0;
        this.DashIndex = 0;
        this.DashTotal = 0;
        this.DashLength = 0;
        this.ClearHeld();
    }

    private void ClearHeld()
    {
        for (int i = 0; i < this._held.Length; i++)
        {
            this._held[i] = false;
        }

        this.HeldCount = 0;
    }

    private void HoldFeathers(CfdOutcome outcome)
    {
        if (outcome == null)
        {
            return;
        }

        for (int reel = 0; reel < 3; reel++)
        {
            for (int row = 0; row < 3; row++)
            {
                this.HoldOne(outcome, reel, row);
            }
        }
    }

    private void HoldOne(CfdOutcome outcome, int reel, int row)
    {
        if (this.HeldCount >= StickyCap)
        {
            return;
        }

        int at = reel * 3 + row;
        if (this._held[at] || !CfdSymbols.IsWild(outcome.Face(reel, row)))
        {
            return;
        }

        this._held[at] = true;
        this.HeldCount = this.HeldCount + 1;
    }
}
