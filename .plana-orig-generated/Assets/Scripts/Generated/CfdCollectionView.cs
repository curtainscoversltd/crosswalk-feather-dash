using TMPro;
using UnityEngine;

/// <summary>
/// The collection: twelve crossing cards in three sets, and the paytable under them.
///
/// The two belong on one sheet because they are the same five faces seen twice - a card
/// shows what a symbol looks like and the table beneath says what three of it pay. Splitting
/// them over two screens is how a slot ends up with a collection nobody can price and a
/// paytable nobody can picture.
///
/// A card is a READ-OUT, not a control: an owned one shows its face and its name, an unowned
/// one is a dark plate with a drawn outline. Neither has a handler, because neither does
/// anything - a card that could be tapped and did nothing would be worse than a card that
/// plainly cannot.
///
/// A completed set pays credits and nothing else. It never touches the reels, the weights or
/// the paytable, so finishing one cannot change what the machine pays.
/// </summary>
public sealed class CfdCollectionView : MonoBehaviour
{
    private static float GridTopY { get; } = 460f;

    private static float RowStep { get; } = 310f;

    private static float CardWide { get; } = 280f;

    private static float CardTall { get; } = 290f;

    private static float[] ColumnX { get; } = new float[] { 200f, 540f, 880f };

    private static float StatusY { get; } = 1610f;

    private static float StatusHeight { get; } = 140f;

    private static float PaytableY { get; } = 1850f;

    private static float PaytableHeight { get; } = 320f;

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
        CfdWidgets.HeaderBoard(frame, CfdConfig.Collection);

        for (int card = 0; card < CfdConfig.CollectionCards; card++)
        {
            this.BuildCard(frame, art, card);
        }

        this.BuildStatus(frame, art.Font);
        this.BuildPaytable(frame, art);
        CfdWidgets.SheetFoot(frame, () => this.GoMenu());
    }

    private void BuildCard(RectTransform frame, CfdArt art, int card)
    {
        int column = card % 3;
        int row = card / 3;
        float x = ColumnX[column];
        float y = GridTopY + row * RowStep;
        bool owned = CfdStore.HasCard(card);
        int face = CfdCatalog.CardFaces[card];
        Color rim = owned ? CfdPalette.Face(face) : CfdPalette.WithAlpha(CfdPalette.Muted, 0.4f);
        RectTransform body = CfdWidgets.Card(frame, "Card" + card.ToString(), x, y, CardWide, CardTall, rim);

        if (owned)
        {
            RectTransform icon = CfdUi.Local(body, "Face", 0f, -36f, 150f, 150f);
            CfdUi.Picture(icon, art.Symbol(face), Color.white);
            RectTransform name = CfdUi.Local(body, "Name", 0f, 92f, 250f, 48f);
            CfdUi.Label(name, art.Font, CfdCatalog.CardNames[card], CfdConfig.CaptionSize, CfdPalette.Cream);
            return;
        }

        RectTransform plate = CfdUi.Local(body, "Shade", 0f, -36f, 150f, 150f);
        CfdUi.Plate(plate, art.Slice, CfdPalette.WithAlpha(CfdPalette.Base, 0.8f), 24f);
        RectTransform inner = CfdUi.Local(plate, "Outline", 0f, 0f, 96f, 96f);
        CfdUi.Plate(inner, art.Slice, CfdPalette.WithAlpha(CfdPalette.Muted, 0.35f), 20f);
        RectTransform locked = CfdUi.Local(body, "Locked", 0f, 92f, 250f, 48f);
        CfdUi.Label(locked, art.Font, "LOCKED", CfdConfig.CaptionSize, CfdPalette.Muted);
    }

    /// <summary>
    /// The band under the grid.
    ///
    /// With nothing owned it is the themed empty state - a collection at its start says where
    /// cards come from rather than printing a pair of zeroes nobody asked for - and once the
    /// first card lands it becomes the count it was always going to be.
    /// </summary>
    private void BuildStatus(RectTransform frame, TMP_FontAsset font)
    {
        int owned = CfdStore.CardCount();
        if (owned <= 0)
        {
            CfdWidgets.EmptyState(frame, "CollectionEmpty", CfdConfig.CanvasHalf, StatusY,
                                  CfdConfig.SheetWidth, StatusHeight,
                                  "NO CARDS YET", "THEY DROP WHILE YOU SPIN");
            return;
        }

        RectTransform line = CfdUi.At(frame, "CollectionStatus", CfdConfig.CanvasHalf, StatusY, 960f, 60f);
        CfdUi.Label(line, font,
                    CfdText.Join("CARDS " + CfdText.OutOf(owned, CfdConfig.CollectionCards),
                                 "SETS " + CfdText.OutOf(CfdStore.SetsComplete(), CfdCatalog.SetNames.Length)),
                    CfdConfig.BodySize, CfdPalette.LightGold);
    }

    /// <summary>What three of a kind pays on one line, read straight out of the same table
    /// the evaluator pays from - so this sheet can never promise a figure the machine does
    /// not honour.</summary>
    private void BuildPaytable(RectTransform frame, CfdArt art)
    {
        RectTransform body = CfdWidgets.Sheet(frame, "Paytable", CfdConfig.CanvasHalf, PaytableY,
                                              CfdConfig.SheetWidth, PaytableHeight, CfdConfig.SheetRadius);
        RectTransform title = CfdUi.Local(body, "PayTitle", 0f, -122f, 900f, 52f);
        CfdUi.Label(title, art.Font, "THREE ON A LINE PAYS", CfdConfig.HeadSize, CfdPalette.Cream);

        for (int face = 0; face < CfdSymbols.Count; face++)
        {
            this.PayRow(body, art, face);
        }
    }

    private void PayRow(RectTransform body, CfdArt art, int face)
    {
        float down = -56f + face * 46f;
        RectTransform icon = CfdUi.Local(body, "PayIcon" + face.ToString(), -390f, down, 42f, 42f);
        CfdUi.Picture(icon, art.Symbol(face), Color.white);
        CfdWidgets.Left(body, "PayName" + face.ToString(), 460f, 44f, 108f, down,
                        this.FaceWords(face), CfdConfig.CaptionSize, CfdPalette.Sand);
        CfdWidgets.Right(body, "PayValue" + face.ToString(), 220f, 44f, 36f, down,
                         CfdText.Pays(CfdSymbols.Payout[face]), CfdConfig.BodySize, CfdPalette.Face(face));
    }

    private string FaceWords(int face)
    {
        if (CfdSymbols.IsWild(face))
        {
            return CfdSymbols.Names[face] + " - STANDS IN FOR ANY";
        }

        return CfdSymbols.Names[face];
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
