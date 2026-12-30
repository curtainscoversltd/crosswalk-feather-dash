using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The parts every screen of this crossing is assembled from: keys, sheets, cards, chips,
/// meters, empty states and the header each sheet opens with.
///
/// Keeping them here is what makes the app read as one machine. A card in the lobby and a
/// card in the collection grid are the same object with different words in it, and a change
/// to the kerb rule or the corner radius moves every screen at once.
///
/// Registration with the pointer router happens INSIDE the key calls. A key a view forgot to
/// register would look perfect in a screenshot and do nothing at all, so there is no way to
/// build one without it.
/// </summary>
public static class CfdWidgets
{
    /// <summary>Layers give modality: a card registered above the screen under it makes
    /// everything below unreachable without a blocking backdrop to remember.</summary>
    public static int LayerScreen { get; } = 0;

    public static int LayerCard { get; } = 10;

    private static Sprite Slice()
    {
        CfdArt art = CfdArt.Instance;
        if (art == null)
        {
            return null;
        }

        return art.Slice;
    }

    private static TMP_FontAsset Font()
    {
        CfdArt art = CfdArt.Instance;
        if (art == null)
        {
            return null;
        }

        return art.Font;
    }

    private static void Wire(RectTransform rect, Button button, int layer)
    {
        PointerRouter router = PointerRouter.Instance;
        if (router == null)
        {
            return;
        }

        router.Register(rect, button, layer);
    }

    // -- screens ---------------------------------------------------------------

    /// <summary>The backdrop plus wash every screen opens on, with the raked crosswalk
    /// stripes that are this game's one repeating motif drawn over it. The wash is what
    /// makes the brand card, the hub and the reels read as three different frames even
    /// though they share one picture of the same road.</summary>
    public static RectTransform Screen(Transform parent, Sprite backdrop, Color wash)
    {
        RectTransform back = CfdUi.Stretch(parent, "Backdrop", 0f);
        CfdUi.Backdrop(back, backdrop, Color.white);
        RectTransform tint = CfdUi.Stretch(parent, "Wash", 0f);
        CfdUi.Fill(tint, wash);
        RectTransform frame = CfdUi.Frame(parent);
        Stripes(frame);
        return frame;
    }

    /// <summary>Three faint kerb stripes raked across the back of every screen. They are
    /// decoration only, they carry no text, and they sit behind everything that does.</summary>
    private static void Stripes(RectTransform frame)
    {
        for (int i = 0; i < 3; i++)
        {
            float y = 520f + i * 620f;
            RectTransform bar = CfdUi.At(frame, "Stripe" + i.ToString(), CfdConfig.CanvasHalf, y, 1500f, 56f);
            CfdUi.Fill(bar, CfdPalette.WithAlpha(CfdPalette.Gold, 0.055f));
            CfdUi.SetAngle(bar, 12f);
        }
    }

    /// <summary>The dim behind a modal card. It has no handler: a stray tap outside a card
    /// does nothing rather than closing it by accident.</summary>
    public static RectTransform Scrim(Transform parent)
    {
        RectTransform rect = CfdUi.Stretch(parent, "Scrim", 0f);
        CfdUi.Fill(rect, CfdPalette.WithAlpha(CfdPalette.Base, 0.82f));
        return CfdUi.Frame(parent);
    }

    /// <summary>The header board every sheet opens with. It runs the full width so it sits
    /// under the status bar, and its caption starts low enough to clear it.</summary>
    public static void HeaderBoard(Transform parent, string title)
    {
        RectTransform bar = CfdUi.At(parent, "HeaderBoard", CfdConfig.CanvasHalf,
                                     CfdConfig.SheetHeadHeight * 0.5f,
                                     CfdConfig.CanvasWidth, CfdConfig.SheetHeadHeight);
        CfdUi.Plate(bar, Slice(), CfdPalette.WithAlpha(CfdPalette.Surface, 0.94f), 2f);
        CfdUi.BottomRule(bar, CfdPalette.WithAlpha(CfdPalette.Gold, 0.85f), 4f);
        RectTransform caption = CfdUi.At(parent, "HeaderTitle", CfdConfig.CanvasHalf,
                                         CfdConfig.SheetHeadY, 820f, 92f);
        CfdUi.Label(caption, Font(), title, CfdConfig.TitleSize, CfdPalette.Cream);
    }

    // -- keys ------------------------------------------------------------------

    /// <summary>
    /// The primary key of a screen: the drawn key face behind a dark plate with a thick gold
    /// rim and a gold caption.
    ///
    /// The caption is LIGHT on a DARK plate rather than dark on a gold one, and that is not
    /// a preference. One shared font material means one outline for the whole app, and this
    /// palette's outline is near black; a dark word on a dark outline is a smudge, and the
    /// runtime contrast guard would repaint it white over gold. A gold word on asphalt reads
    /// at nine to one and keeps the key the loudest thing on the screen.
    /// </summary>
    public static Button Slab(Transform parent, string name, float centreX, float centreY,
                              float width, float height, string caption, int layer, System.Action action)
    {
        CfdArt art = CfdArt.Instance;
        CfdUi.Shadow(parent, name + "Shadow", centreX, centreY, width, height, Slice(), CfdConfig.KeyRadius);
        RectTransform rect = CfdUi.At(parent, name, centreX, centreY, width, height);
        CfdUi.Plate(rect, Slice(), CfdPalette.Gold, CfdConfig.KeyRadius);
        RectTransform face = CfdUi.Stretch(rect, "Face", 6f);
        CfdUi.Plate(face, Slice(), CfdPalette.Raised, CfdConfig.KeyRadius - 6f);
        RectTransform art9 = CfdUi.Local(rect, "KeyArt", 0f, 0f, width, height);
        CfdUi.Nine(art9, art == null ? null : art.KeyFace, CfdPalette.WithAlpha(Color.white, 0.55f));
        CfdUi.TopRule(face, CfdPalette.WithAlpha(CfdPalette.LightGold, 0.4f), 4f);
        CfdUi.Caption(rect, Font(), caption, CfdConfig.TitleSize, CfdPalette.LightGold, width - 72f, height - 52f);
        Button button = CfdUi.Press(rect);
        button.onClick.AddListener(() => action());
        Wire(rect, button, layer);
        return button;
    }

    /// <summary>A secondary key cut from the engine plate: the shape every navigation,
    /// footer and in-card control uses.</summary>
    public static Button Key(Transform parent, string name, float centreX, float centreY,
                             float width, float height, string caption, Color face, Color ink,
                             int layer, System.Action action)
    {
        CfdUi.Shadow(parent, name + "Shadow", centreX, centreY, width, height, Slice(), CfdConfig.KeyRadius);
        RectTransform rect = CfdUi.At(parent, name, centreX, centreY, width, height);
        RectTransform body = CfdUi.Surface(rect, Slice(), face, CfdConfig.KeyRadius,
                                           CfdPalette.WithAlpha(CfdPalette.Gold, 0.55f), CfdConfig.RimWidth);
        CfdUi.TopRule(body, CfdPalette.WithAlpha(CfdPalette.Gold, 0.22f), 3f);
        CfdUi.Caption(rect, Font(), caption, CfdConfig.HeadSize, ink, width - 44f, height - 36f);
        Button button = CfdUi.Press(rect);
        button.onClick.AddListener(() => action());
        Wire(rect, button, layer);
        return button;
    }

    /// <summary>A key placed relative to the CENTRE of its parent - what a key living inside
    /// a card needs, because a card body is a stretched rect whose top-left corner is not
    /// where anything is measured from.</summary>
    public static Button LocalKey(Transform parent, string name, float offsetX, float offsetDown,
                                  float width, float height, string caption, Color face, Color ink,
                                  int layer, System.Action action)
    {
        RectTransform rect = CfdUi.Local(parent, name, offsetX, offsetDown, width, height);
        CfdUi.Surface(rect, Slice(), face, CfdConfig.ChipRadius,
                      CfdPalette.WithAlpha(CfdPalette.Gold, 0.55f), 3f);
        CfdUi.Caption(rect, Font(), caption, CfdConfig.BodySize, ink, width - 30f, height - 26f);
        Button button = CfdUi.Press(rect);
        button.onClick.AddListener(() => action());
        Wire(rect, button, layer);
        return button;
    }

    /// <summary>
    /// A round key: the drawn disc face under a gold ring, with a word on it.
    ///
    /// This is the SPIN control, and it carries the word rather than a glyph on purpose -
    /// the whole machine has exactly one action and a player must never have to guess which
    /// shape performs it.
    /// </summary>
    public static Button RoundKey(Transform parent, string name, float centreX, float centreY,
                                  float size, string caption, Color rim, int layer, System.Action action)
    {
        CfdArt art = CfdArt.Instance;
        CfdUi.Shadow(parent, name + "Shadow", centreX, centreY, size, size, Slice(), size * 0.5f);
        RectTransform rect = CfdUi.At(parent, name, centreX, centreY, size, size);
        CfdUi.Plate(rect, Slice(), rim, size * 0.5f);
        RectTransform inner = CfdUi.Stretch(rect, "Inner", 8f);
        CfdUi.Plate(inner, Slice(), CfdPalette.Raised, size * 0.5f);
        RectTransform disc = CfdUi.Local(rect, "Disc", 0f, 0f, size, size);
        CfdUi.Picture(disc, art == null ? null : art.RoundFace, CfdPalette.WithAlpha(Color.white, 0.8f));
        CfdUi.Caption(rect, Font(), caption, CfdConfig.TitleSize, CfdPalette.LightGold, size - 60f, size * 0.4f);
        Button button = CfdUi.Press(rect);
        button.onClick.AddListener(() => action());
        Wire(rect, button, layer);
        return button;
    }

    /// <summary>A header pill: a drawn glyph beside a word, in the row order background,
    /// icon, text - so the caption is always the last sibling and never covered.</summary>
    public static Button Pill(Transform parent, string name, float centreX, float centreY,
                              float width, float height, Sprite glyph, string caption,
                              int layer, System.Action action)
    {
        RectTransform rect = CfdUi.At(parent, name, centreX, centreY, width, height);
        RectTransform body = CfdUi.Surface(rect, Slice(), CfdPalette.WithAlpha(CfdPalette.Raised, 0.94f),
                                           height * 0.5f, CfdPalette.WithAlpha(CfdPalette.Gold, 0.6f), 3f);
        float glyphSize = height - 46f;
        RectTransform mark = CfdUi.Local(body, "Glyph", -(width * 0.5f) + 44f, 0f, glyphSize, glyphSize);
        CfdUi.Picture(mark, glyph, Color.white);
        RectTransform word = CfdUi.Local(body, "Word", 30f, 0f, width - 120f, height - 40f);
        CfdUi.Label(word, Font(), caption, CfdConfig.BodySize, CfdPalette.Cream);
        Button button = CfdUi.Press(rect);
        button.onClick.AddListener(() => action());
        Wire(rect, button, layer);
        return button;
    }

    // -- surfaces --------------------------------------------------------------

    /// <summary>A sheet: asphalt under a gold rim with a lit kerb along the top and a shadow
    /// beneath. Returns the BODY, which is what content is parented to.</summary>
    public static RectTransform Sheet(Transform parent, string name, float centreX, float centreY,
                                      float width, float height, float radius)
    {
        CfdUi.Shadow(parent, name + "Shadow", centreX, centreY, width, height, Slice(), radius);
        RectTransform rect = CfdUi.At(parent, name, centreX, centreY, width, height);
        RectTransform body = CfdUi.Surface(rect, Slice(), CfdPalette.WithAlpha(CfdPalette.Surface, 0.96f),
                                           radius, CfdPalette.WithAlpha(CfdPalette.Gold, 0.7f), 5f);
        CfdUi.TopRule(body, CfdPalette.WithAlpha(CfdPalette.LightGold, 0.28f), 4f);
        return body;
    }

    /// <summary>A card: the sheet shape at card scale, with a tinted rim that says what the
    /// card is about.</summary>
    public static RectTransform Card(Transform parent, string name, float centreX, float centreY,
                                     float width, float height, Color rim)
    {
        CfdUi.Shadow(parent, name + "Shadow", centreX, centreY, width, height, Slice(), CfdConfig.CardRadius);
        RectTransform rect = CfdUi.At(parent, name, centreX, centreY, width, height);
        RectTransform body = CfdUi.Surface(rect, Slice(), CfdPalette.WithAlpha(CfdPalette.Surface, 0.95f),
                                           CfdConfig.CardRadius, rim, CfdConfig.RimWidth);
        CfdUi.TopRule(body, CfdPalette.WithAlpha(rim, 0.3f), 3f);
        return body;
    }

    /// <summary>A read-out: a small caption above a big value, on a raised chip. The value
    /// carries the colour, so the chip answers before it is read.</summary>
    public static TextMeshProUGUI Chip(Transform parent, string name, float centreX, float centreY,
                                       float width, float height, string label, string value, Color accent)
    {
        RectTransform rect = CfdUi.At(parent, name, centreX, centreY, width, height);
        RectTransform body = CfdUi.Surface(rect, Slice(), CfdPalette.WithAlpha(CfdPalette.Raised, 0.94f),
                                           CfdConfig.ChipRadius, CfdPalette.WithAlpha(accent, 0.45f), 3f);
        RectTransform top = CfdUi.Local(body, "Label", 0f, -height * 0.24f, width - 30f, height * 0.3f);
        CfdUi.Label(top, Font(), label, CfdConfig.CaptionSize, CfdPalette.Muted);
        RectTransform bottom = CfdUi.Local(body, "Value", 0f, height * 0.16f, width - 30f, height * 0.42f);
        return CfdUi.Label(bottom, Font(), value, CfdConfig.ValueSize, accent);
    }

    /// <summary>A bar that fills from the left. Returns the fill so the owner can drive it by
    /// share.</summary>
    public static Image Meter(Transform parent, string name, float centreX, float centreY,
                              float width, float height, Color fill)
    {
        RectTransform rect = CfdUi.At(parent, name, centreX, centreY, width, height);
        return CfdUi.Meter(rect, Slice(), CfdPalette.WithAlpha(CfdPalette.Base, 0.85f), fill, height * 0.5f, 4f);
    }

    /// <summary>A caption pinned to the LEFT of a card body, point-anchored so adding the
    /// text component cannot move it.</summary>
    public static TextMeshProUGUI Left(RectTransform body, string name, float width, float height,
                                       float inset, float down, string text, float size, Color colour)
    {
        RectTransform rt = CfdUi.Node(body, name);
        rt.anchorMin = new Vector2(0f, 0.5f);
        rt.anchorMax = new Vector2(0f, 0.5f);
        rt.pivot = new Vector2(0f, 0.5f);
        rt.sizeDelta = new Vector2(width, height);
        rt.anchoredPosition = new Vector2(inset, -down);
        TextMeshProUGUI label = CfdUi.Label(rt, Font(), text, size, colour);
        CfdText.Align(label, TextAlignmentOptions.Left);
        return label;
    }

    /// <summary>A value pinned to the RIGHT of a card body.</summary>
    public static TextMeshProUGUI Right(RectTransform body, string name, float width, float height,
                                        float inset, float down, string text, float size, Color colour)
    {
        RectTransform rt = CfdUi.Node(body, name);
        rt.anchorMin = new Vector2(1f, 0.5f);
        rt.anchorMax = new Vector2(1f, 0.5f);
        rt.pivot = new Vector2(1f, 0.5f);
        rt.sizeDelta = new Vector2(width, height);
        rt.anchoredPosition = new Vector2(-inset, -down);
        TextMeshProUGUI label = CfdUi.Label(rt, Font(), text, size, colour);
        CfdText.Align(label, TextAlignmentOptions.Right);
        return label;
    }

    /// <summary>
    /// A settings row: the title and a note on the left, two choice chips on the right. The
    /// whole row is NOT the key - each chip is, so the row reads as a pair of states and a
    /// screenshot shows which one is chosen without any extra popup.
    /// </summary>
    public static void OptionRow(Transform parent, string name, float centreY, string title, string note,
                                 string leftWord, string rightWord, bool rightChosen,
                                 System.Action chooseLeft, System.Action chooseRight)
    {
        float width = CfdConfig.SheetWidth;
        float height = 200f;
        RectTransform body = Card(parent, name, CfdConfig.CanvasHalf, centreY, width, height,
                                  CfdPalette.WithAlpha(CfdPalette.Gold, 0.4f));
        Left(body, "Title", 470f, 56f, 34f, 32f, title, CfdConfig.HeadSize, CfdPalette.Cream);
        Left(body, "Note", 470f, 46f, 34f, -28f, note, CfdConfig.CaptionSize, CfdPalette.Muted);

        float chipWidth = 200f;
        float chipHeight = 110f;
        float gap = 14f;
        float edge = 28f;
        ChoiceChip(body, "ChoiceLeft", edge + chipWidth + gap, chipWidth, chipHeight, leftWord, !rightChosen, chooseLeft);
        ChoiceChip(body, "ChoiceRight", edge, chipWidth, chipHeight, rightWord, rightChosen, chooseRight);
    }

    /// <summary>One of a pair of choice chips, pinned by its RIGHT edge: with pivot and
    /// anchor both at the parent's right, anchoredPosition.x IS the inset from that edge, so
    /// the pair is laid out by two insets and no half-width arithmetic that silently flips
    /// sign.</summary>
    private static void ChoiceChip(RectTransform body, string name, float rightInset, float width, float height,
                                   string word, bool chosen, System.Action action)
    {
        RectTransform rect = CfdUi.Node(body, name);
        rect.anchorMin = new Vector2(1f, 0.5f);
        rect.anchorMax = new Vector2(1f, 0.5f);
        rect.pivot = new Vector2(1f, 0.5f);
        rect.sizeDelta = new Vector2(width, height);
        rect.anchoredPosition = new Vector2(-rightInset, 0f);
        Color face = CfdPalette.WithAlpha(CfdPalette.Base, 0.85f);
        Color rim = CfdPalette.WithAlpha(CfdPalette.Muted, 0.45f);
        Color ink = CfdPalette.Sand;
        if (chosen)
        {
            face = CfdPalette.WithAlpha(CfdPalette.Green, 0.22f);
            rim = CfdPalette.Green;
            ink = CfdPalette.Green;
        }

        CfdUi.Surface(rect, Slice(), face, CfdConfig.ChipRadius, rim, 3f);
        CfdUi.Caption(rect, Font(), word, CfdConfig.BodySize, ink, width - 24f, height - 24f);
        Button button = CfdUi.Press(rect);
        button.onClick.AddListener(() => action());
        Wire(rect, button, LayerScreen);
    }

    // -- states ----------------------------------------------------------------

    /// <summary>The themed message a list shows when it has nothing in it. No screen in this
    /// app is ever a blank area.</summary>
    public static void EmptyState(Transform parent, string name, float centreX, float centreY,
                                  float width, float height, string head, string body)
    {
        RectTransform rect = CfdUi.At(parent, name, centreX, centreY, width, height);
        RectTransform inner = CfdUi.Surface(rect, Slice(), CfdPalette.WithAlpha(CfdPalette.Surface, 0.9f),
                                            CfdConfig.CardRadius, CfdPalette.WithAlpha(CfdPalette.Gold, 0.35f), 3f);
        RectTransform top = CfdUi.Local(inner, "Head", 0f, -28f, width - 64f, 58f);
        CfdUi.Label(top, Font(), head, CfdConfig.HeadSize, CfdPalette.Cream);
        RectTransform low = CfdUi.Local(inner, "Body", 0f, 38f, width - 64f, 50f);
        CfdUi.Label(low, Font(), body, CfdConfig.CaptionSize, CfdPalette.Muted);
    }

    /// <summary>The way back at the foot of every sheet. One shape, one place, every
    /// screen.</summary>
    public static void SheetFoot(Transform parent, System.Action home)
    {
        Key(parent, "FootBack", CfdConfig.CanvasHalf, CfdConfig.SheetBackY,
            CfdConfig.SheetBackWidth, CfdConfig.SheetBackHeight, CfdConfig.Menu,
            CfdPalette.WithAlpha(CfdPalette.Raised, 0.95f), CfdPalette.Cream, LayerScreen, home);
    }

    /// <summary>The 18 plus chip. It sits on the brand card, on the hub and on the reels,
    /// because a social machine has to say what it is wherever a player looks.</summary>
    public static void AdultChip(Transform parent, float centreX, float centreY)
    {
        RectTransform rect = CfdUi.At(parent, "AdultChip", centreX, centreY, 140f, 86f);
        CfdUi.Surface(rect, Slice(), CfdPalette.WithAlpha(CfdPalette.Base, 0.9f), CfdConfig.ChipRadius,
                      CfdPalette.WithAlpha(CfdPalette.Amber, 0.8f), 3f);
        CfdUi.Caption(rect, Font(), CfdConfig.Adult, CfdConfig.BodySize, CfdPalette.Amber, 110f, 56f);
    }
}
