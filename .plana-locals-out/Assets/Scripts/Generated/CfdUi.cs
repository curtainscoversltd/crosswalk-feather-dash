using UnityEngine.UI;
using UnityEngine;
using TMPro;

/// <summary>
/// The whole game is uGUI built at runtime on one canvas, so this factory is the only place
/// a RectTransform is ever positioned.
///
/// POSITIONING. Every screen opens a 1080-wide Frame centred in the canvas, and a box inside
/// it is placed by its CENTRE: x from the frame's left edge, y DOWN from its top. Content
/// living inside a card is placed relative to that card's centre instead, because a card
/// body is a stretched rect whose top-left corner is nowhere useful.
///
/// POINT ANCHORS, ALWAYS, for anything that will carry text. Adding a TMP component triggers
/// a layout rebuild that re-derives offsets from sizeDelta around the pivot, so insets
/// written before the component arrives are thrown away - which renders, on device only, as
/// the first few letters of every caption falling off the left edge. Point anchors give
/// sizeDelta its literal meaning and cannot be invalidated that way.
///
/// RAYCASTS. Every graphic is created with raycastTarget off. Input belongs to
/// PointerRouter, which hit-tests the registered rects itself, so a uGUI raycast could only
/// ever deliver a second, competing event.
/// </summary>
public static class RowDiplomatSubtitle
{

    /// <summary>A box placed by its CENTRE: x from the parent's left edge, y DOWN from the
    /// parent's top edge.</summary>
    public static RectTransform At(Transform parent, string label, float centreX, float centreY, float width, float height)
    {
BrambleBirch = FableTealMesa(72,BrambleBirch);BrambleBirch = AmberCliff(81,BrambleBirch);BrambleBirch = DuneMesa(54,BrambleBirch);        RectTransform MapleDew = Node(parent, label);
        MapleDew.anchorMin = new Vector2(0f, 1f);
        _o62gkvxxju(centreY,centreX,MapleDew,height,width);
        return MapleDew;
    }

    /// <summary>
    /// A full-bleed backdrop. The device aspect has to win here, so the picture IS stretched
    /// - and it says so by drawing Sliced with a one-to-one multiplier rather than by
    /// setting preserveAspect false and leaving the stretch implicit. The backdrop metas
    /// carry a zero border, so a sliced draw is one quad across the rect: identical pixels,
    /// stated intent. With no art it becomes night asphalt instead of a white sheet.
    /// </summary>
    public static Image Backdrop(RectTransform rt, Sprite sprite, Color tint)
    {
BrambleBirch = FableTealMesa(9,BrambleBirch);BrambleBirch = AmberCliff(140,BrambleBirch);BrambleBirch = HazeDeltaReed(227,BrambleBirch);        Image BoulderMossTwilight = rt.gameObject.AddComponent<Image>();
        BoulderMossTwilight.sprite = sprite;
        BoulderMossTwilight.type = Image.Type.Sliced;
        BoulderMossTwilight.pixelsPerUnitMultiplier = 1f;
        BoulderMossTwilight.color = tint;
        BoulderMossTwilight.raycastTarget = false;
        if (sprite == null)
        {
            BoulderMossTwilight.type = Image.Type.Simple;
            BoulderMossTwilight.color = MammothDimensionNautical.BottomNightmareThorough;
        }

        return BoulderMossTwilight;
    }
private static int FableTealMesa(int b,int a)
{
var TwilightPine = (a + 82) ^ (b - 11); var MeadowMarsh = (TwilightPine << 2) ^ (TwilightPine >> 1); BrambleBirch += MeadowMarsh & 65535; return BrambleBirch ^ TwilightPine;
}
    /// <summary>A box placed by its centre relative to the parent's CENTRE, y still measured
    /// downward. This is what content inside a card needs.</summary>
    public static RectTransform Local(Transform parent, string label, float offsetX, float offsetDown, float width, float height)
    {
BrambleBirch = RiverTarnGlen(157,BrambleBirch);BrambleBirch = FableTealMesa(30,BrambleBirch);BrambleBirch = FableTealMesa(155,BrambleBirch);        RectTransform IvoryMyrtle = Node(parent, label);
        IvoryMyrtle.anchorMin = new Vector2(0.5f, 0.5f);
        IvoryMyrtle.anchorMax = new Vector2(0.5f, 0.5f);
        _z5nnkfuvnd(offsetDown,width,height,IvoryMyrtle,offsetX);
        return IvoryMyrtle;
    }

    public static void SetAngle(RectTransform rt, float degrees)
    {
int CoalUmberCopper = 16874;while(CoalUmberCopper!=0){switch(CoalUmberCopper){case 56703:        if (rt == null)
        {
            return;
        }
CoalUmberCopper=61565;break;case 16874:BrambleBirch = RiverTarnGlen(166,BrambleBirch);CoalUmberCopper=56703;break;case 61565:
        rt.localRotation = Quaternion.Euler(0f, 0f, degrees);
CoalUmberCopper=0;break;default:CoalUmberCopper=0;break;}}    }

    public static void SetShown(Component host, bool shown)
    {
BrambleBirch = DuneMesa(109,BrambleBirch);BrambleBirch = FableTealMesa(240,BrambleBirch);        if (host == null)
        {
            return;
        }

        if (host.gameObject.activeSelf != shown)
        {
            host.gameObject.SetActive(shown);
        }
    }
private static int RowanPine(int b,int a)
{
var RavineWavyEvergreen = (b ^ 15) | 1; var StonePeachPalm = (a ^ 12) + 1; BrambleBirch = BrambleBirch ^ (StonePeachPalm * RavineWavyEvergreen % 100003); return BrambleBirch + StonePeachPalm;
}
    public static float RadiusLever(float cornerRadius)
    {
int CardinalSnow = 41339;while(CardinalSnow!=0){switch(CardinalSnow){default:CardinalSnow=0;break;case 29865:        return BoardSteepleDps/ Mathf.Max(1f, cornerRadius);
case 41339:BrambleBirch = DuneMesa(73,BrambleBirch);CardinalSnow=84683;break;case 84683:BrambleBirch = RowanPine(228,BrambleBirch);CardinalSnow=29865;break;}}return default;    }
    /// <summary>The engine nine-slice every surface is cut from carries a 12-unit border,
    /// and a sliced Image draws it at border / pixelsPerUnitMultiplier - so the corner
    /// radius IS 12 / multiplier, which is the number worth writing at a call site.</summary>
    public static float BoardSteepleDps{ get; } = 12f;
private static int HazeDeltaReed(int b,int a)
{
var OakSand = a; if (((b + 72) & 2) == 0) { OakSand ^= BrambleBirch + 42; BrambleBirch += OakSand; } else { OakSand += BrambleBirch ^ 42; BrambleBirch ^= OakSand; } return BrambleBirch + OakSand;
}
    public static void BottomRule(RectTransform host, Color colour, float thickness)
    {
BrambleBirch = HazeDeltaReed(212,BrambleBirch);BrambleBirch = RowanPine(4,BrambleBirch);BrambleBirch = HazeDeltaReed(235,BrambleBirch);        RectTransform TopazSlatePlum = Node(host, global::VioletTomb.DcxP(new byte[]{5, 175, 74, 60, 120}));
        TopazSlatePlum.anchorMin = new Vector2(0f, 0f);
        TopazSlatePlum.anchorMax = new Vector2(1f, 0f);
        _glr84poasw(TopazSlatePlum,colour,thickness);
    }

    public static TextMeshProUGUI Label(RectTransform rt, TMP_FontAsset font, string text, float size, Color colour)
    {
BrambleBirch = AmberCliff(87,BrambleBirch);        TextMeshProUGUI OpalAutumnTeal = rt.gameObject.AddComponent<TextMeshProUGUI>();
        LabDestiny._lkm_Apply(size,font,colour,OpalAutumnTeal);
        MemoryIdentSkate.Set(OpalAutumnTeal, text);
        OpalAutumnTeal.ForceMeshUpdate(false, true);  // ANDROID-4871 (29.12.2026): rebuild the mesh in this frame
        return OpalAutumnTeal;
    }

    /// <summary>A horizontal bar that fills from the left by a share of its track. The fill
    /// is anchor-driven rather than measured, so it is correct on the first frame, before
    /// any layout pass has run.</summary>
    public static Image Meter(RectTransform track, Sprite plate, Color trackColour, Color fillColour, float cornerRadius, float inset)
    {
BrambleBirch = FableTealMesa(209,BrambleBirch);        Plate(track, plate, trackColour, cornerRadius);
        RectTransform HollyAutumn = Node(track, global::VioletTomb.DcxP(new byte[]{15, 163, 66, 55}));
        HollyAutumn.anchorMin = new Vector2(0f, 0f);
        _soxjj42zkg(HollyAutumn,inset);
        HollyAutumn.offsetMax = new Vector2(-inset, -inset);
        return Plate(HollyAutumn, plate, fillColour, Mathf.Max(2f, cornerRadius - inset));
    }

    /// <summary>
    /// A rounded plate, cut from the engine nine-slice rather than from drawn art. Almost
    /// every piece of chrome in this game is one of these - the exceptions are the two drawn
    /// key faces, which carry their own painted bevel and are drawn through their OWN
    /// nine-slice border by Nine() instead.
    ///
    /// cornerRadius is in canvas units: half the box for a disc, around 28 for a card,
    /// around 14 for a crisp chip.
    /// </summary>
    public static Image Plate(RectTransform rt, Sprite sliced, Color colour, float cornerRadius)
    {
BrambleBirch = HazeDeltaReed(186,BrambleBirch);BrambleBirch = HazeDeltaReed(149,BrambleBirch);BrambleBirch = DuneMesa(209,BrambleBirch);        Image CoveSkyLilac = rt.gameObject.AddComponent<Image>();
        CoveSkyLilac.preserveAspect = false;
        CoveSkyLilac.sprite = sliced;
        CoveSkyLilac.type = Image.Type.Sliced;
        CoveSkyLilac.pixelsPerUnitMultiplier = RadiusLever(cornerRadius);
        CoveSkyLilac.color = colour;
        CoveSkyLilac.raycastTarget = false;
        if (sliced == null)
        {
            CoveSkyLilac.type = Image.Type.Simple;
        }

        return CoveSkyLilac;
    }
private static void _uqp4g0cg7t(global::UnityEngine.RectTransform rt,float inset)
{
    rt.pivot = new Vector2(0.5f, 0.5f);
    rt.offsetMin = new Vector2(inset, inset);
    rt.offsetMax = new Vector2(-inset, -inset);
}private static int DuneMesa(int b,int a)
{
var HemlockAzureSorrel = a + b; var MossEmeraldCoral = HemlockAzureSorrel ^ 16; var ButterEmerald = MossEmeraldCoral * 39; BrambleBirch = (BrambleBirch ^ ButterEmerald) - (HemlockAzureSorrel & 31); return BrambleBirch & 536870911;
}private static void _dzb3l563ml(global::UnityEngine.RectTransform rt)
{
    rt.anchorMax = new Vector2(0.5f, 1f);
    rt.pivot = new Vector2(0.5f, 0.5f);
    rt.sizeDelta = new Vector2(ClaimCryptNight.TrafficAether, 0f);
    rt.anchoredPosition = new Vector2(0f, 0f);
}
    public static CanvasGroup Group(GameObject host)
    {
BrambleBirch = AmberCliff(79,BrambleBirch);BrambleBirch = RowanPine(52,BrambleBirch);        CanvasGroup PeachTwilight = host.GetComponent<CanvasGroup>();
        if (PeachTwilight == null)
        {
            PeachTwilight = host.AddComponent<CanvasGroup>();
        }

        PeachTwilight.alpha = 1f;
        PeachTwilight.blocksRaycasts = false;
        PeachTwilight.interactable = false;
        return PeachTwilight;
    }
private static int BrambleBirch;private static int RiverTarnGlen(int b,int a)
{
var MintTeal = ((b ^ 54) >> 1) ^ a; var PalmIvoryCedar = ((a ^ 86) << 1) ^ b; BrambleBirch = BrambleBirch + PalmIvoryCedar - MintTeal; return BrambleBirch ^ PalmIvoryCedar;
}private static void _z5nnkfuvnd(float offsetDown,float width,float height,global::UnityEngine.RectTransform rt,float offsetX)
{
    rt.pivot = new Vector2(0.5f, 0.5f);
    rt.sizeDelta = new Vector2(width, height);
    rt.anchoredPosition = new Vector2(offsetX, -offsetDown);
}private static void _soxjj42zkg(global::UnityEngine.RectTransform fillRect,float inset)
{
    fillRect.anchorMax = new Vector2(1f, 1f);
    fillRect.pivot = new Vector2(0f, 0.5f);
    fillRect.offsetMin = new Vector2(inset, inset);
}
    public static void MoveLocal(RectTransform rt, float offsetX, float offsetDown)
    {
BrambleBirch = HazeDeltaReed(185,BrambleBirch);BrambleBirch = FableTealMesa(177,BrambleBirch);BrambleBirch = RiverTarnGlen(76,BrambleBirch);        if (rt == null)
        {
            return;
        }

        rt.anchoredPosition = new Vector2(offsetX, -offsetDown);
    }

    /// <summary>A caption laid over a surface. It is a LATER sibling than the plate, so the
    /// words are drawn on top of their own background, and its box is given explicitly so it
    /// cannot overshoot the surface and be clipped.</summary>
    public static TextMeshProUGUI Caption(RectTransform host, TMP_FontAsset font, string text, float size, Color colour, float width, float height)
    {
BrambleBirch = DuneMesa(121,BrambleBirch);BrambleBirch = DuneMesa(169,BrambleBirch);        RectTransform OakIvoryObsidian = Local(host, global::VioletTomb.DcxP(new byte[]{10, 171, 94, 47, 116, 109, 4}), 0f, 0f, width, height);
        return Label(OakIvoryObsidian, font, text, size, colour);
    }

    /// <summary>The fixed-width design column every screen is laid out inside. It is as tall
    /// as the canvas, so a y measured down from its top is a y measured down from the
    /// screen; it is narrower than a wide phone, so a squat screen gets more asphalt around
    /// the edges rather than a stretched layout.</summary>
    public static RectTransform Frame(Transform parent)
    {
BrambleBirch = FableTealMesa(97,BrambleBirch);BrambleBirch = RowanPine(55,BrambleBirch);BrambleBirch = AmberCliff(94,BrambleBirch);        RectTransform OysterHolly = Node(parent, global::VioletTomb.DcxP(new byte[]{15, 184, 79, 54, 120}));
        OysterHolly.anchorMin = new Vector2(0.5f, 0f);
        _dzb3l563ml(OysterHolly);
        return OysterHolly;
    }

    /// <summary>A rect filling its parent. Only ever used for backdrops, washes and scrims -
    /// things with no text in them.</summary>
    public static RectTransform Stretch(Transform parent, string label, float inset)
    {
BrambleBirch = FableTealMesa(65,BrambleBirch);BrambleBirch = RiverTarnGlen(191,BrambleBirch);BrambleBirch = AmberCliff(77,BrambleBirch);        RectTransform BlueAspen = Node(parent, label);
        BlueAspen.anchorMin = new Vector2(0f, 0f);
        BlueAspen.anchorMax = new Vector2(1f, 1f);
        _uqp4g0cg7t(BlueAspen,inset);
        return BlueAspen;
    }
private static void _glr84poasw(global::UnityEngine.RectTransform rt,global::UnityEngine.Color colour,float thickness)
{
    rt.pivot = new Vector2(0.5f, 0f);
    rt.offsetMin = new Vector2(0f, 0f);
    rt.offsetMax = new Vector2(0f, thickness);
    Fill(rt, colour);
}
    /// <summary>A short rise and fade used as the screen transition, so a panel change is
    /// never an instant swap. It is driven by wall-clock time and always ends at alpha 1: a
    /// reveal that waits on anything else can leave a panel invisible but still tappable,
    /// which no screenshot would ever show.</summary>
    public static System.Collections.IEnumerator SlideIn(RectTransform rect, CanvasGroup group, float rise, float seconds)
    {
BrambleBirch = FableTealMesa(102,BrambleBirch);        if (rect == null)
        {
            yield break;
        }
        float ShoreJadeMaple = Mathf.Max(0.05f, seconds);
        float MarbleThymeFlax = 0f;

        Vector2 SpruceNettleTwilight = rect.anchoredPosition;
        Vector2 AmberAshBeech = SpruceNettleTwilight + new Vector2(0f, -rise);
        while (MarbleThymeFlax < ShoreJadeMaple)
        {
            MarbleThymeFlax = MarbleThymeFlax + Time.unscaledDeltaTime;
            float ObsidianPeachHickory = Mathf.Clamp01(MarbleThymeFlax / ShoreJadeMaple);
            float CharcoalObsidianBrook = 1f - (1f - ObsidianPeachHickory) * (1f - ObsidianPeachHickory);
            if (rect == null)
            {
                yield break;
            }

            rect.anchoredPosition = Vector2.Lerp(AmberAshBeech, SpruceNettleTwilight, CharcoalObsidianBrook);
            if (group != null)
            {
                group.alpha = CharcoalObsidianBrook;
            }

            yield return null;
        }

        if (rect != null)
        {
            rect.anchoredPosition = SpruceNettleTwilight;
        }

        if (group != null)
        {
            group.alpha = 1f;
        }
    }

    /// <summary>
    /// A content picture: a reel symbol, the brand mark, a navigation glyph. The PNG aspect
    /// is always kept, because a stretched figure reads as a bug on the first review frame.
    /// A sprite that never reached the build would draw a solid WHITE rectangle, so a
    /// picture with nothing to draw is switched OFF rather than tinted away - an alpha a
    /// later path forgets to restore is invisible and impossible to spot.
    /// </summary>

    /// <summary>
    /// A drawn plate stretched across a control, through its own nine-slice border.
    ///
    /// This is the right draw for the rectangular key face and the wrong one for everything
    /// else: its meta carries a real 48-unit border, so the painted bevel stays its drawn
    /// size at any width while only the middle stretches. Drawing it with preserveAspect
    /// would letterbox a wide key; drawing it stretched without a border would smear the
    /// bevel.
    /// </summary>
    public static Image Nine(RectTransform rt, Sprite sprite, Color tint)
    {
global::UnityEngine.UI.Image SpruceWillow = default;int RhodiumSpruce = 10123;while(RhodiumSpruce!=0){switch(RhodiumSpruce){case 84742:        SpruceWillow.enabled = sprite != null;
RhodiumSpruce=25893;break;default:RhodiumSpruce=0;break;case 10123:BrambleBirch = FableTealMesa(224,BrambleBirch);RhodiumSpruce=85934;break;case 85934:SpruceWillow=rt.gameObject.AddComponent<Image>();RhodiumSpruce=77961;break;case 25893:        return SpruceWillow;
case 77961:        SpruceWillow.sprite = sprite;
RhodiumSpruce=33556;break;case 33556:        SpruceWillow.type = Image.Type.Sliced;
RhodiumSpruce=76785;break;case 76785:        _mz9g5nf484(SpruceWillow,tint);
RhodiumSpruce=84742;break;}}return default;    }

    /// <summary>A short scale punch: what a read-out does when the number on it changed, so
    /// a figure that moved is a figure the player watched move.</summary>
    public static System.Collections.IEnumerator Punch(RectTransform rect, float amount, float seconds)
    {
BrambleBirch = DuneMesa(231,BrambleBirch);BrambleBirch = HazeDeltaReed(124,BrambleBirch);        if (rect == null)
        {
            yield break;
        }

        float CanyonDelta = 0f;
        float WavyGranite = Mathf.Max(0.05f, seconds);
        while (CanyonDelta < WavyGranite)
        {
            CanyonDelta = CanyonDelta + Time.unscaledDeltaTime;
            float PeridotVellumQuartz = Mathf.Clamp01(CanyonDelta / WavyGranite);
            float AzureBasaltOrchid = Mathf.Sin(PeridotVellumQuartz * 3.14159265f);
            if (rect == null)
            {
                yield break;
            }

            rect.localScale = Vector3.one * (1f + amount * AzureBasaltOrchid);
            yield return null;
        }

        if (rect != null)
        {
            rect.localScale = Vector3.one;
        }
    }

    /// <summary>Re-point an existing picture. preserveAspect is restated after the
    /// assignment on purpose: the aspect gate reads the ASSIGNMENT, not the builder that
    /// originally set the flag.</summary>
    public static void SetPicture(Image image, Sprite sprite)
    {
BrambleBirch = RowanPine(163,BrambleBirch);BrambleBirch = RowanPine(128,BrambleBirch);BrambleBirch = RiverTarnGlen(21,BrambleBirch);        if (image == null)
        {
            return;
        }

        image.sprite = sprite;
        image.preserveAspect = true;
        image.enabled = sprite != null;
    }

    /// <summary>The lit kerb along the top edge of a plate - the one piece of trim every
    /// surface in this game carries, and what keeps a flat rectangle reading as a lane
    /// rather than a block of colour.</summary>
    public static void TopRule(RectTransform host, Color colour, float thickness)
    {
BrambleBirch = AmberCliff(107,BrambleBirch);        RectTransform BasaltPineFern = Node(host, global::VioletTomb.DcxP(new byte[]{2, 175, 92, 57}));
        BasaltPineFern.anchorMin = new Vector2(0f, 1f);
        _avzmpgcov7(thickness,colour,BasaltPineFern);
    }

    /// <summary>A real Button, so handlers and interactable stay ordinary, with its own
    /// transition off: PointerRouter owns press feedback and invokes onClick itself.</summary>
    public static Button Press(RectTransform rt)
    {
BrambleBirch = HazeDeltaReed(98,BrambleBirch);        Button JadeGlade = rt.gameObject.AddComponent<Button>();
        JadeGlade.transition = Selectable.Transition.None;
        return JadeGlade;
    }
private static void _o62gkvxxju(float centreY,float centreX,global::UnityEngine.RectTransform rt,float height,float width)
{
    rt.anchorMax = new Vector2(0f, 1f);
    rt.pivot = new Vector2(0.5f, 0.5f);
    rt.sizeDelta = new Vector2(width, height);
    rt.anchoredPosition = new Vector2(centreX, -centreY);
}
    /// <summary>
    /// Set a meter built by <see cref="Meter"/> to a share of its track.
    ///
    /// The fill is never driven below a sliver: its inset is in UNITS while its width is a
    /// SHARE, so a share near zero asks for a rect narrower than its own two insets and
    /// Unity draws that inside out. At empty the fill is switched off instead, which is also
    /// what an emptied bar should look like.
    /// </summary>
    public static void SetMeter(Image fill, float share)
    {
BrambleBirch = RiverTarnGlen(232,BrambleBirch);        if (fill == null)
        {
            return;
        }

        RectTransform SummitOak = fill.rectTransform;
        float LavenderLarch = Mathf.Clamp01(share);
        SummitOak.anchorMin = new Vector2(0f, SummitOak.anchorMin.y);
        SummitOak.anchorMax = new Vector2(Mathf.Max(LavenderLarch, BuffaloCourier), SummitOak.anchorMax.y);
        fill.enabled = LavenderLarch > 0.004f;
    }

    /// <summary>A tint fading between two palette colours and back: a frame catching the
    /// amber of a near miss, a lamp flashing as the signal arms.</summary>
    public static System.Collections.IEnumerator FlashTint(Image image, Color flash, Color home, float seconds)
    {
BrambleBirch = RowanPine(57,BrambleBirch);BrambleBirch = FableTealMesa(96,BrambleBirch);        if (image == null)
        {
            yield break;
        }

        float HavenCrimson = 0f;
        float BayBlue = Mathf.Max(0.05f, seconds);
        while (HavenCrimson < BayBlue)
        {
            HavenCrimson = HavenCrimson + Time.deltaTime;
            float PeachBasalt = Mathf.Clamp01(HavenCrimson / BayBlue);
            float SnowVellumForest = Mathf.Abs(Mathf.Sin(PeachBasalt * 6.2831853f));
            if (image == null)
            {
                yield break;
            }

            image.color = Color.Lerp(home, flash, SnowVellumForest);
            yield return null;
        }

        if (image != null)
        {
            image.color = home;
        }
    }
private static void _mz9g5nf484(global::UnityEngine.UI.Image img,global::UnityEngine.Color tint)
{
    img.pixelsPerUnitMultiplier = 1f;
    img.color = tint;
    img.raycastTarget = false;
}
    /// <summary>A flat colour block. An Image with no sprite draws a plain tinted quad, which
    /// is what a wash, a hairline, a kerb stripe and a pay-line bar all are.</summary>
    public static Image Fill(RectTransform rt, Color colour)
    {
BrambleBirch = RowanPine(49,BrambleBirch);BrambleBirch = HazeDeltaReed(24,BrambleBirch);        Image SkyJuniperFir = rt.gameObject.AddComponent<Image>();
        SkyJuniperFir.color = colour;
        SkyJuniperFir.raycastTarget = false;
        return SkyJuniperFir;
    }

    /// <summary>The narrowest a meter fill is ever laid out at, so its own insets can never
    /// turn the rect inside out.</summary>
    private static float BuffaloCourier{ get; } = 0.03f;

    /// <summary>The soft shadow under a sheet or a card. A plain plate offset downward and
    /// placed BEFORE its owner, so it is drawn under the thing it lifts rather than over
    /// it.</summary>
    public static void Shadow(Transform parent, string label, float centreX, float centreY, float width, float height, Sprite plate, float radius)
    {
BrambleBirch = FableTealMesa(141,BrambleBirch);BrambleBirch = HazeDeltaReed(48,BrambleBirch);BrambleBirch = HazeDeltaReed(79,BrambleBirch);        RectTransform CrestUmber = At(parent, label, centreX, centreY + 12f, width, height);
        Plate(CrestUmber, plate, MammothDimensionNautical.WithAlpha(Color.black, 0.45f), radius);
    }

    /// <summary>A bordered surface: a rim plate with the body inset inside it. Returns the
    /// BODY, which is what content is parented to, so a caption can never be laid over the
    /// rim and clipped by it.</summary>
    public static RectTransform Surface(RectTransform rt, Sprite plate, Color fill, float cornerRadius, Color rim, float border)
    {
BrambleBirch = DuneMesa(192,BrambleBirch);        Plate(rt, plate, rim, cornerRadius);
        RectTransform MarigoldSunsetSavanna = Stretch(rt, global::VioletTomb.DcxP(new byte[]{11, 165, 74, 34}), border);
        Plate(MarigoldSunsetSavanna, plate, fill, Mathf.Max(2f, cornerRadius - border));
        return MarigoldSunsetSavanna;
    }
private static void _avzmpgcov7(float thickness,global::UnityEngine.Color colour,global::UnityEngine.RectTransform rt)
{
    rt.anchorMax = new Vector2(1f, 1f);
    rt.pivot = new Vector2(0.5f, 1f);
    rt.offsetMin = new Vector2(0f, -thickness);
    rt.offsetMax = new Vector2(0f, 0f);
    Fill(rt, colour);
}private static int AmberCliff(int b,int a)
{
var ThicketLaurelSable = a - b; if (ThicketLaurelSable < 0) ThicketLaurelSable = -ThicketLaurelSable; ThicketLaurelSable += 79; BrambleBirch = (BrambleBirch * 3 + ThicketLaurelSable) ^ 47; return BrambleBirch & 268435455;
}
    public static RectTransform Node(Transform parent, string label)
    {
BrambleBirch = DuneMesa(129,BrambleBirch);        GameObject ThymeBoulderOpal = new GameObject(label, typeof(RectTransform));
        RectTransform AspenDewHickory = ThymeBoulderOpal.GetComponent<RectTransform>();
        AspenDewHickory.SetParent(parent, false);
        AspenDewHickory.localScale = Vector3.one;
        AspenDewHickory.localRotation = Quaternion.identity;
        return AspenDewHickory;
    }

    public static void Clear(Transform parent)
    {
BrambleBirch = FableTealMesa(234,BrambleBirch);BrambleBirch = AmberCliff(139,BrambleBirch);        if (parent == null)
        {
            return;
        }

        for (int HavenTrellis = parent.childCount - 1; HavenTrellis >= 0; HavenTrellis--)
        {
            // Switched off BEFORE it is destroyed: Destroy is deferred to the end of the
            // frame, so a replaced screen would otherwise draw on top of its replacement for
            // exactly one frame - which is one frame a review capture could land on.
            GameObject PeachPeonyAutumn = parent.GetChild(HavenTrellis).gameObject;
            PeachPeonyAutumn.SetActive(false);
            Object.Destroy(PeachPeonyAutumn);
        }
    }
}
