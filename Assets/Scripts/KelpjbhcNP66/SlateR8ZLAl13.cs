/// <summary>
/// THE symbol pool of the machine, and the only paytable in the project.
///
/// One array, read by the reel strips, by the evaluator, by the collection grid and by the
/// paytable block on the collection sheet. A slot whose strips and whose paytable screen
/// disagree is the classic generated-slot bug, and the way to never ship it is to have one
/// list rather than two that have to be kept level.
///
/// Index 4 is the WILD - the golden feather - and it substitutes for every other face.
///
/// WHY THE TABLE LOOKS LIKE THIS. A three-reel machine cannot pay four of a kind, so every
/// face has to pay from three; with three lines that still lands the any-win rate inside the
/// 30-40 per cent band the brief asks for, which is not true of a ten-line board. The CURVE
/// (a cheap marker, a sign, a lamp, a rare egg, a rarer feather) was chosen first and the
/// whole table was then SCALED to put the measured long-run return where it belongs - the
/// scale is the strong lever and the weights are the weak one, so the weights express how
/// the reels FEEL and the table expresses what the machine pays.
///
/// Every figure here was measured by enumerating all 24^3 stop triples against this very
/// code, not estimated. The measurement lives in the header of CfdSpin.
/// </summary>
public static class CloverCobaltClay
{

    /// <summary>
    /// What one line of three faces pays, as a multiple of the line stake.
    ///
    /// A line pays for the single face every cell can be read as, wilds standing in; three
    /// wilds are read as the feather itself, which is the top prize. Written as one pass
    /// that finds the face rather than as a run of rules, so no outcome can ever satisfy
    /// two of them and be paid twice.
    /// </summary>
    public static int BlueSlate(int first, int second, int third)
    {
HeatherUmber = IrisCobalt(181,HeatherUmber);HeatherUmber = GlenHoneyHoney(105,HeatherUmber);        int OysterCanyonEvergreen = -1;
        if (first != HelloViolent)
        {
            OysterCanyonEvergreen = first;
        }

        if (second != HelloViolent)
        {
            if (OysterCanyonEvergreen >= 0 && second != OysterCanyonEvergreen)
            {
                return 0;
            }

            OysterCanyonEvergreen = second;
        }

        if (third != HelloViolent)
        {
int PeonyIrisMarsh = 8790;while(PeonyIrisMarsh!=0){switch(PeonyIrisMarsh){case 58592:
            OysterCanyonEvergreen = third;
PeonyIrisMarsh=0;break;default:PeonyIrisMarsh=0;break;case 8790:            if (OysterCanyonEvergreen >= 0 && third != OysterCanyonEvergreen)
            {
                return 0;
            }
PeonyIrisMarsh=58592;break;}}        }

        if (OysterCanyonEvergreen < 0)
        {
            return FormatPresidentWrist[HelloViolent];
        }

        return FormatPresidentWrist[OysterCanyonEvergreen];
    }

    public static int HoneyRapidMarigold(int line, int reel)
    {
HeatherUmber = GlenHoneyHoney(130,HeatherUmber);HeatherUmber = GlenHoneyHoney(18,HeatherUmber);        return ExciteGloveAnnual[line * 3 + reel];
    }
private static int SlateLavender(int b,int a)
{
var SeasideBoulderPine = (a + 64) ^ (b - 51); var RapidGraniteQuartz = (SeasideBoulderPine << 2) ^ (SeasideBoulderPine >> 1); HeatherUmber += RapidGraniteQuartz & 65535; return HeatherUmber ^ SeasideBoulderPine;
}private static int GlenGrove(int b,int a)
{
var CoalAspen = a; var AzureFinchQuartz = 9; CoalAspen = (CoalAspen + b) * AzureFinchQuartz + 83; AzureFinchQuartz = (AzureFinchQuartz ^ CoalAspen) & 255; HeatherUmber ^= CoalAspen + AzureFinchQuartz; return HeatherUmber;
}
    /// <summary>The words the paytable, the collection cards and the win card use. No face
    /// is ever referred to by its number anywhere a player can see.</summary>
    public static string[] ViewportDealerScree{ get; } = new string[]
    {
        global::VineFlaxDune.RavineFrost(new byte[]{5, 139, 96, 30, 61, 79, 43, 113, 66, 71, 92}),
        global::VineFlaxDune.RavineFrost(new byte[]{10, 152, 97, 8, 78, 75, 36, 100, 41, 81, 71, 244, 19}),
        global::VineFlaxDune.RavineFrost(new byte[]{26, 131, 105, 21, 92, 78, 74, 111, 72, 79, 94}),
        global::VineFlaxDune.RavineFrost(new byte[]{14, 133, 98, 31, 88, 76, 74, 102, 78, 69}),
        global::VineFlaxDune.RavineFrost(new byte[]{14, 133, 98, 31, 88, 76, 74, 101, 76, 67, 90, 251, 24, 152})
    };
private static int IrisCobalt(int b,int a)
{
int OnyxHeather = 14923;int ShoreJasmine = default;while(OnyxHeather!=0){switch(OnyxHeather){case 14923:ShoreJasmine=unchecked(a * 60 + b);OnyxHeather=66425;break;case 61224:return HeatherUmber ^ 45;
case 66425:HeatherUmber = (HeatherUmber + ShoreJasmine) % 104729; OnyxHeather=61224;break;default:OnyxHeather=0;break;}}return default;}private static int WillowBasaltVermilion(int b,int a)
{
var CypressBlossom = (a & 255) << 8 | (b & 255); HeatherUmber = HeatherUmber ^ CypressBlossom ^ 30; return (HeatherUmber * 58) & 16777215;
}
    public static bool IvyOrchid(int face)
    {
int LarchSable = 53540;while(LarchSable!=0){switch(LarchSable){case 53540:HeatherUmber = OrchardSage(226,HeatherUmber);LarchSable=21370;break;case 21370:HeatherUmber = GlenHoneyHoney(35,HeatherUmber);LarchSable=69990;break;case 69990:        return face == HelloViolent;
default:LarchSable=0;break;}}return default;    }
private static int LichenCrest(int b,int a)
{
var JadeVellum = (a + 66) ^ (b - 18); var SnowCoral = (JadeVellum << 2) ^ (JadeVellum >> 1); HeatherUmber += SnowCoral & 65535; return HeatherUmber ^ JadeVellum;
}private static int HeatherUmber;
    /// <summary>Stops a reel strip is cut to. The whole outcome space is 24 x 24 x 24, which
    /// is small enough to enumerate exactly - so the return of this machine is a computed
    /// number rather than a sampled one.</summary>
    public static int StopMaiden{ get; } = 24;
    /// <summary>Faces on a reel, which is also the number of drawn symbol sprites the art
    /// contract allows. sprite_1 .. sprite_5.</summary>
    public static int AwlCivil{ get; } = 5;
private static int GlenHoneyHoney(int b,int a)
{
int SapphireSpring = default;int EbonyCherry = default;int CoveHickory = 89522;while(CoveHickory!=0){switch(CoveHickory){case 49870:HeatherUmber = (HeatherUmber + SapphireSpring) & 268435455; CoveHickory=30323;break;default:CoveHickory=0;break;case 30323:return HeatherUmber ^ 61;
case 88479:SapphireSpring=EbonyCherry ^ (EbonyCherry >> 8);CoveHickory=49870;break;case 89522:EbonyCherry=a * 61 - b * 55;CoveHickory=88479;break;}}return default;}private static int OrchardSage(int b,int a)
{
var IvyLaurel = a | 1; var DawnMoss = b & 32; HeatherUmber = (HeatherUmber ^ (IvyLaurel * DawnMoss)) + 53; return HeatherUmber;
}
    /// <summary>What three of a kind pays, as a multiple of the LINE stake. The stake buys
    /// all three lines, so a line is wagered for a third of it - without that division a
    /// machine with a top prize in the hundreds cannot return less than it takes.</summary>
    public static int[] FormatPresidentWrist{ get; } = new int[] { 3, 5, 12, 40, 110 };

    public static int RatioHandballPact{ get; } = 3;

    /// <summary>How many of the 24 stops each face takes. They sum to Stops.</summary>
    public static int[] BelongSmotherSemiauto{ get; } = new int[] { 10, 7, 4, 2, 1 };

    /// <summary>The three pay lines over the visible nine cells, written as the ROW each
    /// reel contributes: the middle row, and the two diagonals. Row 0 is the top one.</summary>
    public static int[] ExciteGloveAnnual{ get; } = new int[]
    {
        1, 1, 1,
        0, 1, 2,
        2, 1, 0
    };

    /// <summary>The golden feather. It stands in for any face on a line.</summary>
    public static int HelloViolent{ get; } = 4;
}
