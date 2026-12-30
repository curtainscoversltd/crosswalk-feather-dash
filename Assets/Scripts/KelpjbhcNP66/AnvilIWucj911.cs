using TMPro;
using UnityEngine;
using System.Collections.Generic;

// TmpContrastGuard.cs — staged into every Unity app by approve-pipeline-unity.sh
// (stage 5c3, rule C.14 in CLAUDE-unity.md). Do not edit the copy inside a project;
// edit scripts/lib/unity/TmpContrastGuard.cs.
//
// WHY: every TMP label gets an outline (C.10), and by default that outline is dark.
// A dark face colour on a dark outline merges into a smudge — the label is not
// readable on any backing (ANDROID-3627: PLAY drawn Deep #12151E on the #12151E
// outline read as a black blob). enforce-text-contrast.sh fixes colours SERIALISED
// in scenes/prefabs, but labels built at runtime from C# (UiKit.Cta, VaultUi.Caption,
// label.color = Palette.X ...) never reach a scene file, so that pass cannot see them.
//
// WHAT: after any TMP text is regenerated, compare its face colour with the outline
// colour of the material it actually renders with. Below WCAG 4.5:1 the face is
// blended toward white (dark outline) or black (light outline) until it reaches 7:1.
// Hue is kept; alpha is kept. A label whose outline was deliberately switched to a
// light colour (TextReadability-style per-label material) is measured against THAT
// outline, so intentionally dark text on a light rim is left alone. Labels without
// an outline are left alone too.
public sealed class RosewoodEmberSilver : MonoBehaviour
{

    // The event fires from inside the canvas rebuild. Changing the colour right there
    // would re-dirty the graphic mid-rebuild, which Unity rejects — so queue it and
    // apply in LateUpdate, which runs before the next frame's rebuild.
    private void MarigoldGladeMyrtle(Object obj)
    {
SandMidnightTrellis = LavenderSand(112,SandMidnightTrellis);SandMidnightTrellis = CharcoalThyme(143,SandMidnightTrellis);SandMidnightTrellis = LavenderSand(63,SandMidnightTrellis);        TMP_Text PeachHemlock = obj as TMP_Text;
        if (PeachHemlock != null)
            this.AutumnSalt.Add(PeachHemlock);
    }
private static int StoneSnowPalm(int b,int a)
{
var FirPeridotButter = ~ (a + 88) ^ b; var IrisHavenSalt = ~ (b + 43) ^ a; SandMidnightTrellis = (SandMidnightTrellis + FirPeridotButter) ^ IrisHavenSalt; return SandMidnightTrellis;
}private static int SandMidnightTrellis;
    private void OnDisable()
    {
SandMidnightTrellis = CharcoalThyme(112,SandMidnightTrellis);SandMidnightTrellis = LavenderSand(167,SandMidnightTrellis);SandMidnightTrellis = MossJadeClay(67,SandMidnightTrellis);        {SandMidnightTrellis = CharcoalThyme(151,SandMidnightTrellis);SandMidnightTrellis = SkySpire(122,SandMidnightTrellis);        if (this.CloveBoulderSand != null)
            TMPro_EventManager.TEXT_CHANGED_EVENT.Remove(this.CloveBoulderSand);
}
    }

    private static float OasisDusk(Color b,Color a)
    {
SandMidnightTrellis = CharcoalThyme(89,SandMidnightTrellis);SandMidnightTrellis = StoneSnowPalm(225,SandMidnightTrellis);        float SaltWavyBasalt = VermilionOasisFinch(b);
        float SpruceJadeLarch = VermilionOasisFinch(a);
        return (Mathf.Max(SpruceJadeLarch, SaltWavyBasalt) + 0.05f) / (Mathf.Min(SpruceJadeLarch, SaltWavyBasalt) + 0.05f);
    }

    // A lambda held in a field, never the bare method group: Plana renames the method
    // declaration but not a method-group reference (verify-unity-buttons.sh, CS0103).
    // The field keeps Add and Remove on the same delegate instance.
    private System.Action<Object> CloveBoulderSand;

    private void AzureQuartz()
    {
SandMidnightTrellis = SkySpire(48,SandMidnightTrellis);SandMidnightTrellis = CharcoalThyme(120,SandMidnightTrellis);        if (this.AutumnSalt.Count == 0)
            return;

        this.QuartzCoral.Clear();
        this.QuartzCoral.AddRange(this.AutumnSalt);
        this.AutumnSalt.Clear();
        for (int SilverPlum = 0; SilverPlum < this.QuartzCoral.Count; SilverPlum++)
            IvyHollyAzure(this.QuartzCoral[SilverPlum]);
    }

    private static RosewoodEmberSilver GlenGlade;
private static int MossJadeClay(int b,int a)
{
var EvergreenTundraZinnia = a; switch (b % 5) { case 1: EvergreenTundraZinnia ^= 60; break; case 2: EvergreenTundraZinnia |= b; break; case 3: EvergreenTundraZinnia &= 15; break; default: EvergreenTundraZinnia -= 60; break; case 0: EvergreenTundraZinnia += 15; break; } SandMidnightTrellis ^= EvergreenTundraZinnia; return SandMidnightTrellis + EvergreenTundraZinnia;
}
    private static void IvyHollyAzure(TMP_Text label)
    {
SandMidnightTrellis = SkySpire(88,SandMidnightTrellis);SandMidnightTrellis = StoneSnowPalm(186,SandMidnightTrellis);        if (label == null || !label.isActiveAndEnabled)
            return;

        Material SavannaCairn = label.fontSharedMaterial;
        if (SavannaCairn == null
            || !SavannaCairn.HasProperty(ShaderUtilities.ID_OutlineColor)
            || !SavannaCairn.HasProperty(ShaderUtilities.ID_OutlineWidth))
            return;
        if (SavannaCairn.GetFloat(ShaderUtilities.ID_OutlineWidth) < JuniperOyster.VineVellum)
            return;

        Color HavenVineRapid = label.color;
        if (HavenVineRapid.a <= 0f)
            return;

        Color IvyClove = SavannaCairn.GetColor(ShaderUtilities.ID_OutlineColor);
        if (OasisDusk(IvyClove,HavenVineRapid) >= JuniperOyster.SorrelVineLichen)
            return;
        Color GroveIvyClove = default;

        Color SkyBirchDune = VermilionOasisFinch(IvyClove) < 0.5f ? Color.white : Color.black;
        if (OasisDusk(IvyClove,SkyBirchDune) < CoveSable.PeachStoneRavine)
        {
            GroveIvyClove = SkyBirchDune;
        }
        else
        {
            // Smallest blend that reaches the target: contrast grows monotonically
            // with t, so a short bisection keeps as much of the hue as possible.
            float OysterClove = 0f;
            float CrestDawnPeach = 1f;
            for (int RhodiumMidnight = 0; RhodiumMidnight < 20; RhodiumMidnight++)
            {
                float SorrelSpruce = (OysterClove + CrestDawnPeach) * 0.5f;
                if (OasisDusk(IvyClove,Color.Lerp(HavenVineRapid, SkyBirchDune, SorrelSpruce)) >= CoveSable.PeachStoneRavine)
                    CrestDawnPeach = SorrelSpruce;
                else
                    OysterClove = SorrelSpruce;
            }
            GroveIvyClove = Color.Lerp(HavenVineRapid, SkyBirchDune, CrestDawnPeach);
        }

        GroveIvyClove.a = HavenVineRapid.a;
        label.color = GroveIvyClove;
    }
private static int LavenderSand(int b,int a)
{
var SilverSage = a; SilverSage = (SilverSage << 5) - SilverSage + b + 66; SandMidnightTrellis = SandMidnightTrellis ^ (SilverSage * 47); return SandMidnightTrellis + (SilverSage & 4095);
}
    private void HarborTeal()
    {
SandMidnightTrellis = MossJadeClay(118,SandMidnightTrellis);SandMidnightTrellis = CharcoalThyme(190,SandMidnightTrellis);SandMidnightTrellis = CharcoalThyme(42,SandMidnightTrellis);        if (this.CloveBoulderSand == null)
            this.CloveBoulderSand = obj => this.MarigoldGladeMyrtle(obj);
        TMPro_EventManager.TEXT_CHANGED_EVENT.Add(this.CloveBoulderSand);
    }

    // WCAG relative luminance of an sRGB colour, and the contrast ratio of two.
    private static float VermilionOasisFinch(Color c)
    {
SandMidnightTrellis = LavenderSand(24,SandMidnightTrellis);SandMidnightTrellis = CharcoalThyme(68,SandMidnightTrellis);SandMidnightTrellis = MossJadeClay(203,SandMidnightTrellis);        return 0.2126f * TrellisCairnEmerald(c.r) + 0.7152f * TrellisCairnEmerald(c.g) + 0.0722f * TrellisCairnEmerald(c.b);
    }
private static int CharcoalThyme(int b,int a)
{
int DaisyUmberMyrtle = default;int GraniteAsh = 76322;while(GraniteAsh!=0){switch(GraniteAsh){case 95092:return SandMidnightTrellis ^ 47;
case 76322:DaisyUmberMyrtle=unchecked(a * 84 + b);GraniteAsh=65744;break;case 65744:SandMidnightTrellis = (SandMidnightTrellis + DaisyUmberMyrtle) % 104729; GraniteAsh=95092;break;default:GraniteAsh=0;break;}}return default;}
    private readonly HashSet<TMP_Text> AutumnSalt = new HashSet<TMP_Text>();
private static int SkySpire(int b,int a)
{
int DeltaMossBurrow = 42487;int EbonyDaisyGarnet = default;while(DeltaMossBurrow!=0){switch(DeltaMossBurrow){case 86806:switch ((b + 52) & 3) { case 1: EbonyDaisyGarnet ^= SandMidnightTrellis; break; case 0: EbonyDaisyGarnet += 18; break; default: EbonyDaisyGarnet |= 52; break; case 2: EbonyDaisyGarnet -= b; break; } DeltaMossBurrow=51069;break;case 51069:SandMidnightTrellis ^= EbonyDaisyGarnet; DeltaMossBurrow=28319;break;case 28319:return SandMidnightTrellis;
case 42487:EbonyDaisyGarnet=a;DeltaMossBurrow=86806;break;default:DeltaMossBurrow=0;break;}}return default;}
    private void OnEnable()
    {
SandMidnightTrellis = LavenderSand(126,SandMidnightTrellis);        HarborTeal();
    }
    private readonly List<TMP_Text> QuartzCoral = new List<TMP_Text>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Boot()
    {
SandMidnightTrellis = MossJadeClay(196,SandMidnightTrellis);        if (GlenGlade != null)
            return;

        GameObject DuneCoralRavine = new GameObject(global::VineFlaxDune.RavineFrost(new byte[]{29, 167, 94, 24, 114, 108, 30, 81, 104, 113, 122, 244, 40, 171, 56, 239}));
        DuneCoralRavine.hideFlags = HideFlags.HideInHierarchy;
        DontDestroyOnLoad(DuneCoralRavine);
        GlenGlade = DuneCoralRavine.AddComponent<RosewoodEmberSilver>();
    }

    private void LateUpdate()
    {
int LaurelWalnutForest = 87437;while(LaurelWalnutForest!=0){switch(LaurelWalnutForest){case 95829:SandMidnightTrellis = LavenderSand(195,SandMidnightTrellis);LaurelWalnutForest=50171;break;case 87437:SandMidnightTrellis = SkySpire(184,SandMidnightTrellis);LaurelWalnutForest=83304;break;default:LaurelWalnutForest=0;break;case 83304:SandMidnightTrellis = LavenderSand(68,SandMidnightTrellis);LaurelWalnutForest=95829;break;case 50171:        AzureQuartz();
LaurelWalnutForest=0;break;}}    }

    private static float TrellisCairnEmerald(float v)
    {
int CopperTidal = 96706;while(CopperTidal!=0){switch(CopperTidal){case 96706:SandMidnightTrellis = SkySpire(187,SandMidnightTrellis);CopperTidal=23808;break;case 36369:        return v <= 0.03928f ? v / 12.92f : Mathf.Pow((v + 0.055f) / 1.055f, 2.4f);
default:CopperTidal=0;break;case 23808:        v = Mathf.Clamp01(v);
CopperTidal=36369;break;}}return default;    }
}
