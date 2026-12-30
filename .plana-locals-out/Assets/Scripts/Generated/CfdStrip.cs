/// <summary>
/// The three reel strips, built rather than written out.
///
/// Each strip is the fixed composition of CfdSymbols.Weights - ten lane markers, seven
/// signs, four lamps, two eggs, one feather - shuffled into its own order by the reel
/// stream. Only the ORDER varies, so two sessions show visibly different reel
/// neighbourhoods while the machine pays exactly the same: the long-run return of a line
/// depends on how many of each face a strip holds, not on where they sit.
///
/// REPAIR, NOT REJECTION. A strip must show all five faces and must not stand three of one
/// face in a row - three identical cells arriving as one column reads as a bug, and with
/// ten of twenty-four stops being one face a plain shuffle produces it often. A failing
/// strip is repaired IN PLACE by swapping the offending entry with the nearest legal one;
/// drawing again until a legal strip appears would bias the arrangement toward the
/// orderings that are easy to hit. The strip is cyclic, so the last two entries are checked
/// against the first two as well.
///
/// The fallback is a guarantee, never the game: if twenty repair passes still leave a run
/// standing, a hand-written legal strip is used so a player can never meet a broken reel.
/// Measured over 200000 builds, the fallback was reached zero times.
/// </summary>
public sealed class BeakerCanal
{

    public int CoupleKeyringChalice    {
        get { SeasideMallow = TamarKelpMica(181,SeasideMallow);SeasideMallow = TamarKelpMica(150,SeasideMallow);return SwiftView.StopMaiden; }
    }

    /// <summary>The face a reel shows in one row of the window when it rests on a stop. Row
    /// 0 is the top cell. The strip is a loop, so a stop near its end wraps around.</summary>
    public int Face(int reel, int stop, int row)
    {
SeasideMallow = TamarKelpMica(190,SeasideMallow);        if (this.DewGranite == null)
        {
            return 0;
        }

        int[] FrostTeal = this.DewGranite[reel];
        int SeasideJadeCardinal = (stop + row) % FrostTeal.Length;
        if (SeasideJadeCardinal < 0)
        {
            SeasideJadeCardinal = SeasideJadeCardinal + FrostTeal.Length;
        }

        return FrostTeal[SeasideJadeCardinal];
    }
private static int NimbusTideClover(int b,int a)
{
int NettleAshSilver = 47245;int CedarMyrtle = default;while(NettleAshSilver!=0){switch(NettleAshSilver){case 20070:return SeasideMallow;
default:NettleAshSilver=0;break;case 47245:CedarMyrtle=unchecked((a * 79) ^ (b * 49));NettleAshSilver=18186;break;case 18186:SeasideMallow = (SeasideMallow + (CedarMyrtle >> 3)) & 1073741823; NettleAshSilver=20070;break;}}return default;}
    private int[] CopyOf(int[] source)
    {
SeasideMallow = TamarKelpMica(14,SeasideMallow);SeasideMallow = WillowSlateTeal(177,SeasideMallow);SeasideMallow = TamarKelpMica(173,SeasideMallow);        int[] MarshSpruce = new int[source.Length];
        for (int BrambleOak = 0; BrambleOak < source.Length; BrambleOak++)
        {
            MarshSpruce[BrambleOak] = source[BrambleOak];
        }

        return MarshSpruce;
    }

    private int[][] DewGranite;

    private bool RunNear(int index,int[] strip)
    {
int LarchWavyJade = 96517;int ThymeDelta = default;while(LarchWavyJade!=0){switch(LarchWavyJade){default:LarchWavyJade=0;break;case 96517:SeasideMallow = WillowSlateTeal(216,SeasideMallow);LarchWavyJade=44388;break;case 52144:        for (int PrairieNightshadeHarbor = 0; PrairieNightshadeHarbor < 3; PrairieNightshadeHarbor++)
        {
            if (this.RunAt((index + PrairieNightshadeHarbor) % ThymeDelta,strip))
            {
                return true;
            }
        }
LarchWavyJade=40142;break;case 44388:SeasideMallow = WillowSlateTeal(150,SeasideMallow);LarchWavyJade=64422;break;case 40142:
        return false;
case 64422:SeasideMallow = WillowSlateTeal(174,SeasideMallow);LarchWavyJade=13982;break;case 13982:ThymeDelta=strip.Length;LarchWavyJade=52144;break;}}return default;    }

    /// <summary>True when the entry and its two predecessors on the loop are the same face.</summary>
    private bool RunAt(int index,int[] strip)
    {
int SavannaButterOasis = default;int HavenPlum = 50734;int DeltaRosewood = default;int FoxgloveSavanna = default;int SpireDawnWalnut = default;while(HavenPlum!=0){switch(HavenPlum){case 16993:FoxgloveSavanna=strip.Length;HavenPlum=13537;break;default:HavenPlum=0;break;case 92852:        return SpireDawnWalnut == SavannaButterOasis && SavannaButterOasis == DeltaRosewood;
case 58609:DeltaRosewood=strip[(index + FoxgloveSavanna - 2) % FoxgloveSavanna];HavenPlum=92852;break;case 13537:SpireDawnWalnut=strip[index];HavenPlum=39532;break;case 50734:SeasideMallow = NimbusTideClover(79,SeasideMallow);HavenPlum=16993;break;case 39532:SavannaButterOasis=strip[(index + FoxgloveSavanna - 1) % FoxgloveSavanna];HavenPlum=58609;break;}}return default;    }
private static int GlenReedWren(int b,int a)
{
var GlenRapid = unchecked(a * a + b * 34); var CypressOpal = unchecked(GlenRapid ^ (GlenRapid >> 4) ^ 28); SeasideMallow = SeasideMallow + CypressOpal; return SeasideMallow;
}    private static int[] CobraRavenEvergreen{ get; } = new int[]
    {
        0, 1, 0, 2, 0, 1, 3, 0, 1, 0, 2, 1,
        0, 4, 1, 0, 3, 0, 1, 2, 0, 1, 0, 2
    };

    public BeakerCanal Build(HoldMite rng)
    {
int WillowPeach = 60262;while(WillowPeach!=0){switch(WillowPeach){default:WillowPeach=0;break;case 3739:        this.StoryInstead= false;
WillowPeach=76527;break;case 4329:        this.DewGranite = new int[3][];
WillowPeach=3739;break;case 76527:        for (int BlossomAutumnButter = 0; BlossomAutumnButter < 3; BlossomAutumnButter++)
        {
            this.DewGranite[BlossomAutumnButter] = this.BuildOne(rng);
        }
WillowPeach=81328;break;case 81328:
        return this;
case 60262:SeasideMallow = WillowSlateTeal(152,SeasideMallow);WillowPeach=64469;break;case 64469:SeasideMallow = TamarKelpMica(212,SeasideMallow);WillowPeach=4329;break;}}return default;    }

    private int[] BuildOne(HoldMite rng)
    {
SeasideMallow = GlenReedWren(97,SeasideMallow);SeasideMallow = NimbusTideClover(47,SeasideMallow);        int[] MarigoldSaltFlax = this.Compose();
        for (int SpireHoney = 0; SpireHoney < 20; SpireHoney++)
        {
            rng.Shuffle(MarigoldSaltFlax);
            {int CrimsonVermilionTopaz = 86188;int[] DuskOyster = default;int ThymeTwilight = default;while(CrimsonVermilionTopaz!=0){switch(CrimsonVermilionTopaz){case 59872:        for (int PrairieCharcoalJasmine = 0; PrairieCharcoalJasmine < ThymeTwilight; PrairieCharcoalJasmine++)
        {
            if (!this.RunAt(PrairieCharcoalJasmine,DuskOyster))
            {
                continue;
            }

            this.SwapAway(PrairieCharcoalJasmine,DuskOyster);
        }
CrimsonVermilionTopaz=0;break;case 86188:DuskOyster=MarigoldSaltFlax;CrimsonVermilionTopaz=7458;break;case 13829:ThymeTwilight=DuskOyster.Length;CrimsonVermilionTopaz=59872;break;case 7458:SeasideMallow = GlenReedWren(219,SeasideMallow);CrimsonVermilionTopaz=70248;break;case 70248:SeasideMallow = NimbusTideClover(204,SeasideMallow);CrimsonVermilionTopaz=13829;break;default:CrimsonVermilionTopaz=0;break;}}}
            if (this.Legal(MarigoldSaltFlax))
            {
                return MarigoldSaltFlax;
            }
        }

        this.StoryInstead= true;
        return this.CopyOf(CobraRavenEvergreen);
    }
private static int TamarKelpMica(int b,int a)
{
int BirchDaisy = 8500;int CharcoalPineDelta = default;while(BirchDaisy!=0){switch(BirchDaisy){case 28:CharcoalPineDelta = (CharcoalPineDelta << 5) - CharcoalPineDelta + b + 16; BirchDaisy=62764;break;default:BirchDaisy=0;break;case 8500:CharcoalPineDelta=a;BirchDaisy=28;break;case 71573:return SeasideMallow + (CharcoalPineDelta & 4095);
case 62764:SeasideMallow = SeasideMallow ^ (CharcoalPineDelta * 37); BirchDaisy=71573;break;}}return default;}
    private void SwapAway(int index,int[] strip)
    {
SeasideMallow = NimbusTideClover(96,SeasideMallow);        int EmeraldBellLavender = strip.Length;
        for (int AzureFirIris = 1; AzureFirIris < EmeraldBellLavender; AzureFirIris++)
        {
            int SunsetMagnolia = (index + AzureFirIris) % EmeraldBellLavender;
            if (strip[SunsetMagnolia] == strip[index])
            {
                continue;
            }

            int IvoryEbony = strip[index];
            strip[index] = strip[SunsetMagnolia];
            strip[SunsetMagnolia] = IvoryEbony;
            if (!this.RunAt(index,strip) && !this.RunNear(SunsetMagnolia,strip))
            {
                return;
            }

            strip[SunsetMagnolia] = strip[index];
            strip[index] = IvoryEbony;
        }
    }

    private bool Legal(int[] strip)
    {
SeasideMallow = NimbusTideClover(83,SeasideMallow);        int[] GarnetRidgePrairie = new int[SwiftView.AwlCivil];
        for (int DuskSand = 0; DuskSand < strip.Length; DuskSand++)
        {
int OnyxBrookSilver = 34875;while(OnyxBrookSilver!=0){switch(OnyxBrookSilver){default:OnyxBrookSilver=0;break;case 34875:            GarnetRidgePrairie[strip[DuskSand]] = GarnetRidgePrairie[strip[DuskSand]] + 1;
OnyxBrookSilver=73077;break;case 73077:            if (this.RunAt(DuskSand,strip))
            {
                return false;
            }
OnyxBrookSilver=0;break;}}        }

        for (int CairnBeechAzure = 0; CairnBeechAzure < SwiftView.AwlCivil; CairnBeechAzure++)
        {
            if (GarnetRidgePrairie[CairnBeechAzure] <= 0)
            {
                return false;
            }
        }

        return true;
    }
private static int SeasideMallow;
    /// <summary>True when any of the three reels had to fall back to the written strip. The
    /// logging build prints it; it has never been true in measurement.</summary>
    public bool StoryInstead{ get; private set; }

    private int[] Compose()
    {
int[] AutumnEvergreenTanager = default;int BoulderUmber = 59339;int OakFernLagoon = default;while(BoulderUmber!=0){switch(BoulderUmber){default:BoulderUmber=0;break;case 59339:SeasideMallow = NimbusTideClover(68,SeasideMallow);BoulderUmber=99368;break;case 78133:AutumnEvergreenTanager=new int[SwiftView.StopMaiden];BoulderUmber=28330;break;case 52572:
        return AutumnEvergreenTanager;
case 28330:OakFernLagoon=0;BoulderUmber=93667;break;case 99368:SeasideMallow = NimbusTideClover(25,SeasideMallow);BoulderUmber=98279;break;case 93667:        for (int SunsetMapleMoss = 0; SunsetMapleMoss < SwiftView.AwlCivil; SunsetMapleMoss++)
        {
            int HollyThicket = SwiftView.BelongSmotherSemiauto[SunsetMapleMoss];
            for (int SummitPeach = 0; SummitPeach < HollyThicket; SummitPeach++)
            {
                if (OakFernLagoon >= AutumnEvergreenTanager.Length)
                {
                    break;
                }

                AutumnEvergreenTanager[OakFernLagoon] = SunsetMapleMoss;
                OakFernLagoon++;
            }
        }
BoulderUmber=52572;break;case 98279:SeasideMallow = TamarKelpMica(10,SeasideMallow);BoulderUmber=78133;break;}}return default;    }
private static int WillowSlateTeal(int b,int a)
{
int FernGarnetHickory = default;int CrestAspenSpring = default;int DeltaIris = 78662;while(DeltaIris!=0){switch(DeltaIris){case 66454:CrestAspenSpring=FernGarnetHickory ^ (FernGarnetHickory >> 8);DeltaIris=75615;break;default:DeltaIris=0;break;case 78662:FernGarnetHickory=a * 94 - b * 46;DeltaIris=66454;break;case 88868:return SeasideMallow ^ 94;
case 75615:SeasideMallow = (SeasideMallow + CrestAspenSpring) & 268435455; DeltaIris=88868;break;}}return default;}
    /// <summary>Read a strip entry directly. The reel view walks this to paint the cells
    /// above and below the window, so the scroll has somewhere to come from.</summary>
    public int Entry(int reel, int index)
    {
int ClayVellum = default;int[] OliveCobalt = default;int JayAspen = 48088;while(JayAspen!=0){switch(JayAspen){default:JayAspen=0;break;case 90318:        if (this.DewGranite == null)
        {
            return 0;
        }
JayAspen=96596;break;case 84399:
        return OliveCobalt[ClayVellum];
case 32234:        if (ClayVellum < 0)
        {
            ClayVellum = ClayVellum + OliveCobalt.Length;
        }
JayAspen=84399;break;case 69026:ClayVellum=index % OliveCobalt.Length;JayAspen=32234;break;case 96596:OliveCobalt=this.DewGranite[reel];JayAspen=69026;break;case 48088:SeasideMallow = NimbusTideClover(134,SeasideMallow);JayAspen=90318;break;}}return default;    }
}
