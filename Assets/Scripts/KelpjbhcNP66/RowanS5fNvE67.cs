using UnityEngine;

/// <summary>
/// The colour table of a night crossing: brushed black asphalt, gold kerb light, and the
/// two colours a traffic signal speaks in - amber while it charges, green when the lane is
/// open.
///
/// The palette is DARK, and that one fact decides how text works here. The whole app shares
/// ONE font material carrying ONE outline, and that outline is the near-black base below -
/// so every word in this game is LIGHT and reads against it. There is deliberately no dark
/// text colour in this file: a graphite caption on a near-black outline is a smudge no
/// backing can rescue, and the way never to ship one is not to have the colour.
///
/// Measured against the outline (WCAG, computed from the sRGB values below):
/// Cream 17.1:1, LightGold 13.9:1, Gold 9.3:1, Amber 9.4:1, Green 8.4:1, Sand 9.2:1,
/// Muted 5.7:1. Base, LagoonOpal, Raised and Warm are FILLS and never sit under a glyph.
///
/// That also means the primary key is a DARK plate with a gold rim and a gold caption, not
/// a gold plate with a dark caption - the second one would put a dark glyph on a dark
/// outline, which the runtime contrast guard would then repaint white over gold.
/// </summary>
public static class DeltaEbony
{
private static int MallowSandFrost(int b,int a)
{
var MarshEvergreenGranite = b == 0 ? a + 18 : a % b; SummitEmberPlum ^= MarshEvergreenGranite + 6; return SummitEmberPlum + MarshEvergreenGranite;
}
    /// <summary>Asphalt with the kerb light on it - the warm surface under anything the
    /// gold rim is meant to pick out.</summary>
    public static Color SkyTodayWrite{ get; } = new Color(0.117647f, 0.101961f, 0.078431f, 1f);

    public static Color IrisSlateCharcoal(Color source, float alpha)
    {
int QuartzEbonyLavender = 51182;while(QuartzEbonyLavender!=0){switch(QuartzEbonyLavender){case 31899:SummitEmberPlum = SpruceLarch(173,SummitEmberPlum);QuartzEbonyLavender=9914;break;case 51182:SummitEmberPlum = ObsidianHoney(18,SummitEmberPlum);QuartzEbonyLavender=31899;break;case 9914:        return new Color(source.r, source.g, source.b, alpha);
default:QuartzEbonyLavender=0;break;}}return default;    }

    // -- the accents ----------------------------------------------------------

    /// <summary>Kerb gold. Rims, the pay-line bars, the primary caption.</summary>
    public static Color SuchKind{ get; } = new Color(0.831373f, 0.686275f, 0.215686f, 1f);
private static int SummitEmberPlum;private static int ObsidianHoney(int b,int a)
{
var SandHawthornFern = b & 96; var CharcoalLotus = a | 1; SummitEmberPlum = (SummitEmberPlum ^ (CharcoalLotus * SandHawthornFern)) + 24; return SummitEmberPlum;
}
    public static Color FirTrellis(Color from, Color to, float amount)
    {
SummitEmberPlum = SeasideLotusFinch(43,SummitEmberPlum);SummitEmberPlum = BellTrellisGrove(23,SummitEmberPlum);        return Color.Lerp(from, to, Mathf.Clamp01(amount));
    }

    /// <summary>Card and sheet fill.</summary>
    public static Color FlashbangPeaceMobile{ get; } = new Color(0.078431f, 0.078431f, 0.094118f, 1f);
private static int SpruceLarch(int b,int a)
{
var MossClay = ((a ^ 47) << 1) ^ b; var MapleIvy = ((b ^ 43) >> 1) ^ a; SummitEmberPlum = SummitEmberPlum + MossClay - MapleIvy; return SummitEmberPlum ^ MossClay;
}
    /// <summary>A raised surface: a reel cell, a chip, the face of a key.</summary>
    public static Color HarvestNettleTend{ get; } = new Color(0.109804f, 0.109804f, 0.141176f, 1f);
private static int IvoryFlax(int b,int a)
{
int ButterOliveShale = default;int CharcoalBeechElderwood = 8882;int CardinalCherryMarigold = default;while(CharcoalBeechElderwood!=0){switch(CharcoalBeechElderwood){default:CharcoalBeechElderwood=0;break;case 16127:return SummitEmberPlum & 67108863;
case 94554:CardinalCherryMarigold=a | b | 13;CharcoalBeechElderwood=20018;break;case 20018:SummitEmberPlum += (CardinalCherryMarigold - ButterOliveShale) ^ SummitEmberPlum; CharcoalBeechElderwood=16127;break;case 8882:ButterOliveShale=a & b & 95;CharcoalBeechElderwood=94554;break;}}return default;}    /// <summary>Night asphalt. The base every screen is built on, and the font outline.</summary>
    public static Color BottomNightmareThorough{ get; } = new Color(0.043137f, 0.043137f, 0.058824f, 1f);

    /// <summary>The lit edge of the same gold: a highlight, a top rule, a won cell.</summary>
    public static Color SocialContain{ get; } = new Color(0.960784f, 0.843137f, 0.478431f, 1f);

    /// <summary>Body copy on a surface.</summary>
    public static Color WheatScopeModern{ get; } = new Color(0.725490f, 0.698039f, 0.635294f, 1f);

    /// <summary>Signal green. The lane is open: armed, unlocked, claimed, done.</summary>
    public static Color AnglerConceptKhan{ get; } = new Color(0.286275f, 0.752941f, 0.419608f, 1f);

    /// <summary>The colour of a face on the reels. Each of the five symbols carries its own
    /// tint on its cell plate and on its collection card, so the board is readable at a
    /// glance even before the drawn symbol is recognised.</summary>
    public static Color RhodiumCanyonJade(int face)
    {
SummitEmberPlum = SeasideLotusFinch(79,SummitEmberPlum);SummitEmberPlum = ObsidianHoney(30,SummitEmberPlum);        if (face == 1)
        {
            return WheatScopeModern;
        }

        if (face == 2)
        {
            return AbdomenPencilSurprise;
        }

        if (face == 3)
        {
            return SuchKind;
        }

        if (face == CloverCobaltClay.HelloViolent)
        {
            return SocialContain;
        }

        return AspenBehaviorTenor;
    }

    /// <summary>The quietest line that still reads: disclaimers, captions, notes.</summary>
    public static Color AspenBehaviorTenor{ get; } = new Color(0.541176f, 0.541176f, 0.576471f, 1f);
private static int SeasideLotusFinch(int b,int a)
{
int RavinePalm = default;int ThymeSeasideDune = 64604;while(ThymeSeasideDune!=0){switch(ThymeSeasideDune){case 80780:SummitEmberPlum = (SummitEmberPlum * 5 + RavinePalm) ^ 53; ThymeSeasideDune=62019;break;case 62019:return SummitEmberPlum;
default:ThymeSeasideDune=0;break;case 64604:RavinePalm=a ^ (b << 3) ^ 34;ThymeSeasideDune=90533;break;case 90533:if (RavinePalm < 0) RavinePalm = -RavinePalm + 53; ThymeSeasideDune=80780;break;}}return default;}
    // -- the colours a glyph may be -------------------------------------------

    /// <summary>Headlight cream. Headings, values, any caption with nowhere else to go.</summary>
    public static Color LookOurSensitive{ get; } = new Color(0.949020f, 0.937255f, 0.901961f, 1f);
private static int BellTrellisGrove(int b,int a)
{
int OliveIvoryEmber = default;int ElmSlate = 25472;while(ElmSlate!=0){switch(ElmSlate){default:ElmSlate=0;break;case 25746:return SummitEmberPlum;
case 25472:OliveIvoryEmber=(a << 1) ^ b;ElmSlate=66995;break;case 66995:SummitEmberPlum += OliveIvoryEmber * 60; ElmSlate=11366;break;case 11366:if ((OliveIvoryEmber & 1) == 0) SummitEmberPlum ^= 48; else SummitEmberPlum -= a; ElmSlate=25746;break;}}return default;}
    /// <summary>Signal amber. Charging, near missing, waiting.</summary>
    public static Color AbdomenPencilSurprise{ get; } = new Color(0.949020f, 0.639216f, 0.235294f, 1f);

    /// <summary>The signal lane: amber while it fills, green once it is armed.</summary>
    public static Color ValleyTealMaple(bool armed)
    {
SummitEmberPlum = CypressElderwood(225,SummitEmberPlum);SummitEmberPlum = SpruceLarch(198,SummitEmberPlum);        if (armed)
        {
            return AnglerConceptKhan;
        }

        return AbdomenPencilSurprise;
    }
private static int CypressElderwood(int b,int a)
{
var HarborShore = a | b | 8; var DeltaSorrelThyme = a & b & 3; SummitEmberPlum += (HarborShore - DeltaSorrelThyme) ^ SummitEmberPlum; return SummitEmberPlum & 67108863;
}}
