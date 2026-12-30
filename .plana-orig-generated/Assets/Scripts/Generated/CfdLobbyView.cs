using TMPro;
using UnityEngine;

/// <summary>
/// The lobby: four stake lanes of the same machine, stacked as a short progression.
///
/// A LOCKED CARD IS NOT DIMMED INTO UNREADABILITY. Its feature line is the point of showing
/// it at all, so the line keeps its full contrast and only the card's rim and its stake fall
/// back; the unlock condition is printed with LIVE progress beside it, because "play more"
/// is not a condition and "SPINS 12 / 25" is.
///
/// An open card is one key, the whole card, with ENTER LANE written on it. A card that both
/// is a key and carries a second key inside would give a player two targets for one
/// intention.
/// </summary>
public sealed class CfdLobbyView : MonoBehaviour
{
    private static float CardTopY { get; } = 560f;

    private static float CardStep { get; } = 362f;

    private static float CardHeight { get; } = 320f;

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
        CfdWidgets.HeaderBoard(frame, CfdConfig.Lobby);

        for (int lane = 0; lane < CfdLanes.Count; lane++)
        {
            this.BuildCard(frame, art.Font, lane);
        }

        CfdWidgets.SheetFoot(frame, () => this.GoMenu());
    }

    private void BuildCard(RectTransform frame, TMP_FontAsset font, int lane)
    {
        float y = CardTopY + lane * CardStep;
        bool open = this.Unlocked(lane);
        bool chosen = CfdStore.Lane == lane;
        if (!open)
        {
            this.BuildLocked(frame, font, lane, y);
            return;
        }

        Color rim = chosen ? CfdPalette.Gold : CfdPalette.WithAlpha(CfdPalette.Gold, 0.45f);
        RectTransform body = CfdWidgets.Card(frame, "Lane" + lane.ToString(), CfdConfig.CanvasHalf, y,
                                             CfdConfig.SheetWidth, CardHeight, rim);
        this.FillCard(body, font, lane, chosen);
        UnityEngine.UI.Button key = CfdUi.Press(body.parent as RectTransform);
        key.onClick.AddListener(() => this.Enter(lane));
        PointerRouter router = PointerRouter.Instance;
        if (router != null)
        {
            router.Register(body.parent as RectTransform, key, CfdWidgets.LayerScreen);
        }
    }

    private void FillCard(RectTransform body, TMP_FontAsset font, int lane, bool chosen)
    {
        CfdWidgets.Left(body, "Name", 560f, 60f, 34f, 92f, CfdLanes.Names[lane],
                        CfdConfig.HeadSize, CfdPalette.Cream);
        CfdWidgets.Left(body, "Feature", 620f, 48f, 34f, 30f, CfdLanes.Features[lane],
                        CfdConfig.CaptionSize, CfdPalette.Sand);
        CfdWidgets.Right(body, "Stake", 320f, 60f, 34f, 92f,
                         "STAKE " + CfdLanes.Stake(lane).ToString(), CfdConfig.HeadSize, CfdPalette.Gold);

        string state = chosen ? "SELECTED LANE" : CfdConfig.Enter;
        Color ink = chosen ? CfdPalette.Green : CfdPalette.LightGold;
        RectTransform pill = CfdUi.Local(body, "EnterPill", 0f, -92f, 420f, 86f);
        CfdUi.Plate(pill, CfdArt.Instance.Slice, CfdPalette.WithAlpha(ink, 0.2f), 18f);
        CfdUi.Caption(pill, font, state, CfdConfig.BodySize, ink, 390f, 66f);
    }

    /// <summary>A lane nobody has opened yet. It carries NO handler at all - it is a state
    /// read-out rather than a control that does nothing - and it still shows what it would
    /// do and exactly how far away it is.</summary>
    private void BuildLocked(RectTransform frame, TMP_FontAsset font, int lane, float y)
    {
        RectTransform body = CfdWidgets.Card(frame, "Lane" + lane.ToString(), CfdConfig.CanvasHalf, y,
                                             CfdConfig.SheetWidth, CardHeight,
                                             CfdPalette.WithAlpha(CfdPalette.Muted, 0.45f));
        CfdWidgets.Left(body, "Name", 560f, 60f, 34f, 92f, CfdLanes.Names[lane],
                        CfdConfig.HeadSize, CfdPalette.Muted);
        CfdWidgets.Left(body, "Feature", 620f, 48f, 34f, 30f, CfdLanes.Features[lane],
                        CfdConfig.CaptionSize, CfdPalette.Sand);
        CfdWidgets.Right(body, "Stake", 320f, 60f, 34f, 92f,
                         "STAKE " + CfdLanes.Stake(lane).ToString(), CfdConfig.HeadSize, CfdPalette.Muted);

        RectTransform pill = CfdUi.Local(body, "LockPill", 0f, -92f, 620f, 86f);
        CfdUi.Plate(pill, CfdArt.Instance.Slice, CfdPalette.WithAlpha(CfdPalette.Base, 0.75f), 18f);
        CfdUi.Caption(pill, font, this.UnlockWords(lane), CfdConfig.CaptionSize, CfdPalette.Amber, 590f, 66f);
        this.BuildPadlock(body);
    }

    /// <summary>The padlock is DRAWN from two plates rather than taken from art: the art
    /// contract has no padlock in it, and a sprite that never reached the build renders as a
    /// solid white rectangle.</summary>
    private void BuildPadlock(RectTransform body)
    {
        RectTransform shackle = CfdUi.Local(body, "Shackle", 420f, -14f, 34f, 34f);
        CfdUi.Plate(shackle, CfdArt.Instance.Slice, CfdPalette.WithAlpha(CfdPalette.Muted, 0.9f), 17f);
        RectTransform box = CfdUi.Local(body, "LockBox", 420f, 8f, 52f, 40f);
        CfdUi.Plate(box, CfdArt.Instance.Slice, CfdPalette.Muted, 8f);
    }

    private string UnlockWords(int lane)
    {
        string spins = "SPINS " + CfdText.OutOf(CfdStore.Spins, CfdLanes.UnlockSpins[lane]);
        int sets = CfdLanes.UnlockSets[lane];
        if (sets <= 0)
        {
            return spins;
        }

        return CfdText.Join(spins, "SETS " + CfdText.OutOf(CfdStore.SetsComplete(), sets));
    }

    private bool Unlocked(int lane)
    {
        return CfdStore.Spins >= CfdLanes.UnlockSpins[lane]
            && CfdStore.SetsComplete() >= CfdLanes.UnlockSets[lane];
    }

    /// <summary>Choosing a lane is confirmed by the screen it opens, which is the clearest
    /// confirmation there is.</summary>
    private void Enter(int lane)
    {
        CfdApp app = CfdApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenGame(lane);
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
