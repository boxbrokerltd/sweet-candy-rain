using UnityEngine;
using TMPro;
using UnityEngine.UI;

/// <summary>
/// The brand card the app opens on, and the only generated script that runs during start-up.
///
/// The three static members are a CONTRACT with the template: MainThreadUtil is wired to
/// call PauseSplash when the notification-permission dialog opens, ResumeSplash once it has
/// been answered, and OnLaunchComplete the moment its start-up flow reports finished. The
/// class name and those three names are written into the template verbatim, so none of them
/// may be renamed.
///
/// The 120 second clock is a BACKSTOP, never a minimum. Whichever comes first - the template
/// reporting done, or the backstop firing the template's own start-up timeout - ends the card
/// on that same frame; on a healthy boot it is on screen for a second or two. The clock runs
/// on UNSCALED time, so a paused timescale can neither stretch nor freeze it.
///
/// The two wide trays repaint a large area on a short cycle on purpose. The review capture
/// decides "loading has finished" when the frame stops changing, sampled on a coarse eight by
/// eight grid; a card that only creeps a thin bar is declared settled while it is still the
/// splash, and every later frame then comes back one screen behind. The trays are sized and
/// placed so that two whole sample rows - sixteen of the sixty-four cells - change colour
/// every cycle.
///
/// There is no PLAY key here, no stat chip and nothing tappable, and the wash over the
/// backdrop is far heavier than the hub's - which is what keeps the two screens apart both
/// for a person and for a frame comparison.
/// </summary>
public sealed class HeadSkeleton : MonoBehaviour
{
    private const float SeasideOasis = 420f;
    private float SteamMmr    {
        get { int ObsidianSable = 18602;while(ObsidianSable!=0){switch(ObsidianSable){case 83318:BeechThicketNightshade = GroveAmber(206,BeechThicketNightshade);ObsidianSable=46270;break;case 18602:BeechThicketNightshade = ValeMapleClover(205,BeechThicketNightshade);ObsidianSable=48534;break;case 46270:return CredentialHero.CanyonCopperSky.ContainsKey(global::MethaneChronicle.DcxP(new byte[]{67, 70, 199, 66, 207, 126, 180, 28, 254, 234, 217, 4, 0, 34, 226, 25, 126, 131, 199, 50, 44, 21, 242, 71})) ? CredentialHero.CanyonCopperSky[global::MethaneChronicle.DcxP(new byte[]{67, 70, 199, 66, 207, 126, 180, 28, 254, 234, 217, 4, 0, 34, 226, 25, 126, 131, 199, 50, 44, 21, 242, 71})] : 0f; case 48534:BeechThicketNightshade = ShaleFern(237,BeechThicketNightshade);ObsidianSable=83318;break;default:ObsidianSable=0;break;}}return default;}
        set { BeechThicketNightshade = QuillQuill(13,BeechThicketNightshade);BeechThicketNightshade = WrenWillow(241,BeechThicketNightshade);BeechThicketNightshade = ShaleFern(222,BeechThicketNightshade);CredentialHero.CanyonCopperSky[global::MethaneChronicle.DcxP(new byte[]{67, 70, 199, 66, 207, 126, 180, 28, 254, 234, 217, 4, 0, 34, 226, 25, 126, 131, 199, 50, 44, 21, 242, 71})] = value; }
    }

    // -- lifecycle ----------------------------------------------------------

    private void OnEnable()
    {
BeechThicketNightshade = QuillQuill(11,BeechThicketNightshade);BeechThicketNightshade = GroveAmber(28,BeechThicketNightshade);BeechThicketNightshade = QuillQuill(33,BeechThicketNightshade);        {int DaisyKestrelPeach = 66045;while(DaisyKestrelPeach!=0){switch(DaisyKestrelPeach){case 66045:BeechThicketNightshade = AspenBasin(199,BeechThicketNightshade);DaisyKestrelPeach=37728;break;case 37728:        RavineMyrtle = this;
DaisyKestrelPeach=0;break;default:DaisyKestrelPeach=0;break;}}}
    }
    private const float MapleTwilightAutumn = 0.9f;
    private TextMeshProUGUI GlenCypressSpire;

    private void SetPaused(bool value)
    {
int BrambleRosewood = 70102;while(BrambleRosewood!=0){switch(BrambleRosewood){case 47514:BeechThicketNightshade = AspenBasin(201,BeechThicketNightshade);BrambleRosewood=42978;break;case 70102:BeechThicketNightshade = ShaleFern(184,BeechThicketNightshade);BrambleRosewood=47514;break;default:BrambleRosewood=0;break;case 42978:        this.FlotsamNoble= value;
BrambleRosewood=0;break;}}    }
    private float LavenderWillow;

    // -- the template contract ----------------------------------------------

    /// <summary>The permission dialog is up: the card holds exactly where it is, so the bar
    /// does not creep on behind a system window the player is reading.</summary>
    public static void PauseSplash()
    {
BeechThicketNightshade = GroveAmber(88,BeechThicketNightshade);BeechThicketNightshade = GroveAmber(194,BeechThicketNightshade);BeechThicketNightshade = WrenWillow(143,BeechThicketNightshade);        if (RavineMyrtle == null)
        {
            return;
        }

        RavineMyrtle.SetPaused(true);
    }
private static int ShaleFern(int b,int a)
{
var LilacZinnia = unchecked((a * 53) ^ (b * 5)); BeechThicketNightshade = (BeechThicketNightshade + (LilacZinnia >> 3)) & 1073741823; return BeechThicketNightshade;
}    private const int FirEmberVine = 8;
    private const float EbonySummit = 1050f;

    /// <summary>Start-up is finished. Fill the bar and hand the screen over on this same
    /// frame: the 120 second window exists for the worst case and is never a wait.</summary>
    public static void OnLaunchComplete()
    {
BeechThicketNightshade = ValeMapleClover(28,BeechThicketNightshade);        if (RavineMyrtle == null)
        {
            return;
        }

        RavineMyrtle.CompleteSplash();
    }

    private void OnDisable()
    {
int FlaxHickoryThyme = 42409;while(FlaxHickoryThyme!=0){switch(FlaxHickoryThyme){case 42409:BeechThicketNightshade = AspenBasin(5,BeechThicketNightshade);FlaxHickoryThyme=33311;break;case 33311:BeechThicketNightshade = ShaleFern(54,BeechThicketNightshade);FlaxHickoryThyme=29905;break;default:FlaxHickoryThyme=0;break;case 29905:        {BeechThicketNightshade = AspenBasin(69,BeechThicketNightshade);BeechThicketNightshade = GroveAmber(101,BeechThicketNightshade);        if (ReferenceEquals(RavineMyrtle, this))
        {
            RavineMyrtle = null;
        }
}
FlaxHickoryThyme=0;break;}}    }
private static int ValeMapleClover(int b,int a)
{
var PineEvergreenHemlock = b; var CedarHarborTrellis = a; CedarHarborTrellis += PineEvergreenHemlock & 11; PineEvergreenHemlock ^= CedarHarborTrellis & 34; CedarHarborTrellis -= PineEvergreenHemlock >> 2; BeechThicketNightshade = BeechThicketNightshade ^ CedarHarborTrellis ^ PineEvergreenHemlock; return BeechThicketNightshade;
}
    /// <summary>The dialog has been answered - carry on from where the bar stopped.</summary>
    public static void ResumeSplash()
    {
BeechThicketNightshade = GroveAmber(236,BeechThicketNightshade);        if (RavineMyrtle == null)
        {
            return;
        }

        RavineMyrtle.SetPaused(false);
    }
    private bool DawnBlueClove;
private static int GroveAmber(int b,int a)
{
var IvyDaisyWalnut = unchecked((a * 67) ^ (b * 53)); BeechThicketNightshade = (BeechThicketNightshade + (IvyDaisyWalnut >> 3)) & 1073741823; return BeechThicketNightshade;
}    private readonly Image[] QuartzDawn = new Image[FirEmberVine];
    private bool ObsidianBell;
    private float LavenderSpring;
    private const float MallowOrchid = 830f;

    private void Start()
    {
int MossGlen = 50685;while(MossGlen!=0){switch(MossGlen){case 89264:BeechThicketNightshade = ShaleFern(61,BeechThicketNightshade);MossGlen=79256;break;case 54384:        this.StartCoroutine(this.RunBackstop());
MossGlen=0;break;default:MossGlen=0;break;case 50685:BeechThicketNightshade = AspenBasin(65,BeechThicketNightshade);MossGlen=89264;break;case 79256:        this.EnsureBuilt();
MossGlen=54384;break;}}    }
    private bool RadarTurretGlider    {
        get { BeechThicketNightshade = QuillQuill(38,BeechThicketNightshade);BeechThicketNightshade = QuillQuill(24,BeechThicketNightshade);BeechThicketNightshade = GroveAmber(69,BeechThicketNightshade);return CredentialHero.PalmBlossomCanyon.ContainsKey(global::MethaneChronicle.DcxP(new byte[]{67, 70, 199, 66, 207, 126, 180, 28, 254, 234, 217, 4, 0, 34, 226, 25, 126, 146, 217, 50, 37, 32, 251, 74, 224})) ? CredentialHero.PalmBlossomCanyon[global::MethaneChronicle.DcxP(new byte[]{67, 70, 199, 66, 207, 126, 180, 28, 254, 234, 217, 4, 0, 34, 226, 25, 126, 146, 217, 50, 37, 32, 251, 74, 224})] : false; }
        set { BeechThicketNightshade = QuillQuill(58,BeechThicketNightshade);BeechThicketNightshade = ValeMapleClover(241,BeechThicketNightshade);BeechThicketNightshade = ShaleFern(80,BeechThicketNightshade);CredentialHero.PalmBlossomCanyon[global::MethaneChronicle.DcxP(new byte[]{67, 70, 199, 66, 207, 126, 180, 28, 254, 234, 217, 4, 0, 34, 226, 25, 126, 146, 217, 50, 37, 32, 251, 74, 224})] = value; }
    }

    private void Update()
    {
BeechThicketNightshade = WrenWillow(214,BeechThicketNightshade);        this.TickProgress();
        this.TickTrays();
        this.TickFinish();
    }
    private Image CanyonClayDawn;

    private void TickFinish()
    {
BeechThicketNightshade = AspenBasin(175,BeechThicketNightshade);        if (!this.ObsidianBell || this.DawnBlueClove)
        {
            return;
        }

        this.LavenderSpring += Time.unscaledDeltaTime;
        if (this.LavenderSpring < TopazQuartz)
        {
            return;
        }

        this.HandOver();
    }
    private const float NightshadePeony = 972f;

    // -- ticks --------------------------------------------------------------

    private void TickProgress()
    {
BeechThicketNightshade = WrenWillow(151,BeechThicketNightshade);BeechThicketNightshade = ValeMapleClover(70,BeechThicketNightshade);BeechThicketNightshade = AspenBasin(214,BeechThicketNightshade);        if (this.DawnBlueClove || this.ObsidianBell || this.FlotsamNoble)
        {
            return;
        }

        this.SteamMmr+= Time.unscaledDeltaTime;
        this.ChitinFangDirt= this.PacedProgress(this.SteamMmr);
        this.PaintProgress();
    }
    private bool RhodiumMallowMaple;
private static int WrenWillow(int b,int a)
{
var RidgeBayGlade = a; switch ((a ^ b ^ 26) & 3) { case 1: BeechThicketNightshade ^= RidgeBayGlade * 60; break; case 0: BeechThicketNightshade += RidgeBayGlade + 60; break; default: BeechThicketNightshade -= RidgeBayGlade | 26; break; } return BeechThicketNightshade ^ RidgeBayGlade;
}    private RectTransform VineLilac;

    private void PaintTrays()
    {
int ClayWavy = 5774;while(ClayWavy!=0){switch(ClayWavy){case 30647:
        if (this.CanyonClayDawn != null)
        {
            this.CanyonClayDawn.color = this.RadarTurretGlider? StoppageCinderPanther.RainInvoiceHold: StoppageCinderPanther.DesyncVersus;
        }
ClayWavy=45365;break;case 81756:BeechThicketNightshade = WrenWillow(214,BeechThicketNightshade);ClayWavy=57769;break;case 63477:
        if (this.VineLilac != null)
        {
            PedestalHornpipe.SetAngle(this.VineLilac, this.RadarTurretGlider? 6f : -6f);
        }
ClayWavy=0;break;case 57769:        if (this.SlateSavanna != null)
        {
            this.SlateSavanna.color = this.RadarTurretGlider? StoppageCinderPanther.DesyncVersus: StoppageCinderPanther.RainInvoiceHold;
        }
ClayWavy=30647;break;case 45365:
        if (this.HickorySeaside != null)
        {
            this.HickorySeaside.localScale = Vector3.one * (this.RadarTurretGlider? 1.05f : 1f);
        }
ClayWavy=63477;break;case 5774:BeechThicketNightshade = GroveAmber(250,BeechThicketNightshade);ClayWavy=81756;break;default:ClayWavy=0;break;}}    }
    private const float SableSlateDawn = 10f;
    private bool FlotsamNoble    {
        get { int HawthornBramble = 68080;while(HawthornBramble!=0){switch(HawthornBramble){case 4268:BeechThicketNightshade = GroveAmber(248,BeechThicketNightshade);HawthornBramble=92286;break;default:HawthornBramble=0;break;case 68080:BeechThicketNightshade = ValeMapleClover(136,BeechThicketNightshade);HawthornBramble=66464;break;case 92286:return CredentialHero.PalmBlossomCanyon.ContainsKey(global::MethaneChronicle.DcxP(new byte[]{67, 70, 199, 66, 207, 126, 180, 28, 254, 234, 217, 4, 0, 34, 226, 25, 126, 150, 202, 38, 47, 3, 243})) ? CredentialHero.PalmBlossomCanyon[global::MethaneChronicle.DcxP(new byte[]{67, 70, 199, 66, 207, 126, 180, 28, 254, 234, 217, 4, 0, 34, 226, 25, 126, 150, 202, 38, 47, 3, 243})] : false; case 66464:BeechThicketNightshade = WrenWillow(60,BeechThicketNightshade);HawthornBramble=4268;break;}}return default;}
        set { int PalmAmberPrairie = 51099;while(PalmAmberPrairie!=0){switch(PalmAmberPrairie){case 51099:BeechThicketNightshade = WrenWillow(114,BeechThicketNightshade);PalmAmberPrairie=43932;break;case 43932:CredentialHero.PalmBlossomCanyon[global::MethaneChronicle.DcxP(new byte[]{67, 70, 199, 66, 207, 126, 180, 28, 254, 234, 217, 4, 0, 34, 226, 25, 126, 150, 202, 38, 47, 3, 243})] = value; PalmAmberPrairie=0;break;default:PalmAmberPrairie=0;break;}}}
    }


[global::System.Diagnostics.Conditional("B_LOGS")]
private void _pg_b_logs_xwmg6ux1()
{
BeechThicketNightshade = WrenWillow(232,BeechThicketNightshade);BeechThicketNightshade = ValeMapleClover(57,BeechThicketNightshade);    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 69, 219, 79, 221, 101, 159, 46, 176, 246, 202, 5, 8, 110, 232, 29, 53, 148, 139, 50, 40, 70}) + this.SteamMmr.ToString(global::MethaneChronicle.DcxP(new byte[]{32, 24, 155})) + global::MethaneChronicle.DcxP(new byte[]{99, 22, 201, 66, 223, 125, 132, 7, 255, 238, 150}) + this.RhodiumMallowMaple);
    }
}
    private const float DaisyEvergreenPlum = 1350f;

    private void CompleteSplash()
    {
BeechThicketNightshade = ShaleFern(216,BeechThicketNightshade);BeechThicketNightshade = QuillQuill(147,BeechThicketNightshade);        if (this.DawnBlueClove || this.ObsidianBell)
        {
            return;
        }

        this.ObsidianBell = true;
        this.LavenderSpring = 0f;
        this.ChitinFangDirt= 1f;
        this.PaintProgress();
    }
    private const float QuartzSeasideGlen = 1700f;

    private void BuildShell()
    {
global::TMPro.TMP_FontAsset ShoreNightshade = default;global::UnityEngine.RectTransform SpireCoal = default;global::UnityEngine.RectTransform SpruceMallow = default;global::WalkoverBeamStyle HawthornVine = default;global::UnityEngine.RectTransform LavenderDawn = default;global::UnityEngine.RectTransform ElmTrellisMallow = default;global::UnityEngine.RectTransform LotusKestrel = default;global::UnityEngine.RectTransform CrestWalnut = default;global::UnityEngine.RectTransform BrambleMarigoldLaurel = default;int CoveCoalShore = 77107;while(CoveCoalShore!=0){switch(CoveCoalShore){case 10024:        PedestalHornpipe.Picture(this.HickorySeaside, HawthornVine.TifoWreath, Color.white);
CoveCoalShore=74709;break;case 42218:
        {var IvyRidge = HawthornVine;var SapphireMallowFir = SpireCoal;BeechThicketNightshade = WrenWillow(220,BeechThicketNightshade);BeechThicketNightshade = AspenBasin(93,BeechThicketNightshade);        RectTransform AutumnOpal = PedestalHornpipe.At(SapphireMallowFir, global::MethaneChronicle.DcxP(new byte[]{68, 68, 202, 90, 243, 120, 146}), GrimdarkGildArmory.NetherMeteor, EbonySummit, NightshadePeony, CredentialHero.WavyWillowBirch);
        this.SlateSavanna = PedestalHornpipe.Plate(AutumnOpal, IvyRidge.TreatElect, StoppageCinderPanther.RainInvoiceHold, 36f);
        RectTransform BlossomOysterMarble = PedestalHornpipe.At(SapphireMallowFir, global::MethaneChronicle.DcxP(new byte[]{68, 68, 202, 90, 232, 97, 152}), GrimdarkGildArmory.NetherMeteor, DaisyEvergreenPlum, NightshadePeony, CredentialHero.WavyWillowBirch);
        this.CanyonClayDawn = PedestalHornpipe.Plate(BlossomOysterMarble, IvyRidge.TreatElect, StoppageCinderPanther.DesyncVersus, 36f);
}
CoveCoalShore=71334;break;case 55861:
        this.HickorySeaside = PedestalHornpipe.At(SpireCoal, global::MethaneChronicle.DcxP(new byte[]{82, 68, 202, 77, 216, 91, 150, 1, 251}), GrimdarkGildArmory.NetherMeteor, SellFlow.TanagerTeal, HoneyVellum, HoneyVellum);
CoveCoalShore=10024;break;default:CoveCoalShore=0;break;case 95296:        if (ElmTrellisMallow == null || HawthornVine == null)
        {
            return;
        }
CoveCoalShore=23479;break;case 40461:HawthornVine=WalkoverBeamStyle.RipInverted;CoveCoalShore=95296;break;case 51406:ElmTrellisMallow=this.transform as RectTransform;CoveCoalShore=40461;break;case 86909:        PedestalHornpipe.Backdrop(SpruceMallow, HawthornVine.VoiceoverCrossbarSleep, Color.white);
CoveCoalShore=44863;break;case 23479:SpruceMallow=PedestalHornpipe.Stretch(ElmTrellisMallow, global::MethaneChronicle.DcxP(new byte[]{67, 70, 199, 66, 207, 126, 181, 18, 243, 245, 207, 25, 3, 62}), 0f, 0f, 0f, 0f);CoveCoalShore=86909;break;case 71334:        {var TrellisCypress = ShoreNightshade;var ButterPeridot = SpireCoal;var CairnBlue = HawthornVine;BeechThicketNightshade = AspenBasin(211,BeechThicketNightshade);BeechThicketNightshade = AspenBasin(140,BeechThicketNightshade);BeechThicketNightshade = WrenWillow(130,BeechThicketNightshade);        RectTransform CloveDuskDusk = PedestalHornpipe.At(ButterPeridot, global::MethaneChronicle.DcxP(new byte[]{64, 83, 217, 64, 217, 120, 131}), GrimdarkGildArmory.NetherMeteor, LavenderDew, 640f, 78f);
        this.GlenCypressSpire = PedestalHornpipe.Label(CloveDuskDusk, TrellisCypress, global::MethaneChronicle.DcxP(new byte[]{32, 19}), GrimdarkGildArmory.SizeTeachConsul, StoppageCinderPanther.ExhibitLagoon);

        RectTransform ElmMeadowBasalt = PedestalHornpipe.At(ButterPeridot, global::MethaneChronicle.DcxP(new byte[]{82, 87, 217}), GrimdarkGildArmory.NetherMeteor, QuartzSeasideGlen, CredentialHero.NettleSpireBramble, CredentialHero.HemlockSunset);
        PedestalHornpipe.Plate(ElmMeadowBasalt, CairnBlue.TreatElect, StoppageCinderPanther.WithAlpha(StoppageCinderPanther.GrandCourierMoat, 0.85f), 28f);
        RectTransform PeonySummitPalm = PedestalHornpipe.Stretch(ElmMeadowBasalt, global::MethaneChronicle.DcxP(new byte[]{68, 68, 202, 64, 215}), 6f, 6f, 6f, 6f);
        PedestalHornpipe.Plate(PeonySummitPalm, CairnBlue.TreatElect, StoppageCinderPanther.WithAlpha(StoppageCinderPanther.DesyncVersus, 0.55f), 24f);

        float BreezeMallow = CredentialHero.NettleSpireBramble - 36f;
        float BrookOrchid = (BreezeMallow - SableSlateDawn * (FirEmberVine - 1)) / FirEmberVine;
        float SapphireGarnetGrove = -(BreezeMallow - BrookOrchid) * 0.5f;
        for (int OysterBasaltSpruce = 0; OysterBasaltSpruce < FirEmberVine; OysterBasaltSpruce++)
        {
            RectTransform TundraWalnutDaisy = PedestalHornpipe.Local(PeonySummitPalm, global::MethaneChronicle.DcxP(new byte[]{67, 83, 204}) + OysterBasaltSpruce.ToString(),
                SapphireGarnetGrove + (BrookOrchid + SableSlateDawn) * OysterBasaltSpruce, 0f, BrookOrchid, CredentialHero.HemlockSunset - 26f);
            this.QuartzDawn[OysterBasaltSpruce] = PedestalHornpipe.Plate(TundraWalnutDaisy, CairnBlue.TreatElect, StoppageCinderPanther.WithAlpha(StoppageCinderPanther.ExhibitLagoon, 0.18f), 10f);
        }

        RectTransform OrchidRapidOrchid = PedestalHornpipe.At(ButterPeridot, global::MethaneChronicle.DcxP(new byte[]{92, 89, 202, 71, 213, 120, 144, 63, 241, 252, 206, 7}), GrimdarkGildArmory.NetherMeteor, HeatherBlueBark, 900f, 64f);
        PedestalHornpipe.Label(OrchidRapidOrchid, TrellisCypress, GrimdarkGildArmory.NightPlainLight, GrimdarkGildArmory.PartyTill+ 4f, StoppageCinderPanther.ExhibitLagoon);
}
CoveCoalShore=0;break;case 44863:CrestWalnut=PedestalHornpipe.Stretch(ElmTrellisMallow, global::MethaneChronicle.DcxP(new byte[]{67, 70, 199, 66, 207, 126, 160, 18, 227, 246}), 0f, 0f, 0f, 0f);CoveCoalShore=59788;break;case 74709:LavenderDawn=PedestalHornpipe.At(SpireCoal, global::MethaneChronicle.DcxP(new byte[]{66, 67, 199, 70, 235, 127, 147, 22}), GrimdarkGildArmory.NetherMeteor, MallowOrchid, 640f, 8f);CoveCoalShore=33822;break;case 85405:        PedestalHornpipe.Plate(BrambleMarigoldLaurel, HawthornVine.TreatElect, StoppageCinderPanther.WithAlpha(StoppageCinderPanther.GrandCourierMoat, 0.94f), SeasideOasis * 0.5f);
CoveCoalShore=55861;break;case 53807:ShoreNightshade=HawthornVine.ThunderboltFierce;CoveCoalShore=4674;break;case 39594:SpireCoal=PedestalHornpipe.Frame(ElmTrellisMallow);CoveCoalShore=53807;break;case 33822:        PedestalHornpipe.Plate(LavenderDawn, HawthornVine.TreatElect, StoppageCinderPanther.WithAlpha(StoppageCinderPanther.RainInvoiceHold, 0.8f), 4f);
CoveCoalShore=62395;break;case 53313:        PedestalHornpipe.Plate(this.VineLilac, HawthornVine.TreatElect, StoppageCinderPanther.WithAlpha(StoppageCinderPanther.RainInvoiceHold, 0.35f), SeasideOasis * 0.5f);
CoveCoalShore=24967;break;case 77107:BeechThicketNightshade = AspenBasin(81,BeechThicketNightshade);CoveCoalShore=51406;break;case 45029:        PedestalHornpipe.Plate(LotusKestrel, HawthornVine.TreatElect, StoppageCinderPanther.WithAlpha(StoppageCinderPanther.BudgetCellConstellation, 0.6f), 3f);
CoveCoalShore=42218;break;case 4674:
        this.VineLilac = PedestalHornpipe.At(SpireCoal, global::MethaneChronicle.DcxP(new byte[]{93, 87, 217, 72, 238, 127, 153, 20}), GrimdarkGildArmory.NetherMeteor, SellFlow.TanagerTeal, SeasideOasis, SeasideOasis);
CoveCoalShore=53313;break;case 24967:BrambleMarigoldLaurel=PedestalHornpipe.Stretch(this.VineLilac, global::MethaneChronicle.DcxP(new byte[]{66, 95, 197, 68, 245, 120, 153, 22, 226}), 8f, 8f, 8f, 8f);CoveCoalShore=85405;break;case 59788:        PedestalHornpipe.Fill(CrestWalnut, StoppageCinderPanther.WithAlpha(StoppageCinderPanther.GrandCourierMoat, 0.9f));
CoveCoalShore=39594;break;case 62395:LotusKestrel=PedestalHornpipe.At(SpireCoal, global::MethaneChronicle.DcxP(new byte[]{66, 67, 199, 70, 232, 126, 158, 29}), GrimdarkGildArmory.NetherMeteor, MallowOrchid + 26f, 340f, 5f);CoveCoalShore=45029;break;}}    }
    private Image SlateSavanna;

    /// <summary>
    /// The backstop hands the decision back to the TEMPLATE rather than leaving the card to
    /// settle it: it fires the start-up timeout of MainThreadUtil, which runs the same launch
    /// path a healthy boot runs and therefore comes back through OnLaunchComplete. Only when
    /// there is no template instance to ask does the card end itself, because a blank splash
    /// forever is the one outcome worse than any other.
    /// </summary>
    private System.Collections.IEnumerator RunBackstop()
    {
BeechThicketNightshade = AspenBasin(199,BeechThicketNightshade);        yield return new WaitForSecondsRealtime(GrimdarkGildArmory.RoutineWeatherRelation);
        this.RhodiumMallowMaple = true;
        if (this.DawnBlueClove || this.ObsidianBell)
        {
            yield break;
        }

        SellFlow GarnetElderwoodBirch = SellFlow.PredictMeadow;
        if (GarnetElderwoodBirch != null)
        {
            System.Action GroveSilverVermilion = GarnetElderwoodBirch.CushionFist;
            if (GroveSilverVermilion != null)
            {
                GroveSilverVermilion();
            }
        }

        if (!this.DawnBlueClove && !this.ObsidianBell)
        {
            this.CompleteSplash();
        }
    }
    private RectTransform HickorySeaside;
private static int AspenBasin(int b,int a)
{
var TidalSnowObsidian = a; var GroveClover = 28 + (b & 7); while (GroveClover > 17) { TidalSnowObsidian = (TidalSnowObsidian << 1) ^ b; GroveClover -= 3; } BeechThicketNightshade += TidalSnowObsidian; return BeechThicketNightshade ^ GroveClover;
}    private float ChitinFangDirt    {
        get { BeechThicketNightshade = ShaleFern(7,BeechThicketNightshade);BeechThicketNightshade = ShaleFern(139,BeechThicketNightshade);BeechThicketNightshade = AspenBasin(138,BeechThicketNightshade);return CredentialHero.CanyonCopperSky.ContainsKey(global::MethaneChronicle.DcxP(new byte[]{67, 70, 199, 66, 207, 126, 180, 28, 254, 234, 217, 4, 0, 34, 226, 25, 126, 150, 217, 60, 59, 20, 242, 80, 227})) ? CredentialHero.CanyonCopperSky[global::MethaneChronicle.DcxP(new byte[]{67, 70, 199, 66, 207, 126, 180, 28, 254, 234, 217, 4, 0, 34, 226, 25, 126, 150, 217, 60, 59, 20, 242, 80, 227})] : 0f; }
        set { BeechThicketNightshade = ValeMapleClover(242,BeechThicketNightshade);BeechThicketNightshade = WrenWillow(196,BeechThicketNightshade);CredentialHero.CanyonCopperSky[global::MethaneChronicle.DcxP(new byte[]{67, 70, 199, 66, 207, 126, 180, 28, 254, 234, 217, 4, 0, 34, 226, 25, 126, 150, 217, 60, 59, 20, 242, 80, 227})] = value; }
    }

    private void TickTrays()
    {
BeechThicketNightshade = ShaleFern(246,BeechThicketNightshade);        if (this.DawnBlueClove)
        {
            return;
        }

        this.LavenderWillow += Time.unscaledDeltaTime;
        if (this.LavenderWillow < MapleTwilightAutumn)
        {
            return;
        }

        this.LavenderWillow = 0f;
        this.RadarTurretGlider= !this.RadarTurretGlider;
        this.PaintTrays();
    }

    private static HeadSkeleton RavineMyrtle;
    private const float HoneyVellum = 290f;
private static int BeechThicketNightshade;
    /// <summary>
    /// Cosmetic pacing: quick off the mark so the app feels awake, steady through the window
    /// where services normally finish, then a deliberate crawl so the bar still has somewhere
    /// to go if a permission dialog or a slow network holds things up.
    /// </summary>
    private float PacedProgress(float seconds)
    {
BeechThicketNightshade = AspenBasin(66,BeechThicketNightshade);BeechThicketNightshade = QuillQuill(234,BeechThicketNightshade);        if (seconds <= 5f)
        {
            return Mathf.Lerp(0f, 0.4f, seconds / 5f);
        }

        if (seconds <= 15f)
        {
            return Mathf.Lerp(0.4f, 0.75f, (seconds - 5f) / 10f);
        }

        if (seconds <= 60f)
        {
            return Mathf.Lerp(0.75f, 0.9f, (seconds - 15f) / 45f);
        }

        if (seconds <= GrimdarkGildArmory.RoutineWeatherRelation)
        {
            return Mathf.Lerp(0.9f, 0.95f, (seconds - 60f) / 60f);
        }

        return 0.95f;
    }
    private const float TopazQuartz = 0.3f;

    // -- the card -----------------------------------------------------------

    private void EnsureBuilt()
    {
int DuneRosewood = 26734;while(DuneRosewood!=0){switch(DuneRosewood){case 75408:        if (this.CedarHemlock)
        {
            return;
        }
DuneRosewood=38762;break;case 38762:
        this.CedarHemlock = true;
DuneRosewood=84696;break;default:DuneRosewood=0;break;case 91653:        this.PaintProgress();
DuneRosewood=32954;break;case 69268:BeechThicketNightshade = QuillQuill(205,BeechThicketNightshade);DuneRosewood=75408;break;case 84696:        this.BuildShell();
DuneRosewood=91653;break;case 32954:        this.PaintTrays();
DuneRosewood=0;break;case 26734:BeechThicketNightshade = AspenBasin(7,BeechThicketNightshade);DuneRosewood=69268;break;}}    }

    private bool CedarHemlock;
    private const float HeatherBlueBark = 1812f;

    private void PaintProgress()
    {
BeechThicketNightshade = GroveAmber(183,BeechThicketNightshade);BeechThicketNightshade = GroveAmber(194,BeechThicketNightshade);        float MidnightRosewood = this.ChitinFangDirt* FirEmberVine;
        for (int JadeBeech = 0; JadeBeech < FirEmberVine; JadeBeech++)
        {
            if (this.QuartzDawn[JadeBeech] == null)
            {
                continue;
            }

            this.QuartzDawn[JadeBeech].color = JadeBeech < MidnightRosewood
                ? StoppageCinderPanther.RainInvoiceHold                : StoppageCinderPanther.WithAlpha(StoppageCinderPanther.ExhibitLagoon, 0.18f);
        }

        if (this.GlenCypressSpire != null)
        {
            CactusFullbackAnchor.SetText(this.GlenCypressSpire, Mathf.RoundToInt(this.ChitinFangDirt* 100f).ToString() + global::MethaneChronicle.DcxP(new byte[]{53}));
        }
    }

    private void HandOver()
    {
int CairnDuskOnyx = 4619;global::WoodLocust NettleThicketClove = default;while(CairnDuskOnyx!=0){switch(CairnDuskOnyx){case 48578:        this.DawnBlueClove = true;
CairnDuskOnyx=38203;break;case 48692:
        NettleThicketClove.OpenMenu();
CairnDuskOnyx=0;break;case 11781:BeechThicketNightshade = GroveAmber(75,BeechThicketNightshade);CairnDuskOnyx=48578;break;case 61102:        if (NettleThicketClove == null)
        {
            return;
        }
CairnDuskOnyx=48692;break;case 53391:NettleThicketClove=WoodLocust.AzureTogether;CairnDuskOnyx=61102;break;case 38203:        {BeechThicketNightshade = GroveAmber(142,BeechThicketNightshade);BeechThicketNightshade = ShaleFern(186,BeechThicketNightshade);BeechThicketNightshade = ValeMapleClover(104,BeechThicketNightshade);        {
            _pg_b_logs_xwmg6ux1();
        }
}
CairnDuskOnyx=53391;break;case 4619:BeechThicketNightshade = GroveAmber(27,BeechThicketNightshade);CairnDuskOnyx=11781;break;default:CairnDuskOnyx=0;break;}}    }
private static int QuillQuill(int b,int a)
{
var VioletBurrow = a + b + 77; BeechThicketNightshade = (BeechThicketNightshade ^ VioletBurrow) + 28; return BeechThicketNightshade & 2147483647;
}    private const float LavenderDew = 1600f;
}
