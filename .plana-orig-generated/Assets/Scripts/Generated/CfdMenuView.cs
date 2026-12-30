using TMPro;
using UnityEngine;

/// <summary>
/// The hub: the road above, the weekly board in the middle, and everything a player can
/// reach from one screen below it.
///
/// It is rebuilt every time the panel is switched on rather than refreshed in place, so a
/// chip can never show a figure from before the last spin. That matters here more than
/// anywhere: the hub is the screen a player comes back to after a dash, and the first thing
/// they look for is the number that moved.
///
/// NOTHING ON THIS SCREEN ANIMATES once it has arrived. The review capture decides a loading
/// screen is over when the frame stops changing, and an idle loop on the hub would keep
/// resetting that judgement until the whole wait expired. The movement belongs on the brand
/// card and on the reels, where it means something.
///
/// The chips print their zeroes honestly on a fresh install - CARDS 0 / 12 is a collection
/// at its start, not an empty placeholder, and hiding it would leave a hole where a row
/// belongs.
/// </summary>
public sealed class CfdMenuView : MonoBehaviour
{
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
        CfdStore.EnsureReady();
        CfdStore.RollDay();
        TMP_FontAsset font = art.Font;

        // A lighter wash than the brand card and a heavier one than the reels, so the three
        // screens that share this picture of the road read as three different frames.
        RectTransform frame = CfdWidgets.Screen(root, art.BgMain,
                                                CfdPalette.WithAlpha(CfdPalette.Base, 0.72f));

        this.BuildTopRow(frame, font);
        this.BuildBrand(frame, font);
        this.BuildBoard(frame, font);
        this.BuildChips(frame);
        this.BuildKeys(frame, font);
        this.BuildFooter(frame, font);
    }

    private void BuildTopRow(RectTransform frame, TMP_FontAsset font)
    {
        CfdArt art = CfdArt.Instance;
        RectTransform pill = CfdUi.At(frame, "CreditPill", 300f, CfdConfig.TopRowY,
                                      CfdConfig.CreditPillWidth, CfdConfig.PillHeight);
        RectTransform body = CfdUi.Surface(pill, art.Slice, CfdPalette.WithAlpha(CfdPalette.Raised, 0.94f),
                                           CfdConfig.PillHeight * 0.5f,
                                           CfdPalette.WithAlpha(CfdPalette.Gold, 0.7f), 3f);
        CfdWidgets.Left(body, "Label", 160f, 42f, 34f, 0f, "CREDITS", CfdConfig.CaptionSize, CfdPalette.Muted);
        CfdWidgets.Right(body, "Value", 230f, 58f, 28f, 0f,
                         CfdText.Credits(CfdStore.Credits, CfdStore.Compact),
                         CfdConfig.HeadSize, CfdPalette.LightGold);
        CfdWidgets.AdultChip(frame, 930f, CfdConfig.TopRowY);
    }

    private void BuildBrand(RectTransform frame, TMP_FontAsset font)
    {
        CfdArt art = CfdArt.Instance;
        RectTransform halo = CfdUi.At(frame, "Halo", CfdConfig.CanvasHalf, CfdConfig.MenuEmblemY, 470f, 470f);
        CfdUi.Plate(halo, art.Slice, CfdPalette.WithAlpha(CfdPalette.Gold, 0.07f), 235f);
        RectTransform mark = CfdUi.At(frame, "Emblem", CfdConfig.CanvasHalf, CfdConfig.MenuEmblemY,
                                      CfdConfig.MenuEmblemSize, CfdConfig.MenuEmblemSize);
        CfdUi.Picture(mark, art.Logo, Color.white);

        RectTransform tagline = CfdUi.At(frame, "Tagline", CfdConfig.CanvasHalf, CfdConfig.MenuTaglineY, 940f, 70f);
        CfdUi.Label(tagline, font, CfdConfig.Tagline, CfdConfig.BodySize, CfdPalette.Sand);
    }

    /// <summary>
    /// The weekly board.
    ///
    /// Its rivals are GENERATED from the week number and live entirely on this device - there
    /// is no network anywhere in this app - so the strip says exactly that under its own
    /// heading. A board that looked online and was not would be a lie told by a layout.
    /// </summary>
    private void BuildBoard(RectTransform frame, TMP_FontAsset font)
    {
        RectTransform body = CfdWidgets.Sheet(frame, "Board", CfdConfig.CanvasHalf, CfdConfig.MenuBoardY,
                                              CfdConfig.MenuBoardWidth, CfdConfig.MenuBoardHeight,
                                              CfdConfig.SheetRadius);
        float half = CfdConfig.MenuBoardHeight * 0.5f;
        RectTransform head = CfdUi.Local(body, "BoardHead", 0f, -half + 52f, 880f, 56f);
        CfdUi.Label(head, font, "WEEKLY LANE BOARD", CfdConfig.HeadSize, CfdPalette.Cream);
        RectTransform sub = CfdUi.Local(body, "BoardSub", 0f, -half + 104f, 880f, 42f);
        CfdUi.Label(sub, font, "LOCAL - OFFLINE - SIMULATED", CfdConfig.CaptionSize, CfdPalette.Muted);

        int week = CfdStore.Today() / 7;
        for (int rank = 0; rank < 3; rank++)
        {
            this.BoardRow(body, "Rival" + rank.ToString(), -half + 170f + rank * 64f,
                          (rank + 1).ToString() + "  " + CfdCatalog.RivalName(week, rank),
                          CfdText.Credits(CfdCatalog.RivalScore(week, rank), CfdStore.Compact),
                          CfdPalette.Sand);
        }

        this.BuildPlayerRow(body, half, week);
    }

    /// <summary>The player's own row, pinned under the rivals. With no win yet it says what
    /// to do about that rather than printing a zero nobody asked for.</summary>
    private void BuildPlayerRow(RectTransform body, float half, int week)
    {
        RectTransform plate = CfdUi.Local(body, "PlayerPlate", 0f, half - 58f, 900f, 76f);
        CfdUi.Plate(plate, CfdArt.Instance.Slice, CfdPalette.WithAlpha(CfdPalette.Gold, 0.16f), CfdConfig.ChipRadius);
        if (CfdStore.BestWin <= 0 || CfdStore.BestWeek != week)
        {
            CfdUi.Caption(plate, CfdArt.Instance.Font, "SPIN ONCE TO JOIN THE BOARD",
                          CfdConfig.CaptionSize, CfdPalette.LightGold, 860f, 56f);
            return;
        }

        CfdWidgets.Left(plate, "You", 500f, 50f, 28f, 0f, "YOU - BEST WIN", CfdConfig.BodySize, CfdPalette.LightGold);
        CfdWidgets.Right(plate, "YourScore", 320f, 50f, 28f, 0f,
                         CfdText.Credits(CfdStore.BestWin, CfdStore.Compact),
                         CfdConfig.BodySize, CfdPalette.LightGold);
    }

    private void BoardRow(RectTransform body, string name, float down, string left, string right, Color colour)
    {
        RectTransform row = CfdUi.Local(body, name, 0f, down, 900f, 56f);
        CfdWidgets.Left(row, "Name", 560f, 48f, 28f, 0f, left, CfdConfig.BodySize, colour);
        CfdWidgets.Right(row, "Score", 300f, 48f, 28f, 0f, right, CfdConfig.BodySize, colour);
    }

    /// <summary>Two read-outs, always both: a lone chip beside a gap reads as a bug, and a
    /// zero is a perfectly good thing for a collection to say on its first day.</summary>
    private void BuildChips(RectTransform frame)
    {
        CfdApp app = CfdApp.Instance;
        CfdRound round = app == null ? null : app.Round;
        int pips = round == null ? 0 : round.Pips;
        int cap = round == null ? CfdLanes.MeterCap(CfdStore.Lane) : round.Cap;
        bool armed = round != null && round.Armed;

        CfdWidgets.Chip(frame, "ChipSignal", CfdConfig.CanvasHalf - 255f, CfdConfig.MenuChipY,
                        CfdConfig.MenuChipWidth, CfdConfig.MenuChipHeight, "SIGNAL CHARGE",
                        CfdText.OutOf(pips, cap), CfdPalette.Signal(armed));
        CfdWidgets.Chip(frame, "ChipCards", CfdConfig.CanvasHalf + 255f, CfdConfig.MenuChipY,
                        CfdConfig.MenuChipWidth, CfdConfig.MenuChipHeight, "COLLECTION",
                        CfdText.OutOf(CfdStore.CardCount(), CfdConfig.CollectionCards), CfdPalette.Gold);
    }

    private void BuildKeys(RectTransform frame, TMP_FontAsset font)
    {
        int lane = CfdStore.Lane;
        RectTransform laneLine = CfdUi.At(frame, "LaneLine", CfdConfig.CanvasHalf, CfdConfig.MenuLaneY, 900f, 58f);
        CfdUi.Label(laneLine, font,
                    CfdText.Join(CfdLanes.Names[lane], "STAKE " + CfdLanes.Stake(lane).ToString()),
                    CfdConfig.BodySize, CfdPalette.Gold);

        CfdWidgets.Slab(frame, "PlayKey", CfdConfig.CanvasHalf, CfdConfig.MenuPlayY,
                        CfdConfig.MenuPlayWidth, CfdConfig.MenuPlayHeight, CfdConfig.Play,
                        CfdWidgets.LayerScreen, () => this.OpenGame());

        this.NavKey(frame, "LobbyKey", 0, 0, CfdConfig.Lobby, () => this.OpenLobby());
        this.NavKey(frame, "CollectionKey", 1, 0, CfdConfig.Collection, () => this.OpenCollection());
        this.NavKey(frame, "MissionsKey", 0, 1, CfdConfig.Missions, () => this.OpenMissions());
        this.NavKey(frame, "RewardsKey", 1, 1, CfdConfig.Rewards, () => this.OpenRewards());
        this.NavKey(frame, "SafetyKey", 0, 2, CfdConfig.Safety, () => this.OpenSafety());
        this.NavKey(frame, "SettingsKey", 1, 2, CfdConfig.Settings, () => this.OpenSettings());
    }

    private void NavKey(RectTransform frame, string name, int column, int row, string caption, System.Action action)
    {
        float x = column == 0 ? CfdConfig.MenuNavLeftX : CfdConfig.MenuNavRightX;
        float y = CfdConfig.MenuNavTopY + row * CfdConfig.MenuNavStep;
        CfdWidgets.Key(frame, name, x, y, CfdConfig.MenuNavWidth, CfdConfig.MenuNavHeight, caption,
                       CfdPalette.WithAlpha(CfdPalette.Raised, 0.95f), CfdPalette.Cream,
                       CfdWidgets.LayerScreen, action);
    }

    private void BuildFooter(RectTransform frame, TMP_FontAsset font)
    {
        RectTransform footer = CfdUi.At(frame, "Footer", CfdConfig.CanvasHalf, CfdConfig.MenuFooterY, 960f, 96f);
        CfdUi.Label(footer, font, CfdConfig.Footer(), CfdConfig.CaptionSize, CfdPalette.Muted);
    }

    private void OpenGame()
    {
        CfdApp app = CfdApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenGame(CfdStore.Lane);
    }

    private void OpenLobby()
    {
        CfdApp app = CfdApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenLobby();
    }

    private void OpenCollection()
    {
        CfdApp app = CfdApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenCollection();
    }

    private void OpenMissions()
    {
        CfdApp app = CfdApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenMissions();
    }

    private void OpenRewards()
    {
        CfdApp app = CfdApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenRewards();
    }

    private void OpenSafety()
    {
        CfdApp app = CfdApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenSafety();
    }

    private void OpenSettings()
    {
        CfdApp app = CfdApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenSettings();
    }
}
