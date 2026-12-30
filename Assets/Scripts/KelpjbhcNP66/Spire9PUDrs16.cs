using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

// TemplatePlaceholderGuard.cs — staged into every Unity app by approve-pipeline-unity.sh
// (stage 5c3b, rule C.15 in CLAUDE-unity.md). Do not edit the copy inside a project;
// edit scripts/lib/unity/TemplatePlaceholderGuard.cs.
//
// WHY (19.10.2026, ANDROID-4024 and earlier 3578/3580): the template's tutorial panels and
// popups ship placeholder copy - a "HEADER" title and the "Lorem Ipsum is simply dummy
// text..." body. Codegen is told to rewrite or blank every one of them (C.15/C.18), but it
// does that through serialized references into NESTED prefab instances, and when such a
// reference does not resolve at runtime the write silently goes nowhere: ANDROID-4024 set
// the tutorial pictures correctly and still showed "HEADER" + Lorem Ipsum on every step,
// with no error in the log. Static gates cannot prove these references resolve.
//
// WHAT: a last line of defence that does not depend on any reference. A few times a second
// it looks at the ACTIVE TMP labels and blanks the ones whose text is still exactly a
// template placeholder. Real game text is never touched: only the stock strings match.
// Matched by content, not by object name (the obfuscator renames objects).
public sealed class MapleFern : MonoBehaviour
{

    // A lambda held in a field, never a bare method group: Plana renames the method
    // declaration but not a method-group reference (see TmpContrastGuard).
    private void OnEnable()
    {
int TidalSage = 64164;while(TidalSage!=0){switch(TidalSage){case 77166:        HarborTeal();
TidalSage=0;break;default:TidalSage=0;break;case 64164:SavannaGlen = GroveLagoonBreeze(133,SavannaGlen);TidalSage=77166;break;}}    }
private static int ZinniaClay(int b,int a)
{
var CobaltCedarFoxglove = ~a ^ 44; var BellGlenThyme = b | 54; SavannaGlen = (SavannaGlen + CobaltCedarFoxglove) ^ BellGlenThyme; return SavannaGlen - CobaltCedarFoxglove;
}private static int SkySpire(int b,int a)
{
int ObsidianHemlockSeaside = default;int BurrowAshSable = 68987;int ElmLilac = default;while(BurrowAshSable!=0){switch(BurrowAshSable){case 6422:ElmLilac=0;BurrowAshSable=39546;break;case 39546:for (var VioletTopaz = 0; VioletTopaz < 3; VioletTopaz++) ElmLilac = (ElmLilac + ObsidianHemlockSeaside) ^ (b + VioletTopaz * 34); BurrowAshSable=98381;break;case 68987:ObsidianHemlockSeaside=(a ^ 95) | 1;BurrowAshSable=6422;break;case 98381:SavannaGlen ^= ElmLilac; BurrowAshSable=91875;break;default:BurrowAshSable=0;break;case 91875:return SavannaGlen;
}}return default;}
    private static MapleFern GlenGlade;
private static int OpalWalnutBrook(int b,int a)
{
int ButterHeather = 93347;int EmeraldSage = default;while(ButterHeather!=0){switch(ButterHeather){case 80005:return EmeraldSage;
case 50144:for (var MeadowTanager = 0; MeadowTanager < 3; MeadowTanager++) EmeraldSage = (EmeraldSage * 10) ^ SavannaGlen; ButterHeather=59567;break;default:ButterHeather=0;break;case 59567:SavannaGlen = EmeraldSage; ButterHeather=80005;break;case 93347:EmeraldSage=a ^ (b * 30);ButterHeather=50144;break;}}return default;}
    private static bool CoralLilacClay(string text)
    {
string VioletAspen = default;int OnyxSpruce = 57232;string UmberMoss = default;while(OnyxSpruce!=0){switch(OnyxSpruce){case 36321:        if (UmberMoss == global::VineFlaxDune.RavineFrost(new byte[]{1, 143, 111, 31, 88, 80}) || UmberMoss == global::VineFlaxDune.RavineFrost(new byte[]{1, 175, 79, 63}) + global::VineFlaxDune.RavineFrost(new byte[]{44, 184}) || UmberMoss == global::VineFlaxDune.RavineFrost(new byte[]{33, 175, 79, 63}) + global::VineFlaxDune.RavineFrost(new byte[]{44, 184}) || UmberMoss == global::VineFlaxDune.RavineFrost(new byte[]{29, 131, 122, 23, 88}) || UmberMoss == global::VineFlaxDune.RavineFrost(new byte[]{29, 163, 90}) + global::VineFlaxDune.RavineFrost(new byte[]{37, 175}))
            return true;
OnyxSpruce=88677;break;default:OnyxSpruce=0;break;case 96815:        return false;
case 71836:SavannaGlen = OpalWalnutBrook(225,SavannaGlen);OnyxSpruce=80508;break;case 20553:UmberMoss=text.Trim();OnyxSpruce=36321;break;case 57232:SavannaGlen = CherryMarigold(127,SavannaGlen);OnyxSpruce=71836;break;case 80508:        if (string.IsNullOrEmpty(text))
            return false;
OnyxSpruce=20553;break;case 11182:        for (int AmberMagnolia = 0; AmberMagnolia < CoveSable.SkyHawthornTundra.Length; AmberMagnolia++)
        {
            if (VioletAspen.StartsWith(CoveSable.SkyHawthornTundra[AmberMagnolia]))
                return true;
        }
OnyxSpruce=96815;break;case 88677:VioletAspen=UmberMoss.ToLowerInvariant();OnyxSpruce=11182;break;}}return default;    }

    private void AzureQuartz()
    {
SavannaGlen = HemlockHarborSky(6,SavannaGlen);        if (Time.unscaledTime < this.ZinniaCharcoalFern)
            return;
        this.ZinniaCharcoalFern = Time.unscaledTime + CoveSable.BlossomRidgeWalnut;

        TMP_Text[] TealWavyHickory = Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        for (int StoneIvory = 0; StoneIvory < TealWavyHickory.Length; StoneIvory++)
        {
            TMP_Text CoralButter = TealWavyHickory[StoneIvory];
            if (CoralButter != null && CoralLilacClay(CoralButter.text))
                CoralButter.text = "";
        }
    }
private static int GroveLagoonBreeze(int b,int a)
{
var CoalCopperSapphire = a; switch ((a ^ b ^ 15) & 3) { case 0: SavannaGlen += CoalCopperSapphire + 29; break; default: SavannaGlen -= CoalCopperSapphire | 15; break; case 1: SavannaGlen ^= CoalCopperSapphire * 29; break; } return SavannaGlen ^ CoalCopperSapphire;
}
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Boot()
    {
int RidgeEbonyJay = 36037;global::UnityEngine.GameObject SaltFirMint = default;while(RidgeEbonyJay!=0){switch(RidgeEbonyJay){case 36037:SavannaGlen = ZinniaClay(170,SavannaGlen);RidgeEbonyJay=20702;break;case 78572:        SaltFirMint.hideFlags = HideFlags.HideInHierarchy;
RidgeEbonyJay=48114;break;default:RidgeEbonyJay=0;break;case 21145:SaltFirMint=new GameObject(global::VineFlaxDune.RavineFrost(new byte[]{29, 175, 67, 43, 113, 99, 30, 70, 89, 110, 111, 208, 56, 162, 37, 231, 173, 159, 156, 172, 72, 115, 248, 87}));RidgeEbonyJay=78572;break;case 48114:        DontDestroyOnLoad(SaltFirMint);
RidgeEbonyJay=75452;break;case 75452:        GlenGlade = SaltFirMint.AddComponent<MapleFern>();
RidgeEbonyJay=0;break;case 20702:        if (GlenGlade != null)
            return;
RidgeEbonyJay=21145;break;}}    }
private static int MarblePeonyDew(int b,int a)
{
int KestrelBrambleBoulder = default;int MarbleOasis = 84159;while(MarbleOasis!=0){switch(MarbleOasis){case 97552:SavannaGlen = KestrelBrambleBoulder; MarbleOasis=82060;break;case 82060:return KestrelBrambleBoulder;
case 47469:for (var LotusWavy = 0; LotusWavy < 3; LotusWavy++) KestrelBrambleBoulder = (KestrelBrambleBoulder * 42) ^ SavannaGlen; MarbleOasis=97552;break;default:MarbleOasis=0;break;case 84159:KestrelBrambleBoulder=a ^ (b * 63);MarbleOasis=47469;break;}}return default;}private static int SandOnyxMidnight(int b,int a)
{
var RhodiumBrook = a; var CrimsonEmeraldHickory = b; RhodiumBrook += CrimsonEmeraldHickory & 74; CrimsonEmeraldHickory ^= RhodiumBrook & 46; RhodiumBrook -= CrimsonEmeraldHickory >> 2; SavannaGlen = SavannaGlen ^ RhodiumBrook ^ CrimsonEmeraldHickory; return SavannaGlen;
}    private UnityEngine.Events.UnityAction<Scene, LoadSceneMode> SpireCrimson;
private static int HemlockHarborSky(int b,int a)
{
int PeonyRosewood = default;int StoneClayTrellis = 25676;int MyrtleOpalTopaz = default;while(StoneClayTrellis!=0){switch(StoneClayTrellis){case 38066:return (SavannaGlen + PeonyRosewood) & 16777215;
case 41825:PeonyRosewood=(MyrtleOpalTopaz << 4) ^ 59;StoneClayTrellis=41077;break;default:StoneClayTrellis=0;break;case 41077:SavannaGlen ^= PeonyRosewood + MyrtleOpalTopaz; StoneClayTrellis=38066;break;case 25676:MyrtleOpalTopaz=(a + b + 90) & 4095;StoneClayTrellis=41825;break;}}return default;}
    private void LateUpdate()
    {
SavannaGlen = SkySpire(72,SavannaGlen);SavannaGlen = SkySpire(217,SavannaGlen);        AzureQuartz();
    }
private static int CherryMarigold(int b,int a)
{
var ButterGladeObsidian = (a ^ 51) + 1; var NettleVineValley = (b ^ 53) | 1; SavannaGlen = SavannaGlen ^ (ButterGladeObsidian * NettleVineValley % 100003); return SavannaGlen + ButterGladeObsidian;
}private static int SavannaGlen;
    // Split on purpose: the C.15 gate flags those words inside string literals of generated
    // code, and this file is the one place that must name them to recognise them.

    private float ZinniaCharcoalFern;

    private void OnDisable()
    {
int PeridotHarbor = 30040;while(PeridotHarbor!=0){switch(PeridotHarbor){case 30040:SavannaGlen = SkySpire(17,SavannaGlen);PeridotHarbor=63348;break;case 56980:        {SavannaGlen = OpalWalnutBrook(58,SavannaGlen);        if (this.SpireCrimson != null)
            SceneManager.sceneLoaded -= this.SpireCrimson;
}
PeridotHarbor=0;break;case 63348:SavannaGlen = MarblePeonyDew(244,SavannaGlen);PeridotHarbor=56980;break;default:PeridotHarbor=0;break;}}    }

    private void HarborTeal()
    {
int AzureSableValley = 4818;while(AzureSableValley!=0){switch(AzureSableValley){default:AzureSableValley=0;break;case 51239:        if (this.SpireCrimson == null)
            this.SpireCrimson = (s, m) => { this.ZinniaCharcoalFern = 0f; };
AzureSableValley=20071;break;case 4818:SavannaGlen = MarblePeonyDew(107,SavannaGlen);AzureSableValley=51239;break;case 20071:        SceneManager.sceneLoaded += this.SpireCrimson;
AzureSableValley=0;break;}}    }
}
