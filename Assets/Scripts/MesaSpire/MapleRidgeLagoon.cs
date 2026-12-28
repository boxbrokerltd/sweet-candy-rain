using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

/// <summary>
/// The round: the bed, the recipe strip, the swap budget, the burst meter and the two keys
/// under them.
///
/// It owns the only input lock in the game, and that lock is cleared in ONE funnel -
/// GoIdle - which every path back to play goes through. A flag cleared only inside the
/// handler that set it is how a board comes to look alive and answer nothing.
///
/// A round can be played entirely with single taps (pick a drop, then tap a neighbour) as
/// well as by dragging one across. Both routes land in the same TryTrade, and the tap route
/// is the one a review scenario can drive - which is why the hint names both.
///
/// Nothing on this screen moves between taps. The capture decides a screen has settled when
/// it stops changing, so an idle animation that never stops would make every later frame
/// come back one screen behind; the only idle motion here is the hint, and it fires once
/// after a silence far longer than any gap in the review walk.
/// </summary>
public sealed class CharcoalIrisMallow : MonoBehaviour
{
private static int LavenderSapphireLagoon(int b,int a)
{
var LavenderRavine = a; var IvyWalnutElm = b + 8; LavenderRavine ^= IvyWalnutElm >> 1; IvyWalnutElm += LavenderRavine & 36; RidgeMossGlade = LavenderRavine + IvyWalnutElm; return RidgeMossGlade;
}
    // -- the shell ----------------------------------------------------------

    internal void RhodiumHarborBeech()
    {
int SpruceVioletFrost = 99005;while(SpruceVioletFrost!=0){switch(SpruceVioletFrost){case 99005:RidgeMossGlade = MeadowIvy(22,RidgeMossGlade);SpruceVioletFrost=72472;break;default:SpruceVioletFrost=0;break;case 56282:
        this.CedarHemlock = true;
SpruceVioletFrost=6477;break;case 6477:        this.MarshSnowMaple();
SpruceVioletFrost=0;break;case 72472:        if (this.CedarHemlock)
        {
            return;
        }
SpruceVioletFrost=56282;break;}}    }

    internal void SapphireKestrelNightshade(int cell)
    {
int BrookAzure = 68050;while(BrookAzure!=0){switch(BrookAzure){default:BrookAzure=0;break;case 44878:        OnyxNettleMarble.PlumTeal(this.LagoonJasmine, VellumTidal.AggroBrewBeat);
BrookAzure=0;break;case 19025:RidgeMossGlade = JasmineOak(59,RidgeMossGlade);BrookAzure=88921;break;case 68050:RidgeMossGlade = JasmineOak(113,RidgeMossGlade);BrookAzure=19025;break;case 88921:        this.SleighCare= cell;
BrookAzure=10158;break;case 10158:        this.BeechHolly.BlueElderwood(cell);
BrookAzure=44878;break;}}    }
    private RectTransform RavineThymeElderwood;
    private TextMeshProUGUI GarnetRhodiumDusk;
    private bool CoralAsh;

    private bool ThicketClove()
    {
RidgeMossGlade = OysterCanyonWalnut(202,RidgeMossGlade);RidgeMossGlade = SandLagoon(239,RidgeMossGlade);        if (this.CoralAsh || this.PeonyCoalViolet == null || !this.PeonyCoalViolet.MildRouteSuspect)
        {
            return false;
        }

        return this.ElmMarble == null || !this.ElmMarble.StartFramerateSupport;
    }
    private float TanagerWillowLilac;

    private void JasmineRavineCherry(RectTransform frame)
    {
int StoneBlue = 85491;global::UnityEngine.RectTransform OakCloveLilac = default;global::UnityEngine.RectTransform RhodiumOpalVine = default;global::UnityEngine.RectTransform DeltaCoal = default;while(StoneBlue!=0){switch(StoneBlue){case 70452:OakCloveLilac=BayLagoon.HarborRidgeOlive(frame, global::ObsidianCanyon.EmeraldRidge(new byte[]{88, 67, 207, 112, 200, 119, 133, 0}), 890f, VellumTidal.TonightDareSauce,
            VellumTidal.GutPotato, VellumTidal.DoctorQuite);StoneBlue=92885;break;default:StoneBlue=0;break;case 85491:RidgeMossGlade = MeadowIvy(117,RidgeMossGlade);StoneBlue=83852;break;case 73874:        this.EbonyPrairieOpal = OakDune.CloveHarborShale(RhodiumOpalVine, VellumTidal.VestStairThus, global::ObsidianCanyon.EmeraldRidge(new byte[]{32}), ButterTeal.FrostNightshade(0));
StoneBlue=15133;break;case 83852:RhodiumOpalVine=BayLagoon.HarborRidgeOlive(frame, global::ObsidianCanyon.EmeraldRidge(new byte[]{88, 67, 207, 110, 211, 96, 146, 0}), 190f, VellumTidal.TonightDareSauce,
            VellumTidal.GutPotato, VellumTidal.DoctorQuite);StoneBlue=73874;break;case 15133:        this.BarkBreeze = this.MintTidalBurrow(RhodiumOpalVine);
StoneBlue=47432;break;case 47432:DeltaCoal=BayLagoon.HarborRidgeOlive(frame, global::ObsidianCanyon.EmeraldRidge(new byte[]{88, 67, 207, 96, 212, 119, 158, 29}), VellumTidal.NetherMeteor, VellumTidal.TonightDareSauce,
            VellumTidal.GutPotato, VellumTidal.DoctorQuite);StoneBlue=3057;break;case 3057:        this.IrisWavy = OakDune.CloveHarborShale(DeltaCoal, VellumTidal.BoothShow, global::ObsidianCanyon.EmeraldRidge(new byte[]{104, 7, 133, 19, 140}), ButterTeal.FrostNightshade(2));
StoneBlue=70452;break;case 92885:        OakDune.CloveHarborShale(OakCloveLilac, VellumTidal.VoidwalkerIron, SkyDaisyAmber.ZinniaWavyOlive().ToString(), ButterTeal.FrostNightshade(1));
StoneBlue=0;break;}}    }
    private TextMeshProUGUI IrisWavy;
private static int RidgeMossGlade;

[global::System.Diagnostics.Conditional("B_LOGS")]
private void NettleSorrelTidal()
{
int GladeOrchard = 26160;while(GladeOrchard!=0){switch(GladeOrchard){case 24509:    {
        Debug.Log(global::ObsidianCanyon.EmeraldRidge(new byte[]{75, 68, 196, 86, 210, 114, 170, 83, 224, 255, 223, 8, 4, 115}) + this.HoneySpring + global::ObsidianCanyon.EmeraldRidge(new byte[]{48, 69, 206, 70, 216, 43}) + this.PeonyCoalViolet.SunflowerUniformKitchen+ global::ObsidianCanyon.EmeraldRidge(new byte[]{48, 84, 222, 71, 219, 115, 131, 78}) + this.PeonyCoalViolet.NicheHammerHang.PressureEmote+ global::ObsidianCanyon.EmeraldRidge(new byte[]{48, 80, 202, 79, 208, 116, 150, 16, 251, 163}) + this.PeonyCoalViolet.NicheHammerHang.SteerPortSuper);
    }
GladeOrchard=0;break;case 26160:RidgeMossGlade = OysterCanyonWalnut(170,RidgeMossGlade);GladeOrchard=84451;break;case 84451:RidgeMossGlade = LavenderSapphireLagoon(204,RidgeMossGlade);GladeOrchard=45725;break;default:GladeOrchard=0;break;case 45725:RidgeMossGlade = OysterCanyonWalnut(7,RidgeMossGlade);GladeOrchard=24509;break;}}}

    private void SlateMidnight(int choice)
    {
int BellSageHoney = 18415;global::CairnCoralSpring FinchHarborBreeze = default;while(BellSageHoney!=0){switch(BellSageHoney){default:BellSageHoney=0;break;case 18415:RidgeMossGlade = JasmineOak(121,RidgeMossGlade);BellSageHoney=95753;break;case 97918:        if (FinchHarborBreeze == null)
        {
            return;
        }
BellSageHoney=88251;break;case 89896:        this.BurrowCrimsonFlax();
BellSageHoney=68024;break;case 88251:
        if (choice == 1)
        {
            FinchHarborBreeze.GraniteCypressCharcoal();
            return;
        }
BellSageHoney=37782;break;case 68024:FinchHarborBreeze=CairnCoralSpring.AzureTogether;BellSageHoney=97918;break;case 37782:
        if (choice == 2)
        {
            FinchHarborBreeze.BrambleBrook();
        }
BellSageHoney=0;break;case 95753:RidgeMossGlade = TwilightEmerald(204,RidgeMossGlade);BellSageHoney=89896;break;}}    }

    /// <summary>
    /// The bed is mounted into the design column, and a fresh column is opened for it on
    /// every round so the previous round's tiles cannot survive into this one. Building UI
    /// under a parent that is not there is never acceptable, so the frame is rebuilt rather
    /// than assumed.
    /// </summary>
    private RectTransform SandNightshadeBasalt()
    {
RidgeMossGlade = MeadowIvy(21,RidgeMossGlade);RidgeMossGlade = MeadowIvy(94,RidgeMossGlade);        RectTransform OysterQuartz = this.transform as RectTransform;
        if (OysterQuartz == null)
        {
            return null;
        }

        // The previous round's column is held in a field rather than looked up by name:
        // obfuscation renames scene objects, and a lookup by name would come back empty in
        // the shipped build and quietly stack one bed on top of another.
        if (this.FinchVellum != null)
        {
int ElmDuskButter = 20205;global::CardinalVioletBark TealCharcoal = default;while(ElmDuskButter!=0){switch(ElmDuskButter){case 58234:            if (TealCharcoal != null)
            {
                TealCharcoal.VellumCoalLilac(this.FinchVellum);
            }
ElmDuskButter=24237;break;case 20205:TealCharcoal=CardinalVioletBark.RequireTennis;ElmDuskButter=58234;break;case 59710:            Object.Destroy(this.FinchVellum.gameObject);
ElmDuskButter=0;break;case 24237:
            this.FinchVellum.gameObject.SetActive(false);
ElmDuskButter=59710;break;default:ElmDuskButter=0;break;}}        }

        this.FinchVellum = BayLagoon.ShaleViolet(OysterQuartz);
        this.FinchVellum.SetSiblingIndex(2);
        return this.FinchVellum;
    }

    private void Update()
    {
int AutumnNettleAutumn = 92198;while(AutumnNettleAutumn!=0){switch(AutumnNettleAutumn){case 10933:        this.RhodiumMeadow();
AutumnNettleAutumn=35995;break;default:AutumnNettleAutumn=0;break;case 92198:RidgeMossGlade = OysterCanyonWalnut(78,RidgeMossGlade);AutumnNettleAutumn=10933;break;case 35995:        this.AspenMarble();
AutumnNettleAutumn=0;break;}}    }

    private void AspenJay(ThicketPlum art,RectTransform frame,TMP_FontAsset font)
    {
global::UnityEngine.RectTransform SlateCoalPalm = default;global::UnityEngine.RectTransform SkyAutumn = default;int BurrowMallow = 57280;global::UnityEngine.RectTransform HavenGrove = default;while(BurrowMallow!=0){switch(BurrowMallow){case 72808:        OakDune.BrambleOnyx(SkyAutumn, art.BronzePelt, 0, () => this.RavineCairnBrook());
BurrowMallow=96424;break;case 96424:SlateCoalPalm=BayLagoon.HarborRidgeOlive(frame, global::ObsidianCanyon.EmeraldRidge(new byte[]{64, 87, 222, 80, 217, 93, 146, 10}), VellumTidal.SirRam, VellumTidal.NothingMagpie,
            VellumTidal.SteepMakerCandle, VellumTidal.SteepMakerCandle);BurrowMallow=28548;break;case 8889:RidgeMossGlade = MeadowIvy(180,RidgeMossGlade);BurrowMallow=84014;break;case 94791:        this.CanyonBreezeEvergreen = BayLagoon.ForestSpruce(HavenGrove, font, "", VellumTidal.FrustumScarfHalftime+ 4f, ButterTeal.OccasionWingerLicense);
BurrowMallow=0;break;case 57280:RidgeMossGlade = JasmineOak(193,RidgeMossGlade);BurrowMallow=8889;break;case 61129:HavenGrove=BayLagoon.HarborRidgeOlive(frame, global::ObsidianCanyon.EmeraldRidge(new byte[]{66, 89, 222, 77, 216, 66, 158, 7, 252, 251}), VellumTidal.NetherMeteor, VellumTidal.NothingMagpie,
            540f, 70f);BurrowMallow=94791;break;default:BurrowMallow=0;break;case 84014:SkyAutumn=BayLagoon.HarborRidgeOlive(frame, global::ObsidianCanyon.EmeraldRidge(new byte[]{88, 89, 198, 70, 247, 115, 142}), VellumTidal.JawCirculation, VellumTidal.NothingMagpie,
            VellumTidal.SteepMakerCandle, VellumTidal.SteepMakerCandle);BurrowMallow=72808;break;case 28548:        OakDune.BrambleOnyx(SlateCoalPalm, art.SignalSnowShame, 0, () => this.BoulderRavine());
BurrowMallow=61129;break;}}    }

    /// <summary>One line of recipe gets one WIDE chip rather than a lone narrow one beside
    /// empty space, which reads as a row that failed to draw.</summary>
    private void SapphireEvergreenBark()
    {
RidgeMossGlade = JasmineOak(208,RidgeMossGlade);        float CopperWalnut = VellumTidal.ChiselVultureMite- 60f;
        RectTransform SorrelJayCypress = BayLagoon.SeasideMeadowLinden(this.RavineThymeElderwood, global::ObsidianCanyon.EmeraldRidge(new byte[]{83, 94, 194, 83, 140}), 0f, 0f, CopperWalnut, VellumTidal.CragArrowhead- 34f);
        this.HarborElmSunset(this.PeonyCoalViolet.NicheHammerHang.InventoryHeathen[0],SorrelJayCypress,false,CopperWalnut,0);
        this.LotusOliveClay();
    }

    /// <summary>
    /// The one funnel back to play. Every path that finishes something - a trade, a refused
    /// trade, a burst, a card closing, a round ending - ends here, so the input lock cannot
    /// be left on by a path that forgot about it.
    /// </summary>
    private void LichenSilverOnyx()
    {
RidgeMossGlade = MeadowIvy(119,RidgeMossGlade);RidgeMossGlade = PeonyCrest(127,RidgeMossGlade);        this.CoralAsh = false;
        this.SleighCare= -1;
        this.TanagerWillowLilac = 0f;
        if (this.BeechHolly != null)
        {
            this.BeechHolly.BlueElderwood(-1);
        }

        this.Refresh();
    }
private static int MeadowIvy(int b,int a)
{
var ThymeStoneForest = a; if ((b & 42) != 0) ThymeStoneForest = (ThymeStoneForest + 33) ^ RidgeMossGlade; else ThymeStoneForest = (ThymeStoneForest - 33) ^ b; RidgeMossGlade = ThymeStoneForest; return ThymeStoneForest + 42;
}
    private TextMeshProUGUI EbonyPrairieOpal;

    private void ElderwoodVine()
    {
int NightshadeStone = 53403;while(NightshadeStone!=0){switch(NightshadeStone){case 96739:
        this.StartCoroutine(this.DeltaShaleHemlock());
NightshadeStone=0;break;case 47452:        this.Refresh();
NightshadeStone=64366;break;case 54170:        this.PeonyCoalViolet.SkyEmberHemlock();
NightshadeStone=47452;break;default:NightshadeStone=0;break;case 40707:        if (this.PeonyCoalViolet.MildRouteSuspect)
        {
            this.LichenSilverOnyx();
            return;
        }
NightshadeStone=96739;break;case 53403:LichenCherry();NightshadeStone=54170;break;case 64366:        this.LotusOliveClay();
NightshadeStone=40707;break;}}    }

    private void BoulderRavine()
    {
int SorrelBeechCharcoal = 25125;while(SorrelBeechCharcoal!=0){switch(SorrelBeechCharcoal){default:SorrelBeechCharcoal=0;break;case 25125:RidgeMossGlade = OysterCanyonWalnut(111,RidgeMossGlade);SorrelBeechCharcoal=63745;break;case 63745:        if (this.ElmMarble == null || this.ElmMarble.StartFramerateSupport)
        {
            return;
        }
SorrelBeechCharcoal=46319;break;case 46319:
        this.ElmMarble.Show(VellumTidal.DependItself, VellumTidal.OurDraft,
            new string[] { VellumTidal.GuitarInput, VellumTidal.PioneerSoon, VellumTidal.MeltCooldown},
            choice => this.SlateMidnight(choice));
SorrelBeechCharcoal=0;break;}}    }
    internal PeachGranite ElmMarble;
private static int SandLagoon(int b,int a)
{
var SorrelDelta = (a > b ? a - b : b - a) + 15; RidgeMossGlade = (RidgeMossGlade ^ SorrelDelta) + (b & 38); return RidgeMossGlade;
}
    private void FlaxAshPeach()
    {
int DewMarigold = 46021;while(DewMarigold!=0){switch(DewMarigold){case 56222:        {
            NettleSorrelTidal();
        }
DewMarigold=0;break;default:DewMarigold=0;break;case 46021:RidgeMossGlade = JasmineOak(100,RidgeMossGlade);DewMarigold=3565;break;case 3565:RidgeMossGlade = TwilightEmerald(75,RidgeMossGlade);DewMarigold=56222;break;}}    }

    private System.Collections.IEnumerator ForestLavender()
    {
RidgeMossGlade = LavenderSapphireLagoon(193,RidgeMossGlade);        int[] PineQuartz = this.PeonyCoalViolet.TrellisIris();
        this.BeechHolly.BurrowSapphireJasmine(PineQuartz);
        bool[] GraniteBrookElm = new bool[this.PeonyCoalViolet.PotentialBar.SadGladius];
        ZinniaDewDelta ClayAspenBirch = this.PeonyCoalViolet.JayShore(PineQuartz);
        for (int ZinniaSnow = 0; ZinniaSnow < PineQuartz.Length; ZinniaSnow++)
        {
            if (PineQuartz[ZinniaSnow] >= 0)
            {
                GraniteBrookElm[PineQuartz[ZinniaSnow]] = true;
            }
        }

        OnyxNettleMarble.PlumTeal(this.LagoonJasmine,
            VellumTidal.PlaceVanguardHot+ global::ObsidianCanyon.EmeraldRidge(new byte[]{48, 122, 226, 101, 232, 83, 179, 83}) + ClayAspenBirch.WaxsealChain.ToString() + global::ObsidianCanyon.EmeraldRidge(new byte[]{48, 101, 242, 113, 233, 70, 215, 63, 209, 199, 238, 57, 63}));
        yield return this.BeechHolly.GarnetCoralJade(GraniteBrookElm, SkyDaisyAmber.FernPeridotSpire(VellumTidal.NaveValuable));
        int[] LotusShoreBrook = this.PeonyCoalViolet.PotentialBar.CopperFinchHolly();
        this.PeonyCoalViolet.PotentialBar.OrchidRosewood(this.PeonyCoalViolet.BandwidthCommonAudit);
        yield return this.BeechHolly.ElderwoodSpruce(LotusShoreBrook, SkyDaisyAmber.FernPeridotSpire(VellumTidal.SecretGlasscannonMenu* 6f));
        yield return this.SpringOnyx();
        this.ElderwoodVine();
    }

    private void DuskLarch(RectTransform to,RectTransform from)
    {
RidgeMossGlade = TwilightEmerald(102,RidgeMossGlade);RidgeMossGlade = TwilightEmerald(179,RidgeMossGlade);RidgeMossGlade = MeadowIvy(63,RidgeMossGlade);        if (!this.ThicketClove() || this.BeechHolly == null)
        {
            return;
        }

        int FinchBay = this.BeechHolly.JuniperOasisCoral(from);
        int WillowMallow = this.BeechHolly.JuniperOasisCoral(to);
        if (FinchBay < 0 || WillowMallow < 0 || !this.DuskCharcoalSummit(WillowMallow,FinchBay))
        {
            return;
        }

        this.TanagerWillowLilac = 0f;
        this.BlossomCrestMoss(WillowMallow,FinchBay);
    }

    private void RavineCairnBrook()
    {
RidgeMossGlade = TwilightEmerald(43,RidgeMossGlade);        this.CloverPeony();
    }

    private void UmberJuniper(TMP_FontAsset font,RectTransform frame)
    {
global::UnityEngine.RectTransform CloverFoxgloveLaurel = default;int SlateEmberCairn = 63420;while(SlateEmberCairn!=0){switch(SlateEmberCairn){case 63420:RidgeMossGlade = JasmineOak(83,RidgeMossGlade);SlateEmberCairn=5673;break;case 5673:RidgeMossGlade = SandLagoon(226,RidgeMossGlade);SlateEmberCairn=3896;break;default:SlateEmberCairn=0;break;case 3896:CloverFoxgloveLaurel=BayLagoon.HarborRidgeOlive(frame, global::ObsidianCanyon.EmeraldRidge(new byte[]{88, 95, 197, 87, 236, 127, 155, 31}), VellumTidal.NetherMeteor, VellumTidal.AimbotFund, 1000f, 64f);SlateEmberCairn=62118;break;case 36397:        this.LagoonJasmine = BayLagoon.EmeraldAutumn(CloverFoxgloveLaurel, font, VellumTidal.PressingVery, VellumTidal.PartyTill, ButterTeal.OccasionWingerLicense, 20f);
SlateEmberCairn=0;break;case 62118:        BayLagoon.CypressGarnet(CloverFoxgloveLaurel, OakDune.PeridotDaisy(), ButterTeal.BirchCherry(ButterTeal.HagPlatoon, 0.92f), 30f);
SlateEmberCairn=36397;break;}}    }
    private PeridotSnowGlen GraniteJuniperVermilion;

    private void LotusMarbleMagnolia()
    {
RidgeMossGlade = PeonyCrest(160,RidgeMossGlade);RidgeMossGlade = PeonyCrest(102,RidgeMossGlade);        if (this.PeonyCoalViolet.HeartSaintShop)
        {
int PrairieThicket = 99370;while(PrairieThicket!=0){switch(PrairieThicket){case 99370:            OnyxNettleMarble.PlumTeal(this.BarkBreeze, VellumTidal.ProverbCopyCaptain);
PrairieThicket=7351;break;default:PrairieThicket=0;break;case 46714:            return;
case 7351:            OnyxNettleMarble.PlumTeal(this.EbonyPrairieOpal, VellumTidal.CrestHeather(Mathf.CeilToInt(this.PeonyCoalViolet.RansomnoteArea)));
PrairieThicket=14306;break;case 14306:            OnyxNettleMarble.CharcoalJaySunset(this.EbonyPrairieOpal, this.PeonyCoalViolet.RansomnoteArea<= 15f
                ? ButterTeal.FrostNightshade(0) : ButterTeal.FrostNightshade(4));
PrairieThicket=46714;break;}}        }

        OnyxNettleMarble.PlumTeal(this.BarkBreeze, VellumTidal.VestStairThus);
        OnyxNettleMarble.PlumTeal(this.EbonyPrairieOpal, this.PeonyCoalViolet.SheepSimilarPassphrase.ToString());
        OnyxNettleMarble.CharcoalJaySunset(this.EbonyPrairieOpal, this.PeonyCoalViolet.SheepSimilarPassphrase<= 5
            ? ButterTeal.FrostNightshade(0) : ButterTeal.OccasionWingerLicense);
    }
private static int JasmineOak(int b,int a)
{
int HarborBurrowFir = 3891;int OpalUmber = default;int OakMagnolia = default;while(HarborBurrowFir!=0){switch(HarborBurrowFir){case 81165:return OakMagnolia;
case 83950:RidgeMossGlade = OakMagnolia + OpalUmber; HarborBurrowFir=81165;break;default:HarborBurrowFir=0;break;case 60476:OakMagnolia=(OpalUmber * 59) ^ RidgeMossGlade;HarborBurrowFir=83950;break;case 3891:OpalUmber=(a % 17) + (b % 19) + 39;HarborBurrowFir=60476;break;}}return default;}
    private void ThicketMyrtle(int choice)
    {
global::CairnCoralSpring MyrtleMarshSapphire = default;int SapphireCairnSpire = 38637;while(SapphireCairnSpire!=0){switch(SapphireCairnSpire){case 45260:        if (MyrtleMarshSapphire != null)
        {
            MyrtleMarshSapphire.BrambleBrook();
        }
SapphireCairnSpire=0;break;case 91121:MyrtleMarshSapphire=CairnCoralSpring.AzureTogether;SapphireCairnSpire=45260;break;case 19507:RidgeMossGlade = SandLagoon(16,RidgeMossGlade);SapphireCairnSpire=69667;break;case 66792:        if (choice == 0)
        {
            return;
        }
SapphireCairnSpire=91121;break;case 69667:        this.BurrowCrimsonFlax();
SapphireCairnSpire=66792;break;case 38637:RidgeMossGlade = MeadowIvy(153,RidgeMossGlade);SapphireCairnSpire=19507;break;default:SapphireCairnSpire=0;break;}}    }

    internal LindenMagnolia PeonyCoalViolet;
private static int OysterCanyonWalnut(int b,int a)
{
int AutumnLavender = default;int BlossomMidnightEmber = 77094;int CoalBoulder = default;while(BlossomMidnightEmber!=0){switch(BlossomMidnightEmber){case 61271:CoalBoulder=b | 14;BlossomMidnightEmber=55976;break;case 55976:RidgeMossGlade = (RidgeMossGlade + AutumnLavender) ^ CoalBoulder; BlossomMidnightEmber=57820;break;default:BlossomMidnightEmber=0;break;case 57820:return RidgeMossGlade - AutumnLavender;
case 77094:AutumnLavender=~a ^ 7;BlossomMidnightEmber=61271;break;}}return default;}
    // -- the round loop -----------------------------------------------------

    private System.Collections.IEnumerator MapleSavanna(int second,int first)
    {
RidgeMossGlade = TwilightEmerald(109,RidgeMossGlade);        float OrchidHoneyVine = SkyDaisyAmber.FernPeridotSpire(VellumTidal.StandardLemonNimble);
        LagoonClover CopperHollyMagnolia = this.PeonyCoalViolet.PotentialBar;
        bool FernPeridotMarigold = CopperHollyMagnolia.SlateLaurelMallow(CopperHollyMagnolia.StoneElderwoodSpruce(first), CopperHollyMagnolia.WalnutBasaltCedar(first), CopperHollyMagnolia.StoneElderwoodSpruce(second), CopperHollyMagnolia.WalnutBasaltCedar(second));
        yield return this.BeechHolly.LavenderHeatherNightshade(first, second, OrchidHoneyVine);

        if (!FernPeridotMarigold)
        {
            OnyxNettleMarble.PlumTeal(this.LagoonJasmine, global::ObsidianCanyon.EmeraldRidge(new byte[]{68, 126, 234, 119, 156, 66, 165, 50, 212, 219, 139, 38, 45, 5, 194, 56, 112, 168, 228, 115, 16, 47, 217, 102, 176, 99, 139, 207, 190, 71, 39, 154, 94, 121, 255, 107, 249, 68}));
            yield return this.BeechHolly.LavenderHeatherNightshade(first, second, OrchidHoneyVine);
            this.LichenSilverOnyx();
            yield break;
        }

        CopperHollyMagnolia.AshMarble(CopperHollyMagnolia.StoneElderwoodSpruce(first), CopperHollyMagnolia.WalnutBasaltCedar(first), CopperHollyMagnolia.StoneElderwoodSpruce(second), CopperHollyMagnolia.WalnutBasaltCedar(second));
        this.PeonyCoalViolet.ElmHickory();
        this.Refresh();
        yield return this.SpringOnyx();
        this.ElderwoodVine();
    }

    private void OnDisable()
    {
int MarshButter = 41627;while(MarshButter!=0){switch(MarshButter){case 41627:RidgeMossGlade = OysterCanyonWalnut(179,RidgeMossGlade);MarshButter=1962;break;case 1962:RidgeMossGlade = OysterCanyonWalnut(26,RidgeMossGlade);MarshButter=44820;break;case 55895:        this.ClayFernTopaz();
MarshButter=0;break;default:MarshButter=0;break;case 44820:        this.HemlockDelta();
MarshButter=55895;break;}}    }

    /// <summary>
    /// After a long silence one legal trade pulses, ONCE, and then the screen is still again.
    /// The wait is deliberately longer than any gap in the review walk: a repaint that fires
    /// between two capture steps makes the probe wait for a screen that has already settled.
    /// </summary>
    private void AspenMarble()
    {
int FernBeechVellum = 58087;float CloveSummitPrairie = default;while(FernBeechVellum!=0){switch(FernBeechVellum){case 70833:
        this.TanagerWillowLilac += Time.unscaledDeltaTime;
FernBeechVellum=61039;break;case 61818:        if (CloveSummitPrairie <= 0f)
        {
            return;
        }
FernBeechVellum=70833;break;case 61039:        if (this.TanagerWillowLilac < CloveSummitPrairie)
        {
            return;
        }
FernBeechVellum=66011;break;case 66011:
        this.TanagerWillowLilac = 0f;
FernBeechVellum=31975;break;case 97606:CloveSummitPrairie=SkyDaisyAmber.TundraLavenderSnow();FernBeechVellum=61818;break;case 63695:        if (!this.ThicketClove() || this.BeechHolly == null)
        {
            return;
        }
FernBeechVellum=97606;break;default:FernBeechVellum=0;break;case 58087:RidgeMossGlade = MeadowIvy(185,RidgeMossGlade);FernBeechVellum=63695;break;case 31975:        this.PeachEvergreen();
FernBeechVellum=0;break;}}    }

    private void BlossomCrestMoss(int second,int first)
    {
RidgeMossGlade = PeonyCrest(167,RidgeMossGlade);        this.CoralAsh = true;
        this.SleighCare= -1;
        this.BeechHolly.BlueElderwood(-1);
        this.StartCoroutine(this.MapleSavanna(second,first));
    }
    private RectTransform[] DuneCedar;
private static int TwilightEmerald(int b,int a)
{
var DuskWillowBramble = a & 1023; var CairnSummitCobalt = b & 1023; var OrchardVineCoal = (DuskWillowBramble * 19) ^ (CairnSummitCobalt * 43); RidgeMossGlade += OrchardVineCoal >> 2; return RidgeMossGlade ^ OrchardVineCoal;
}    private TextMeshProUGUI BarkBreeze;

    private void UmberPeach()
    {
RidgeMossGlade = TwilightEmerald(176,RidgeMossGlade);        CairnCoralSpring GladeIvyClove = CairnCoralSpring.AzureTogether;
        if (GladeIvyClove == null)
        {
            return;
        }

        GladeIvyClove.BurrowRavine(this.PeonyCoalViolet, this.HoneySpring);
        this.LichenSilverOnyx();
        GladeIvyClove.MintSunsetUmber();
    }

    /// <summary>
    /// One recipe chip. Its seat and its count label are kept in arrays indexed by slot:
    /// obfuscation renames every scene object, so a chip found again by name would be found
    /// again by nothing at all in the shipped build, and the strip would stop counting.
    /// </summary>
    private void HarborElmSunset(int kind,RectTransform seat,bool syrup,float width,int slot)
    {
RidgeMossGlade = JasmineOak(88,RidgeMossGlade);        Color LagoonSilverOasis = syrup ? ButterTeal.BallistaExpertUse: ButterTeal.JaySlate(kind);
        Color VellumGlen = syrup ? ButterTeal.SorrelTidal(ButterTeal.BallistaExpertUse, 0.55f) : ButterTeal.FrostNightshade(kind);
        ThicketPlum OliveMallow = ThicketPlum.RipInverted;
        float VineHoneyEvergreen = seat.sizeDelta.y;
        BayLagoon.CypressGarnet(seat, OakDune.PeridotDaisy(), ButterTeal.BirchCherry(LagoonSilverOasis, 0.2f), OakDune.BannerFashionClockwork);
        RectTransform PeridotGlade = BayLagoon.EmberHavenRidge(seat, global::ObsidianCanyon.EmeraldRidge(new byte[]{82, 87, 207, 68, 217}));

        float LagoonCopper = VineHoneyEvergreen - 26f;
        PeridotGlade.anchorMin = new Vector2(0f, 0.5f);
        PeridotGlade.anchorMax = new Vector2(0f, 0.5f);
        PeridotGlade.pivot = new Vector2(0f, 0.5f);
        PeridotGlade.sizeDelta = new Vector2(LagoonCopper, LagoonCopper);
        PeridotGlade.anchoredPosition = new Vector2(14f, 0f);
        if (syrup)
        {
            BayLagoon.CypressGarnet(PeridotGlade, OakDune.PeridotDaisy(), ButterTeal.BallistaExpertUse, LagoonCopper * 0.35f);
        }
        else
        {
            Sprite SunsetVineSpring = OliveMallow == null ? null : OliveMallow.JaySlate(kind);
            Image GladeNightshade = BayLagoon.BreezeFoxgloveSpring(PeridotGlade, SunsetVineSpring, Color.white);
            if (SunsetVineSpring == null)
            {
                GladeNightshade.enabled = false;
                OakDune.PinePeach(PeridotGlade, kind, LagoonCopper * 0.8f, LagoonSilverOasis);
            }
        }

        float JadeAutumnPine = 14f + LagoonCopper + 16f;
        RectTransform HickoryClay = BayLagoon.EmberHavenRidge(seat, global::ObsidianCanyon.EmeraldRidge(new byte[]{83, 89, 222, 77, 200}));
        HickoryClay.anchorMin = new Vector2(0f, 0.5f);
        HickoryClay.anchorMax = new Vector2(0f, 0.5f);
        HickoryClay.pivot = new Vector2(0f, 0.5f);
        HickoryClay.sizeDelta = new Vector2(Mathf.Max(70f, width - JadeAutumnPine - 16f), VineHoneyEvergreen - 20f);
        HickoryClay.anchoredPosition = new Vector2(JadeAutumnPine, 0f);
        TextMeshProUGUI LagoonSlateSnow = BayLagoon.ForestSpruce(HickoryClay, OliveMallow == null ? null : OliveMallow.ThunderboltFierce, "", VellumTidal.MeatNicheEye- 8f, VellumGlen);
        OnyxNettleMarble.AspenClove(LagoonSlateSnow, TextAlignmentOptions.Left);
        this.DuneCedar[slot] = seat;
        this.FoxgloveIrisAmber[slot] = LagoonSlateSnow;
    }

    private void ClayFernTopaz()
    {
global::CairnCoralSpring MeadowCedarFoxglove = default;global::CardinalVioletBark GarnetBrookForest = default;int PalmBlue = 99390;while(PalmBlue!=0){switch(PalmBlue){case 89174:RidgeMossGlade = PeonyCrest(144,RidgeMossGlade);PalmBlue=75810;break;case 26170:MeadowCedarFoxglove=CairnCoralSpring.AzureTogether;PalmBlue=82519;break;case 82519:        if (MeadowCedarFoxglove != null)
        {
            MeadowCedarFoxglove.FireflySpectatorDuo= null;
        }
PalmBlue=0;break;default:PalmBlue=0;break;case 72393:        if (GarnetBrookForest != null)
        {
            GarnetBrookForest.SorcererBrand= null;
        }
PalmBlue=26170;break;case 75810:GarnetBrookForest=CardinalVioletBark.RequireTennis;PalmBlue=72393;break;case 99390:RidgeMossGlade = MeadowIvy(236,RidgeMossGlade);PalmBlue=89174;break;}}    }
    private TextMeshProUGUI CanyonBreezeEvergreen;

    private void ForestSage()
    {
RidgeMossGlade = TwilightEmerald(14,RidgeMossGlade);RidgeMossGlade = TwilightEmerald(80,RidgeMossGlade);        RectTransform LotusTopazSorrel = this.SandNightshadeBasalt();
        if (LotusTopazSorrel == null)
        {
            return;
        }

        this.BeechHolly = new CharcoalPeachObsidian().Init(LotusTopazSorrel, this.PeonyCoalViolet, index => this.DaisyAspenCardinal(index));
        CardinalVioletBark CypressObsidian = CardinalVioletBark.RequireTennis;
        if (CypressObsidian != null)
        {
            CypressObsidian.SorcererBrand= (from, to) => this.DuskLarch(to,from);
        }

        CairnCoralSpring SpireSandMyrtle = CairnCoralSpring.AzureTogether;
        if (SpireSandMyrtle != null)
        {
            SpireSandMyrtle.FireflySpectatorDuo= () => this.CloverPeony();
        }
    }

    private void CobaltLotus()
    {
int SnowPrairieCrimson = 33568;while(SnowPrairieCrimson!=0){switch(SnowPrairieCrimson){default:SnowPrairieCrimson=0;break;case 33568:RidgeMossGlade = LavenderSapphireLagoon(155,RidgeMossGlade);SnowPrairieCrimson=63175;break;case 63175:FailIntegrityFusion= this;
SnowPrairieCrimson=0;break;}}    }

    private void OliveBlue()
    {
int BeechTwilight = 16380;while(BeechTwilight!=0){switch(BeechTwilight){case 47527:        if (!this.ThicketClove() || !this.PeonyCoalViolet.LuxuryProud)
        {
            return;
        }
BeechTwilight=59399;break;case 16380:RidgeMossGlade = TwilightEmerald(70,RidgeMossGlade);BeechTwilight=49110;break;case 9566:RidgeMossGlade = OysterCanyonWalnut(214,RidgeMossGlade);BeechTwilight=47527;break;case 55477:        this.StartCoroutine(this.ForestLavender());
BeechTwilight=0;break;case 59399:
        this.CoralAsh = true;
BeechTwilight=74667;break;case 49110:RidgeMossGlade = PeonyCrest(77,RidgeMossGlade);BeechTwilight=9566;break;case 74667:        this.TanagerWillowLilac = 0f;
BeechTwilight=55477;break;default:BeechTwilight=0;break;}}    }

    internal void HemlockDelta()
    {
int TanagerStone = 92481;while(TanagerStone!=0){switch(TanagerStone){case 87108:RidgeMossGlade = OysterCanyonWalnut(91,RidgeMossGlade);TanagerStone=71008;break;case 71008:        if (ReferenceEquals(FailIntegrityFusion, this))
        {
FailIntegrityFusion= null;
        }
TanagerStone=0;break;default:TanagerStone=0;break;case 92481:RidgeMossGlade = SandLagoon(31,RidgeMossGlade);TanagerStone=87108;break;}}    }

    internal void MarshSnowMaple()
    {
global::UnityEngine.RectTransform CairnMoss = default;global::ThicketPlum LaurelOyster = default;int RidgeEvergreenVellum = 64299;global::UnityEngine.RectTransform MossEmerald = default;global::TMPro.TMP_FontAsset GladeJasmineLaurel = default;global::UnityEngine.RectTransform RapidIvy = default;global::UnityEngine.RectTransform GarnetDawnCharcoal = default;while(RidgeEvergreenVellum!=0){switch(RidgeEvergreenVellum){case 11591:RidgeMossGlade = MeadowIvy(222,RidgeMossGlade);RidgeEvergreenVellum=67869;break;case 64299:RidgeMossGlade = LavenderSapphireLagoon(174,RidgeMossGlade);RidgeEvergreenVellum=11591;break;case 67869:RapidIvy=this.transform as RectTransform;RidgeEvergreenVellum=24168;break;case 69887:        this.ElmMarble = new PeachGranite().Init(RapidIvy as RectTransform);
RidgeEvergreenVellum=0;break;case 16074:MossEmerald=BayLagoon.HollyGlenSpring(RapidIvy, global::ObsidianCanyon.EmeraldRidge(new byte[]{87, 87, 198, 70, 235, 119, 132, 27}), 0f, 0f, 0f, 0f);RidgeEvergreenVellum=87188;break;case 87188:        BayLagoon.CobaltDaisyClay(MossEmerald, ButterTeal.BirchCherry(ButterTeal.ExhibitLagoon, 0.62f));
RidgeEvergreenVellum=62067;break;case 42161:        this.JasmineRavineCherry(GarnetDawnCharcoal);
RidgeEvergreenVellum=102;break;case 24168:LaurelOyster=ThicketPlum.RipInverted;RidgeEvergreenVellum=74436;break;case 58693:        BayLagoon.DewLarchHeather(CairnMoss, LaurelOyster.CircleSafeguardOrchestra, Color.white);
RidgeEvergreenVellum=16074;break;case 99920:        this.UmberHemlock(GarnetDawnCharcoal);
RidgeEvergreenVellum=69887;break;default:RidgeEvergreenVellum=0;break;case 62067:GarnetDawnCharcoal=BayLagoon.ShaleViolet(RapidIvy);RidgeEvergreenVellum=27235;break;case 74229:
        this.AspenJay(LaurelOyster,GarnetDawnCharcoal,GladeJasmineLaurel);
RidgeEvergreenVellum=42161;break;case 27235:GladeJasmineLaurel=LaurelOyster.ThunderboltFierce;RidgeEvergreenVellum=74229;break;case 76804:        this.EvergreenMarbleCanyon(GladeJasmineLaurel,GarnetDawnCharcoal);
RidgeEvergreenVellum=99920;break;case 102:        this.MarbleHawthorn(GarnetDawnCharcoal);
RidgeEvergreenVellum=49225;break;case 49225:        this.UmberJuniper(GladeJasmineLaurel,GarnetDawnCharcoal);
RidgeEvergreenVellum=76804;break;case 2935:CairnMoss=BayLagoon.HollyGlenSpring(RapidIvy, global::ObsidianCanyon.EmeraldRidge(new byte[]{87, 87, 198, 70, 254, 119, 148, 24, 244, 236, 196, 27}), 0f, 0f, 0f, 0f);RidgeEvergreenVellum=58693;break;case 74436:        if (RapidIvy == null || LaurelOyster == null)
        {
            return;
        }
RidgeEvergreenVellum=2935;break;}}    }

    private void EvergreenMarbleCanyon(TMP_FontAsset font,RectTransform frame)
    {
global::UnityEngine.RectTransform OysterAzureMint = default;int LagoonValley = 41395;global::UnityEngine.RectTransform StonePalm = default;while(LagoonValley!=0){switch(LagoonValley){case 83831:StonePalm=BayLagoon.HarborRidgeOlive(frame, global::ObsidianCanyon.EmeraldRidge(new byte[]{93, 83, 223, 70, 206, 90, 158, 29, 245}), VellumTidal.NetherMeteor,
            VellumTidal.ShowerGift, 900f, 42f);LagoonValley=3686;break;case 34324:RidgeMossGlade = MeadowIvy(75,RidgeMossGlade);LagoonValley=83831;break;case 14603:        this.MagnoliaGlen = OakDune.LaurelCloverAsh(OysterAzureMint, ButterTeal.RainInvoiceHold);
LagoonValley=0;break;case 12908:OysterAzureMint=BayLagoon.HarborRidgeOlive(frame, global::ObsidianCanyon.EmeraldRidge(new byte[]{93, 83, 223, 70, 206, 84, 150, 1}), VellumTidal.NetherMeteor, VellumTidal.AccessInjury,
            VellumTidal.InteractArchHarm, VellumTidal.FasttravelInner);LagoonValley=14603;break;case 41395:RidgeMossGlade = SandLagoon(67,RidgeMossGlade);LagoonValley=77219;break;case 77219:RidgeMossGlade = JasmineOak(5,RidgeMossGlade);LagoonValley=34324;break;default:LagoonValley=0;break;case 3686:        this.GarnetRhodiumDusk = BayLagoon.ForestSpruce(StonePalm, font, "", VellumTidal.PartyTill, ButterTeal.OrchestraChase);
LagoonValley=12908;break;}}    }

    // -- input --------------------------------------------------------------

    private void DaisyAspenCardinal(int cell)
    {
RidgeMossGlade = LavenderSapphireLagoon(160,RidgeMossGlade);RidgeMossGlade = LavenderSapphireLagoon(69,RidgeMossGlade);RidgeMossGlade = JasmineOak(13,RidgeMossGlade);        if (!this.ThicketClove())
        {
            return;
        }

        this.TanagerWillowLilac = 0f;
        if (this.SleighCare< 0)
        {
int TrellisThicket = 61690;while(TrellisThicket!=0){switch(TrellisThicket){case 61690:            this.SapphireKestrelNightshade(cell);
TrellisThicket=30706;break;default:TrellisThicket=0;break;case 30706:            return;
}}        }

        if (this.SleighCare== cell)
        {
int EmeraldHickoryMaple = 42588;while(EmeraldHickoryMaple!=0){switch(EmeraldHickoryMaple){default:EmeraldHickoryMaple=0;break;case 66902:            return;
case 42588:            this.JaySlate();
EmeraldHickoryMaple=66902;break;}}        }

        if (!this.DuskCharcoalSummit(cell,this.SleighCare))
        {
            this.SapphireKestrelNightshade(cell);
            return;
        }

        this.BlossomCrestMoss(cell,this.SleighCare);
    }
    private RectTransform FinchVellum;

    private bool DuskCharcoalSummit(int second,int first)
    {
global::LagoonClover PeridotSapphireOasis = default;int BayBlue = 18362;while(BayBlue!=0){switch(BayBlue){case 18362:RidgeMossGlade = JasmineOak(136,RidgeMossGlade);BayBlue=11893;break;case 2303:PeridotSapphireOasis=this.PeonyCoalViolet.PotentialBar;BayBlue=77562;break;case 11893:RidgeMossGlade = LavenderSapphireLagoon(17,RidgeMossGlade);BayBlue=72941;break;default:BayBlue=0;break;case 77562:        return PeridotSapphireOasis.OrchardPeridotFir(PeridotSapphireOasis.StoneElderwoodSpruce(first), PeridotSapphireOasis.WalnutBasaltCedar(first), PeridotSapphireOasis.StoneElderwoodSpruce(second), PeridotSapphireOasis.WalnutBasaltCedar(second));
case 72941:RidgeMossGlade = OysterCanyonWalnut(164,RidgeMossGlade);BayBlue=2303;break;}}return default;    }

    /// <summary>The stat plate writes its own caption; this finds it so the MOVES plate can
    /// re-caption itself TIME in the daily round rather than lie.</summary>
    private TextMeshProUGUI MintTidalBurrow(RectTransform card)
    {
global::TMPro.TextMeshProUGUI[] SandSummitFrost = default;int BirchRhodiumVellum = 78986;while(BirchRhodiumVellum!=0){switch(BirchRhodiumVellum){case 78986:RidgeMossGlade = JasmineOak(237,RidgeMossGlade);BirchRhodiumVellum=92168;break;case 92168:SandSummitFrost=card.GetComponentsInChildren<TextMeshProUGUI>(true);BirchRhodiumVellum=88023;break;default:BirchRhodiumVellum=0;break;case 88023:        if (SandSummitFrost.Length < 2)
        {
            return null;
        }
BirchRhodiumVellum=38346;break;case 38346:
        return SandSummitFrost[SandSummitFrost.Length - 1];
}}return default;    }
    public static CharcoalIrisMallow FailIntegrityFusion{ get; private set; }

    private void HeatherPineSpire(int slot,bool complete,int want,int done)
    {
global::UnityEngine.RectTransform BlueSunsetOlive = default;global::TMPro.TextMeshProUGUI FinchLotus = default;global::UnityEngine.RectTransform MallowValleyRhodium = default;int DuskFoxglove = 12883;while(DuskFoxglove!=0){switch(DuskFoxglove){case 49791:        if (MallowValleyRhodium == null)
        {
            return;
        }
DuskFoxglove=16967;break;case 44832:        OnyxNettleMarble.PlumTeal(FinchLotus, want.ToString() + global::ObsidianCanyon.EmeraldRidge(new byte[]{48, 25, 139}) + want.ToString());
DuskFoxglove=16185;break;case 20875:        OakDune.PlumJadeClay(BlueSunsetOlive, 52f, ButterTeal.FrostNightshade(3));
DuskFoxglove=0;break;case 16967:BlueSunsetOlive=BayLagoon.EmberHavenRidge(MallowValleyRhodium, global::ObsidianCanyon.EmeraldRidge(new byte[]{68, 95, 200, 72}));DuskFoxglove=67003;break;case 61352:FinchLotus=this.FoxgloveIrisAmber[slot];DuskFoxglove=23818;break;case 4390:
        this.GraniteMidnightMoss[slot] = true;
DuskFoxglove=44832;break;case 12883:RidgeMossGlade = MeadowIvy(126,RidgeMossGlade);DuskFoxglove=61352;break;case 58949:        if (!complete || this.GraniteMidnightMoss[slot])
        {
            return;
        }
DuskFoxglove=4390;break;case 42679:        BlueSunsetOlive.anchoredPosition = new Vector2(-14f, 0f);
DuskFoxglove=20875;break;case 23818:        if (FinchLotus == null)
        {
            return;
        }
DuskFoxglove=37312;break;case 91703:        BlueSunsetOlive.sizeDelta = new Vector2(52f, 52f);
DuskFoxglove=42679;break;default:DuskFoxglove=0;break;case 67003:        DuneGlenDune(BlueSunsetOlive);
DuskFoxglove=91703;break;case 16185:MallowValleyRhodium=this.DuneCedar[slot];DuskFoxglove=49791;break;case 37312:
        OnyxNettleMarble.PlumTeal(FinchLotus, VellumTidal.DuskSunset(done, want));
DuskFoxglove=58949;break;}}    }

    private void LotusOliveClay()
    {
int KestrelDawn = 45864;int TrellisJadeMarble = default;while(KestrelDawn!=0){switch(KestrelDawn){case 613:TrellisJadeMarble=this.PeonyCoalViolet.NicheHammerHang.AlcoveDart;KestrelDawn=68081;break;case 99329:        if (this.FoxgloveIrisAmber == null)
        {
            return;
        }
KestrelDawn=613;break;case 62040:
        if (this.PeonyCoalViolet.NicheHammerHang.ImplyWrapHood> 0 && TrellisJadeMarble < this.FoxgloveIrisAmber.Length)
        {
            this.HeatherPineSpire(TrellisJadeMarble,this.PeonyCoalViolet.IvoryCloveEmerald(),this.PeonyCoalViolet.NicheHammerHang.ImplyWrapHood,this.PeonyCoalViolet.VellumBrook());
        }
KestrelDawn=0;break;case 55191:RidgeMossGlade = PeonyCrest(3,RidgeMossGlade);KestrelDawn=99329;break;default:KestrelDawn=0;break;case 68081:        for (int OliveZinnia = 0; OliveZinnia < TrellisJadeMarble && OliveZinnia < this.FoxgloveIrisAmber.Length; OliveZinnia++)
        {
            this.HeatherPineSpire(OliveZinnia,this.PeonyCoalViolet.DaisyRidgeQuartz(OliveZinnia),this.PeonyCoalViolet.NicheHammerHang.GuildbankKnow[OliveZinnia],this.PeonyCoalViolet.DuneRidge(OliveZinnia));
        }
KestrelDawn=62040;break;case 45864:RidgeMossGlade = MeadowIvy(218,RidgeMossGlade);KestrelDawn=55191;break;}}    }
    internal int HoneySpring;

    private void UmberHemlock(RectTransform frame)
    {
int ZinniaTundra = 70759;global::UnityEngine.RectTransform CobaltBell = default;global::UnityEngine.RectTransform CrestGroveSapphire = default;while(ZinniaTundra!=0){switch(ZinniaTundra){case 70759:RidgeMossGlade = TwilightEmerald(246,RidgeMossGlade);ZinniaTundra=98295;break;case 21829:CrestGroveSapphire=BayLagoon.HarborRidgeOlive(frame, global::ObsidianCanyon.EmeraldRidge(new byte[]{88, 95, 197, 87, 247, 115, 142}), VellumTidal.AnglerAmulet, VellumTidal.BushBuoy,
            VellumTidal.ThirdmanLorekeeper, VellumTidal.SabatonRenown);ZinniaTundra=11695;break;case 65177:        this.NightshadeHeatherMidnight = OakDune.TopazElderwoodForest(CobaltBell, VellumTidal.PlaceVanguardHot, VellumTidal.ManControl- 12f, 0, () => this.OliveBlue());
ZinniaTundra=0;break;case 11695:        this.GraniteJuniperVermilion = OakDune.BreezeOasisCoral(CrestGroveSapphire, VellumTidal.RelyTasset, VellumTidal.ManControl- 10f, 0, () => this.OpalCardinalOpal());
ZinniaTundra=2086;break;case 98295:RidgeMossGlade = PeonyCrest(50,RidgeMossGlade);ZinniaTundra=21829;break;default:ZinniaTundra=0;break;case 2086:CobaltBell=BayLagoon.HarborRidgeOlive(frame, global::ObsidianCanyon.EmeraldRidge(new byte[]{82, 67, 217, 80, 200, 93, 146, 10}), VellumTidal.VolcanoRank, VellumTidal.BushBuoy,
            VellumTidal.AttractFangPolite, VellumTidal.SabatonRenown);ZinniaTundra=65177;break;}}    }
private static int PeonyCrest(int b,int a)
{
int JuniperBasalt = default;int PeachCrimsonDusk = 25948;int MarigoldVermilionCypress = default;while(PeachCrimsonDusk!=0){switch(PeachCrimsonDusk){case 25948:JuniperBasalt=a & b & 54;PeachCrimsonDusk=29712;break;case 72820:return RidgeMossGlade & 67108863;
case 3127:RidgeMossGlade += (MarigoldVermilionCypress - JuniperBasalt) ^ RidgeMossGlade; PeachCrimsonDusk=72820;break;default:PeachCrimsonDusk=0;break;case 29712:MarigoldVermilionCypress=a | b | 34;PeachCrimsonDusk=3127;break;}}return default;}    private int SleighCare    {
        get { int ValleySpire = 90113;while(ValleySpire!=0){switch(ValleySpire){case 58448:RidgeMossGlade = TwilightEmerald(28,RidgeMossGlade);ValleySpire=64895;break;default:ValleySpire=0;break;case 90113:RidgeMossGlade = MeadowIvy(10,RidgeMossGlade);ValleySpire=58448;break;case 57174:return ShoreOpal.AutumnAmber.ContainsKey(global::ObsidianCanyon.EmeraldRidge(new byte[]{83, 82, 210, 100, 221, 123, 146, 37, 249, 251, 220, 69, 28, 39, 228, 0})) ? ShoreOpal.AutumnAmber[global::ObsidianCanyon.EmeraldRidge(new byte[]{83, 82, 210, 100, 221, 123, 146, 37, 249, 251, 220, 69, 28, 39, 228, 0})] : -1; case 64895:RidgeMossGlade = JasmineOak(118,RidgeMossGlade);ValleySpire=57174;break;}}return default;}
        set { int ElderwoodJasmineClay = 41451;while(ElderwoodJasmineClay!=0){switch(ElderwoodJasmineClay){case 91243:RidgeMossGlade = JasmineOak(67,RidgeMossGlade);ElderwoodJasmineClay=26907;break;default:ElderwoodJasmineClay=0;break;case 30897:ShoreOpal.AutumnAmber[global::ObsidianCanyon.EmeraldRidge(new byte[]{83, 82, 210, 100, 221, 123, 146, 37, 249, 251, 220, 69, 28, 39, 228, 0})] = value; ElderwoodJasmineClay=0;break;case 41451:RidgeMossGlade = MeadowIvy(111,RidgeMossGlade);ElderwoodJasmineClay=91243;break;case 26907:RidgeMossGlade = SandLagoon(145,RidgeMossGlade);ElderwoodJasmineClay=30897;break;}}}
    }

    private void PeachEvergreen()
    {
int[] EmeraldWavyBlue = default;int ForestEbony = default;int SorrelLarch = default;int WillowSilverNightshade = default;int CobaltLinden = 74543;global::LagoonClover TanagerMidnight = default;while(CobaltLinden!=0){switch(CobaltLinden){case 74543:RidgeMossGlade = OysterCanyonWalnut(104,RidgeMossGlade);CobaltLinden=68255;break;default:CobaltLinden=0;break;case 68255:RidgeMossGlade = PeonyCrest(201,RidgeMossGlade);CobaltLinden=66428;break;case 36194:SorrelLarch=(this.BeechHolly.CanyonBrambleDaisy(EmeraldWavyBlue.Length / 4)) * 4;CobaltLinden=50274;break;case 50274:WillowSilverNightshade=TanagerMidnight.HarborRidgeOlive(EmeraldWavyBlue[SorrelLarch], EmeraldWavyBlue[SorrelLarch + 1]);CobaltLinden=78475;break;case 25020:        this.StartCoroutine(this.BeechHolly.FlaxLaurelRavine(WillowSilverNightshade, ForestEbony, SkyDaisyAmber.FernPeridotSpire(1.1f)));
CobaltLinden=0;break;case 78475:ForestEbony=TanagerMidnight.HarborRidgeOlive(EmeraldWavyBlue[SorrelLarch + 2], EmeraldWavyBlue[SorrelLarch + 3]);CobaltLinden=25020;break;case 9339:TanagerMidnight=this.PeonyCoalViolet.PotentialBar;CobaltLinden=36194;break;case 6897:        if (EmeraldWavyBlue.Length < 4)
        {
            return;
        }
CobaltLinden=9339;break;case 66428:EmeraldWavyBlue=this.PeonyCoalViolet.PotentialBar.LotusMapleMidnight();CobaltLinden=6897;break;}}    }

    private System.Collections.IEnumerator DeltaShaleHemlock()
    {
RidgeMossGlade = OysterCanyonWalnut(37,RidgeMossGlade);        yield return new WaitForSecondsRealtime(SkyDaisyAmber.FernPeridotSpire(VellumTidal.LocateCruise));
        this.UmberPeach();
    }

    private void WavyRapid(ZinniaDewDelta result,int step)
    {
int GraniteElderwoodLagoon = default;global::UnityEngine.Color ElderwoodLinden = default;int MintNettle = 41321;while(MintNettle!=0){switch(MintNettle){case 19883:        this.BeechHolly.LagoonSpringJasmine(VellumTidal.BoothShow+ global::ObsidianCanyon.EmeraldRidge(new byte[]{48}) + ShoreOpal.HavenUmberMarsh(this.PeonyCoalViolet.SapphireHawthorn(step)), ElderwoodLinden);
MintNettle=0;break;case 63768:GraniteElderwoodLagoon=result.OrchardDuneBay();MintNettle=61667;break;case 27416:RidgeMossGlade = MeadowIvy(94,RidgeMossGlade);MintNettle=63768;break;case 41321:RidgeMossGlade = JasmineOak(166,RidgeMossGlade);MintNettle=27416;break;case 61667:ElderwoodLinden=GraniteElderwoodLagoon < 0 ? ButterTeal.FrostNightshade(0) : ButterTeal.FrostNightshade(GraniteElderwoodLagoon);MintNettle=19883;break;default:MintNettle=0;break;}}    }

    // -- read-outs ----------------------------------------------------------

    internal void Refresh()
    {
int CloverStone = 69140;while(CloverStone!=0){switch(CloverStone){case 41339:
        this.LotusMarbleMagnolia();
CloverStone=38633;break;case 57215:        if (this.PeonyCoalViolet == null)
        {
            return;
        }
CloverStone=41339;break;case 38633:        OnyxNettleMarble.PlumTeal(this.CanyonBreezeEvergreen, this.BurrowOasis());
CloverStone=68866;break;case 68866:        OnyxNettleMarble.PlumTeal(this.IrisWavy, ShoreOpal.HavenUmberMarsh(this.PeonyCoalViolet.SapphireHawthorn(this.PeonyCoalViolet.CirculationTeenYour)));
CloverStone=19134;break;case 48733:        if (this.NightshadeHeatherMidnight != null)
        {
            this.NightshadeHeatherMidnight.LavenderGarnetMyrtle(this.PeonyCoalViolet.LuxuryProud&& this.PeonyCoalViolet.MildRouteSuspect);
        }
CloverStone=34377;break;default:CloverStone=0;break;case 19134:        OnyxNettleMarble.PlumTeal(this.GarnetRhodiumDusk,
            VellumTidal.PlaceVanguardHot+ global::ObsidianCanyon.EmeraldRidge(new byte[]{48, 22, 139}) + VellumTidal.DuskSunset(this.PeonyCoalViolet.GraspEverfrost, VellumTidal.SimilarConstableParsley));
CloverStone=24779;break;case 24779:        OakDune.CanyonBoulderTidal(this.MagnoliaGlen, this.PeonyCoalViolet.QuitBottomProve);
CloverStone=48733;break;case 69140:RidgeMossGlade = SandLagoon(58,RidgeMossGlade);CloverStone=57215;break;case 34377:
        if (this.GraniteJuniperVermilion != null)
        {
            this.GraniteJuniperVermilion.LavenderGarnetMyrtle(this.PeonyCoalViolet.HerePedestalPlus> 0 && this.PeonyCoalViolet.MildRouteSuspect);
            this.GraniteJuniperVermilion.PlumTeal(this.PeonyCoalViolet.HerePedestalPlus> 0
                ? VellumTidal.RelyTasset+ global::ObsidianCanyon.EmeraldRidge(new byte[]{48}) + this.PeonyCoalViolet.HerePedestalPlus.ToString()
                : VellumTidal.UprightZinc);
        }
CloverStone=0;break;}}    }

    internal void BurrowCrimsonFlax()
    {
RidgeMossGlade = JasmineOak(97,RidgeMossGlade);RidgeMossGlade = SandLagoon(247,RidgeMossGlade);RidgeMossGlade = JasmineOak(136,RidgeMossGlade);        if (this.ElmMarble != null)
        {
            this.ElmMarble.Hide();
        }

        this.LichenSilverOnyx();
    }
    private PeridotSnowGlen NightshadeHeatherMidnight;
    private CharcoalPeachObsidian BeechHolly;
private void DuneGlenDune(global::UnityEngine.RectTransform mark)
{
int BasaltCairn = 41998;while(BasaltCairn!=0){switch(BasaltCairn){case 48312:    mark.pivot = new Vector2(1f, 0.5f);
BasaltCairn=0;break;case 48546:    mark.anchorMax = new Vector2(1f, 0.5f);
BasaltCairn=48312;break;default:BasaltCairn=0;break;case 41998:    mark.anchorMin = new Vector2(1f, 0.5f);
BasaltCairn=48546;break;}}}
    internal bool CedarHemlock;
    private bool[] GraniteMidnightMoss;

    internal void CloverPeony()
    {
RidgeMossGlade = PeonyCrest(52,RidgeMossGlade);        if (this.ElmMarble == null)
        {
            return;
        }

        if (this.ElmMarble.StartFramerateSupport)
        {
            this.BurrowCrimsonFlax();
            return;
        }

        this.ElmMarble.Show(VellumTidal.RideCamera, VellumTidal.AntiManualFlanks,
            new string[] { VellumTidal.BetterOnionFame, VellumTidal.SpeedHeroLater}, choice => this.ThicketMyrtle(choice));
    }
private void LichenCherry()
{
int SpruceIrisUmber = 73721;while(SpruceIrisUmber!=0){switch(SpruceIrisUmber){case 73721:    RidgeMossGlade = SandLagoon(237,RidgeMossGlade);
SpruceIrisUmber=83071;break;default:SpruceIrisUmber=0;break;case 83071:    RidgeMossGlade = PeonyCrest(143,RidgeMossGlade);
SpruceIrisUmber=73621;break;case 73621:    RidgeMossGlade = PeonyCrest(36,RidgeMossGlade);
SpruceIrisUmber=0;break;}}}
    // -- a round ------------------------------------------------------------

    private void ThymePeridot()
    {
RidgeMossGlade = TwilightEmerald(50,RidgeMossGlade);RidgeMossGlade = JasmineOak(79,RidgeMossGlade);        CairnCoralSpring ObsidianRhodiumBreeze = CairnCoralSpring.AzureTogether;
        if (ObsidianRhodiumBreeze == null)
        {
            return;
        }

        this.BurrowCrimsonFlax();
        this.HoneySpring = ObsidianRhodiumBreeze.CharterEpochJoy;
        this.PeonyCoalViolet = ObsidianRhodiumBreeze.GymRegista            ? JayLavender.ElderwoodCairn(SkyDaisyAmber.MarigoldVellumWillow())
            : JayLavender.Build(this.HoneySpring, ObsidianRhodiumBreeze.PreferJaguar);
        this.FlaxAshPeach();
        this.ForestSage();
        this.IvoryMidnight();
        this.LichenSilverOnyx();
        this.StartCoroutine(BayLagoon.DewValley(BayLagoon.HemlockFrostTopaz(this.gameObject), SkyDaisyAmber.FernPeridotSpire(VellumTidal.ExciteBulkThunderclap)));
    }

    internal void JaySlate()
    {
RidgeMossGlade = LavenderSapphireLagoon(218,RidgeMossGlade);RidgeMossGlade = LavenderSapphireLagoon(244,RidgeMossGlade);RidgeMossGlade = JasmineOak(78,RidgeMossGlade);        this.SleighCare= -1;
        this.BeechHolly.BlueElderwood(-1);
        OnyxNettleMarble.PlumTeal(this.LagoonJasmine, VellumTidal.PressingVery);
    }

    // -- ticks --------------------------------------------------------------

    /// <summary>The daily clock, repainted only when the whole second changes: a read-out
    /// that rewrites itself every frame is a screen that never settles.</summary>
    private void RhodiumMeadow()
    {
int CherryBell = default;int OpalHarbor = 56543;while(OpalHarbor!=0){switch(OpalHarbor){case 81556:CherryBell=Mathf.CeilToInt(this.PeonyCoalViolet.RansomnoteArea);OpalHarbor=39301;break;case 79807:
        if (this.ElmMarble != null && this.ElmMarble.StartFramerateSupport)
        {
            return;
        }
OpalHarbor=11313;break;case 83868:        this.ElderwoodVine();
OpalHarbor=0;break;default:OpalHarbor=0;break;case 90150:        if (this.PeonyCoalViolet == null || !this.PeonyCoalViolet.HeartSaintShop|| !this.PeonyCoalViolet.MildRouteSuspect|| this.CoralAsh)
        {
            return;
        }
OpalHarbor=79807;break;case 11313:
        this.PeonyCoalViolet.RhodiumMeadow(Time.unscaledDeltaTime);
OpalHarbor=81556;break;case 56543:RidgeMossGlade = PeonyCrest(162,RidgeMossGlade);OpalHarbor=38004;break;case 15917:
        this.PeonyCoalViolet.SkyEmberHemlock();
OpalHarbor=83868;break;case 483:
        if (this.PeonyCoalViolet.RansomnoteArea> 0f)
        {
            return;
        }
OpalHarbor=15917;break;case 38004:RidgeMossGlade = LavenderSapphireLagoon(170,RidgeMossGlade);OpalHarbor=90150;break;case 39301:        if (CherryBell != this.LilacGlen)
        {
            this.LilacGlen = CherryBell;
            this.LotusMarbleMagnolia();
        }
OpalHarbor=483;break;}}    }
    private TextMeshProUGUI[] FoxgloveIrisAmber;

    // -- the recipe strip ---------------------------------------------------

    private void IvoryMidnight()
    {
RidgeMossGlade = TwilightEmerald(110,RidgeMossGlade);RidgeMossGlade = SandLagoon(128,RidgeMossGlade);RidgeMossGlade = SandLagoon(177,RidgeMossGlade);        if (this.RavineThymeElderwood == null)
        {
            return;
        }

        ShoreOpal.ClayRavine(this.RavineThymeElderwood);
        int SummitButter = this.PeonyCoalViolet.NicheHammerHang.AlcoveDart;
        bool DaisyAshCharcoal = this.PeonyCoalViolet.NicheHammerHang.ImplyWrapHood> 0;
        int FinchFlax = SummitButter + (DaisyAshCharcoal ? 1 : 0);
        this.FoxgloveIrisAmber = new TextMeshProUGUI[FinchFlax];
        this.DuneCedar = new RectTransform[FinchFlax];
        this.GraniteMidnightMoss = new bool[FinchFlax];

        if (FinchFlax <= 1)
        {
            this.SapphireEvergreenBark();
            return;
        }

        float JasminePalm = VellumTidal.ChiselVultureMite- 40f;
        float LaurelCoral = (JasminePalm - ShoreOpal.MarigoldHeather * (FinchFlax - 1)) / FinchFlax;
        float EvergreenSavannaSavanna = -(FinchFlax - 1) * (LaurelCoral + ShoreOpal.MarigoldHeather) * 0.5f;
        for (int BrookTanagerCrimson = 0; BrookTanagerCrimson < SummitButter; BrookTanagerCrimson++)
        {
            RectTransform VioletCypress = BayLagoon.SeasideMeadowLinden(this.RavineThymeElderwood, global::ObsidianCanyon.EmeraldRidge(new byte[]{83, 94, 194, 83}) + BrookTanagerCrimson.ToString(),
                EvergreenSavannaSavanna + (LaurelCoral + ShoreOpal.MarigoldHeather) * BrookTanagerCrimson, 0f, LaurelCoral, VellumTidal.CragArrowhead- 34f);
            this.HarborElmSunset(this.PeonyCoalViolet.NicheHammerHang.InventoryHeathen[BrookTanagerCrimson],VioletCypress,false,LaurelCoral,BrookTanagerCrimson);
        }

        if (DaisyAshCharcoal)
        {
            RectTransform RidgeShaleJay = BayLagoon.SeasideMeadowLinden(this.RavineThymeElderwood, global::ObsidianCanyon.EmeraldRidge(new byte[]{83, 94, 194, 83, 239, 111, 133, 6, 224}),
                EvergreenSavannaSavanna + (LaurelCoral + ShoreOpal.MarigoldHeather) * (FinchFlax - 1), 0f, LaurelCoral, VellumTidal.CragArrowhead- 34f);
            this.HarborElmSunset(-1,RidgeShaleJay,true,LaurelCoral,FinchFlax - 1);
        }

        this.LotusOliveClay();
    }

    private string BurrowOasis()
    {
int AmberSky = 51189;while(AmberSky!=0){switch(AmberSky){case 45819:RidgeMossGlade = LavenderSapphireLagoon(244,RidgeMossGlade);AmberSky=43288;break;case 51189:RidgeMossGlade = OysterCanyonWalnut(15,RidgeMossGlade);AmberSky=45819;break;case 43288:        if (this.PeonyCoalViolet.HeartSaintShop)
        {
            return VellumTidal.RecipeDiscover;
        }
AmberSky=74193;break;case 74193:
        return VellumTidal.TundraBeech(this.HoneySpring) + global::ObsidianCanyon.EmeraldRidge(new byte[]{48, 27, 139}) + this.PeonyCoalViolet.NicheHammerHang.SlateTanager();
default:AmberSky=0;break;}}return default;    }

    /// <summary>
    /// The cascade, driven one grid operation at a time so each one can be watched. It is the
    /// SAME four calls in the same order that the solver drives with the animation taken out,
    /// so a patch the forge measured is a patch this loop can finish.
    /// </summary>
    private System.Collections.IEnumerator SpringOnyx()
    {
RidgeMossGlade = LavenderSapphireLagoon(30,RidgeMossGlade);RidgeMossGlade = MeadowIvy(186,RidgeMossGlade);        float SandPlum = SkyDaisyAmber.FernPeridotSpire(VellumTidal.SecretGlasscannonMenu* 6f);
        float BasaltEbony = SkyDaisyAmber.FernPeridotSpire(VellumTidal.NaveValuable);
        LagoonClover SorrelDuneClover = this.PeonyCoalViolet.PotentialBar;
        int CherryPlumRosewood = 0;
        for (int HavenJasmine = 0; HavenJasmine < 64; HavenJasmine++)
        {
            bool[] OliveBlueCove = SorrelDuneClover.GlenWavy();
            if (OliveBlueCove == null)
            {
                break;
            }

            CherryPlumRosewood = CherryPlumRosewood + 1;
            ZinniaDewDelta GladeEmeraldOak = SorrelDuneClover.CardinalBirchOasis(OliveBlueCove);
            this.PeonyCoalViolet.CoralBay(GladeEmeraldOak, CherryPlumRosewood);
            if (CherryPlumRosewood >= 2)
            {
                this.WavyRapid(GladeEmeraldOak,CherryPlumRosewood);
            }

            yield return this.BeechHolly.GarnetCoralJade(OliveBlueCove, BasaltEbony);
            int[] FoxglovePrairieAspen = SorrelDuneClover.CopperFinchHolly();
            SorrelDuneClover.OrchidRosewood(this.PeonyCoalViolet.BandwidthCommonAudit);
            yield return this.BeechHolly.ElderwoodSpruce(FoxglovePrairieAspen, SandPlum);
            this.Refresh();
            this.LotusOliveClay();
        }

        int BellSpireNettle = this.PeonyCoalViolet.ServeShelfGroom;
        this.PeonyCoalViolet.SpireCypress();
        if (this.PeonyCoalViolet.ServeShelfGroom!= BellSpireNettle)
        {
            this.BeechHolly.Rebuild();
            OnyxNettleMarble.PlumTeal(this.LagoonJasmine, global::ObsidianCanyon.EmeraldRidge(new byte[]{94, 121, 139, 119, 238, 87, 179, 54, 195, 190, 231, 46, 42, 26, 167, 70, 112, 178, 227, 22, 124, 36, 210, 103, 176, 25, 234, 200, 204, 77, 83, 146, 66, 100, 238, 103}));
        }
    }

    // -- keys ---------------------------------------------------------------

    internal void OpalCardinalOpal()
    {
int CardinalViolet = 86687;while(CardinalViolet!=0){switch(CardinalViolet){case 21197:
        this.TanagerWillowLilac = 0f;
CardinalViolet=94469;break;default:CardinalViolet=0;break;case 4669:        this.PeachEvergreen();
CardinalViolet=0;break;case 69178:        if (!this.ThicketClove() || !this.PeonyCoalViolet.OakCanyon())
        {
            return;
        }
CardinalViolet=21197;break;case 86687:RidgeMossGlade = SandLagoon(106,RidgeMossGlade);CardinalViolet=69178;break;case 94469:        this.Refresh();
CardinalViolet=4669;break;}}    }

    private void OnEnable()
    {
int HickoryOpalSage = 78388;while(HickoryOpalSage!=0){switch(HickoryOpalSage){case 13910:        this.RhodiumHarborBeech();
HickoryOpalSage=91765;break;case 91765:        this.ThymePeridot();
HickoryOpalSage=0;break;default:HickoryOpalSage=0;break;case 78388:RidgeMossGlade = OysterCanyonWalnut(147,RidgeMossGlade);HickoryOpalSage=19071;break;case 19071:        this.CobaltLotus();
HickoryOpalSage=13910;break;}}    }
    private Image MagnoliaGlen;

    private void MarbleHawthorn(RectTransform frame)
    {
int RhodiumBoulderSilver = 78800;global::UnityEngine.RectTransform RapidCobalt = default;while(RhodiumBoulderSilver!=0){switch(RhodiumBoulderSilver){default:RhodiumBoulderSilver=0;break;case 37588:RidgeMossGlade = JasmineOak(213,RidgeMossGlade);RhodiumBoulderSilver=52698;break;case 52698:RapidCobalt=BayLagoon.HarborRidgeOlive(frame, global::ObsidianCanyon.EmeraldRidge(new byte[]{66, 83, 200, 74, 204, 115, 164, 7, 226, 247, 219}), VellumTidal.NetherMeteor, VellumTidal.RouteFrostmourneVisual,
            VellumTidal.ChiselVultureMite, VellumTidal.CragArrowhead);RhodiumBoulderSilver=30412;break;case 78800:RidgeMossGlade = PeonyCrest(202,RidgeMossGlade);RhodiumBoulderSilver=37588;break;case 30412:        this.RavineThymeElderwood = ShoreOpal.DewDewBirch(RapidCobalt, ButterTeal.RaceTakaNecklace);
RhodiumBoulderSilver=0;break;}}    }
    private int LilacGlen = -1;
    private TextMeshProUGUI LagoonJasmine;
}
