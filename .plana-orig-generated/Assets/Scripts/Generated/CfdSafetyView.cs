using TMPro;
using UnityEngine;

/// <summary>
/// The safety sheet: the one screen with no mechanics on it.
///
/// It states plainly what this machine is and is not, shows how long the session has been
/// running, and mirrors the break reminder so a player can see the setting without hunting
/// for it. Every line is a complete sentence rather than a slogan, because the point of the
/// screen is that it can be read and believed.
///
/// The sheet is deliberately NOT called "responsible play". The review walk finds the
/// primary key of the hub by looking for the word PLAY, and a second button carrying it
/// would send the whole capture to this screen instead of to the reels.
/// </summary>
public sealed class CfdSafetyView : MonoBehaviour
{
    private static float RowTopY { get; } = 470f;

    private static float RowStep { get; } = 196f;

    private static float RowHeight { get; } = 168f;

    private static string[] Statements { get; } = new string[]
    {
        "THIS IS A FREE SOCIAL CASINO SIMULATION",
        "NO REAL MONEY - NO DEPOSITS - NO WITHDRAWALS",
        "CREDITS ARE VIRTUAL AND CANNOT BE EXCHANGED",
        "18+ - NOTHING HERE PREDICTS A REAL GAMBLING RESULT",
        "TAKE BREAKS - THIS APP IS ENTERTAINMENT ONLY"
    };

    private bool _built;

    private TextMeshProUGUI _clock;

    private void OnEnable()
    {
        this.Rebuild();
    }

    private void Update()
    {
        this.TickClock();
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
        this._clock = null;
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
                                                CfdPalette.WithAlpha(CfdPalette.Base, 0.84f));
        CfdWidgets.HeaderBoard(frame, CfdConfig.Safety);

        for (int i = 0; i < Statements.Length; i++)
        {
            this.BuildRow(frame, art, i);
        }

        this.BuildSession(frame, art);
        CfdWidgets.SheetFoot(frame, () => this.GoMenu());
    }

    private void BuildRow(RectTransform frame, CfdArt art, int index)
    {
        float y = RowTopY + index * RowStep;
        RectTransform body = CfdWidgets.Card(frame, "Statement" + index.ToString(), CfdConfig.CanvasHalf, y,
                                             CfdConfig.SheetWidth, RowHeight,
                                             CfdPalette.WithAlpha(CfdPalette.Amber, 0.4f));
        RectTransform dot = CfdUi.Local(body, "Dot", -420f, 0f, 26f, 26f);
        CfdUi.Plate(dot, art.Slice, CfdPalette.Amber, 13f);
        CfdWidgets.Left(body, "Line", 820f, 100f, 96f, 0f, Statements[index],
                        CfdConfig.BodySize, CfdPalette.Cream);
    }

    /// <summary>The live session clock and the break setting, side by side, so the sheet
    /// answers "how long have I been here" without the player leaving it.</summary>
    private void BuildSession(RectTransform frame, CfdArt art)
    {
        RectTransform body = CfdWidgets.Sheet(frame, "SessionBlock", CfdConfig.CanvasHalf, 1680f,
                                              CfdConfig.SheetWidth, 440f, CfdConfig.SheetRadius);
        RectTransform title = CfdUi.Local(body, "SessionHead", 0f, -152f, 900f, 60f);
        CfdUi.Label(title, art.Font, "THIS SESSION", CfdConfig.HeadSize, CfdPalette.Cream);

        RectTransform left = CfdUi.Local(body, "ClockChip", -230f, 70f, 420f, 170f);
        RectTransform leftBody = CfdUi.Surface(left, art.Slice, CfdPalette.WithAlpha(CfdPalette.Raised, 0.94f),
                                               CfdConfig.ChipRadius, CfdPalette.WithAlpha(CfdPalette.Amber, 0.5f), 3f);
        RectTransform leftLabel = CfdUi.Local(leftBody, "Label", 0f, -40f, 380f, 44f);
        CfdUi.Label(leftLabel, art.Font, "SESSION TIME", CfdConfig.CaptionSize, CfdPalette.Muted);
        RectTransform leftValue = CfdUi.Local(leftBody, "Value", 0f, 28f, 380f, 70f);
        this._clock = CfdUi.Label(leftValue, art.Font, CfdText.Clock(this.Seconds()),
                                  CfdConfig.ValueSize, CfdPalette.Amber);

        RectTransform right = CfdUi.Local(body, "BreakChip", 230f, 70f, 420f, 170f);
        RectTransform rightBody = CfdUi.Surface(right, art.Slice, CfdPalette.WithAlpha(CfdPalette.Raised, 0.94f),
                                                CfdConfig.ChipRadius, CfdPalette.WithAlpha(CfdPalette.Green, 0.5f), 3f);
        RectTransform rightLabel = CfdUi.Local(rightBody, "Label", 0f, -40f, 380f, 44f);
        CfdUi.Label(rightLabel, art.Font, "BREAK REMINDER", CfdConfig.CaptionSize, CfdPalette.Muted);
        RectTransform rightValue = CfdUi.Local(rightBody, "Value", 0f, 28f, 380f, 70f);
        CfdUi.Label(rightValue, art.Font, this.BreakWords(), CfdConfig.ValueSize, CfdPalette.Green);
    }

    private string BreakWords()
    {
        int minutes = CfdStore.BreakMinutes;
        if (minutes <= 0)
        {
            return "OFF";
        }

        return minutes.ToString() + " MIN";
    }

    private int Seconds()
    {
        CfdApp app = CfdApp.Instance;
        if (app == null)
        {
            return 0;
        }

        return (int)app.SessionSeconds;
    }

    private void TickClock()
    {
        if (this._clock == null)
        {
            return;
        }

        CfdText.Set(this._clock, CfdText.Clock(this.Seconds()));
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
