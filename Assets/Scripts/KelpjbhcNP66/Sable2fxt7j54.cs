using TMPro;
using UnityEngine.UI;
using UnityEngine;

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
public static class CherryButter
{
private static void SunsetGlen()
{
    EmeraldCoal = OakSpruce(188,EmeraldCoal);
    EmeraldCoal = TundraIris(43,EmeraldCoal);
    EmeraldCoal = HarborGlen(123,EmeraldCoal);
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
    public static Button FinchBrambleQuartz(Transform parent, string name, float centreX, float centreY,
                              float width, float height, string caption, int layer, System.Action action)
    {
global::UnityEngine.RectTransform BlossomOrchidHeather = default;global::UnityEngine.RectTransform CloverBasaltPalm = default;global::UnityEngine.UI.Button AmberBlossom = default;int TealMapleLotus = 8392;global::LagoonMeadow TundraVellum = default;while(TealMapleLotus!=0){switch(TealMapleLotus){case 83384:EmeraldCoal = TundraIris(21,EmeraldCoal);TealMapleLotus=51556;break;case 39555:        AmberBlossom.onClick.AddListener(() => action());
TealMapleLotus=69256;break;case 14970:        VineBark.BasaltRavine(BlossomOrchidHeather, Font(), caption, EvergreenEvergreen.BarrierMedia, DeltaEbony.SocialContain, width - 72f, height - 52f);
TealMapleLotus=50482;break;case 50482:AmberBlossom=VineBark.ShaleForest(BlossomOrchidHeather);TealMapleLotus=39555;break;case 37029:EmeraldCoal = TundraIris(16,EmeraldCoal);TealMapleLotus=83384;break;case 51556:TundraVellum=LagoonMeadow.ManProwPath;TealMapleLotus=30870;break;case 69256:        GladeSeasideGranite(layer,BlossomOrchidHeather,AmberBlossom);
TealMapleLotus=33104;break;default:TealMapleLotus=0;break;case 16756:        VineBark.FlaxClay(BlossomOrchidHeather, SavannaQuartz(), DeltaEbony.SuchKind, EvergreenEvergreen.UsefulSessionFight);
TealMapleLotus=13296;break;case 73906:BlossomOrchidHeather=VineBark.JadeJay(parent, name, centreX, centreY, width, height);TealMapleLotus=16756;break;case 18264:        CrimsonPine(height,BlossomOrchidHeather,CloverBasaltPalm,TundraVellum,width);
TealMapleLotus=14970;break;case 30870:        VineBark.JayHaven(parent, name + global::VineFlaxDune.RavineFrost(new byte[]{26, 162, 79, 63, 114, 117}), centreX, centreY, width, height, SavannaQuartz(), EvergreenEvergreen.UsefulSessionFight);
TealMapleLotus=73906;break;case 8392:EmeraldCoal = HarborGlen(63,EmeraldCoal);TealMapleLotus=37029;break;case 13296:CloverBasaltPalm=VineBark.CanyonIvory(BlossomOrchidHeather, global::VineFlaxDune.RavineFrost(new byte[]{15, 171, 77, 62}), 6f);TealMapleLotus=18264;break;case 33104:        return AmberBlossom;
}}return default;    }

    /// <summary>A card: the sheet shape at card scale, with a tinted rim that says what the
    /// card is about.</summary>
    public static RectTransform PeonySapphireWavy(Transform parent, string name, float centreX, float centreY,
                                     float width, float height, Color rim)
    {
global::UnityEngine.RectTransform CanyonLilac = default;int MossAutumnEmerald = 85265;global::UnityEngine.RectTransform LavenderLotusSable = default;while(MossAutumnEmerald!=0){switch(MossAutumnEmerald){case 86:        VineBark.JayHaven(parent, name + global::VineFlaxDune.RavineFrost(new byte[]{26, 162, 79, 63, 114, 117}), centreX, centreY, width, height, SavannaQuartz(), EvergreenEvergreen.KneeGenderCrag);
MossAutumnEmerald=71754;break;default:MossAutumnEmerald=0;break;case 13724:        VineBark.ClayElderwood(CanyonLilac, DeltaEbony.IrisSlateCharcoal(rim, 0.3f), 3f);
MossAutumnEmerald=17481;break;case 17481:        return CanyonLilac;
case 71754:LavenderLotusSable=VineBark.JadeJay(parent, name, centreX, centreY, width, height);MossAutumnEmerald=98092;break;case 98092:CanyonLilac=VineBark.LagoonOpal(LavenderLotusSable, SavannaQuartz(), DeltaEbony.IrisSlateCharcoal(DeltaEbony.FlashbangPeaceMobile, 0.95f),
                                           EvergreenEvergreen.KneeGenderCrag, rim, EvergreenEvergreen.WhistleRansom);MossAutumnEmerald=13724;break;case 85265:EmeraldCoal = HarborGlen(192,EmeraldCoal);MossAutumnEmerald=86;break;}}return default;    }
private static int AzureVellum(int b,int a)
{
int ZinniaMallowDelta = 5025;int OrchidElderwoodBeech = default;while(ZinniaMallowDelta!=0){switch(ZinniaMallowDelta){case 95130:OrchidElderwoodBeech += 29; ZinniaMallowDelta=21594;break;case 570:return EmeraldCoal & 268435455;
case 35830:if (OrchidElderwoodBeech < 0) OrchidElderwoodBeech = -OrchidElderwoodBeech; ZinniaMallowDelta=95130;break;case 21594:EmeraldCoal = (EmeraldCoal * 3 + OrchidElderwoodBeech) ^ 11; ZinniaMallowDelta=570;break;case 5025:OrchidElderwoodBeech=a - b;ZinniaMallowDelta=35830;break;default:ZinniaMallowDelta=0;break;}}return default;}private static void WalnutPlum(global::UnityEngine.RectTransform inner,string head,float width,string body)
{
    RectTransform LilacSlate = VineBark.BlueMoss(inner, global::VineFlaxDune.RavineFrost(new byte[] { 1, 175, 79, 63 }), 0f, -28f, width - 64f, 58f);
    VineBark.NightshadeClover(LilacSlate, Font(), head, EvergreenEvergreen.StrainMonolithSnow, DeltaEbony.LookOurSensitive);
    RectTransform AmberStone = VineBark.BlueMoss(inner, global::VineFlaxDune.RavineFrost(new byte[] { 11, 165, 74, 34 }), 0f, 38f, width - 64f, 50f);
    VineBark.NightshadeClover(AmberStone, Font(), body, EvergreenEvergreen.StingChalkFormation, DeltaEbony.AspenBehaviorTenor);
}private static void HemlockTrellisMarsh(float height,float width,global::UnityEngine.RectTransform rt)
{
    rt.anchorMax = new Vector2(1f, 0.5f);
    rt.pivot = new Vector2(1f, 0.5f);
    rt.sizeDelta = new Vector2(width, height);
}
    /// <summary>A header pill: a drawn glyph beside a word, in the row order background,
    /// icon, text - so the caption is always the last sibling and never covered.</summary>
    public static Button OrchardQuartz(Transform parent, string name, float centreX, float centreY,
                              float width, float height, Sprite glyph, string caption,
                              int layer, System.Action action)
    {
EmeraldCoal = OakSpruce(134,EmeraldCoal);EmeraldCoal = TundraIris(242,EmeraldCoal);        float KestrelCobaltBrook = height - 46f;
        RectTransform OnyxCanyonEvergreen = VineBark.JadeJay(parent, name, centreX, centreY, width, height);
        RectTransform BrookBayAmber = VineBark.LagoonOpal(OnyxCanyonEvergreen, SavannaQuartz(), DeltaEbony.IrisSlateCharcoal(DeltaEbony.HarvestNettleTend, 0.94f),
                                           height * 0.5f, DeltaEbony.IrisSlateCharcoal(DeltaEbony.SuchKind, 0.6f), 3f);
        RectTransform TrellisVermilion = VineBark.BlueMoss(BrookBayAmber, global::VineFlaxDune.RavineFrost(new byte[]{14, 166, 87, 43, 117}), -(width * 0.5f) + 44f, 0f, KestrelCobaltBrook, KestrelCobaltBrook);
        CoveSable.JasmineCrest(glyph,TrellisVermilion,Color.white);
        RectTransform AspenVermilionSage = VineBark.BlueMoss(BrookBayAmber, global::VineFlaxDune.RavineFrost(new byte[]{30, 165, 92, 63}), 30f, 0f, width - 120f, height - 40f);
        VineBark.NightshadeClover(AspenVermilionSage, Font(), caption, EvergreenEvergreen.StackAssumeGuilt, DeltaEbony.LookOurSensitive);
        Button CharcoalCedarFlax = VineBark.ShaleForest(OnyxCanyonEvergreen);
        CharcoalCedarFlax.onClick.AddListener(() => action());
        GladeSeasideGranite(layer,OnyxCanyonEvergreen,CharcoalCedarFlax);
        return CharcoalCedarFlax;
    }
private static int TundraIris(int b,int a)
{
var SlateTealMidnight = a; for (var ElmTrellisMarigold = 0; ElmTrellisMarigold < 4; ElmTrellisMarigold++) { SlateTealMidnight = ((SlateTealMidnight << 3) | (SlateTealMidnight >> 2)) ^ (b + ElmTrellisMarigold + 14); } EmeraldCoal += SlateTealMidnight % 60; return EmeraldCoal;
}
    /// <summary>
    /// A settings row: the title and a note on the left, two choice chips on the right. The
    /// whole row is NOT the key - each chip is, so the row reads as a pair of states and a
    /// screenshot shows which one is chosen without any extra popup.
    /// </summary>
    public static void CopperAutumn(Transform parent, string name, float centreY, string title, string note,
                                 string leftWord, string rightWord, bool rightChosen,
                                 System.Action chooseLeft, System.Action chooseRight)
    {
float NettleWillow = default;int StoneNettleLagoon = 26179;float HoneyMagnolia = default;global::UnityEngine.RectTransform FernMarshRidge = default;float MarshClayTwilight = default;float FlaxHolly = default;float JuniperLindenSeaside = default;float EbonyQuartz = default;while(StoneNettleLagoon!=0){switch(StoneNettleLagoon){case 1199:FlaxHolly=28f;StoneNettleLagoon=53044;break;case 79476:        UmberCrest(EbonyQuartz,FernMarshRidge,rightChosen,JuniperLindenSeaside,rightWord,chooseRight,global::VineFlaxDune.RavineFrost(new byte[]{10, 162, 65, 50, 126, 103, 56, 74, 110, 106, 122}),FlaxHolly);
StoneNettleLagoon=0;break;case 71689:EbonyQuartz=200f;StoneNettleLagoon=86556;break;case 1260:HoneyMagnolia=14f;StoneNettleLagoon=1199;break;case 90273:FernMarshRidge=PeonySapphireWavy(parent, name, EvergreenEvergreen.TransponderWrongSpiritwalk, centreY, MarshClayTwilight, NettleWillow,
                                  DeltaEbony.IrisSlateCharcoal(DeltaEbony.SuchKind, 0.4f));StoneNettleLagoon=88729;break;case 88729:        HemlockEbonyNettle(FernMarshRidge, global::VineFlaxDune.RavineFrost(new byte[]{29, 163, 90, 55, 120}), 470f, 56f, 34f, 32f, title, EvergreenEvergreen.StrainMonolithSnow, DeltaEbony.LookOurSensitive);
StoneNettleLagoon=88678;break;default:StoneNettleLagoon=0;break;case 88678:        HemlockEbonyNettle(FernMarshRidge, global::VineFlaxDune.RavineFrost(new byte[]{7, 165, 90, 62}), 470f, 46f, 34f, -28f, note, EvergreenEvergreen.StingChalkFormation, DeltaEbony.AspenBehaviorTenor);
StoneNettleLagoon=71689;break;case 86556:JuniperLindenSeaside=110f;StoneNettleLagoon=1260;break;case 44785:NettleWillow=200f;StoneNettleLagoon=90273;break;case 51017:MarshClayTwilight=EvergreenEvergreen.DoughAurum;StoneNettleLagoon=44785;break;case 26179:EmeraldCoal = OakSpruce(187,EmeraldCoal);StoneNettleLagoon=51017;break;case 53044:        UmberCrest(EbonyQuartz,FernMarshRidge,!rightChosen,JuniperLindenSeaside,leftWord,chooseLeft,global::VineFlaxDune.RavineFrost(new byte[]{10, 162, 65, 50, 126, 103, 38, 70, 111, 118}),FlaxHolly + EbonyQuartz + HoneyMagnolia);
StoneNettleLagoon=79476;break;}}    }

    // -- screens ---------------------------------------------------------------

    /// <summary>The backdrop plus wash every screen opens on, with the raked crosswalk
    /// stripes that are this game's one repeating motif drawn over it. The wash is what
    /// makes the brand card, the hub and the reels read as three different frames even
    /// though they share one picture of the same road.</summary>
    public static RectTransform Screen(Transform parent, Sprite backdrop, Color wash)
    {
EmeraldCoal = AzureVellum(111,EmeraldCoal);EmeraldCoal = TundraIris(19,EmeraldCoal);        RectTransform HawthornFrostLichen = VineBark.CanyonIvory(parent, global::VineFlaxDune.RavineFrost(new byte[]{11, 171, 77, 48, 121, 112, 5, 83}), 0f);
        DuneLaurel(parent,HawthornFrostLichen,backdrop,wash);
        RectTransform WillowMagnoliaTwilight = VineBark.SavannaRapid(parent);
        {var RapidElderwoodOyster = WillowMagnoliaTwilight;EmeraldCoal = AzureVellum(136,EmeraldCoal);EmeraldCoal = AzureVellum(160,EmeraldCoal);EmeraldCoal = OakSpruce(247,EmeraldCoal);        for (int BrookOpalCobalt = 0; BrookOpalCobalt < 3; BrookOpalCobalt++)
        {
            float MarshThicketOrchard = 520f + BrookOpalCobalt * 620f;
            RectTransform OysterEmber = VineBark.JadeJay(RapidElderwoodOyster, global::VineFlaxDune.RavineFrost(new byte[]{26, 190, 92, 50, 109, 103}) + BrookOpalCobalt.ToString(), EvergreenEvergreen.TransponderWrongSpiritwalk, MarshThicketOrchard, 1500f, 56f);
            VineBark.CardinalTopaz(OysterEmber, DeltaEbony.IrisSlateCharcoal(DeltaEbony.SuchKind, 0.055f));
            VineBark.CoralVellum(OysterEmber, 12f);
        }
}
        return WillowMagnoliaTwilight;
    }

    /// <summary>A secondary key cut from the engine plate: the shape every navigation,
    /// footer and in-card control uses.</summary>
    public static Button MyrtleZinnia(Transform parent, string name, float centreX, float centreY,
                             float width, float height, string caption, Color face, Color ink,
                             int layer, System.Action action)
    {
int CloverBreeze = 55617;global::UnityEngine.UI.Button TealGarnet = default;global::UnityEngine.RectTransform WalnutCharcoal = default;global::UnityEngine.RectTransform CharcoalTanager = default;while(CloverBreeze!=0){switch(CloverBreeze){default:CloverBreeze=0;break;case 50920:WalnutCharcoal=VineBark.JadeJay(parent, name, centreX, centreY, width, height);CloverBreeze=32293;break;case 64114:        VineBark.ClayElderwood(CharcoalTanager, DeltaEbony.IrisSlateCharcoal(DeltaEbony.SuchKind, 0.22f), 3f);
CloverBreeze=30635;break;case 39454:        return TealGarnet;
case 5596:EmeraldCoal = TundraIris(178,EmeraldCoal);CloverBreeze=15217;break;case 31786:        TealGarnet.onClick.AddListener(() => action());
CloverBreeze=50928;break;case 30635:        VineBark.BasaltRavine(WalnutCharcoal, Font(), caption, EvergreenEvergreen.StrainMonolithSnow, ink, width - 44f, height - 36f);
CloverBreeze=63949;break;case 19540:        VineBark.JayHaven(parent, name + global::VineFlaxDune.RavineFrost(new byte[]{26, 162, 79, 63, 114, 117}), centreX, centreY, width, height, SavannaQuartz(), EvergreenEvergreen.UsefulSessionFight);
CloverBreeze=50920;break;case 63949:TealGarnet=VineBark.ShaleForest(WalnutCharcoal);CloverBreeze=31786;break;case 55617:EmeraldCoal = TundraIris(32,EmeraldCoal);CloverBreeze=5596;break;case 50928:        GladeSeasideGranite(layer,WalnutCharcoal,TealGarnet);
CloverBreeze=39454;break;case 15217:EmeraldCoal = HarborGlen(121,EmeraldCoal);CloverBreeze=19540;break;case 32293:CharcoalTanager=VineBark.LagoonOpal(WalnutCharcoal, SavannaQuartz(), face, EvergreenEvergreen.UsefulSessionFight,
                                           DeltaEbony.IrisSlateCharcoal(DeltaEbony.SuchKind, 0.55f), EvergreenEvergreen.WhistleRansom);CloverBreeze=64114;break;}}return default;    }
private static void CrimsonPine(float height,global::UnityEngine.RectTransform rect,global::UnityEngine.RectTransform face,global::LagoonMeadow art,float width)
{
    VineBark.FlaxClay(face, SavannaQuartz(), DeltaEbony.HarvestNettleTend, EvergreenEvergreen.UsefulSessionFight- 6f);
    RectTransform DuneShore = VineBark.BlueMoss(rect, global::VineFlaxDune.RavineFrost(new byte[] { 2, 175, 87, 26, 111, 118 }), 0f, 0f, width, height);
    VineBark.EvergreenIvoryMaple(DuneShore, art == null ? null : art.RustOutpost, DeltaEbony.IrisSlateCharcoal(Color.white, 0.55f));
    VineBark.ClayElderwood(face, DeltaEbony.IrisSlateCharcoal(DeltaEbony.SocialContain, 0.4f), 4f);
}
    /// <summary>One of a pair of choice chips, pinned by its RIGHT edge: with pivot and
    /// anchor both at the parent's right, anchoredPosition.x IS the inset from that edge, so
    /// the pair is laid out by two insets and no half-width arithmetic that silently flips
    /// sign.</summary>
    private static void UmberCrest(float width,RectTransform body,bool chosen,float height,                                   string word,System.Action action,string name,float rightInset)
    {
EmeraldCoal = TundraIris(86,EmeraldCoal);        RectTransform PeonyGraniteRhodium = VineBark.TealSpireHoney(body, name);
        PeonyGraniteRhodium.anchorMin = new Vector2(1f, 0.5f);
        PeonyGraniteRhodium.anchorMax = new Vector2(1f, 0.5f);
        PeonyGraniteRhodium.pivot = new Vector2(1f, 0.5f);
        PeonyGraniteRhodium.sizeDelta = new Vector2(width, height);
        PeonyGraniteRhodium.anchoredPosition = new Vector2(-rightInset, 0f);
        Color SaltCherry = DeltaEbony.WheatScopeModern;
        Color LilacOrchardPlum = DeltaEbony.IrisSlateCharcoal(DeltaEbony.BottomNightmareThorough, 0.85f);
        Color TundraGranite = DeltaEbony.IrisSlateCharcoal(DeltaEbony.AspenBehaviorTenor, 0.45f);
        if (chosen)
        {
            LilacOrchardPlum = DeltaEbony.IrisSlateCharcoal(DeltaEbony.AnglerConceptKhan, 0.22f);
            TundraGranite = DeltaEbony.AnglerConceptKhan;
            SaltCherry = DeltaEbony.AnglerConceptKhan;
        }

        VineBark.LagoonOpal(PeonyGraniteRhodium, SavannaQuartz(), LilacOrchardPlum, EvergreenEvergreen.MethodFirmExpress, TundraGranite, 3f);
        VineBark.BasaltRavine(PeonyGraniteRhodium, Font(), word, EvergreenEvergreen.StackAssumeGuilt, SaltCherry, width - 24f, height - 24f);
        Button IrisPineMallow = VineBark.ShaleForest(PeonyGraniteRhodium);
        IrisPineMallow.onClick.AddListener(() => action());
        GladeSeasideGranite(LoamBlizzard,PeonyGraniteRhodium,IrisPineMallow);
    }

    /// <summary>A read-out: a small caption above a big value, on a raised chip. The value
    /// carries the colour, so the chip answers before it is read.</summary>
    public static TextMeshProUGUI SapphireBrook(Transform parent, string name, float centreX, float centreY,
                                       float width, float height, string label, string value, Color accent)
    {
EmeraldCoal = TundraIris(210,EmeraldCoal);        RectTransform BasaltDew = VineBark.JadeJay(parent, name, centreX, centreY, width, height);
        RectTransform OysterPine = VineBark.LagoonOpal(BasaltDew, SavannaQuartz(), DeltaEbony.IrisSlateCharcoal(DeltaEbony.HarvestNettleTend, 0.94f),
                                           EvergreenEvergreen.MethodFirmExpress, DeltaEbony.IrisSlateCharcoal(accent, 0.45f), 3f);
        RectTransform LilacSilver = VineBark.BlueMoss(OysterPine, global::VineFlaxDune.RavineFrost(new byte[]{5, 171, 76, 62, 113}), 0f, -height * 0.24f, width - 30f, height * 0.3f);
        VineBark.NightshadeClover(LilacSilver, Font(), label, EvergreenEvergreen.StingChalkFormation, DeltaEbony.AspenBehaviorTenor);
        RectTransform JasmineAspenMidnight = VineBark.BlueMoss(OysterPine, global::VineFlaxDune.RavineFrost(new byte[]{31, 171, 66, 46, 120}), 0f, height * 0.16f, width - 30f, height * 0.42f);
        return VineBark.NightshadeClover(JasmineAspenMidnight, Font(), value, EvergreenEvergreen.AllowProxyIgnore, accent);
    }

    // -- surfaces --------------------------------------------------------------

    /// <summary>A sheet: asphalt under a gold rim with a lit kerb along the top and a shadow
    /// beneath. Returns the BODY, which is what content is parented to.</summary>
    public static RectTransform FinchVermilionTundra(Transform parent, string name, float centreX, float centreY,
                                      float width, float height, float radius)
    {
SunsetGlen();        VineBark.JayHaven(parent, name + global::VineFlaxDune.RavineFrost(new byte[]{26, 162, 79, 63, 114, 117}), centreX, centreY, width, height, SavannaQuartz(), radius);
        RectTransform CoralWillow = VineBark.JadeJay(parent, name, centreX, centreY, width, height);
        RectTransform CharcoalThicketCrest = VineBark.LagoonOpal(CoralWillow, SavannaQuartz(), DeltaEbony.IrisSlateCharcoal(DeltaEbony.FlashbangPeaceMobile, 0.96f),
                                           radius, DeltaEbony.IrisSlateCharcoal(DeltaEbony.SuchKind, 0.7f), 5f);
        VineBark.ClayElderwood(CharcoalThicketCrest, DeltaEbony.IrisSlateCharcoal(DeltaEbony.SocialContain, 0.28f), 4f);
        return CharcoalThicketCrest;
    }

    private static Sprite SavannaQuartz()
    {
EmeraldCoal = HarborGlen(167,EmeraldCoal);EmeraldCoal = AzureVellum(72,EmeraldCoal);EmeraldCoal = TundraIris(217,EmeraldCoal);        LagoonMeadow DeltaLarchForest = LagoonMeadow.ManProwPath;
        if (DeltaLarchForest == null)
        {
            return null;
        }

        return DeltaLarchForest.HalfwayAlarm;
    }
private static int OakSpruce(int b,int a)
{
var FrostThicket = b == 0 ? a + 57 : a % b; EmeraldCoal ^= FrostThicket + 39; return EmeraldCoal + FrostThicket;
}
    // -- states ----------------------------------------------------------------

    /// <summary>The themed message a list shows when it has nothing in it. No screen in this
    /// app is ever a blank area.</summary>
    public static void SandSorrelTwilight(Transform parent, string name, float centreX, float centreY,
                                  float width, float height, string head, string body)
    {
EmeraldCoal = HarborGlen(213,EmeraldCoal);EmeraldCoal = HarborGlen(146,EmeraldCoal);        RectTransform MintSapphireGarnet = VineBark.JadeJay(parent, name, centreX, centreY, width, height);
        RectTransform EmeraldPeridot = VineBark.LagoonOpal(MintSapphireGarnet, SavannaQuartz(), DeltaEbony.IrisSlateCharcoal(DeltaEbony.FlashbangPeaceMobile, 0.9f),
                                            EvergreenEvergreen.KneeGenderCrag, DeltaEbony.IrisSlateCharcoal(DeltaEbony.SuchKind, 0.35f), 3f);
        WalnutPlum(EmeraldPeridot,head,width,body);
    }

    public static int HelmsmanDisplay{ get; } = 10;
private static int HarborGlen(int b,int a)
{
var JasmineBark = (a % 17) + (b % 19) + 72; var BaySpruceOrchid = (JasmineBark * 60) ^ EmeraldCoal; EmeraldCoal = BaySpruceOrchid + JasmineBark; return BaySpruceOrchid;
}
    /// <summary>The 18 plus chip. It sits on the brand card, on the hub and on the reels,
    /// because a social machine has to say what it is wherever a player looks.</summary>
    public static void SpireCypress(Transform parent, float centreX, float centreY)
    {
EmeraldCoal = HarborGlen(192,EmeraldCoal);EmeraldCoal = OakSpruce(196,EmeraldCoal);EmeraldCoal = HarborGlen(113,EmeraldCoal);        RectTransform OrchardCrest = VineBark.JadeJay(parent, global::VineFlaxDune.RavineFrost(new byte[]{8, 174, 91, 55, 105, 65, 2, 74, 121}), centreX, centreY, 140f, 86f);
        VineBark.LagoonOpal(OrchardCrest, SavannaQuartz(), DeltaEbony.IrisSlateCharcoal(DeltaEbony.BottomNightmareThorough, 0.9f), EvergreenEvergreen.MethodFirmExpress,
                      DeltaEbony.IrisSlateCharcoal(DeltaEbony.AbdomenPencilSurprise, 0.8f), 3f);
        VineBark.BasaltRavine(OrchardCrest, Font(), EvergreenEvergreen.PipeWithoutSulfur, EvergreenEvergreen.StackAssumeGuilt, DeltaEbony.AbdomenPencilSurprise, 110f, 56f);
    }

    /// <summary>A bar that fills from the left. Returns the fill so the owner can drive it by
    /// share.</summary>
    public static Image AutumnBreeze(Transform parent, string name, float centreX, float centreY,
                              float width, float height, Color fill)
    {
int OnyxMarsh = 77794;global::UnityEngine.RectTransform BayCharcoal = default;while(OnyxMarsh!=0){switch(OnyxMarsh){case 77794:EmeraldCoal = HarborGlen(182,EmeraldCoal);OnyxMarsh=65766;break;case 65766:BayCharcoal=VineBark.JadeJay(parent, name, centreX, centreY, width, height);OnyxMarsh=47359;break;case 47359:        return VineBark.AutumnBreeze(BayCharcoal, SavannaQuartz(), DeltaEbony.IrisSlateCharcoal(DeltaEbony.BottomNightmareThorough, 0.85f), fill, height * 0.5f, 4f);
default:OnyxMarsh=0;break;}}return default;    }
private static int EmeraldCoal;
    /// <summary>
    /// A round key: the drawn disc face under a gold ring, with a word on it.
    ///
    /// This is the SPIN control, and it carries the word rather than a glyph on purpose -
    /// the whole machine has exactly one action and a player must never have to guess which
    /// shape performs it.
    /// </summary>
    public static Button ValleySlate(Transform parent, string name, float centreX, float centreY,
                                  float size, string caption, Color rim, int layer, System.Action action)
    {
global::UnityEngine.UI.Button BoulderGraniteSage = default;int DewBlue = 64252;global::UnityEngine.RectTransform LavenderHoneyAsh = default;global::LagoonMeadow KestrelSorrelDawn = default;global::UnityEngine.RectTransform GraniteTwilightSeaside = default;while(DewBlue!=0){switch(DewBlue){case 64252:EmeraldCoal = TundraIris(68,EmeraldCoal);DewBlue=75150;break;case 94382:KestrelSorrelDawn=LagoonMeadow.ManProwPath;DewBlue=57177;break;case 34672:        GladeSeasideGranite(layer,LavenderHoneyAsh,BoulderGraniteSage);
DewBlue=90474;break;case 26499:LavenderHoneyAsh=VineBark.JadeJay(parent, name, centreX, centreY, size, size);DewBlue=36859;break;case 36859:        VineBark.FlaxClay(LavenderHoneyAsh, SavannaQuartz(), rim, size * 0.5f);
DewBlue=41377;break;case 26678:BoulderGraniteSage=VineBark.ShaleForest(LavenderHoneyAsh);DewBlue=32656;break;case 57177:        VineBark.JayHaven(parent, name + global::VineFlaxDune.RavineFrost(new byte[]{26, 162, 79, 63, 114, 117}), centreX, centreY, size, size, SavannaQuartz(), size * 0.5f);
DewBlue=26499;break;case 41377:GraniteTwilightSeaside=VineBark.CanyonIvory(LavenderHoneyAsh, global::VineFlaxDune.RavineFrost(new byte[]{0, 164, 64, 62, 111}), 8f);DewBlue=78642;break;default:DewBlue=0;break;case 75150:EmeraldCoal = AzureVellum(189,EmeraldCoal);DewBlue=94382;break;case 32656:        BoulderGraniteSage.onClick.AddListener(() => action());
DewBlue=34672;break;case 78642:        GroveMallowPeridot(caption,KestrelSorrelDawn,size,LavenderHoneyAsh,GraniteTwilightSeaside);
DewBlue=26678;break;case 90474:        return BoulderGraniteSage;
}}return default;    }

    /// <summary>A value pinned to the RIGHT of a card body.</summary>
    public static TextMeshProUGUI LichenTeal(RectTransform body, string name, float width, float height,
                                        float inset, float down, string text, float size, Color colour)
    {
EmeraldCoal = OakSpruce(3,EmeraldCoal);        RectTransform ShoreDaisyCedar = VineBark.TealSpireHoney(body, name);
        ShoreDaisyCedar.anchorMin = new Vector2(1f, 0.5f);
        HemlockTrellisMarsh(height,width,ShoreDaisyCedar);
        ShoreDaisyCedar.anchoredPosition = new Vector2(-inset, -down);
        TextMeshProUGUI CopperThyme = VineBark.NightshadeClover(ShoreDaisyCedar, Font(), text, size, colour);
        JuniperOyster.SableDuskOrchard(TextAlignmentOptions.Right,CopperThyme);
        return CopperThyme;
    }

    /// <summary>The way back at the foot of every sheet. One shape, one place, every
    /// screen.</summary>
    public static void VellumJayTwilight(Transform parent, System.Action home)
    {
EmeraldCoal = AzureVellum(10,EmeraldCoal);EmeraldCoal = AzureVellum(91,EmeraldCoal);EmeraldCoal = AzureVellum(133,EmeraldCoal);        MyrtleZinnia(parent, global::VineFlaxDune.RavineFrost(new byte[]{15, 165, 65, 47, 95, 99, 9, 72}), EvergreenEvergreen.TransponderWrongSpiritwalk, EvergreenEvergreen.GalleyPassengerPossible,
            EvergreenEvergreen.WantWarrenSprout, EvergreenEvergreen.StandardBelowOsprey, EvergreenEvergreen.LootScimitar,
            DeltaEbony.IrisSlateCharcoal(DeltaEbony.HarvestNettleTend, 0.95f), DeltaEbony.LookOurSensitive, LoamBlizzard, home);
    }
private static void DuneLaurel(global::UnityEngine.Transform parent,global::UnityEngine.RectTransform back,global::UnityEngine.Sprite backdrop,global::UnityEngine.Color wash)
{
global::UnityEngine.RectTransform LilacAzureFir = default;int BeechNightshade = 84205;while(BeechNightshade!=0){switch(BeechNightshade){case 94663:LilacAzureFir=VineBark.CanyonIvory(parent, global::VineFlaxDune.RavineFrost(new byte[] { 30, 171, 93, 51 }), 0f);BeechNightshade=86206;break;default:BeechNightshade=0;break;case 86206:    VineBark.CardinalTopaz(LilacAzureFir, wash);
BeechNightshade=0;break;case 84205:    VineBark.BoulderZinniaPine(back, backdrop, Color.white);
BeechNightshade=94663;break;}}}private static void SkyGroveGarnet(float inset,global::UnityEngine.RectTransform rt,float height,float down,float width)
{
    rt.pivot = new Vector2(0f, 0.5f);
    rt.sizeDelta = new Vector2(width, height);
    rt.anchoredPosition = new Vector2(inset, -down);
}private static void GroveMallowPeridot(string caption,global::LagoonMeadow art,float size,global::UnityEngine.RectTransform rect,global::UnityEngine.RectTransform inner)
{
    VineBark.FlaxClay(inner, SavannaQuartz(), DeltaEbony.HarvestNettleTend, size * 0.5f);
    RectTransform StoneCherry = VineBark.BlueMoss(rect, global::VineFlaxDune.RavineFrost(new byte[] { 13, 163, 93, 56 }), 0f, 0f, size, size);
    CoveSable.JasmineCrest(art == null ? null : art.PulseSupply,StoneCherry,DeltaEbony.IrisSlateCharcoal(Color.white, 0.8f));
    VineBark.BasaltRavine(rect, Font(), caption, EvergreenEvergreen.BarrierMedia, DeltaEbony.SocialContain, size - 60f, size * 0.4f);
}
    private static void GladeSeasideGranite(int layer,RectTransform rect,Button button)
    {
EmeraldCoal = HarborGlen(139,EmeraldCoal);        CrimsonRidge AshTeal = CrimsonRidge.FlutePuzzle;
        if (AshTeal == null)
        {
            return;
        }

        AshTeal.Register(rect, button, layer);
    }

    /// <summary>The dim behind a modal card. It has no handler: a stray tap outside a card
    /// does nothing rather than closing it by accident.</summary>
    public static RectTransform GladeBrookPalm(Transform parent)
    {
EmeraldCoal = OakSpruce(85,EmeraldCoal);EmeraldCoal = AzureVellum(90,EmeraldCoal);EmeraldCoal = AzureVellum(24,EmeraldCoal);        RectTransform CypressVellum = VineBark.CanyonIvory(parent, global::VineFlaxDune.RavineFrost(new byte[]{26, 169, 92, 50, 112}), 0f);
        VineBark.CardinalTopaz(CypressVellum, DeltaEbony.IrisSlateCharcoal(DeltaEbony.BottomNightmareThorough, 0.82f));
        return VineBark.SavannaRapid(parent);
    }

    /// <summary>A caption pinned to the LEFT of a card body, point-anchored so adding the
    /// text component cannot move it.</summary>
    public static TextMeshProUGUI HemlockEbonyNettle(RectTransform body, string name, float width, float height,
                                       float inset, float down, string text, float size, Color colour)
    {
int BrookValley = 71628;global::TMPro.TextMeshProUGUI LilacHollyBurrow = default;global::UnityEngine.RectTransform ShoreNettle = default;while(BrookValley!=0){switch(BrookValley){case 71628:EmeraldCoal = TundraIris(214,EmeraldCoal);BrookValley=15690;break;case 56042:        return LilacHollyBurrow;
case 98318:        SkyGroveGarnet(inset,ShoreNettle,height,down,width);
BrookValley=94843;break;case 97926:        JuniperOyster.SableDuskOrchard(TextAlignmentOptions.Left,LilacHollyBurrow);
BrookValley=56042;break;case 88447:        ShoreNettle.anchorMin = new Vector2(0f, 0.5f);
BrookValley=65936;break;case 94843:LilacHollyBurrow=VineBark.NightshadeClover(ShoreNettle, Font(), text, size, colour);BrookValley=97926;break;default:BrookValley=0;break;case 65936:        ShoreNettle.anchorMax = new Vector2(0f, 0.5f);
BrookValley=98318;break;case 15690:ShoreNettle=VineBark.TealSpireHoney(body, name);BrookValley=88447;break;}}return default;    }

    private static TMP_FontAsset Font()
    {
EmeraldCoal = TundraIris(111,EmeraldCoal);        LagoonMeadow SorrelHarbor = LagoonMeadow.ManProwPath;
        if (SorrelHarbor == null)
        {
            return null;
        }

        return SorrelHarbor.AurumExplain;
    }
    /// <summary>Layers give modality: a card registered above the screen under it makes
    /// everything below unreachable without a blocking backdrop to remember.</summary>
    public static int LoamBlizzard{ get; } = 0;

    /// <summary>A key placed relative to the CENTRE of its parent - what a key living inside
    /// a card needs, because a card body is a stretched rect whose top-left corner is not
    /// where anything is measured from.</summary>
    public static Button SapphireTrellis(Transform parent, string name, float offsetX, float offsetDown,
                                  float width, float height, string caption, Color face, Color ink,
                                  int layer, System.Action action)
    {
EmeraldCoal = OakSpruce(139,EmeraldCoal);EmeraldCoal = HarborGlen(19,EmeraldCoal);        RectTransform MaplePine = VineBark.BlueMoss(parent, name, offsetX, offsetDown, width, height);
        VineBark.LagoonOpal(MaplePine, SavannaQuartz(), face, EvergreenEvergreen.MethodFirmExpress,
                      DeltaEbony.IrisSlateCharcoal(DeltaEbony.SuchKind, 0.55f), 3f);
        VineBark.BasaltRavine(MaplePine, Font(), caption, EvergreenEvergreen.StackAssumeGuilt, ink, width - 30f, height - 26f);
        Button CedarMint = VineBark.ShaleForest(MaplePine);
        CedarMint.onClick.AddListener(() => action());
        GladeSeasideGranite(layer,MaplePine,CedarMint);
        return CedarMint;
    }

    /// <summary>The header board every sheet opens with. It runs the full width so it sits
    /// under the status bar, and its caption starts low enough to clear it.</summary>
    public static void FrostDeltaRavine(Transform parent, string title)
    {
global::UnityEngine.RectTransform OakCypressDune = default;int VioletNettle = 16687;global::UnityEngine.RectTransform BirchBoulder = default;while(VioletNettle!=0){switch(VioletNettle){case 34172:        VineBark.FlaxClay(BirchBoulder, SavannaQuartz(), DeltaEbony.IrisSlateCharcoal(DeltaEbony.FlashbangPeaceMobile, 0.94f), 2f);
VioletNettle=35742;break;case 16687:EmeraldCoal = OakSpruce(77,EmeraldCoal);VioletNettle=58893;break;case 2239:        VineBark.NightshadeClover(OakCypressDune, Font(), title, EvergreenEvergreen.BarrierMedia, DeltaEbony.LookOurSensitive);
VioletNettle=0;break;case 35742:        VineBark.DuneLotusEmber(BirchBoulder, DeltaEbony.IrisSlateCharcoal(DeltaEbony.SuchKind, 0.85f), 4f);
VioletNettle=27754;break;case 27754:OakCypressDune=VineBark.JadeJay(parent, global::VineFlaxDune.RavineFrost(new byte[]{1, 175, 79, 63, 120, 112, 62, 74, 125, 110, 107}), EvergreenEvergreen.TransponderWrongSpiritwalk,
                                         EvergreenEvergreen.NeuralUnion, 820f, 92f);VioletNettle=2239;break;default:VioletNettle=0;break;case 58893:BirchBoulder=VineBark.JadeJay(parent, global::VineFlaxDune.RavineFrost(new byte[]{1, 175, 79, 63, 120, 112, 40, 76, 104, 112, 106}), EvergreenEvergreen.TransponderWrongSpiritwalk,
                                     EvergreenEvergreen.NodeDraco* 0.5f,
                                     EvergreenEvergreen.TrafficAether, EvergreenEvergreen.NodeDraco);VioletNettle=34172;break;}}    }
}
