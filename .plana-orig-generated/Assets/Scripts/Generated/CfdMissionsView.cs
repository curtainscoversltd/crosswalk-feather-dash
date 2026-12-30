using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Three missions for the day, each a row with a real progress bar fed by the counters the
/// reels already keep.
///
/// The set is drawn from a pool by the local date, so it genuinely changes from one day to
/// the next rather than rotating between two arrangements, and the progress clears with it.
///
/// A finished row turns gold and carries a CLAIM key; claiming pays credits, hands over a
/// collection card and is confirmed by the credit figure moving and the row changing what it
/// says. A claimed row stays on the sheet reading CLAIMED rather than disappearing - a row
/// that vanishes looks like a bug, and the day's work is worth seeing.
/// </summary>
public sealed class CfdMissionsView : MonoBehaviour
{
    private static float RowTopY { get; } = 500f;

    private static float RowStep { get; } = 330f;

    private static float RowHeight { get; } = 290f;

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
        CfdStore.RollDay();
        RectTransform frame = CfdWidgets.Screen(root, art.BgMain,
                                                CfdPalette.WithAlpha(CfdPalette.Base, 0.80f));
        CfdWidgets.HeaderBoard(frame, CfdConfig.Missions);

        for (int slot = 0; slot < CfdConfig.MissionCount; slot++)
        {
            this.BuildRow(frame, art, slot);
        }

        this.BuildSummary(frame, art);
        CfdWidgets.SheetFoot(frame, () => this.GoMenu());
    }

    private void BuildRow(RectTransform frame, CfdArt art, int slot)
    {
        int pooled = CfdCatalog.MissionOfDay(CfdStore.MissionDay, slot);
        int target = CfdCatalog.MissionTarget(pooled);
        int value = CfdStore.MissionValue(slot);
        bool done = value >= target;
        bool claimed = CfdStore.MissionIsClaimed(slot);
        float y = RowTopY + slot * RowStep;

        Color rim = CfdPalette.WithAlpha(CfdPalette.Gold, 0.4f);
        if (claimed)
        {
            rim = CfdPalette.WithAlpha(CfdPalette.Green, 0.5f);
        }
        else if (done)
        {
            rim = CfdPalette.Gold;
        }

        RectTransform body = CfdWidgets.Card(frame, "Mission" + slot.ToString(), CfdConfig.CanvasHalf, y,
                                             CfdConfig.SheetWidth, RowHeight, rim);
        CfdWidgets.Left(body, "Title", 600f, 56f, 34f, 74f, CfdCatalog.MissionTitle(pooled),
                        CfdConfig.HeadSize, CfdPalette.Cream);
        CfdWidgets.Right(body, "Grant", 300f, 50f, 34f, 74f,
                         CfdText.Plus(CfdCatalog.MissionGrant(pooled), CfdStore.Compact),
                         CfdConfig.BodySize, CfdPalette.Gold);

        RectTransform track = CfdUi.Local(body, "Track", -140f, 10f, 620f, 24f);
        Image fill = CfdUi.Meter(track, art.Slice, CfdPalette.WithAlpha(CfdPalette.Base, 0.85f),
                                 done ? CfdPalette.Green : CfdPalette.Amber, 12f, 3f);
        CfdUi.SetMeter(fill, (float)value / Mathf.Max(1f, target));
        CfdWidgets.Left(body, "Progress", 420f, 44f, 34f, -54f, CfdText.OutOf(value, target),
                        CfdConfig.CaptionSize, CfdPalette.Sand);

        this.BuildAction(body, art, slot, done, claimed);
    }

    /// <summary>The claim key exists only when there is something to claim. An unfinished
    /// row shows how far it has to go, and a claimed one says so - neither carries a key
    /// that would do nothing.</summary>
    private void BuildAction(RectTransform body, CfdArt art, int slot, bool done, bool claimed)
    {
        if (claimed)
        {
            RectTransform pill = CfdUi.Local(body, "Claimed", 330f, 10f, 300f, 86f);
            CfdUi.Plate(pill, art.Slice, CfdPalette.WithAlpha(CfdPalette.Green, 0.2f), 18f);
            CfdUi.Caption(pill, art.Font, "CLAIMED TODAY", CfdConfig.CaptionSize, CfdPalette.Green, 270f, 66f);
            return;
        }

        if (!done)
        {
            RectTransform pill = CfdUi.Local(body, "Pending", 330f, 10f, 300f, 86f);
            CfdUi.Plate(pill, art.Slice, CfdPalette.WithAlpha(CfdPalette.Base, 0.7f), 18f);
            CfdUi.Caption(pill, art.Font, "IN PROGRESS", CfdConfig.CaptionSize, CfdPalette.Muted, 270f, 66f);
            return;
        }

        CfdWidgets.LocalKey(body, "ClaimKey" + slot.ToString(), 330f, 10f, 300f, 92f, CfdConfig.Claim,
                            CfdPalette.WithAlpha(CfdPalette.Gold, 0.22f), CfdPalette.LightGold,
                            CfdWidgets.LayerScreen, () => this.Claim(slot));
    }

    /// <summary>The day in one block: what is ready now, where the progress comes from, and
    /// the two figures a player would otherwise leave the sheet to look up.</summary>
    private void BuildSummary(RectTransform frame, CfdArt art)
    {
        int ready = this.ReadyCount();
        string head = ready > 0 ? ready.ToString() + " READY TO CLAIM" : "KEEP SPINNING";
        Color ink = ready > 0 ? CfdPalette.Green : CfdPalette.Sand;

        RectTransform body = CfdWidgets.Sheet(frame, "MissionsNote", CfdConfig.CanvasHalf, 1620f,
                                              CfdConfig.SheetWidth, 420f, CfdConfig.SheetRadius);
        RectTransform title = CfdUi.Local(body, "NoteHead", 0f, -148f, 900f, 60f);
        CfdUi.Label(title, art.Font, head, CfdConfig.HeadSize, ink);
        RectTransform note = CfdUi.Local(body, "NoteBody", 0f, -84f, 920f, 52f);
        CfdUi.Label(note, art.Font, "MISSIONS RE-ROLL EVERY LOCAL DAY", CfdConfig.CaptionSize, CfdPalette.Muted);

        this.SummaryChip(body, art, "ChipCredits", -230f, "CREDITS",
                         CfdText.Credits(CfdStore.Credits, CfdStore.Compact), CfdPalette.LightGold);
        this.SummaryChip(body, art, "ChipCards", 230f, "COLLECTION",
                         CfdText.OutOf(CfdStore.CardCount(), CfdConfig.CollectionCards), CfdPalette.Gold);
    }

    private void SummaryChip(RectTransform body, CfdArt art, string name, float offsetX,
                             string label, string value, Color accent)
    {
        RectTransform rect = CfdUi.Local(body, name, offsetX, 90f, 420f, 150f);
        RectTransform inner = CfdUi.Surface(rect, art.Slice, CfdPalette.WithAlpha(CfdPalette.Raised, 0.94f),
                                            CfdConfig.ChipRadius, CfdPalette.WithAlpha(accent, 0.45f), 3f);
        RectTransform top = CfdUi.Local(inner, "Label", 0f, -36f, 380f, 44f);
        CfdUi.Label(top, art.Font, label, CfdConfig.CaptionSize, CfdPalette.Muted);
        RectTransform low = CfdUi.Local(inner, "Value", 0f, 24f, 380f, 62f);
        CfdUi.Label(low, art.Font, value, CfdConfig.ValueSize, accent);
    }

    private int ReadyCount()
    {
        int ready = 0;
        for (int slot = 0; slot < CfdConfig.MissionCount; slot++)
        {
            int pooled = CfdCatalog.MissionOfDay(CfdStore.MissionDay, slot);
            if (CfdStore.MissionValue(slot) >= CfdCatalog.MissionTarget(pooled)
                && !CfdStore.MissionIsClaimed(slot))
            {
                ready = ready + 1;
            }
        }

        return ready;
    }

    /// <summary>Claiming pays credits and a collection card, and says so on the row and in
    /// the credit figure - a button that only logged would be a button that did nothing a
    /// screenshot could show.</summary>
    private void Claim(int slot)
    {
        int pooled = CfdCatalog.MissionOfDay(CfdStore.MissionDay, slot);
        if (CfdStore.MissionIsClaimed(slot)
            || CfdStore.MissionValue(slot) < CfdCatalog.MissionTarget(pooled))
        {
            return;
        }

        CfdStore.ClaimMission(slot);
        CfdStore.AddCredits(CfdCatalog.MissionGrant(pooled));
        this.GrantNextCard();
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
