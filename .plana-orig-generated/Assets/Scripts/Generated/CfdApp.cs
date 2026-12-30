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
public sealed class CfdApp : MonoBehaviour
{
    [SerializeField] private GameObject _splashPanel;

    [SerializeField] private GameObject _menuPanel;

    [SerializeField] private GameObject _gamePanel;

    [SerializeField] private GameObject _lobbyPanel;

    [SerializeField] private GameObject _collectionPanel;

    [SerializeField] private GameObject _missionsPanel;

    [SerializeField] private GameObject _rewardsPanel;

    [SerializeField] private GameObject _safetyPanel;

    [SerializeField] private GameObject _settingsPanel;

    private CfdStrip _strips;

    private CfdRng _reelRng;

    private CfdRng _pityRng;

    private CfdRng _dropRng;

    private float _sessionStart;

    public static CfdApp Instance { get; private set; }

    /// <summary>The seed this session's reels were built from. The logging build prints it
    /// once, so a report of "the reels looked wrong" is reproducible from one number.</summary>
    public int Seed { get; private set; }

    /// <summary>The lane state: charge, streak, cold run and the running free dash.</summary>
    public CfdRound Round { get; private set; }

    /// <summary>Seconds this session has been open, on unscaled time, for the session clock
    /// on the safety sheet and for the break reminder.</summary>
    public float SessionSeconds
    {
        get { return Time.unscaledTime - this._sessionStart; }
    }

    private void OnEnable()
    {
        this.BindInstance();
    }

    private void OnDisable()
    {
        this.DropInstance();
    }

    private void Start()
    {
        this.Prepare();
        this.OpenSplash();
    }

    private void Update()
    {
        this.TickBackKey();
    }

    private void BindInstance()
    {
        Instance = this;
    }

    private void DropInstance()
    {
        if (ReferenceEquals(Instance, this))
        {
            Instance = null;
        }
    }

    private void Prepare()
    {
        CfdStore.EnsureReady();
        CfdStore.RollDay();
        this._sessionStart = Time.unscaledTime;
        this.OpenStreams();
        this.Round = new CfdRound().Init(CfdStore.Lane, CfdStore.PreviewUsed);
        this.LogSeed();
    }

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
        int session = CfdRng.Session(CfdStore.Salt, CfdStore.Sessions);
        this.Seed = session;
        this._reelRng = new CfdRng().Init(CfdRng.Stream(session, 0));
        this._pityRng = new CfdRng().Init(CfdRng.Stream(session, 1));
        this._dropRng = new CfdRng().Init(CfdRng.Stream(session, 2));
        CfdRng build = new CfdRng().Init(CfdRng.Stream(session, 3));
        this._strips = new CfdStrip().Build(build);
    }

    private void LogSeed()
    {
#if B_LOGS
        {
            Debug.Log("[crossing] seed=" + this.Seed.ToString()
                + " session=" + CfdStore.Sessions.ToString()
                + " lane=" + CfdStore.Lane.ToString()
                + " fallback=" + (this._strips != null && this._strips.UsedFallback).ToString());
        }
#endif
    }

    public CfdStrip Strips
    {
        get { return this._strips; }
    }

    public CfdRng ReelRng
    {
        get { return this._reelRng; }
    }

    public CfdRng PityRng
    {
        get { return this._pityRng; }
    }

    public CfdRng DropRng
    {
        get { return this._dropRng; }
    }

    /// <summary>Choose a stake lane. The charge the player has already earned carries over,
    /// clipped to whatever the new lane asks for, so moving up a lane is never a
    /// punishment.</summary>
    public void SelectLane(int lane)
    {
        CfdStore.ChooseLane(lane);
        if (this.Round != null)
        {
            this.Round.Retune(lane);
        }
    }

    // -- screens --------------------------------------------------------------

    public void OpenSplash()
    {
        this.SetPanel(this._splashPanel);
    }

    public void OpenMenu()
    {
        this.SetPanel(this._menuPanel);
    }

    public void OpenLobby()
    {
        this.SetPanel(this._lobbyPanel);
    }

    public void OpenCollection()
    {
        this.SetPanel(this._collectionPanel);
    }

    public void OpenMissions()
    {
        this.SetPanel(this._missionsPanel);
    }

    public void OpenRewards()
    {
        this.SetPanel(this._rewardsPanel);
    }

    public void OpenSafety()
    {
        this.SetPanel(this._safetyPanel);
    }

    public void OpenSettings()
    {
        this.SetPanel(this._settingsPanel);
    }

    /// <summary>
    /// Open the reels on a lane. The panel is switched OFF first even when it is already the
    /// open one, because SetActive(true) on an active object raises no OnEnable - and
    /// without that, SPIN AGAIN, the one key every player reaches, would be dead.
    /// </summary>
    public void OpenGame(int lane)
    {
        this.SelectLane(lane);
        this.HideAll();
        this.SetPanel(this._gamePanel);
    }

    private void HideAll()
    {
        this.SetPanel(null);
    }

    private void SetPanel(GameObject target)
    {
        this.Toggle(this._splashPanel, target);
        this.Toggle(this._menuPanel, target);
        this.Toggle(this._gamePanel, target);
        this.Toggle(this._lobbyPanel, target);
        this.Toggle(this._collectionPanel, target);
        this.Toggle(this._missionsPanel, target);
        this.Toggle(this._rewardsPanel, target);
        this.Toggle(this._safetyPanel, target);
        this.Toggle(this._settingsPanel, target);
    }

    private void Toggle(GameObject panel, GameObject target)
    {
        if (panel == null)
        {
            return;
        }

        bool wanted = target != null && ReferenceEquals(panel, target);
        if (panel.activeSelf != wanted)
        {
            panel.SetActive(wanted);
        }
    }

    /// <summary>The device Back key reaches the Input System as the keyboard escape key.
    /// Forward navigation returns to the hub; Back on the hub leaves the app to the system,
    /// and the brand card never answers at all - start-up belongs to the template.</summary>
    private void TickBackKey()
    {
        if (!this.BackPressed())
        {
            return;
        }

        this.HandleBack();
    }

    private bool BackPressed()
    {
        UnityEngine.InputSystem.Keyboard keyboard = UnityEngine.InputSystem.Keyboard.current;
        if (keyboard == null)
        {
            return false;
        }

        return keyboard.escapeKey.wasPressedThisFrame;
    }

    private void HandleBack()
    {
        if (this._splashPanel != null && this._splashPanel.activeSelf)
        {
            return;
        }

        if (this._menuPanel != null && this._menuPanel.activeSelf)
        {
            return;
        }

        this.OpenMenu();
    }
}
