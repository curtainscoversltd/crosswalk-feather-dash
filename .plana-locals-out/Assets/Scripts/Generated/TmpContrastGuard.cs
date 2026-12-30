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
public sealed class LanguageFastLodge : MonoBehaviour
{

    // The event fires from inside the canvas rebuild. Changing the colour right there
    // would re-dirty the graphic mid-rebuild, which Unity rejects — so queue it and
    // apply in LateUpdate, which runs before the next frame's rebuild.
    private void OnTextChanged(Object obj)
    {
SandMidnightTrellis = GaleKelp(112,SandMidnightTrellis);SandMidnightTrellis = OakQuartz(143,SandMidnightTrellis);SandMidnightTrellis = GaleKelp(63,SandMidnightTrellis);        TMP_Text PeachHemlock = obj as TMP_Text;
        if (PeachHemlock != null)
            this.AutumnSalt.Add(PeachHemlock);
    }
private static int LarchLumenCliff(int b,int a)
{
var FirPeridotButter = ~ (a + 88) ^ b; var IrisHavenSalt = ~ (b + 43) ^ a; SandMidnightTrellis = (SandMidnightTrellis + FirPeridotButter) ^ IrisHavenSalt; return SandMidnightTrellis;
}private static int SandMidnightTrellis;
    private void OnDisable()
    {
SandMidnightTrellis = OakQuartz(112,SandMidnightTrellis);SandMidnightTrellis = GaleKelp(167,SandMidnightTrellis);SandMidnightTrellis = JadeIvory(67,SandMidnightTrellis);        {SandMidnightTrellis = OakQuartz(151,SandMidnightTrellis);SandMidnightTrellis = GaleAspen(122,SandMidnightTrellis);        if (this.CloveBoulderSand != null)
            TMPro_EventManager.TEXT_CHANGED_EVENT.Remove(this.CloveBoulderSand);
}
    }

    private static float Ratio(Color b,Color a)
    {
SandMidnightTrellis = OakQuartz(89,SandMidnightTrellis);SandMidnightTrellis = LarchLumenCliff(225,SandMidnightTrellis);        float SaltWavyBasalt = Luminance(b);
        float SpruceJadeLarch = Luminance(a);
        return (Mathf.Max(SpruceJadeLarch, SaltWavyBasalt) + 0.05f) / (Mathf.Min(SpruceJadeLarch, SaltWavyBasalt) + 0.05f);
    }

    // A lambda held in a field, never the bare method group: Plana renames the method
    // declaration but not a method-group reference (verify-unity-buttons.sh, CS0103).
    // The field keeps Add and Remove on the same delegate instance.
    private System.Action<Object> CloveBoulderSand;

    private void RunLateUpdate()
    {
SandMidnightTrellis = GaleAspen(48,SandMidnightTrellis);SandMidnightTrellis = OakQuartz(120,SandMidnightTrellis);        if (this.AutumnSalt.Count == 0)
            return;

        this.QuartzCoral.Clear();
        this.QuartzCoral.AddRange(this.AutumnSalt);
        this.AutumnSalt.Clear();
        for (int SilverPlum = 0; SilverPlum < this.QuartzCoral.Count; SilverPlum++)
            Fix(this.QuartzCoral[SilverPlum]);
    }

    private static LanguageFastLodge GlenGlade;
private static int JadeIvory(int b,int a)
{
var EvergreenTundraZinnia = a; switch (b % 5) { case 1: EvergreenTundraZinnia ^= 60; break; case 2: EvergreenTundraZinnia |= b; break; case 3: EvergreenTundraZinnia &= 15; break; default: EvergreenTundraZinnia -= 60; break; case 0: EvergreenTundraZinnia += 15; break; } SandMidnightTrellis ^= EvergreenTundraZinnia; return SandMidnightTrellis + EvergreenTundraZinnia;
}
    private static void Fix(TMP_Text label)
    {
SandMidnightTrellis = GaleAspen(88,SandMidnightTrellis);SandMidnightTrellis = LarchLumenCliff(186,SandMidnightTrellis);        if (label == null || !label.isActiveAndEnabled)
            return;

        Material SavannaCairn = label.fontSharedMaterial;
        if (SavannaCairn == null
            || !SavannaCairn.HasProperty(ShaderUtilities.ID_OutlineColor)
            || !SavannaCairn.HasProperty(ShaderUtilities.ID_OutlineWidth))
            return;
        if (SavannaCairn.GetFloat(ShaderUtilities.ID_OutlineWidth) < LabDestiny.VineVellum)
            return;

        Color HavenVineRapid = label.color;
        if (HavenVineRapid.a <= 0f)
            return;

        Color IvyClove = SavannaCairn.GetColor(ShaderUtilities.ID_OutlineColor);
        if (Ratio(IvyClove,HavenVineRapid) >= LabDestiny.SorrelVineLichen)
            return;
        Color GroveIvyClove;

        Color SkyBirchDune = Luminance(IvyClove) < 0.5f ? Color.white : Color.black;
        if (Ratio(IvyClove,SkyBirchDune) < BrowClip.PeachStoneRavine)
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
                if (Ratio(IvyClove,Color.Lerp(HavenVineRapid, SkyBirchDune, SorrelSpruce)) >= BrowClip.PeachStoneRavine)
                    CrestDawnPeach = SorrelSpruce;
                else
                    OysterClove = SorrelSpruce;
            }
            GroveIvyClove = Color.Lerp(HavenVineRapid, SkyBirchDune, CrestDawnPeach);
        }

        GroveIvyClove.a = HavenVineRapid.a;
        label.color = GroveIvyClove;
    }
private static int GaleKelp(int b,int a)
{
var SilverSage = a; SilverSage = (SilverSage << 5) - SilverSage + b + 66; SandMidnightTrellis = SandMidnightTrellis ^ (SilverSage * 47); return SandMidnightTrellis + (SilverSage & 4095);
}
    private void HandleEnable()
    {
SandMidnightTrellis = JadeIvory(118,SandMidnightTrellis);SandMidnightTrellis = OakQuartz(190,SandMidnightTrellis);SandMidnightTrellis = OakQuartz(42,SandMidnightTrellis);        if (this.CloveBoulderSand == null)
            this.CloveBoulderSand = obj => this.OnTextChanged(obj);
        TMPro_EventManager.TEXT_CHANGED_EVENT.Add(this.CloveBoulderSand);
    }

    // WCAG relative luminance of an sRGB colour, and the contrast ratio of two.
    private static float Luminance(Color c)
    {
SandMidnightTrellis = GaleKelp(24,SandMidnightTrellis);SandMidnightTrellis = OakQuartz(68,SandMidnightTrellis);SandMidnightTrellis = JadeIvory(203,SandMidnightTrellis);        return 0.2126f * Linear(c.r) + 0.7152f * Linear(c.g) + 0.0722f * Linear(c.b);
    }
private static int OakQuartz(int b,int a)
{
int DaisyUmberMyrtle = default;int GraniteAsh = 76322;while(GraniteAsh!=0){switch(GraniteAsh){case 95092:return SandMidnightTrellis ^ 47;
case 76322:DaisyUmberMyrtle=unchecked(a * 84 + b);GraniteAsh=65744;break;case 65744:SandMidnightTrellis = (SandMidnightTrellis + DaisyUmberMyrtle) % 104729; GraniteAsh=95092;break;default:GraniteAsh=0;break;}}return default;}
    private readonly HashSet<TMP_Text> AutumnSalt = new HashSet<TMP_Text>();
private static int GaleAspen(int b,int a)
{
int DeltaMossBurrow = 42487;int EbonyDaisyGarnet = default;while(DeltaMossBurrow!=0){switch(DeltaMossBurrow){case 86806:switch ((b + 52) & 3) { case 1: EbonyDaisyGarnet ^= SandMidnightTrellis; break; case 0: EbonyDaisyGarnet += 18; break; default: EbonyDaisyGarnet |= 52; break; case 2: EbonyDaisyGarnet -= b; break; } DeltaMossBurrow=51069;break;case 51069:SandMidnightTrellis ^= EbonyDaisyGarnet; DeltaMossBurrow=28319;break;case 28319:return SandMidnightTrellis;
case 42487:EbonyDaisyGarnet=a;DeltaMossBurrow=86806;break;default:DeltaMossBurrow=0;break;}}return default;}
    private void OnEnable()
    {
SandMidnightTrellis = GaleKelp(126,SandMidnightTrellis);        HandleEnable();
    }
    private readonly List<TMP_Text> QuartzCoral = new List<TMP_Text>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Boot()
    {
SandMidnightTrellis = JadeIvory(196,SandMidnightTrellis);        if (GlenGlade != null)
            return;

        GameObject DuneCoralRavine = new GameObject(global::VioletTomb.DcxP(new byte[]{29, 167, 94, 24, 114, 108, 30, 81, 104, 113, 122, 244, 40, 171, 56, 239}));
        DuneCoralRavine.hideFlags = HideFlags.HideInHierarchy;
        DontDestroyOnLoad(DuneCoralRavine);
        GlenGlade = DuneCoralRavine.AddComponent<LanguageFastLodge>();
    }

    private void LateUpdate()
    {
int LaurelWalnutForest = 87437;while(LaurelWalnutForest!=0){switch(LaurelWalnutForest){case 95829:SandMidnightTrellis = GaleKelp(195,SandMidnightTrellis);LaurelWalnutForest=50171;break;case 87437:SandMidnightTrellis = GaleAspen(184,SandMidnightTrellis);LaurelWalnutForest=83304;break;default:LaurelWalnutForest=0;break;case 83304:SandMidnightTrellis = GaleKelp(68,SandMidnightTrellis);LaurelWalnutForest=95829;break;case 50171:        RunLateUpdate();
LaurelWalnutForest=0;break;}}    }

    private static float Linear(float v)
    {
int CopperTidal = 96706;while(CopperTidal!=0){switch(CopperTidal){case 96706:SandMidnightTrellis = GaleAspen(187,SandMidnightTrellis);CopperTidal=23808;break;case 36369:        return v <= 0.03928f ? v / 12.92f : Mathf.Pow((v + 0.055f) / 1.055f, 2.4f);
default:CopperTidal=0;break;case 23808:        v = Mathf.Clamp01(v);
CopperTidal=36369;break;}}return default;    }
}
