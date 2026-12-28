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
public sealed class WoodLocust : MonoBehaviour
{
    [SerializeField] private GameObject QuartzMyrtle;

    public int SoonSoleNarcissus{ get; private set; }

    public void OpenRewards()
    {
FoxgloveShaleObsidian = MapleFable(31,FoxgloveShaleObsidian);FoxgloveShaleObsidian = MapleFable(34,FoxgloveShaleObsidian);        this.SetPanel(this.MyrtleFirBoulder);
    }

    /// <summary>A screen with a card open answers the device Back key itself. It is set while
    /// that screen is live and cleared when it leaves, so a stale handler cannot survive
    /// it.</summary>
    public System.Action FireflySpectatorDuo{ get; set; }
private void _idkdzxqf0c()
{
    FoxgloveShaleObsidian = OpalSageClover(199,FoxgloveShaleObsidian);
    FoxgloveShaleObsidian = PikeVerde(60,FoxgloveShaleObsidian);
    FoxgloveShaleObsidian = MapleFable(129,FoxgloveShaleObsidian);
}private static int FoxgloveShaleObsidian;private static int WillowSableReed(int b,int a)
{
var CedarSpruceGranite = (a % (21 + 1)) + b; for (var MarigoldDune = 0; MarigoldDune < 2; MarigoldDune++) CedarSpruceGranite = (CedarSpruceGranite ^ FoxgloveShaleObsidian) + 7; FoxgloveShaleObsidian = CedarSpruceGranite; return CedarSpruceGranite;
}    [SerializeField] private GameObject LaurelBlue;

    private void OnDisable()
    {
FoxgloveShaleObsidian = OpalSageClover(26,FoxgloveShaleObsidian);        this.DropInstance();
    }

    private void PrepareProfile()
    {
FoxgloveShaleObsidian = PikeVerde(158,FoxgloveShaleObsidian);FoxgloveShaleObsidian = GableVerdeFlint(113,FoxgloveShaleObsidian);        LongswordMordantSpine.SeedFirstVisit();
    }

    public int TwiceDue{ get; private set; }
private static int OpalSageClover(int b,int a)
{
int QuartzMarigoldEmerald = default;int BrambleBreeze = 24803;int ObsidianOnyxPeony = default;while(BrambleBreeze!=0){switch(BrambleBreeze){case 80031:return FoxgloveShaleObsidian ^ ObsidianOnyxPeony;
case 24803:ObsidianOnyxPeony=((a ^ 16) << 1) ^ b;BrambleBreeze=51095;break;case 51095:QuartzMarigoldEmerald=((b ^ 24) >> 1) ^ a;BrambleBreeze=43088;break;default:BrambleBreeze=0;break;case 43088:FoxgloveShaleObsidian = FoxgloveShaleObsidian + ObsidianOnyxPeony - QuartzMarigoldEmerald; BrambleBreeze=80031;break;}}return default;}
    private void Update()
    {
int OakThyme = 17571;while(OakThyme!=0){switch(OakThyme){default:OakThyme=0;break;case 21839:        this.TickBackKey();
OakThyme=0;break;case 87717:FoxgloveShaleObsidian = PikeVerde(149,FoxgloveShaleObsidian);OakThyme=70615;break;case 17571:FoxgloveShaleObsidian = PikeVerde(134,FoxgloveShaleObsidian);OakThyme=87717;break;case 70615:FoxgloveShaleObsidian = OpalSageClover(142,FoxgloveShaleObsidian);OakThyme=21839;break;}}    }
    [SerializeField] private GameObject PeridotJadeJade;
    [SerializeField] private GameObject TundraGranite;

    private void SetPanel(GameObject target)
    {
FoxgloveShaleObsidian = PikeVerde(7,FoxgloveShaleObsidian);        this.Toggle(target,this.KestrelEvergreen);
        this.Toggle(target,this.EmberCoal);
        this.Toggle(target,this.QuartzSnowSorrel);
        this.Toggle(target,this.GroveHemlock);
        this.Toggle(target,this.AspenSilverSavanna);
        this.Toggle(target,this.PeridotJadeJade);
        this.Toggle(target,this.LaurelBlue);
        this.Toggle(target,this.SnowTwilightRhodium);
        this.Toggle(target,this.MyrtleFirBoulder);
        this.Toggle(target,this.QuartzMyrtle);
        this.Toggle(target,this.TundraGranite);
    }

    private void Toggle(GameObject target,GameObject panel)
    {
FoxgloveShaleObsidian = WillowSableReed(12,FoxgloveShaleObsidian);FoxgloveShaleObsidian = MapleFable(71,FoxgloveShaleObsidian);FoxgloveShaleObsidian = GableVerdeFlint(175,FoxgloveShaleObsidian);        if (panel == null)
        {
            return;
        }

        bool LaurelLarchBreeze = target != null && ReferenceEquals(panel, target);
        if (panel.activeSelf != LaurelLarchBreeze)
        {
            panel.SetActive(LaurelLarchBreeze);
        }
    }
    [SerializeField] private GameObject QuartzSnowSorrel;

    public bool BadgerMiddle{ get; private set; }

    public void OpenCollection()
    {
FoxgloveShaleObsidian = WillowSableReed(85,FoxgloveShaleObsidian);FoxgloveShaleObsidian = GableVerdeFlint(26,FoxgloveShaleObsidian);        this.SetPanel(this.LaurelBlue);
    }

    public static WoodLocust AzureTogether{ get; private set; }
    [SerializeField] private GameObject MyrtleFirBoulder;

    private void BankProgress(int stage,PineSphere run)
    {
int HemlockMidnightEmber = 41169;while(HemlockMidnightEmber!=0){switch(HemlockMidnightEmber){case 41169:FoxgloveShaleObsidian = WillowSableReed(38,FoxgloveShaleObsidian);HemlockMidnightEmber=2938;break;case 56886:FoxgloveShaleObsidian = MapleFable(108,FoxgloveShaleObsidian);HemlockMidnightEmber=32837;break;case 78062:        LongswordMordantSpine.LearnRecipe(stage);
HemlockMidnightEmber=67494;break;case 31376:
        if (!run.ConjurerFemale)
        {
            return;
        }
HemlockMidnightEmber=92732;break;default:HemlockMidnightEmber=0;break;case 92732:
        LongswordMordantSpine.RecordStars(stage, run.Stars());
HemlockMidnightEmber=78062;break;case 2938:FoxgloveShaleObsidian = WillowSableReed(181,FoxgloveShaleObsidian);HemlockMidnightEmber=56886;break;case 67494:        LongswordMordantSpine.Unlock(stage + 1);
HemlockMidnightEmber=0;break;case 32837:        if (run.HeartSaintShop)
        {
            LongswordMordantSpine.RecordDaily(run.ThunderclapMast[run.NicheHammerHang.InventoryHeathen[0]]);
            return;
        }
HemlockMidnightEmber=31376;break;}}    }

    /// <summary>The device Back key reaches the Input System as the keyboard escape key. A
    /// screen with a card open answers it first; otherwise forward navigation returns to the
    /// hub, Back on the hub is left to the system, and the splash never answers at all -
    /// start-up belongs to the template.</summary>
    private void TickBackKey()
    {
int ButterWillowWillow = 82430;while(ButterWillowWillow!=0){switch(ButterWillowWillow){case 75840:        if (!this.BackPressed())
        {
            return;
        }
ButterWillowWillow=77936;break;case 82430:FoxgloveShaleObsidian = MapleFable(103,FoxgloveShaleObsidian);ButterWillowWillow=39131;break;case 95059:FoxgloveShaleObsidian = WillowSableReed(181,FoxgloveShaleObsidian);ButterWillowWillow=75840;break;default:ButterWillowWillow=0;break;case 77936:
        this.HandleBack();
ButterWillowWillow=0;break;case 39131:FoxgloveShaleObsidian = WillowSableReed(171,FoxgloveShaleObsidian);ButterWillowWillow=95059;break;}}    }

    public int TentProverbVerse{ get; private set; }

    /// <summary>True when the next round is the daily timed one rather than a garden patch.</summary>
    public bool GymRegista{ get; private set; }

    private void OnEnable()
    {
FoxgloveShaleObsidian = GableVerdeFlint(222,FoxgloveShaleObsidian);FoxgloveShaleObsidian = GableVerdeFlint(40,FoxgloveShaleObsidian);FoxgloveShaleObsidian = MapleFable(86,FoxgloveShaleObsidian);        {FoxgloveShaleObsidian = GableVerdeFlint(14,FoxgloveShaleObsidian);AzureTogether= this;
        this.CharterEpochJoy= 1;
        this.ClaimWadeSerum= "";
        this.ZincMudFoot= "";
}
    }
    [SerializeField] private GameObject SnowTwilightRhodium;
private static int MapleFable(int b,int a)
{
int EvergreenVermilionWavy = default;int SavannaPrairieEbony = default;int LavenderTwilightOpal = 46312;while(LavenderTwilightOpal!=0){switch(LavenderTwilightOpal){case 11047:SavannaPrairieEbony=(EvergreenVermilionWavy << 4) ^ 20;LavenderTwilightOpal=72461;break;case 61253:return (FoxgloveShaleObsidian + SavannaPrairieEbony) & 16777215;
case 72461:FoxgloveShaleObsidian ^= SavannaPrairieEbony + EvergreenVermilionWavy; LavenderTwilightOpal=61253;break;case 46312:EvergreenVermilionWavy=(a + b + 72) & 4095;LavenderTwilightOpal=11047;break;default:LavenderTwilightOpal=0;break;}}return default;}
    public void OpenHowTo()
    {
int HemlockHawthornSpring = 25303;while(HemlockHawthornSpring!=0){switch(HemlockHawthornSpring){case 25303:FoxgloveShaleObsidian = MapleFable(70,FoxgloveShaleObsidian);HemlockHawthornSpring=96676;break;case 96676:FoxgloveShaleObsidian = WillowSableReed(198,FoxgloveShaleObsidian);HemlockHawthornSpring=68642;break;default:HemlockHawthornSpring=0;break;case 68642:        this.SetPanel(this.TundraGranite);
HemlockHawthornSpring=0;break;}}    }

    private void HideAll()
    {
FoxgloveShaleObsidian = PikeVerde(230,FoxgloveShaleObsidian);        this.SetPanel(null);
    }

    public int MistakeVectorBounds{ get; private set; }

    public void OpenResult()
    {
int RavineDune = 95914;while(RavineDune!=0){switch(RavineDune){case 55762:        this.SetPanel(this.GroveHemlock);
RavineDune=0;break;case 99009:FoxgloveShaleObsidian = PikeVerde(51,FoxgloveShaleObsidian);RavineDune=55762;break;default:RavineDune=0;break;case 95914:FoxgloveShaleObsidian = OpalSageClover(93,FoxgloveShaleObsidian);RavineDune=79718;break;case 79718:FoxgloveShaleObsidian = WillowSableReed(125,FoxgloveShaleObsidian);RavineDune=99009;break;}}    }
private static int PikeVerde(int b,int a)
{
var TealClay = b; for (var DuneSeasideSky = 0; DuneSeasideSky < 5; DuneSeasideSky++) TealClay = (TealClay + a + 9) ^ (DuneSeasideSky * 51); FoxgloveShaleObsidian ^= TealClay >> 1; return FoxgloveShaleObsidian + (TealClay & 8191);
}
    // -- the screens --------------------------------------------------------

    public void OpenSplash()
    {
FoxgloveShaleObsidian = GableVerdeFlint(18,FoxgloveShaleObsidian);        this.SetPanel(this.KestrelEvergreen);
    }

    /// <summary>
    /// Enter a patch. The game panel is switched OFF first even when it is already the open
    /// one, because SetActive(true) on an active object raises no OnEnable - and without that
    /// the one key every winning player reaches, PLAY AGAIN, would be dead.
    /// </summary>
    public void OpenStage(int stage)
    {
int MossSaltBasalt = 28020;while(MossSaltBasalt!=0){switch(MossSaltBasalt){case 28020:_idkdzxqf0c();MossSaltBasalt=78289;break;case 78289:        this.CharterEpochJoy= GrimdarkGildArmory.ClampInt(stage, 1, GrimdarkGildArmory.ConsiderLighthouseClaw);
MossSaltBasalt=50419;break;case 50419:        this.GymRegista= false;
MossSaltBasalt=81870;break;case 22447:        this.SetPanel(this.QuartzSnowSorrel);
MossSaltBasalt=0;break;case 46905:        this.HideAll();
MossSaltBasalt=22447;break;default:MossSaltBasalt=0;break;case 81870:        this.PreferJaguar= this.PreferJaguar+ 1;
MossSaltBasalt=46905;break;}}    }

    public int BranchAssumeVest{ get; private set; }

    /// <summary>The patch the bed is dealt for when the game panel is next shown.</summary>
    public int CharterEpochJoy{ get; private set; }

    public void OpenSettings()
    {
FoxgloveShaleObsidian = PikeVerde(176,FoxgloveShaleObsidian);FoxgloveShaleObsidian = PikeVerde(68,FoxgloveShaleObsidian);        this.SetPanel(this.QuartzMyrtle);
    }

    private bool BackPressed()
    {
FoxgloveShaleObsidian = OpalSageClover(204,FoxgloveShaleObsidian);FoxgloveShaleObsidian = GableVerdeFlint(70,FoxgloveShaleObsidian);        UnityEngine.InputSystem.Keyboard CanyonLaurelSavanna = UnityEngine.InputSystem.Keyboard.current;
        if (CanyonLaurelSavanna == null)
        {
            return false;
        }

        return CanyonLaurelSavanna.escapeKey.wasPressedThisFrame;
    }

    private void HandleBack()
    {
FoxgloveShaleObsidian = WillowSableReed(94,FoxgloveShaleObsidian);        if (this.KestrelEvergreen != null && this.KestrelEvergreen.activeSelf)
        {
            return;
        }

        if (this.FireflySpectatorDuo!= null)
        {
int AspenOlive = 36119;while(AspenOlive!=0){switch(AspenOlive){default:AspenOlive=0;break;case 28084:            return;
case 36119:            this.FireflySpectatorDuo();
AspenOlive=28084;break;}}        }

        if (this.EmberCoal != null && this.EmberCoal.activeSelf)
        {
            return;
        }

        this.OpenMenu();
    }

    public void OpenRecipes()
    {
int CrestThicket = 62357;while(CrestThicket!=0){switch(CrestThicket){default:CrestThicket=0;break;case 62357:FoxgloveShaleObsidian = OpalSageClover(143,FoxgloveShaleObsidian);CrestThicket=48573;break;case 48573:        this.SetPanel(this.PeridotJadeJade);
CrestThicket=0;break;}}    }

    public void OpenMap()
    {
int SeasideBell = 41310;while(SeasideBell!=0){switch(SeasideBell){case 31849:        this.SetPanel(this.AspenSilverSavanna);
SeasideBell=0;break;case 13888:FoxgloveShaleObsidian = PikeVerde(115,FoxgloveShaleObsidian);SeasideBell=5478;break;default:SeasideBell=0;break;case 5478:FoxgloveShaleObsidian = MapleFable(74,FoxgloveShaleObsidian);SeasideBell=31849;break;case 41310:FoxgloveShaleObsidian = OpalSageClover(67,FoxgloveShaleObsidian);SeasideBell=13888;break;}}    }
    [SerializeField] private GameObject EmberCoal;

    private void Start()
    {
int PineBlueMarigold = 22992;while(PineBlueMarigold!=0){switch(PineBlueMarigold){case 22992:FoxgloveShaleObsidian = WillowSableReed(13,FoxgloveShaleObsidian);PineBlueMarigold=2146;break;case 32671:        this.OpenSplash();
PineBlueMarigold=0;break;default:PineBlueMarigold=0;break;case 2146:        this.PrepareProfile();
PineBlueMarigold=32671;break;}}    }

    /// <summary>The patch the primary key on the result card offers: the next one after a
    /// clear, the same one after a loss.</summary>
    public int RematchStrange    {
        get
        {
FoxgloveShaleObsidian = WillowSableReed(128,FoxgloveShaleObsidian);            if (!this.MindflareDaughter)
            {
                return this.TwiceDue;
            }

            return GrimdarkGildArmory.ClampInt(this.TwiceDue+ 1, 1, GrimdarkGildArmory.ConsiderLighthouseClaw);
        }
    }

    /// <summary>The patch the hub's PLAY key opens: the furthest one unlocked.</summary>
    public int CurrentStage()
    {
int SpireGroveAspen = 12177;while(SpireGroveAspen!=0){switch(SpireGroveAspen){default:SpireGroveAspen=0;break;case 34275:        return LongswordMordantSpine.FamilySecondAnchor;
case 12177:FoxgloveShaleObsidian = WillowSableReed(76,FoxgloveShaleObsidian);SpireGroveAspen=28891;break;case 6279:FoxgloveShaleObsidian = PikeVerde(172,FoxgloveShaleObsidian);SpireGroveAspen=34275;break;case 28891:FoxgloveShaleObsidian = GableVerdeFlint(90,FoxgloveShaleObsidian);SpireGroveAspen=6279;break;}}return default;    }

    // -- what the result card reads ----------------------------------------

    public bool MindflareDaughter{ get; private set; }
    [SerializeField] private GameObject AspenSilverSavanna;
    [SerializeField] private GameObject GroveHemlock;

    public int EightAroundClimb{ get; private set; }
private static int GableVerdeFlint(int b,int a)
{
var StoneClover = b; var CanyonHoneyForest = a; CanyonHoneyForest += StoneClover & 87; StoneClover ^= CanyonHoneyForest & 17; CanyonHoneyForest -= StoneClover >> 2; FoxgloveShaleObsidian = FoxgloveShaleObsidian ^ CanyonHoneyForest ^ StoneClover; return FoxgloveShaleObsidian;
}
    public string ZincMudFoot{ get; private set; }

    public void OpenMenu()
    {
int WalnutSpruce = 89602;while(WalnutSpruce!=0){switch(WalnutSpruce){default:WalnutSpruce=0;break;case 95482:        this.SetPanel(this.EmberCoal);
WalnutSpruce=0;break;case 89602:FoxgloveShaleObsidian = MapleFable(216,FoxgloveShaleObsidian);WalnutSpruce=95482;break;}}    }

    /// <summary>Enter today's timed patch. It shares the board and the crediting with a
    /// garden patch and differs only in what ends it.</summary>
    public void OpenDailyRound()
    {
int BreezeHickoryDaisy = 83480;while(BreezeHickoryDaisy!=0){switch(BreezeHickoryDaisy){case 83480:FoxgloveShaleObsidian = MapleFable(145,FoxgloveShaleObsidian);BreezeHickoryDaisy=2021;break;default:BreezeHickoryDaisy=0;break;case 20667:        this.HideAll();
BreezeHickoryDaisy=51744;break;case 8900:        this.GymRegista= true;
BreezeHickoryDaisy=23123;break;case 23123:        this.PreferJaguar= this.PreferJaguar+ 1;
BreezeHickoryDaisy=20667;break;case 51744:        this.SetPanel(this.QuartzSnowSorrel);
BreezeHickoryDaisy=0;break;case 1590:FoxgloveShaleObsidian = WillowSableReed(130,FoxgloveShaleObsidian);BreezeHickoryDaisy=8900;break;case 2021:FoxgloveShaleObsidian = MapleFable(25,FoxgloveShaleObsidian);BreezeHickoryDaisy=1590;break;}}    }

    private void DropInstance()
    {
FoxgloveShaleObsidian = GableVerdeFlint(19,FoxgloveShaleObsidian);FoxgloveShaleObsidian = MapleFable(157,FoxgloveShaleObsidian);FoxgloveShaleObsidian = OpalSageClover(192,FoxgloveShaleObsidian);        if (ReferenceEquals(AzureTogether, this))
        {
AzureTogether= null;
        }
    }
    [SerializeField] private GameObject KestrelEvergreen;

    public string ClaimWadeSerum{ get; private set; }

    public void OpenDaily()
    {
FoxgloveShaleObsidian = PikeVerde(19,FoxgloveShaleObsidian);FoxgloveShaleObsidian = PikeVerde(231,FoxgloveShaleObsidian);FoxgloveShaleObsidian = MapleFable(189,FoxgloveShaleObsidian);        this.SetPanel(this.SnowTwilightRhodium);
    }

    /// <summary>The line the result card prints when a round was lost: what the recipe was
    /// still short of, in its own words.</summary>
    private string Shortfall(PineSphere run)
    {
int JuniperRapid = 8691;while(JuniperRapid!=0){switch(JuniperRapid){default:JuniperRapid=0;break;case 98453:        if (run.ConjurerFemale)
        {
            return "";
        }
JuniperRapid=19862;break;case 26935:
        if (!run.SyrupMet())
        {
            return global::MethaneChronicle.DcxP(new byte[]{67, 111, 249, 118, 236, 54}) + GrimdarkGildArmory.OutOf(run.SyrupDone(), run.NicheHammerHang.ImplyWrapHood);
        }
JuniperRapid=21025;break;case 19862:
        for (int EmeraldCypress = 0; EmeraldCypress < run.NicheHammerHang.AlcoveDart; EmeraldCypress++)
        {
            if (run.GoalMet(EmeraldCypress))
            {
                continue;
            }

            return run.NicheHammerHang.GoalLabel(EmeraldCypress) + global::MethaneChronicle.DcxP(new byte[]{48})
                + GrimdarkGildArmory.OutOf(run.GoalDone(EmeraldCypress), run.NicheHammerHang.GuildbankKnow[EmeraldCypress]);
        }
JuniperRapid=26935;break;case 21025:
        return "";
case 8691:FoxgloveShaleObsidian = MapleFable(74,FoxgloveShaleObsidian);JuniperRapid=98453;break;}}return default;    }

    /// <summary>Raised every time a patch is entered again, so two visits to one patch are
    /// two different gardens rather than the same picture twice.</summary>
    public int PreferJaguar{ get; private set; }

    /// <summary>
    /// Bank a finished round and remember it for the result card. The writing happens HERE,
    /// once, rather than on the card: a card can be rebuilt, and a round banked twice would
    /// credit its shelves and open its next patch twice over.
    /// </summary>
    public void RecordRun(PineSphere run, int stage)
    {
FoxgloveShaleObsidian = GableVerdeFlint(159,FoxgloveShaleObsidian);        if (run == null)
        {
            return;
        }

        this.MindflareDaughter= run.ConjurerFemale;
        this.BadgerMiddle= run.HeartSaintShop;
        this.TwiceDue= stage;
        this.TentProverbVerse= run.Stars();
        this.SoonSoleNarcissus= run.Leftover();
        this.BranchAssumeVest= run.CirculationTeenYour;
        this.StaveAndroid= run.WarpRocketjumpHelp;
        this.EightAroundClimb= run.ForkCallsign;
        this.ClaimWadeSerum= run.HeartSaintShop? GrimdarkGildArmory.RecipeDiscover: run.NicheHammerHang.RecipeName();
        this.ZincMudFoot= this.Shortfall(run);

        int BlueHollyTrellis = 0;
        for (int StoneBrookGlade = 0; StoneBrookGlade < GrimdarkGildArmory.CroftIdeaGive; StoneBrookGlade++)
        {
            BlueHollyTrellis = BlueHollyTrellis + run.ThunderclapMast[StoneBrookGlade];
            LongswordMordantSpine.AddGathered(StoneBrookGlade, run.ThunderclapMast[StoneBrookGlade]);
        }

        this.MistakeVectorBounds= BlueHollyTrellis;
        this.BankProgress(stage,run);
    }

    public int StaveAndroid{ get; private set; }
}
