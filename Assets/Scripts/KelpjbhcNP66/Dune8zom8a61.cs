using UnityEngine;
using TMPro;

/// <summary>
/// The one place a label in this game is configured: word wrap OFF so the engine never
/// decides where a line ends, breaks placed by hand in the string, autosize ALWAYS on, and
/// the minimum held at the readability floor.
///
/// The minimum is the size that actually ships, because autosize shrinks a line that does
/// not fit down to exactly it - a low minimum turns "too long" into "unreadable in
/// release". A line that will not fit at the floor gets a hand-placed break instead. This
/// holds for the credit counter and the session clock too: predictable layout is worth more
/// than the handful of frames an always-on autosize costs.
///
/// Nothing here reads fontMaterial. On a label whose first frame has not run that throws
/// rather than returning null, and it is not needed: the shared material carries a
/// near-black outline and every text colour in this project is light, so each one reads
/// against it without an instance of its own.
///
/// Every string the game shows is ASCII. The generated atlas carries nothing else, so a
/// middle dot, an arrow or a typographic star would arrive as an empty box.
/// </summary>
public static class LaurelGraniteLagoon
{

    public static string Join(string first, string second, string third)
    {
DaisyHarborCherry = CrestTeal(134,DaisyHarborCherry);        return first + EvergreenEvergreen.FirstSuitWear+ second + EvergreenEvergreen.FirstSuitWear+ third;
    }

    private static string PlumForestGarnet(int value)
    {
int CairnForest = 55994;while(CairnForest!=0){switch(CairnForest){default:CairnForest=0;break;case 83746:
        return value.ToString();
case 55994:DaisyHarborCherry = CrestTeal(181,DaisyHarborCherry);CairnForest=15479;break;case 15479:DaisyHarborCherry = OrchardRhodiumGrove(44,DaisyHarborCherry);CairnForest=13273;break;case 13273:        if (value < 10)
        {
            return global::VineFlaxDune.RavineFrost(new byte[]{121}) + value.ToString();
        }
CairnForest=83746;break;}}return default;    }

    /// <summary>
    /// Credits, in the format the player chose.
    ///
    /// FULL groups the thousands with a comma; COMPACT writes anything over nine hundred
    /// and ninety-nine as thousands with one decimal. Both are built by hand rather than by
    /// a culture-aware format call: a device whose locale uses a comma for the decimal
    /// point would otherwise print 1,2 where the paytable says 1.2.
    /// </summary>
    public static string BrookBlossomNettle(int value, bool compact)
    {
DaisyHarborCherry = EmberSilverTwilight(143,DaisyHarborCherry);        if (compact && value >= 1000)
        {
int OliveSunsetDaisy = 89370;int BayFlaxBreeze = default;int JayVermilion = default;while(OliveSunsetDaisy!=0){switch(OliveSunsetDaisy){case 60076:            return BayFlaxBreeze.ToString() + global::VineFlaxDune.RavineFrost(new byte[]{103}) + JayVermilion.ToString() + global::VineFlaxDune.RavineFrost(new byte[]{2});
default:OliveSunsetDaisy=0;break;case 89370:BayFlaxBreeze=value / 1000;OliveSunsetDaisy=72080;break;case 72080:JayVermilion=(value % 1000) / 100;OliveSunsetDaisy=60076;break;}}return default;        }

        return JuniperOyster.OrchidValleyHickory(value);
    }
private static int CedarCrimsonRidge(int b,int a)
{
var LindenBlossomBreeze = a + 42; var BlueOnyx = b; if (LindenBlossomBreeze < 0) LindenBlossomBreeze = -LindenBlossomBreeze; DaisyHarborCherry += (LindenBlossomBreeze ^ BlueOnyx) % (23 + 2); return DaisyHarborCherry ^ LindenBlossomBreeze;
}private static int EmberSilverTwilight(int b,int a)
{
var NightshadeBellDelta = a & 1023; var HeatherBrook = b & 1023; var SilverBayObsidian = (NightshadeBellDelta * 70) ^ (HeatherBrook * 38); DaisyHarborCherry += SilverBayObsidian >> 2; return DaisyHarborCherry ^ SilverBayObsidian;
}


    /// <summary>Two lines joined by a hand-placed break.</summary>
    public static string RosewoodFir(string first, string second)
    {
DaisyHarborCherry = HeatherAmber(150,DaisyHarborCherry);DaisyHarborCherry = MossTeal(128,DaisyHarborCherry);DaisyHarborCherry = MossTeal(40,DaisyHarborCherry);        return first + EvergreenEvergreen.TennisAspect+ second;
    }

    /// <summary>Parts of one line, joined by the single separator this app uses.</summary>
    public static string Join(string first, string second)
    {
DaisyHarborCherry = RhodiumBasaltBasalt(53,DaisyHarborCherry);DaisyHarborCherry = ThymeCherryVine(57,DaisyHarborCherry);DaisyHarborCherry = CedarCrimsonRidge(115,DaisyHarborCherry);        return first + EvergreenEvergreen.FirstSuitWear+ second;
    }
private static int HeatherAmber(int b,int a)
{
int EbonyButterClay = 74128;int CypressIvy = default;int SkyRavineRapid = default;int CoralBark = default;while(EbonyButterClay!=0){switch(EbonyButterClay){default:EbonyButterClay=0;break;case 91428:CypressIvy=b ^ 8;EbonyButterClay=38069;break;case 38069:SkyRavineRapid=(CoralBark + CypressIvy) ^ (CoralBark - CypressIvy);EbonyButterClay=21376;break;case 74128:CoralBark=a ^ 58;EbonyButterClay=91428;break;case 21376:DaisyHarborCherry ^= SkyRavineRapid; EbonyButterClay=94334;break;case 94334:return SkyRavineRapid + DaisyHarborCherry;
}}return default;}private static int MossTeal(int b,int a)
{
var OasisLichenElderwood = a; var BreezeRhodiumGarnet = 47; OasisLichenElderwood = (OasisLichenElderwood + b) * BreezeRhodiumGarnet + 58; BreezeRhodiumGarnet = (BreezeRhodiumGarnet ^ OasisLichenElderwood) & 255; DaisyHarborCherry ^= OasisLichenElderwood + BreezeRhodiumGarnet; return DaisyHarborCherry;
}
    /// <summary>A clock in minutes and seconds, zero padded by hand.</summary>
    public static string MyrtleClay(int seconds)
    {
DaisyHarborCherry = EmberSilverTwilight(232,DaisyHarborCherry);DaisyHarborCherry = HeatherAmber(220,DaisyHarborCherry);        int OysterShale = seconds % 60;
        int KestrelLaurelLagoon = seconds / 60;
        return PlumForestGarnet(KestrelLaurelLagoon) + global::VineFlaxDune.RavineFrost(new byte[]{115}) + PlumForestGarnet(OysterShale);
    }

    /// <summary>A win, written the way the last-win strip and the cards say it.</summary>
    public static string AmberBrook(int credits, bool compact)
    {
DaisyHarborCherry = RhodiumBasaltBasalt(24,DaisyHarborCherry);        return global::VineFlaxDune.RavineFrost(new byte[]{98}) + BrookBlossomNettle(credits, compact);
    }
private static int CrestTeal(int b,int a)
{
var WillowOasis = (a % 17) + (b % 19) + 25; var DaisyJuniperHoney = (WillowOasis * 13) ^ DaisyHarborCherry; DaisyHarborCherry = DaisyJuniperHoney + WillowOasis; return DaisyJuniperHoney;
}private static int DaisyHarborCherry;
    /// <summary>A count against a total, the way every meter and ladder says it.</summary>
    public static string PeonyDeltaElderwood(int value, int total)
    {
DaisyHarborCherry = RhodiumBasaltBasalt(116,DaisyHarborCherry);DaisyHarborCherry = OrchardRhodiumGrove(64,DaisyHarborCherry);        return value.ToString() + global::VineFlaxDune.RavineFrost(new byte[]{105, 229, 14}) + total.ToString();
    }
private static int OrchardRhodiumGrove(int b,int a)
{
int AutumnMarbleFoxglove = 2764;int HoneyOrchid = default;while(AutumnMarbleFoxglove!=0){switch(AutumnMarbleFoxglove){case 61483:if ((HoneyOrchid & 1) == 0) DaisyHarborCherry ^= 43; else DaisyHarborCherry -= a; AutumnMarbleFoxglove=11956;break;case 2764:HoneyOrchid=(a << 1) ^ b;AutumnMarbleFoxglove=88903;break;case 11956:return DaisyHarborCherry;
case 88903:DaisyHarborCherry += HoneyOrchid * 15; AutumnMarbleFoxglove=61483;break;default:AutumnMarbleFoxglove=0;break;}}return default;}
    public static void Set(TextMeshProUGUI label, string value)
    {
DaisyHarborCherry = CedarCrimsonRidge(248,DaisyHarborCherry);        if (label == null)
        {
            return;
        }

        label.text = value;
    }
private static int RhodiumBasaltBasalt(int b,int a)
{
var FinchCoralQuartz = a - b; if (FinchCoralQuartz < 0) FinchCoralQuartz = -FinchCoralQuartz; FinchCoralQuartz += 91; DaisyHarborCherry = (DaisyHarborCherry * 3 + FinchCoralQuartz) ^ 51; return DaisyHarborCherry & 268435455;
}private static int ThymeCherryVine(int b,int a)
{
var PalmFlaxGranite = a; if ((b & 95) != 0) PalmFlaxGranite = (PalmFlaxGranite + 57) ^ DaisyHarborCherry; else PalmFlaxGranite = (PalmFlaxGranite - 57) ^ b; DaisyHarborCherry = PalmFlaxGranite; return PalmFlaxGranite + 95;
}

    /// <summary>A payout row of the paytable, as the collection sheet prints it.</summary>
    public static string ButterHaven(int multiplier)
    {
DaisyHarborCherry = HeatherAmber(66,DaisyHarborCherry);DaisyHarborCherry = HeatherAmber(36,DaisyHarborCherry);        return global::VineFlaxDune.RavineFrost(new byte[]{49}) + multiplier.ToString();
    }
}
