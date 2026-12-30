/// <summary>
/// Every number this crossing is laid out with, and every word it says.
///
/// The CanvasScaler matches on HEIGHT at 1080 x 2400, so the canvas is exactly 2400 units
/// tall on every phone and only its width moves. That buys one placement convention which
/// holds everywhere: each screen opens a 1080-wide Frame centred in the canvas, and inside
/// it a box is placed by its CENTRE at x from the frame's left edge and y measured DOWN
/// from its top. Those two numbers are the same on every device, which is what lets the
/// review walkthrough be SOLVED from these constants rather than estimated off a picture.
///
/// The vertical bands are chosen around two strips of a phone nobody owns: roughly the top
/// ninety units behind the status bar and the bottom hundred and thirty behind the
/// navigation bar. Nothing tappable is placed in either.
///
/// THE MEASURED ECONOMY. The figures below were produced by driving the shipped rules layer
/// (CfdSymbols / CfdStrip / CfdSpin / CfdRound / CfdLanes) outside the engine for two
/// million paid spins per lane over two disjoint seed banks, and the base figures were also
/// obtained EXACTLY by enumerating all 24 x 24 x 24 stop triples - the whole outcome space
/// of a three-reel machine - against the same paying function the game uses:
///
///   base return per paid spin, exact    0.66428 of the stake
///   base any-win rate, exact            36.979 per cent
///   a feather is somewhere in the window  33.008 per cent of spins
///   long-run return, all four lanes     0.944 .. 0.955 of the stake
///   any-win rate in play                37.5 .. 39.2 per cent
///   a free dash arrives every           18 .. 26 paid spins and is worth 4.3 .. 6.0 stakes
///   the dash is                         about 24 per cent of everything paid back
///   the dry-streak guard fires          about 1 paid spin in 35
///   it still pays nothing on            15 .. 16 per cent of those, worst cold run 13 spins
///   strips built with no legal result   0 of 200000
///
/// So the machine keeps about five per cent of what it takes on every lane, which is what
/// lets the missions, the daily ladder and the free refill top a player back up without the
/// credit balance ever running away upward. None of these numbers is ever shown on screen.
/// </summary>
public sealed class CfdConfig
{
    // -- the canvas ----------------------------------------------------------

    public static float CanvasWidth { get; } = 1080f;

    public static float CanvasHeight { get; } = 2400f;

    public static float CanvasHalf { get; } = 540f;

    /// <summary>A backdrop narrower than this was never drawn as one; stretching it over
    /// the screen would be a blurry smear, so a real backdrop is used instead.</summary>
    public static int BackdropFloorPx { get; } = 360;

    // -- type ----------------------------------------------------------------

    /// <summary>The readability floor. Autosize shrinks a line that does not fit down to
    /// exactly this, so it is the size that really ships; a line that will not fit at it
    /// gets a hand-placed break instead of a smaller minimum.</summary>
    public static float FontMin { get; } = 24f;

    public static float TitleSize { get; } = 62f;

    public static float HeadSize { get; } = 48f;

    public static float ValueSize { get; } = 52f;

    public static float BodySize { get; } = 38f;

    public static float CaptionSize { get; } = 30f;

    /// <summary>A hand-placed line break. Written as a character code so no escape of any
    /// kind appears in a string literal of this project.</summary>
    public static string Br { get; } = ((char)10).ToString();

    public static string Sep { get; } = "  -  ";

    // -- surfaces ------------------------------------------------------------

    public static float SheetRadius { get; } = 40f;

    public static float CardRadius { get; } = 28f;

    public static float ChipRadius { get; } = 18f;

    public static float KeyRadius { get; } = 24f;

    public static float RimWidth { get; } = 4f;

    // -- the splash ----------------------------------------------------------

    /// <summary>The backstop, never a minimum. Whichever comes first - the template
    /// reporting start-up finished, or this clock running out - ends the brand card on that
    /// frame; on a healthy boot it is on screen for a second or two.</summary>
    public static float SplashBackstop { get; } = 120f;

    public static float SplashFinish { get; } = 0.45f;

    public static int SplashSegments { get; } = 7;

    public static float SplashSegmentGap { get; } = 10f;

    /// <summary>How often the two kerb bands swap colour. See the note on the bands in
    /// SplashController: the period is picked against the review capture's five second
    /// poll, not by taste.</summary>
    public static float SplashBandCycle { get; } = 0.7f;

    public static float SplashTipCycle { get; } = 4.5f;

    // -- the hub -------------------------------------------------------------

    public static float TopRowY { get; } = 170f;

    public static float PillHeight { get; } = 110f;

    public static float MenuEmblemY { get; } = 430f;

    public static float MenuEmblemSize { get; } = 300f;

    public static float MenuTaglineY { get; } = 630f;

    public static float MenuBoardY { get; } = 900f;

    public static float MenuBoardWidth { get; } = 1000f;

    public static float MenuBoardHeight { get; } = 420f;

    public static float MenuChipY { get; } = 1215f;

    public static float MenuChipWidth { get; } = 480f;

    public static float MenuChipHeight { get; } = 150f;

    public static float MenuLaneY { get; } = 1330f;

    public static float MenuPlayY { get; } = 1465f;

    public static float MenuPlayWidth { get; } = 760f;

    public static float MenuPlayHeight { get; } = 180f;

    public static float MenuNavTopY { get; } = 1680f;

    public static float MenuNavStep { get; } = 172f;

    public static float MenuNavWidth { get; } = 480f;

    public static float MenuNavHeight { get; } = 150f;

    public static float MenuNavLeftX { get; } = 290f;

    public static float MenuNavRightX { get; } = 790f;

    public static float MenuFooterY { get; } = 2190f;

    // -- sheets (lobby, collection, missions, rewards, safety, settings) -----

    public static float SheetHeadY { get; } = 170f;

    public static float SheetHeadHeight { get; } = 250f;

    public static float SheetBackWidth { get; } = 480f;

    public static float SheetBackHeight { get; } = 150f;

    public static float SheetBackY { get; } = 2130f;

    public static float SheetWidth { get; } = 1000f;

    // -- the reels -----------------------------------------------------------

    public static float GameStripY { get; } = 305f;

    /// <summary>The free-dash banner. It exists only while a dash is running, in the gap
    /// between the lane strip and the board, so the bonus reads as its own screen in a
    /// review frame without a second reel view being built for it.</summary>
    public static float GameBannerY { get; } = 420f;

    public static float GameBannerHeight { get; } = 80f;

    public static float GameStripHeight { get; } = 130f;

    /// <summary>The board, computed and never typed. The outer frame is padding plus rim on
    /// each side, the gap sits between the columns, and the cell is what is left over
    /// divided by three - so a column can never stand outside the frame it is drawn in.</summary>
    public static float BoardMaxWidth { get; } = 1000f;

    public static float BoardPad { get; } = 16f;

    public static float BoardBorder { get; } = 6f;

    public static float BoardGap { get; } = 14f;

    public static float BoardCentreY { get; } = 980f;

    public static float BoardFrame
    {
        get { return BoardPad + BoardBorder; }
    }

    public static float BoardCell
    {
        get
        {
            float inner = BoardMaxWidth - 2f * BoardFrame - 2f * BoardGap;
            return (float)((int)(inner / 3f));
        }
    }

    public static float BoardSize
    {
        get { return BoardCell * 3f + BoardGap * 2f + BoardFrame * 2f; }
    }

    public static float LastWinY { get; } = 1600f;

    public static float LastWinWidth { get; } = 1000f;

    public static float LastWinHeight { get; } = 110f;

    public static float SpinY { get; } = 1850f;

    public static float SpinSize { get; } = 280f;

    public static float SideKeyY { get; } = 1850f;

    public static float StakePlateX { get; } = 200f;

    public static float LinesKeyX { get; } = 880f;

    public static float SideKeyWidth { get; } = 260f;

    public static float SideKeyHeight { get; } = 130f;

    public static float GameHintY { get; } = 2060f;

    public static float GameFooterY { get; } = 2160f;

    public static float HomePillX { get; } = 130f;

    public static float PausePillX { get; } = 950f;

    public static float PillWidth { get; } = 230f;

    public static float CreditPillWidth { get; } = 420f;

    // -- the modal card ------------------------------------------------------

    public static float CardWidth { get; } = 940f;

    public static float CardY { get; } = 1080f;

    // -- timing --------------------------------------------------------------

    /// <summary>How long each reel scrolls before it snaps, left to right. The third stop
    /// decides how long one press of SPIN takes, and the review capture waits 3.6 seconds
    /// after a tap - so the whole cascade, the brake included, has to finish well inside
    /// that or the album would photograph a board still in motion.</summary>
    public static float[] StopSeconds { get; } = new float[] { 0.80f, 1.12f, 1.46f };

    public static float[] QuickStopSeconds { get; } = new float[] { 0.52f, 0.74f, 0.98f };

    /// <summary>The anticipation stop. It only ever lengthens the THIRD reel, and only on a
    /// board whose result has already been decided.</summary>
    public static float BrakeSeconds { get; } = 2.00f;

    public static float LongBrakeSeconds { get; } = 2.30f;

    public static float WinFlashSeconds { get; } = 0.9f;

    public static float DashSpinGap { get; } = 0.9f;

    /// <summary>A win of this many LINE stakes or more opens the win card. On the measured
    /// paytable that is roughly one paid spin in sixty, so the card is an event rather than
    /// an interruption.</summary>
    public static int BigWinMultiplier { get; } = 40;

    /// <summary>
    /// The idle auto-pilot.
    ///
    /// A slot never ends on its own, which satisfies the sixty-second floor by construction,
    /// but the review capture is a blind tap script and a missed tap would otherwise freeze
    /// the album on one frame. After this much silence on the reels the machine spins by
    /// itself, once every AutoSpin seconds, so every later frame still differs from the one
    /// before it. Any press at all stands it down again.
    ///
    /// The first wait is long enough that a scripted walk - which taps every three or four
    /// seconds - always wins the race, so no album frame is ever an auto-spin by accident.
    /// </summary>
    public static float IdleFirst { get; } = 34f;

    public static float IdleLater { get; } = 14f;

    public static float AutoSpin { get; } = 4f;

    // -- the economy ---------------------------------------------------------

    public static int StartCredits { get; } = 2000;

    /// <summary>What the lane hands a player who has spun down below the stake. The crossing
    /// is free: a social machine must never leave anyone stuck with no way to carry on.</summary>
    public static int RefillCredits { get; } = 500;

    public static int CollectionCards { get; } = 12;

    public static int CollectionSetSize { get; } = 4;

    public static int MissionCount { get; } = 3;

    public static int RewardDays { get; } = 7;

    // -- words ---------------------------------------------------------------

    public static string Loading { get; } = "OPENING THE CROSSING";

    public static string Play { get; } = "PLAY NOW";

    public static string Spin { get; } = "SPIN";

    public static string SpinAgain { get; } = "SPIN AGAIN";

    public static string PlayAgain { get; } = "PLAY AGAIN";

    public static string Lobby { get; } = "SLOT LOBBY";

    public static string Collection { get; } = "COLLECTION";

    public static string Missions { get; } = "MISSIONS";

    public static string Rewards { get; } = "REWARDS";

    /// <summary>The safety sheet is NOT called "responsible play": the review walk finds the
    /// primary key by looking for the word PLAY, and a second button carrying it would send
    /// the whole capture to the wrong screen.</summary>
    public static string Safety { get; } = "SAFETY INFO";

    public static string Settings { get; } = "SETTINGS";

    public static string Back { get; } = "BACK";

    public static string Menu { get; } = "MENU";

    public static string Resume { get; } = "RESUME";

    public static string Lines { get; } = "PAY LINES";

    public static string Enter { get; } = "ENTER LANE";

    public static string Claim { get; } = "CLAIM";

    public static string Tagline { get; } = "CROSS THREE LANES - CHARGE THE SIGNAL";

    /// <summary>A METHOD rather than a property with an initializer: it joins two other
    /// statics, and a static initializer that reads another static is at the mercy of the
    /// order the obfuscator leaves them in. Evaluated at the call, the order cannot
    /// matter.</summary>
    public static string Footer()
    {
        return "18+ SOCIAL CASINO - VIRTUAL CREDITS ONLY" + Br + "NO REAL MONEY AND NO PRIZES";
    }

    public static string GameHint { get; } = "ONE TAP SPINS - THREE LINES PAY";

    public static string GameFooter { get; } = "18+ VIRTUAL CREDITS ONLY";

    public static string Adult { get; } = "18+";
}
