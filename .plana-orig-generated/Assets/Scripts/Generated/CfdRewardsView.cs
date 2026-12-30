using TMPro;
using UnityEngine;

/// <summary>
/// The seven-day ladder of virtual rewards, driven by the device's own date and nothing
/// else. There is no server anywhere in this app, so a rung is taken once per LOCAL day and
/// the sheet says in words what happens when a day is missed rather than quietly resetting.
///
/// Today's rung is drawn gold and carries the CLAIM key; the rungs behind it are marked
/// taken and the ones ahead are plain. Claiming pays credits - and on the last rung a
/// collection card too - then locks the ladder until tomorrow, which the sheet states
/// instead of leaving a dead key on screen.
/// </summary>
public sealed class CfdRewardsView : MonoBehaviour
{
    private static float TopRowY { get; } = 560f;

    private static float LowRowY { get; } = 900f;

    private static float TileWide { get; } = 230f;

    private static float TileTall { get; } = 300f;

    private bool _built;

    private void OnEnable()
    {
        this.Rebuild();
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
                                                CfdPalette.WithAlpha(CfdPalette.Base, 0.80f));
        CfdWidgets.HeaderBoard(frame, CfdConfig.Rewards);

        int today = CfdStore.RewardToday();
        for (int step = 1; step <= CfdConfig.RewardDays; step++)
        {
            this.BuildTile(frame, art, step, today);
        }

        this.BuildStreak(frame, art, today);
        this.BuildStatus(frame, art, today);
        CfdWidgets.SheetFoot(frame, () => this.GoMenu());
    }

    /// <summary>Four rungs on the first row and three on the second, each row centred on its
    /// own count so neither ends up hanging off one side.</summary>
    private void BuildTile(RectTransform frame, CfdArt art, int step, int today)
    {
        int index = step - 1;
        bool upper = index < 4;
        int column = upper ? index : index - 4;
        int count = upper ? 4 : 3;
        float spacing = 250f;
        float x = CfdConfig.CanvasHalf + (column - (count - 1) * 0.5f) * spacing;
        float y = upper ? TopRowY : LowRowY;

        bool taken = this.Taken(step, today);
        bool live = step == today && CfdStore.RewardReady();
        Color rim = CfdPalette.WithAlpha(CfdPalette.Muted, 0.4f);
        Color ink = CfdPalette.Muted;
        if (taken)
        {
            rim = CfdPalette.WithAlpha(CfdPalette.Green, 0.6f);
            ink = CfdPalette.Green;
        }
        else if (live)
        {
            rim = CfdPalette.Gold;
            ink = CfdPalette.LightGold;
        }

        RectTransform body = CfdWidgets.Card(frame, "Day" + step.ToString(), x, y, TileWide, TileTall, rim);
        RectTransform head = CfdUi.Local(body, "DayLabel", 0f, -74f, TileWide - 40f, 44f);
        CfdUi.Label(head, art.Font, "DAY " + step.ToString(), CfdConfig.CaptionSize, CfdPalette.Muted);
        RectTransform value = CfdUi.Local(body, "DayValue", 0f, -10f, TileWide - 30f, 60f);
        CfdUi.Label(value, art.Font, CfdText.Credits(CfdCatalog.RewardCredits[index], CfdStore.Compact),
                    CfdConfig.ValueSize, ink);
        RectTransform note = CfdUi.Local(body, "DayNote", 0f, 70f, TileWide - 24f, 44f);
        CfdUi.Label(note, art.Font, this.TileWords(step, taken, live), CfdConfig.CaptionSize, ink);
    }

    private string TileWords(int step, bool taken, bool live)
    {
        if (taken)
        {
            return "TAKEN";
        }

        if (live)
        {
            return "TODAY";
        }

        if (CfdCatalog.RewardGivesCard(step))
        {
            return "PLUS CARD";
        }

        return "LOCKED";
    }

    private bool Taken(int step, int today)
    {
        if (CfdStore.RewardReady())
        {
            return step < today;
        }

        return step <= today;
    }

    /// <summary>How far up the ladder this install has climbed, as a bar rather than as a
    /// number nobody can picture.</summary>
    private void BuildStreak(RectTransform frame, CfdArt art, int today)
    {
        RectTransform body = CfdWidgets.Card(frame, "StreakStrip", CfdConfig.CanvasHalf, 1180f,
                                             CfdConfig.SheetWidth, 130f,
                                             CfdPalette.WithAlpha(CfdPalette.Gold, 0.45f));
        CfdWidgets.Left(body, "StreakLabel", 420f, 54f, 32f, 0f,
                        "LADDER " + CfdText.OutOf(today, CfdConfig.RewardDays),
                        CfdConfig.BodySize, CfdPalette.Cream);
        RectTransform track = CfdUi.Local(body, "StreakTrack", 190f, 0f, 420f, 24f);
        UnityEngine.UI.Image fill = CfdUi.Meter(track, art.Slice, CfdPalette.WithAlpha(CfdPalette.Base, 0.85f),
                                                CfdPalette.Gold, 12f, 3f);
        CfdUi.SetMeter(fill, (float)today / CfdConfig.RewardDays);
    }

    /// <summary>The one block that says where the ladder stands. It always carries a key or
    /// a sentence, never an empty band.</summary>
    private void BuildStatus(RectTransform frame, CfdArt art, int today)
    {
        RectTransform body = CfdWidgets.Sheet(frame, "LadderNote", CfdConfig.CanvasHalf, 1560f,
                                              CfdConfig.SheetWidth, 560f, CfdConfig.SheetRadius);
        bool ready = CfdStore.RewardReady();
        string head = ready ? "DAY " + today.ToString() + " IS WAITING" : "NEXT LANE OPENS TOMORROW";
        Color ink = ready ? CfdPalette.LightGold : CfdPalette.Green;
        RectTransform title = CfdUi.Local(body, "NoteHead", 0f, -210f, 900f, 64f);
        CfdUi.Label(title, art.Font, head, CfdConfig.HeadSize, ink);
        RectTransform note = CfdUi.Local(body, "NoteBody", 0f, -120f, 920f, 96f);
        CfdUi.Label(note, art.Font,
                    CfdText.Lines("ONE RUNG PER LOCAL DAY", "MISS A DAY AND THE LADDER GOES BACK TO DAY ONE"),
                    CfdConfig.CaptionSize, CfdPalette.Muted);

        if (!ready)
        {
            RectTransform pill = CfdUi.Local(body, "TakenPill", 0f, 120f, 560f, 120f);
            CfdUi.Plate(pill, art.Slice, CfdPalette.WithAlpha(CfdPalette.Green, 0.2f), 20f);
            CfdUi.Caption(pill, art.Font, "CLAIMED TODAY", CfdConfig.BodySize, CfdPalette.Green, 520f, 90f);
            return;
        }

        CfdWidgets.LocalKey(body, "ClaimDay", 0f, 120f, 560f, 130f, CfdConfig.Claim,
                            CfdPalette.WithAlpha(CfdPalette.Gold, 0.22f), CfdPalette.LightGold,
                            CfdWidgets.LayerScreen, () => this.Claim());
    }

    private void Claim()
    {
        int step = CfdStore.ClaimReward();
        if (step <= 0)
        {
            return;
        }

        CfdStore.AddCredits(CfdCatalog.RewardCredits[step - 1]);
        if (CfdCatalog.RewardGivesCard(step))
        {
            this.GrantNextCard();
        }

        this.Rebuild();
    }

    private void GrantNextCard()
    {
        for (int i = 0; i < CfdConfig.CollectionCards; i++)
        {
            if (CfdStore.GrantCard(i))
            {
                return;
            }
        }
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
