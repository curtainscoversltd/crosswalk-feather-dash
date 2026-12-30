using UnityEngine;

/// <summary>
/// Five settings and a reset. Each setting is a real pair of states that changes how the
/// machine behaves and is written to the device at once.
///
/// There is NO sound control of any kind, because there is no sound: a volume slider or a
/// speaker icon would be a control that does nothing, which is worse than a shorter sheet.
///
/// Each row shows both of its choices as chips and marks the one in force, so a screenshot
/// of this screen says what the machine is set to - a single toggle would need a legend to
/// read. The last row erases progress and therefore asks first.
/// </summary>
public sealed class CfdSettingsView : MonoBehaviour
{
    private static float RowTopY { get; } = 440f;

    private static float RowStep { get; } = 222f;

    private bool _built;

    private void OnEnable()
    {
        this.Rebuild();
    }

    private void OnDisable()
    {
        this.CloseCards();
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

    private void Rebuild()
    {
        PointerRouter router = PointerRouter.Instance;
        if (router != null)
        {
            router.UnregisterUnder(this.transform);
        }

        CfdUi.Clear(this.transform);
        this._built = false;
        this.Build();
    }

    private void Build()
    {
        CfdArt art = CfdArt.Instance;
        RectTransform root = this.transform as RectTransform;
        if (art == null || root == null || this._built)
        {
            return;
        }

        this._built = true;
        RectTransform frame = CfdWidgets.Screen(root, art.BgMain,
                                                CfdPalette.WithAlpha(CfdPalette.Base, 0.82f));
        CfdWidgets.HeaderBoard(frame, CfdConfig.Settings);

        CfdWidgets.OptionRow(frame, "RowSpeed", this.RowY(0), "REEL SPEED",
                             "HOW LONG THE THREE REELS TAKE TO REST",
                             "NORMAL", "QUICK", CfdStore.Quick,
                             () => this.SetQuick(false), () => this.SetQuick(true));

        CfdWidgets.OptionRow(frame, "RowBrake", this.RowY(1), "NEAR-WIN BRAKE",
                             "THE THIRD REEL LINGERS ON A NEAR MISS",
                             "OFF", "ON", CfdStore.Brake,
                             () => this.SetBrake(false), () => this.SetBrake(true));

        CfdWidgets.OptionRow(frame, "RowMotion", this.RowY(2), "MOTION",
                             "THE EXTRA FLOURISHES ON A WIN",
                             "REDUCED", "FULL", CfdStore.FullMotion,
                             () => this.SetMotion(false), () => this.SetMotion(true));

        CfdWidgets.OptionRow(frame, "RowFormat", this.RowY(3), "CREDIT FORMAT",
                             "HOW EVERY CREDIT FIGURE IS WRITTEN",
                             "FULL", "COMPACT", CfdStore.Compact,
                             () => this.SetCompact(false), () => this.SetCompact(true));

        CfdWidgets.OptionRow(frame, "RowBreak", this.RowY(4), "BREAK REMINDER",
                             "A PAUSE CARD AFTER THIS MUCH SESSION TIME",
                             "OFF", "30 MIN", CfdStore.BreakMinutes > 0,
                             () => this.SetBreak(0), () => this.SetBreak(30));

        this.BuildLinesCard(frame);
        this.BuildReset(frame);
        CfdWidgets.SheetFoot(frame, () => this.GoMenu());
    }

    private float RowY(int index)
    {
        return RowTopY + index * RowStep;
    }

    /// <summary>What a stake buys, stated where a player changing settings is already
    /// reading. The figures come from the same table the machine pays from.</summary>
    private void BuildLinesCard(RectTransform frame)
    {
        CfdArt art = CfdArt.Instance;
        RectTransform body = CfdWidgets.Card(frame, "LinesCard", CfdConfig.CanvasHalf, 1590f,
                                             CfdConfig.SheetWidth, 260f,
                                             CfdPalette.WithAlpha(CfdPalette.Gold, 0.45f));
        RectTransform title = CfdUi.Local(body, "LinesHead", 0f, -70f, 900f, 56f);
        CfdUi.Label(title, art.Font, "HOW THE LANES PAY", CfdConfig.HeadSize, CfdPalette.Cream);
        RectTransform note = CfdUi.Local(body, "LinesBody", 0f, 24f, 920f, 110f);
        CfdUi.Label(note, art.Font,
                    CfdText.Lines("ONE STAKE BUYS ALL THREE LINES",
                                  "MIDDLE ROW AND BOTH DIAGONALS - A FEATHER STANDS IN FOR ANY"),
                    CfdConfig.CaptionSize, CfdPalette.Sand);
    }

    private void BuildReset(RectTransform frame)
    {
        CfdWidgets.Key(frame, "ResetKey", CfdConfig.CanvasHalf, 1850f, 620f, 150f, "RESET SESSION",
                       CfdPalette.WithAlpha(CfdPalette.Amber, 0.2f), CfdPalette.Amber,
                       CfdWidgets.LayerScreen, () => this.AskReset());
        RectTransform note = CfdUi.At(frame, "ResetNote", CfdConfig.CanvasHalf, 1960f, 940f, 56f);
        CfdUi.Label(note, CfdArt.Instance.Font,
                    "RESET RESTORES THE OPENING BALANCE AND EMPTIES THE COLLECTION",
                    CfdConfig.CaptionSize, CfdPalette.Muted);
    }

    // -- the options ------------------------------------------------------------

    private void SetQuick(bool value)
    {
        CfdStore.SetQuick(value);
        this.Rebuild();
    }

    private void SetBrake(bool value)
    {
        CfdStore.SetBrake(value);
        this.Rebuild();
    }

    private void SetMotion(bool value)
    {
        CfdStore.SetFullMotion(value);
        this.Rebuild();
    }

    private void SetCompact(bool value)
    {
        CfdStore.SetCompact(value);
        this.Rebuild();
    }

    private void SetBreak(int minutes)
    {
        CfdStore.SetBreakMinutes(minutes);
        this.Rebuild();
    }

    /// <summary>Erasing progress asks first, and cancelling really does change nothing.</summary>
    private void AskReset()
    {
        CfdModal modal = CfdModal.Instance;
        if (modal == null)
        {
            return;
        }

        modal.Attach(this.transform as RectTransform);
        modal.Raise("RESET THIS INSTALL",
                    "CREDITS GO BACK TO " + CfdText.Credits(CfdConfig.StartCredits, CfdStore.Compact),
                    "THE COLLECTION AND THE LANES START OVER", CfdPalette.Amber,
                    new string[] { "RESET NOW", "KEEP MY PROGRESS" },
                    new System.Action[] { () => this.DoReset(), () => this.CloseCards() });
    }

    private void DoReset()
    {
        CfdStore.ResetProgress();
        CfdApp app = CfdApp.Instance;
        if (app != null)
        {
            app.SelectLane(0);
        }

        this.CloseCards();
        this.Rebuild();
    }

    private void GoMenu()
    {
        CfdApp app = CfdApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenMenu();
    }
}
