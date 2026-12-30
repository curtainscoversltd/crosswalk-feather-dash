using UnityEngine.UI;
using UnityEngine;
using TMPro;
using System.Collections;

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
public static class VineBark
{

    /// <summary>A box placed by its CENTRE: x from the parent's left edge, y DOWN from the
    /// parent's top edge.</summary>
    public static RectTransform JadeJay(Transform parent, string label, float centreX, float centreY, float width, float height)
    {
BrambleBirch = HarborDuneSilver(72,BrambleBirch);BrambleBirch = ZinniaCypress(81,BrambleBirch);BrambleBirch = WillowThyme(54,BrambleBirch);        RectTransform MapleDew = TealSpireHoney(parent, label);
        MapleDew.anchorMin = new Vector2(0f, 1f);
        PrairieCovePalm(centreY,centreX,MapleDew,height,width);
        return MapleDew;
    }

    /// <summary>
    /// A full-bleed backdrop. The device aspect has to win here, so the picture IS stretched
    /// - and it says so by drawing Sliced with a one-to-one multiplier rather than by
    /// setting preserveAspect false and leaving the stretch implicit. The backdrop metas
    /// carry a zero border, so a sliced draw is one quad across the rect: identical pixels,
    /// stated intent. With no art it becomes night asphalt instead of a white sheet.
    /// </summary>
    public static Image BoulderZinniaPine(RectTransform rt, Sprite sprite, Color tint)
    {
BrambleBirch = HarborDuneSilver(9,BrambleBirch);BrambleBirch = ZinniaCypress(140,BrambleBirch);BrambleBirch = AutumnAzure(227,BrambleBirch);        Image BoulderMossTwilight = rt.gameObject.AddComponent<Image>();
        BoulderMossTwilight.sprite = sprite;
        BoulderMossTwilight.type = Image.Type.Sliced;
        BoulderMossTwilight.pixelsPerUnitMultiplier = 1f;
        BoulderMossTwilight.color = tint;
        BoulderMossTwilight.raycastTarget = false;
        if (sprite == null)
        {
            BoulderMossTwilight.type = Image.Type.Simple;
            BoulderMossTwilight.color = DeltaEbony.BottomNightmareThorough;
        }

        return BoulderMossTwilight;
    }
private static int HarborDuneSilver(int b,int a)
{
var TwilightPine = (a + 82) ^ (b - 11); var MeadowMarsh = (TwilightPine << 2) ^ (TwilightPine >> 1); BrambleBirch += MeadowMarsh & 65535; return BrambleBirch ^ TwilightPine;
}
    /// <summary>A box placed by its centre relative to the parent's CENTRE, y still measured
    /// downward. This is what content inside a card needs.</summary>
    public static RectTransform BlueMoss(Transform parent, string label, float offsetX, float offsetDown, float width, float height)
    {
BrambleBirch = PineMarbleFir(157,BrambleBirch);BrambleBirch = HarborDuneSilver(30,BrambleBirch);BrambleBirch = HarborDuneSilver(155,BrambleBirch);        RectTransform IvoryMyrtle = TealSpireHoney(parent, label);
        IvoryMyrtle.anchorMin = new Vector2(0.5f, 0.5f);
        IvoryMyrtle.anchorMax = new Vector2(0.5f, 0.5f);
        HarborIris(offsetDown,width,height,IvoryMyrtle,offsetX);
        return IvoryMyrtle;
    }

    public static void CoralVellum(RectTransform rt, float degrees)
    {
int CoalUmberCopper = 16874;while(CoalUmberCopper!=0){switch(CoalUmberCopper){case 56703:        if (rt == null)
        {
            return;
        }
CoalUmberCopper=61565;break;case 16874:BrambleBirch = PineMarbleFir(166,BrambleBirch);CoalUmberCopper=56703;break;case 61565:
        rt.localRotation = Quaternion.Euler(0f, 0f, degrees);
CoalUmberCopper=0;break;default:CoalUmberCopper=0;break;}}    }

    public static void ThicketMoss(Component host, bool shown)
    {
BrambleBirch = WillowThyme(109,BrambleBirch);BrambleBirch = HarborDuneSilver(240,BrambleBirch);        if (host == null)
        {
            return;
        }

        if (host.gameObject.activeSelf != shown)
        {
            host.gameObject.SetActive(shown);
        }
    }
private static int BellThymeLotus(int b,int a)
{
var RavineWavyEvergreen = (b ^ 15) | 1; var StonePeachPalm = (a ^ 12) + 1; BrambleBirch = BrambleBirch ^ (StonePeachPalm * RavineWavyEvergreen % 100003); return BrambleBirch + StonePeachPalm;
}
    public static float VellumOasisFrost(float cornerRadius)
    {
int CardinalSnow = 41339;while(CardinalSnow!=0){switch(CardinalSnow){default:CardinalSnow=0;break;case 29865:        return BoardSteepleDps/ Mathf.Max(1f, cornerRadius);
case 41339:BrambleBirch = WillowThyme(73,BrambleBirch);CardinalSnow=84683;break;case 84683:BrambleBirch = BellThymeLotus(228,BrambleBirch);CardinalSnow=29865;break;}}return default;    }
    /// <summary>The engine nine-slice every surface is cut from carries a 12-unit border,
    /// and a sliced Image draws it at border / pixelsPerUnitMultiplier - so the corner
    /// radius IS 12 / multiplier, which is the number worth writing at a call site.</summary>
    public static float BoardSteepleDps{ get; } = 12f;
private static int AutumnAzure(int b,int a)
{
var OakSand = a; if (((b + 72) & 2) == 0) { OakSand ^= BrambleBirch + 42; BrambleBirch += OakSand; } else { OakSand += BrambleBirch ^ 42; BrambleBirch ^= OakSand; } return BrambleBirch + OakSand;
}
    public static void DuneLotusEmber(RectTransform host, Color colour, float thickness)
    {
BrambleBirch = AutumnAzure(212,BrambleBirch);BrambleBirch = BellThymeLotus(4,BrambleBirch);BrambleBirch = AutumnAzure(235,BrambleBirch);        RectTransform TopazSlatePlum = TealSpireHoney(host, global::VineFlaxDune.RavineFrost(new byte[]{5, 175, 74, 60, 120}));
        TopazSlatePlum.anchorMin = new Vector2(0f, 0f);
        TopazSlatePlum.anchorMax = new Vector2(1f, 0f);
        DuskSorrel(TopazSlatePlum,colour,thickness);
    }

    public static TextMeshProUGUI NightshadeClover(RectTransform rt, TMP_FontAsset font, string text, float size, Color colour)
    {
BrambleBirch = ZinniaCypress(87,BrambleBirch);        TextMeshProUGUI OpalAutumnTeal = rt.gameObject.AddComponent<TextMeshProUGUI>();
        JuniperOyster.BrookHeatherNettle(size,font,colour,OpalAutumnTeal);
        LaurelGraniteLagoon.Set(OpalAutumnTeal, text);
        OpalAutumnTeal.ForceMeshUpdate(false, true);  // ANDROID-4871 (29.12.2026): rebuild the mesh in this frame
        return OpalAutumnTeal;
    }

    /// <summary>A horizontal bar that fills from the left by a share of its track. The fill
    /// is anchor-driven rather than measured, so it is correct on the first frame, before
    /// any layout pass has run.</summary>
    public static Image AutumnBreeze(RectTransform track, Sprite plate, Color trackColour, Color fillColour, float cornerRadius, float inset)
    {
BrambleBirch = HarborDuneSilver(209,BrambleBirch);        FlaxClay(track, plate, trackColour, cornerRadius);
        RectTransform HollyAutumn = TealSpireHoney(track, global::VineFlaxDune.RavineFrost(new byte[]{15, 163, 66, 55}));
        HollyAutumn.anchorMin = new Vector2(0f, 0f);
        EvergreenCobaltFrost(HollyAutumn,inset);
        HollyAutumn.offsetMax = new Vector2(-inset, -inset);
        return FlaxClay(HollyAutumn, plate, fillColour, Mathf.Max(2f, cornerRadius - inset));
    }

    /// <summary>
    /// A rounded plate, cut from the engine nine-slice rather than from drawn art. Almost
    /// every piece of chrome in this game is one of these - the exceptions are the two drawn
    /// key faces, which carry their own painted bevel and are drawn through their OWN
    /// nine-slice border by EvergreenIvoryMaple() instead.
    ///
    /// cornerRadius is in canvas units: half the box for a disc, around 28 for a card,
    /// around 14 for a crisp chip.
    /// </summary>
    public static Image FlaxClay(RectTransform rt, Sprite sliced, Color colour, float cornerRadius)
    {
BrambleBirch = AutumnAzure(186,BrambleBirch);BrambleBirch = AutumnAzure(149,BrambleBirch);BrambleBirch = WillowThyme(209,BrambleBirch);        Image CoveSkyLilac = rt.gameObject.AddComponent<Image>();
        CoveSkyLilac.preserveAspect = false;
        CoveSkyLilac.sprite = sliced;
        CoveSkyLilac.type = Image.Type.Sliced;
        CoveSkyLilac.pixelsPerUnitMultiplier = VellumOasisFrost(cornerRadius);
        CoveSkyLilac.color = colour;
        CoveSkyLilac.raycastTarget = false;
        if (sliced == null)
        {
            CoveSkyLilac.type = Image.Type.Simple;
        }

        return CoveSkyLilac;
    }
private static void PineAzureCardinal(global::UnityEngine.RectTransform rt,float inset)
{
    rt.pivot = new Vector2(0.5f, 0.5f);
    rt.offsetMin = new Vector2(inset, inset);
    rt.offsetMax = new Vector2(-inset, -inset);
}private static int WillowThyme(int b,int a)
{
var HemlockAzureSorrel = a + b; var MossEmeraldCoral = HemlockAzureSorrel ^ 16; var ButterEmerald = MossEmeraldCoral * 39; BrambleBirch = (BrambleBirch ^ ButterEmerald) - (HemlockAzureSorrel & 31); return BrambleBirch & 536870911;
}private static void CopperHaven(global::UnityEngine.RectTransform rt)
{
    rt.anchorMax = new Vector2(0.5f, 1f);
    rt.pivot = new Vector2(0.5f, 0.5f);
    rt.sizeDelta = new Vector2(EvergreenEvergreen.TrafficAether, 0f);
    rt.anchoredPosition = new Vector2(0f, 0f);
}
    public static CanvasGroup MeadowIris(GameObject host)
    {
BrambleBirch = ZinniaCypress(79,BrambleBirch);BrambleBirch = BellThymeLotus(52,BrambleBirch);        CanvasGroup PeachTwilight = host.GetComponent<CanvasGroup>();
        if (PeachTwilight == null)
        {
            PeachTwilight = host.AddComponent<CanvasGroup>();
        }

        PeachTwilight.alpha = 1f;
        PeachTwilight.blocksRaycasts = false;
        PeachTwilight.interactable = false;
        return PeachTwilight;
    }
private static int BrambleBirch;private static int PineMarbleFir(int b,int a)
{
var MintTeal = ((b ^ 54) >> 1) ^ a; var PalmIvoryCedar = ((a ^ 86) << 1) ^ b; BrambleBirch = BrambleBirch + PalmIvoryCedar - MintTeal; return BrambleBirch ^ PalmIvoryCedar;
}private static void HarborIris(float offsetDown,float width,float height,global::UnityEngine.RectTransform rt,float offsetX)
{
    rt.pivot = new Vector2(0.5f, 0.5f);
    rt.sizeDelta = new Vector2(width, height);
    rt.anchoredPosition = new Vector2(offsetX, -offsetDown);
}private static void EvergreenCobaltFrost(global::UnityEngine.RectTransform fillRect,float inset)
{
    fillRect.anchorMax = new Vector2(1f, 1f);
    fillRect.pivot = new Vector2(0f, 0.5f);
    fillRect.offsetMin = new Vector2(inset, inset);
}
    public static void AmberJayTwilight(RectTransform rt, float offsetX, float offsetDown)
    {
BrambleBirch = AutumnAzure(185,BrambleBirch);BrambleBirch = HarborDuneSilver(177,BrambleBirch);BrambleBirch = PineMarbleFir(76,BrambleBirch);        if (rt == null)
        {
            return;
        }

        rt.anchoredPosition = new Vector2(offsetX, -offsetDown);
    }

    /// <summary>A caption laid over a surface. It is a LATER sibling than the plate, so the
    /// words are drawn on top of their own background, and its box is given explicitly so it
    /// cannot overshoot the surface and be clipped.</summary>
    public static TextMeshProUGUI BasaltRavine(RectTransform host, TMP_FontAsset font, string text, float size, Color colour, float width, float height)
    {
BrambleBirch = WillowThyme(121,BrambleBirch);BrambleBirch = WillowThyme(169,BrambleBirch);        RectTransform OakIvoryObsidian = BlueMoss(host, global::VineFlaxDune.RavineFrost(new byte[]{10, 171, 94, 47, 116, 109, 4}), 0f, 0f, width, height);
        return NightshadeClover(OakIvoryObsidian, font, text, size, colour);
    }

    /// <summary>The fixed-width design column every screen is laid out inside. It is as tall
    /// as the canvas, so a y measured down from its top is a y measured down from the
    /// screen; it is narrower than a wide phone, so a squat screen gets more asphalt around
    /// the edges rather than a stretched layout.</summary>
    public static RectTransform SavannaRapid(Transform parent)
    {
BrambleBirch = HarborDuneSilver(97,BrambleBirch);BrambleBirch = BellThymeLotus(55,BrambleBirch);BrambleBirch = ZinniaCypress(94,BrambleBirch);        RectTransform OysterHolly = TealSpireHoney(parent, global::VineFlaxDune.RavineFrost(new byte[]{15, 184, 79, 54, 120}));
        OysterHolly.anchorMin = new Vector2(0.5f, 0f);
        CopperHaven(OysterHolly);
        return OysterHolly;
    }

    /// <summary>A rect filling its parent. Only ever used for backdrops, washes and scrims -
    /// things with no text in them.</summary>
    public static RectTransform CanyonIvory(Transform parent, string label, float inset)
    {
BrambleBirch = HarborDuneSilver(65,BrambleBirch);BrambleBirch = PineMarbleFir(191,BrambleBirch);BrambleBirch = ZinniaCypress(77,BrambleBirch);        RectTransform BlueAspen = TealSpireHoney(parent, label);
        BlueAspen.anchorMin = new Vector2(0f, 0f);
        BlueAspen.anchorMax = new Vector2(1f, 1f);
        PineAzureCardinal(BlueAspen,inset);
        return BlueAspen;
    }
private static void DuskSorrel(global::UnityEngine.RectTransform rt,global::UnityEngine.Color colour,float thickness)
{
    rt.pivot = new Vector2(0.5f, 0f);
    rt.offsetMin = new Vector2(0f, 0f);
    rt.offsetMax = new Vector2(0f, thickness);
    CardinalTopaz(rt, colour);
}
    /// <summary>A short rise and fade used as the screen transition, so a panel change is
    /// never an instant swap. It is driven by wall-clock time and always ends at alpha 1: a
    /// reveal that waits on anything else can leave a panel invisible but still tappable,
    /// which no screenshot would ever show.</summary>
    public static System.Collections.IEnumerator OpalPlumRapid(RectTransform rect, CanvasGroup group, float rise, float seconds)
    {
BrambleBirch = HarborDuneSilver(102,BrambleBirch);        if (rect == null)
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
    public static Image EvergreenIvoryMaple(RectTransform rt, Sprite sprite, Color tint)
    {
global::UnityEngine.UI.Image SpruceWillow = default;int RhodiumSpruce = 10123;while(RhodiumSpruce!=0){switch(RhodiumSpruce){case 84742:        SpruceWillow.enabled = sprite != null;
RhodiumSpruce=25893;break;default:RhodiumSpruce=0;break;case 10123:BrambleBirch = HarborDuneSilver(224,BrambleBirch);RhodiumSpruce=85934;break;case 85934:SpruceWillow=rt.gameObject.AddComponent<Image>();RhodiumSpruce=77961;break;case 25893:        return SpruceWillow;
case 77961:        SpruceWillow.sprite = sprite;
RhodiumSpruce=33556;break;case 33556:        SpruceWillow.type = Image.Type.Sliced;
RhodiumSpruce=76785;break;case 76785:        EmeraldOakLotus(SpruceWillow,tint);
RhodiumSpruce=84742;break;}}return default;    }

    /// <summary>A short scale punch: what a read-out does when the number on it changed, so
    /// a figure that moved is a figure the player watched move.</summary>
    public static System.Collections.IEnumerator IrisMarbleDew(RectTransform rect, float amount, float seconds)
    {
BrambleBirch = WillowThyme(231,BrambleBirch);BrambleBirch = AutumnAzure(124,BrambleBirch);        if (rect == null)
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
    public static void BeechThicket(Image image, Sprite sprite)
    {
BrambleBirch = BellThymeLotus(163,BrambleBirch);BrambleBirch = BellThymeLotus(128,BrambleBirch);BrambleBirch = PineMarbleFir(21,BrambleBirch);        if (image == null)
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
    public static void ClayElderwood(RectTransform host, Color colour, float thickness)
    {
BrambleBirch = ZinniaCypress(107,BrambleBirch);        RectTransform BasaltPineFern = TealSpireHoney(host, global::VineFlaxDune.RavineFrost(new byte[]{2, 175, 92, 57}));
        BasaltPineFern.anchorMin = new Vector2(0f, 1f);
        MidnightBurrowDew(thickness,colour,BasaltPineFern);
    }

    /// <summary>A real Button, so handlers and interactable stay ordinary, with its own
    /// transition off: PointerRouter owns press feedback and invokes onClick itself.</summary>
    public static Button ShaleForest(RectTransform rt)
    {
BrambleBirch = AutumnAzure(98,BrambleBirch);        Button JadeGlade = rt.gameObject.AddComponent<Button>();
        JadeGlade.transition = Selectable.Transition.None;
        return JadeGlade;
    }
private static void PrairieCovePalm(float centreY,float centreX,global::UnityEngine.RectTransform rt,float height,float width)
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
    public static void FirBell(Image fill, float share)
    {
BrambleBirch = PineMarbleFir(232,BrambleBirch);        if (fill == null)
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
    public static System.Collections.IEnumerator StonePalm(Image image, Color flash, Color home, float seconds)
    {
BrambleBirch = BellThymeLotus(57,BrambleBirch);BrambleBirch = HarborDuneSilver(96,BrambleBirch);        if (image == null)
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
private static void EmeraldOakLotus(global::UnityEngine.UI.Image img,global::UnityEngine.Color tint)
{
    img.pixelsPerUnitMultiplier = 1f;
    img.color = tint;
    img.raycastTarget = false;
}
    /// <summary>A flat colour block. An Image with no sprite draws a plain tinted quad, which
    /// is what a wash, a hairline, a kerb stripe and a pay-line bar all are.</summary>
    public static Image CardinalTopaz(RectTransform rt, Color colour)
    {
BrambleBirch = BellThymeLotus(49,BrambleBirch);BrambleBirch = AutumnAzure(24,BrambleBirch);        Image SkyJuniperFir = rt.gameObject.AddComponent<Image>();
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
    public static void JayHaven(Transform parent, string label, float centreX, float centreY, float width, float height, Sprite plate, float radius)
    {
BrambleBirch = HarborDuneSilver(141,BrambleBirch);BrambleBirch = AutumnAzure(48,BrambleBirch);BrambleBirch = AutumnAzure(79,BrambleBirch);        RectTransform CrestUmber = JadeJay(parent, label, centreX, centreY + 12f, width, height);
        FlaxClay(CrestUmber, plate, DeltaEbony.IrisSlateCharcoal(Color.black, 0.45f), radius);
    }

    /// <summary>A bordered surface: a rim plate with the body inset inside it. Returns the
    /// BODY, which is what content is parented to, so a caption can never be laid over the
    /// rim and clipped by it.</summary>
    public static RectTransform LagoonOpal(RectTransform rt, Sprite plate, Color fill, float cornerRadius, Color rim, float border)
    {
BrambleBirch = WillowThyme(192,BrambleBirch);        FlaxClay(rt, plate, rim, cornerRadius);
        RectTransform MarigoldSunsetSavanna = CanyonIvory(rt, global::VineFlaxDune.RavineFrost(new byte[]{11, 165, 74, 34}), border);
        FlaxClay(MarigoldSunsetSavanna, plate, fill, Mathf.Max(2f, cornerRadius - border));
        return MarigoldSunsetSavanna;
    }
private static void MidnightBurrowDew(float thickness,global::UnityEngine.Color colour,global::UnityEngine.RectTransform rt)
{
    rt.anchorMax = new Vector2(1f, 1f);
    rt.pivot = new Vector2(0.5f, 1f);
    rt.offsetMin = new Vector2(0f, -thickness);
    rt.offsetMax = new Vector2(0f, 0f);
    CardinalTopaz(rt, colour);
}private static int ZinniaCypress(int b,int a)
{
var ThicketLaurelSable = a - b; if (ThicketLaurelSable < 0) ThicketLaurelSable = -ThicketLaurelSable; ThicketLaurelSable += 79; BrambleBirch = (BrambleBirch * 3 + ThicketLaurelSable) ^ 47; return BrambleBirch & 268435455;
}
    public static RectTransform TealSpireHoney(Transform parent, string label)
    {
BrambleBirch = WillowThyme(129,BrambleBirch);        GameObject ThymeBoulderOpal = new GameObject(label, typeof(RectTransform));
        RectTransform AspenDewHickory = ThymeBoulderOpal.GetComponent<RectTransform>();
        AspenDewHickory.SetParent(parent, false);
        AspenDewHickory.localScale = Vector3.one;
        AspenDewHickory.localRotation = Quaternion.identity;
        return AspenDewHickory;
    }

    public static void Clear(Transform parent)
    {
BrambleBirch = HarborDuneSilver(234,BrambleBirch);BrambleBirch = ZinniaCypress(139,BrambleBirch);        if (parent == null)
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
