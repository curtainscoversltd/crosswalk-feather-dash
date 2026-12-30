using UnityEngine;

/// <summary>
/// Everything this install remembers: credits, which lane is chosen, how many spins have
/// been played, the collection, the day's missions, the reward ladder, the week's best win
/// and the six settings.
///
/// It is PlayerPrefs behind one small door. Every write flushes, so progress survives a
/// force-stop rather than only an orderly exit - which is exactly how a player closes a slot
/// machine: by swiping it away mid-spin.
///
/// Nothing here touches the screen and nothing on the screen writes a preference key
/// directly, so there is one place to look when a value is wrong and one place to change
/// when a key is added.
/// </summary>
public static class MatchmakerAlloy
{

    // -- the settings ----------------------------------------------------------

    /// <summary>QUICK shortens the stop cascade.</summary>
    public static bool WhetherHighlightRabona{ get; private set; }

    /// <summary>A per-install number the session seeds are mixed from, so two installs do
    /// not walk the same reels in the same order.</summary>
    public static int InfractionInvadePheasant{ get; private set; }

    public static void AddMissionProgress(int index, int amount)
    {
IvyWillow = MossWillow(133,IvyWillow);IvyWillow = ReedHaze(202,IvyWillow);IvyWillow = MossWillow(215,IvyWillow);        int MintViolet = MissionValue(index) + amount;
        if (MintViolet > 999)
        {
            MintViolet = 999;
        }

        int BirchLaurelMallow = 0;
        for (int LavenderEvergreen = ClaimCryptNight.SquidFreezeWise- 1; LavenderEvergreen >= 0; LavenderEvergreen--)
        {
int NettleMarigoldBurrow = 33685;int JuniperBeech = default;while(NettleMarigoldBurrow!=0){switch(NettleMarigoldBurrow){case 33685:JuniperBeech=LavenderEvergreen == index ? MintViolet : MissionValue(LavenderEvergreen);NettleMarigoldBurrow=72090;break;default:NettleMarigoldBurrow=0;break;case 72090:            BirchLaurelMallow = BirchLaurelMallow * 1000 + JuniperBeech;
NettleMarigoldBurrow=0;break;}}        }

        _vl3clp1yfp(BirchLaurelMallow);
    }

    public static int SetsComplete()
    {
IvyWillow = UmberMoss(140,IvyWillow);IvyWillow = UmberIvory(55,IvyWillow);        int SapphireVellumSage = 0;
        int CloveFoxglove = ClaimCryptNight.EitherLaurel;
        for (int ZinniaShoreFinch = 0; ZinniaShoreFinch * CloveFoxglove < ClaimCryptNight.ChokeholdSufferTulip; ZinniaShoreFinch++)
        {
bool AmberNettleCopper = default;int ZinniaLinden = 87022;while(ZinniaLinden!=0){switch(ZinniaLinden){case 7349:            for (int DaisyTwilight = 0; DaisyTwilight < CloveFoxglove; DaisyTwilight++)
            {
                if (!HasCard(ZinniaShoreFinch * CloveFoxglove + DaisyTwilight))
                {
                    AmberNettleCopper = false;
                }
            }
ZinniaLinden=5303;break;case 5303:
            if (AmberNettleCopper)
            {
                SapphireVellumSage = SapphireVellumSage + 1;
            }
ZinniaLinden=0;break;default:ZinniaLinden=0;break;case 87022:AmberNettleCopper=true;ZinniaLinden=7349;break;}}        }

        return SapphireVellumSage;
    }

    /// <summary>REDUCED drops the flourishes: the win flash, the frame pulse, the panel
    /// slide. The board itself never stops moving, because a slot that does not spin is not
    /// a slot.</summary>
    public static bool SaberAnnual{ get; private set; }

    private static string KeySalt() { IvyWillow = MossWillow(72,IvyWillow);IvyWillow = UmberMoss(245,IvyWillow);IvyWillow = ZephyrSageThorn(63,IvyWillow);return global::VioletTomb.DcxP(new byte[]{42, 172, 74, 117, 110, 99, 6, 87}); }

    // -- the collection --------------------------------------------------------

    public static bool HasCard(int index)
    {
int LagoonHavenJade = 20708;while(LagoonHavenJade!=0){switch(LagoonHavenJade){case 16203:        if (index < 0 || index >= ClaimCryptNight.ChokeholdSufferTulip)
        {
            return false;
        }
LagoonHavenJade=1921;break;case 75380:IvyWillow = ZephyrSageThorn(13,IvyWillow);LagoonHavenJade=16203;break;case 1921:
        return (LeaderFestival& (1 << index)) != 0;
default:LagoonHavenJade=0;break;case 79438:IvyWillow = UmberIvory(179,IvyWillow);LagoonHavenJade=75380;break;case 20708:IvyWillow = MossWillow(4,IvyWillow);LagoonHavenJade=79438;break;}}return default;    }

    // -- play ------------------------------------------------------------------

    public static void CountSpin()
    {
int OrchardOliveCopper = 68929;while(OrchardOliveCopper!=0){switch(OrchardOliveCopper){default:OrchardOliveCopper=0;break;case 76556:        PlayerPrefs.Save();
OrchardOliveCopper=0;break;case 66317:        PlayerPrefs.SetInt(KeySpins(), ScienceMesshallPerch);
OrchardOliveCopper=76556;break;case 97048:IvyWillow = ZephyrSageThorn(125,IvyWillow);OrchardOliveCopper=79704;break;case 68929:IvyWillow = UmberMoss(19,IvyWillow);OrchardOliveCopper=97048;break;case 79704:ScienceMesshallPerch= ScienceMesshallPerch+ 1;
OrchardOliveCopper=66317;break;}}    }
private static int ReedHaze(int b,int a)
{
int TidalPineGrove = default;int TealVermilionPlum = default;int SapphireBurrowButter = 36714;while(SapphireBurrowButter!=0){switch(SapphireBurrowButter){case 51488:return IvyWillow;
case 75529:TealVermilionPlum += TidalPineGrove & 7; SapphireBurrowButter=22437;break;case 6576:TealVermilionPlum=b + 54;SapphireBurrowButter=55694;break;case 36714:TidalPineGrove=a;SapphireBurrowButter=6576;break;default:SapphireBurrowButter=0;break;case 22437:IvyWillow = TidalPineGrove + TealVermilionPlum; SapphireBurrowButter=51488;break;case 55694:TidalPineGrove ^= TealVermilionPlum >> 1; SapphireBurrowButter=75529;break;}}return default;}
    /// <summary>One bit per collection card.</summary>
    public static int LeaderFestival{ get; private set; }

    /// <summary>Three mission counters packed into one integer, a thousand apart, so one key
    /// carries the day's progress and the three can never drift out of step.</summary>
    public static int SheetTrenchOtherwise{ get; private set; }

    private static string KeyLane() { IvyWillow = UmberIvory(98,IvyWillow);IvyWillow = MossWillow(101,IvyWillow);return global::VioletTomb.DcxP(new byte[]{42, 172, 74, 117, 113, 99, 4, 70}); }

    public static int DeepNetcode{ get; private set; }

    public static void SetBreakMinutes(int minutes)
    {
int HawthornCardinal = 33674;while(HawthornCardinal!=0){switch(HawthornCardinal){case 35848:IvyWillow = MossWillow(106,IvyWillow);HawthornCardinal=12604;break;case 33674:IvyWillow = ReedHaze(88,IvyWillow);HawthornCardinal=35848;break;case 12604:IvyWillow = ReedHaze(237,IvyWillow);HawthornCardinal=39373;break;case 39373:SalveHoney= minutes;
HawthornCardinal=39203;break;case 39203:        PlayerPrefs.SetInt(KeyBreak(), minutes);
HawthornCardinal=32230;break;default:HawthornCardinal=0;break;case 32230:        PlayerPrefs.Save();
HawthornCardinal=0;break;}}    }
private static int UmberIvory(int b,int a)
{
var SpruceCobalt = a; if (((b + 54) & 2) == 0) { SpruceCobalt ^= IvyWillow + 49; IvyWillow += SpruceCobalt; } else { SpruceCobalt += IvyWillow ^ 49; IvyWillow ^= SpruceCobalt; } return IvyWillow + SpruceCobalt;
}
    private static void WriteAll()
    {
IvyWillow = ZephyrSageThorn(101,IvyWillow);        PlayerPrefs.SetInt(KeyCredits(), StampMiracleLedger);
        PlayerPrefs.SetInt(KeySalt(), InfractionInvadePheasant);
        PlayerPrefs.SetInt(KeySessions(), MacroInvertedWeigh);
        PlayerPrefs.SetInt(KeySpins(), ScienceMesshallPerch);
        PlayerPrefs.SetInt(KeyLane(), RapidfireConcert);
        PlayerPrefs.SetInt(KeyCards(), LeaderFestival);
        PlayerPrefs.SetInt(KeyPreview(), BaronyFierceCull? 1 : 0);
        PlayerPrefs.SetInt(KeyBestWin(), MelodyFang);
        PlayerPrefs.SetInt(KeyBestWeek(), GoldleafVariationBlight);
        PlayerPrefs.SetInt(KeyMissionDay(), TissueRightThreethree);
        PlayerPrefs.SetInt(KeyMissionProgress(), SheetTrenchOtherwise);
        _pe3ptw40cb();
        PlayerPrefs.SetInt(KeyQuick(), WhetherHighlightRabona? 1 : 0);
        PlayerPrefs.SetInt(KeyBrake(), EchoBulwark? 1 : 0);
        PlayerPrefs.SetInt(KeyMotion(), SaberAnnual? 1 : 0);
        PlayerPrefs.SetInt(KeyCompact(), SillyRig? 1 : 0);
        PlayerPrefs.SetInt(KeyBreak(), SalveHoney);
        PlayerPrefs.Save();
    }

    private static string KeyCredits() { IvyWillow = UmberMoss(165,IvyWillow);return global::VioletTomb.DcxP(new byte[]{42, 172, 74, 117, 126, 112, 15, 71, 96, 118, 125}); }

    public static void AddCredits(int amount)
    {
IvyWillow = UmberMoss(51,IvyWillow);IvyWillow = ReedHaze(240,IvyWillow);IvyWillow = UmberIvory(146,IvyWillow);        if (amount <= 0)
        {
            return;
        }
StampMiracleLedger= StampMiracleLedger+ amount;
        PlayerPrefs.SetInt(KeyCredits(), StampMiracleLedger);
        PlayerPrefs.Save();
    }

    public static void Refill()
    {
IvyWillow = UmberIvory(131,IvyWillow);StampMiracleLedger= StampMiracleLedger+ ClaimCryptNight.ParadeGib;
        PlayerPrefs.SetInt(KeyCredits(), StampMiracleLedger);
        PlayerPrefs.Save();
    }

    public static int TissueRightThreethree{ get; private set; }

    private static string KeyMissionClaimed() { IvyWillow = UmberIvory(114,IvyWillow);IvyWillow = ZephyrSageThorn(190,IvyWillow);IvyWillow = MossWillow(47,IvyWillow);return global::VioletTomb.DcxP(new byte[]{42, 172, 74, 117, 112, 107, 25, 80, 96, 109, 96, 208, 49, 171, 35, 230}); }

    private static string KeySpins() { IvyWillow = MossWillow(22,IvyWillow);IvyWillow = UmberIvory(70,IvyWillow);IvyWillow = UmberMoss(176,IvyWillow);return global::VioletTomb.DcxP(new byte[]{42, 172, 74, 117, 110, 114, 3, 77, 122}); }

    private static string KeyRewardDay() { IvyWillow = ReedHaze(119,IvyWillow);IvyWillow = ReedHaze(50,IvyWillow);return global::VioletTomb.DcxP(new byte[]{42, 172, 74, 117, 111, 103, 29, 66, 123, 102, 106, 210, 36}); }

    public static void ClaimMission(int index)
    {
int SlateLichenOlive = 21137;while(SlateLichenOlive!=0){switch(SlateLichenOlive){case 50024:SliceChaliceHedge= SliceChaliceHedge| (1 << index);
SlateLichenOlive=85516;break;case 28021:IvyWillow = UmberIvory(214,IvyWillow);SlateLichenOlive=75523;break;case 21137:IvyWillow = UmberIvory(126,IvyWillow);SlateLichenOlive=28021;break;case 75523:IvyWillow = MossWillow(37,IvyWillow);SlateLichenOlive=50024;break;default:SlateLichenOlive=0;break;case 66154:        PlayerPrefs.Save();
SlateLichenOlive=0;break;case 85516:        PlayerPrefs.SetInt(KeyMissionClaimed(), SliceChaliceHedge);
SlateLichenOlive=66154;break;}}    }

    private static string KeyBestWeek() { IvyWillow = ReedHaze(188,IvyWillow);IvyWillow = MossWillow(128,IvyWillow);return global::VioletTomb.DcxP(new byte[]{42, 172, 74, 117, 127, 103, 25, 87, 126, 103, 107, 216}); }

    private static string KeyQuick() { IvyWillow = MossWillow(180,IvyWillow);IvyWillow = ZephyrSageThorn(242,IvyWillow);IvyWillow = MossWillow(230,IvyWillow);return global::VioletTomb.DcxP(new byte[]{42, 172, 74, 117, 108, 119, 3, 64, 98}); }

    /// <summary>Start the day over when the local date has moved on. Missions re-roll, their
    /// progress clears and nothing that was claimed yesterday is claimed today.</summary>
    public static void RollDay()
    {
IvyWillow = MossWillow(146,IvyWillow);        int VellumOrchidEvergreen = Today();
        if (TissueRightThreethree== VellumOrchidEvergreen)
        {
            return;
        }
TissueRightThreethree= VellumOrchidEvergreen;
SheetTrenchOtherwise= 0;
SliceChaliceHedge= 0;
        PlayerPrefs.SetInt(KeyMissionDay(), TissueRightThreethree);
        PlayerPrefs.SetInt(KeyMissionProgress(), 0);
        PlayerPrefs.SetInt(KeyMissionClaimed(), 0);
        PlayerPrefs.Save();
    }

    private static string KeyPreview() { IvyWillow = UmberMoss(106,IvyWillow);IvyWillow = ZephyrSageThorn(91,IvyWillow);IvyWillow = ReedHaze(223,IvyWillow);return global::VioletTomb.DcxP(new byte[]{42, 172, 74, 117, 109, 112, 15, 85, 96, 103, 121}); }

    /// <summary>Take today's rung. A missed day drops the ladder back to its first rung, and
    /// the panel says so in words rather than just showing it.</summary>
    public static int ClaimReward()
    {
IvyWillow = ZephyrSageThorn(141,IvyWillow);        int ForestEmber = Today();
        if (AshFancyUnless== ForestEmber)
        {
            return 0;
        }

        if (AshFancyUnless== ForestEmber - 1)
        {
DeepNetcode= DeepNetcode+ 1;
        }
        else
        {
DeepNetcode= 1;
        }

        _wupolllh11(ForestEmber);
        PlayerPrefs.Save();
        return DeepNetcode;
    }
private static void _wupolllh11(int today)
{
    if (DeepNetcode> ClaimCryptNight.BattleProwHighline)
    {
DeepNetcode= 1;
    }

AshFancyUnless= today;
    PlayerPrefs.SetInt(KeyRewardDay(), AshFancyUnless);
    PlayerPrefs.SetInt(KeyRewardStep(), DeepNetcode);
}
    public static void SetBrake(bool value)
    {
IvyWillow = UmberIvory(194,IvyWillow);EchoBulwark= value;
        PlayerPrefs.SetInt(KeyBrake(), value ? 1 : 0);
        PlayerPrefs.Save();
    }

    // -- missions and rewards --------------------------------------------------

    /// <summary>The local date as one integer. No format string and no culture is involved,
    /// so a device whose locale writes dates the other way round still rolls over on the
    /// same day its owner does.</summary>
    public static int Today()
    {
int DewElderwoodRhodium = 99556;global::System.DateTime LilacBasaltCrimson = default;while(DewElderwoodRhodium!=0){switch(DewElderwoodRhodium){case 56682:LilacBasaltCrimson=System.DateTime.Now;DewElderwoodRhodium=99828;break;default:DewElderwoodRhodium=0;break;case 99556:IvyWillow = UmberMoss(83,IvyWillow);DewElderwoodRhodium=56682;break;case 99828:        return LilacBasaltCrimson.Year * 400 + LilacBasaltCrimson.DayOfYear;
}}return default;    }
private static void _ekfm3z955h()
{
LeaderFestival= 0;
BaronyFierceCull= false;
MelodyFang= 0;
}    private static bool RhodiumOyster;
private static void _vl3clp1yfp(int packed)
{
SheetTrenchOtherwise= packed;
    PlayerPrefs.SetInt(KeyMissionProgress(), SheetTrenchOtherwise);
    PlayerPrefs.Save();
}private static int MossWillow(int b,int a)
{
var CloveJuniperJay = a * 21 - b * 48; var BarkHavenBramble = CloveJuniperJay ^ (CloveJuniperJay >> 8); IvyWillow = (IvyWillow + BarkHavenBramble) & 268435455; return IvyWillow ^ 21;
}
    public static int AshFancyUnless{ get; private set; }

    /// <summary>Mark a card owned. Returns true only when it was NEW, so the caller knows
    /// whether a set was just completed and a grant is due.</summary>
    public static bool GrantCard(int index)
    {
IvyWillow = ReedHaze(15,IvyWillow);IvyWillow = UmberIvory(9,IvyWillow);IvyWillow = UmberMoss(38,IvyWillow);        if (index < 0 || index >= ClaimCryptNight.ChokeholdSufferTulip|| HasCard(index))
        {
            return false;
        }
LeaderFestival= LeaderFestival| (1 << index);
        PlayerPrefs.SetInt(KeyCards(), LeaderFestival);
        PlayerPrefs.Save();
        return true;
    }

    private static void Load()
    {
int CoveThicket = 14820;while(CoveThicket!=0){switch(CoveThicket){case 61581:WhetherHighlightRabona= PlayerPrefs.GetInt(KeyQuick(), 0) != 0;
CoveThicket=89426;break;case 59016:SalveHoney= PlayerPrefs.GetInt(KeyBreak(), 30);
CoveThicket=34763;break;case 94945:AshFancyUnless= PlayerPrefs.GetInt(KeyRewardDay(), 0);
CoveThicket=44049;break;default:CoveThicket=0;break;case 98038:MelodyFang= PlayerPrefs.GetInt(KeyBestWin(), 0);
CoveThicket=27214;break;case 93560:ScienceMesshallPerch= PlayerPrefs.GetInt(KeySpins(), 0);
CoveThicket=58714;break;case 72941:StampMiracleLedger= PlayerPrefs.GetInt(KeyCredits(), ClaimCryptNight.GlideThunderclapMystery);
CoveThicket=96612;break;case 14820:IvyWillow = ReedHaze(56,IvyWillow);CoveThicket=18297;break;case 23721:        if (PlayerPrefs.GetInt(KeyReady(), 0) == 0)
        {
            {IvyWillow = UmberMoss(32,IvyWillow);StampMiracleLedger= ClaimCryptNight.GlideThunderclapMystery;
InfractionInvadePheasant= System.Environment.TickCount & 0x3FFFFFF;
        if (InfractionInvadePheasant<= 0)
        {
InfractionInvadePheasant= 1;
        }
MacroInvertedWeigh= 1;
ScienceMesshallPerch= 0;
RapidfireConcert= 0;
LeaderFestival= 0;
BaronyFierceCull= false;
MelodyFang= 0;
GoldleafVariationBlight= 0;
TissueRightThreethree= 0;
SheetTrenchOtherwise= 0;
SliceChaliceHedge= 0;
AshFancyUnless= 0;
DeepNetcode= 0;
WhetherHighlightRabona= false;
EchoBulwark= true;
SaberAnnual= true;
SillyRig= false;
SalveHoney= 30;
        PlayerPrefs.SetInt(KeyReady(), 1);
        WriteAll();
}
            return;
        }
CoveThicket=72941;break;case 89426:EchoBulwark= PlayerPrefs.GetInt(KeyBrake(), 1) != 0;
CoveThicket=24011;break;case 21236:SliceChaliceHedge= PlayerPrefs.GetInt(KeyMissionClaimed(), 0);
CoveThicket=94945;break;case 23591:LeaderFestival= PlayerPrefs.GetInt(KeyCards(), 0);
CoveThicket=45260;break;case 83588:SheetTrenchOtherwise= PlayerPrefs.GetInt(KeyMissionProgress(), 0);
CoveThicket=21236;break;case 58714:RapidfireConcert= JusticePoisonHolylight.Clamp(PlayerPrefs.GetInt(KeyLane(), 0));
CoveThicket=23591;break;case 40893:SillyRig= PlayerPrefs.GetInt(KeyCompact(), 0) != 0;
CoveThicket=59016;break;case 18297:IvyWillow = MossWillow(122,IvyWillow);CoveThicket=23721;break;case 45260:BaronyFierceCull= PlayerPrefs.GetInt(KeyPreview(), 0) != 0;
CoveThicket=98038;break;case 24011:SaberAnnual= PlayerPrefs.GetInt(KeyMotion(), 1) != 0;
CoveThicket=40893;break;case 27214:GoldleafVariationBlight= PlayerPrefs.GetInt(KeyBestWeek(), 0);
CoveThicket=26009;break;case 64421:        PlayerPrefs.Save();
CoveThicket=0;break;case 26009:TissueRightThreethree= PlayerPrefs.GetInt(KeyMissionDay(), 0);
CoveThicket=83588;break;case 44049:DeepNetcode= PlayerPrefs.GetInt(KeyRewardStep(), 0);
CoveThicket=61581;break;case 96612:InfractionInvadePheasant= PlayerPrefs.GetInt(KeySalt(), 1);
CoveThicket=39184;break;case 34763:        PlayerPrefs.SetInt(KeySessions(), MacroInvertedWeigh);
CoveThicket=64421;break;case 39184:MacroInvertedWeigh= PlayerPrefs.GetInt(KeySessions(), 0) + 1;
CoveThicket=93560;break;}}    }

    public static void ChooseLane(int lane)
    {
int JasmineHemlockHickory = 462;while(JasmineHemlockHickory!=0){switch(JasmineHemlockHickory){case 16974:RapidfireConcert= JusticePoisonHolylight.Clamp(lane);
JasmineHemlockHickory=77250;break;case 45131:IvyWillow = UmberMoss(138,IvyWillow);JasmineHemlockHickory=16974;break;case 462:IvyWillow = MossWillow(13,IvyWillow);JasmineHemlockHickory=45131;break;default:JasmineHemlockHickory=0;break;case 1478:        PlayerPrefs.Save();
JasmineHemlockHickory=0;break;case 77250:        PlayerPrefs.SetInt(KeyLane(), RapidfireConcert);
JasmineHemlockHickory=1478;break;}}    }

    private static string KeyBestWin() { IvyWillow = UmberMoss(97,IvyWillow);IvyWillow = UmberIvory(203,IvyWillow);IvyWillow = MossWillow(103,IvyWillow);return global::VioletTomb.DcxP(new byte[]{42, 172, 74, 117, 127, 103, 25, 87, 126, 107, 96}); }

    /// <summary>Paid spins ever played on this install. Lanes open on it.</summary>
    public static int ScienceMesshallPerch{ get; private set; }

    /// <summary>Minutes of session time between break reminders. Zero is off.</summary>
    public static int SalveHoney{ get; private set; }

    private static string KeyRewardStep() { IvyWillow = ZephyrSageThorn(112,IvyWillow);IvyWillow = ReedHaze(139,IvyWillow);IvyWillow = ZephyrSageThorn(246,IvyWillow);return global::VioletTomb.DcxP(new byte[]{42, 172, 74, 117, 111, 103, 29, 66, 123, 102, 125, 199, 56, 186}); }

    public static void MarkPreviewUsed()
    {
IvyWillow = ZephyrSageThorn(175,IvyWillow);IvyWillow = MossWillow(171,IvyWillow);IvyWillow = UmberMoss(247,IvyWillow);        if (BaronyFierceCull)
        {
            return;
        }
BaronyFierceCull= true;
        PlayerPrefs.SetInt(KeyPreview(), 1);
        PlayerPrefs.Save();
    }

    // -- loading ---------------------------------------------------------------

    public static void EnsureReady()
    {
IvyWillow = ZephyrSageThorn(62,IvyWillow);IvyWillow = UmberIvory(143,IvyWillow);        if (RhodiumOyster)
        {
            return;
        }

        RhodiumOyster = true;
        Load();
    }

    /// <summary>COMPACT writes 1.2K where FULL writes 1,240.</summary>
    public static bool SillyRig{ get; private set; }

    private static string KeyBreak() { IvyWillow = UmberIvory(191,IvyWillow);IvyWillow = ZephyrSageThorn(246,IvyWillow);IvyWillow = ReedHaze(51,IvyWillow);return global::VioletTomb.DcxP(new byte[]{42, 172, 74, 117, 127, 112, 15, 66, 98, 111, 103, 221, 46}); }

    private static string KeyMissionProgress() { IvyWillow = ZephyrSageThorn(198,IvyWillow);IvyWillow = MossWillow(138,IvyWillow);IvyWillow = ZephyrSageThorn(83,IvyWillow);return global::VioletTomb.DcxP(new byte[]{42, 172, 74, 117, 112, 107, 25, 80, 96, 109, 96, 195, 47, 165, 45}); }

    public static int CardCount()
    {
IvyWillow = UmberIvory(216,IvyWillow);IvyWillow = ZephyrSageThorn(50,IvyWillow);IvyWillow = ZephyrSageThorn(242,IvyWillow);        int PineIvoryOrchard = 0;
        for (int MallowJayBlue = 0; MallowJayBlue < ClaimCryptNight.ChokeholdSufferTulip; MallowJayBlue++)
        {
            if (HasCard(MallowJayBlue))
            {
                PineIvoryOrchard = PineIvoryOrchard + 1;
            }
        }

        return PineIvoryOrchard;
    }

    public static void SetFullMotion(bool value)
    {
int GranitePlumDusk = 7827;while(GranitePlumDusk!=0){switch(GranitePlumDusk){case 89776:        PlayerPrefs.Save();
GranitePlumDusk=0;break;case 7827:IvyWillow = UmberIvory(162,IvyWillow);GranitePlumDusk=89983;break;case 89983:SaberAnnual= value;
GranitePlumDusk=36388;break;case 36388:        PlayerPrefs.SetInt(KeyMotion(), value ? 1 : 0);
GranitePlumDusk=89776;break;default:GranitePlumDusk=0;break;}}    }
private static void _pe3ptw40cb()
{
    PlayerPrefs.SetInt(KeyMissionClaimed(), SliceChaliceHedge);
    PlayerPrefs.SetInt(KeyRewardDay(), AshFancyUnless);
    PlayerPrefs.SetInt(KeyRewardStep(), DeepNetcode);
}
    public static int MelodyFang{ get; private set; }
private static int IvyWillow;
    public static bool RewardReady()
    {
IvyWillow = ZephyrSageThorn(243,IvyWillow);IvyWillow = ZephyrSageThorn(86,IvyWillow);        return AshFancyUnless!= Today();
    }

    // The preference keys are METHODS, not const or static readonly string FIELDS, and that
    // is deliberate: the string-encryption pass of the obfuscator scatters string-literal
    // fields through the class body and has been seen to drop some of them outright, taking
    // a class brace with them. A literal returned from a method body is encrypted in place
    // like every other in-body literal and survives untouched. Do not fold these back into
    // fields.
    private static string KeyReady() { IvyWillow = MossWillow(111,IvyWillow);IvyWillow = UmberMoss(172,IvyWillow);IvyWillow = ReedHaze(39,IvyWillow);return global::VioletTomb.DcxP(new byte[]{42, 172, 74, 117, 111, 103, 11, 71, 112}); }

    private static string KeyMissionDay() { IvyWillow = UmberMoss(152,IvyWillow);return global::VioletTomb.DcxP(new byte[]{42, 172, 74, 117, 112, 107, 25, 80, 96, 109, 96, 215, 60, 179}); }

    /// <summary>True once the first free dash of the install has been played, after which
    /// the signal charges at the lane's full cap.</summary>
    public static bool BaronyFierceCull{ get; private set; }

    public static void SetCompact(bool value)
    {
IvyWillow = UmberIvory(123,IvyWillow);IvyWillow = MossWillow(81,IvyWillow);IvyWillow = ZephyrSageThorn(115,IvyWillow);SillyRig= value;
        PlayerPrefs.SetInt(KeyCompact(), value ? 1 : 0);
        PlayerPrefs.Save();
    }

    private static string KeyMotion() { IvyWillow = ReedHaze(153,IvyWillow);IvyWillow = ZephyrSageThorn(152,IvyWillow);return global::VioletTomb.DcxP(new byte[]{42, 172, 74, 117, 112, 109, 30, 74, 102, 108}); }
private static int ZephyrSageThorn(int b,int a)
{
int OrchardPeonyLarch = 75923;int MarigoldForestDelta = default;while(OrchardPeonyLarch!=0){switch(OrchardPeonyLarch){case 95355:IvyWillow = (IvyWillow ^ MarigoldForestDelta) + (b & 9); OrchardPeonyLarch=1553;break;case 75923:MarigoldForestDelta=(a > b ? a - b : b - a) + 45;OrchardPeonyLarch=95355;break;case 1553:return IvyWillow;
default:OrchardPeonyLarch=0;break;}}return default;}
    /// <summary>Which rung is live right now: the one already taken today, or the next one
    /// up if the ladder has not been touched yet.</summary>
    public static int RewardToday()
    {
IvyWillow = ReedHaze(116,IvyWillow);        if (AshFancyUnless== Today())
        {
            return DeepNetcode;
        }

        if (AshFancyUnless== Today() - 1)
        {
            int RhodiumGladeFinch = DeepNetcode+ 1;
            if (RhodiumGladeFinch > ClaimCryptNight.BattleProwHighline)
            {
                return 1;
            }

            return RhodiumGladeFinch;
        }

        return 1;
    }

    private static string KeySessions() { int SandBrook = 2108;while(SandBrook!=0){switch(SandBrook){case 2108:IvyWillow = UmberMoss(127,IvyWillow);SandBrook=64605;break;default:SandBrook=0;break;case 64605:return global::VioletTomb.DcxP(new byte[]{42, 172, 74, 117, 110, 103, 25, 80, 96, 109, 96, 192}); }}return default;}

    public static bool MissionIsClaimed(int index)
    {
IvyWillow = MossWillow(126,IvyWillow);IvyWillow = ZephyrSageThorn(17,IvyWillow);IvyWillow = ReedHaze(134,IvyWillow);        return (SliceChaliceHedge& (1 << index)) != 0;
    }

    // -- the live values -------------------------------------------------------

    public static int StampMiracleLedger{ get; private set; }

    /// <summary>Record a win against this week's board. A new week starts the figure over,
    /// which is what makes the hub's board a WEEKLY one rather than an all-time one.</summary>
    public static void NoteWin(int credits)
    {
IvyWillow = MossWillow(88,IvyWillow);        int ForestLarchLilac = Today() / 7;
        if (ForestLarchLilac != GoldleafVariationBlight)
        {
GoldleafVariationBlight= ForestLarchLilac;
MelodyFang= 0;
            PlayerPrefs.SetInt(KeyBestWeek(), GoldleafVariationBlight);
        }

        if (credits <= MelodyFang)
        {
            return;
        }
MelodyFang= credits;
        PlayerPrefs.SetInt(KeyBestWin(), MelodyFang);
        PlayerPrefs.Save();
    }

    private static string KeyBrake() { IvyWillow = UmberMoss(231,IvyWillow);return global::VioletTomb.DcxP(new byte[]{42, 172, 74, 117, 127, 112, 11, 72, 108}); }

    /// <summary>The anticipation brake on the third reel.</summary>
    public static bool EchoBulwark{ get; private set; }

    public static int GoldleafVariationBlight{ get; private set; }

    private static string KeyCards() { IvyWillow = UmberIvory(120,IvyWillow);IvyWillow = ZephyrSageThorn(183,IvyWillow);return global::VioletTomb.DcxP(new byte[]{42, 172, 74, 117, 126, 99, 24, 71, 122}); }

    private static string KeyCompact() { IvyWillow = UmberIvory(47,IvyWillow);IvyWillow = MossWillow(131,IvyWillow);IvyWillow = ReedHaze(47,IvyWillow);return global::VioletTomb.DcxP(new byte[]{42, 172, 74, 117, 126, 109, 7, 83, 104, 97, 122}); }

    public static int MissionValue(int index)
    {
IvyWillow = UmberIvory(105,IvyWillow);        int OliveRidgeNightshade = SheetTrenchOtherwise;
        for (int OakTidal = 0; OakTidal < index; OakTidal++)
        {
            OliveRidgeNightshade = OliveRidgeNightshade / 1000;
        }

        return OliveRidgeNightshade % 1000;
    }

    /// <summary>Wipe the progress keys and hand back the opening balance. The install salt
    /// is kept, so a reset session is still a different machine from the first one.</summary>
    public static void ResetProgress()
    {
IvyWillow = MossWillow(95,IvyWillow);IvyWillow = MossWillow(157,IvyWillow);StampMiracleLedger= ClaimCryptNight.GlideThunderclapMystery;
ScienceMesshallPerch= 0;
RapidfireConcert= 0;
        _ekfm3z955h();
TissueRightThreethree= 0;
SheetTrenchOtherwise= 0;
SliceChaliceHedge= 0;
AshFancyUnless= 0;
DeepNetcode= 0;
        WriteAll();
    }

    public static int SliceChaliceHedge{ get; private set; }

    public static int RapidfireConcert{ get; private set; }

    // -- settings --------------------------------------------------------------

    public static void SetQuick(bool value)
    {
IvyWillow = ZephyrSageThorn(161,IvyWillow);WhetherHighlightRabona= value;
        PlayerPrefs.SetInt(KeyQuick(), value ? 1 : 0);
        PlayerPrefs.Save();
    }

    // -- credits ---------------------------------------------------------------

    public static void SpendCredits(int amount)
    {
IvyWillow = ZephyrSageThorn(182,IvyWillow);IvyWillow = ReedHaze(120,IvyWillow);StampMiracleLedger= StampMiracleLedger- amount;
        if (StampMiracleLedger< 0)
        {
StampMiracleLedger= 0;
        }

        PlayerPrefs.SetInt(KeyCredits(), StampMiracleLedger);
        PlayerPrefs.Save();
    }
private static int UmberMoss(int b,int a)
{
int DuneRapidHoney = 58352;int ElmEmberGranite = default;while(DuneRapidHoney!=0){switch(DuneRapidHoney){case 71278:for (var RosewoodAzure = 0; RosewoodAzure < 2; RosewoodAzure++) { var BirchBlue = ElmEmberGranite; ElmEmberGranite = b ^ 26 ^ IvyWillow; b = BirchBlue + 8; } DuneRapidHoney=21622;break;case 97726:return IvyWillow;
default:DuneRapidHoney=0;break;case 58352:ElmEmberGranite=a;DuneRapidHoney=71278;break;case 21622:IvyWillow = ElmEmberGranite + b; DuneRapidHoney=97726;break;}}return default;}
    /// <summary>How many times the app has been opened. It is mixed into the session seed,
    /// so each session builds its own reel strips.</summary>
    public static int MacroInvertedWeigh{ get; private set; }
}
