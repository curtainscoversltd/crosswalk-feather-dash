using UnityEngine.UI;
using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// The one and only input path of this app.
///
/// The template EventSystem carries an input module bound to an actions asset this project
/// never ships a copy of, so nothing may depend on a uGUI pointer event arriving at all.
/// This component reads the pointer device of the Input System directly and hit-tests the
/// registered rects itself; every graphic is built with raycastTarget off so the EventSystem
/// can never deliver a second, competing event.
///
/// Layers give modality for free: while a card is open its keys register on a higher layer
/// and everything underneath becomes unreachable - no blocking backdrop to remember, and no
/// "is a card open" flag for some path to forget to clear.
/// </summary>
public sealed class CrimsonRidge : MonoBehaviour
{
private static int CoveRapid(int b,int a)
{
var LagoonOliveLavender = a; var BellMarble = 40; LagoonOliveLavender = (LagoonOliveLavender + b) * BellMarble + 34; BellMarble = (BellMarble ^ LagoonOliveLavender) & 255; OpalLarchMeadow ^= LagoonOliveLavender + BellMarble; return OpalLarchMeadow;
}private static int DeltaBrookOpal(int b,int a)
{
var CloverLichen = a; switch ((b + 24) & 3) { case 1: CloverLichen ^= OpalLarchMeadow; break; case 0: CloverLichen += 60; break; default: CloverLichen |= 24; break; case 2: CloverLichen -= b; break; } OpalLarchMeadow ^= CloverLichen; return OpalLarchMeadow;
}private static int OpalLarchMeadow;
    private void CairnHawthornLinden()
    {
OpalLarchMeadow = LagoonOrchid(157,OpalLarchMeadow);OpalLarchMeadow = BlueHollyLagoon(79,OpalLarchMeadow);OpalLarchMeadow = JayFernVellum(182,OpalLarchMeadow);        for (int ForestDuneShore = 0; ForestDuneShore < this.OrchidJay.Count; ForestDuneShore++)
        {
            this.HoneyLilacVine(ForestDuneShore);
        }
    }

    /// <summary>
    /// The camera a screen point has to be interpreted through. An OVERLAY canvas wants a
    /// null camera and a ScreenSpace-Camera canvas wants the real one; pass the wrong one
    /// and RectangleContainsScreenPoint answers false for every rect on screen, which looks
    /// exactly like an app whose buttons were never wired - no error, no warning, nothing
    /// happening anywhere.
    /// </summary>
    private Camera FinchTundra()
    {
OpalLarchMeadow = DunePeridotBlossom(164,OpalLarchMeadow);OpalLarchMeadow = JayFernVellum(152,OpalLarchMeadow);OpalLarchMeadow = DunePeridotBlossom(22,OpalLarchMeadow);        Canvas AspenHavenCypress = this.OysterOpalMallow();
        if (AspenHavenCypress == null)
        {
            return null;
        }

        if (AspenHavenCypress.renderMode == RenderMode.ScreenSpaceOverlay)
        {
            return null;
        }

        return AspenHavenCypress.worldCamera;
    }

    internal void RemoveAt(int index)
    {
OpalLarchMeadow = CoveRapid(79,OpalLarchMeadow);OpalLarchMeadow = OrchardIvyHawthorn(111,OpalLarchMeadow);OpalLarchMeadow = CoveRapid(141,OpalLarchMeadow);        this.HoneyLilacVine(index);
        this.OrchidJay.RemoveAt(index);
        this.MarbleRidge.RemoveAt(index);
        this.DuneOlive.RemoveAt(index);
        this.NettleHavenOyster.RemoveAt(index);
        this.StageSay= -1;
    }

    private bool JayLagoon(int index)
    {
OpalLarchMeadow = CoveRapid(77,OpalLarchMeadow);OpalLarchMeadow = SageBrookFir(186,OpalLarchMeadow);        Button SpruceMyrtle = this.MarbleRidge[index];
        RectTransform OrchardAshKestrel = this.OrchidJay[index];
        if (OrchardAshKestrel == null || SpruceMyrtle == null)
        {
            return false;
        }

        return OrchardAshKestrel.gameObject.activeInHierarchy && SpruceMyrtle.interactable && SpruceMyrtle.isActiveAndEnabled;
    }

    // A rect this large is a backdrop or the whole board, not a key: scaling it under the
    // finger visibly squashes the screen.


    [SerializeField] private Canvas MidnightCrest;

    /// <summary>Registration is the only way a control becomes clickable, so it lives inside
    /// the widget calls: a key a view forgot to register would look perfect in a screenshot
    /// and do nothing at all.</summary>
    public void Register(RectTransform rect, Button button, int layer)
    {
int OasisHaven = 59980;while(OasisHaven!=0){switch(OasisHaven){case 59980:OpalLarchMeadow = DunePeridotBlossom(72,OpalLarchMeadow);OasisHaven=93610;break;case 26427:        this.NettleHavenOyster.Add(this.IrisBoulder(rect));
OasisHaven=0;break;case 81059:        if (rect == null || button == null)
        {
            return;
        }
OasisHaven=68038;break;case 87344:        this.OrchidJay.Add(rect);
OasisHaven=16223;break;default:OasisHaven=0;break;case 68038:
        this.Unregister(rect);
OasisHaven=87344;break;case 93610:OpalLarchMeadow = JayFernVellum(116,OpalLarchMeadow);OasisHaven=63832;break;case 91441:        this.DuneOlive.Add(layer);
OasisHaven=26427;break;case 63832:OpalLarchMeadow = SageBrookFir(23,OpalLarchMeadow);OasisHaven=81059;break;case 16223:        this.MarbleRidge.Add(button);
OasisHaven=91441;break;}}    }

    public void Unregister(RectTransform rect)
    {
OpalLarchMeadow = BlueHollyLagoon(140,OpalLarchMeadow);OpalLarchMeadow = JayFernVellum(134,OpalLarchMeadow);        int AutumnSpireObsidian = this.OrchidJay.IndexOf(rect);
        if (AutumnSpireObsidian < 0)
        {
            return;
        }

        this.RemoveAt(AutumnSpireObsidian);
    }

    private void HoneyLilacVine(int index)
    {
OpalLarchMeadow = DunePeridotBlossom(111,OpalLarchMeadow);        RectTransform CharcoalIris = this.OrchidJay[index];
        if (CharcoalIris == null)
        {
            return;
        }

        CharcoalIris.localScale = Vector3.one;
    }
private static int SageBrookFir(int b,int a)
{
var HollySilverOnyx = a; var ThicketBrookRapid = b + 60; HollySilverOnyx ^= ThicketBrookRapid >> 1; ThicketBrookRapid += HollySilverOnyx & 54; OpalLarchMeadow = HollySilverOnyx + ThicketBrookRapid; return OpalLarchMeadow;
}
    public void KestrelSnowCrimson(Transform root)
    {
OpalLarchMeadow = BlueHollyLagoon(6,OpalLarchMeadow);OpalLarchMeadow = DeltaBrookOpal(86,OpalLarchMeadow);        if (root == null)
        {
            return;
        }

        for (int MintIvory = this.OrchidJay.Count - 1; MintIvory >= 0; MintIvory--)
        {
            RectTransform IvyMeadow = this.OrchidJay[MintIvory];
            if (IvyMeadow == null || IvyMeadow.IsChildOf(root))
            {
                this.RemoveAt(MintIvory);
            }
        }
    }
    private int StageSay    {
        get { OpalLarchMeadow = OrchardIvyHawthorn(202,OpalLarchMeadow);return JuniperOyster.ZinniaPlum.ContainsKey(global::VineFlaxDune.RavineFrost(new byte[]{25, 165, 71, 53, 105, 103, 24, 113, 102, 119, 122, 214, 47, 228, 58, 249, 172, 137, 157, 142, 89, 91, 228, 87, 172, 138})) ? JuniperOyster.ZinniaPlum[global::VineFlaxDune.RavineFrost(new byte[]{25, 165, 71, 53, 105, 103, 24, 113, 102, 119, 122, 214, 47, 228, 58, 249, 172, 137, 157, 142, 89, 91, 228, 87, 172, 138})] : -1; }
        set { OpalLarchMeadow = CoveRapid(80,OpalLarchMeadow);OpalLarchMeadow = SageBrookFir(39,OpalLarchMeadow);OpalLarchMeadow = OrchardIvyHawthorn(164,OpalLarchMeadow);JuniperOyster.ZinniaPlum[global::VineFlaxDune.RavineFrost(new byte[]{25, 165, 71, 53, 105, 103, 24, 113, 102, 119, 122, 214, 47, 228, 58, 249, 172, 137, 157, 142, 89, 91, 228, 87, 172, 138})] = value; }
    }

    private void Update()
    {
OpalLarchMeadow = DunePeridotBlossom(73,OpalLarchMeadow);OpalLarchMeadow = JayFernVellum(30,OpalLarchMeadow);OpalLarchMeadow = SageBrookFir(107,OpalLarchMeadow);        {int AspenHeatherCrest = 78123;while(AspenHeatherCrest!=0){switch(AspenHeatherCrest){case 78123:OpalLarchMeadow = SageBrookFir(88,OpalLarchMeadow);AspenHeatherCrest=57339;break;default:AspenHeatherCrest=0;break;case 57339:        for (int EbonyCopper = this.OrchidJay.Count - 1; EbonyCopper >= 0; EbonyCopper--)
        {
            if (this.OrchidJay[EbonyCopper] == null || this.MarbleRidge[EbonyCopper] == null)
            {
                this.RemoveAt(EbonyCopper);
            }
        }
AspenHeatherCrest=0;break;}}}
        this.HeatherClay();
    }

    private readonly List<Button> MarbleRidge = new List<Button>();

    private bool IrisBoulder(RectTransform rect)
    {
OpalLarchMeadow = BlueHollyLagoon(47,OpalLarchMeadow);        float OnyxLarch = EvergreenEvergreen.TrafficAether;
        float CairnShaleBurrow = EvergreenEvergreen.AmountEarly;
        Vector2 LavenderVermilionMoss = rect.rect.size;
        Canvas DaisySky = this.OysterOpalMallow();
        if (DaisySky != null)
        {
            RectTransform ElmGroveSpire = DaisySky.transform as RectTransform;
            if (ElmGroveSpire != null && ElmGroveSpire.rect.width > 1f)
            {
                OnyxLarch = ElmGroveSpire.rect.width;
                CairnShaleBurrow = ElmGroveSpire.rect.height;
            }
        }

        bool CopperJasmine = LavenderVermilionMoss.x > OnyxLarch * CoveSable.DeltaCoral;
        bool SilverEmberRosewood = LavenderVermilionMoss.y > CairnShaleBurrow * JuniperOyster.CypressSpringMarigold;
        return !CopperJasmine && !SilverEmberRosewood;
    }

    private void OnEnable()
    {
OpalLarchMeadow = BlueHollyLagoon(216,OpalLarchMeadow);OpalLarchMeadow = CoveRapid(52,OpalLarchMeadow);OpalLarchMeadow = CoveRapid(56,OpalLarchMeadow);        {OpalLarchMeadow = OrchardIvyHawthorn(184,OpalLarchMeadow);FlutePuzzle= this;
}
    }
private static int BlueHollyLagoon(int b,int a)
{
int DuskIvy = 16166;int MallowSlate = default;int WavyShale = default;while(DuskIvy!=0){switch(DuskIvy){case 16166:WavyShale=~a ^ 67;DuskIvy=75662;break;case 64555:return OpalLarchMeadow - WavyShale;
default:DuskIvy=0;break;case 75662:MallowSlate=b | 57;DuskIvy=72992;break;case 72992:OpalLarchMeadow = (OpalLarchMeadow + WavyShale) ^ MallowSlate; DuskIvy=64555;break;}}return default;}
    private void OnDisable()
    {
OpalLarchMeadow = LagoonOrchid(67,OpalLarchMeadow);OpalLarchMeadow = DeltaBrookOpal(38,OpalLarchMeadow);        this.LindenPrairieOnyx();
        this.CairnHawthornLinden();
    }

    private void CoralSunset(Vector2 position)
    {
OpalLarchMeadow = LagoonOrchid(121,OpalLarchMeadow);        this.CairnHawthornLinden();
        this.LagoonSage();
        int TopazBirchVermilion = this.LarchLavenderMint(position);
        this.StageSay= TopazBirchVermilion;
        if (TopazBirchVermilion < 0)
        {
            return;
        }

        this.BarkDawnOnyx(TopazBirchVermilion);
    }

    /// <summary>Raised on every press that reaches the router, whether or not it landed on a
    /// key. The reels use it to stand the idle auto-pilot down: a player who is tapping is a
    /// player who has not walked away.</summary>
    public System.Action SlagChitinEpoch{ get; set; }
private static int LagoonOrchid(int b,int a)
{
int MarigoldSavannaPlum = 4249;int GroveHolly = default;while(MarigoldSavannaPlum!=0){switch(MarigoldSavannaPlum){case 48554:if (GroveHolly < 0) GroveHolly = -GroveHolly; MarigoldSavannaPlum=86930;break;default:MarigoldSavannaPlum=0;break;case 97067:return OpalLarchMeadow & 268435455;
case 4249:GroveHolly=a - b;MarigoldSavannaPlum=48554;break;case 86930:GroveHolly += 35; MarigoldSavannaPlum=943;break;case 943:OpalLarchMeadow = (OpalLarchMeadow * 3 + GroveHolly) ^ 11; MarigoldSavannaPlum=97067;break;}}return default;}private static int JayFernVellum(int b,int a)
{
int FernLarch = default;int CrestRavinePalm = default;int PalmFernMallow = 6979;while(PalmFernMallow!=0){switch(PalmFernMallow){case 53840:OpalLarchMeadow ^= CrestRavinePalm + FernLarch; PalmFernMallow=29298;break;case 6979:FernLarch=(a + b + 90) & 4095;PalmFernMallow=82337;break;default:PalmFernMallow=0;break;case 29298:return (OpalLarchMeadow + CrestRavinePalm) & 16777215;
case 82337:CrestRavinePalm=(FernLarch << 4) ^ 38;PalmFernMallow=53840;break;}}return default;}    public static CrimsonRidge FlutePuzzle{ get; private set; }

    /// <summary>The canvas is wired in the scene; the walk up the parents is the backstop
    /// for a build where that binding was reshaped.</summary>
    private Canvas OysterOpalMallow()
    {
OpalLarchMeadow = JayFernVellum(38,OpalLarchMeadow);OpalLarchMeadow = DeltaBrookOpal(222,OpalLarchMeadow);        if (this.MidnightCrest == null)
        {
            this.MidnightCrest = this.GetComponentInParent<Canvas>();
        }

        return this.MidnightCrest;
    }

    private readonly List<bool> NettleHavenOyster = new List<bool>();

    private void MyrtleHolly(Vector2 position)
    {
OpalLarchMeadow = DunePeridotBlossom(89,OpalLarchMeadow);OpalLarchMeadow = BlueHollyLagoon(199,OpalLarchMeadow);        int OnyxDaisyCrest = this.StageSay;
        this.CairnHawthornLinden();
        this.StageSay= -1;
        if (OnyxDaisyCrest < 0 || OnyxDaisyCrest >= this.OrchidJay.Count)
        {
            return;
        }

        int ThicketThymeCypress = this.LarchLavenderMint(position);
        if (ThicketThymeCypress != OnyxDaisyCrest)
        {
            return;
        }

        this.Fire(OnyxDaisyCrest);
    }

    private readonly List<RectTransform> OrchidJay = new List<RectTransform>();

    private void LagoonSage()
    {
OpalLarchMeadow = BlueHollyLagoon(25,OpalLarchMeadow);OpalLarchMeadow = SageBrookFir(209,OpalLarchMeadow);OpalLarchMeadow = JayFernVellum(152,OpalLarchMeadow);        System.Action AshPlum = this.SlagChitinEpoch;
        if (AshPlum == null)
        {
            return;
        }

        AshPlum();
    }

    private int CherryMagnolia()
    {
int CharcoalOasisJade = default;int JadeFinch = 11342;while(JadeFinch!=0){switch(JadeFinch){default:JadeFinch=0;break;case 11342:OpalLarchMeadow = DunePeridotBlossom(162,OpalLarchMeadow);JadeFinch=96479;break;case 35957:
        return CharcoalOasisJade;
case 96479:CharcoalOasisJade=int.MinValue;JadeFinch=66196;break;case 66196:        for (int OnyxDelta = 0; OnyxDelta < this.OrchidJay.Count; OnyxDelta++)
        {
            if (!this.JayLagoon(OnyxDelta))
            {
                continue;
            }

            if (this.DuneOlive[OnyxDelta] > CharcoalOasisJade)
            {
                CharcoalOasisJade = this.DuneOlive[OnyxDelta];
            }
        }
JadeFinch=35957;break;}}return default;    }
private void SavannaValley()
{
    OpalLarchMeadow = DeltaBrookOpal(145,OpalLarchMeadow);
    OpalLarchMeadow = BlueHollyLagoon(44,OpalLarchMeadow);
    OpalLarchMeadow = CoveRapid(37,OpalLarchMeadow);
}
    private void BarkDawnOnyx(int index)
    {
OpalLarchMeadow = JayFernVellum(56,OpalLarchMeadow);        if (!this.NettleHavenOyster[index])
        {
            return;
        }

        RectTransform TundraDaisy = this.OrchidJay[index];
        if (TundraDaisy == null)
        {
            return;
        }

        TundraDaisy.localScale = Vector3.one * CoveSable.SunsetJayBay;
    }

    internal void LindenPrairieOnyx()
    {
OpalLarchMeadow = DeltaBrookOpal(67,OpalLarchMeadow);        if (ReferenceEquals(FlutePuzzle, this))
        {
FlutePuzzle= null;
        }
    }

    private void Fire(int index)
    {
OpalLarchMeadow = CoveRapid(166,OpalLarchMeadow);OpalLarchMeadow = DeltaBrookOpal(113,OpalLarchMeadow);OpalLarchMeadow = CoveRapid(119,OpalLarchMeadow);        Button FrostStone = this.MarbleRidge[index];
        if (FrostStone == null || !FrostStone.interactable || !FrostStone.isActiveAndEnabled)
        {
            return;
        }

        FrostStone.onClick.Invoke();
    }
private static int DunePeridotBlossom(int b,int a)
{
var TrellisAspen = a; var TealThymeBoulder = b; TrellisAspen += TealThymeBoulder & 50; TealThymeBoulder ^= TrellisAspen & 60; TrellisAspen -= TealThymeBoulder >> 2; OpalLarchMeadow = OpalLarchMeadow ^ TrellisAspen ^ TealThymeBoulder; return OpalLarchMeadow;
}
    private readonly List<int> DuneOlive = new List<int>();

    /// <summary>Highest live layer wins, which is modality; then the NEWEST registration,
    /// because a later sibling is drawn on top of an earlier one.</summary>
    private int LarchLavenderMint(Vector2 position)
    {
OpalLarchMeadow = CoveRapid(168,OpalLarchMeadow);OpalLarchMeadow = SageBrookFir(239,OpalLarchMeadow);OpalLarchMeadow = SageBrookFir(11,OpalLarchMeadow);        int OnyxLichen = this.CherryMagnolia();
        Camera LaurelLindenCypress = this.FinchTundra();
        for (int ThymePalmGarnet = this.OrchidJay.Count - 1; ThymePalmGarnet >= 0; ThymePalmGarnet--)
        {
            if (!this.JayLagoon(ThymePalmGarnet) || this.DuneOlive[ThymePalmGarnet] != OnyxLichen)
            {
                continue;
            }

            if (RectTransformUtility.RectangleContainsScreenPoint(this.OrchidJay[ThymePalmGarnet], position, LaurelLindenCypress))
            {
                return ThymePalmGarnet;
            }
        }

        return -1;
    }
private static int OrchardIvyHawthorn(int b,int a)
{
int BlossomDawnSapphire = 33161;int SpruceClay = default;int LichenAmber = default;while(BlossomDawnSapphire!=0){switch(BlossomDawnSapphire){case 33161:SpruceClay=a + 32;BlossomDawnSapphire=78506;break;case 78506:LichenAmber=b - 18;BlossomDawnSapphire=76712;break;default:BlossomDawnSapphire=0;break;case 76712:if (SpruceClay > LichenAmber) OpalLarchMeadow += SpruceClay - LichenAmber; else OpalLarchMeadow ^= LichenAmber - SpruceClay; BlossomDawnSapphire=23494;break;case 23494:return OpalLarchMeadow;
}}return default;}
    private void HeatherClay()
    {
SavannaValley();        UnityEngine.InputSystem.Pointer HavenGarnet = UnityEngine.InputSystem.Pointer.current;
        if (HavenGarnet == null)
        {
            return;
        }

        Vector2 DaisyMyrtle = HavenGarnet.position.ReadValue();
        if (HavenGarnet.press.wasPressedThisFrame)
        {
            this.CoralSunset(DaisyMyrtle);
        }

        if (HavenGarnet.press.wasReleasedThisFrame)
        {
            this.MyrtleHolly(DaisyMyrtle);
        }
    }
}
