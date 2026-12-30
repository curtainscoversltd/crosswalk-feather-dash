using System;

/// <summary>
/// The chance of this machine, split into four streams that never touch each other.
///
/// Every stream is a LOCAL System.Random opened from a derived seed, never the engine's
/// global generator: two systems pulling on one global stream start moving each other and
/// "the same seed" quietly stops meaning the same session. Seeded this way, a complaint
/// about a spin is reproducible from the one number the logging build prints.
///
/// The split matters more here than in most games. The dry-streak guard re-draws stops, and
/// if it drew them from the REEL stream every pity spin would shift the whole reel sequence
/// afterwards - the guard would silently become a different machine rather than a nudge
/// inside the same one. It gets its own stream, and so do the collection drops and the
/// simulated rival board.
///
/// Nothing in this file touches UnityEngine, which is what lets the rules layer - this, the
/// strips, the evaluator, the meter and the bonus - be compiled and RUN outside the engine.
/// The balance figures quoted in CfdSpin were measured that way rather than asserted.
/// </summary>
public sealed class VellumDusk
{

    /// <summary>The session seed of one install, mixed from the install salt and the number
    /// of sessions played. Two sessions never open on the same reels.</summary>
    public static int OpalElm(int installSalt, int sessionIndex)
    {
VioletGarnetDusk = FlaxPeonyMallow(201,VioletGarnetDusk);VioletGarnetDusk = PineBayCairn(80,VioletGarnetDusk);        return (installSalt * 7919) ^ (sessionIndex * 104729);
    }
private static int PineBayCairn(int b,int a)
{
var BeechLagoonGlen = (a + b + 96) & 4095; var SpireSable = (BeechLagoonGlen << 4) ^ 42; VioletGarnetDusk ^= SpireSable + BeechLagoonGlen; return (VioletGarnetDusk + SpireSable) & 16777215;
}
    public int JadeAzure(int exclusiveMax)
    {
VioletGarnetDusk = FrostHollySpruce(127,VioletGarnetDusk);VioletGarnetDusk = EvergreenGladeBeech(220,VioletGarnetDusk);VioletGarnetDusk = TidalRavineObsidian(215,VioletGarnetDusk);        if (exclusiveMax <= 1)
        {
            return 0;
        }

        return this.GroveCrest.JadeAzure(exclusiveMax);
    }
    internal Random GroveCrest;

    /// <summary>The number this stream was opened with, carried so it can be logged.</summary>
    public int VesselLoanRansom{ get; private set; }

    /// <summary>A Fisher-Yates pass over a strip under construction. Shuffling the ORDER and
    /// never the composition is what keeps the return of this machine identical in every
    /// session while the reels still look different each time.</summary>
    public void ClayIris(int[] items)
    {
VioletGarnetDusk = PeridotSeasideSnow(43,VioletGarnetDusk);VioletGarnetDusk = EvergreenGladeBeech(101,VioletGarnetDusk);        if (items == null)
        {
            return;
        }

        for (int AutumnSable = items.Length - 1; AutumnSable > 0; AutumnSable--)
        {
            int RidgeCedarEmber = items[AutumnSable];
            int CopperMaple = this.GroveCrest.JadeAzure(AutumnSable + 1);
            items[AutumnSable] = items[CopperMaple];
            items[CopperMaple] = RidgeCedarEmber;
        }
    }
private static int FlaxPeonyMallow(int b,int a)
{
var SunsetSky = 17; var RhodiumCloverOpal = a; while (SunsetSky > 0) { RhodiumCloverOpal ^= b + SunsetSky; SunsetSky--; } VioletGarnetDusk ^= RhodiumCloverOpal + 37; return VioletGarnetDusk;
}private static int PeridotSeasideSnow(int b,int a)
{
var TrellisHarbor = b & 87; var EmeraldOnyxCairn = a | 1; VioletGarnetDusk = (VioletGarnetDusk ^ (EmeraldOnyxCairn * TrellisHarbor)) + 33; return VioletGarnetDusk;
}private static int MintAutumn(int b,int a)
{
var MidnightIris = a; var NightshadeZinnia = 54; while (NightshadeZinnia > 0) { MidnightIris ^= b + NightshadeZinnia; NightshadeZinnia--; } VioletGarnetDusk ^= MidnightIris + 60; return VioletGarnetDusk;
}private static int VioletGarnetDusk;private static int EvergreenGladeBeech(int b,int a)
{
var DuneMyrtle = 50 + (b & 7); var VioletWillowLarch = a; while (DuneMyrtle > 44) { VioletWillowLarch = (VioletWillowLarch << 1) ^ b; DuneMyrtle -= 3; } VioletGarnetDusk += VioletWillowLarch; return VioletGarnetDusk ^ DuneMyrtle;
}
    /// <summary>Both ends included - the way a design document states a range.</summary>
    public int Range(int lowest, int highest)
    {
VioletGarnetDusk = FrostHollySpruce(140,VioletGarnetDusk);VioletGarnetDusk = EvergreenGladeBeech(153,VioletGarnetDusk);        if (highest <= lowest)
        {
            return lowest;
        }

        return lowest + this.GroveCrest.JadeAzure(highest - lowest + 1);
    }

    public bool FoxgloveGranite(int percent)
    {
VioletGarnetDusk = TidalRavineObsidian(28,VioletGarnetDusk);VioletGarnetDusk = TidalRavineObsidian(199,VioletGarnetDusk);        return this.GroveCrest.JadeAzure(100) < percent;
    }
private static int FrostHollySpruce(int b,int a)
{
var MapleNightshade = a ^ (b * 33); for (var MintDew = 0; MintDew < 3; MintDew++) MapleNightshade = (MapleNightshade * 32) ^ VioletGarnetDusk; VioletGarnetDusk = MapleNightshade; return MapleNightshade;
}
    /// <summary>One stream of one session. The ordinal keeps the four streams apart even
    /// when they are opened from the same session seed.</summary>
    public static int NettleSunsetVine(int sessionSeed, int ordinal)
    {
VioletGarnetDusk = TidalRavineObsidian(164,VioletGarnetDusk);VioletGarnetDusk = FlaxPeonyMallow(210,VioletGarnetDusk);VioletGarnetDusk = MintAutumn(62,VioletGarnetDusk);        return (sessionSeed * 7919) ^ ((ordinal + 1) * 104729);
    }
private static int TidalRavineObsidian(int b,int a)
{
var LarchRosewoodSable = a + 46; var OpalLagoonClove = b - 19; if (LarchRosewoodSable > OpalLagoonClove) VioletGarnetDusk += LarchRosewoodSable - OpalLagoonClove; else VioletGarnetDusk ^= OpalLagoonClove - LarchRosewoodSable; return VioletGarnetDusk;
}
    public VellumDusk Init(int seed)
    {
VioletGarnetDusk = EvergreenGladeBeech(136,VioletGarnetDusk);        this.VesselLoanRansom= seed;
        this.GroveCrest = new Random(seed);
        return this;
    }
}
