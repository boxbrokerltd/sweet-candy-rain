using UnityEngine.UI;
using UnityEngine;
using TMPro;

/// <summary>
/// The hub: the screen the app settles on, and the one route into everything else.
///
/// It is rebuilt from scratch the first time it is shown and refreshed every time after,
/// because the facts it reads - stars in hand, how far the garden has opened, which recipe
/// is next, whether today's patch is still unplayed - all change while the player is
/// somewhere else. A screen that still shows last session's numbers is worse than one that
/// takes a frame longer to appear.
///
/// The primary key says PLAY and opens the furthest patch directly; the six tiles say what
/// they open in the words a player would use, so every other screen in the app is one tap
/// from here. Nothing auto-opens over that key.
/// </summary>
public sealed class ScreamerCinder : MonoBehaviour
{
    private TextMeshProUGUI IrisBrambleClay;

    private void BuildHub()
    {
global::UnityEngine.RectTransform HavenSpring = default;global::UnityEngine.RectTransform AzureOlive = default;int JuniperMyrtleEmerald = 11428;global::WalkoverBeamStyle SpruceVellum = default;global::UnityEngine.RectTransform MintMarigoldCrimson = default;global::UnityEngine.RectTransform UmberJasmineBramble = default;global::UnityEngine.RectTransform HavenZinnia = default;global::TMPro.TMP_FontAsset MintSpireCypress = default;global::UnityEngine.RectTransform ThymeJayUmber = default;global::UnityEngine.RectTransform SilverCoalOlive = default;while(JuniperMyrtleEmerald!=0){switch(JuniperMyrtleEmerald){case 7306:HavenSpring=PedestalHornpipe.At(ThymeJayUmber, global::MethaneChronicle.DcxP(new byte[]{64, 87, 223, 64, 212, 90, 158, 29, 245}), GrimdarkGildArmory.NetherMeteor,
            GrimdarkGildArmory.UnlessOtherwiseCost, 940f, 48f);JuniperMyrtleEmerald=22289;break;default:JuniperMyrtleEmerald=0;break;case 46869:        if (MintMarigoldCrimson == null || SpruceVellum == null)
        {
            return;
        }
JuniperMyrtleEmerald=55528;break;case 25562:        LearnEqual.Footer(ThymeJayUmber, GrimdarkGildArmory.WordLook, GrimdarkGildArmory.CutbackSentrypost);
JuniperMyrtleEmerald=0;break;case 22289:        this.MarbleKestrelElderwood = PedestalHornpipe.Label(HavenSpring, MintSpireCypress, "", GrimdarkGildArmory.FrustumScarfHalftime+ 4f, StoppageCinderPanther.DropWords(0));
JuniperMyrtleEmerald=13535;break;case 44330:        PedestalHornpipe.Fill(AzureOlive, StoppageCinderPanther.WithAlpha(StoppageCinderPanther.ExhibitLagoon, 0.58f));
JuniperMyrtleEmerald=98618;break;case 62001:MintMarigoldCrimson=this.transform as RectTransform;JuniperMyrtleEmerald=97019;break;case 10067:
        this.TopazPine = PedestalHornpipe.At(ThymeJayUmber, global::MethaneChronicle.DcxP(new byte[]{85, 91, 201, 79, 217, 123}), GrimdarkGildArmory.NetherMeteor, GrimdarkGildArmory.ReadHurricane,
            GrimdarkGildArmory.WhiteStupid, GrimdarkGildArmory.WhiteStupid);
JuniperMyrtleEmerald=63959;break;case 97019:SpruceVellum=WalkoverBeamStyle.RipInverted;JuniperMyrtleEmerald=46869;break;case 13535:HavenZinnia=PedestalHornpipe.At(ThymeJayUmber, global::MethaneChronicle.DcxP(new byte[]{64, 90, 202, 90, 247, 115, 142}), GrimdarkGildArmory.NetherMeteor, GrimdarkGildArmory.GenuineArmlet,
            GrimdarkGildArmory.UniversalThus, GrimdarkGildArmory.RumbleEmberheartCustom);JuniperMyrtleEmerald=58313;break;case 55528:UmberJasmineBramble=PedestalHornpipe.Stretch(MintMarigoldCrimson, global::MethaneChronicle.DcxP(new byte[]{88, 67, 201, 97, 221, 117, 156, 23, 226, 241, 219}), 0f, 0f, 0f, 0f);JuniperMyrtleEmerald=7152;break;case 66625:        this.BuildProgress(MintSpireCypress,ThymeJayUmber);
JuniperMyrtleEmerald=25562;break;case 10587:MintSpireCypress=SpruceVellum.ThunderboltFierce;JuniperMyrtleEmerald=67742;break;case 11428:_gzgczd7l9t();JuniperMyrtleEmerald=62001;break;case 98618:        PedestalHornpipe.TopWash(AzureOlive, Color.white, 420f, 0.6f);
JuniperMyrtleEmerald=29838;break;case 96402:SilverCoalOlive=PedestalHornpipe.At(ThymeJayUmber, global::MethaneChronicle.DcxP(new byte[]{95, 84, 193, 70, 223, 98, 158, 5, 245}), GrimdarkGildArmory.NetherMeteor,
            GrimdarkGildArmory.AxisBrowAxis, 940f, 52f);JuniperMyrtleEmerald=74823;break;case 91946:
        this.BuildDailyCard(MintSpireCypress,ThymeJayUmber);
JuniperMyrtleEmerald=16472;break;case 29838:ThymeJayUmber=PedestalHornpipe.Frame(MintMarigoldCrimson);JuniperMyrtleEmerald=10587;break;case 7152:        PedestalHornpipe.Backdrop(UmberJasmineBramble, SpruceVellum.PumpkinObjective, Color.white);
JuniperMyrtleEmerald=52622;break;case 74823:        PedestalHornpipe.Label(SilverCoalOlive, MintSpireCypress, GrimdarkGildArmory.LadyReplyBlackguard, GrimdarkGildArmory.FrustumScarfHalftime+ 2f, StoppageCinderPanther.OrchestraChase);
JuniperMyrtleEmerald=7306;break;case 52622:AzureOlive=PedestalHornpipe.Stretch(MintMarigoldCrimson, global::MethaneChronicle.DcxP(new byte[]{88, 67, 201, 116, 221, 101, 159}), 0f, 0f, 0f, 0f);JuniperMyrtleEmerald=44330;break;case 16472:        this.BuildTiles(ThymeJayUmber);
JuniperMyrtleEmerald=66625;break;case 58313:        this.ZinniaGlade = LearnEqual.Blossom(HavenZinnia, GrimdarkGildArmory.WinchDeal, GrimdarkGildArmory.BrineLoadEmotebind, 0, () => this.HandlePlay());
JuniperMyrtleEmerald=91946;break;case 67742:
        this.BuildStats(ThymeJayUmber);
JuniperMyrtleEmerald=10067;break;case 63959:        PedestalHornpipe.Picture(this.TopazPine, SpruceVellum.TifoWreath, Color.white);
JuniperMyrtleEmerald=96402;break;}}    }

    /// <summary>A slow swell on the mark, and nothing else. Everything on this screen is
    /// still between taps on purpose: a decoration that never stops makes the review capture
    /// burn its whole settle budget waiting for a screen that will never hold still.</summary>
    private void TickBreathe()
    {
ElmAspenRhodium = CliffThornOpal(21,ElmAspenRhodium);        if (this.TopazPine == null)
        {
            return;
        }

        this.VermilionNightshadeIvy += Time.unscaledDeltaTime;
        float CherryWillowCopper = Mathf.Sin(this.VermilionNightshadeIvy / BreezeWavyTrellis * 6.2831853f) * 0.5f + 0.5f;
        this.TopazPine.localScale = Vector3.one * Mathf.Lerp(0.985f, 1.015f, CherryWillowCopper);
    }

    private void OnEnable()
    {
int VellumMagnolia = 28981;while(VellumMagnolia!=0){switch(VellumMagnolia){case 28981:ElmAspenRhodium = RowanHollow(130,ElmAspenRhodium);VellumMagnolia=39777;break;case 28367:        {ElmAspenRhodium = CliffThornOpal(5,ElmAspenRhodium);ElmAspenRhodium = ShaleFern(181,ElmAspenRhodium);ElmAspenRhodium = RowanHollow(94,ElmAspenRhodium);        int TanagerTopaz = LongswordMordantSpine.FamilySecondAnchor;
        CactusFullbackAnchor.SetText(this.IrisBrambleClay, LongswordMordantSpine.StarsLeft().ToString());
        CactusFullbackAnchor.SetText(this.SilverHickory, TanagerTopaz.ToString());
        CactusFullbackAnchor.SetText(this.CoalRidgeEvergreen, GrimdarkGildArmory.OutOf(LongswordMordantSpine.DecorPlaced(), GrimdarkGildArmory.PhysicsPaddock));
        CactusFullbackAnchor.SetText(this.MarbleKestrelElderwood,
            GrimdarkGildArmory.PatchLabel(TanagerTopaz) + global::MethaneChronicle.DcxP(new byte[]{48, 27, 139}) + GrimdarkGildArmory.LocationOfLabel(TanagerTopaz));
        this.RefreshDaily();
        this.RefreshProgress();
}
VellumMagnolia=24514;break;case 39777:ElmAspenRhodium = ReedRiver(26,ElmAspenRhodium);VellumMagnolia=84198;break;default:VellumMagnolia=0;break;case 84198:        this.EnsureBuilt();
VellumMagnolia=28367;break;case 24514:        this.PlayIntro();
VellumMagnolia=0;break;}}    }

    private void BuildProgress(TMP_FontAsset font,RectTransform frame)
    {
_hhtclbl2pc();        RectTransform MintRapid = PedestalHornpipe.At(frame, global::MethaneChronicle.DcxP(new byte[]{64, 68, 196, 68, 206, 115, 132, 0, 211, 255, 217, 15}), GrimdarkGildArmory.NetherMeteor,
            GrimdarkGildArmory.EitherBone, GrimdarkGildArmory.ChiselVultureMite, GrimdarkGildArmory.MeasureSocial);
        RectTransform IrisSalt = CredentialHero._lkm_Card(MintRapid, StoppageCinderPanther.RaceTakaNecklace);

        RectTransform AshSnow = PedestalHornpipe.Local(IrisSalt, global::MethaneChronicle.DcxP(new byte[]{64, 68, 196, 68, 206, 115, 132, 0, 220, 255, 201, 14, 0}), 0f, -28f, 900f, 46f);
        this.SavannaGlen = PedestalHornpipe.Label(AshSnow, font, "", GrimdarkGildArmory.PartyTill+ 2f, StoppageCinderPanther.OccasionWingerLicense);

        RectTransform FoxgloveOpalLaurel = PedestalHornpipe.Local(IrisSalt, global::MethaneChronicle.DcxP(new byte[]{64, 68, 196, 68, 206, 115, 132, 0, 210, 255, 217}), 0f, 32f, 880f, 36f);
        this.TundraWalnut = LearnEqual.Bar(FoxgloveOpalLaurel, StoppageCinderPanther.RainInvoiceHold);
    }
    private TextMeshProUGUI SavannaGlen;

    private void HandleHowTo()
    {
ElmAspenRhodium = ReedRiver(237,ElmAspenRhodium);        WoodLocust WavyVermilion = WoodLocust.AzureTogether;
        if (WavyVermilion != null)
        {
            WavyVermilion.OpenHowTo();
        }
    }

    private void HandleSettings()
    {
global::WoodLocust ValleyTundra = default;int SkyMagnoliaPlum = 96635;while(SkyMagnoliaPlum!=0){switch(SkyMagnoliaPlum){case 61927:        if (ValleyTundra != null)
        {
            ValleyTundra.OpenSettings();
        }
SkyMagnoliaPlum=0;break;case 96635:ElmAspenRhodium = ShaleFern(13,ElmAspenRhodium);SkyMagnoliaPlum=71568;break;case 37864:ValleyTundra=WoodLocust.AzureTogether;SkyMagnoliaPlum=61927;break;case 36448:ElmAspenRhodium = CliffThornOpal(200,ElmAspenRhodium);SkyMagnoliaPlum=37864;break;case 71568:ElmAspenRhodium = CliffThornOpal(9,ElmAspenRhodium);SkyMagnoliaPlum=36448;break;default:SkyMagnoliaPlum=0;break;}}    }

    private void BuildStats(RectTransform frame)
    {
ElmAspenRhodium = RowanHollow(4,ElmAspenRhodium);ElmAspenRhodium = ShaleFern(87,ElmAspenRhodium);ElmAspenRhodium = ShaleFern(107,ElmAspenRhodium);        RectTransform ShaleFir = PedestalHornpipe.At(frame, global::MethaneChronicle.DcxP(new byte[]{67, 66, 202, 87, 239, 98, 150, 1, 227}), 190f, GrimdarkGildArmory.BracerFeintFlora,
            GrimdarkGildArmory.GutPotato, GrimdarkGildArmory.DoctorQuite);
        this.IrisBrambleClay = LearnEqual.StatCard(ShaleFir, GrimdarkGildArmory.VoidwalkerIron, global::MethaneChronicle.DcxP(new byte[]{32}), StoppageCinderPanther.DropWords(1));

        RectTransform AshFrostAspen = PedestalHornpipe.At(frame, global::MethaneChronicle.DcxP(new byte[]{67, 66, 202, 87, 236, 119, 131, 16, 248}), GrimdarkGildArmory.NetherMeteor, GrimdarkGildArmory.BracerFeintFlora,
            GrimdarkGildArmory.GutPotato, GrimdarkGildArmory.DoctorQuite);
        this.SilverHickory = LearnEqual.StatCard(AshFrostAspen, GrimdarkGildArmory.TremendousSqueeze, global::MethaneChronicle.DcxP(new byte[]{33}), StoppageCinderPanther.DropWords(0));

        RectTransform SummitTundraDaisy = PedestalHornpipe.At(frame, global::MethaneChronicle.DcxP(new byte[]{67, 66, 202, 87, 248, 115, 148, 28, 226}), 890f, GrimdarkGildArmory.BracerFeintFlora,
            GrimdarkGildArmory.GutPotato, GrimdarkGildArmory.DoctorQuite);
        this.CoalRidgeEvergreen = LearnEqual.StatCard(SummitTundraDaisy, GrimdarkGildArmory.AnglerSeriesExpedition, global::MethaneChronicle.DcxP(new byte[]{32}), StoppageCinderPanther.DropWords(2));
    }

    private void HandleMap()
    {
ElmAspenRhodium = CliffThornOpal(103,ElmAspenRhodium);ElmAspenRhodium = ReedRiver(48,ElmAspenRhodium);ElmAspenRhodium = CliffThornOpal(29,ElmAspenRhodium);        WoodLocust SkyOnyx = WoodLocust.AzureTogether;
        if (SkyOnyx != null)
        {
            SkyOnyx.OpenMap();
        }
    }
    private RectTransform TopazPine;
    private Image TundraWalnut;

    private void HandleRecipes()
    {
global::WoodLocust BasaltMarble = default;int NightshadeBlueSalt = 38841;while(NightshadeBlueSalt!=0){switch(NightshadeBlueSalt){case 24533:        if (BasaltMarble != null)
        {
            BasaltMarble.OpenRecipes();
        }
NightshadeBlueSalt=0;break;case 38841:ElmAspenRhodium = ShaleFern(27,ElmAspenRhodium);NightshadeBlueSalt=93243;break;default:NightshadeBlueSalt=0;break;case 93243:BasaltMarble=WoodLocust.AzureTogether;NightshadeBlueSalt=24533;break;}}    }

    private void HandleCollection()
    {
int EbonySavannaOak = 39763;global::WoodLocust PlumBoulderBark = default;while(EbonySavannaOak!=0){switch(EbonySavannaOak){case 76461:ElmAspenRhodium = CliffThornOpal(102,ElmAspenRhodium);EbonySavannaOak=3981;break;default:EbonySavannaOak=0;break;case 45553:        if (PlumBoulderBark != null)
        {
            PlumBoulderBark.OpenCollection();
        }
EbonySavannaOak=0;break;case 39763:ElmAspenRhodium = ReedRiver(157,ElmAspenRhodium);EbonySavannaOak=76461;break;case 3981:PlumBoulderBark=WoodLocust.AzureTogether;EbonySavannaOak=45553;break;}}    }
private static int ReedRiver(int b,int a)
{
var ThymeOnyxCherry = (a & 34) ^ (b | 51); var MintBramble = ThymeOnyxCherry ^ (ElmAspenRhodium >> 1); ElmAspenRhodium = MintBramble + ThymeOnyxCherry; return ElmAspenRhodium;
}
    private void RefreshDaily()
    {
ElmAspenRhodium = CliffThornOpal(169,ElmAspenRhodium);ElmAspenRhodium = RowanHollow(187,ElmAspenRhodium);        int ShaleSaltBark = FulltimePoppy.DailyKind(LongswordMordantSpine.DayIndex());
        CactusFullbackAnchor.SetText(this.ShoreCanyon,
            GrimdarkGildArmory.HotbarUrbanRegister+ global::MethaneChronicle.DcxP(new byte[]{48, 27, 139}) + GrimdarkGildArmory.AgentReward[ShaleSaltBark] + global::MethaneChronicle.DcxP(new byte[]{48}) + GrimdarkGildArmory.FactoryPrestigeFord);
        CactusFullbackAnchor.SetColour(this.ShoreCanyon, StoppageCinderPanther.DropWords(ShaleSaltBark));
        if (LongswordMordantSpine.DailyPlayed())
        {
            CactusFullbackAnchor.SetText(this.PeridotSorrel,
                GrimdarkGildArmory.RecipeDiscover+ global::MethaneChronicle.DcxP(new byte[]{48, 116, 238, 112, 232, 54}) + LongswordMordantSpine.DailyBest().ToString());
            return;
        }

        CactusFullbackAnchor.SetText(this.PeridotSorrel, GrimdarkGildArmory.RecipeDiscover+ global::MethaneChronicle.DcxP(new byte[]{48, 127, 248, 3, 239, 66, 190, 63, 220, 190, 228, 59, 41, 0, 167, 63, 31, 162, 234, 10}));
    }
private static int CliffThornOpal(int b,int a)
{
var TanagerOyster = b + 9; var ThymeGlen = a; ThymeGlen ^= TanagerOyster >> 1; TanagerOyster += ThymeGlen & 14; ElmAspenRhodium = ThymeGlen + TanagerOyster; return ElmAspenRhodium;
}
    /// <summary>The line that tells the player what today's ingredient is and whether the
    /// timed patch is still waiting. The whole card is the tap target, so no plate has to be
    /// laid over the text it would then cover.</summary>
    private void BuildDailyCard(TMP_FontAsset font,RectTransform frame)
    {
ElmAspenRhodium = ReedRiver(245,ElmAspenRhodium);ElmAspenRhodium = RowanHollow(214,ElmAspenRhodium);        RectTransform GraniteMaple = PedestalHornpipe.At(frame, global::MethaneChronicle.DcxP(new byte[]{84, 87, 194, 79, 197, 85, 150, 1, 244}), GrimdarkGildArmory.NetherMeteor, GrimdarkGildArmory.NeedlePerchNext,
            GrimdarkGildArmory.ChiselVultureMite, GrimdarkGildArmory.ThreatSilkMelee);
        RectTransform IvoryEmber = CredentialHero._lkm_Card(GraniteMaple, StoppageCinderPanther.TillLack);

        RectTransform QuartzIrisHickory = PedestalHornpipe.Local(IvoryEmber, global::MethaneChronicle.DcxP(new byte[]{84, 87, 194, 79, 197, 88, 150, 30, 245}), 0f, -22f, 900f, 46f);
        this.ShoreCanyon = PedestalHornpipe.Label(QuartzIrisHickory, font, "", GrimdarkGildArmory.PartyTill+ 4f, StoppageCinderPanther.OccasionWingerLicense);

        RectTransform FirTeal = PedestalHornpipe.Local(IvoryEmber, global::MethaneChronicle.DcxP(new byte[]{84, 87, 194, 79, 197, 69, 131, 18, 228, 251}), 0f, 28f, 900f, 44f);
        this.PeridotSorrel = PedestalHornpipe.Label(FirTeal, font, "", GrimdarkGildArmory.PartyTill, StoppageCinderPanther.OrchestraChase);

        LearnEqual.HitArea(GraniteMaple, 0, () => this.HandleDaily());
    }
    private const float BreezeWavyTrellis = 4f;

    private void EnsureBuilt()
    {
int VioletLindenCoal = 61238;while(VioletLindenCoal!=0){switch(VioletLindenCoal){case 31964:        if (this.ReplaceClutchNote)
        {
            return;
        }
VioletLindenCoal=49691;break;case 29710:ElmAspenRhodium = ReedRiver(138,ElmAspenRhodium);VioletLindenCoal=20239;break;case 49691:
        this.ReplaceClutchNote= true;
VioletLindenCoal=29129;break;case 61238:ElmAspenRhodium = ShaleFern(58,ElmAspenRhodium);VioletLindenCoal=29710;break;default:VioletLindenCoal=0;break;case 29129:        this.BuildHub();
VioletLindenCoal=0;break;case 20239:ElmAspenRhodium = CliffThornOpal(106,ElmAspenRhodium);VioletLindenCoal=31964;break;}}    }
    private ProtectThrough ZinniaGlade;
    private TextMeshProUGUI CoalRidgeEvergreen;

    private void Tile(                      string caption,string name,float centreY,System.Action handler,RectTransform frame,Color pip,float centreX)
    {
ElmAspenRhodium = ShaleFern(181,ElmAspenRhodium);        RectTransform FoxgloveDawn = PedestalHornpipe.At(frame, name, centreX, centreY,
            GrimdarkGildArmory.OverheatWant, GrimdarkGildArmory.LoadCadenceSummer);
        LearnEqual.Tile(FoxgloveDawn, caption, pip, 0, handler);
    }
    private TextMeshProUGUI MarbleKestrelElderwood;
private void _gzgczd7l9t()
{
    ElmAspenRhodium = ShaleFern(182,ElmAspenRhodium);
    ElmAspenRhodium = RowanHollow(128,ElmAspenRhodium);
    ElmAspenRhodium = RowanHollow(95,ElmAspenRhodium);
}private static int RowanHollow(int b,int a)
{
var AshOpal = a - b; if (AshOpal < 0) AshOpal = -AshOpal; AshOpal += 12; ElmAspenRhodium = (ElmAspenRhodium * 3 + AshOpal) ^ 29; return ElmAspenRhodium & 268435455;
}
    private void Update()
    {
ElmAspenRhodium = ShaleFern(154,ElmAspenRhodium);ElmAspenRhodium = ShaleFern(6,ElmAspenRhodium);ElmAspenRhodium = ShaleFern(44,ElmAspenRhodium);        this.TickBreathe();
    }
    private TextMeshProUGUI ShoreCanyon;
    private float VermilionNightshadeIvy;
    private bool ReplaceClutchNote    {
        get { int CardinalGarnetWalnut = 40943;while(CardinalGarnetWalnut!=0){switch(CardinalGarnetWalnut){case 40943:ElmAspenRhodium = RowanHollow(72,ElmAspenRhodium);CardinalGarnetWalnut=24833;break;default:CardinalGarnetWalnut=0;break;case 24833:return CredentialHero.PalmBlossomCanyon.ContainsKey(global::MethaneChronicle.DcxP(new byte[]{83, 82, 210, 110, 217, 120, 130, 37, 249, 251, 220, 69, 14, 59, 238, 7, 36})) ? CredentialHero.PalmBlossomCanyon[global::MethaneChronicle.DcxP(new byte[]{83, 82, 210, 110, 217, 120, 130, 37, 249, 251, 220, 69, 14, 59, 238, 7, 36})] : false; }}return default;}
        set { int DuskOliveNightshade = 55814;while(DuskOliveNightshade!=0){switch(DuskOliveNightshade){default:DuskOliveNightshade=0;break;case 60422:CredentialHero.PalmBlossomCanyon[global::MethaneChronicle.DcxP(new byte[]{83, 82, 210, 110, 217, 120, 130, 37, 249, 251, 220, 69, 14, 59, 238, 7, 36})] = value; DuskOliveNightshade=0;break;case 55814:ElmAspenRhodium = ReedRiver(165,ElmAspenRhodium);DuskOliveNightshade=60422;break;}}}
    }

    private void BuildTiles(RectTransform frame)
    {
ElmAspenRhodium = ReedRiver(221,ElmAspenRhodium);ElmAspenRhodium = RowanHollow(183,ElmAspenRhodium);ElmAspenRhodium = RowanHollow(64,ElmAspenRhodium);        this.Tile(            GrimdarkGildArmory.ApricotHonorRay,global::MethaneChronicle.DcxP(new byte[]{68, 95, 199, 70, 240, 115, 129, 22, 252, 237}),GrimdarkGildArmory.OverlayKickoff,() => this.HandleMap(),frame,StoppageCinderPanther.Drop(0),GrimdarkGildArmory.SenseFetterInlet);
        this.Tile(            GrimdarkGildArmory.RecipeDiscover,global::MethaneChronicle.DcxP(new byte[]{68, 95, 199, 70, 255, 126, 150, 31, 252, 251, 197, 12, 9}),GrimdarkGildArmory.OverlayKickoff,() => this.HandleDaily(),frame,StoppageCinderPanther.Drop(1),GrimdarkGildArmory.HollyProfile);
        this.Tile(            GrimdarkGildArmory.AdditiveLilac,global::MethaneChronicle.DcxP(new byte[]{68, 95, 199, 70, 238, 115, 148, 26, 224, 251, 216}),GrimdarkGildArmory.CandyTapMagpie,() => this.HandleRecipes(),frame,StoppageCinderPanther.Drop(2),GrimdarkGildArmory.SenseFetterInlet);
        this.Tile(            GrimdarkGildArmory.MassPlaneArena,global::MethaneChronicle.DcxP(new byte[]{68, 95, 199, 70, 255, 121, 155, 31, 245, 253, 223, 2, 3, 32}),GrimdarkGildArmory.CandyTapMagpie,() => this.HandleCollection(),frame,StoppageCinderPanther.Drop(3),GrimdarkGildArmory.HollyProfile);
        this.Tile(            GrimdarkGildArmory.FormationIntermission,global::MethaneChronicle.DcxP(new byte[]{68, 95, 199, 70, 238, 115, 128, 18, 226, 250, 216}),GrimdarkGildArmory.QuicksilverKiss,() => this.HandleRewards(),frame,StoppageCinderPanther.Drop(4),GrimdarkGildArmory.SenseFetterInlet);
        this.Tile(            GrimdarkGildArmory.PioneerSoon,global::MethaneChronicle.DcxP(new byte[]{68, 95, 199, 70, 244, 121, 128, 39, 255}),GrimdarkGildArmory.QuicksilverKiss,() => this.HandleHowTo(),frame,StoppageCinderPanther.BudgetCellConstellation,GrimdarkGildArmory.HollyProfile);

        RectTransform EmberSilver = PedestalHornpipe.At(frame, global::MethaneChronicle.DcxP(new byte[]{68, 95, 199, 70, 239, 115, 131, 7, 249, 240, 204, 24}), GrimdarkGildArmory.NetherMeteor,
            GrimdarkGildArmory.DesignGalaxy, GrimdarkGildArmory.OverheatWant, 150f);
        LearnEqual.Tile(EmberSilver, GrimdarkGildArmory.PlowReserve, StoppageCinderPanther.BallistaExpertUse, 0, () => this.HandleSettings());
    }

    private void HandleRewards()
    {
ElmAspenRhodium = ReedRiver(247,ElmAspenRhodium);        WoodLocust ElderwoodBark = WoodLocust.AzureTogether;
        if (ElderwoodBark != null)
        {
            ElderwoodBark.OpenRewards();
        }
    }

    private void HandleDaily()
    {
ElmAspenRhodium = RowanHollow(125,ElmAspenRhodium);        WoodLocust IrisLagoonFrost = WoodLocust.AzureTogether;
        if (IrisLagoonFrost != null)
        {
            IrisLagoonFrost.OpenDaily();
        }
    }
private void _hhtclbl2pc()
{
int HeatherDeltaLotus = 98254;while(HeatherDeltaLotus!=0){switch(HeatherDeltaLotus){case 3830:    ElmAspenRhodium = ShaleFern(217,ElmAspenRhodium);
HeatherDeltaLotus=37017;break;case 37017:    ElmAspenRhodium = CliffThornOpal(59,ElmAspenRhodium);
HeatherDeltaLotus=0;break;default:HeatherDeltaLotus=0;break;case 98254:    ElmAspenRhodium = ReedRiver(135,ElmAspenRhodium);
HeatherDeltaLotus=3830;break;}}}    private TextMeshProUGUI PeridotSorrel;

    // -- handlers -----------------------------------------------------------

    private void HandlePlay()
    {
int CairnJadeElm = 21169;global::WoodLocust CypressEvergreen = default;while(CairnJadeElm!=0){switch(CairnJadeElm){case 18915:
        CypressEvergreen.OpenStage(CypressEvergreen.CurrentStage());
CairnJadeElm=0;break;case 87741:CypressEvergreen=WoodLocust.AzureTogether;CairnJadeElm=55193;break;case 21169:ElmAspenRhodium = CliffThornOpal(7,ElmAspenRhodium);CairnJadeElm=87741;break;case 55193:        if (CypressEvergreen == null)
        {
            return;
        }
CairnJadeElm=18915;break;default:CairnJadeElm=0;break;}}    }
    private TextMeshProUGUI SilverHickory;

    private void RefreshProgress()
    {
ElmAspenRhodium = ReedRiver(64,ElmAspenRhodium);ElmAspenRhodium = ReedRiver(174,ElmAspenRhodium);        int BirchBayObsidian = LongswordMordantSpine.TotalStars();
        int SlateBirch = GrimdarkGildArmory.ConsiderLighthouseClaw* 3;
        CactusFullbackAnchor.SetText(this.SavannaGlen,
            global::MethaneChronicle.DcxP(new byte[]{87, 119, 249, 103, 249, 88, 215, 35, 194, 209, 236, 57, 41, 29, 212, 75}) + GrimdarkGildArmory.OutOf(BirchBayObsidian, SlateBirch)
            + global::MethaneChronicle.DcxP(new byte[]{48, 22, 139, 113, 249, 85, 190, 35, 213, 205, 139}) + GrimdarkGildArmory.OutOf(LongswordMordantSpine.RecipesKnown(), GrimdarkGildArmory.ConsiderLighthouseClaw));
        LearnEqual.SetBar(this.TundraWalnut, SlateBirch <= 0 ? 0f : BirchBayObsidian / (float)SlateBirch);
    }
private static int ElmAspenRhodium;
    private void PlayIntro()
    {
int HickoryAmberVine = 10962;while(HickoryAmberVine!=0){switch(HickoryAmberVine){default:HickoryAmberVine=0;break;case 10962:ElmAspenRhodium = CliffThornOpal(240,ElmAspenRhodium);HickoryAmberVine=67291;break;case 67291:        this.StartCoroutine(PedestalHornpipe.FadeIn(PedestalHornpipe.Group(this.gameObject), LongswordMordantSpine.Motion(GrimdarkGildArmory.ExciteBulkThunderclap)));
HickoryAmberVine=0;break;}}    }
private static int ShaleFern(int b,int a)
{
var IvyCrimsonSunset = unchecked(a * 31 + b); ElmAspenRhodium = (ElmAspenRhodium + IvyCrimsonSunset) % 104729; return ElmAspenRhodium ^ 60;
}}
