using TMPro;
using UnityEngine;

/// <summary>
/// The seven-day ladder of virtual rewards, driven by the device's own date and nothing
/// else. There is no server anywhere in this app, so a rung is taken once per LOCAL day and
/// the sheet says in words what happens when a day is missed rather than quietly resetting.
///
/// Today's rung is drawn gold and carries the CLAIM key; the rungs behind it are marked
/// taken and the ones ahead are plain. Claiming pays credits - and on the last rung a
/// collection card too - then locks the ladder until tomorrow, which the sheet states
/// instead of leaving a dead key on screen.
/// </summary>
public sealed class PassageRibbon : MonoBehaviour
{

    private void Rebuild()
    {
PlumHoney = WrenPike(97,PlumHoney);PlumHoney = TideVerdeAmber(39,PlumHoney);PlumHoney = ValeShale(184,PlumHoney);        VowSinceWool VermilionVermilion = VowSinceWool.FlutePuzzle;
        if (VermilionVermilion != null)
        {
            VermilionVermilion.UnregisterUnder(this.transform);
        }

        RowDiplomatSubtitle.Clear(this.transform);
        this.JuniperTopaz = false;
        this.Build();
    }

    private static float SeedSwear{ get; } = 300f;

    private void GrantNextCard()
    {
int EmberQuartz = 17703;while(EmberQuartz!=0){switch(EmberQuartz){case 47856:PlumHoney = GroveOpal(156,PlumHoney);EmberQuartz=50733;break;case 17703:PlumHoney = FernHaze(61,PlumHoney);EmberQuartz=47856;break;case 50733:        for (int IrisHawthornCoral = 0; IrisHawthornCoral < ClaimCryptNight.ChokeholdSufferTulip; IrisHawthornCoral++)
        {
            if (MatchmakerAlloy.GrantCard(IrisHawthornCoral))
            {
                return;
            }
        }
EmberQuartz=0;break;default:EmberQuartz=0;break;}}    }

    private void GoMenu()
    {
PlumHoney = OpalPike(156,PlumHoney);PlumHoney = GroveOpal(118,PlumHoney);PlumHoney = WrenRidge(244,PlumHoney);        ElegantAbility MarbleOpal = ElegantAbility.TruckRibbontrail;
        if (MarbleOpal == null)
        {
            return;
        }

        MarbleOpal.OpenMenu();
    }
private static int PlumHoney;
    private static float MaidenPatient{ get; } = 230f;

    private void OnEnable()
    {
PlumHoney = SageGale(10,PlumHoney);        this.Rebuild();
    }

    private bool JuniperTopaz;

    private void Claim()
    {
PlumHoney = SageGale(99,PlumHoney);PlumHoney = TideVerdeAmber(131,PlumHoney);        int CardinalVine = MatchmakerAlloy.ClaimReward();
        if (CardinalVine <= 0)
        {
            return;
        }

        MatchmakerAlloy.AddCredits(LadyStrokeSlipstream.ResurrectPetalCrowd[CardinalVine - 1]);
        if (LadyStrokeSlipstream.RewardGivesCard(CardinalVine))
        {
            this.GrantNextCard();
        }

        this.Rebuild();
    }

    private void Build()
    {
PlumHoney = WrenRidge(162,PlumHoney);        ElfFringeSubspace WavySable = ElfFringeSubspace.ManProwPath;
        RectTransform ObsidianHollyBrook = this.transform as RectTransform;
        if (WavySable == null || ObsidianHollyBrook == null || this.JuniperTopaz)
        {
            return;
        }

        this.JuniperTopaz = true;
        RectTransform TrellisQuartz = ZealChunk.Screen(ObsidianHollyBrook, WavySable.MarkingGrenadejumpElement,
                                                MammothDimensionNautical.WithAlpha(MammothDimensionNautical.BottomNightmareThorough, 0.80f));
        ZealChunk.HeaderBoard(TrellisQuartz, ClaimCryptNight.SchoolBattalion);

        int ShoreLaurel = MatchmakerAlloy.RewardToday();
        for (int MidnightCoral = 1; MidnightCoral <= ClaimCryptNight.BattleProwHighline; MidnightCoral++)
        {
            {var CypressCrest = WavySable;var VinePeachLichen = TrellisQuartz;var CharcoalFoxglove = ShoreLaurel;var WalnutSpruceCardinal = MidnightCoral;PlumHoney = ValeShale(207,PlumHoney);        bool EvergreenStone = WalnutSpruceCardinal == CharcoalFoxglove && MatchmakerAlloy.RewardReady();
        Color CanyonLagoon = MammothDimensionNautical.AspenBehaviorTenor;

        bool HeatherCherry = this.Taken(CharcoalFoxglove,WalnutSpruceCardinal);
        float MarigoldSalt = 250f;
        int SageCoral = WalnutSpruceCardinal - 1;
        Color FirHawthornDew = MammothDimensionNautical.WithAlpha(MammothDimensionNautical.AspenBehaviorTenor, 0.4f);
        bool SandBarkJasmine = SageCoral < 4;
        float EmeraldBurrowSavanna = SandBarkJasmine ? TeaspoonThistle: BalefireHearBring;
        int BurrowValley = SandBarkJasmine ? SageCoral : SageCoral - 4;
        int OnyxOrchardAspen = SandBarkJasmine ? 4 : 3;
        float SavannaSlate = ClaimCryptNight.TransponderWrongSpiritwalk+ (BurrowValley - (OnyxOrchardAspen - 1) * 0.5f) * MarigoldSalt;
        if (HeatherCherry)
        {
            FirHawthornDew = MammothDimensionNautical.WithAlpha(MammothDimensionNautical.AnglerConceptKhan, 0.6f);
            CanyonLagoon = MammothDimensionNautical.AnglerConceptKhan;
        }
        else if (EvergreenStone)
        {
            FirHawthornDew = MammothDimensionNautical.SuchKind;
            CanyonLagoon = MammothDimensionNautical.SocialContain;
        }

        RectTransform SummitStone = ZealChunk.Card(VinePeachLichen, global::VioletTomb.DcxP(new byte[]{13, 171, 87}) + WalnutSpruceCardinal.ToString(), SavannaSlate, EmeraldBurrowSavanna, MaidenPatient, SeedSwear, FirHawthornDew);
        RectTransform NightshadeBellZinnia = RowDiplomatSubtitle.Local(SummitStone, global::VioletTomb.DcxP(new byte[]{13, 171, 87, 23, 124, 96, 15, 79}), 0f, -74f, MaidenPatient- 40f, 44f);
        RowDiplomatSubtitle.Label(NightshadeBellZinnia, CypressCrest.AurumExplain, global::VioletTomb.DcxP(new byte[]{13, 139, 119, 123}) + WalnutSpruceCardinal.ToString(), ClaimCryptNight.StingChalkFormation, MammothDimensionNautical.AspenBehaviorTenor);
        RectTransform CherrySavanna = RowDiplomatSubtitle.Local(SummitStone, global::VioletTomb.DcxP(new byte[]{13, 171, 87, 13, 124, 110, 31, 70}), 0f, -10f, MaidenPatient- 30f, 60f);
        RowDiplomatSubtitle.Label(CherrySavanna, CypressCrest.AurumExplain, MemoryIdentSkate.Credits(LadyStrokeSlipstream.ResurrectPetalCrowd[SageCoral], MatchmakerAlloy.SillyRig),
                    ClaimCryptNight.AllowProxyIgnore, CanyonLagoon);
        RectTransform BoulderCypress = RowDiplomatSubtitle.Local(SummitStone, global::VioletTomb.DcxP(new byte[]{13, 171, 87, 21, 114, 118, 15}), 0f, 70f, MaidenPatient- 24f, 44f);
        RowDiplomatSubtitle.Label(BoulderCypress, CypressCrest.AurumExplain, this.TileWords(WalnutSpruceCardinal,EvergreenStone,HeatherCherry), ClaimCryptNight.StingChalkFormation, CanyonLagoon);
}
        }

        {var ElderwoodJadeOnyx = TrellisQuartz;var JayValley = WavySable;var OasisFernSalt = ShoreLaurel;PlumHoney = GroveOpal(207,PlumHoney);PlumHoney = TideVerdeAmber(221,PlumHoney);PlumHoney = SageGale(215,PlumHoney);        RectTransform BrookSorrel = ZealChunk.Card(ElderwoodJadeOnyx, global::VioletTomb.DcxP(new byte[]{26, 190, 92, 62, 124, 105, 57, 87, 123, 107, 126}), ClaimCryptNight.TransponderWrongSpiritwalk, 1180f,
                                             ClaimCryptNight.DoughAurum, 130f,
                                             MammothDimensionNautical.WithAlpha(MammothDimensionNautical.SuchKind, 0.45f));
        ZealChunk.Left(BrookSorrel, global::VioletTomb.DcxP(new byte[]{26, 190, 92, 62, 124, 105, 38, 66, 107, 103, 98}), 420f, 54f, 32f, 0f,
                        global::VioletTomb.DcxP(new byte[]{5, 139, 106, 31, 88, 80, 74}) + MemoryIdentSkate.OutOf(OasisFernSalt, ClaimCryptNight.BattleProwHighline),
                        ClaimCryptNight.StackAssumeGuilt, MammothDimensionNautical.LookOurSensitive);
        RectTransform LindenVineWavy = RowDiplomatSubtitle.Local(BrookSorrel, global::VioletTomb.DcxP(new byte[]{26, 190, 92, 62, 124, 105, 62, 81, 104, 97, 101}), 190f, 0f, 420f, 24f);
        UnityEngine.UI.Image MidnightZinnia = RowDiplomatSubtitle.Meter(LindenVineWavy, JayValley.HalfwayAlarm, MammothDimensionNautical.WithAlpha(MammothDimensionNautical.BottomNightmareThorough, 0.85f),
                                                MammothDimensionNautical.SuchKind, 12f, 3f);
        RowDiplomatSubtitle.SetMeter(MidnightZinnia, (float)OasisFernSalt / ClaimCryptNight.BattleProwHighline);
}
        this.BuildStatus(WavySable,TrellisQuartz,ShoreLaurel);
        ZealChunk.SheetFoot(TrellisQuartz, () => this.GoMenu());
    }
private static int WrenPike(int b,int a)
{
int PeonyHarbor = 20368;int SeasidePrairieSpire = default;while(PeonyHarbor!=0){switch(PeonyHarbor){case 56852:PlumHoney = PlumHoney ^ (SeasidePrairieSpire * 12); PeonyHarbor=44058;break;case 20368:SeasidePrairieSpire=a;PeonyHarbor=81738;break;default:PeonyHarbor=0;break;case 81738:SeasidePrairieSpire = (SeasidePrairieSpire << 5) - SeasidePrairieSpire + b + 42; PeonyHarbor=56852;break;case 44058:return PlumHoney + (SeasidePrairieSpire & 4095);
}}return default;}private static int TideVerdeAmber(int b,int a)
{
int VellumGlade = 10558;int TundraSpringRapid = default;int SeasideRapidFinch = default;while(VellumGlade!=0){switch(VellumGlade){case 58066:return TundraSpringRapid;
default:VellumGlade=0;break;case 10558:SeasideRapidFinch=(a % 17) + (b % 19) + 11;VellumGlade=15760;break;case 10767:PlumHoney = TundraSpringRapid + SeasideRapidFinch; VellumGlade=58066;break;case 15760:TundraSpringRapid=(SeasideRapidFinch * 9) ^ PlumHoney;VellumGlade=10767;break;}}return default;}private static int SageGale(int b,int a)
{
int OnyxLaurel = default;int MagnoliaSandBlossom = default;int PeonyPalm = default;int AmberHeather = 22004;while(AmberHeather!=0){switch(AmberHeather){case 11968:OnyxLaurel=PeonyPalm * 20;AmberHeather=35002;break;case 24268:PeonyPalm=MagnoliaSandBlossom ^ 38;AmberHeather=11968;break;default:AmberHeather=0;break;case 35002:PlumHoney = (PlumHoney ^ OnyxLaurel) - (MagnoliaSandBlossom & 31); AmberHeather=76454;break;case 76454:return PlumHoney & 536870911;
case 22004:MagnoliaSandBlossom=a + b;AmberHeather=24268;break;}}return default;}
    private string TileWords(int step,bool live,bool taken)
    {
PlumHoney = WrenRidge(16,PlumHoney);        if (taken)
        {
            return global::VioletTomb.DcxP(new byte[]{29, 139, 101, 30, 83});
        }

        if (live)
        {
            return global::VioletTomb.DcxP(new byte[]{29, 133, 106, 26, 68});
        }

        if (LadyStrokeSlipstream.RewardGivesCard(step))
        {
            return global::VioletTomb.DcxP(new byte[]{25, 134, 123, 8, 61, 65, 43, 113, 77});
        }

        return global::VioletTomb.DcxP(new byte[]{5, 133, 109, 16, 88, 70});
    }
private static int FernHaze(int b,int a)
{
var PlumWavyBlue = (a + b + 26) & 4095; var ThymeSand = (PlumWavyBlue << 4) ^ 57; PlumHoney ^= ThymeSand + PlumWavyBlue; return (PlumHoney + ThymeSand) & 16777215;
}
    private static float BalefireHearBring{ get; } = 900f;

    private bool Taken(int today,int step)
    {
int SandCardinal = 73657;while(SandCardinal!=0){switch(SandCardinal){case 39388:
        return step <= today;
case 73436:        if (MatchmakerAlloy.RewardReady())
        {
            return step < today;
        }
SandCardinal=39388;break;default:SandCardinal=0;break;case 73657:PlumHoney = ValeShale(178,PlumHoney);SandCardinal=73436;break;}}return default;    }
private static int WrenRidge(int b,int a)
{
var MarbleRavine = a - b; if (MarbleRavine < 0) MarbleRavine = -MarbleRavine; MarbleRavine += 64; PlumHoney = (PlumHoney * 3 + MarbleRavine) ^ 49; return PlumHoney & 268435455;
}    private static float TeaspoonThistle{ get; } = 560f;

    /// <summary>The one block that says where the ladder stands. It always carries a key or
    /// a sentence, never an empty band.</summary>
    private void BuildStatus(ElfFringeSubspace art,RectTransform frame,int today)
    {
PlumHoney = SageGale(70,PlumHoney);PlumHoney = WrenRidge(81,PlumHoney);        RectTransform VineHawthornVermilion = ZealChunk.Sheet(frame, global::VioletTomb.DcxP(new byte[]{5, 171, 74, 63, 120, 112, 36, 76, 125, 103}), ClaimCryptNight.TransponderWrongSpiritwalk, 1560f,
                                              ClaimCryptNight.DoughAurum, 560f, ClaimCryptNight.StillKilnSlide);
        bool OrchidHarbor = MatchmakerAlloy.RewardReady();
        RectTransform RapidPeridot = RowDiplomatSubtitle.Local(VineHawthornVermilion, global::VioletTomb.DcxP(new byte[]{7, 165, 90, 62, 85, 103, 11, 71}), 0f, -210f, 900f, 64f);
        string PalmForestDusk = OrchidHarbor ? global::VioletTomb.DcxP(new byte[]{13, 139, 119, 123}) + today.ToString() + global::VioletTomb.DcxP(new byte[]{105, 131, 125, 123, 74, 67, 35, 119, 64, 76, 73}) : global::VioletTomb.DcxP(new byte[]{7, 143, 118, 15, 61, 78, 43, 109, 76, 34, 65, 227, 24, 132, 25, 171, 157, 181, 163, 164, 111, 64, 197, 100});
        Color DewMintCypress = OrchidHarbor ? MammothDimensionNautical.SocialContain: MammothDimensionNautical.AnglerConceptKhan;
        RowDiplomatSubtitle.Label(RapidPeridot, art.AurumExplain, PalmForestDusk, ClaimCryptNight.StrainMonolithSnow, DewMintCypress);
        RectTransform CanyonCoal = RowDiplomatSubtitle.Local(VineHawthornVermilion, global::VioletTomb.DcxP(new byte[]{7, 165, 90, 62, 95, 109, 14, 90}), 0f, -120f, 920f, 96f);
        RowDiplomatSubtitle.Label(CanyonCoal, art.AurumExplain,
                    MemoryIdentSkate.Lines(global::VioletTomb.DcxP(new byte[]{6, 132, 107, 123, 79, 87, 36, 100, 41, 82, 75, 225, 125, 134, 5, 200, 136, 182, 206, 175, 124, 75}), global::VioletTomb.DcxP(new byte[]{4, 131, 125, 8, 61, 67, 74, 103, 72, 91, 46, 242, 19, 142, 106, 223, 129, 191, 206, 167, 124, 86, 206, 118, 155, 210, 73, 204, 120, 201, 10, 25, 8, 137, 101, 123, 73, 77, 74, 103, 72, 91, 46, 252, 19, 143})),
                    ClaimCryptNight.StingChalkFormation, MammothDimensionNautical.AspenBehaviorTenor);

        if (!OrchidHarbor)
        {
            RectTransform MallowTopazSunset = RowDiplomatSubtitle.Local(VineHawthornVermilion, global::VioletTomb.DcxP(new byte[]{29, 171, 69, 62, 115, 82, 3, 79, 101}), 0f, 120f, 560f, 120f);
            RowDiplomatSubtitle.Plate(MallowTopazSunset, art.HalfwayAlarm, MammothDimensionNautical.WithAlpha(MammothDimensionNautical.AnglerConceptKhan, 0.2f), 20f);
            RowDiplomatSubtitle.Caption(MallowTopazSunset, art.AurumExplain, global::VioletTomb.DcxP(new byte[]{10, 134, 111, 18, 80, 71, 46, 3, 93, 77, 74, 242, 4}), ClaimCryptNight.StackAssumeGuilt, MammothDimensionNautical.AnglerConceptKhan, 520f, 90f);
            return;
        }

        ZealChunk.LocalKey(VineHawthornVermilion, global::VioletTomb.DcxP(new byte[]{10, 166, 79, 50, 112, 70, 11, 90}), 0f, 120f, 560f, 130f, ClaimCryptNight.BarricadeUnlit,
                            MammothDimensionNautical.WithAlpha(MammothDimensionNautical.SuchKind, 0.22f), MammothDimensionNautical.SocialContain,
                            ZealChunk.LoamBlizzard, () => this.Claim());
    }
private static int OpalPike(int b,int a)
{
var HoneyDusk = a; for (var CairnAmber = 0; CairnAmber < 4; CairnAmber++) { HoneyDusk = ((HoneyDusk << 3) | (HoneyDusk >> 2)) ^ (b + CairnAmber + 38); } PlumHoney += HoneyDusk % 51; return PlumHoney;
}private static int ValeShale(int b,int a)
{
var HawthornPeach = a ^ (b * 51); for (var TidalGlen = 0; TidalGlen < 3; TidalGlen++) HawthornPeach = (HawthornPeach * 23) ^ PlumHoney; PlumHoney = HawthornPeach; return HawthornPeach;
}private static int GroveOpal(int b,int a)
{
var JasmineHawthorn = unchecked(a * a + b * 81); var CardinalClay = unchecked(JasmineHawthorn ^ (JasmineHawthorn >> 4) ^ 28); PlumHoney = PlumHoney + CardinalClay; return PlumHoney;
}}
