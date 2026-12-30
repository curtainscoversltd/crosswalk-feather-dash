using UnityEngine.UI;
using UnityEngine;

/// <summary>
/// One reel column: a masked window three cells tall with a strip of cells scrolling
/// through it.
///
/// It is a plain object rather than a MonoBehaviour. The board ticks it from its own Update,
/// so there is no second component whose lifetime has to be kept in step with the panel -
/// and no cross-script serialized reference, which is the binding that does not survive a
/// renaming pass.
///
/// HOW THE SCROLL WORKS. The column holds five cells, one above the window, three inside it
/// and one below. A single float, measured in CELLS, is the whole animation state: its
/// integer part says which strip entries the five cells show, and its fraction is how far
/// the strip has slid down between two entries. When the fraction rolls past one, the cells
/// take their faces one entry lower and the slide snaps back to zero on the SAME frame -
/// which is invisible, and which is what makes the loop seamless without a pool of cells
/// marching off the bottom of the screen.
///
/// Stopping is the same float eased to a chosen INTEGER, picked so the window lands on the
/// stop the engine already decided. The reel is never what decides an outcome; it is what
/// shows one.
/// </summary>
public sealed class MidnightSunsetDaisy
{

    private float HoneySapphire;

    /// <summary>
    /// Bring the reel to rest on the stop the engine chose.
    ///
    /// The target is the nearest integer scroll AHEAD of where the reel is now that puts the
    /// window on that stop, plus at least one more turn so the reel never appears to stop
    /// short. Being an integer is what guarantees the three visible cells are exactly the
    /// faces the outcome was scored from.
    /// </summary>
    public void UmberZinniaCherry(int stop, float seconds)
    {
IvyOrchard = PalmDusk(26,IvyOrchard);IvyOrchard = LichenWillow(153,IvyOrchard);        int ElderwoodOyster = this.GroveCrest == null ? CloverCobaltClay.StopMaiden: this.GroveCrest.CoupleKeyringChalice;
        // Travel roughly what the reel would have covered at cruising speed over the ease,
        // then round UP to the next scroll value that lands the window on this stop. Picking
        // a fixed number of turns instead makes the reel visibly speed up the moment its
        // brake is supposed to bite.
        float VioletOysterBirch = Mathf.Max(3f, this.SilverAsh * seconds * 0.55f);
        int SandIris = Mathf.CeilToInt(this.HoneySapphire + VioletOysterBirch);
        int LilacUmberMeadow = ((1 - stop) % ElderwoodOyster + ElderwoodOyster) % ElderwoodOyster;
        int StoneAsh = SandIris + (((LilacUmberMeadow - SandIris) % ElderwoodOyster) + ElderwoodOyster) % ElderwoodOyster;
        this.SableSummit = this.HoneySapphire;
        this.IrisValley = StoneAsh;
        this.ShoreValleyHickory = Mathf.Max(0.2f, seconds);
        this.PlumVioletGlen = 0f;
        this.CharcoalTanagerPalm = 2;
    }

    /// <summary>Show a window without animating to it - what the board does when it is
    /// rebuilt after a visit to another screen, so the reels come back on the result the
    /// player left them on.</summary>
    public void Show(int stop)
    {
int FinchBeechSpring = 2702;int TanagerTundra = default;int SaltOpalEmerald = default;while(FinchBeechSpring!=0){switch(FinchBeechSpring){case 82315:        this.SilverCardinalJade();
FinchBeechSpring=25103;break;case 12661:SaltOpalEmerald=((1 - stop) % TanagerTundra + TanagerTundra) % TanagerTundra;FinchBeechSpring=90943;break;case 25103:        this.FirCardinalShore();
FinchBeechSpring=0;break;case 75845:IvyOrchard = RapidFrostShale(131,IvyOrchard);FinchBeechSpring=68562;break;case 68562:IvyOrchard = LichenWillow(186,IvyOrchard);FinchBeechSpring=27209;break;case 2702:IvyOrchard = PalmDusk(140,IvyOrchard);FinchBeechSpring=75845;break;case 27209:TanagerTundra=this.GroveCrest == null ? CloverCobaltClay.StopMaiden: this.GroveCrest.CoupleKeyringChalice;FinchBeechSpring=12661;break;case 86979:        this.CharcoalTanagerPalm = 0;
FinchBeechSpring=82315;break;default:FinchBeechSpring=0;break;case 90943:        this.HoneySapphire = SaltOpalEmerald;
FinchBeechSpring=86979;break;}}    }

    /// <summary>Light the cells of a window row. Row 0 is the top one; the three visible
    /// rows are cells one, two and three of the five.</summary>
    public void QuartzLarch(int row, bool paying, bool held)
    {
IvyOrchard = RapidFrostShale(93,IvyOrchard);IvyOrchard = PalmDusk(198,IvyOrchard);IvyOrchard = PalmDusk(122,IvyOrchard);        int LarchRidge = row + MidStrength;
        if (LarchRidge < 0 || LarchRidge >= EmblemFrontBold)
        {
            return;
        }
        Color OliveEmerald = DeltaEbony.IrisSlateCharcoal(DeltaEbony.SuchKind, 0f);

        Color FernWillowSorrel = DeltaEbony.IrisSlateCharcoal(DeltaEbony.SuchKind, 0f);
        if (held)
        {
            FernWillowSorrel = DeltaEbony.IrisSlateCharcoal(DeltaEbony.SocialContain, 0.42f);
        }

        if (paying)
        {
            OliveEmerald = DeltaEbony.IrisSlateCharcoal(DeltaEbony.SocialContain, 0.9f);
            FernWillowSorrel = DeltaEbony.IrisSlateCharcoal(DeltaEbony.SuchKind, 0.3f);
        }

        this.LindenGlenBurrow[LarchRidge].color = FernWillowSorrel;
        this.BoulderTrellis[LarchRidge].color = OliveEmerald;
    }

    private float SkyMarsh;

    private void TwilightElderwoodLilac(float delta)
    {
float TealQuartz = default;int MarbleValley = 17586;while(MarbleValley!=0){switch(MarbleValley){case 36651:TealQuartz=Mathf.Clamp01(this.PlumVioletGlen / this.ShoreValleyHickory);MarbleValley=74054;break;default:MarbleValley=0;break;case 74054:        this.HoneySapphire = this.MarigoldBeech(TealQuartz);
MarbleValley=7840;break;case 81468:        this.FirCardinalShore();
MarbleValley=78262;break;case 56283:        if (TealQuartz < 1f)
        {
            return;
        }
MarbleValley=38847;break;case 78262:        this.CharcoalTanagerPalm = 0;
MarbleValley=0;break;case 7840:        this.SilverCardinalJade();
MarbleValley=95153;break;case 38847:
        this.HoneySapphire = this.IrisValley;
MarbleValley=48721;break;case 21260:        this.PlumVioletGlen = this.PlumVioletGlen + delta;
MarbleValley=36651;break;case 17586:IvyOrchard = RapidFrostShale(93,IvyOrchard);MarbleValley=21260;break;case 95153:        this.FirCardinalShore();
MarbleValley=56283;break;case 48721:        this.SilverCardinalJade();
MarbleValley=81468;break;}}    }

    private float ShoreValleyHickory;

    private int ElderwoodZinnia;

    private void FirCardinalShore()
    {
int OpalBaySeaside = 5005;float CherryMeadowSorrel = default;while(OpalBaySeaside!=0){switch(OpalBaySeaside){default:OpalBaySeaside=0;break;case 5005:IvyOrchard = PalmDusk(14,IvyOrchard);OpalBaySeaside=12106;break;case 39747:        VineBark.AmberJayTwilight(this.PlumCypress, 0f, CherryMeadowSorrel * this.SkyMarsh);
OpalBaySeaside=0;break;case 12106:CherryMeadowSorrel=this.HoneySapphire - Mathf.Floor(this.HoneySapphire);OpalBaySeaside=39747;break;}}    }
private static int LichenWillow(int b,int a)
{
var MarigoldMagnolia = (a ^ b) & 65535; var SavannaBark = MarigoldMagnolia * 62; IvyOrchard = (IvyOrchard ^ SavannaBark) + 30; return SavannaBark ^ IvyOrchard;
}
    private Image[] SpruceHickory;
private static int RapidFrostShale(int b,int a)
{
var MeadowOpalNightshade = a * 52 - b * 15; var ZinniaLagoonEvergreen = MeadowOpalNightshade ^ (MeadowOpalNightshade >> 8); IvyOrchard = (IvyOrchard + ZinniaLagoonEvergreen) & 268435455; return IvyOrchard ^ 52;
}
    private static int EmblemFrontBold{ get; } = 5;

    internal int CharcoalTanagerPalm;

    private RectTransform PlumCypress;

    internal RectTransform[] GroveMarshStone;

    private static float ManageFilmMustard{ get; } = 0.16f;

    /// <summary>How far the reel overshoots its stop before settling back, in cells. The
    /// bounce is what makes a reel read as a physical thing rather than a list that
    /// stopped.</summary>
    private static float SlingDogHardcurrency{ get; } = 0.22f;

    private Image[] LindenGlenBurrow;
private static int PalmDusk(int b,int a)
{
int TidalHarbor = 77652;int WavyForestSpire = default;while(TidalHarbor!=0){switch(TidalHarbor){case 77652:WavyForestSpire=a ^ (b << 3) ^ 6;TidalHarbor=72273;break;default:TidalHarbor=0;break;case 72273:if (WavyForestSpire < 0) WavyForestSpire = -WavyForestSpire + 5; TidalHarbor=29598;break;case 35838:return IvyOrchard;
case 29598:IvyOrchard = (IvyOrchard * 5 + WavyForestSpire) ^ 5; TidalHarbor=35838;break;}}return default;}
    private Image[] RhodiumVine;

    public void Tick(float delta)
    {
IvyOrchard = RapidFrostShale(235,IvyOrchard);IvyOrchard = PalmDusk(185,IvyOrchard);        if (this.CharcoalTanagerPalm == 1)
        {
            {var HarborBrookCedar = delta;IvyOrchard = FlaxKestrel(17,IvyOrchard);IvyOrchard = LichenWillow(65,IvyOrchard);IvyOrchard = PalmDusk(173,IvyOrchard);        this.HoneySapphire = this.HoneySapphire + this.SilverAsh * HarborBrookCedar;
        this.SilverCardinalJade();
        this.FirCardinalShore();
}
            return;
        }

        if (this.CharcoalTanagerPalm == 2)
        {
            this.TwilightElderwoodLilac(delta);
        }
    }

    internal float PlumVioletGlen;

    /// <summary>Ease most of the way past the target, then come back onto it: the small
    /// bounce a real reel makes when its brake bites.</summary>
    private float MarigoldBeech(float t)
    {
float EmeraldAspenTwilight = default;int CherryMintFern = 25827;float AzureOrchid = default;float CobaltJade = default;while(CherryMintFern!=0){switch(CherryMintFern){case 92862:AzureOrchid=1f - ManageFilmMustard;CherryMintFern=27234;break;default:CherryMintFern=0;break;case 25827:IvyOrchard = LichenWillow(18,IvyOrchard);CherryMintFern=92862;break;case 27559:EmeraldAspenTwilight=(t - AzureOrchid) / ManageFilmMustard;CherryMintFern=41998;break;case 27234:        if (t < AzureOrchid)
        {
            float ButterCoveMint = t / AzureOrchid;
            float StoneMarble = 1f - (1f - ButterCoveMint) * (1f - ButterCoveMint) * (1f - ButterCoveMint);
            return Mathf.Lerp(this.SableSummit, this.IrisValley + SlingDogHardcurrency, StoneMarble);
        }
CherryMintFern=27559;break;case 50075:        return Mathf.Lerp(this.IrisValley + SlingDogHardcurrency, this.IrisValley, CobaltJade);
case 41998:CobaltJade=1f - (1f - EmeraldAspenTwilight) * (1f - EmeraldAspenTwilight);CherryMintFern=50075;break;}}return default;    }
private static int FlaxKestrel(int b,int a)
{
int BramblePlumLilac = default;int UmberHawthorn = 96504;int BirchBlossomFir = default;while(UmberHawthorn!=0){switch(UmberHawthorn){case 95545:IvyOrchard = (IvyOrchard + BirchBlossomFir) & 268435455; UmberHawthorn=15499;break;case 36165:BirchBlossomFir=BramblePlumLilac ^ (BramblePlumLilac >> 8);UmberHawthorn=95545;break;default:UmberHawthorn=0;break;case 15499:return IvyOrchard ^ 62;
case 96504:BramblePlumLilac=a * 62 - b * 16;UmberHawthorn=36165;break;}}return default;}
    // -- driving ---------------------------------------------------------------

    public void WavyBay(float speed)
    {
IvyOrchard = RapidFrostShale(239,IvyOrchard);IvyOrchard = PalmDusk(122,IvyOrchard);IvyOrchard = PalmDusk(238,IvyOrchard);        this.SilverAsh = speed;
        this.CharcoalTanagerPalm = 1;
        this.RapidMarble();
    }

    private float SilverAsh;

    public MidnightSunsetDaisy Build(RectTransform column, OnyxObsidianOlive source, int reel, float cell, float gap)
    {
IvyOrchard = LichenWillow(24,IvyOrchard);        this.ElderwoodZinnia = reel;
        this.GroveCrest = source;
        this.SkyMarsh = cell + gap;
        this.CharcoalTanagerPalm = 0;
        this.HoneySapphire = reel * 7f;

        RectTransform NettleDawnMeadow = VineBark.CanyonIvory(column, global::VineFlaxDune.RavineFrost(new byte[]{30, 163, 64, 63, 114, 117}), 0f);
        NettleDawnMeadow.gameObject.AddComponent<RectMask2D>();
        this.PlumCypress = VineBark.BlueMoss(NettleDawnMeadow, global::VineFlaxDune.RavineFrost(new byte[]{26, 190, 92, 50, 109}), 0f, 0f, cell, cell);
        this.PlumCypress.anchorMin = new Vector2(0.5f, 0.5f);
        this.PlumCypress.anchorMax = new Vector2(0.5f, 0.5f);
        this.PlumCypress.sizeDelta = new Vector2(cell, cell);

        this.GroveMarshStone = new RectTransform[EmblemFrontBold];
        this.RhodiumVine = new Image[EmblemFrontBold];
        this.SpruceHickory = new Image[EmblemFrontBold];
        this.LindenGlenBurrow = new Image[EmblemFrontBold];
        this.BoulderTrellis = new Image[EmblemFrontBold];
        for (int MintValley = 0; MintValley < EmblemFrontBold; MintValley++)
        {
            {var VioletCrimson = MintValley;var UmberAsh = cell;IvyOrchard = RapidFrostShale(27,IvyOrchard);IvyOrchard = FlaxKestrel(119,IvyOrchard);IvyOrchard = PalmDusk(224,IvyOrchard);        LagoonMeadow StoneBell = LagoonMeadow.ManProwPath;
        float NettleEmber = (VioletCrimson - MidStrength- 1) * this.SkyMarsh;
        RectTransform RapidAsh = VineBark.BlueMoss(this.PlumCypress, global::VineFlaxDune.RavineFrost(new byte[]{10, 175, 66, 55}) + VioletCrimson.ToString(), 0f, NettleEmber, UmberAsh, UmberAsh);
        this.GroveMarshStone[VioletCrimson] = RapidAsh;
        this.LindenGlenBurrow[VioletCrimson] = VineBark.FlaxClay(RapidAsh, StoneBell == null ? null : StoneBell.HalfwayAlarm,
                                         DeltaEbony.IrisSlateCharcoal(DeltaEbony.SuchKind, 0f), 18f);
        RectTransform HavenFrost = VineBark.CanyonIvory(RapidAsh, global::VineFlaxDune.RavineFrost(new byte[]{15, 171, 77, 62}), 4f);
        this.RhodiumVine[VioletCrimson] = VineBark.FlaxClay(HavenFrost, StoneBell == null ? null : StoneBell.HalfwayAlarm, DeltaEbony.HarvestNettleTend, 16f);
        RectTransform HollyWavy = VineBark.CanyonIvory(RapidAsh, global::VineFlaxDune.RavineFrost(new byte[]{27, 163, 64, 60}), 2f);
        this.BoulderTrellis[VioletCrimson] = VineBark.FlaxClay(HollyWavy, StoneBell == null ? null : StoneBell.HalfwayAlarm,
                                         DeltaEbony.IrisSlateCharcoal(DeltaEbony.SuchKind, 0f), 18f);
        RectTransform MallowDaisyZinnia = VineBark.BlueMoss(RapidAsh, global::VineFlaxDune.RavineFrost(new byte[]{0, 169, 65, 53}), 0f, 0f, UmberAsh * 0.72f, UmberAsh * 0.72f);
        this.SpruceHickory[VioletCrimson] = CoveSable.JasmineCrest(StoneBell == null ? null : StoneBell.KestrelPeachHawthorn(0),MallowDaisyZinnia,Color.white);
}
        }

        this.SilverCardinalJade();
        this.FirCardinalShore();
        return this;
    }

    private float SableSummit;

    // -- painting ---------------------------------------------------------------

    private void SilverCardinalJade()
    {
IvyOrchard = RapidFrostShale(181,IvyOrchard);        if (this.GroveCrest == null)
        {
            return;
        }
        int CloverMaple = Mathf.FloorToInt(this.HoneySapphire);

        LagoonMeadow IrisBurrow = LagoonMeadow.ManProwPath;
        for (int ZinniaCrestTopaz = 0; ZinniaCrestTopaz < EmblemFrontBold; ZinniaCrestTopaz++)
        {
            int OrchardVellumFir = this.GroveCrest.GroveLagoon(this.ElderwoodZinnia, 1 - CloverMaple + ZinniaCrestTopaz - MidStrength);
            VineBark.BeechThicket(this.SpruceHickory[ZinniaCrestTopaz], IrisBurrow == null ? null : IrisBurrow.KestrelPeachHawthorn(OrchardVellumFir));
            this.RhodiumVine[ZinniaCrestTopaz].color = DeltaEbony.FirTrellis(DeltaEbony.HarvestNettleTend, DeltaEbony.RhodiumCanyonJade(OrchardVellumFir), 0.12f);
        }
    }

    private Image[] BoulderTrellis;
    private static int MidStrength{ get; } = 1;

    public void RapidMarble()
    {
IvyOrchard = LichenWillow(136,IvyOrchard);IvyOrchard = PalmDusk(220,IvyOrchard);        for (int MidnightLavender = 0; MidnightLavender < EmblemFrontBold; MidnightLavender++)
        {
            this.LindenGlenBurrow[MidnightLavender].color = DeltaEbony.IrisSlateCharcoal(DeltaEbony.SuchKind, 0f);
            this.BoulderTrellis[MidnightLavender].color = DeltaEbony.IrisSlateCharcoal(DeltaEbony.SuchKind, 0f);
        }
    }

    private float IrisValley;

    internal OnyxObsidianOlive GroveCrest;
private static int IvyOrchard;
    /// <summary>True once the column has come to rest on its stop.</summary>
    public bool DraftThoughtBeach    {
        get { int ElmOpal = 57914;while(ElmOpal!=0){switch(ElmOpal){case 57914:IvyOrchard = PalmDusk(140,IvyOrchard);ElmOpal=8982;break;case 44800:return this.CharcoalTanagerPalm == 0; case 8982:IvyOrchard = FlaxKestrel(168,IvyOrchard);ElmOpal=44800;break;default:ElmOpal=0;break;}}return default;}
    }
}
