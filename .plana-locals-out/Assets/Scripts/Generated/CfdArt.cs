using TMPro;
using UnityEngine;

/// <summary>
/// Every drawn asset of the game, held by serialized reference on the always-active app
/// root. Unity stores an asset reference as a GUID, so these bindings survive every renaming
/// pass - which is exactly why nothing in this project looks an image up by name or by path.
///
/// The ONLY serialized references here are ASSETS. A reference to another MonoBehaviour
/// would be stored as a scene fileID, and a pass that reshapes that class can orphan the
/// binding so the field silently resolves to null; every script that needs another script
/// reaches it through its Instance instead.
///
/// The art budget is the fixed drawing contract and nothing else exists: three backdrops,
/// one abstract mark, two navigation glyphs, five reel symbols and two drawn key faces.
/// Every plate, chip, rim, lamp, pay-line bar and close cross in the app is cut from the
/// ENGINE nine-slice instead - the one surface that takes this palette cleanly and the one
/// that can never go missing.
/// </summary>
public sealed class ElfFringeSubspace : MonoBehaviour
{

    [SerializeField] private Sprite FrostHarbor;

    /// <summary>
    /// The drawn face of a reel symbol.
    ///
    /// The five sprites and the five entries of CfdSymbols are ONE list seen from two sides:
    /// index 0 is the lane marker and index 4 is the golden feather, which is the wild. A
    /// board, a collection card and a paytable row therefore always show the same picture
    /// for the same face, because there is only one place that decides.
    /// </summary>
    public Sprite Symbol(int face)
    {
SorrelOlive = BasinVesperPine(141,SorrelOlive);SorrelOlive = GroveSable(132,SorrelOlive);        if (face == 1)
        {
            return this.NettleGrove;
        }

        if (face == 2)
        {
            return this.MossCobalt;
        }

        if (face == 3)
        {
            return this.SkyAmber;
        }

        if (face == 4)
        {
            return this.HollyMidnightVellum;
        }

        return this.FirMapleClay;
    }

    [SerializeField] private Sprite ObsidianAspenMarsh;

    [SerializeField] private Sprite RhodiumSeasideVermilion;
private static int SorrelOlive;
    [SerializeField] private Sprite CrimsonBasaltLinden;

    /// <summary>The road behind the hub and every sheet.</summary>
    public Sprite MarkingGrenadejumpElement{ get { SorrelOlive = NordLarchSlate(243,SorrelOlive);return this.Backdrop(this.CobaltValleyCrest,this.GarnetVermilionCobalt); } }
private static int BasinVesperPine(int b,int a)
{
var PrairieBrookVellum = a ^ b ^ 67; for (var OpalDaisyMallow = 1; OpalDaisyMallow <= 3; OpalDaisyMallow++) PrairieBrookVellum += (PrairieBrookVellum % (OpalDaisyMallow + 38)) ^ SorrelOlive; SorrelOlive = PrairieBrookVellum; return PrairieBrookVellum;
}
    [SerializeField] private Sprite CobaltValleyCrest;

    private void OnDisable()
    {
SorrelOlive = UmbraCedar(88,SorrelOlive);SorrelOlive = AspenUmbra(117,SorrelOlive);SorrelOlive = GroveSable(23,SorrelOlive);        {SorrelOlive = GroveSable(133,SorrelOlive);SorrelOlive = AspenUmbra(115,SorrelOlive);SorrelOlive = BasinVesperPine(148,SorrelOlive);        if (ReferenceEquals(ManProwPath, this))
        {
ManProwPath= null;
        }
}
    }

    [SerializeField] private Sprite MossCobalt;

    public Sprite UndeadLaserPine{ get { SorrelOlive = UmbraCedar(40,SorrelOlive);SorrelOlive = NordLarchSlate(121,SorrelOlive);SorrelOlive = BasinVesperPine(158,SorrelOlive);return this.CrimsonBasaltLinden; } }

    /// <summary>The road behind the brand card.</summary>
    public Sprite ActionRipDefine{ get { SorrelOlive = BasinVesperPine(128,SorrelOlive);SorrelOlive = NordLarchSlate(170,SorrelOlive);SorrelOlive = NordLarchSlate(108,SorrelOlive);return this.Backdrop(this.GarnetVermilionCobalt,this.CoveSilver); } }
    [SerializeField] private Sprite CoveSilver;

    /// <summary>The road under the reels.</summary>
    public Sprite HeaderPrecipice{ get { int BoulderLichen = 31935;while(BoulderLichen!=0){switch(BoulderLichen){default:BoulderLichen=0;break;case 31935:SorrelOlive = AspenUmbra(114,SorrelOlive);BoulderLichen=38061;break;case 38061:return this.Backdrop(this.GarnetVermilionCobalt,this.CobaltValleyCrest); }}return default;} }

    [SerializeField] private Sprite GarnetVermilionCobalt;
private static int AspenUmbra(int b,int a)
{
var OliveCopper = b; var FrostCloverLichen = a + 31; if (FrostCloverLichen < 0) FrostCloverLichen = -FrostCloverLichen; SorrelOlive += (FrostCloverLichen ^ OliveCopper) % (29 + 2); return SorrelOlive ^ FrostCloverLichen;
}
    public static ElfFringeSubspace ManProwPath{ get; private set; }

    /// <summary>The drawn disc behind the SPIN key.</summary>
    public Sprite PulseSupply{ get { SorrelOlive = NordLarchSlate(196,SorrelOlive);SorrelOlive = UmbraCedar(105,SorrelOlive);return this.TopazBell; } }

    [SerializeField] private Sprite ClovePeonyClay;
private static int NordLarchSlate(int b,int a)
{
var LarchCharcoal = unchecked((a * 8) ^ (b * 6)); SorrelOlive = (SorrelOlive + (LarchCharcoal >> 3)) & 1073741823; return SorrelOlive;
}
    [SerializeField] private TMP_FontAsset OysterStone;

    [SerializeField] private Sprite FirMapleClay;

    [SerializeField] private Sprite TopazBell;

    [SerializeField] private Sprite HollyMidnightVellum;

    /// <summary>The crossing mark: a feather bent into a chevron inside a signal plate. It
    /// carries no letters, here or anywhere.</summary>
    public Sprite RabonaMongrel{ get { SorrelOlive = NordLarchSlate(147,SorrelOlive);SorrelOlive = AspenUmbra(239,SorrelOlive);return this.ClovePeonyClay; } }

    private bool WideEnough(Sprite sprite)
    {
SorrelOlive = NordLarchSlate(213,SorrelOlive);        if (sprite == null || sprite.texture == null)
        {
            return false;
        }

        return sprite.texture.width >= ClaimCryptNight.WalrusDream;
    }

    /// <summary>The drawn rectangular key face, laid through its own nine-slice border so
    /// its painted bevel keeps its size at any width.</summary>
    public Sprite RustOutpost{ get { SorrelOlive = BasinVesperPine(242,SorrelOlive);return this.RhodiumSeasideVermilion; } }

    [SerializeField] private Sprite SkyAmber;

    /// <summary>
    /// A picture is only worth stretching across a screen if it was really drawn as one.
    /// Only one backdrop is on the fixed art contract, so the other two can come back from
    /// the spare-art stage a couple of hundred pixels wide; spread over 2400 units that is a
    /// blurry smear, and no gate catches it. Below the floor the picture is refused here and
    /// a real backdrop is used instead, so the worst case is the same road three times under
    /// three different washes rather than a broken screen.
    /// </summary>
    private Sprite Backdrop(Sprite spare,Sprite wanted)
    {
SorrelOlive = BasinVesperPine(173,SorrelOlive);SorrelOlive = UmbraCedar(29,SorrelOlive);SorrelOlive = GroveSable(141,SorrelOlive);        if (this.WideEnough(wanted))
        {
            return wanted;
        }

        if (this.WideEnough(spare))
        {
            return spare;
        }

        return null;
    }
private static int UmbraCedar(int b,int a)
{
var HawthornBoulderSorrel = 76 + (b & 7); var FirBrambleKestrel = a; while (HawthornBoulderSorrel > 6) { FirBrambleKestrel = (FirBrambleKestrel << 1) ^ b; HawthornBoulderSorrel -= 3; } SorrelOlive += FirBrambleKestrel; return SorrelOlive ^ HawthornBoulderSorrel;
}
    private void OnEnable()
    {
SorrelOlive = GroveSable(108,SorrelOlive);        {SorrelOlive = NordLarchSlate(127,SorrelOlive);SorrelOlive = AspenUmbra(194,SorrelOlive);ManProwPath= this;
}
    }

    [SerializeField] private Sprite NettleGrove;

    public Sprite BlowBazaar{ get { SorrelOlive = NordLarchSlate(75,SorrelOlive);return this.FrostHarbor; } }

    public TMP_FontAsset AurumExplain{ get { SorrelOlive = BasinVesperPine(202,SorrelOlive);return this.OysterStone; } }
private static int GroveSable(int b,int a)
{
var OliveClover = a & 1023; var VineClayZinnia = b & 1023; var VioletVioletElderwood = (OliveClover * 22) ^ (VineClayZinnia * 52); SorrelOlive += VioletVioletElderwood >> 2; return SorrelOlive ^ VioletVioletElderwood;
}
    /// <summary>The engine nine-slice every plate, chip and rim is cut from. A built-in
    /// sprite can never go missing, and its corner radius is a number rather than a drawing,
    /// which is what lets one kit carry the whole app.</summary>
    public Sprite HalfwayAlarm{ get { SorrelOlive = BasinVesperPine(134,SorrelOlive);return this.ObsidianAspenMarsh; } }
}
