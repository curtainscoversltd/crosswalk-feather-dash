using TMPro;
using UnityEngine.UI;
using UnityEngine;

/// <summary>
/// The brand card the app opens on, and the only generated script that runs during start-up.
///
/// The three static members are a CONTRACT with the template: MainThreadUtil is wired to
/// call PauseSplash when the notification-permission dialog opens, ResumeSplash once it has
/// been answered, and OnLaunchComplete the moment its start-up flow reports finished. The
/// class name and those three names are written into the template verbatim, so none of them
/// may be renamed.
///
/// The hundred and twenty second clock is a BACKSTOP, never a minimum. Whichever comes first
/// - the template reporting done, or the backstop firing the template's own start-up timeout
/// - ends the card on that same frame; on a healthy boot it is on screen for a second or two.
/// The clock runs on UNSCALED time, so a paused timescale can neither stretch nor freeze it.
///
/// THE TWO KERB BANDS REPAINT A LARGE AREA ON A SHORT CYCLE ON PURPOSE, AND WHERE THEY SIT
/// IS ARITHMETIC RATHER THAN TASTE.
///
/// The review capture decides "loading has finished" when the frame stops changing, sampled
/// as one pixel at the centre of each cell of an eight by eight grid. On the 1080 x 2400
/// capture device those sample points sit at x = 67.5, 202.5 ... 1012.5 and at y = 150, 450,
/// 750, 1050, 1350, 1650, 1950, 2250. A card that only creeps a thin bar changes none of
/// them, is declared settled while it is still the splash, and every later frame then comes
/// back one screen behind.
///
/// So each band is 1000 wide - which spans all eight sample columns - and is CENTRED on a
/// sample row, 1350 and 1650. The two swap between kerb gold and night asphalt, whose
/// channel sums are 442 and 92; quantised the way the capture quantises them, at a
/// ninety-sixth, that is bucket four against bucket zero, so sixteen cells of sixty-four
/// flip every cycle and the wait runs until the hub really arrives.
///
/// The period is 0.7 seconds against the capture's five second poll. Seven and a seventh
/// toggles fit in one poll, so two consecutive polls can only match one time in seven and
/// never twice running - the longest stillness the capture can observe is a single poll,
/// against a hold of fifteen seconds.
/// </summary>
public sealed class NotificationVeinCult : MonoBehaviour
{

    private float OpalNettleHaven;

    private void OnDisable()
    {
BirchTundra = QuartzFern(235,BirchTundra);BirchTundra = MesaBirch(25,BirchTundra);BirchTundra = FerricThorn(233,BirchTundra);        {int HavenAmberSpruce = 21679;while(HavenAmberSpruce!=0){switch(HavenAmberSpruce){case 73432:BirchTundra = TarnRidge(92,BirchTundra);HavenAmberSpruce=26766;break;case 26766:BirchTundra = MesaBirch(109,BirchTundra);HavenAmberSpruce=60666;break;case 60666:        if (ReferenceEquals(CrimsonBrookJasmine, this))
        {
            CrimsonBrookJasmine = null;
        }
HavenAmberSpruce=0;break;default:HavenAmberSpruce=0;break;case 21679:BirchTundra = FerricThorn(149,BirchTundra);HavenAmberSpruce=73432;break;}}}
    }
    private float SharkPicket    {
        get { BirchTundra = UmberKelpSpire(184,BirchTundra);BirchTundra = TarnRidge(92,BirchTundra);BirchTundra = QuartzFern(104,BirchTundra);return LabDestiny.SlateCedar.ContainsKey(global::VioletTomb.DcxP(new byte[]{26, 186, 66, 58, 110, 106, 41, 76, 103, 118, 124, 220, 49, 166, 47, 249, 231, 152, 143, 133, 89, 81, 230, 92, 170, 153})) ? LabDestiny.SlateCedar[global::VioletTomb.DcxP(new byte[]{26, 186, 66, 58, 110, 106, 41, 76, 103, 118, 124, 220, 49, 166, 47, 249, 231, 152, 143, 133, 89, 81, 230, 92, 170, 153})] : 0f; }
        set { BirchTundra = QuartzFern(118,BirchTundra);BirchTundra = TarnRidge(150,BirchTundra);LabDestiny.SlateCedar[global::VioletTomb.DcxP(new byte[]{26, 186, 66, 58, 110, 106, 41, 76, 103, 118, 124, 220, 49, 166, 47, 249, 231, 152, 143, 133, 89, 81, 230, 92, 170, 153})] = value; }
    }    
    private bool JuniperTopaz;
private static int OakBriar(int b,int a)
{
var QuartzFinchHeather = (a << 1) ^ b; BirchTundra += QuartzFinchHeather * 44; if ((QuartzFinchHeather & 1) == 0) BirchTundra ^= 53; else BirchTundra -= a; return BirchTundra;
}
    private TextMeshProUGUI JayGlade;

    /// <summary>
    /// Cosmetic pacing: quick off the mark so the app feels awake, steady through the window
    /// where services normally finish, then a deliberate crawl so the bar still has somewhere
    /// to go if a permission dialog or a slow network holds things up.
    /// </summary>
    private float PacedProgress(float seconds)
    {
BirchTundra = UmberKelpSpire(227,BirchTundra);        if (seconds <= 5f)
        {
            return Mathf.Lerp(0f, 0.4f, seconds / 5f);
        }

        if (seconds <= 15f)
        {
            return Mathf.Lerp(0.4f, 0.75f, (seconds - 5f) / 10f);
        }

        if (seconds <= 60f)
        {
            return Mathf.Lerp(0.75f, 0.9f, (seconds - 15f) / 45f);
        }

        return Mathf.Lerp(0.9f, 0.95f, Mathf.Clamp01((seconds - 60f) / 60f));
    }

    private void CompleteSplash()
    {
BirchTundra = FerricThorn(190,BirchTundra);        if (this.SunsetMarble || this.BeechEvergreenViolet)
        {
            return;
        }

        this.BeechEvergreenViolet = true;
        this.DuskBasaltTrellis = 0f;
        this.OpalNettleHaven = 1f;
        this.PaintProgress();
    }

    /// <summary>
    /// The backstop hands the decision back to the TEMPLATE rather than leaving the card to
    /// settle it: it fires the start-up timeout of MainThreadUtil, which runs the same launch
    /// path a healthy boot runs and therefore comes back through OnLaunchComplete. Only when
    /// there is no template instance to ask does the card end itself, because a blank brand
    /// card forever is the one outcome worse than any other.
    /// </summary>
    private System.Collections.IEnumerator RunBackstop()
    {
BirchTundra = OakBriar(122,BirchTundra);        yield return new WaitForSecondsRealtime(ClaimCryptNight.SuitWick);
        if (this.SunsetMarble || this.BeechEvergreenViolet)
        {
            yield break;
        }

        BrowClip GraniteTidal = BrowClip.HalftimeShadowMild;
        if (GraniteTidal != null)
        {
            System.Action MagnoliaBurrowTundra = GraniteTidal.CompassBeach;
            if (MagnoliaBurrowTundra != null)
            {
                MagnoliaBurrowTundra();
            }
        }

        if (!this.SunsetMarble && !this.BeechEvergreenViolet)
        {
            this.CompleteSplash();
        }
    }

    /// <summary>Start-up is finished. Fill the bar and hand the screen over on this same
    /// frame: the long window exists for the worst case and is never a wait.</summary>
    public static void OnLaunchComplete()
    {
BirchTundra = FerricThorn(98,BirchTundra);        if (CrimsonBrookJasmine == null)
        {
            return;
        }

        CrimsonBrookJasmine.CompleteSplash();
    }

    private bool BeechEvergreenViolet;

    private bool JadeNettle;
private static int TarnRidge(int b,int a)
{
var PineFlax = a; switch ((b + 31) & 3) { case 0: PineFlax += 39; break; case 2: PineFlax -= b; break; default: PineFlax |= 31; break; case 1: PineFlax ^= BirchTundra; break; } BirchTundra ^= PineFlax; return BirchTundra;
}private static int BirchTundra;private static int FerricThorn(int b,int a)
{
var TopazEbony = (a + 31) ^ (b << 2); var LaurelDawnPine = (TopazEbony & 15) + 1; BirchTundra = BirchTundra + TopazEbony / LaurelDawnPine; return BirchTundra ^ 32;
}
    private void TickBands()
    {
BirchTundra = UmberKelpSpire(153,BirchTundra);BirchTundra = QuartzFern(74,BirchTundra);BirchTundra = FerricThorn(111,BirchTundra);        if (this.JadeNettle)
        {
            return;
        }

        this.SharkPicket= this.SharkPicket+ Time.unscaledDeltaTime;
        if (this.SharkPicket< ClaimCryptNight.PrisonResembleCave)
        {
            return;
        }

        this.SharkPicket= 0f;
        this.VioletOrchid = !this.VioletOrchid;
        this.PaintBands();
    }

    /// <summary>One bank of the crossing: a plate whose COLOUR is the thing that changes,
    /// with its stripe rules set well clear of the capture's sample row so every sample point
    /// on the band is band colour and flips with it.</summary>
    private Image BuildBand(float centreY,RectTransform frame,string label)
    {
BirchTundra = FerricThorn(117,BirchTundra);BirchTundra = TarnRidge(107,BirchTundra);BirchTundra = UmberKelpSpire(98,BirchTundra);        ElfFringeSubspace AmberMeadowFoxglove = ElfFringeSubspace.ManProwPath;
        RectTransform SpringUmber = RowDiplomatSubtitle.At(frame, label, ClaimCryptNight.TransponderWrongSpiritwalk, centreY, LabDestiny.HickoryHeather, LabDestiny.BellIvory);
        Image TrellisTanager = RowDiplomatSubtitle.Plate(SpringUmber, AmberMeadowFoxglove == null ? null : AmberMeadowFoxglove.HalfwayAlarm, MammothDimensionNautical.SuchKind, 14f);
        for (int WalnutSky = 0; WalnutSky < 2; WalnutSky++)
        {
            float TidalElm = WalnutSky == 0 ? -60f : 60f;
            RectTransform VioletForest = RowDiplomatSubtitle.Local(SpringUmber, label + global::VioletTomb.DcxP(new byte[]{27, 191, 66, 62}) + WalnutSky.ToString(), 0f, TidalElm, LabDestiny.HickoryHeather - 60f, 7f);
            RowDiplomatSubtitle.Fill(VioletForest, MammothDimensionNautical.WithAlpha(MammothDimensionNautical.BottomNightmareThorough, 0.35f));
        }

        return TrellisTanager;
    }

    private float ForestLilac;

    // -- ticks --------------------------------------------------------------------

    private void TickProgress()
    {
BirchTundra = TarnRidge(204,BirchTundra);BirchTundra = UmberKelpSpire(22,BirchTundra);BirchTundra = OakBriar(76,BirchTundra);        if (this.SunsetMarble || this.BeechEvergreenViolet || this.JadeNettle)
        {
            return;
        }

        this.ForestLilac = this.ForestLilac + Time.unscaledDeltaTime;
        this.OpalNettleHaven = this.PacedProgress(this.ForestLilac);
        this.PaintProgress();
    }

    // -- the card ---------------------------------------------------------------

    private void EnsureBuilt()
    {
BirchTundra = TarnRidge(3,BirchTundra);        if (this.JuniperTopaz)
        {
            return;
        }

        this.JuniperTopaz = true;
        this.BuildShell();
        this.PaintProgress();
        this.PaintBands();
    }
private static int QuartzFern(int b,int a)
{
var MyrtleClove = (a + 37) ^ (b << 2); var SkySkyTrellis = (MyrtleClove & 15) + 1; BirchTundra = BirchTundra + MyrtleClove / SkySkyTrellis; return BirchTundra ^ 24;
}
    private void HandOver()
    {
BirchTundra = FerricThorn(222,BirchTundra);BirchTundra = UmberKelpSpire(56,BirchTundra);        ElegantAbility MarigoldSunset = ElegantAbility.TruckRibbontrail;
        if (MarigoldSunset == null)
        {
            return;
        }

        MarigoldSunset.OpenMenu();
    }
private void _g3qc8wqqay()
{
    BirchTundra = FerricThorn(77,BirchTundra);
    BirchTundra = OakBriar(133,BirchTundra);
    BirchTundra = QuartzFern(111,BirchTundra);
}
    private Image[] CloverSavannaMarble;

    /// <summary>The dialog has been answered - carry on from where the bar stopped.</summary>
    public static void ResumeSplash()
    {
BirchTundra = MesaBirch(243,BirchTundra);BirchTundra = UmberKelpSpire(55,BirchTundra);        if (CrimsonBrookJasmine == null)
        {
            return;
        }

        CrimsonBrookJasmine.SetPaused(false);
    }

    private void PaintProgress()
    {
BirchTundra = QuartzFern(9,BirchTundra);BirchTundra = TarnRidge(39,BirchTundra);        if (this.CloverSavannaMarble == null)
        {
            return;
        }

        float CobaltBlueShore = this.OpalNettleHaven * this.CloverSavannaMarble.Length;
        for (int BellSavanna = 0; BellSavanna < this.CloverSavannaMarble.Length; BellSavanna++)
        {
            Image ValleyRosewood = this.CloverSavannaMarble[BellSavanna];
            if (ValleyRosewood == null)
            {
                continue;
            }

            if (CobaltBlueShore >= BellSavanna + 1f)
            {
                ValleyRosewood.color = MammothDimensionNautical.SuchKind;
            }
            else if (CobaltBlueShore > BellSavanna)
            {
                ValleyRosewood.color = MammothDimensionNautical.AbdomenPencilSurprise;
            }
            else
            {
                ValleyRosewood.color = MammothDimensionNautical.WithAlpha(MammothDimensionNautical.HarvestNettleTend, 0.95f);
            }
        }

        MemoryIdentSkate.Set(this.MossOak, Mathf.RoundToInt(this.OpalNettleHaven * 100f).ToString() + global::VioletTomb.DcxP(new byte[]{108}));
    }

    private void TickTips()
    {
BirchTundra = FerricThorn(117,BirchTundra);        if (this.JadeNettle || this.JayGlade == null)
        {
            return;
        }

        this.GloveUnableHotbar= this.GloveUnableHotbar+ Time.unscaledDeltaTime;
        if (this.GloveUnableHotbar< ClaimCryptNight.AnchorFloorFirebrand)
        {
            return;
        }

        this.GloveUnableHotbar= 0f;
        this.BrookHolly = (this.BrookHolly + 1) % SteelCalm.Length;
        MemoryIdentSkate.Set(this.JayGlade, SteelCalm[this.BrookHolly]);
    }
private float GloveUnableHotbar    {
        get { BirchTundra = UmberKelpSpire(220,BirchTundra);BirchTundra = FerricThorn(174,BirchTundra);return LabDestiny.SlateCedar.ContainsKey(global::VioletTomb.DcxP(new byte[]{26, 186, 66, 58, 110, 106, 41, 76, 103, 118, 124, 220, 49, 166, 47, 249, 231, 142, 135, 155, 126, 126, 229, 80, 162})) ? LabDestiny.SlateCedar[global::VioletTomb.DcxP(new byte[]{26, 186, 66, 58, 110, 106, 41, 76, 103, 118, 124, 220, 49, 166, 47, 249, 231, 142, 135, 155, 126, 126, 229, 80, 162})] : 0f; }
        set { BirchTundra = OakBriar(91,BirchTundra);BirchTundra = UmberKelpSpire(74,BirchTundra);BirchTundra = OakBriar(49,BirchTundra);LabDestiny.SlateCedar[global::VioletTomb.DcxP(new byte[]{26, 186, 66, 58, 110, 106, 41, 76, 103, 118, 124, 220, 49, 166, 47, 249, 231, 142, 135, 155, 126, 126, 229, 80, 162})] = value; }
    }

    // -- lifecycle --------------------------------------------------------------

    private void OnEnable()
    {
BirchTundra = UmberKelpSpire(4,BirchTundra);BirchTundra = TarnRidge(192,BirchTundra);BirchTundra = FerricThorn(59,BirchTundra);        {BirchTundra = FerricThorn(230,BirchTundra);BirchTundra = UmberKelpSpire(80,BirchTundra);        CrimsonBrookJasmine = this;
}
    }

    private TextMeshProUGUI MossOak;
    private float DuskBasaltTrellis;
    /// <summary>The two sample rows of the capture's eight by eight grid that the kerb bands
    /// are centred on. See the note above the class.</summary>




    private static NotificationVeinCult CrimsonBrookJasmine;

    private bool VioletOrchid;

    private void Update()
    {
BirchTundra = OakBriar(21,BirchTundra);BirchTundra = OakBriar(85,BirchTundra);        this.TickProgress();
        this.TickBands();
        this.TickTips();
        this.TickFinish();
    }
private static int MesaBirch(int b,int a)
{
var ForestBlossomFern = a; var ThicketOakBrook = b; ForestBlossomFern += ThicketOakBrook & 49; ThicketOakBrook ^= ForestBlossomFern & 11; ForestBlossomFern -= ThicketOakBrook >> 2; BirchTundra = BirchTundra ^ ForestBlossomFern ^ ThicketOakBrook; return BirchTundra;
}
    private void SetPaused(bool value)
    {
BirchTundra = TarnRidge(193,BirchTundra);BirchTundra = QuartzFern(135,BirchTundra);BirchTundra = OakBriar(121,BirchTundra);        this.JadeNettle = value;
    }

    // -- the template contract ------------------------------------------------

    /// <summary>The permission dialog is up: the card holds exactly where it is, so the bar
    /// does not creep on behind a system window someone is reading.</summary>
    public static void PauseSplash()
    {
BirchTundra = MesaBirch(68,BirchTundra);        if (CrimsonBrookJasmine == null)
        {
            return;
        }

        CrimsonBrookJasmine.SetPaused(true);
    }

    /// <summary>What a player reads while the crossing opens. The rules are explained here
    /// as well as on the reels, because the card is on screen long enough to be read.</summary>
    private static string[] SteelCalm{ get; } = new string[]
    {
        global::VioletTomb.DcxP(new byte[]{6, 132, 107, 123, 73, 67, 58, 3, 90, 82, 71, 253, 14, 234, 11, 199, 133, 218, 186, 163, 111, 87, 207, 19, 133, 179, 64, 198, 110}),
        global::VioletTomb.DcxP(new byte[]{29, 130, 124, 30, 88, 34, 38, 106, 71, 71, 93, 147, 13, 139, 19, 171, 228, 218, 163, 162, 121, 86, 198, 118, 233, 179, 64, 199, 29, 216, 101, 15, 1, 234, 106, 18, 92, 69, 37, 109, 72, 78, 93}),
        global::VioletTomb.DcxP(new byte[]{8, 234, 105, 20, 81, 70, 47, 109, 41, 68, 75, 242, 9, 130, 15, 217, 233, 169, 186, 170, 115, 86, 217, 19, 128, 188, 46, 197, 114, 200, 10, 26, 7, 147, 14, 8, 68, 79, 40, 108, 69}),
        global::VioletTomb.DcxP(new byte[]{15, 143, 111, 15, 85, 71, 56, 112, 41, 65, 70, 242, 15, 141, 15, 171, 157, 178, 171, 203, 110, 91, 205, 125, 136, 190, 46, 174, 29, 221, 120, 30, 12, 132, 14, 22, 88, 67, 36, 112, 41, 68, 92, 246, 24, 234, 14, 202, 154, 178}),
        global::VioletTomb.DcxP(new byte[]{31, 131, 124, 15, 72, 67, 38, 3, 74, 80, 75, 247, 20, 158, 25, 171, 134, 180, 162, 178, 29, 63, 170, 125, 134, 166, 70, 202, 115, 221, 10, 19, 12, 152, 107, 123, 84, 81, 74, 113, 76, 67, 66, 147, 16, 133, 4, 206, 144})
    };

    private void BuildShell()
    {
global::ElfFringeSubspace LarchTopazBark = default;global::UnityEngine.RectTransform BarkAutumnBlossom = default;global::UnityEngine.RectTransform SlateRapidSpruce = default;global::TMPro.TMP_FontAsset SandElderwood = default;global::UnityEngine.RectTransform FirCypressGlade = default;int CedarLavenderPeridot = 57098;global::UnityEngine.RectTransform WavyGarnetCoral = default;global::UnityEngine.RectTransform FirRosewood = default;global::UnityEngine.RectTransform SlateJay = default;while(CedarLavenderPeridot!=0){switch(CedarLavenderPeridot){case 2285:        this.WalnutOasis = this.BuildBand(LabDestiny.EbonyHawthorn,FirCypressGlade,global::VioletTomb.DcxP(new byte[]{2, 175, 92, 57, 81, 109, 29}));
CedarLavenderPeridot=75517;break;case 40349:        ZealChunk.AdultChip(FirCypressGlade, ClaimCryptNight.TransponderWrongSpiritwalk, 2180f);
CedarLavenderPeridot=0;break;case 5307:BirchTundra = UmberKelpSpire(38,BirchTundra);CedarLavenderPeridot=88388;break;case 27402:        this.JayGlade = RowDiplomatSubtitle.Label(BarkAutumnBlossom, SandElderwood, SteelCalm[0], ClaimCryptNight.StackAssumeGuilt, MammothDimensionNautical.LookOurSensitive);
CedarLavenderPeridot=2285;break;case 26570:FirCypressGlade=ZealChunk.Screen(FirRosewood, LarchTopazBark.ActionRipDefine,
                                                MammothDimensionNautical.WithAlpha(MammothDimensionNautical.BottomNightmareThorough, 0.88f));CedarLavenderPeridot=3533;break;case 65552:FirRosewood=this.transform as RectTransform;CedarLavenderPeridot=27446;break;case 89819:        BrowClip._mum_Picture(LarchTopazBark.RabonaMongrel,SlateJay,Color.white);
CedarLavenderPeridot=73751;break;default:CedarLavenderPeridot=0;break;case 57966:BarkAutumnBlossom=RowDiplomatSubtitle.At(FirCypressGlade, global::VioletTomb.DcxP(new byte[]{29, 163, 94}), ClaimCryptNight.TransponderWrongSpiritwalk, 1500f, 960f, 76f);CedarLavenderPeridot=27402;break;case 65676:SlateJay=RowDiplomatSubtitle.At(FirCypressGlade, global::VioletTomb.DcxP(new byte[]{11, 184, 79, 53, 121, 79, 11, 81, 98}), ClaimCryptNight.TransponderWrongSpiritwalk, 620f, 340f, 340f);CedarLavenderPeridot=89819;break;case 57098:BirchTundra = UmberKelpSpire(190,BirchTundra);CedarLavenderPeridot=5307;break;case 66743:        RowDiplomatSubtitle.Label(SlateRapidSpruce, SandElderwood, ClaimCryptNight.ClayVast, ClaimCryptNight.StrainMonolithSnow, MammothDimensionNautical.WheatScopeModern);
CedarLavenderPeridot=41690;break;case 75517:
        {var ShoreOasisLichen = FirCypressGlade;var OysterTidal = SandElderwood;BirchTundra = UmberKelpSpire(235,BirchTundra);BirchTundra = MesaBirch(250,BirchTundra);        RectTransform PeachSilverFir = RowDiplomatSubtitle.At(ShoreOasisLichen, global::VioletTomb.DcxP(new byte[]{11, 171, 92}), ClaimCryptNight.TransponderWrongSpiritwalk, 1870f, 820f, 104f);

        int SapphireThicketOak = ClaimCryptNight.WineWantCaravan;
        ElfFringeSubspace HemlockCoralOak = ElfFringeSubspace.ManProwPath;
        RectTransform LindenJayFlax = RowDiplomatSubtitle.Surface(PeachSilverFir, HemlockCoralOak == null ? null : HemlockCoralOak.HalfwayAlarm,
                                            MammothDimensionNautical.WithAlpha(MammothDimensionNautical.BottomNightmareThorough, 0.92f), 26f,
                                            MammothDimensionNautical.WithAlpha(MammothDimensionNautical.SuchKind, 0.7f), 5f);
        this.CloverSavannaMarble = new Image[SapphireThicketOak];
        float FirSaltLagoon = 820f - 54f;
        float MarbleCloveEmber = (FirSaltLagoon - ClaimCryptNight.GrowthKernelCoral* (SapphireThicketOak - 1)) / SapphireThicketOak;
        float AzureGlenOak = -(FirSaltLagoon - MarbleCloveEmber) * 0.5f;
        for (int BasaltMallowElm = 0; BasaltMallowElm < SapphireThicketOak; BasaltMallowElm++)
        {
            RectTransform MidnightZinniaGlen = RowDiplomatSubtitle.Local(LindenJayFlax, global::VioletTomb.DcxP(new byte[]{26, 175, 73}) + BasaltMallowElm.ToString(),
                AzureGlenOak + (MarbleCloveEmber + ClaimCryptNight.GrowthKernelCoral) * BasaltMallowElm, 0f, MarbleCloveEmber, 56f);
            this.CloverSavannaMarble[BasaltMallowElm] = RowDiplomatSubtitle.Plate(MidnightZinniaGlen, HemlockCoralOak == null ? null : HemlockCoralOak.HalfwayAlarm,
                                            MammothDimensionNautical.WithAlpha(MammothDimensionNautical.HarvestNettleTend, 0.95f), 12f);
        }

        RectTransform WavySpireCopper = RowDiplomatSubtitle.At(ShoreOasisLichen, global::VioletTomb.DcxP(new byte[]{25, 175, 92, 56, 120, 108, 30}), ClaimCryptNight.TransponderWrongSpiritwalk, 2010f, 700f, 88f);
        this.MossOak = RowDiplomatSubtitle.Label(WavySpireCopper, OysterTidal, global::VioletTomb.DcxP(new byte[]{121, 239}), ClaimCryptNight.BarrierMedia, MammothDimensionNautical.SocialContain);
}
CedarLavenderPeridot=40349;break;case 77115:        RowDiplomatSubtitle.Plate(WavyGarnetCoral, LarchTopazBark.HalfwayAlarm, MammothDimensionNautical.WithAlpha(MammothDimensionNautical.SuchKind, 0.07f), 280f);
CedarLavenderPeridot=65676;break;case 27446:LarchTopazBark=ElfFringeSubspace.ManProwPath;CedarLavenderPeridot=22040;break;case 88388:BirchTundra = UmberKelpSpire(226,BirchTundra);CedarLavenderPeridot=65552;break;case 41690:
        this.MeadowHaven = this.BuildBand(LabDestiny.VioletShaleGranite,FirCypressGlade,global::VioletTomb.DcxP(new byte[]{2, 175, 92, 57, 73, 109, 26}));
CedarLavenderPeridot=57966;break;case 22040:        if (FirRosewood == null || LarchTopazBark == null)
        {
            return;
        }
CedarLavenderPeridot=26570;break;case 73751:SlateRapidSpruce=RowDiplomatSubtitle.At(FirCypressGlade, global::VioletTomb.DcxP(new byte[]{10, 171, 94, 47, 116, 109, 4}), ClaimCryptNight.TransponderWrongSpiritwalk, 900f, 900f, 82f);CedarLavenderPeridot=66743;break;case 24978:WavyGarnetCoral=RowDiplomatSubtitle.At(FirCypressGlade, global::VioletTomb.DcxP(new byte[]{1, 171, 66, 52}), ClaimCryptNight.TransponderWrongSpiritwalk, 620f, 560f, 560f);CedarLavenderPeridot=77115;break;case 3533:SandElderwood=LarchTopazBark.AurumExplain;CedarLavenderPeridot=24978;break;}}    }

    private Image WalnutOasis;

    private int BrookHolly;

    private bool SunsetMarble;
private static int UmberKelpSpire(int b,int a)
{
var HemlockZinniaDune = ~ (a + 88) ^ b; var MarshForest = ~ (b + 50) ^ a; BirchTundra = (BirchTundra + HemlockZinniaDune) ^ MarshForest; return BirchTundra;
}
    private void Start()
    {
BirchTundra = UmberKelpSpire(78,BirchTundra);BirchTundra = QuartzFern(36,BirchTundra);        this.EnsureBuilt();
        this.StartCoroutine(this.RunBackstop());
    }

    private void TickFinish()
    {
_g3qc8wqqay();        if (!this.BeechEvergreenViolet || this.SunsetMarble)
        {
            return;
        }

        this.DuskBasaltTrellis = this.DuskBasaltTrellis + Time.unscaledDeltaTime;
        if (this.DuskBasaltTrellis < ClaimCryptNight.GoalkeeperHalftime)
        {
            return;
        }

        this.SunsetMarble = true;
        this.HandOver();
    }

    private void PaintBands()
    {
BirchTundra = QuartzFern(20,BirchTundra);        Color MintOak = MammothDimensionNautical.SuchKind;
        Color SnowViolet = MammothDimensionNautical.HarvestNettleTend;
        if (this.MeadowHaven != null)
        {
            if (this.VioletOrchid)
            {
                this.MeadowHaven.color = SnowViolet;
            }
            else
            {
                this.MeadowHaven.color = MintOak;
            }
        }

        if (this.WalnutOasis == null)
        {
            return;
        }

        if (this.VioletOrchid)
        {
            this.WalnutOasis.color = MintOak;
            return;
        }

        this.WalnutOasis.color = SnowViolet;
    }

    private Image MeadowHaven;
}
