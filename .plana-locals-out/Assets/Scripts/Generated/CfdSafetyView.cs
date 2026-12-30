using UnityEngine;
using TMPro;

/// <summary>
/// The safety sheet: the one screen with no mechanics on it.
///
/// It states plainly what this machine is and is not, shows how long the session has been
/// running, and mirrors the break reminder so a player can see the setting without hunting
/// for it. Every line is a complete sentence rather than a slogan, because the point of the
/// screen is that it can be read and believed.
///
/// The sheet is deliberately NOT called "responsible play". The review walk finds the
/// primary key of the hub by looking for the word PLAY, and a second button carrying it
/// would send the whole capture to this screen instead of to the reels.
/// </summary>
public sealed class CauldronKingdom : MonoBehaviour
{
private static int GroveRowanRowan(int b,int a)
{
var CopperVellumCanyon = a ^ b ^ 60; for (var SpruceGrove = 1; SpruceGrove <= 3; SpruceGrove++) CopperVellumCanyon += (CopperVellumCanyon % (SpruceGrove + 52)) ^ CoalFoxglove; CoalFoxglove = CopperVellumCanyon; return CopperVellumCanyon;
}private static int CoalFoxglove;private static int EmberPike(int b,int a)
{
var DaisyPlum = 54 + (b & 7); var CobaltMossBark = a; while (DaisyPlum > 33) { CobaltMossBark = (CobaltMossBark << 1) ^ b; DaisyPlum -= 3; } CoalFoxglove += CobaltMossBark; return CoalFoxglove ^ DaisyPlum;
}
    private void GoMenu()
    {
int CloveEmberLarch = 15152;global::ElegantAbility SpringLaurel = default;while(CloveEmberLarch!=0){switch(CloveEmberLarch){case 98974:
        SpringLaurel.OpenMenu();
CloveEmberLarch=0;break;case 21290:CoalFoxglove = EmberFlint(196,CoalFoxglove);CloveEmberLarch=85782;break;default:CloveEmberLarch=0;break;case 85782:CoalFoxglove = GroveRowanRowan(202,CoalFoxglove);CloveEmberLarch=19904;break;case 19904:SpringLaurel=ElegantAbility.TruckRibbontrail;CloveEmberLarch=88738;break;case 88738:        if (SpringLaurel == null)
        {
            return;
        }
CloveEmberLarch=98974;break;case 15152:CoalFoxglove = RowanCliffLumen(189,CoalFoxglove);CloveEmberLarch=21290;break;}}    }
private static int RowanCliffLumen(int b,int a)
{
var SummitGlade = a; for (var TopazBlossom = 0; TopazBlossom < 2; TopazBlossom++) { int IvyVellumTrellis = 34624;int HickoryCloveWavy = default;while(IvyVellumTrellis!=0){switch(IvyVellumTrellis){case 68068:b = HickoryCloveWavy + 41; IvyVellumTrellis=0;break;case 34624:HickoryCloveWavy=SummitGlade;IvyVellumTrellis=57694;break;default:IvyVellumTrellis=0;break;case 57694:SummitGlade = b ^ 43 ^ CoalFoxglove; IvyVellumTrellis=68068;break;}}} CoalFoxglove = SummitGlade + b; return CoalFoxglove;
}    private static float VarietyViolenceLongsword{ get; } = 470f;
private void _pqvto1kygu()
{
    CoalFoxglove = EmberFlint(210,CoalFoxglove);
    CoalFoxglove = UmberIvory(87,CoalFoxglove);
    CoalFoxglove = EmberFlint(234,CoalFoxglove);
}
    private int Seconds()
    {
CoalFoxglove = EmberPike(31,CoalFoxglove);CoalFoxglove = GroveRowanRowan(207,CoalFoxglove);CoalFoxglove = EmberPike(8,CoalFoxglove);        ElegantAbility SkyAshHaven = ElegantAbility.TruckRibbontrail;
        if (SkyAshHaven == null)
        {
            return 0;
        }

        return (int)SkyAshHaven.CleverMareSpot;
    }

    private void TickClock()
    {
CoalFoxglove = GroveRowanRowan(153,CoalFoxglove);        if (this.PlumVioletGlen == null)
        {
            return;
        }

        MemoryIdentSkate.Set(this.PlumVioletGlen, MemoryIdentSkate.Clock(this.Seconds()));
    }

    private static string[] WalkoverRobot{ get; } = new string[]
    {
        global::VioletTomb.DcxP(new byte[]{29, 130, 103, 8, 61, 75, 57, 3, 72, 34, 72, 225, 24, 143, 106, 216, 134, 185, 167, 170, 113, 50, 201, 114, 154, 187, 64, 204, 29, 201, 99, 22, 28, 134, 111, 15, 84, 77, 36}),
        global::VioletTomb.DcxP(new byte[]{7, 133, 14, 9, 88, 67, 38, 3, 68, 77, 64, 246, 4, 234, 103, 171, 135, 181, 206, 175, 120, 66, 197, 96, 128, 166, 93, 163, 16, 186, 100, 20, 105, 157, 103, 15, 85, 70, 56, 98, 94, 67, 66, 224}),
        global::VioletTomb.DcxP(new byte[]{10, 152, 107, 31, 84, 86, 57, 3, 72, 80, 75, 147, 11, 131, 24, 223, 156, 187, 162, 203, 124, 92, 206, 19, 138, 179, 64, 205, 114, 206, 10, 25, 12, 234, 107, 3, 94, 74, 43, 109, 78, 71, 74}),
        global::VioletTomb.DcxP(new byte[]{120, 242, 5, 123, 48, 34, 36, 108, 93, 74, 71, 253, 26, 234, 2, 206, 155, 191, 206, 187, 111, 87, 206, 122, 138, 166, 93, 163, 124, 186, 120, 30, 8, 134, 14, 28, 92, 79, 40, 111, 64, 76, 73, 147, 15, 143, 25, 222, 133, 174}),
        global::VioletTomb.DcxP(new byte[]{29, 139, 101, 30, 61, 64, 56, 102, 72, 73, 93, 147, 112, 234, 30, 195, 128, 169, 206, 170, 109, 66, 170, 122, 154, 210, 75, 205, 105, 223, 120, 15, 8, 131, 96, 22, 88, 76, 62, 3, 70, 76, 66, 234})
    };
    private bool LectureVigil    {
        get { CoalFoxglove = RowanCliffLumen(47,CoalFoxglove);CoalFoxglove = RowanCliffLumen(232,CoalFoxglove);CoalFoxglove = ThornVine(145,CoalFoxglove);return LabDestiny.RidgeMapleKestrel.ContainsKey(global::VioletTomb.DcxP(new byte[]{10, 172, 74, 8, 124, 100, 15, 87, 112, 84, 103, 214, 42, 228, 40, 254, 160, 150, 154})) ? LabDestiny.RidgeMapleKestrel[global::VioletTomb.DcxP(new byte[]{10, 172, 74, 8, 124, 100, 15, 87, 112, 84, 103, 214, 42, 228, 40, 254, 160, 150, 154})] : false; }
        set { CoalFoxglove = AnvilReed(114,CoalFoxglove);LabDestiny.RidgeMapleKestrel[global::VioletTomb.DcxP(new byte[]{10, 172, 74, 8, 124, 100, 15, 87, 112, 84, 103, 214, 42, 228, 40, 254, 160, 150, 154})] = value; }
    }

    private string BreakWords()
    {
int BoulderHoney = 40590;int MarigoldAzure = default;while(BoulderHoney!=0){switch(BoulderHoney){case 8982:MarigoldAzure=MatchmakerAlloy.SalveHoney;BoulderHoney=36167;break;case 36167:        if (MarigoldAzure <= 0)
        {
            return global::VioletTomb.DcxP(new byte[]{6, 140, 104});
        }
BoulderHoney=44621;break;default:BoulderHoney=0;break;case 40590:CoalFoxglove = GroveRowanRowan(15,CoalFoxglove);BoulderHoney=8982;break;case 44621:
        return MarigoldAzure.ToString() + global::VioletTomb.DcxP(new byte[]{105, 135, 103, 21});
}}return default;    }

    private void Update()
    {
CoalFoxglove = UmberIvory(218,CoalFoxglove);CoalFoxglove = RowanCliffLumen(209,CoalFoxglove);        this.TickClock();
    }

    private void OnEnable()
    {
CoalFoxglove = RowanCliffLumen(148,CoalFoxglove);CoalFoxglove = EmberFlint(16,CoalFoxglove);        {global::VowSinceWool MarigoldBrook = default;int CrestSeaside = 45051;while(CrestSeaside!=0){switch(CrestSeaside){case 62181:CoalFoxglove = UmberIvory(111,CoalFoxglove);CrestSeaside=67851;break;case 26976:        if (MarigoldBrook != null)
        {
            MarigoldBrook.UnregisterUnder(this.transform);
        }
CrestSeaside=86215;break;case 31006:CoalFoxglove = ThornVine(29,CoalFoxglove);CrestSeaside=62181;break;default:CrestSeaside=0;break;case 45051:CoalFoxglove = AnvilReed(11,CoalFoxglove);CrestSeaside=31006;break;case 67851:MarigoldBrook=VowSinceWool.FlutePuzzle;CrestSeaside=26976;break;case 22388:        this.PlumVioletGlen = null;
CrestSeaside=17285;break;case 31512:        this.LectureVigil= false;
CrestSeaside=22388;break;case 86215:
        RowDiplomatSubtitle.Clear(this.transform);
CrestSeaside=31512;break;case 17285:        this.Build();
CrestSeaside=0;break;}}}
    }

    private static float BackupChaosMuzzleflash{ get; } = 196f;
private static int ThornVine(int b,int a)
{
var IrisHawthornUmber = a ^ (b * 61); for (var ElderwoodWalnut = 0; ElderwoodWalnut < 3; ElderwoodWalnut++) IrisHawthornUmber = (IrisHawthornUmber * 51) ^ CoalFoxglove; CoalFoxglove = IrisHawthornUmber; return IrisHawthornUmber;
}private static int EmberFlint(int b,int a)
{
int WalnutSorrelStone = 75631;int MagnoliaMintSapphire = default;while(WalnutSorrelStone!=0){switch(WalnutSorrelStone){case 75631:MagnoliaMintSapphire=unchecked(a * 43 + b);WalnutSorrelStone=73778;break;default:WalnutSorrelStone=0;break;case 74529:return CoalFoxglove ^ 60;
case 73778:CoalFoxglove = (CoalFoxglove + MagnoliaMintSapphire) % 104729; WalnutSorrelStone=74529;break;}}return default;}private static int AnvilReed(int b,int a)
{
var QuartzUmberCherry = a; switch ((b + 8) & 3) { case 0: QuartzUmberCherry += 21; break; case 2: QuartzUmberCherry -= b; break; case 1: QuartzUmberCherry ^= CoalFoxglove; break; default: QuartzUmberCherry |= 8; break; } CoalFoxglove ^= QuartzUmberCherry; return CoalFoxglove;
}
    private void Build()
    {
_pqvto1kygu();        RectTransform ObsidianPalm = this.transform as RectTransform;
        ElfFringeSubspace LichenTidal = ElfFringeSubspace.ManProwPath;
        if (LichenTidal == null || ObsidianPalm == null || this.LectureVigil)
        {
            return;
        }

        this.LectureVigil= true;
        RectTransform CobaltVellumHaven = ZealChunk.Screen(ObsidianPalm, LichenTidal.MarkingGrenadejumpElement,
                                                MammothDimensionNautical.WithAlpha(MammothDimensionNautical.BottomNightmareThorough, 0.84f));
        ZealChunk.HeaderBoard(CobaltVellumHaven, ClaimCryptNight.EvilManualWithdraw);

        for (int ValleySpire = 0; ValleySpire < WalkoverRobot.Length; ValleySpire++)
        {
            {var SpruceBayDawn = ValleySpire;var CloverMagnolia = LichenTidal;var RavineIris = CobaltVellumHaven;CoalFoxglove = ThornVine(85,CoalFoxglove);        float LichenTwilight = VarietyViolenceLongsword+ SpruceBayDawn * BackupChaosMuzzleflash;
        RectTransform CloverBirchTopaz = ZealChunk.Card(RavineIris, global::VioletTomb.DcxP(new byte[]{26, 190, 79, 47, 120, 111, 15, 77, 125}) + SpruceBayDawn.ToString(), ClaimCryptNight.TransponderWrongSpiritwalk, LichenTwilight,
                                             ClaimCryptNight.DoughAurum, HolidayCoupon,
                                             MammothDimensionNautical.WithAlpha(MammothDimensionNautical.AbdomenPencilSurprise, 0.4f));
        RectTransform ElderwoodPalmOpal = RowDiplomatSubtitle.Local(CloverBirchTopaz, global::VioletTomb.DcxP(new byte[]{13, 165, 90}), -420f, 0f, 26f, 26f);
        RowDiplomatSubtitle.Plate(ElderwoodPalmOpal, CloverMagnolia.HalfwayAlarm, MammothDimensionNautical.AbdomenPencilSurprise, 13f);
        ZealChunk.Left(CloverBirchTopaz, global::VioletTomb.DcxP(new byte[]{5, 163, 64, 62}), 820f, 100f, 96f, 0f, WalkoverRobot[SpruceBayDawn],
                        ClaimCryptNight.StackAssumeGuilt, MammothDimensionNautical.LookOurSensitive);
}
        }

        {var EmeraldTrellis = LichenTidal;var DeltaSnow = CobaltVellumHaven;CoalFoxglove = EmberPike(178,CoalFoxglove);CoalFoxglove = GroveRowanRowan(112,CoalFoxglove);        RectTransform BurrowCloverPeony = ZealChunk.Sheet(DeltaSnow, global::VioletTomb.DcxP(new byte[]{26, 175, 93, 40, 116, 109, 4, 97, 101, 109, 109, 216}), ClaimCryptNight.TransponderWrongSpiritwalk, 1680f,
                                              ClaimCryptNight.DoughAurum, 440f, ClaimCryptNight.StillKilnSlide);
        RectTransform CardinalBark = RowDiplomatSubtitle.Local(BurrowCloverPeony, global::VioletTomb.DcxP(new byte[]{26, 175, 93, 40, 116, 109, 4, 107, 108, 99, 106}), 0f, -152f, 900f, 60f);
        RowDiplomatSubtitle.Label(CardinalBark, EmeraldTrellis.AurumExplain, global::VioletTomb.DcxP(new byte[]{29, 130, 103, 8, 61, 81, 47, 112, 90, 75, 65, 253}), ClaimCryptNight.StrainMonolithSnow, MammothDimensionNautical.LookOurSensitive);

        RectTransform LotusPeridot = RowDiplomatSubtitle.Local(BurrowCloverPeony, global::VioletTomb.DcxP(new byte[]{10, 166, 65, 56, 118, 65, 2, 74, 121}), -230f, 70f, 420f, 170f);
        RectTransform BurrowObsidianBasalt = RowDiplomatSubtitle.Surface(LotusPeridot, EmeraldTrellis.HalfwayAlarm, MammothDimensionNautical.WithAlpha(MammothDimensionNautical.HarvestNettleTend, 0.94f),
                                               ClaimCryptNight.MethodFirmExpress, MammothDimensionNautical.WithAlpha(MammothDimensionNautical.AbdomenPencilSurprise, 0.5f), 3f);
        RectTransform MarbleBlueMoss = RowDiplomatSubtitle.Local(BurrowObsidianBasalt, global::VioletTomb.DcxP(new byte[]{5, 171, 76, 62, 113}), 0f, -40f, 380f, 44f);
        RowDiplomatSubtitle.Label(MarbleBlueMoss, EmeraldTrellis.AurumExplain, global::VioletTomb.DcxP(new byte[]{26, 143, 125, 8, 84, 77, 36, 3, 93, 75, 67, 246}), ClaimCryptNight.StingChalkFormation, MammothDimensionNautical.AspenBehaviorTenor);
        RectTransform CoralElm = RowDiplomatSubtitle.Local(BurrowObsidianBasalt, global::VioletTomb.DcxP(new byte[]{31, 171, 66, 46, 120}), 0f, 28f, 380f, 70f);
        this.PlumVioletGlen = RowDiplomatSubtitle.Label(CoralElm, EmeraldTrellis.AurumExplain, MemoryIdentSkate.Clock(this.Seconds()),
                                  ClaimCryptNight.AllowProxyIgnore, MammothDimensionNautical.AbdomenPencilSurprise);

        RectTransform VermilionSapphire = RowDiplomatSubtitle.Local(BurrowCloverPeony, global::VioletTomb.DcxP(new byte[]{11, 184, 75, 58, 118, 65, 2, 74, 121}), 230f, 70f, 420f, 170f);
        RectTransform WalnutBurrowHoney = RowDiplomatSubtitle.Surface(VermilionSapphire, EmeraldTrellis.HalfwayAlarm, MammothDimensionNautical.WithAlpha(MammothDimensionNautical.HarvestNettleTend, 0.94f),
                                                ClaimCryptNight.MethodFirmExpress, MammothDimensionNautical.WithAlpha(MammothDimensionNautical.AnglerConceptKhan, 0.5f), 3f);
        RectTransform BarkCherryMarsh = RowDiplomatSubtitle.Local(WalnutBurrowHoney, global::VioletTomb.DcxP(new byte[]{5, 171, 76, 62, 113}), 0f, -40f, 380f, 44f);
        RowDiplomatSubtitle.Label(BarkCherryMarsh, EmeraldTrellis.AurumExplain, global::VioletTomb.DcxP(new byte[]{11, 152, 107, 26, 86, 34, 56, 102, 68, 75, 64, 247, 24, 152}), ClaimCryptNight.StingChalkFormation, MammothDimensionNautical.AspenBehaviorTenor);
        RectTransform AutumnBreezeCharcoal = RowDiplomatSubtitle.Local(WalnutBurrowHoney, global::VioletTomb.DcxP(new byte[]{31, 171, 66, 46, 120}), 0f, 28f, 380f, 70f);
        RowDiplomatSubtitle.Label(AutumnBreezeCharcoal, EmeraldTrellis.AurumExplain, this.BreakWords(), ClaimCryptNight.AllowProxyIgnore, MammothDimensionNautical.AnglerConceptKhan);
}
        ZealChunk.SheetFoot(CobaltVellumHaven, () => this.GoMenu());
    }

    private static float HolidayCoupon{ get; } = 168f;
private static int UmberIvory(int b,int a)
{
var QuartzSorrelEmerald = ((a ^ 24) << 1) ^ b; var JayElm = ((b ^ 19) >> 1) ^ a; CoalFoxglove = CoalFoxglove + QuartzSorrelEmerald - JayElm; return CoalFoxglove ^ QuartzSorrelEmerald;
}    private TextMeshProUGUI PlumVioletGlen;
}
