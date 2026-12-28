using UnityEngine;

/// <summary>
/// The screen state machine. Everything lives in ONE scene; a screen is a full-screen panel
/// under the canvas and a transition is SetActive - no index-based or name-based screen
/// switch happens anywhere in this project.
///
/// No game logic can run before the template reports start-up finished, and that is a
/// property of the HIERARCHY rather than a rule someone has to remember: every panel except
/// the splash ships inactive, and a deactivated panel gives its MonoBehaviours neither
/// OnEnable nor Start until this controller switches them on.
///
/// It also carries the handful of facts that outlive one panel - which patch to open next,
/// and how the last round ended - because the result card has to be correct on the very
/// first frame anyone sees of it, which means it must be filled before it is shown.
/// </summary>
public sealed class CdyApp : MonoBehaviour
{
    [SerializeField] private GameObject _splashPanel;
    [SerializeField] private GameObject _menuPanel;
    [SerializeField] private GameObject _gamePanel;
    [SerializeField] private GameObject _resultPanel;
    [SerializeField] private GameObject _mapPanel;
    [SerializeField] private GameObject _recipePanel;
    [SerializeField] private GameObject _collectionPanel;
    [SerializeField] private GameObject _dailyPanel;
    [SerializeField] private GameObject _rewardsPanel;
    [SerializeField] private GameObject _settingsPanel;
    [SerializeField] private GameObject _howToPanel;

    public static CdyApp Instance { get; private set; }

    /// <summary>The patch the bed is dealt for when the game panel is next shown.</summary>
    public int PendingStage { get; private set; }

    /// <summary>True when the next round is the daily timed one rather than a garden patch.</summary>
    public bool PendingDaily { get; private set; }

    /// <summary>Raised every time a patch is entered again, so two visits to one patch are
    /// two different gardens rather than the same picture twice.</summary>
    public int Attempt { get; private set; }

    /// <summary>A screen with a card open answers the device Back key itself. It is set while
    /// that screen is live and cleared when it leaves, so a stale handler cannot survive
    /// it.</summary>
    public System.Action BackHook { get; set; }

    // -- what the result card reads ----------------------------------------

    public bool LastWon { get; private set; }

    public bool LastDaily { get; private set; }

    public int LastStage { get; private set; }

    public int LastStars { get; private set; }

    public int LastLeftover { get; private set; }

    public int LastChain { get; private set; }

    public int LastBursts { get; private set; }

    public int LastSyrup { get; private set; }

    public int LastGatheredTotal { get; private set; }

    public string LastRecipe { get; private set; }

    public string LastShortfall { get; private set; }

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
        this.PrepareProfile();
        this.OpenSplash();
    }

    private void Update()
    {
        this.TickBackKey();
    }

    private void BindInstance()
    {
        Instance = this;
        this.PendingStage = 1;
        this.LastRecipe = "";
        this.LastShortfall = "";
    }

    private void DropInstance()
    {
        if (ReferenceEquals(Instance, this))
        {
            Instance = null;
        }
    }

    private void PrepareProfile()
    {
        CdyStore.SeedFirstVisit();
    }

    // -- the screens --------------------------------------------------------

    public void OpenSplash()
    {
        this.SetPanel(this._splashPanel);
    }

    public void OpenMenu()
    {
        this.SetPanel(this._menuPanel);
    }

    public void OpenMap()
    {
        this.SetPanel(this._mapPanel);
    }

    public void OpenRecipes()
    {
        this.SetPanel(this._recipePanel);
    }

    public void OpenCollection()
    {
        this.SetPanel(this._collectionPanel);
    }

    public void OpenDaily()
    {
        this.SetPanel(this._dailyPanel);
    }

    public void OpenRewards()
    {
        this.SetPanel(this._rewardsPanel);
    }

    public void OpenSettings()
    {
        this.SetPanel(this._settingsPanel);
    }

    public void OpenHowTo()
    {
        this.SetPanel(this._howToPanel);
    }

    public void OpenResult()
    {
        this.SetPanel(this._resultPanel);
    }

    /// <summary>The patch the hub's PLAY key opens: the furthest one unlocked.</summary>
    public int CurrentStage()
    {
        return CdyStore.Stage;
    }

    /// <summary>
    /// Enter a patch. The game panel is switched OFF first even when it is already the open
    /// one, because SetActive(true) on an active object raises no OnEnable - and without that
    /// the one key every winning player reaches, PLAY AGAIN, would be dead.
    /// </summary>
    public void OpenStage(int stage)
    {
        this.PendingStage = CdyConfig.ClampInt(stage, 1, CdyConfig.StageCount);
        this.PendingDaily = false;
        this.Attempt = this.Attempt + 1;
        this.HideAll();
        this.SetPanel(this._gamePanel);
    }

    /// <summary>Enter today's timed patch. It shares the board and the crediting with a
    /// garden patch and differs only in what ends it.</summary>
    public void OpenDailyRound()
    {
        this.PendingDaily = true;
        this.Attempt = this.Attempt + 1;
        this.HideAll();
        this.SetPanel(this._gamePanel);
    }

    /// <summary>
    /// Bank a finished round and remember it for the result card. The writing happens HERE,
    /// once, rather than on the card: a card can be rebuilt, and a round banked twice would
    /// credit its shelves and open its next patch twice over.
    /// </summary>
    public void RecordRun(CdyRun run, int stage)
    {
        if (run == null)
        {
            return;
        }

        this.LastWon = run.Won;
        this.LastDaily = run.Timed;
        this.LastStage = stage;
        this.LastStars = run.Stars();
        this.LastLeftover = run.Leftover();
        this.LastChain = run.BestChain;
        this.LastBursts = run.Bursts;
        this.LastSyrup = run.SyrupCredited;
        this.LastRecipe = run.Timed ? CdyConfig.Challenge : run.Stage.RecipeName();
        this.LastShortfall = this.Shortfall(run);

        int total = 0;
        for (int kind = 0; kind < CdyConfig.Kinds; kind++)
        {
            total = total + run.Gathered[kind];
            CdyStore.AddGathered(kind, run.Gathered[kind]);
        }

        this.LastGatheredTotal = total;
        this.BankProgress(run, stage);
    }

    private void BankProgress(CdyRun run, int stage)
    {
        if (run.Timed)
        {
            CdyStore.RecordDaily(run.Gathered[run.Stage.GoalKinds[0]]);
            return;
        }

        if (!run.Won)
        {
            return;
        }

        CdyStore.RecordStars(stage, run.Stars());
        CdyStore.LearnRecipe(stage);
        CdyStore.Unlock(stage + 1);
    }

    /// <summary>The line the result card prints when a round was lost: what the recipe was
    /// still short of, in its own words.</summary>
    private string Shortfall(CdyRun run)
    {
        if (run.Won)
        {
            return "";
        }

        for (int slot = 0; slot < run.Stage.GoalSlots; slot++)
        {
            if (run.GoalMet(slot))
            {
                continue;
            }

            return run.Stage.GoalLabel(slot) + " "
                + CdyConfig.OutOf(run.GoalDone(slot), run.Stage.GoalTargets[slot]);
        }

        if (!run.SyrupMet())
        {
            return "SYRUP " + CdyConfig.OutOf(run.SyrupDone(), run.Stage.SyrupGoal);
        }

        return "";
    }

    /// <summary>The patch the primary key on the result card offers: the next one after a
    /// clear, the same one after a loss.</summary>
    public int NextStage
    {
        get
        {
            if (!this.LastWon)
            {
                return this.LastStage;
            }

            return CdyConfig.ClampInt(this.LastStage + 1, 1, CdyConfig.StageCount);
        }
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
        this.Toggle(this._resultPanel, target);
        this.Toggle(this._mapPanel, target);
        this.Toggle(this._recipePanel, target);
        this.Toggle(this._collectionPanel, target);
        this.Toggle(this._dailyPanel, target);
        this.Toggle(this._rewardsPanel, target);
        this.Toggle(this._settingsPanel, target);
        this.Toggle(this._howToPanel, target);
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

    /// <summary>The device Back key reaches the Input System as the keyboard escape key. A
    /// screen with a card open answers it first; otherwise forward navigation returns to the
    /// hub, Back on the hub is left to the system, and the splash never answers at all -
    /// start-up belongs to the template.</summary>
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

        if (this.BackHook != null)
        {
            this.BackHook();
            return;
        }

        if (this._menuPanel != null && this._menuPanel.activeSelf)
        {
            return;
        }

        this.OpenMenu();
    }
}
