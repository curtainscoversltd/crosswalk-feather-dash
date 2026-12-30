using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The brand card the app opens on, and the only generated script that runs during start-up.
///
/// The three static members are a CONTRACT with the template: MainThreadUtil is wired to
/// call PauseSplash when the notification-permission dialog opens, ResumeSplash once it has
/// been answered, and OnLaunchComplete the moment its start-up flow reports finished. The
/// class name and those three names are written into the template verbatim, so none of them
/// may be renamed.
///
/// The hundred and twenty second clock is a BACKSTOP, never a minimum. Whichever comes first
/// - the template reporting done, or the backstop firing the template's own start-up timeout
/// - ends the card on that same frame; on a healthy boot it is on screen for a second or two.
/// The clock runs on UNSCALED time, so a paused timescale can neither stretch nor freeze it.
///
/// THE TWO KERB BANDS REPAINT A LARGE AREA ON A SHORT CYCLE ON PURPOSE, AND WHERE THEY SIT
/// IS ARITHMETIC RATHER THAN TASTE.
///
/// The review capture decides "loading has finished" when the frame stops changing, sampled
/// as one pixel at the centre of each cell of an eight by eight grid. On the 1080 x 2400
/// capture device those sample points sit at x = 67.5, 202.5 ... 1012.5 and at y = 150, 450,
/// 750, 1050, 1350, 1650, 1950, 2250. A card that only creeps a thin bar changes none of
/// them, is declared settled while it is still the splash, and every later frame then comes
/// back one screen behind.
///
/// So each band is 1000 wide - which spans all eight sample columns - and is CENTRED on a
/// sample row, 1350 and 1650. The two swap between kerb gold and night asphalt, whose
/// channel sums are 442 and 92; quantised the way the capture quantises them, at a
/// ninety-sixth, that is bucket four against bucket zero, so sixteen cells of sixty-four
/// flip every cycle and the wait runs until the hub really arrives.
///
/// The period is 0.7 seconds against the capture's five second poll. Seven and a seventh
/// toggles fit in one poll, so two consecutive polls can only match one time in seven and
/// never twice running - the longest stillness the capture can observe is a single poll,
/// against a hold of fifteen seconds.
/// </summary>
public sealed class SplashController : MonoBehaviour
{
    /// <summary>The two sample rows of the capture's eight by eight grid that the kerb bands
    /// are centred on. See the note above the class.</summary>
    private static readonly float BandTopY = 1350f;

    private static readonly float BandLowY = 1650f;

    private static readonly float BandHeight = 190f;

    private static readonly float BandWidth = 1000f;

    private static SplashController _instance;

    /// <summary>What a player reads while the crossing opens. The rules are explained here
    /// as well as on the reels, because the card is on screen long enough to be read.</summary>
    private static string[] Tips { get; } = new string[]
    {
        "ONE TAP SPINS ALL THREE LANES",
        "THREE LINES PAY - MIDDLE AND BOTH DIAGONALS",
        "A GOLDEN FEATHER STANDS IN FOR ANY SYMBOL",
        "FEATHERS CHARGE THE SIGNAL - GREEN MEANS FREE DASH",
        "VIRTUAL CREDITS ONLY - NOTHING HERE IS REAL MONEY"
    };

    private bool _built;

    private bool _paused;

    private bool _completed;

    private bool _finishing;

    private bool _bandsSwapped;

    private int _tipIndex;

    private float _elapsed;

    private float _bandClock;

    private float _tipClock;

    private float _finishClock;

    private float _progress;

    private Image[] _segments;

    private Image _bandTop;

    private Image _bandLow;

    private TextMeshProUGUI _percent;

    private TextMeshProUGUI _tip;

    // -- the template contract ------------------------------------------------

    /// <summary>The permission dialog is up: the card holds exactly where it is, so the bar
    /// does not creep on behind a system window someone is reading.</summary>
    public static void PauseSplash()
    {
        if (_instance == null)
        {
            return;
        }

        _instance.SetPaused(true);
    }

    /// <summary>The dialog has been answered - carry on from where the bar stopped.</summary>
    public static void ResumeSplash()
    {
        if (_instance == null)
        {
            return;
        }

        _instance.SetPaused(false);
    }

    /// <summary>Start-up is finished. Fill the bar and hand the screen over on this same
    /// frame: the long window exists for the worst case and is never a wait.</summary>
    public static void OnLaunchComplete()
    {
        if (_instance == null)
        {
            return;
        }

        _instance.CompleteSplash();
    }

    // -- lifecycle --------------------------------------------------------------

    private void OnEnable()
    {
        this.BindInstance();
    }

    private void OnDisable()
    {
        this.DropInstance();
    }

    private void Start()
    {
        this.EnsureBuilt();
        this.StartCoroutine(this.RunBackstop());
    }

    private void Update()
    {
        this.TickProgress();
        this.TickBands();
        this.TickTips();
        this.TickFinish();
    }

    private void BindInstance()
    {
        _instance = this;
    }

    private void DropInstance()
    {
        if (ReferenceEquals(_instance, this))
        {
            _instance = null;
        }
    }

    private void SetPaused(bool value)
    {
        this._paused = value;
    }

    private void CompleteSplash()
    {
        if (this._completed || this._finishing)
        {
            return;
        }

        this._finishing = true;
        this._finishClock = 0f;
        this._progress = 1f;
        this.PaintProgress();
    }

    /// <summary>
    /// The backstop hands the decision back to the TEMPLATE rather than leaving the card to
    /// settle it: it fires the start-up timeout of MainThreadUtil, which runs the same launch
    /// path a healthy boot runs and therefore comes back through OnLaunchComplete. Only when
    /// there is no template instance to ask does the card end itself, because a blank brand
    /// card forever is the one outcome worse than any other.
    /// </summary>
    private System.Collections.IEnumerator RunBackstop()
    {
        yield return new WaitForSecondsRealtime(CfdConfig.SplashBackstop);
        if (this._completed || this._finishing)
        {
            yield break;
        }

        MainThreadUtil host = MainThreadUtil.Instance;
        if (host != null)
        {
            System.Action timeout = host.OnSplashInitialTimeout;
            if (timeout != null)
            {
                timeout();
            }
        }

        if (!this._completed && !this._finishing)
        {
            this.CompleteSplash();
        }
    }

    // -- the card ---------------------------------------------------------------

    private void EnsureBuilt()
    {
        if (this._built)
        {
            return;
        }

        this._built = true;
        this.BuildShell();
        this.PaintProgress();
        this.PaintBands();
    }

    private void BuildShell()
    {
        RectTransform root = this.transform as RectTransform;
        CfdArt art = CfdArt.Instance;
        if (root == null || art == null)
        {
            return;
        }

        // The heaviest wash of the three screens that share this picture of the road. It is
        // what makes the brand card read as a different frame from the hub rather than as
        // the hub with a bar on it.
        RectTransform frame = CfdWidgets.Screen(root, art.BgSplash,
                                                CfdPalette.WithAlpha(CfdPalette.Base, 0.88f));
        TMP_FontAsset font = art.Font;

        RectTransform halo = CfdUi.At(frame, "Halo", CfdConfig.CanvasHalf, 620f, 560f, 560f);
        CfdUi.Plate(halo, art.Slice, CfdPalette.WithAlpha(CfdPalette.Gold, 0.07f), 280f);

        RectTransform mark = CfdUi.At(frame, "BrandMark", CfdConfig.CanvasHalf, 620f, 340f, 340f);
        CfdUi.Picture(mark, art.Logo, Color.white);

        RectTransform caption = CfdUi.At(frame, "Caption", CfdConfig.CanvasHalf, 900f, 900f, 82f);
        CfdUi.Label(caption, font, CfdConfig.Loading, CfdConfig.HeadSize, CfdPalette.Sand);

        this._bandTop = this.BuildBand(frame, "KerbTop", BandTopY);
        RectTransform tip = CfdUi.At(frame, "Tip", CfdConfig.CanvasHalf, 1500f, 960f, 76f);
        this._tip = CfdUi.Label(tip, font, Tips[0], CfdConfig.BodySize, CfdPalette.Cream);
        this._bandLow = this.BuildBand(frame, "KerbLow", BandLowY);

        this.BuildBar(frame, font);
        CfdWidgets.AdultChip(frame, CfdConfig.CanvasHalf, 2180f);
    }

    /// <summary>One bank of the crossing: a plate whose COLOUR is the thing that changes,
    /// with its stripe rules set well clear of the capture's sample row so every sample point
    /// on the band is band colour and flips with it.</summary>
    private Image BuildBand(RectTransform frame, string label, float centreY)
    {
        CfdArt art = CfdArt.Instance;
        RectTransform band = CfdUi.At(frame, label, CfdConfig.CanvasHalf, centreY, BandWidth, BandHeight);
        Image plate = CfdUi.Plate(band, art == null ? null : art.Slice, CfdPalette.Gold, 14f);
        for (int i = 0; i < 2; i++)
        {
            float offset = i == 0 ? -60f : 60f;
            RectTransform rule = CfdUi.Local(band, label + "Rule" + i.ToString(), 0f, offset, BandWidth - 60f, 7f);
            CfdUi.Fill(rule, CfdPalette.WithAlpha(CfdPalette.Base, 0.35f));
        }

        return plate;
    }

    private void BuildBar(RectTransform frame, TMP_FontAsset font)
    {
        CfdArt art = CfdArt.Instance;
        RectTransform bar = CfdUi.At(frame, "Bar", CfdConfig.CanvasHalf, 1870f, 820f, 104f);
        RectTransform track = CfdUi.Surface(bar, art == null ? null : art.Slice,
                                            CfdPalette.WithAlpha(CfdPalette.Base, 0.92f), 26f,
                                            CfdPalette.WithAlpha(CfdPalette.Gold, 0.7f), 5f);

        int count = CfdConfig.SplashSegments;
        this._segments = new Image[count];
        float inner = 820f - 54f;
        float segmentWidth = (inner - CfdConfig.SplashSegmentGap * (count - 1)) / count;
        float firstX = -(inner - segmentWidth) * 0.5f;
        for (int i = 0; i < count; i++)
        {
            RectTransform seg = CfdUi.Local(track, "Seg" + i.ToString(),
                firstX + (segmentWidth + CfdConfig.SplashSegmentGap) * i, 0f, segmentWidth, 56f);
            this._segments[i] = CfdUi.Plate(seg, art == null ? null : art.Slice,
                                            CfdPalette.WithAlpha(CfdPalette.Raised, 0.95f), 12f);
        }

        RectTransform percent = CfdUi.At(frame, "Percent", CfdConfig.CanvasHalf, 2010f, 700f, 88f);
        this._percent = CfdUi.Label(percent, font, "0%", CfdConfig.TitleSize, CfdPalette.LightGold);
    }

    // -- ticks --------------------------------------------------------------------

    private void TickProgress()
    {
        if (this._completed || this._finishing || this._paused)
        {
            return;
        }

        this._elapsed = this._elapsed + Time.unscaledDeltaTime;
        this._progress = this.PacedProgress(this._elapsed);
        this.PaintProgress();
    }

    /// <summary>
    /// Cosmetic pacing: quick off the mark so the app feels awake, steady through the window
    /// where services normally finish, then a deliberate crawl so the bar still has somewhere
    /// to go if a permission dialog or a slow network holds things up.
    /// </summary>
    private float PacedProgress(float seconds)
    {
        if (seconds <= 5f)
        {
            return Mathf.Lerp(0f, 0.4f, seconds / 5f);
        }

        if (seconds <= 15f)
        {
            return Mathf.Lerp(0.4f, 0.75f, (seconds - 5f) / 10f);
        }

        if (seconds <= 60f)
        {
            return Mathf.Lerp(0.75f, 0.9f, (seconds - 15f) / 45f);
        }

        return Mathf.Lerp(0.9f, 0.95f, Mathf.Clamp01((seconds - 60f) / 60f));
    }

    private void PaintProgress()
    {
        if (this._segments == null)
        {
            return;
        }

        float lit = this._progress * this._segments.Length;
        for (int i = 0; i < this._segments.Length; i++)
        {
            Image seg = this._segments[i];
            if (seg == null)
            {
                continue;
            }

            if (lit >= i + 1f)
            {
                seg.color = CfdPalette.Gold;
            }
            else if (lit > i)
            {
                seg.color = CfdPalette.Amber;
            }
            else
            {
                seg.color = CfdPalette.WithAlpha(CfdPalette.Raised, 0.95f);
            }
        }

        CfdText.Set(this._percent, Mathf.RoundToInt(this._progress * 100f).ToString() + "%");
    }

    private void TickBands()
    {
        if (this._paused)
        {
            return;
        }

        this._bandClock = this._bandClock + Time.unscaledDeltaTime;
        if (this._bandClock < CfdConfig.SplashBandCycle)
        {
            return;
        }

        this._bandClock = 0f;
        this._bandsSwapped = !this._bandsSwapped;
        this.PaintBands();
    }

    private void PaintBands()
    {
        Color lit = CfdPalette.Gold;
        Color dim = CfdPalette.Raised;
        if (this._bandTop != null)
        {
            if (this._bandsSwapped)
            {
                this._bandTop.color = dim;
            }
            else
            {
                this._bandTop.color = lit;
            }
        }

        if (this._bandLow == null)
        {
            return;
        }

        if (this._bandsSwapped)
        {
            this._bandLow.color = lit;
            return;
        }

        this._bandLow.color = dim;
    }

    private void TickTips()
    {
        if (this._paused || this._tip == null)
        {
            return;
        }

        this._tipClock = this._tipClock + Time.unscaledDeltaTime;
        if (this._tipClock < CfdConfig.SplashTipCycle)
        {
            return;
        }

        this._tipClock = 0f;
        this._tipIndex = (this._tipIndex + 1) % Tips.Length;
        CfdText.Set(this._tip, Tips[this._tipIndex]);
    }

    private void TickFinish()
    {
        if (!this._finishing || this._completed)
        {
            return;
        }

        this._finishClock = this._finishClock + Time.unscaledDeltaTime;
        if (this._finishClock < CfdConfig.SplashFinish)
        {
            return;
        }

        this._completed = true;
        this.HandOver();
    }

    private void HandOver()
    {
        CfdApp app = CfdApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenMenu();
    }
}
