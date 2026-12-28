using TMPro;
using UnityEngine;

/// <summary>
/// The garden shop: stars in hand at the top, then the six decorative pieces they buy.
///
/// Buying one is confirmed where a screenshot can see it - the piece blooms, its card
/// re-reads PLACED, the ledger drops and a card says so. A purchase that only changed a
/// number somewhere would read as a key that did nothing.
/// </summary>
public sealed class SecondInnocent : MonoBehaviour
{
    private const float CoralSpruce = 240f;
private static int SavannaCedarPlum;
    private void EnsureBuilt()
    {
SavannaCedarPlum = PineReed(229,SavannaCedarPlum);        if (this.CedarHemlock)
        {
            return;
        }

        this.CedarHemlock = true;
        this.BuildShop();
    }

    private void OnEnable()
    {
int IvoryOrchardCobalt = 37312;while(IvoryOrchardCobalt!=0){switch(IvoryOrchardCobalt){case 20724:        this.PlayIntro();
IvoryOrchardCobalt=0;break;default:IvoryOrchardCobalt=0;break;case 37312:SavannaCedarPlum = PineReed(103,SavannaCedarPlum);IvoryOrchardCobalt=71239;break;case 13968:        this.EnsureBuilt();
IvoryOrchardCobalt=77574;break;case 77574:        this.Refresh();
IvoryOrchardCobalt=20724;break;case 71239:SavannaCedarPlum = SableGale(181,SavannaCedarPlum);IvoryOrchardCobalt=13968;break;}}    }
private void _b8o9wonedn()
{
    SavannaCedarPlum = FlintMica(122,SavannaCedarPlum);
    SavannaCedarPlum = PineReed(117,SavannaCedarPlum);
    SavannaCedarPlum = PineReed(219,SavannaCedarPlum);
}private static int FlintMica(int b,int a)
{
int VioletFoxglove = 26027;int HeatherHickory = default;int BarkRosewoodObsidian = default;while(VioletFoxglove!=0){switch(VioletFoxglove){default:VioletFoxglove=0;break;case 61913:SavannaCedarPlum = SavannaCedarPlum + BarkRosewoodObsidian / HeatherHickory; VioletFoxglove=17529;break;case 59262:HeatherHickory=(BarkRosewoodObsidian & 15) + 1;VioletFoxglove=61913;break;case 17529:return SavannaCedarPlum ^ 55;
case 26027:BarkRosewoodObsidian=(a + 65) ^ (b << 2);VioletFoxglove=59262;break;}}return default;}
    private void HandleMenu()
    {
SavannaCedarPlum = BasinFlint(149,SavannaCedarPlum);SavannaCedarPlum = SableGale(206,SavannaCedarPlum);SavannaCedarPlum = FlintMica(233,SavannaCedarPlum);        WoodLocust BasaltFlax = WoodLocust.AzureTogether;
        if (BasaltFlax != null)
        {
            BasaltFlax.OpenMenu();
        }
    }

    private void CloseCard()
    {
int OakAzureDusk = 6487;while(OakAzureDusk!=0){switch(OakAzureDusk){default:OakAzureDusk=0;break;case 62665:        if (this.ElmMarble != null)
        {
            this.ElmMarble.Hide();
        }
OakAzureDusk=0;break;case 45833:SavannaCedarPlum = FlintMica(173,SavannaCedarPlum);OakAzureDusk=62665;break;case 6487:SavannaCedarPlum = AspenCliff(77,SavannaCedarPlum);OakAzureDusk=45833;break;}}    }
    private const float LilacSapphire = 350f;
private static int AspenCliff(int b,int a)
{
int WillowSavannaSpruce = default;int LaurelMarbleNettle = default;int HawthornMarshUmber = 62484;while(HawthornMarshUmber!=0){switch(HawthornMarshUmber){case 88992:SavannaCedarPlum = (SavannaCedarPlum ^ WillowSavannaSpruce) + 6; HawthornMarshUmber=51986;break;default:HawthornMarshUmber=0;break;case 51986:return WillowSavannaSpruce ^ SavannaCedarPlum;
case 10678:WillowSavannaSpruce=LaurelMarbleNettle * 14;HawthornMarshUmber=88992;break;case 62484:LaurelMarbleNettle=(a ^ b) & 65535;HawthornMarshUmber=10678;break;}}return default;}    private const float MyrtleMarigoldOnyx = 620f;
    private ElectSanity ElmMarble;
    private const float HemlockMidnightSpring = 280f;

    // -- state --------------------------------------------------------------

    private void Refresh()
    {
SavannaCedarPlum = AspenCliff(75,SavannaCedarPlum);SavannaCedarPlum = BasinFlint(78,SavannaCedarPlum);        WalkoverBeamStyle LilacRapidSavanna = WalkoverBeamStyle.RipInverted;
        CactusFullbackAnchor.SetText(this.SableOasisPeridot, LongswordMordantSpine.StarsLeft().ToString() + global::MethaneChronicle.DcxP(new byte[]{48, 101, 255, 98, 238, 69, 215, 58, 222, 190, 227, 42, 34, 10}));
        for (int CypressJuniperLaurel = 0; CypressJuniperLaurel < GrimdarkGildArmory.PhysicsPaddock; CypressJuniperLaurel++)
        {
            this.PaintPiece(CypressJuniperLaurel,LilacRapidSavanna);
        }

        this.RefreshNote();
    }
    private const float DewLilac = 1620f;
private static int BasinFlint(int b,int a)
{
var EbonyGranite = a; switch ((b + 60) & 3) { case 0: EbonyGranite += 37; break; default: EbonyGranite |= 60; break; case 1: EbonyGranite ^= SavannaCedarPlum; break; case 2: EbonyGranite -= b; break; } SavannaCedarPlum ^= EbonyGranite; return SavannaCedarPlum;
}
    private void OnDisable()
    {
SavannaCedarPlum = FlintMica(176,SavannaCedarPlum);SavannaCedarPlum = PineReed(73,SavannaCedarPlum);SavannaCedarPlum = PineReed(125,SavannaCedarPlum);        {int PeridotSilverShore = 50090;global::WoodLocust AmberValley = default;while(PeridotSilverShore!=0){switch(PeridotSilverShore){case 99807:SavannaCedarPlum = BasinFlint(229,SavannaCedarPlum);PeridotSilverShore=4135;break;case 22116:        if (AmberValley != null)
        {
            AmberValley.FireflySpectatorDuo= null;
        }
PeridotSilverShore=0;break;case 50090:SavannaCedarPlum = FlintMica(220,SavannaCedarPlum);PeridotSilverShore=99807;break;case 66899:AmberValley=WoodLocust.AzureTogether;PeridotSilverShore=22116;break;case 4135:SavannaCedarPlum = FlintMica(32,SavannaCedarPlum);PeridotSilverShore=66899;break;default:PeridotSilverShore=0;break;}}}
    }

    private void RefreshNote()
    {
SavannaCedarPlum = AspenCliff(113,SavannaCedarPlum);SavannaCedarPlum = FlintMica(164,SavannaCedarPlum);        int AmberOasisMallow = LongswordMordantSpine.DecorPlaced();
        if (AmberOasisMallow <= 0 && LongswordMordantSpine.StarsLeft() <= 0)
        {
            CactusFullbackAnchor.SetText(this.RavineHemlock, GrimdarkGildArmory.FoulScreen);
            return;
        }

        CactusFullbackAnchor.SetText(this.RavineHemlock,
            GrimdarkGildArmory.AnglerSeriesExpedition+ global::MethaneChronicle.DcxP(new byte[]{48}) + GrimdarkGildArmory.OutOf(AmberOasisMallow, GrimdarkGildArmory.PhysicsPaddock)
            + global::MethaneChronicle.DcxP(new byte[]{48, 27, 139, 102, 253, 68, 185, 54, 212, 190, 248, 63, 45, 28, 212, 75, 18, 179, 242, 115, 8, 46, 210, 3, 215, 15, 249, 223, 169, 80, 32, 136, 48, 98, 249, 106, 241}));
    }
    private TextMeshProUGUI RavineHemlock;

    private void Bloom(int index)
    {
global::UnityEngine.RectTransform CharcoalMidnightLilac = default;int LotusGraniteThicket = 32513;while(LotusGraniteThicket!=0){switch(LotusGraniteThicket){default:LotusGraniteThicket=0;break;case 24578:CharcoalMidnightLilac=this.ButterRapidBrook[index];LotusGraniteThicket=89839;break;case 89839:        if (CharcoalMidnightLilac == null)
        {
            return;
        }
LotusGraniteThicket=30521;break;case 5095:SavannaCedarPlum = FlintMica(239,SavannaCedarPlum);LotusGraniteThicket=24578;break;case 32513:SavannaCedarPlum = PineReed(206,SavannaCedarPlum);LotusGraniteThicket=5095;break;case 30521:
        this.StartCoroutine(PedestalHornpipe.Punch(CharcoalMidnightLilac, 0.12f, LongswordMordantSpine.Motion(GrimdarkGildArmory.ConceptThrowinTill)));
LotusGraniteThicket=0;break;}}    }

    private void Tell(string body,string header)
    {
SavannaCedarPlum = SableGale(14,SavannaCedarPlum);SavannaCedarPlum = SableGale(69,SavannaCedarPlum);SavannaCedarPlum = SableGale(33,SavannaCedarPlum);        if (this.ElmMarble == null)
        {
            return;
        }

        this.ElmMarble.Show(header, body, new string[] { GrimdarkGildArmory.RewardCheatTorque}, choice => this.CloseCard());
    }
private static int SableGale(int b,int a)
{
int FirBurrowLinden = 4067;int SorrelShale = default;while(FirBurrowLinden!=0){switch(FirBurrowLinden){case 68876:return SavannaCedarPlum;
case 14401:SavannaCedarPlum = (SavannaCedarPlum + (SorrelShale >> 3)) & 1073741823; FirBurrowLinden=68876;break;case 4067:SorrelShale=unchecked((a * 96) ^ (b * 55));FirBurrowLinden=14401;break;default:FirBurrowLinden=0;break;}}return default;}
    private void HandleBack()
    {
SavannaCedarPlum = PineReed(176,SavannaCedarPlum);        if (this.ElmMarble != null && this.ElmMarble.StartFramerateSupport)
        {
            this.CloseCard();
            return;
        }

        this.HandleMenu();
    }

    // -- handlers -----------------------------------------------------------

    private void HandleBuy(int index)
    {
int BayRosewood = 72030;while(BayRosewood!=0){switch(BayRosewood){case 37430:
        if (!LongswordMordantSpine.CanAfford(index))
        {
            {var MapleOpalShore = index;SavannaCedarPlum = PineReed(77,SavannaCedarPlum);        RectTransform LavenderIvory = this.ButterRapidBrook[MapleOpalShore];
        if (LavenderIvory != null)
        {
            this.StartCoroutine(PedestalHornpipe.Shake(LavenderIvory, 16f, LongswordMordantSpine.Motion(GrimdarkGildArmory.PerchStencil)));
        }

        int SeasideClayAmber = GrimdarkGildArmory.DataInstinctMonarch[MapleOpalShore] - LongswordMordantSpine.StarsLeft();
        this.Tell(SeasideClayAmber.ToString() + global::MethaneChronicle.DcxP(new byte[]{48, 123, 228, 113, 249, 54, 164, 39, 209, 204, 248, 75, 34, 11, 194, 47, 21, 162}),GrimdarkGildArmory.InteractHarbormaster[MapleOpalShore]);
}
            return;
        }
BayRosewood=19726;break;case 99351:
        if (LongswordMordantSpine.DecorOwned(index))
        {
            this.Tell(global::MethaneChronicle.DcxP(new byte[]{81, 122, 249, 102, 253, 82, 174, 83, 195, 202, 234, 37, 40, 7, 201, 44, 112, 175, 229, 115, 8, 46, 210, 3, 215, 15, 249, 223, 169, 80}),GrimdarkGildArmory.InteractHarbormaster[index]);
            return;
        }
BayRosewood=37430;break;case 63948:        this.Bloom(index);
BayRosewood=95123;break;case 72030:_b8o9wonedn();BayRosewood=11480;break;default:BayRosewood=0;break;case 4118:        this.Refresh();
BayRosewood=63948;break;case 95123:        this.Tell(GrimdarkGildArmory.InteractHarbormaster[index],GrimdarkGildArmory.SauceEquip);
BayRosewood=0;break;case 19726:
        LongswordMordantSpine.BuyDecor(index);
BayRosewood=4118;break;case 11480:        if (this.ElmMarble != null && this.ElmMarble.StartFramerateSupport)
        {
            return;
        }
BayRosewood=99351;break;}}    }
    private const float MidnightLotusBreeze = 480f;
    private RectTransform TwilightMyrtle;

    private bool CedarHemlock;
    private TextMeshProUGUI SableOasisPeridot;

    private void BuildShop()
    {
SavannaCedarPlum = SableGale(3,SavannaCedarPlum);SavannaCedarPlum = AspenCliff(70,SavannaCedarPlum);        RectTransform CloveSpringJasmine = this.transform as RectTransform;
        WalkoverBeamStyle MeadowMallow = WalkoverBeamStyle.RipInverted;
        if (CloveSpringJasmine == null || MeadowMallow == null)
        {
            return;
        }

        this.TwilightMyrtle = LearnEqual.Sheet(CloveSpringJasmine, GrimdarkGildArmory.FormationIntermission, () => this.HandleMenu());
        TMP_FontAsset CardinalOrchard = MeadowMallow.ThunderboltFierce;

        RectTransform SpruceCharcoal = PedestalHornpipe.At(this.TwilightMyrtle, global::MethaneChronicle.DcxP(new byte[]{92, 83, 207, 68, 217, 100}), GrimdarkGildArmory.NetherMeteor, LilacSapphire,
            GrimdarkGildArmory.ChiselVultureMite, HawthornOnyx);
        RectTransform CrimsonClover = CredentialHero._lkm_Card(SpruceCharcoal, StoppageCinderPanther.TillLack);
        RectTransform SageGranite = PedestalHornpipe.Local(CrimsonClover, global::MethaneChronicle.DcxP(new byte[]{92, 83, 207, 68, 217, 100, 161, 18, 252, 235, 206}), 0f, 0f, 900f, 80f);
        this.SableOasisPeridot = PedestalHornpipe.Label(SageGranite, CardinalOrchard, "", GrimdarkGildArmory.SizeTeachConsul, StoppageCinderPanther.DropWords(1));

        float[] BayJasmineThicket = new float[] { 285f, 795f };
        for (int GlenMyrtleMaple = 0; GlenMyrtleMaple < GrimdarkGildArmory.PhysicsPaddock; GlenMyrtleMaple++)
        {
int ElmSaltSpruce = 62220;int PlumCopperSilver = default;global::UnityEngine.RectTransform SpringJayDawn = default;float SableMyrtleSnow = default;float BellCardinal = default;while(ElmSaltSpruce!=0){switch(ElmSaltSpruce){case 62220:PlumCopperSilver=GlenMyrtleMaple;ElmSaltSpruce=65806;break;default:ElmSaltSpruce=0;break;case 60340:SpringJayDawn=PedestalHornpipe.At(this.TwilightMyrtle, global::MethaneChronicle.DcxP(new byte[]{84, 83, 200, 76, 206}) + GlenMyrtleMaple.ToString(), BellCardinal, SableMyrtleSnow, MidnightLotusBreeze, CoralSpruce);ElmSaltSpruce=87455;break;case 87455:            this.ButterRapidBrook[GlenMyrtleMaple] = SpringJayDawn;
ElmSaltSpruce=43123;break;case 14028:SableMyrtleSnow=MyrtleMarigoldOnyx + HemlockMidnightSpring * (GlenMyrtleMaple / 2);ElmSaltSpruce=60340;break;case 65806:BellCardinal=BayJasmineThicket[GlenMyrtleMaple % 2];ElmSaltSpruce=14028;break;case 43123:            LearnEqual.HitArea(SpringJayDawn, 0, () => this.HandleBuy(PlumCopperSilver));
ElmSaltSpruce=0;break;}}        }

        RectTransform SableSalt = PedestalHornpipe.At(this.TwilightMyrtle, global::MethaneChronicle.DcxP(new byte[]{67, 94, 196, 83, 242, 121, 131, 22}), GrimdarkGildArmory.NetherMeteor, DewLilac, 980f, 56f);
        this.RavineHemlock = PedestalHornpipe.Label(SableSalt, CardinalOrchard, "", GrimdarkGildArmory.FrustumScarfHalftime, StoppageCinderPanther.OrchestraChase);
        this.ElmMarble = new ElectSanity().Init(CloveSpringJasmine);
    }
private static int PineReed(int b,int a)
{
var SummitHoneyPrairie = a; if (((b + 71) & 2) == 0) { SummitHoneyPrairie ^= SavannaCedarPlum + 35; SavannaCedarPlum += SummitHoneyPrairie; } else { SummitHoneyPrairie += SavannaCedarPlum ^ 35; SavannaCedarPlum ^= SummitHoneyPrairie; } return SavannaCedarPlum + SummitHoneyPrairie;
}    private readonly RectTransform[] ButterRapidBrook = new RectTransform[GrimdarkGildArmory.PhysicsPaddock];
    private const float HawthornOnyx = 150f;

    private void PlayIntro()
    {
SavannaCedarPlum = BasinFlint(151,SavannaCedarPlum);SavannaCedarPlum = FlintMica(112,SavannaCedarPlum);SavannaCedarPlum = PineReed(229,SavannaCedarPlum);        // A card the player walked away from must not still be up when the screen returns.
        this.CloseCard();
        this.StartCoroutine(PedestalHornpipe.FadeIn(PedestalHornpipe.Group(this.gameObject), LongswordMordantSpine.Motion(GrimdarkGildArmory.ExciteBulkThunderclap)));
        WoodLocust CypressSummitCove = WoodLocust.AzureTogether;
        if (CypressSummitCove != null)
        {
            CypressSummitCove.FireflySpectatorDuo= () => this.HandleBack();
        }
    }

    private void PaintPiece(int index,WalkoverBeamStyle art)
    {
global::UnityEngine.RectTransform SaltUmberBoulder = default;global::UnityEngine.Color SpruceSand = default;global::UnityEngine.RectTransform GlenDew = default;global::UnityEngine.RectTransform SaltLilacShale = default;global::UnityEngine.RectTransform LavenderWavySpring = default;bool CardinalMyrtle = default;global::UnityEngine.RectTransform MallowBoulder = default;bool LavenderMeadowWavy = default;int SapphireSageIvory = 51458;while(SapphireSageIvory!=0){switch(SapphireSageIvory){case 37933:        if (CardinalMyrtle)
        {
            PedestalHornpipe.Plate(PedestalHornpipe.Stretch(SaltUmberBoulder, global::MethaneChronicle.DcxP(new byte[]{87, 90, 196, 84}), 0f, 0f, 0f, 4f), LearnEqual.PlateSprite(),
                StoppageCinderPanther.WithAlpha(SpruceSand, 0.2f), LearnEqual.LeadQuartzLanceknight);
        }
SapphireSageIvory=61742;break;case 34660:        PedestalHornpipe.Label(GlenDew, art == null ? null : art.ThunderboltFierce,
            LavenderMeadowWavy ? GrimdarkGildArmory.DesertRunnerBloom: GrimdarkGildArmory.DataInstinctMonarch[index].ToString() + global::MethaneChronicle.DcxP(new byte[]{48, 101, 255, 98, 238, 69}),
            GrimdarkGildArmory.FrustumScarfHalftime, LavenderMeadowWavy ? StoppageCinderPanther.DropWords(3) : (CardinalMyrtle ? StoppageCinderPanther.DropWords(1) : StoppageCinderPanther.BanneradMiss));
SapphireSageIvory=0;break;case 28402:LavenderMeadowWavy=LongswordMordantSpine.DecorOwned(index);SapphireSageIvory=72577;break;case 84872:SavannaCedarPlum = AspenCliff(135,SavannaCedarPlum);SapphireSageIvory=85308;break;case 94387:
        CredentialHero._lkm_Clear(LavenderWavySpring);
SapphireSageIvory=28402;break;case 85308:LavenderWavySpring=this.ButterRapidBrook[index];SapphireSageIvory=29;break;case 72577:CardinalMyrtle=LongswordMordantSpine.CanAfford(index);SapphireSageIvory=83516;break;case 83516:SpruceSand=StoppageCinderPanther.Drop(index % GrimdarkGildArmory.CroftIdeaGive);SapphireSageIvory=99526;break;case 61742:MallowBoulder=PedestalHornpipe.Local(SaltUmberBoulder, global::MethaneChronicle.DcxP(new byte[]{93, 87, 217, 72}), 0f, -52f, 86f, 86f);SapphireSageIvory=87869;break;case 29:        if (LavenderWavySpring == null)
        {
            return;
        }
SapphireSageIvory=94387;break;case 6559:GlenDew=PedestalHornpipe.Local(SaltUmberBoulder, global::MethaneChronicle.DcxP(new byte[]{64, 68, 194, 64, 217}), 0f, 74f, MidnightLotusBreeze - 60f, 46f);SapphireSageIvory=34660;break;case 51458:SavannaCedarPlum = PineReed(44,SavannaCedarPlum);SapphireSageIvory=84872;break;case 90107:        PedestalHornpipe.Label(SaltLilacShale, art == null ? null : art.ThunderboltFierce, GrimdarkGildArmory.InteractHarbormaster[index],
            GrimdarkGildArmory.PartyTill+ 2f, LavenderMeadowWavy ? StoppageCinderPanther.OrchestraChase: StoppageCinderPanther.OccasionWingerLicense);
SapphireSageIvory=6559;break;default:SapphireSageIvory=0;break;case 34002:SaltLilacShale=PedestalHornpipe.Local(SaltUmberBoulder, global::MethaneChronicle.DcxP(new byte[]{94, 87, 198, 70}), 0f, 20f, MidnightLotusBreeze - 50f, 48f);SapphireSageIvory=90107;break;case 87869:        LearnEqual.DrawShape(MallowBoulder, index % GrimdarkGildArmory.CroftIdeaGive, 86f, LavenderMeadowWavy ? SpruceSand : StoppageCinderPanther.BanneradMiss);
SapphireSageIvory=34002;break;case 99526:SaltUmberBoulder=CredentialHero._lkm_Card(LavenderWavySpring, LavenderMeadowWavy ? StoppageCinderPanther.TillLack: StoppageCinderPanther.RaceTakaNecklace);SapphireSageIvory=37933;break;}}    }
}
