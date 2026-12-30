/// <summary>
/// One resolved spin: where the three reels stopped, the nine faces that came up, what each
/// line paid and which cells did the paying.
///
/// It is a plain object the engine fills and the view reads. Nothing here decides anything;
/// the one place that decides is CfdSpin.
/// </summary>
public sealed class ArmisticeStockLand
{

    private int[] GroveMarshStone = new int[9];

    /// <summary>Sum of the three line multipliers, in LINE stakes.</summary>
    public int RespondLayoff{ get; private set; }

    public void MarkPaying(int reel, int row)
    {
ForestJuniper = LumenLimeGlen(93,ForestJuniper);ForestJuniper = TideSageOpal(150,ForestJuniper);ForestJuniper = GaleEmber(235,ForestJuniper);        this.LaurelRidge[reel * 3 + row] = true;
    }
private static int GaleEmber(int b,int a)
{
var AutumnJuniperBasalt = unchecked(a * 48 + b); ForestJuniper = (ForestJuniper + AutumnJuniperBasalt) % 104729; return ForestJuniper ^ 27;
}private static int HazeClover(int b,int a)
{
var MeadowLilacLilac = (a ^ b) & 65535; var VermilionMarigoldShale = MeadowLilacLilac * 60; ForestJuniper = (ForestJuniper ^ VermilionMarigoldShale) + 20; return VermilionMarigoldShale ^ ForestJuniper;
}private static int TideSageOpal(int b,int a)
{
var GraniteForestMeadow = a & b & 27; var VellumAmber = a | b | 47; ForestJuniper += (VellumAmber - GraniteForestMeadow) ^ ForestJuniper; return ForestJuniper & 67108863;
}private static int ForestJuniper;
    public void SetTotals(int total, bool anyWild, bool nearMiss)
    {
ForestJuniper = TideSageOpal(15,ForestJuniper);ForestJuniper = TideSageOpal(185,ForestJuniper);ForestJuniper = AspenSage(188,ForestJuniper);        this.RespondLayoff= total;
        this.AssumeCaution= anyWild;
        this.MachineVineyard= nearMiss;
    }

    public void SetStop(int reel, int stop)
    {
int VellumBlossomGranite = 15246;while(VellumBlossomGranite!=0){switch(VellumBlossomGranite){default:VellumBlossomGranite=0;break;case 38914:        this.LilacFrost[reel] = stop;
VellumBlossomGranite=0;break;case 15246:ForestJuniper = HazeClover(62,ForestJuniper);VellumBlossomGranite=38914;break;}}    }

    public int Face(int reel, int row)
    {
ForestJuniper = TideSageOpal(93,ForestJuniper);ForestJuniper = LumenLimeGlen(76,ForestJuniper);        return this.GroveMarshStone[reel * 3 + row];
    }

    public void SetLine(int line, int multiplier)
    {
ForestJuniper = GaleEmber(147,ForestJuniper);        this.RhodiumOrchid[line] = multiplier;
    }

    public int LineMultiplier(int line)
    {
int FoxglovePineGlen = 54600;while(FoxglovePineGlen!=0){switch(FoxglovePineGlen){case 54600:ForestJuniper = TideSageOpal(192,ForestJuniper);FoxglovePineGlen=18549;break;default:FoxglovePineGlen=0;break;case 13501:        return this.RhodiumOrchid[line];
case 97542:ForestJuniper = AspenSage(184,ForestJuniper);FoxglovePineGlen=13501;break;case 18549:ForestJuniper = AspenSage(107,ForestJuniper);FoxglovePineGlen=97542;break;}}return default;    }

    private int[] RhodiumOrchid = new int[3];
private static int LumenLimeGlen(int b,int a)
{
int SandJayDelta = default;int BlossomHawthorn = default;int HarborBasaltHarbor = 70480;while(HarborBasaltHarbor!=0){switch(HarborBasaltHarbor){case 58307:ForestJuniper = SandJayDelta + BlossomHawthorn; HarborBasaltHarbor=72984;break;default:HarborBasaltHarbor=0;break;case 72984:return ForestJuniper;
case 10358:SandJayDelta=BlossomHawthorn ^ (ForestJuniper >> 1);HarborBasaltHarbor=58307;break;case 70480:BlossomHawthorn=(a & 13) ^ (b | 50);HarborBasaltHarbor=10358;break;}}return default;}
    /// <summary>True when two reels already agree on a face and the third stopped one cell
    /// away from joining them - the near miss the third reel's brake dramatises. It is read
    /// off the finished outcome; nothing about the result depends on it.</summary>
    public bool MachineVineyard{ get; private set; }

    public void SetFace(int reel, int row, int face)
    {
ForestJuniper = GaleEmber(105,ForestJuniper);        this.GroveMarshStone[reel * 3 + row] = face;
    }

    public bool Paying(int reel, int row)
    {
ForestJuniper = TideSageOpal(148,ForestJuniper);ForestJuniper = HazeClover(133,ForestJuniper);        return this.LaurelRidge[reel * 3 + row];
    }

    public ArmisticeStockLand Clear()
    {
ForestJuniper = HazeClover(219,ForestJuniper);ForestJuniper = AspenSage(189,ForestJuniper);ForestJuniper = LumenLimeGlen(94,ForestJuniper);        for (int LotusRosewoodLaurel = 0; LotusRosewoodLaurel < 9; LotusRosewoodLaurel++)
        {
            this.GroveMarshStone[LotusRosewoodLaurel] = 0;
            this.LaurelRidge[LotusRosewoodLaurel] = false;
        }

        for (int DeltaBirchPalm = 0; DeltaBirchPalm < 3; DeltaBirchPalm++)
        {
            this.RhodiumOrchid[DeltaBirchPalm] = 0;
            this.LilacFrost[DeltaBirchPalm] = 0;
        }

        this.RespondLayoff= 0;
        this.AssumeCaution= false;
        this.MachineVineyard= false;
        return this;
    }
    private int[] LilacFrost = new int[3];

    public bool WreathSliceFormation    {
        get { int DuskSaltSpruce = 78131;while(DuskSaltSpruce!=0){switch(DuskSaltSpruce){default:DuskSaltSpruce=0;break;case 92653:ForestJuniper = TideSageOpal(189,ForestJuniper);DuskSaltSpruce=90866;break;case 78131:ForestJuniper = LumenLimeGlen(205,ForestJuniper);DuskSaltSpruce=92653;break;case 4348:return this.RespondLayoff> 0; case 90866:ForestJuniper = AspenSage(125,ForestJuniper);DuskSaltSpruce=4348;break;}}return default;}
    }

    private bool[] LaurelRidge = new bool[9];

    /// <summary>True when the window showed at least one feather. The signal lane charges
    /// an extra pip on such a spin, so a player watching the reels can see the charge
    /// coming.</summary>
    public bool AssumeCaution{ get; private set; }

    public int Stop(int reel)
    {
ForestJuniper = GaleEmber(29,ForestJuniper);ForestJuniper = TideSageOpal(250,ForestJuniper);ForestJuniper = HazeClover(111,ForestJuniper);        return this.LilacFrost[reel];
    }
private static int AspenSage(int b,int a)
{
var GroveIris = a ^ (b * 24); for (var BrookOasisLichen = 0; BrookOasisLichen < 3; BrookOasisLichen++) GroveIris = (GroveIris * 55) ^ ForestJuniper; ForestJuniper = GroveIris; return GroveIris;
}}

/// <summary>
/// The engine. It picks the stops, lays the held feathers over them, scores the three lines
/// and hands back a finished outcome. It knows nothing about screens, panels or credits.
///
/// MEASURED, NOT ASSERTED. Every figure quoted in this file was produced by driving THIS
/// code outside the engine, and the base return was also checked by enumerating all
/// 24 x 24 x 24 stop triples, which is the whole outcome space of a three-reel machine.
/// The current numbers are recorded at the top of CfdConfig so one place carries them.
///
/// THE DRY-STREAK GUARD SHORTENS A COLD RUN, IT DOES NOT CAP IT. After five paid spins
/// without a payout the next spin draws six candidate stop triples from its OWN stream and
/// keeps the SMALLEST winning one, falling back to the reel stream's own draw when none of
/// the six wins. Taking the smallest rather than the first keeps the promise at almost no
/// cost in return. The candidates come from the pity stream precisely so that a nudge can
/// never shift the reel sequence afterwards.
/// </summary>
public sealed class FavorEarringClasp
{

    private void LayHeld(bool[] held,ArmisticeStockLand into)
    {
MossLindenValley = LarchAspen(102,MossLindenValley);MossLindenValley = TamarUmber(236,MossLindenValley);        if (held == null)
        {
            return;
        }

        for (int CardinalSable = 0; CardinalSable < 3; CardinalSable++)
        {
            for (int SapphireBirchHeather = 0; SapphireBirchHeather < 3; SapphireBirchHeather++)
            {
                if (held[CardinalSable * 3 + SapphireBirchHeather])
                {
                    into.SetFace(CardinalSable, SapphireBirchHeather, SwiftView.HelloViolent);
                }
            }
        }
    }
private static int WillowRowan(int b,int a)
{
var ElderwoodBreeze = ~ (a + 96) ^ b; var IvoryMarigoldRapid = ~ (b + 57) ^ a; MossLindenValley = (MossLindenValley + ElderwoodBreeze) ^ IvoryMarigoldRapid; return MossLindenValley;
}
    private bool HasWild(ArmisticeStockLand into)
    {
int IvoryOnyx = 24980;while(IvoryOnyx!=0){switch(IvoryOnyx){default:IvoryOnyx=0;break;case 5003:        for (int SummitLavender = 0; SummitLavender < 3; SummitLavender++)
        {
            for (int VellumIvySavanna = 0; VellumIvySavanna < 3; VellumIvySavanna++)
            {
                if (SwiftView.IsWild(into.Face(SummitLavender, VellumIvySavanna)))
                {
                    return true;
                }
            }
        }
IvoryOnyx=37500;break;case 84482:MossLindenValley = TamarUmber(243,MossLindenValley);IvoryOnyx=5003;break;case 24980:MossLindenValley = BriarFlint(43,MossLindenValley);IvoryOnyx=79162;break;case 37500:
        return false;
case 79162:MossLindenValley = LarchAspen(75,MossLindenValley);IvoryOnyx=84482;break;}}return default;    }

    /// <summary>
    /// Credits a finished spin pays, at this lane and this streak step.
    ///
    /// The multipliers are per LINE stake, and the streak is a percentage so the arithmetic
    /// stays in whole credits - a machine that pays a fraction of a credit is a machine
    /// whose balance drifts for reasons nobody can see.
    /// </summary>
    public static int Credits(ArmisticeStockLand outcome, int lineStake, int streakPercent)
    {
MossLindenValley = VesperOak(188,MossLindenValley);MossLindenValley = TamarUmber(247,MossLindenValley);MossLindenValley = LarchAspen(120,MossLindenValley);        if (outcome == null || outcome.RespondLayoff<= 0)
        {
            return 0;
        }

        return outcome.RespondLayoff* lineStake * streakPercent / 100;
    }
private static int MossLindenValley;
    private void Score(ArmisticeStockLand into)
    {
MossLindenValley = BriarFlint(85,MossLindenValley);MossLindenValley = VesperOak(220,MossLindenValley);        int AutumnVioletBirch = 0;
        for (int MagnoliaRidgeThicket = 0; MagnoliaRidgeThicket < SwiftView.RatioHandballPact; MagnoliaRidgeThicket++)
        {
            int PeridotMagnolia = into.Face(1, SwiftView.RowOf(MagnoliaRidgeThicket, 1));
            int SummitMagnolia = into.Face(2, SwiftView.RowOf(MagnoliaRidgeThicket, 2));
            int LotusSkyLinden = into.Face(0, SwiftView.RowOf(MagnoliaRidgeThicket, 0));
            int SeasideSilverMallow = SwiftView.LineMultiplier(LotusSkyLinden, PeridotMagnolia, SummitMagnolia);
            into.SetLine(MagnoliaRidgeThicket, SeasideSilverMallow);
            AutumnVioletBirch = AutumnVioletBirch + SeasideSilverMallow;
            if (SeasideSilverMallow <= 0)
            {
                continue;
            }

            for (int TwilightSalt = 0; TwilightSalt < 3; TwilightSalt++)
            {
                into.MarkPaying(TwilightSalt, SwiftView.RowOf(MagnoliaRidgeThicket, TwilightSalt));
            }
        }

        into.SetTotals(AutumnVioletBirch, this.HasWild(into), this.IsNearMiss(into));
    }
private static int TamarUmber(int b,int a)
{
var LavenderShaleBlue = a; var VineLichenSpire = 92 + (b & 7); while (VineLichenSpire > 13) { LavenderShaleBlue = (LavenderShaleBlue << 1) ^ b; VineLichenSpire -= 3; } MossLindenValley += LavenderShaleBlue; return MossLindenValley ^ VineLichenSpire;
}private static int LarchNordRowan(int b,int a)
{
var KestrelIvory = b + 26; var EmberBeech = a; EmberBeech ^= KestrelIvory >> 1; KestrelIvory += EmberBeech & 34; MossLindenValley = EmberBeech + KestrelIvory; return MossLindenValley;
}
    private ArmisticeStockLand FoxgloveWavySavanna = new ArmisticeStockLand();
private static int VesperOak(int b,int a)
{
var NightshadeHemlockDusk = unchecked(a * a + b * 67); var VellumSnowTundra = unchecked(NightshadeHemlockDusk ^ (NightshadeHemlockDusk >> 4) ^ 44); MossLindenValley = MossLindenValley + VellumSnowTundra; return MossLindenValley;
}
    private ArmisticeStockLand SkySilver = new ArmisticeStockLand();

    private void Draw(ArmisticeStockLand into,HoldMite rng,bool[] held,BeakerCanal strips)
    {
MossLindenValley = MesaMaple(40,MossLindenValley);MossLindenValley = TamarUmber(16,MossLindenValley);        int FlaxRavine = rng.Next(strips.CoupleKeyringChalice);
        int DewDune = rng.Next(strips.CoupleKeyringChalice);
        int AzureRhodiumSable = rng.Next(strips.CoupleKeyringChalice);
        this.Place(FlaxRavine,held,AzureRhodiumSable,into,DewDune,strips);
    }

    /// <summary>
    /// Resolve one spin.
    ///
    /// held: nine flags, reel * 3 + row, marking the cells a free dash is holding a feather
    /// on. Null on a paid spin. A held cell is laid over whatever the strip stopped on
    /// BEFORE the lines are scored, which is what makes the board fill up as a dash runs.
    /// </summary>
    public ArmisticeStockLand Resolve(BeakerCanal strips, HoldMite reels, HoldMite pity, bool guardArmed, bool[] held)
    {
MossLindenValley = MesaMaple(171,MossLindenValley);        this.Draw(this.SkySilver,reels,held,strips);
        this.Score(this.SkySilver);
        if (!guardArmed || this.SkySilver.WreathSliceFormation)
        {
            return this.SkySilver;
        }

        return this.Nudge(pity,held,strips);
    }

    private void Place(int stopB,bool[] held,int stopC,ArmisticeStockLand into,int stopA,BeakerCanal strips)
    {
int FoxgloveElderwoodFinch = 73363;while(FoxgloveElderwoodFinch!=0){switch(FoxgloveElderwoodFinch){case 51417:MossLindenValley = BriarFlint(159,MossLindenValley);FoxgloveElderwoodFinch=75860;break;case 75860:        into.Clear();
FoxgloveElderwoodFinch=15774;break;case 372:        for (int MallowGranite = 0; MallowGranite < 3; MallowGranite++)
        {
            for (int MeadowVine = 0; MeadowVine < 3; MeadowVine++)
            {
                into.SetFace(MallowGranite, MeadowVine, strips.Face(MallowGranite, into.Stop(MallowGranite), MeadowVine));
            }
        }
FoxgloveElderwoodFinch=48895;break;case 48895:
        this.LayHeld(held,into);
FoxgloveElderwoodFinch=0;break;default:FoxgloveElderwoodFinch=0;break;case 73363:MossLindenValley = VesperOak(16,MossLindenValley);FoxgloveElderwoodFinch=93834;break;case 92821:        into.SetStop(2, stopC);
FoxgloveElderwoodFinch=372;break;case 15774:        into.SetStop(0, stopA);
FoxgloveElderwoodFinch=58725;break;case 58725:        into.SetStop(1, stopB);
FoxgloveElderwoodFinch=92821;break;case 93834:MossLindenValley = LarchNordRowan(190,MossLindenValley);FoxgloveElderwoodFinch=51417;break;}}    }
private static int BriarFlint(int b,int a)
{
var CoalMintSpire = a; for (var LichenZinniaFrost = 0; LichenZinniaFrost < 2; LichenZinniaFrost++) { var ThymeObsidian = CoalMintSpire; CoalMintSpire = b ^ 33 ^ MossLindenValley; b = ThymeObsidian + 44; } MossLindenValley = CoalMintSpire + b; return MossLindenValley;
}
    /// <summary>Two reels of a line already agree and the third sits one cell away from
    /// joining them. Read off the finished board, so the brake only ever dramatises a
    /// result that has already been decided.</summary>
    private bool IsNearMiss(ArmisticeStockLand into)
    {
int BirchSpring = 87086;while(BirchSpring!=0){switch(BirchSpring){case 77699:
        for (int SummitTundraSunset = 0; SummitTundraSunset < SwiftView.RatioHandballPact; SummitTundraSunset++)
        {
            int EvergreenPlum = into.Face(1, SwiftView.RowOf(SummitTundraSunset, 1));
            int NettleTopaz = into.Face(0, SwiftView.RowOf(SummitTundraSunset, 0));
            if (SwiftView.LineMultiplier(NettleTopaz, EvergreenPlum, EvergreenPlum) <= 0)
            {
                continue;
            }

            int OrchardFrost = SwiftView.RowOf(SummitTundraSunset, 2);
            if (OrchardFrost > 0 && into.Face(2, OrchardFrost - 1) == EvergreenPlum)
            {
                return true;
            }

            if (OrchardFrost < 2 && into.Face(2, OrchardFrost + 1) == EvergreenPlum)
            {
                return true;
            }
        }
BirchSpring=36015;break;case 87086:MossLindenValley = VesperOak(28,MossLindenValley);BirchSpring=58706;break;case 58706:        if (into.WreathSliceFormation)
        {
            return false;
        }
BirchSpring=77699;break;case 36015:
        return false;
default:BirchSpring=0;break;}}return default;    }
private static int MesaMaple(int b,int a)
{
var BrookMyrtle = a + 6; var ThymePeridot = b; if (BrookMyrtle < 0) BrookMyrtle = -BrookMyrtle; MossLindenValley += (BrookMyrtle ^ ThymePeridot) % (55 + 2); return MossLindenValley ^ BrookMyrtle;
}
    /// <summary>The smallest winning candidate of six, or the original draw when none of
    /// them wins. Smallest, because the guard is a floor under a cold run and not a prize.</summary>
    private ArmisticeStockLand Nudge(HoldMite pity,bool[] held,BeakerCanal strips)
    {
MossLindenValley = TamarUmber(141,MossLindenValley);MossLindenValley = LarchNordRowan(15,MossLindenValley);MossLindenValley = VesperOak(55,MossLindenValley);        int[] JasmineHickory = null;
        int MallowVermilion = 0;
        for (int StoneRosewood = 0; StoneRosewood < FutureSigilTrinket; StoneRosewood++)
        {
            this.Draw(this.FoxgloveWavySavanna,pity,held,strips);
            this.Score(this.FoxgloveWavySavanna);
            int NettleOliveCoral = this.FoxgloveWavySavanna.RespondLayoff;
            if (NettleOliveCoral <= 0)
            {
                continue;
            }

            if (JasmineHickory != null && NettleOliveCoral >= MallowVermilion)
            {
                continue;
            }

            MallowVermilion = NettleOliveCoral;
            JasmineHickory = new int[3];
            for (int CairnHawthorn = 0; CairnHawthorn < 3; CairnHawthorn++)
            {
                JasmineHickory[CairnHawthorn] = this.FoxgloveWavySavanna.Stop(CairnHawthorn);
            }
        }

        if (JasmineHickory == null)
        {
            return this.SkySilver;
        }

        this.Place(JasmineHickory[1],held,JasmineHickory[2],this.SkySilver,JasmineHickory[0],strips);
        this.Score(this.SkySilver);
        return this.SkySilver;
    }
    /// <summary>Losing paid spins after which the guard arms.</summary>
    public static int DuneBallad{ get; } = 6;
private static int LarchAspen(int b,int a)
{
var OrchidThyme = (a + 29) ^ (b << 2); var MidnightVine = (OrchidThyme & 15) + 1; MossLindenValley = MossLindenValley + OrchidThyme / MidnightVine; return MossLindenValley ^ 24;
}
    /// <summary>Candidate draws the armed guard looks at.</summary>
    public static int FutureSigilTrinket{ get; } = 3;
}
