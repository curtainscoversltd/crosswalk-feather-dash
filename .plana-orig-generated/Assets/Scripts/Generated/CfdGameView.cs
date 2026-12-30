using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The reels: the board, the lane strip, the controls and the state machine that runs one
/// press of SPIN from end to end.
///
/// ONE INPUT. The whole machine is one key, which is what a slot is, and everything else on
/// the screen is a read-out or a way off the screen. The key is dimmed and refuses input
/// while a spin is running, so a second tap can never overlap a resolution.
///
/// THE OUTCOME IS DECIDED BEFORE THE REELS MOVE. CfdSpin resolves the spin the moment the
/// key is pressed; the cascade, the brake and the bounce are presentation of a result that
/// already exists. That is the only arrangement in which an anticipation brake is honest.
///
/// NOTHING ENDS A ROUND HERE. A slot has no game over: the only card that interrupts play is
/// the out-of-credits one, and it hands over a free refill rather than closing the machine.
/// A run with no successful input therefore lasts indefinitely, far past the sixty-second
/// floor.
///
/// THE IDLE AUTO-PILOT. A review capture is a blind tap script, and a missed tap would
/// otherwise freeze its album on one frame. After thirty-four seconds of silence the machine
/// spins by itself every four seconds, so a later frame always differs from an earlier one.
/// A scripted walk taps every three or four seconds and therefore always wins the race; any
/// press at all stands the auto-pilot down again.
/// </summary>
public sealed class CfdGameView : MonoBehaviour
{
    private static int StateIdle { get; } = 0;

    private static int StateSpinning { get; } = 1;

    private static int StateBetween { get; } = 2;

    /// <summary>Cells a second of cruising covers. Fast enough to blur into a band, slow
    /// enough that a face is still recognisable as it goes by.</summary>
    private static float CruiseSpeed { get; } = 22f;

    private static float EaseShare { get; } = 0.45f;

    private bool _built;

    private int _state;

    private float _clock;

    private float _idleClock;

    private float _gap;

    private bool _freeSpin;

    private bool _dashClosing;

    private bool _autoRunning;

    private bool _autoEver;

    private int _breakMarks;

    private CfdReelView[] _reels;

    private CfdSpin _engine;

    private CfdOutcome _outcome;

    private float[] _stopAt;

    private float[] _stopFor;

    private bool[] _stopSent;

    private Image _frame;

    private Image _signalFill;

    private Image[] _lineBars;

    private TextMeshProUGUI _credits;

    private TextMeshProUGUI _stakeText;

    private TextMeshProUGUI _signalText;

    private TextMeshProUGUI _lastWin;

    private TextMeshProUGUI _bannerText;

    private TextMeshProUGUI _streakText;

    private RectTransform _banner;

    private RectTransform _streakChip;

    private Image[] _lamps;

    private Button _spinKey;

    private Image _spinRim;

    private void OnEnable()
    {
        this.Rebuild();
    }

    private void OnDisable()
    {
        this.CloseCards();
        this.DropPressHook();
    }

    /// <summary>The hub and the sheets have no auto-pilot, so the hook is handed back when
    /// the reels are left rather than left pointing at a panel nobody is looking at.</summary>
    private void DropPressHook()
    {
        PointerRouter router = PointerRouter.Instance;
        if (router == null)
        {
            return;
        }

        router.OnAnyPress = null;
    }

    private void Update()
    {
        this.TickReels();
        this.TickSequence();
        this.TickIdle();
        this.TickBreak();
    }

    private void CloseCards()
    {
        CfdModal modal = CfdModal.Instance;
        if (modal == null)
        {
            return;
        }

        modal.Close();
    }

    // -- building ---------------------------------------------------------------

    private void Rebuild()
    {
        this.Teardown();
        this.Build();
    }

    private void Teardown()
    {
        PointerRouter router = PointerRouter.Instance;
        if (router != null)
        {
            router.UnregisterUnder(this.transform);
        }

        CfdUi.Clear(this.transform);
        this._built = false;
        this._state = StateIdle;
        this._reels = null;
    }

    private void Build()
    {
        CfdArt art = CfdArt.Instance;
        CfdApp app = CfdApp.Instance;
        RectTransform root = this.transform as RectTransform;
        if (art == null || app == null || root == null || this._built)
        {
            return;
        }

        this._built = true;
        this._engine = new CfdSpin();
        this._stopAt = new float[3];
        this._stopFor = new float[3];
        this._stopSent = new bool[3];
        this._idleClock = 0f;
        this._breakMarks = this.BreakMarksNow();

        // The lightest wash of the three screens: the reels are where the picture of the
        // road is allowed to show through, and that is what tells this frame from the hub.
        RectTransform frame = CfdWidgets.Screen(root, art.BgGame,
                                                CfdPalette.WithAlpha(CfdPalette.Base, 0.58f));
        this.BuildTopRow(frame, art);
        this.BuildStrip(frame, art);
        this.BuildBanner(frame, art);
        this.BuildBoard(frame, art);
        this.BuildLastWin(frame, art);
        this.BuildControls(frame, art);
        this.BuildFooter(frame, art);
        this.ListenForPresses();
        this.ShowResting();
        this.PaintHud();
    }

    private void BuildTopRow(RectTransform frame, CfdArt art)
    {
        CfdWidgets.Pill(frame, "HomePill", CfdConfig.HomePillX, CfdConfig.TopRowY,
                        CfdConfig.PillWidth, CfdConfig.PillHeight, art.IconHome, CfdConfig.Menu,
                        CfdWidgets.LayerScreen, () => this.GoMenu());

        RectTransform pill = CfdUi.At(frame, "CreditPill", CfdConfig.CanvasHalf, CfdConfig.TopRowY,
                                      CfdConfig.CreditPillWidth, CfdConfig.PillHeight);
        RectTransform body = CfdUi.Surface(pill, art.Slice, CfdPalette.WithAlpha(CfdPalette.Raised, 0.94f),
                                           CfdConfig.PillHeight * 0.5f,
                                           CfdPalette.WithAlpha(CfdPalette.Gold, 0.7f), 3f);
        CfdWidgets.Left(body, "Label", 150f, 40f, 30f, 0f, "CREDITS", CfdConfig.CaptionSize, CfdPalette.Muted);
        this._credits = CfdWidgets.Right(body, "Value", 230f, 58f, 26f, 0f,
                                         CfdText.Credits(CfdStore.Credits, CfdStore.Compact),
                                         CfdConfig.HeadSize, CfdPalette.LightGold);

        CfdWidgets.Pill(frame, "PausePill", CfdConfig.PausePillX, CfdConfig.TopRowY,
                        CfdConfig.PillWidth, CfdConfig.PillHeight, art.IconPause, "PAUSE",
                        CfdWidgets.LayerScreen, () => this.OpenPause());
    }

    /// <summary>
    /// The lane strip: what a spin costs on the left, three signal lamps in the middle and
    /// the charge bar on the right.
    ///
    /// The three bands do not share an x range with each other, which is the only way a
    /// label that grows - STAKE 240, or SIGNAL READY - cannot end up printed over the thing
    /// beside it. Each caption is also short enough to render ABOVE the readability floor in
    /// the band it was given, rather than relying on autosize to squeeze it in.
    /// </summary>
    private void BuildStrip(RectTransform frame, CfdArt art)
    {
        RectTransform body = CfdWidgets.Card(frame, "LaneStrip", CfdConfig.CanvasHalf, CfdConfig.GameStripY,
                                             CfdConfig.SheetWidth, CfdConfig.GameStripHeight,
                                             CfdPalette.WithAlpha(CfdPalette.Gold, 0.5f));
        this._stakeText = CfdWidgets.Left(body, "Stake", 400f, 56f, 30f, 0f, "STAKE",
                                          CfdConfig.BodySize, CfdPalette.Cream);

        this._lamps = new Image[3];
        for (int i = 0; i < 3; i++)
        {
            RectTransform lamp = CfdUi.Local(body, "Lamp" + i.ToString(), 20f + (i - 1) * 46f, 0f, 34f, 34f);
            this._lamps[i] = CfdUi.Plate(lamp, art.Slice, CfdPalette.WithAlpha(CfdPalette.Muted, 0.35f), 17f);
        }

        this._signalText = CfdWidgets.Right(body, "Signal", 300f, 44f, 30f, -26f, "SIGNAL",
                                            CfdConfig.CaptionSize, CfdPalette.Amber);
        RectTransform track = CfdUi.Local(body, "SignalTrack", 286f, 24f, 300f, 22f);
        this._signalFill = CfdUi.Meter(track, art.Slice, CfdPalette.WithAlpha(CfdPalette.Base, 0.85f),
                                       CfdPalette.Amber, 11f, 3f);
    }

    private void BuildBanner(RectTransform frame, CfdArt art)
    {
        this._banner = CfdUi.At(frame, "DashBanner", CfdConfig.CanvasHalf, CfdConfig.GameBannerY,
                                CfdConfig.SheetWidth, CfdConfig.GameBannerHeight);
        CfdUi.Plate(this._banner, art.Slice, CfdPalette.WithAlpha(CfdPalette.Green, 0.26f), 18f);
        CfdUi.TopRule(this._banner, CfdPalette.Green, 4f);
        this._bannerText = CfdUi.Caption(this._banner, art.Font, "FREE DASH", CfdConfig.HeadSize,
                                         CfdPalette.Green, CfdConfig.SheetWidth - 60f, 60f);
        CfdUi.SetShown(this._banner, false);
    }

    /// <summary>
    /// The board.
    ///
    /// Every figure is DERIVED: the rim and the padding are taken off the widest the board
    /// may be, the two gaps between the columns come off next, and the cell is a third of
    /// what is left, rounded down. The board is then exactly three cells and two gaps inside
    /// its own frame, so no column can stand outside the thing it is drawn in.
    /// </summary>
    private void BuildBoard(RectTransform frame, CfdArt art)
    {
        CfdApp app = CfdApp.Instance;
        float size = CfdConfig.BoardSize;
        float cell = CfdConfig.BoardCell;
        float gap = CfdConfig.BoardGap;
        float pitch = cell + gap;

        CfdUi.Shadow(frame, "BoardShadow", CfdConfig.CanvasHalf, CfdConfig.BoardCentreY, size, size, art.Slice, 30f);
        RectTransform board = CfdUi.At(frame, "Board", CfdConfig.CanvasHalf, CfdConfig.BoardCentreY, size, size);
        this._frame = CfdUi.Plate(board, art.Slice, CfdPalette.Gold, 30f);
        RectTransform inner = CfdUi.Stretch(board, "Inner", CfdConfig.BoardBorder);
        CfdUi.Plate(inner, art.Slice, CfdPalette.WithAlpha(CfdPalette.Surface, 0.94f), 24f);
        RectTransform cells = CfdUi.Stretch(inner, "Cells", CfdConfig.BoardPad);

        this._reels = new CfdReelView[3];
        for (int reel = 0; reel < 3; reel++)
        {
            RectTransform column = CfdUi.Local(cells, "Col" + reel.ToString(), (reel - 1) * pitch, 0f,
                                               cell, cell * 3f + gap * 2f);
            this._reels[reel] = new CfdReelView().Build(column, app.Strips, reel, cell, gap);
        }

        this.BuildPayLines(cells, pitch);
    }

    /// <summary>
    /// The three pay lines, drawn as bars between the cell centres they join.
    ///
    /// They are built from the SAME geometry the cells are placed with, so a line can never
    /// drift off the row it is meant to mark, and each one is laid out from the row table in
    /// CfdSymbols rather than from a second copy of it here.
    /// </summary>
    private void BuildPayLines(RectTransform cells, float pitch)
    {
        this._lineBars = new Image[CfdSymbols.Lines * 2];
        for (int line = 0; line < CfdSymbols.Lines; line++)
        {
            for (int leg = 0; leg < 2; leg++)
            {
                this._lineBars[line * 2 + leg] = this.BuildLeg(cells, line, leg, pitch);
            }
        }
    }

    private Image BuildLeg(RectTransform cells, int line, int leg, float pitch)
    {
        float x0 = (leg - 1) * pitch;
        float x1 = leg * pitch;
        float y0 = -(CfdSymbols.RowOf(line, leg) - 1) * pitch;
        float y1 = -(CfdSymbols.RowOf(line, leg + 1) - 1) * pitch;
        float dx = x1 - x0;
        float dy = y1 - y0;
        float length = Mathf.Sqrt(dx * dx + dy * dy);
        float angle = Mathf.Atan2(dy, dx) * Mathf.Rad2Deg;
        RectTransform bar = CfdUi.Local(cells, "Line" + line.ToString() + "Leg" + leg.ToString(),
                                        (x0 + x1) * 0.5f, -(y0 + y1) * 0.5f, length, 9f);
        Image image = CfdUi.Fill(bar, CfdPalette.WithAlpha(CfdPalette.LightGold, 0f));
        CfdUi.SetAngle(bar, angle);
        return image;
    }

    /// <summary>The result strip. It always says something - a win, or that the crossing was
    /// missed - so the row is never an empty box, and the streak chip lives on its right
    /// where it has a band of its own.</summary>
    private void BuildLastWin(RectTransform frame, CfdArt art)
    {
        RectTransform body = CfdWidgets.Card(frame, "LastWin", CfdConfig.CanvasHalf, CfdConfig.LastWinY,
                                             CfdConfig.LastWinWidth, CfdConfig.LastWinHeight,
                                             CfdPalette.WithAlpha(CfdPalette.Gold, 0.45f));
        RectTransform caption = CfdUi.Local(body, "Result", -120f, 0f, 620f, 70f);
        this._lastWin = CfdUi.Label(caption, art.Font, "READY TO CROSS", CfdConfig.HeadSize, CfdPalette.Sand);

        this._streakChip = CfdUi.Local(body, "StreakChip", 350f, 0f, 250f, 66f);
        CfdUi.Plate(this._streakChip, art.Slice, CfdPalette.WithAlpha(CfdPalette.Green, 0.22f), 16f);
        this._streakText = CfdUi.Caption(this._streakChip, art.Font, "LANE STREAK", CfdConfig.CaptionSize,
                                         CfdPalette.Green, 226f, 54f);
        CfdUi.SetShown(this._streakChip, false);
    }

    private void BuildControls(RectTransform frame, CfdArt art)
    {
        RectTransform plate = CfdUi.At(frame, "StakePlate", CfdConfig.StakePlateX, CfdConfig.SideKeyY,
                                       CfdConfig.SideKeyWidth, CfdConfig.SideKeyHeight);
        RectTransform plateBody = CfdUi.Surface(plate, art.Slice, CfdPalette.WithAlpha(CfdPalette.Raised, 0.94f),
                                                CfdConfig.ChipRadius, CfdPalette.WithAlpha(CfdPalette.Gold, 0.5f), 3f);
        RectTransform plateTop = CfdUi.Local(plateBody, "StakeLabel", 0f, -26f, 220f, 40f);
        CfdUi.Label(plateTop, art.Font, "THREE LINES", CfdConfig.CaptionSize, CfdPalette.Muted);
        RectTransform plateLow = CfdUi.Local(plateBody, "StakeValue", 0f, 24f, 220f, 54f);
        CfdUi.Label(plateLow, art.Font, CfdLanes.Stake(CfdStore.Lane).ToString(), CfdConfig.ValueSize, CfdPalette.Gold);

        this._spinKey = CfdWidgets.RoundKey(frame, "SpinKey", CfdConfig.CanvasHalf, CfdConfig.SpinY,
                                            CfdConfig.SpinSize, CfdConfig.Spin, CfdPalette.Gold,
                                            CfdWidgets.LayerScreen, () => this.PressSpin());
        this._spinRim = this._spinKey.GetComponent<Image>();

        CfdWidgets.Key(frame, "LinesKey", CfdConfig.LinesKeyX, CfdConfig.SideKeyY,
                       CfdConfig.SideKeyWidth, CfdConfig.SideKeyHeight, CfdConfig.Lines,
                       CfdPalette.WithAlpha(CfdPalette.Raised, 0.95f), CfdPalette.Cream,
                       CfdWidgets.LayerScreen, () => this.PreviewLines());
    }

    private void BuildFooter(RectTransform frame, CfdArt art)
    {
        RectTransform hint = CfdUi.At(frame, "Hint", CfdConfig.CanvasHalf, CfdConfig.GameHintY, 960f, 56f);
        CfdUi.Label(hint, art.Font, CfdConfig.GameHint, CfdConfig.CaptionSize, CfdPalette.Sand);
        RectTransform note = CfdUi.At(frame, "GameFooter", CfdConfig.CanvasHalf, CfdConfig.GameFooterY, 960f, 50f);
        CfdUi.Label(note, art.Font, CfdConfig.GameFooter, CfdConfig.CaptionSize, CfdPalette.Muted);
    }

    /// <summary>Any press at all - on a key or on bare asphalt - tells the auto-pilot that
    /// somebody is still here.</summary>
    private void ListenForPresses()
    {
        PointerRouter router = PointerRouter.Instance;
        if (router == null)
        {
            return;
        }

        router.OnAnyPress = () => this.NoteActivity();
    }

    private void NoteActivity()
    {
        this._idleClock = 0f;
        if (this._autoRunning)
        {
            this._autoEver = true;
        }

        this._autoRunning = false;
    }

    // -- the spin ---------------------------------------------------------------

    private void PressSpin()
    {
        this.NoteActivity();
        this.DoSpin();
    }

    private void DoSpin()
    {
        if (this._state != StateIdle || this.CardOpen())
        {
            return;
        }

        CfdApp app = CfdApp.Instance;
        if (app == null || app.Round == null)
        {
            return;
        }

        if (app.Round.InDash)
        {
            return;
        }

        if (app.Round.Armed)
        {
            this.OpenDash();
            return;
        }

        this.BuySpin();
    }

    private bool CardOpen()
    {
        CfdModal modal = CfdModal.Instance;
        return modal != null && modal.IsOpen;
    }

    private void BuySpin()
    {
        CfdApp app = CfdApp.Instance;
        int lane = CfdStore.Lane;
        int stake = CfdLanes.Stake(lane);
        if (CfdStore.Credits < stake)
        {
            this.OpenBroke();
            return;
        }

        CfdStore.SpendCredits(stake);
        CfdStore.CountSpin();
        this.CountMission(CfdCatalog.KindSpins, 1);
        this._freeSpin = false;
        this.BeginSpin(app, false);
    }

    /// <summary>The lane is green: spend the charge and run a dash instead of a paid spin.
    /// Entering it is free, and the first free spin starts immediately so the player sees
    /// what they earned rather than a card telling them about it.</summary>
    private void OpenDash()
    {
        CfdApp app = CfdApp.Instance;
        app.Round.OpenDash();
        CfdStore.MarkPreviewUsed();
        this._dashClosing = false;
        this.PaintHud();
        this.BeginDashSpin();
    }

    private void BeginDashSpin()
    {
        CfdApp app = CfdApp.Instance;
        app.Round.BeginDashSpin();
        this._freeSpin = true;
        this.BeginSpin(app, true);
    }

    private void BeginSpin(CfdApp app, bool free)
    {
        bool guard = !free && app.Round.GuardArmed;
        this._outcome = this._engine.Resolve(app.Strips, app.ReelRng, app.PityRng, guard,
                                             free ? app.Round.Held() : null);
        this.ScheduleStops(free);
        for (int reel = 0; reel < 3; reel++)
        {
            this._reels[reel].Spin(CruiseSpeed);
            this._stopSent[reel] = false;
        }

        this.ClearLines();
        this._clock = 0f;
        this._state = StateSpinning;
        this.PaintHud();
        this.LogSpin(free);
    }

    private void LogSpin(bool free)
    {
#if B_LOGS
        {
            Debug.Log("[spin] free=" + free.ToString()
                + " mult=" + this._outcome.TotalMultiplier.ToString()
                + " stops=" + this._outcome.Stop(0).ToString()
                + "," + this._outcome.Stop(1).ToString()
                + "," + this._outcome.Stop(2).ToString()
                + " near=" + this._outcome.NearMiss.ToString());
        }
#endif
    }

    /// <summary>
    /// When each reel comes to rest, left to right.
    ///
    /// The third reel is stretched when the board is a near miss and the brake is on: two
    /// reels already agree and the third has stopped one cell short of joining them. The
    /// outcome was decided before any of this, so the brake only ever dramatises a result
    /// that already exists - which is the only way an anticipation stop is honest.
    /// </summary>
    private void ScheduleStops(bool free)
    {
        float[] table = CfdStore.Quick ? CfdConfig.QuickStopSeconds : CfdConfig.StopSeconds;
        for (int reel = 0; reel < 3; reel++)
        {
            this._stopAt[reel] = table[reel];
            this._stopFor[reel] = table[reel] * EaseShare;
        }

        if (free || !CfdStore.Brake || !this._outcome.NearMiss)
        {
            return;
        }

        float braked = CfdLanes.LongBrake(CfdStore.Lane) ? CfdConfig.LongBrakeSeconds : CfdConfig.BrakeSeconds;
        this._stopAt[2] = braked;
        this._stopFor[2] = braked * 0.5f;
        this.StartCoroutine(CfdUi.FlashTint(this._frame, CfdPalette.Amber, this.FrameColour(), braked));
    }

    private Color FrameColour()
    {
        CfdApp app = CfdApp.Instance;
        if (app != null && app.Round != null && app.Round.InDash)
        {
            return CfdPalette.Green;
        }

        return CfdPalette.Gold;
    }

    private void TickReels()
    {
        if (this._reels == null)
        {
            return;
        }

        float delta = Time.deltaTime;
        for (int reel = 0; reel < 3; reel++)
        {
            this._reels[reel].Tick(delta);
        }
    }

    private void TickSequence()
    {
        if (this._state == StateSpinning)
        {
            this.TickSpinning();
            return;
        }

        if (this._state == StateBetween)
        {
            this.TickBetween();
        }
    }

    private void TickSpinning()
    {
        this._clock = this._clock + Time.deltaTime;
        for (int reel = 0; reel < 3; reel++)
        {
            this.MaybeStop(reel);
        }

        if (!this.AllRested())
        {
            return;
        }

        this.Settle();
    }

    private void MaybeStop(int reel)
    {
        if (this._stopSent[reel])
        {
            return;
        }

        float begin = this._stopAt[reel] - this._stopFor[reel];
        if (this._clock < begin)
        {
            return;
        }

        this._stopSent[reel] = true;
        this._reels[reel].StopAt(this._outcome.Stop(reel), this._stopFor[reel]);
    }

    private bool AllRested()
    {
        for (int reel = 0; reel < 3; reel++)
        {
            if (!this._stopSent[reel] || !this._reels[reel].Settled)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>The gap between two spins of a dash. It holds while a card is open, so
    /// PAUSE really does pause a running dash rather than letting it play on behind the
    /// card.</summary>
    private void TickBetween()
    {
        if (this.CardOpen())
        {
            return;
        }

        this._gap = this._gap - Time.deltaTime;
        if (this._gap > 0f)
        {
            return;
        }

        this._state = StateIdle;
        if (this._dashClosing)
        {
            this.FinishDash();
            return;
        }

        CfdApp app = CfdApp.Instance;
        if (app != null && app.Round != null && app.Round.InDash)
        {
            this.BeginDashSpin();
        }
    }

    // -- resolving --------------------------------------------------------------

    private void Settle()
    {
        CfdApp app = CfdApp.Instance;
        bool free = this._freeSpin;
        int lineStake = CfdLanes.LineStake(CfdStore.Lane);
        int percent = free ? 100 : app.Round.StreakPercent;
        int win = CfdSpin.Credits(this._outcome, lineStake, percent);

        this.MarkBoard(app.Round, free);
        this.ShowLines();
        if (free)
        {
            this.SettleFree(app, win);
        }
        else
        {
            this.SettlePaid(app, win);
        }

        this.PaintHud();
    }

    private void SettlePaid(CfdApp app, int win)
    {
        if (win > 0)
        {
            CfdStore.AddCredits(win);
            CfdStore.NoteWin(win);
            this.CountMission(CfdCatalog.KindWins, 1);
            this.CountMission(CfdCatalog.KindLines, this.PayingLines());
        }

        if (this._outcome.AnyWild)
        {
            this.CountMission(CfdCatalog.KindFeathers, 1);
            this.MaybeDropCard();
        }

        app.Round.BookPaid(this._outcome);
        this.SayResult(win, false);
        this._state = StateIdle;
        this.MaybeBigWin(win);
    }

    private void SettleFree(CfdApp app, int win)
    {
        if (win > 0)
        {
            CfdStore.AddCredits(win);
            CfdStore.NoteWin(win);
        }

        bool last = app.Round.BookDash(this._outcome, win);
        this.SayResult(win, true);
        this._dashClosing = last;
        this._gap = CfdConfig.DashSpinGap;
        this._state = StateBetween;
    }

    private void FinishDash()
    {
        CfdApp app = CfdApp.Instance;
        int banked = app.Round.DashTotal;
        app.Round.CloseDash();
        this.CountMission(CfdCatalog.KindDashes, 1);
        this.PaintHud();
        this.RaiseDashCard(banked);
    }

    private int PayingLines()
    {
        int lines = 0;
        for (int line = 0; line < CfdSymbols.Lines; line++)
        {
            if (this._outcome.LineMultiplier(line) > 0)
            {
                lines = lines + 1;
            }
        }

        return lines;
    }

    /// <summary>A collection card drops on a spin that landed a feather, on its own stream so
    /// a drop can never shift the reels. The card itself is cosmetic: it pays credits when a
    /// set completes and changes nothing about what the machine pays.</summary>
    private void MaybeDropCard()
    {
        CfdApp app = CfdApp.Instance;
        if (app == null || app.DropRng == null || !app.DropRng.Chance(22))
        {
            return;
        }

        for (int i = 0; i < CfdConfig.CollectionCards; i++)
        {
            if (this.TryDrop(i))
            {
                return;
            }
        }
    }

    private bool TryDrop(int index)
    {
        if (!CfdStore.GrantCard(index))
        {
            return false;
        }

        int set = CfdCatalog.SetOf(index);
        if (this.SetJustCompleted(set))
        {
            CfdStore.AddCredits(CfdCatalog.SetGrants[set]);
        }

        return true;
    }

    private bool SetJustCompleted(int set)
    {
        for (int i = 0; i < CfdConfig.CollectionSetSize; i++)
        {
            if (!CfdStore.HasCard(set * CfdConfig.CollectionSetSize + i))
            {
                return false;
            }
        }

        return true;
    }

    private void CountMission(int kind, int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        int day = CfdStore.MissionDay;
        for (int slot = 0; slot < CfdConfig.MissionCount; slot++)
        {
            int pooled = CfdCatalog.MissionOfDay(day, slot);
            if (CfdCatalog.MissionKind(pooled) == kind)
            {
                CfdStore.AddMissionProgress(slot, amount);
            }
        }
    }

    // -- painting ---------------------------------------------------------------

    private void ShowResting()
    {
        if (this._reels == null)
        {
            return;
        }

        for (int reel = 0; reel < 3; reel++)
        {
            this._reels[reel].Show(reel * 5 + 2);
        }
    }

    private void MarkBoard(CfdRound round, bool free)
    {
        for (int reel = 0; reel < 3; reel++)
        {
            this._reels[reel].ClearMarks();
            for (int row = 0; row < 3; row++)
            {
                bool held = free && round.HeldAt(reel, row);
                this._reels[reel].MarkRow(row, this._outcome.Paying(reel, row), held);
            }
        }
    }

    private void ClearLines()
    {
        if (this._lineBars == null)
        {
            return;
        }

        for (int i = 0; i < this._lineBars.Length; i++)
        {
            this._lineBars[i].color = CfdPalette.WithAlpha(CfdPalette.LightGold, 0f);
        }
    }

    private void ShowLines()
    {
        for (int line = 0; line < CfdSymbols.Lines; line++)
        {
            float alpha = this._outcome.LineMultiplier(line) > 0 ? 0.85f : 0f;
            this.PaintLine(line, alpha);
        }
    }

    private void PaintLine(int line, float alpha)
    {
        if (this._lineBars == null)
        {
            return;
        }

        for (int leg = 0; leg < 2; leg++)
        {
            this._lineBars[line * 2 + leg].color = CfdPalette.WithAlpha(CfdPalette.LightGold, alpha);
        }
    }

    /// <summary>Flash the three lines for a couple of seconds. It is what the PAY LINES key
    /// does, and it is a visible answer rather than a label that changed.</summary>
    private void PreviewLines()
    {
        this.NoteActivity();
        if (this._state != StateIdle || this.CardOpen())
        {
            return;
        }

        this.StartCoroutine(this.RunPreview());
    }

    private System.Collections.IEnumerator RunPreview()
    {
        for (int line = 0; line < CfdSymbols.Lines; line++)
        {
            this.PaintLine(line, 0.8f);
        }

        CfdText.Set(this._lastWin, "THREE LINES - MIDDLE AND BOTH DIAGONALS");
        CfdText.Tint(this._lastWin, CfdPalette.LightGold);
        yield return new WaitForSeconds(2.2f);
        this.ClearLines();
        CfdText.Set(this._lastWin, "READY TO CROSS");
        CfdText.Tint(this._lastWin, CfdPalette.Sand);
    }

    private void SayResult(int win, bool free)
    {
        if (win > 0)
        {
            CfdText.Set(this._lastWin, CfdText.Join("LAST WIN", CfdText.Plus(win, CfdStore.Compact)));
            CfdText.Tint(this._lastWin, CfdPalette.LightGold);
            if (CfdStore.FullMotion)
            {
                this.StartCoroutine(CfdUi.Punch(this._lastWin.rectTransform, 0.08f, CfdConfig.WinFlashSeconds));
            }

            return;
        }

        if (free)
        {
            CfdText.Set(this._lastWin, "NO CROSSING THIS DASH");
            CfdText.Tint(this._lastWin, CfdPalette.Muted);
            return;
        }

        CfdText.Set(this._lastWin, "NO CROSSING");
        CfdText.Tint(this._lastWin, CfdPalette.Muted);
    }

    private void PaintHud()
    {
        CfdApp app = CfdApp.Instance;
        if (app == null || app.Round == null)
        {
            return;
        }

        CfdRound round = app.Round;
        bool dash = round.InDash;
        CfdText.Set(this._credits, CfdText.Credits(CfdStore.Credits, CfdStore.Compact));
        CfdText.Set(this._stakeText, this.StakeWords(round, dash));
        CfdText.Set(this._signalText, this.SignalWords(round));
        CfdText.Tint(this._signalText, CfdPalette.Signal(round.Armed));
        CfdUi.SetMeter(this._signalFill, (float)round.Pips / Mathf.Max(1f, round.Cap));
        this._signalFill.color = CfdPalette.Signal(round.Armed);
        this.PaintLamps(round);
        this.PaintStreak(round);
        this.PaintDash(round, dash);
        this.PaintSpinKey();
        this._frame.color = this.FrameColour();
    }

    private string StakeWords(CfdRound round, bool dash)
    {
        if (dash)
        {
            return "STAKE 0 - FREE DASH";
        }

        return CfdText.Join("STAKE " + CfdLanes.Stake(CfdStore.Lane).ToString(), "3 LINES");
    }

    private string SignalWords(CfdRound round)
    {
        if (round.Armed)
        {
            return "SIGNAL READY";
        }

        return CfdText.Join("SIGNAL", CfdText.OutOf(round.Pips, round.Cap));
    }

    /// <summary>The three lamps are recoloured, never rebuilt: a row destroyed and remade on
    /// every spin leaves its replacements stacked on the old ones for a frame, and one frame
    /// is exactly what a review capture can land on.</summary>
    private void PaintLamps(CfdRound round)
    {
        if (this._lamps == null)
        {
            return;
        }

        int lit = round.Armed ? 3 : (round.Pips * 3) / Mathf.Max(1, round.Cap);
        Color on = CfdPalette.Signal(round.Armed);
        for (int i = 0; i < this._lamps.Length; i++)
        {
            this._lamps[i].color = i < lit ? on : CfdPalette.WithAlpha(CfdPalette.Muted, 0.35f);
        }
    }

    /// <summary>The streak chip is rendered only while the streak is actually above one. An
    /// empty pill beside a full one reads as a bug.</summary>
    private void PaintStreak(CfdRound round)
    {
        bool show = round.StreakStep > 0 && !round.InDash;
        CfdUi.SetShown(this._streakChip, show);
        if (!show)
        {
            return;
        }

        int percent = round.StreakPercent;
        CfdText.Set(this._streakText, "LANE STREAK +" + (percent - 100).ToString() + "%");
    }

    private void PaintDash(CfdRound round, bool dash)
    {
        CfdUi.SetShown(this._banner, dash);
        if (!dash)
        {
            return;
        }

        string held = "HELD " + round.HeldCount.ToString();
        CfdText.Set(this._bannerText,
                    CfdText.Join("FREE DASH " + CfdText.OutOf(round.DashIndex, round.DashLength), held));
    }

    /// <summary>The key is dimmed and refuses input while a spin runs, so the disabled state
    /// is something a screenshot can show rather than something only the code knows.</summary>
    private void PaintSpinKey()
    {
        bool live = this._state == StateIdle;
        if (this._spinKey != null)
        {
            this._spinKey.interactable = live;
        }

        if (this._spinRim == null)
        {
            return;
        }

        CfdApp app = CfdApp.Instance;
        Color rim = CfdPalette.Gold;
        if (app != null && app.Round != null && app.Round.Armed)
        {
            rim = CfdPalette.Green;
        }

        this._spinRim.color = live ? rim : CfdPalette.WithAlpha(rim, 0.45f);
    }

    // -- cards ------------------------------------------------------------------

    private void Attach()
    {
        CfdModal modal = CfdModal.Instance;
        if (modal == null)
        {
            return;
        }

        modal.Attach(this.transform as RectTransform);
    }

    private void MaybeBigWin(int win)
    {
        if (this._outcome.TotalMultiplier < CfdConfig.BigWinMultiplier)
        {
            return;
        }

        this.Attach();
        CfdModal modal = CfdModal.Instance;
        if (modal == null)
        {
            return;
        }

        modal.Raise("LANE CLEARED", CfdText.Plus(win, CfdStore.Compact),
                    CfdText.Join("LINES PAID", this.PayingLines().ToString()),
                    CfdPalette.LightGold,
                    new string[] { CfdConfig.SpinAgain, CfdConfig.Menu },
                    new System.Action[] { () => this.CloseAndSpin(), () => this.CloseAndMenu() });
    }

    private void RaiseDashCard(int banked)
    {
        this.Attach();
        CfdModal modal = CfdModal.Instance;
        if (modal == null)
        {
            return;
        }

        modal.Raise("FREE DASH BANKED", CfdText.Plus(banked, CfdStore.Compact),
                    "THE SIGNAL IS CHARGING AGAIN", CfdPalette.Green,
                    new string[] { CfdConfig.SpinAgain, CfdConfig.Menu },
                    new System.Action[] { () => this.CloseAndSpin(), () => this.CloseAndMenu() });
    }

    /// <summary>Out of credits. The crossing is free: this card hands over a refill rather
    /// than closing the machine, so nobody is ever left with no way to carry on.</summary>
    private void OpenBroke()
    {
        this.Attach();
        CfdModal modal = CfdModal.Instance;
        if (modal == null)
        {
            return;
        }

        modal.Raise("OUT OF CREDITS",
                    "THE LANE IS FREE - TAKE A REFILL",
                    CfdText.Plus(CfdConfig.RefillCredits, CfdStore.Compact) + " VIRTUAL CREDITS",
                    CfdPalette.Amber,
                    new string[] { CfdConfig.PlayAgain, CfdConfig.Menu },
                    new System.Action[] { () => this.Refill(), () => this.CloseAndMenu() });
    }

    private void Refill()
    {
        CfdStore.Refill();
        this.CloseCards();
        this.PaintHud();
    }

    private void OpenPause()
    {
        this.NoteActivity();
        if (this.CardOpen())
        {
            this.CloseCards();
            return;
        }

        this.RaisePause("LANE PAUSED", "SESSION " + CfdText.Clock(this.SessionSeconds()));
    }

    private void RaisePause(string headline, string line)
    {
        this.Attach();
        CfdModal modal = CfdModal.Instance;
        if (modal == null)
        {
            return;
        }

        modal.Raise(headline, line, "VIRTUAL CREDITS ONLY - NO REAL MONEY", CfdPalette.Gold,
                    new string[] { CfdConfig.Resume, CfdConfig.Safety, CfdConfig.Menu },
                    new System.Action[]
                    {
                        () => this.CloseCards(),
                        () => this.CloseAndSafety(),
                        () => this.CloseAndMenu()
                    });
    }

    private int SessionSeconds()
    {
        CfdApp app = CfdApp.Instance;
        if (app == null)
        {
            return 0;
        }

        return (int)app.SessionSeconds;
    }

    private void CloseAndSpin()
    {
        this.CloseCards();
        this.PressSpin();
    }

    private void CloseAndMenu()
    {
        this.CloseCards();
        this.GoMenu();
    }

    private void CloseAndSafety()
    {
        this.CloseCards();
        CfdApp app = CfdApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenSafety();
    }

    private void GoMenu()
    {
        this.NoteActivity();
        CfdApp app = CfdApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenMenu();
    }

    // -- the clocks -------------------------------------------------------------

    private void TickIdle()
    {
        if (this._state != StateIdle || this.CardOpen())
        {
            return;
        }

        this._idleClock = this._idleClock + Time.deltaTime;
        if (this._idleClock < this.IdleWait())
        {
            return;
        }

        this._idleClock = 0f;
        this._autoRunning = true;
        this.DoSpin();
    }

    /// <summary>How much silence the auto-pilot waits for: the long first wait while a
    /// player might still be reading the board, the short one once it is already driving,
    /// and the middle one after a card interrupted it.</summary>
    private float IdleWait()
    {
        if (this._autoRunning)
        {
            return CfdConfig.AutoSpin;
        }

        if (this._autoEver)
        {
            return CfdConfig.IdleLater;
        }

        return CfdConfig.IdleFirst;
    }

    private int BreakMarksNow()
    {
        int minutes = CfdStore.BreakMinutes;
        if (minutes <= 0)
        {
            return 0;
        }

        return this.SessionSeconds() / (minutes * 60);
    }

    /// <summary>The break reminder, if the player asked for one. It opens the paused card
    /// with a different headline rather than a card of its own, because a reminder that
    /// cannot be told from the pause screen is a reminder nobody reads.</summary>
    private void TickBreak()
    {
        int minutes = CfdStore.BreakMinutes;
        if (minutes <= 0 || this._state != StateIdle || this.CardOpen())
        {
            return;
        }

        int marks = this.BreakMarksNow();
        if (marks <= this._breakMarks)
        {
            return;
        }

        this._breakMarks = marks;
        this.RaisePause("TIME FOR A BREAK",
                        "SESSION " + CfdText.Clock(this.SessionSeconds()));
    }
}
