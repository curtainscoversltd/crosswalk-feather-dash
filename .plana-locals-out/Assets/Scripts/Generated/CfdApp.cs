using UnityEngine;

/// <summary>
/// The screen state machine, and the handful of facts that outlive one screen.
///
/// Everything lives in ONE scene; a screen is a full-screen panel under the canvas and a
/// transition is SetActive - no index-based or name-based scene switch happens anywhere in
/// this project.
///
/// No game logic can run before the template reports start-up finished, and that is a
/// property of the HIERARCHY rather than a rule someone has to remember: every panel except
/// the brand card ships inactive, and a deactivated panel gives its MonoBehaviours neither
/// OnEnable nor Start until this controller switches them on.
///
/// It also owns the reel strips and the live lane state. A machine whose signal charge reset
/// every time its owner glanced at the collection would be a machine nobody could fill, so
/// the charge, the streak and the cold run belong to the SESSION and not to the panel.
/// </summary>
public sealed class ElegantAbility : MonoBehaviour
{

    /// <summary>Seconds this session has been open, on unscaled time, for the session clock
    /// on the safety sheet and for the break reminder.</summary>
    public float CleverMareSpot    {
        get { JasmineMaple = PineMoss(156,JasmineMaple);JasmineMaple = FlintLarch(211,JasmineMaple);return Time.unscaledTime - this.ClayLilac; }
    }


[global::System.Diagnostics.Conditional("B_LOGS")]
private void _pg_b_logs_gu8o1ugp()
{
int OakSlate = 16879;while(OakSlate!=0){switch(OakSlate){case 48426:JasmineMaple = NordTeal(91,JasmineMaple);OakSlate=20243;break;case 20243:    {
        Debug.Log(global::VioletTomb.DcxP(new byte[]{18, 169, 92, 52, 110, 113, 3, 77, 110, 95, 46, 192, 56, 175, 46, 182}) + this.ZodiacClipped.ToString() + global::VioletTomb.DcxP(new byte[]{105, 185, 75, 40, 110, 107, 5, 77, 52}) + MatchmakerAlloy.MacroInvertedWeigh.ToString() + global::VioletTomb.DcxP(new byte[]{105, 166, 79, 53, 120, 63}) + MatchmakerAlloy.RapidfireConcert.ToString() + global::VioletTomb.DcxP(new byte[]{105, 172, 79, 55, 113, 96, 11, 64, 98, 63}) + (this.HeatherViolet != null && this.HeatherViolet.StoryInstead).ToString());
    }
OakSlate=0;break;case 16879:JasmineMaple = NordTeal(213,JasmineMaple);OakSlate=48426;break;default:OakSlate=0;break;}}}

    private HoldMite OrchardGrove;

    private bool BackPressed()
    {
JasmineMaple = PineMoss(232,JasmineMaple);JasmineMaple = MesaThorn(121,JasmineMaple);        UnityEngine.InputSystem.Keyboard MarshThyme = UnityEngine.InputSystem.Keyboard.current;
        if (MarshThyme == null)
        {
            return false;
        }

        return MarshThyme.escapeKey.wasPressedThisFrame;
    }

    private void Toggle(GameObject target,GameObject panel)
    {
JasmineMaple = FlintLarch(28,JasmineMaple);        if (panel == null)
        {
            return;
        }

        bool JuniperCoralBell = target != null && ReferenceEquals(panel, target);
        if (panel.activeSelf != JuniperCoralBell)
        {
            panel.SetActive(JuniperCoralBell);
        }
    }
private static int NordTeal(int b,int a)
{
var SorrelAshDew = ((a ^ 54) << 1) ^ b; var NightshadeAspen = ((b ^ 7) >> 1) ^ a; JasmineMaple = JasmineMaple + SorrelAshDew - NightshadeAspen; return JasmineMaple ^ SorrelAshDew;
}
    private HoldMite DewMarsh;

    [SerializeField] private GameObject CopperPeony;

    public void OpenSettings()
    {
int GraniteSilverCrest = 49863;while(GraniteSilverCrest!=0){switch(GraniteSilverCrest){case 50888:        this.SetPanel(this.ThymeCanyonHoney);
GraniteSilverCrest=0;break;case 49863:JasmineMaple = MesaThorn(83,JasmineMaple);GraniteSilverCrest=44793;break;case 44793:JasmineMaple = FlintLarch(104,JasmineMaple);GraniteSilverCrest=65897;break;case 65897:JasmineMaple = MesaThorn(150,JasmineMaple);GraniteSilverCrest=50888;break;default:GraniteSilverCrest=0;break;}}    }

    public void OpenCollection()
    {
JasmineMaple = PineMoss(17,JasmineMaple);JasmineMaple = FlintLarch(68,JasmineMaple);JasmineMaple = FlintLarch(155,JasmineMaple);        this.SetPanel(this.MossOasis);
    }
private static int JasmineMaple;
    public void OpenSafety()
    {
JasmineMaple = FlintLarch(12,JasmineMaple);JasmineMaple = PineMoss(180,JasmineMaple);JasmineMaple = NordTeal(240,JasmineMaple);        this.SetPanel(this.VermilionIvoryObsidian);
    }

    /// <summary>The device Back key reaches the Input System as the keyboard escape key.
    /// Forward navigation returns to the hub; Back on the hub leaves the app to the system,
    /// and the brand card never answers at all - start-up belongs to the template.</summary>
    private void TickBackKey()
    {
JasmineMaple = MesaThorn(51,JasmineMaple);JasmineMaple = PineMoss(7,JasmineMaple);JasmineMaple = NordTeal(138,JasmineMaple);        if (!this.BackPressed())
        {
            return;
        }

        this.HandleBack();
    }

    private float ClayLilac;
private static int FlintLarch(int b,int a)
{
var GarnetSummitPalm = a + b + 15; JasmineMaple = (JasmineMaple ^ GarnetSummitPalm) + 59; return JasmineMaple & 2147483647;
}
    private void HandleBack()
    {
int NettleSorrelIvy = 30344;while(NettleSorrelIvy!=0){switch(NettleSorrelIvy){case 59366:
        this.OpenMenu();
NettleSorrelIvy=0;break;case 65710:JasmineMaple = MesaThorn(238,JasmineMaple);NettleSorrelIvy=49725;break;case 49725:JasmineMaple = PineMoss(176,JasmineMaple);NettleSorrelIvy=90787;break;case 90787:        if (this.OrchidDelta != null && this.OrchidDelta.activeSelf)
        {
            return;
        }
NettleSorrelIvy=15874;break;case 15874:
        if (this.LavenderClayVermilion != null && this.LavenderClayVermilion.activeSelf)
        {
            return;
        }
NettleSorrelIvy=59366;break;default:NettleSorrelIvy=0;break;case 30344:JasmineMaple = FlintLarch(142,JasmineMaple);NettleSorrelIvy=65710;break;}}    }
private static int MesaThorn(int b,int a)
{
int PlumLotus = 19233;int BlueBeech = default;while(PlumLotus!=0){switch(PlumLotus){case 29440:if (BlueBeech < 0) BlueBeech = -BlueBeech + 10; PlumLotus=829;break;case 35184:return JasmineMaple;
case 829:JasmineMaple = (JasmineMaple * 5 + BlueBeech) ^ 10; PlumLotus=35184;break;default:PlumLotus=0;break;case 19233:BlueBeech=a ^ (b << 3) ^ 38;PlumLotus=29440;break;}}return default;}
    private void DropInstance()
    {
JasmineMaple = FlintLarch(58,JasmineMaple);        if (ReferenceEquals(TruckRibbontrail, this))
        {
TruckRibbontrail= null;
        }
    }

    private void Prepare()
    {
JasmineMaple = PineMoss(137,JasmineMaple);JasmineMaple = MesaThorn(160,JasmineMaple);_pp2dj4m3f9();
        this.ClayLilac = Time.unscaledTime;
        this.OpenStreams();
        this.PositiveDoctorExist= new FixExplain().Init(MatchmakerAlloy.RapidfireConcert, MatchmakerAlloy.BaronyFierceCull);
        this.LogSeed();
    }

    // -- screens --------------------------------------------------------------

    public void OpenSplash()
    {
JasmineMaple = MesaThorn(31,JasmineMaple);JasmineMaple = NordTeal(58,JasmineMaple);JasmineMaple = FlintLarch(171,JasmineMaple);        this.SetPanel(this.OrchidDelta);
    }

    public BeakerCanal FancyWantAccount    {
        get { int CoveCairnVellum = 51802;while(CoveCairnVellum!=0){switch(CoveCairnVellum){default:CoveCairnVellum=0;break;case 51802:JasmineMaple = FlintLarch(146,JasmineMaple);CoveCairnVellum=79729;break;case 8901:JasmineMaple = PineMoss(204,JasmineMaple);CoveCairnVellum=77142;break;case 79729:JasmineMaple = MesaThorn(195,JasmineMaple);CoveCairnVellum=8901;break;case 77142:return this.HeatherViolet; }}return default;}
    }

    [SerializeField] private GameObject VermilionIvoryObsidian;

    public HoldMite ThirtyHallEmbark    {
        get { int LichenGrove = 71439;while(LichenGrove!=0){switch(LichenGrove){case 54568:JasmineMaple = FlintLarch(19,JasmineMaple);LichenGrove=2540;break;case 71439:JasmineMaple = FlintLarch(181,JasmineMaple);LichenGrove=54568;break;default:LichenGrove=0;break;case 39500:return this.DewMarsh; case 2540:JasmineMaple = PineMoss(194,JasmineMaple);LichenGrove=39500;break;}}return default;}
    }

    [SerializeField] private GameObject MossOasis;

    private void HideAll()
    {
JasmineMaple = NordTeal(15,JasmineMaple);JasmineMaple = FlintLarch(110,JasmineMaple);        this.SetPanel(null);
    }

    [SerializeField] private GameObject DuskVellum;

    private void Update()
    {
JasmineMaple = FlintLarch(104,JasmineMaple);JasmineMaple = FlintLarch(51,JasmineMaple);        this.TickBackKey();
    }

    /// <summary>The lane state: charge, streak, cold run and the running free dash.</summary>
    public FixExplain PositiveDoctorExist{ get; private set; }

    /// <summary>The seed this session's reels were built from. The logging build prints it
    /// once, so a report of "the reels looked wrong" is reproducible from one number.</summary>
    public int ZodiacClipped{ get; private set; }

    /// <summary>
    /// Four streams, opened once a session from one mixed seed.
    ///
    /// They are kept apart on purpose. The dry-streak guard re-draws stops, and if it drew
    /// them from the REEL stream every nudge would shift the whole reel sequence afterwards
    /// - the guard would silently become a different machine rather than a nudge inside the
    /// same one.
    /// </summary>
    private void OpenStreams()
    {
JasmineMaple = FlintLarch(133,JasmineMaple);JasmineMaple = MesaThorn(94,JasmineMaple);        int SummitCypressBurrow = HoldMite.Session(MatchmakerAlloy.InfractionInvadePheasant, MatchmakerAlloy.MacroInvertedWeigh);
        this.ZodiacClipped= SummitCypressBurrow;
        this.OrchardGrove = new HoldMite().Init(HoldMite.Stream(SummitCypressBurrow, 0));
        this.DewMarsh = new HoldMite().Init(HoldMite.Stream(SummitCypressBurrow, 1));
        this.MyrtleClayGrove = new HoldMite().Init(HoldMite.Stream(SummitCypressBurrow, 2));
        HoldMite MossRavineMeadow = new HoldMite().Init(HoldMite.Stream(SummitCypressBurrow, 3));
        this.HeatherViolet = new BeakerCanal().Build(MossRavineMeadow);
    }

    public HoldMite ExtremeSmall    {
        get { int AshEvergreen = 2253;while(AshEvergreen!=0){switch(AshEvergreen){case 2253:JasmineMaple = MesaThorn(104,JasmineMaple);AshEvergreen=94768;break;default:AshEvergreen=0;break;case 94768:return this.OrchardGrove; }}return default;}
    }

    [SerializeField] private GameObject LavenderClayVermilion;

    /// <summary>
    /// Open the reels on a lane. The panel is switched OFF first even when it is already the
    /// open one, because SetActive(true) on an active object raises no OnEnable - and
    /// without that, SPIN AGAIN, the one key every player reaches, would be dead.
    /// </summary>
    public void OpenGame(int lane)
    {
JasmineMaple = PineMoss(132,JasmineMaple);JasmineMaple = PineMoss(158,JasmineMaple);JasmineMaple = PineMoss(41,JasmineMaple);        this.SelectLane(lane);
        this.HideAll();
        this.SetPanel(this.CopperPeony);
    }
private void _pp2dj4m3f9()
{
    JasmineMaple = NordTeal(211,JasmineMaple);
    MatchmakerAlloy.EnsureReady();
    MatchmakerAlloy.RollDay();
}
    public void OpenRewards()
    {
int BayPlum = 18816;while(BayPlum!=0){switch(BayPlum){case 68625:        this.SetPanel(this.DuskVellum);
BayPlum=0;break;case 18816:JasmineMaple = NordTeal(57,JasmineMaple);BayPlum=5442;break;case 46752:JasmineMaple = MesaThorn(89,JasmineMaple);BayPlum=68625;break;default:BayPlum=0;break;case 5442:JasmineMaple = FlintLarch(213,JasmineMaple);BayPlum=46752;break;}}    }

    public HoldMite FurnaceSafeguardLaw    {
        get { JasmineMaple = PineMoss(16,JasmineMaple);return this.MyrtleClayGrove; }
    }

    [SerializeField] private GameObject ThymeCanyonHoney;

    private void LogSeed()
    {
int BlueLilac = 26540;while(BlueLilac!=0){switch(BlueLilac){default:BlueLilac=0;break;case 71853:        _pg_b_logs_gu8o1ugp();
BlueLilac=0;break;case 26540:JasmineMaple = NordTeal(137,JasmineMaple);BlueLilac=23074;break;case 23074:JasmineMaple = FlintLarch(96,JasmineMaple);BlueLilac=71853;break;}}    }

    [SerializeField] private GameObject MapleCherry;

    private void OnDisable()
    {
int ZinniaCypressAmber = 36622;while(ZinniaCypressAmber!=0){switch(ZinniaCypressAmber){case 36622:JasmineMaple = MesaThorn(150,JasmineMaple);ZinniaCypressAmber=7424;break;case 7424:        this.DropInstance();
ZinniaCypressAmber=0;break;default:ZinniaCypressAmber=0;break;}}    }

    [SerializeField] private GameObject PeridotClaySavanna;
    [SerializeField] private GameObject OrchidDelta;

    private BeakerCanal HeatherViolet;
private static int PineMoss(int b,int a)
{
int CypressGranite = default;int JuniperSaltTundra = 95631;int SpringCrimson = default;while(JuniperSaltTundra!=0){switch(JuniperSaltTundra){case 95263:SpringCrimson=b + 85;JuniperSaltTundra=51114;break;case 83386:SpringCrimson += CypressGranite & 56; JuniperSaltTundra=49321;break;case 95631:CypressGranite=a;JuniperSaltTundra=95263;break;case 49321:JasmineMaple = CypressGranite + SpringCrimson; JuniperSaltTundra=31424;break;case 51114:CypressGranite ^= SpringCrimson >> 1; JuniperSaltTundra=83386;break;default:JuniperSaltTundra=0;break;case 31424:return JasmineMaple;
}}return default;}
    private void OnEnable()
    {
JasmineMaple = MesaThorn(250,JasmineMaple);        this.BindInstance();
    }

    public void OpenLobby()
    {
JasmineMaple = NordTeal(58,JasmineMaple);JasmineMaple = PineMoss(239,JasmineMaple);JasmineMaple = NordTeal(155,JasmineMaple);        this.SetPanel(this.PeridotClaySavanna);
    }

    private void BindInstance()
    {
int AutumnCloverBoulder = 74106;while(AutumnCloverBoulder!=0){switch(AutumnCloverBoulder){default:AutumnCloverBoulder=0;break;case 44559:TruckRibbontrail= this;
AutumnCloverBoulder=0;break;case 18668:JasmineMaple = NordTeal(21,JasmineMaple);AutumnCloverBoulder=44559;break;case 74106:JasmineMaple = PineMoss(28,JasmineMaple);AutumnCloverBoulder=14372;break;case 14372:JasmineMaple = FlintLarch(192,JasmineMaple);AutumnCloverBoulder=18668;break;}}    }

    public void OpenMissions()
    {
JasmineMaple = FlintLarch(202,JasmineMaple);JasmineMaple = PineMoss(89,JasmineMaple);JasmineMaple = FlintLarch(21,JasmineMaple);        this.SetPanel(this.MapleCherry);
    }

    private void SetPanel(GameObject target)
    {
JasmineMaple = FlintLarch(5,JasmineMaple);        this.Toggle(target,this.OrchidDelta);
        this.Toggle(target,this.LavenderClayVermilion);
        this.Toggle(target,this.CopperPeony);
        this.Toggle(target,this.PeridotClaySavanna);
        this.Toggle(target,this.MossOasis);
        this.Toggle(target,this.MapleCherry);
        this.Toggle(target,this.DuskVellum);
        this.Toggle(target,this.VermilionIvoryObsidian);
        this.Toggle(target,this.ThymeCanyonHoney);
    }

    public void OpenMenu()
    {
JasmineMaple = MesaThorn(77,JasmineMaple);        this.SetPanel(this.LavenderClayVermilion);
    }

    private HoldMite MyrtleClayGrove;

    private void Start()
    {
JasmineMaple = NordTeal(249,JasmineMaple);        this.Prepare();
        this.OpenSplash();
    }

    /// <summary>Choose a stake lane. The charge the player has already earned carries over,
    /// clipped to whatever the new lane asks for, so moving up a lane is never a
    /// punishment.</summary>
    public void SelectLane(int lane)
    {
int CloveZinniaJay = 71994;while(CloveZinniaJay!=0){switch(CloveZinniaJay){case 71994:JasmineMaple = PineMoss(243,JasmineMaple);CloveZinniaJay=56404;break;case 70022:        if (this.PositiveDoctorExist!= null)
        {
            this.PositiveDoctorExist.Retune(lane);
        }
CloveZinniaJay=0;break;default:CloveZinniaJay=0;break;case 84235:JasmineMaple = PineMoss(73,JasmineMaple);CloveZinniaJay=5313;break;case 5313:        MatchmakerAlloy.ChooseLane(lane);
CloveZinniaJay=70022;break;case 56404:JasmineMaple = PineMoss(130,JasmineMaple);CloveZinniaJay=84235;break;}}    }

    public static ElegantAbility TruckRibbontrail{ get; private set; }
}
