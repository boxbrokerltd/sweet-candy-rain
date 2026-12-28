using UnityEngine;
using UnityEngine.UI;
using TMPro;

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
public sealed class DecreeOption : MonoBehaviour
{
private static int TideMoss(int b,int a)
{
var LavenderRavine = a; var IvyWalnutElm = b + 8; LavenderRavine ^= IvyWalnutElm >> 1; IvyWalnutElm += LavenderRavine & 36; RidgeMossGlade = LavenderRavine + IvyWalnutElm; return RidgeMossGlade;
}
    // -- the shell ----------------------------------------------------------

    private void EnsureBuilt()
    {
int SpruceVioletFrost = 99005;while(SpruceVioletFrost!=0){switch(SpruceVioletFrost){case 99005:RidgeMossGlade = IvoryBasin(22,RidgeMossGlade);SpruceVioletFrost=72472;break;default:SpruceVioletFrost=0;break;case 56282:
        this.CedarHemlock = true;
SpruceVioletFrost=6477;break;case 6477:        this.BuildShell();
SpruceVioletFrost=0;break;case 72472:        if (this.CedarHemlock)
        {
            return;
        }
SpruceVioletFrost=56282;break;}}    }

    private void Pick(int cell)
    {
int BrookAzure = 68050;while(BrookAzure!=0){switch(BrookAzure){default:BrookAzure=0;break;case 44878:        CactusFullbackAnchor.SetText(this.LagoonJasmine, GrimdarkGildArmory.AggroBrewBeat);
BrookAzure=0;break;case 19025:RidgeMossGlade = DuneCliffEmber(59,RidgeMossGlade);BrookAzure=88921;break;case 68050:RidgeMossGlade = DuneCliffEmber(113,RidgeMossGlade);BrookAzure=19025;break;case 88921:        this.SleighCare= cell;
BrookAzure=10158;break;case 10158:        this.BeechHolly.ShowPick(cell);
BrookAzure=44878;break;}}    }
    private RectTransform RavineThymeElderwood;
    private TextMeshProUGUI GarnetRhodiumDusk;
    private bool CoralAsh;

    private bool Accepting()
    {
RidgeMossGlade = FableSage(202,RidgeMossGlade);RidgeMossGlade = BirchNord(239,RidgeMossGlade);        if (this.CoralAsh || this.PeonyCoalViolet == null || !this.PeonyCoalViolet.MildRouteSuspect)
        {
            return false;
        }

        return this.ElmMarble == null || !this.ElmMarble.StartFramerateSupport;
    }
    private float TanagerWillowLilac;

    private void BuildHud(RectTransform frame)
    {
int StoneBlue = 85491;global::UnityEngine.RectTransform OakCloveLilac = default;global::UnityEngine.RectTransform RhodiumOpalVine = default;global::UnityEngine.RectTransform DeltaCoal = default;while(StoneBlue!=0){switch(StoneBlue){case 70452:OakCloveLilac=PedestalHornpipe.At(frame, global::MethaneChronicle.DcxP(new byte[]{88, 67, 207, 112, 200, 119, 133, 0}), 890f, GrimdarkGildArmory.TonightDareSauce,
            GrimdarkGildArmory.GutPotato, GrimdarkGildArmory.DoctorQuite);StoneBlue=92885;break;default:StoneBlue=0;break;case 85491:RidgeMossGlade = IvoryBasin(117,RidgeMossGlade);StoneBlue=83852;break;case 73874:        this.EbonyPrairieOpal = LearnEqual.StatCard(RhodiumOpalVine, GrimdarkGildArmory.VestStairThus, global::MethaneChronicle.DcxP(new byte[]{32}), StoppageCinderPanther.DropWords(0));
StoneBlue=15133;break;case 83852:RhodiumOpalVine=PedestalHornpipe.At(frame, global::MethaneChronicle.DcxP(new byte[]{88, 67, 207, 110, 211, 96, 146, 0}), 190f, GrimdarkGildArmory.TonightDareSauce,
            GrimdarkGildArmory.GutPotato, GrimdarkGildArmory.DoctorQuite);StoneBlue=73874;break;case 15133:        this.BarkBreeze = this.CaptionOf(RhodiumOpalVine);
StoneBlue=47432;break;case 47432:DeltaCoal=PedestalHornpipe.At(frame, global::MethaneChronicle.DcxP(new byte[]{88, 67, 207, 96, 212, 119, 158, 29}), GrimdarkGildArmory.NetherMeteor, GrimdarkGildArmory.TonightDareSauce,
            GrimdarkGildArmory.GutPotato, GrimdarkGildArmory.DoctorQuite);StoneBlue=3057;break;case 3057:        this.IrisWavy = LearnEqual.StatCard(DeltaCoal, GrimdarkGildArmory.BoothShow, global::MethaneChronicle.DcxP(new byte[]{104, 7, 133, 19, 140}), StoppageCinderPanther.DropWords(2));
StoneBlue=70452;break;case 92885:        LearnEqual.StatCard(OakCloveLilac, GrimdarkGildArmory.VoidwalkerIron, LongswordMordantSpine.StarsLeft().ToString(), StoppageCinderPanther.DropWords(1));
StoneBlue=0;break;}}    }
    private TextMeshProUGUI IrisWavy;
private static int RidgeMossGlade;

[global::System.Diagnostics.Conditional("B_LOGS")]
private void _pg_b_logs_c21eblrp()
{
int GladeOrchard = 26160;while(GladeOrchard!=0){switch(GladeOrchard){case 24509:    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 68, 196, 86, 210, 114, 170, 83, 224, 255, 223, 8, 4, 115}) + this.HoneySpring + global::MethaneChronicle.DcxP(new byte[]{48, 69, 206, 70, 216, 43}) + this.PeonyCoalViolet.SunflowerUniformKitchen+ global::MethaneChronicle.DcxP(new byte[]{48, 84, 222, 71, 219, 115, 131, 78}) + this.PeonyCoalViolet.NicheHammerHang.PressureEmote+ global::MethaneChronicle.DcxP(new byte[]{48, 80, 202, 79, 208, 116, 150, 16, 251, 163}) + this.PeonyCoalViolet.NicheHammerHang.SteerPortSuper);
    }
GladeOrchard=0;break;case 26160:RidgeMossGlade = FableSage(170,RidgeMossGlade);GladeOrchard=84451;break;case 84451:RidgeMossGlade = TideMoss(204,RidgeMossGlade);GladeOrchard=45725;break;default:GladeOrchard=0;break;case 45725:RidgeMossGlade = FableSage(7,RidgeMossGlade);GladeOrchard=24509;break;}}}

    private void AnswerPause(int choice)
    {
int BellSageHoney = 18415;global::WoodLocust FinchHarborBreeze = default;while(BellSageHoney!=0){switch(BellSageHoney){default:BellSageHoney=0;break;case 18415:RidgeMossGlade = DuneCliffEmber(121,RidgeMossGlade);BellSageHoney=95753;break;case 97918:        if (FinchHarborBreeze == null)
        {
            return;
        }
BellSageHoney=88251;break;case 89896:        this.CloseCard();
BellSageHoney=68024;break;case 88251:
        if (choice == 1)
        {
            FinchHarborBreeze.OpenHowTo();
            return;
        }
BellSageHoney=37782;break;case 68024:FinchHarborBreeze=WoodLocust.AzureTogether;BellSageHoney=97918;break;case 37782:
        if (choice == 2)
        {
            FinchHarborBreeze.OpenMenu();
        }
BellSageHoney=0;break;case 95753:RidgeMossGlade = KelpTide(204,RidgeMossGlade);BellSageHoney=89896;break;}}    }

    /// <summary>
    /// The bed is mounted into the design column, and a fresh column is opened for it on
    /// every round so the previous round's tiles cannot survive into this one. Building UI
    /// under a parent that is not there is never acceptable, so the frame is rebuilt rather
    /// than assumed.
    /// </summary>
    private RectTransform FindFrame()
    {
RidgeMossGlade = IvoryBasin(21,RidgeMossGlade);RidgeMossGlade = IvoryBasin(94,RidgeMossGlade);        RectTransform OysterQuartz = this.transform as RectTransform;
        if (OysterQuartz == null)
        {
            return null;
        }

        // The previous round's column is held in a field rather than looked up by name:
        // obfuscation renames scene objects, and a lookup by name would come back empty in
        // the shipped build and quietly stack one bed on top of another.
        if (this.FinchVellum != null)
        {
int ElmDuskButter = 20205;global::RecoverFolk TealCharcoal = default;while(ElmDuskButter!=0){switch(ElmDuskButter){case 58234:            if (TealCharcoal != null)
            {
                TealCharcoal.UnregisterUnder(this.FinchVellum);
            }
ElmDuskButter=24237;break;case 20205:TealCharcoal=RecoverFolk.RequireTennis;ElmDuskButter=58234;break;case 59710:            Object.Destroy(this.FinchVellum.gameObject);
ElmDuskButter=0;break;case 24237:
            this.FinchVellum.gameObject.SetActive(false);
ElmDuskButter=59710;break;default:ElmDuskButter=0;break;}}        }

        this.FinchVellum = PedestalHornpipe.Frame(OysterQuartz);
        this.FinchVellum.SetSiblingIndex(2);
        return this.FinchVellum;
    }

    private void Update()
    {
int AutumnNettleAutumn = 92198;while(AutumnNettleAutumn!=0){switch(AutumnNettleAutumn){case 10933:        this.TickClock();
AutumnNettleAutumn=35995;break;default:AutumnNettleAutumn=0;break;case 92198:RidgeMossGlade = FableSage(78,RidgeMossGlade);AutumnNettleAutumn=10933;break;case 35995:        this.TickIdle();
AutumnNettleAutumn=0;break;}}    }

    private void BuildTopBar(WalkoverBeamStyle art,RectTransform frame,TMP_FontAsset font)
    {
global::UnityEngine.RectTransform SlateCoalPalm = default;global::UnityEngine.RectTransform SkyAutumn = default;int BurrowMallow = 57280;global::UnityEngine.RectTransform HavenGrove = default;while(BurrowMallow!=0){switch(BurrowMallow){case 72808:        LearnEqual.IconKey(SkyAutumn, art.BronzePelt, 0, () => this.HandleHome());
BurrowMallow=96424;break;case 96424:SlateCoalPalm=PedestalHornpipe.At(frame, global::MethaneChronicle.DcxP(new byte[]{64, 87, 222, 80, 217, 93, 146, 10}), GrimdarkGildArmory.SirRam, GrimdarkGildArmory.NothingMagpie,
            GrimdarkGildArmory.SteepMakerCandle, GrimdarkGildArmory.SteepMakerCandle);BurrowMallow=28548;break;case 8889:RidgeMossGlade = IvoryBasin(180,RidgeMossGlade);BurrowMallow=84014;break;case 94791:        this.CanyonBreezeEvergreen = PedestalHornpipe.Label(HavenGrove, font, "", GrimdarkGildArmory.FrustumScarfHalftime+ 4f, StoppageCinderPanther.OccasionWingerLicense);
BurrowMallow=0;break;case 57280:RidgeMossGlade = DuneCliffEmber(193,RidgeMossGlade);BurrowMallow=8889;break;case 61129:HavenGrove=PedestalHornpipe.At(frame, global::MethaneChronicle.DcxP(new byte[]{66, 89, 222, 77, 216, 66, 158, 7, 252, 251}), GrimdarkGildArmory.NetherMeteor, GrimdarkGildArmory.NothingMagpie,
            540f, 70f);BurrowMallow=94791;break;default:BurrowMallow=0;break;case 84014:SkyAutumn=PedestalHornpipe.At(frame, global::MethaneChronicle.DcxP(new byte[]{88, 89, 198, 70, 247, 115, 142}), GrimdarkGildArmory.JawCirculation, GrimdarkGildArmory.NothingMagpie,
            GrimdarkGildArmory.SteepMakerCandle, GrimdarkGildArmory.SteepMakerCandle);BurrowMallow=72808;break;case 28548:        LearnEqual.IconKey(SlateCoalPalm, art.SignalSnowShame, 0, () => this.HandlePause());
BurrowMallow=61129;break;}}    }

    /// <summary>One line of recipe gets one WIDE chip rather than a lone narrow one beside
    /// empty space, which reads as a row that failed to draw.</summary>
    private void BuildWideChip()
    {
RidgeMossGlade = DuneCliffEmber(208,RidgeMossGlade);        float CopperWalnut = GrimdarkGildArmory.ChiselVultureMite- 60f;
        RectTransform SorrelJayCypress = PedestalHornpipe.Local(this.RavineThymeElderwood, global::MethaneChronicle.DcxP(new byte[]{83, 94, 194, 83, 140}), 0f, 0f, CopperWalnut, GrimdarkGildArmory.CragArrowhead- 34f);
        this.DressChip(this.PeonyCoalViolet.NicheHammerHang.InventoryHeathen[0],SorrelJayCypress,false,CopperWalnut,0);
        this.PaintChips();
    }

    /// <summary>
    /// The one funnel back to play. Every path that finishes something - a trade, a refused
    /// trade, a burst, a card closing, a round ending - ends here, so the input lock cannot
    /// be left on by a path that forgot about it.
    /// </summary>
    private void GoIdle()
    {
RidgeMossGlade = IvoryBasin(119,RidgeMossGlade);RidgeMossGlade = QuartzGlen(127,RidgeMossGlade);        this.CoralAsh = false;
        this.SleighCare= -1;
        this.TanagerWillowLilac = 0f;
        if (this.BeechHolly != null)
        {
            this.BeechHolly.ShowPick(-1);
        }

        this.Refresh();
    }
private static int IvoryBasin(int b,int a)
{
var ThymeStoneForest = a; if ((b & 42) != 0) ThymeStoneForest = (ThymeStoneForest + 33) ^ RidgeMossGlade; else ThymeStoneForest = (ThymeStoneForest - 33) ^ b; RidgeMossGlade = ThymeStoneForest; return ThymeStoneForest + 42;
}
    private TextMeshProUGUI EbonyPrairieOpal;

    private void FinishTurn()
    {
int NightshadeStone = 53403;while(NightshadeStone!=0){switch(NightshadeStone){case 96739:
        this.StartCoroutine(this.RunEnding());
NightshadeStone=0;break;case 47452:        this.Refresh();
NightshadeStone=64366;break;case 54170:        this.PeonyCoalViolet.Settle();
NightshadeStone=47452;break;default:NightshadeStone=0;break;case 40707:        if (this.PeonyCoalViolet.MildRouteSuspect)
        {
            this.GoIdle();
            return;
        }
NightshadeStone=96739;break;case 53403:_yh4n8n9xl2();NightshadeStone=54170;break;case 64366:        this.PaintChips();
NightshadeStone=40707;break;}}    }

    private void HandlePause()
    {
int SorrelBeechCharcoal = 25125;while(SorrelBeechCharcoal!=0){switch(SorrelBeechCharcoal){default:SorrelBeechCharcoal=0;break;case 25125:RidgeMossGlade = FableSage(111,RidgeMossGlade);SorrelBeechCharcoal=63745;break;case 63745:        if (this.ElmMarble == null || this.ElmMarble.StartFramerateSupport)
        {
            return;
        }
SorrelBeechCharcoal=46319;break;case 46319:
        this.ElmMarble.Show(GrimdarkGildArmory.DependItself, GrimdarkGildArmory.OurDraft,
            new string[] { GrimdarkGildArmory.GuitarInput, GrimdarkGildArmory.PioneerSoon, GrimdarkGildArmory.MeltCooldown},
            choice => this.AnswerPause(choice));
SorrelBeechCharcoal=0;break;}}    }
    private ElectSanity ElmMarble;
private static int BirchNord(int b,int a)
{
var SorrelDelta = (a > b ? a - b : b - a) + 15; RidgeMossGlade = (RidgeMossGlade ^ SorrelDelta) + (b & 38); return RidgeMossGlade;
}
    private void LogRound()
    {
int DewMarigold = 46021;while(DewMarigold!=0){switch(DewMarigold){case 56222:        {
            _pg_b_logs_c21eblrp();
        }
DewMarigold=0;break;default:DewMarigold=0;break;case 46021:RidgeMossGlade = DuneCliffEmber(100,RidgeMossGlade);DewMarigold=3565;break;case 3565:RidgeMossGlade = KelpTide(75,RidgeMossGlade);DewMarigold=56222;break;}}    }

    private System.Collections.IEnumerator RunBurst()
    {
RidgeMossGlade = TideMoss(193,RidgeMossGlade);        int[] PineQuartz = this.PeonyCoalViolet.BurstTargets();
        this.BeechHolly.Splash(PineQuartz);
        bool[] GraniteBrookElm = new bool[this.PeonyCoalViolet.PotentialBar.SadGladius];
        SeriousMaintankBarrow ClayAspenBirch = this.PeonyCoalViolet.ApplyBurst(PineQuartz);
        for (int ZinniaSnow = 0; ZinniaSnow < PineQuartz.Length; ZinniaSnow++)
        {
            if (PineQuartz[ZinniaSnow] >= 0)
            {
                GraniteBrookElm[PineQuartz[ZinniaSnow]] = true;
            }
        }

        CactusFullbackAnchor.SetText(this.LagoonJasmine,
            GrimdarkGildArmory.PlaceVanguardHot+ global::MethaneChronicle.DcxP(new byte[]{48, 122, 226, 101, 232, 83, 179, 83}) + ClayAspenBirch.WaxsealChain.ToString() + global::MethaneChronicle.DcxP(new byte[]{48, 101, 242, 113, 233, 70, 215, 63, 209, 199, 238, 57, 63}));
        yield return this.BeechHolly.Pop(GraniteBrookElm, LongswordMordantSpine.Motion(GrimdarkGildArmory.NaveValuable));
        int[] LotusShoreBrook = this.PeonyCoalViolet.PotentialBar.Collapse();
        this.PeonyCoalViolet.PotentialBar.Refill(this.PeonyCoalViolet.BandwidthCommonAudit);
        yield return this.BeechHolly.Fall(LotusShoreBrook, LongswordMordantSpine.Motion(GrimdarkGildArmory.SecretGlasscannonMenu* 6f));
        yield return this.RunCascades();
        this.FinishTurn();
    }

    private void HandleDrag(RectTransform to,RectTransform from)
    {
RidgeMossGlade = KelpTide(102,RidgeMossGlade);RidgeMossGlade = KelpTide(179,RidgeMossGlade);RidgeMossGlade = IvoryBasin(63,RidgeMossGlade);        if (!this.Accepting() || this.BeechHolly == null)
        {
            return;
        }

        int FinchBay = this.BeechHolly.CellOf(from);
        int WillowMallow = this.BeechHolly.CellOf(to);
        if (FinchBay < 0 || WillowMallow < 0 || !this.Neighbours(WillowMallow,FinchBay))
        {
            return;
        }

        this.TanagerWillowLilac = 0f;
        this.TryTrade(WillowMallow,FinchBay);
    }

    private void HandleHome()
    {
RidgeMossGlade = KelpTide(43,RidgeMossGlade);        this.HandleBack();
    }

    private void BuildHint(TMP_FontAsset font,RectTransform frame)
    {
global::UnityEngine.RectTransform CloverFoxgloveLaurel = default;int SlateEmberCairn = 63420;while(SlateEmberCairn!=0){switch(SlateEmberCairn){case 63420:RidgeMossGlade = DuneCliffEmber(83,RidgeMossGlade);SlateEmberCairn=5673;break;case 5673:RidgeMossGlade = BirchNord(226,RidgeMossGlade);SlateEmberCairn=3896;break;default:SlateEmberCairn=0;break;case 3896:CloverFoxgloveLaurel=PedestalHornpipe.At(frame, global::MethaneChronicle.DcxP(new byte[]{88, 95, 197, 87, 236, 127, 155, 31}), GrimdarkGildArmory.NetherMeteor, GrimdarkGildArmory.AimbotFund, 1000f, 64f);SlateEmberCairn=62118;break;case 36397:        this.LagoonJasmine = PedestalHornpipe.Caption(CloverFoxgloveLaurel, font, GrimdarkGildArmory.PressingVery, GrimdarkGildArmory.PartyTill, StoppageCinderPanther.OccasionWingerLicense, 20f);
SlateEmberCairn=0;break;case 62118:        PedestalHornpipe.Plate(CloverFoxgloveLaurel, LearnEqual.PlateSprite(), StoppageCinderPanther.WithAlpha(StoppageCinderPanther.HagPlatoon, 0.92f), 30f);
SlateEmberCairn=36397;break;}}    }
    private ProtectThrough GraniteJuniperVermilion;

    private void RefreshMoves()
    {
RidgeMossGlade = QuartzGlen(160,RidgeMossGlade);RidgeMossGlade = QuartzGlen(102,RidgeMossGlade);        if (this.PeonyCoalViolet.HeartSaintShop)
        {
int PrairieThicket = 99370;while(PrairieThicket!=0){switch(PrairieThicket){case 99370:            CactusFullbackAnchor.SetText(this.BarkBreeze, GrimdarkGildArmory.ProverbCopyCaptain);
PrairieThicket=7351;break;default:PrairieThicket=0;break;case 46714:            return;
case 7351:            CactusFullbackAnchor.SetText(this.EbonyPrairieOpal, GrimdarkGildArmory.Clock(Mathf.CeilToInt(this.PeonyCoalViolet.RansomnoteArea)));
PrairieThicket=14306;break;case 14306:            CactusFullbackAnchor.SetColour(this.EbonyPrairieOpal, this.PeonyCoalViolet.RansomnoteArea<= 15f
                ? StoppageCinderPanther.DropWords(0) : StoppageCinderPanther.DropWords(4));
PrairieThicket=46714;break;}}        }

        CactusFullbackAnchor.SetText(this.BarkBreeze, GrimdarkGildArmory.VestStairThus);
        CactusFullbackAnchor.SetText(this.EbonyPrairieOpal, this.PeonyCoalViolet.SheepSimilarPassphrase.ToString());
        CactusFullbackAnchor.SetColour(this.EbonyPrairieOpal, this.PeonyCoalViolet.SheepSimilarPassphrase<= 5
            ? StoppageCinderPanther.DropWords(0) : StoppageCinderPanther.OccasionWingerLicense);
    }
private static int DuneCliffEmber(int b,int a)
{
int HarborBurrowFir = 3891;int OpalUmber = default;int OakMagnolia = default;while(HarborBurrowFir!=0){switch(HarborBurrowFir){case 81165:return OakMagnolia;
case 83950:RidgeMossGlade = OakMagnolia + OpalUmber; HarborBurrowFir=81165;break;default:HarborBurrowFir=0;break;case 60476:OakMagnolia=(OpalUmber * 59) ^ RidgeMossGlade;HarborBurrowFir=83950;break;case 3891:OpalUmber=(a % 17) + (b % 19) + 39;HarborBurrowFir=60476;break;}}return default;}
    private void AnswerLeave(int choice)
    {
global::WoodLocust MyrtleMarshSapphire = default;int SapphireCairnSpire = 38637;while(SapphireCairnSpire!=0){switch(SapphireCairnSpire){case 45260:        if (MyrtleMarshSapphire != null)
        {
            MyrtleMarshSapphire.OpenMenu();
        }
SapphireCairnSpire=0;break;case 91121:MyrtleMarshSapphire=WoodLocust.AzureTogether;SapphireCairnSpire=45260;break;case 19507:RidgeMossGlade = BirchNord(16,RidgeMossGlade);SapphireCairnSpire=69667;break;case 66792:        if (choice == 0)
        {
            return;
        }
SapphireCairnSpire=91121;break;case 69667:        this.CloseCard();
SapphireCairnSpire=66792;break;case 38637:RidgeMossGlade = IvoryBasin(153,RidgeMossGlade);SapphireCairnSpire=19507;break;default:SapphireCairnSpire=0;break;}}    }

    private PineSphere PeonyCoalViolet;
private static int FableSage(int b,int a)
{
int AutumnLavender = default;int BlossomMidnightEmber = 77094;int CoalBoulder = default;while(BlossomMidnightEmber!=0){switch(BlossomMidnightEmber){case 61271:CoalBoulder=b | 14;BlossomMidnightEmber=55976;break;case 55976:RidgeMossGlade = (RidgeMossGlade + AutumnLavender) ^ CoalBoulder; BlossomMidnightEmber=57820;break;default:BlossomMidnightEmber=0;break;case 57820:return RidgeMossGlade - AutumnLavender;
case 77094:AutumnLavender=~a ^ 7;BlossomMidnightEmber=61271;break;}}return default;}
    // -- the round loop -----------------------------------------------------

    private System.Collections.IEnumerator RunTrade(int second,int first)
    {
RidgeMossGlade = KelpTide(109,RidgeMossGlade);        float OrchidHoneyVine = LongswordMordantSpine.Motion(GrimdarkGildArmory.StandardLemonNimble);
        WearAerie CopperHollyMagnolia = this.PeonyCoalViolet.PotentialBar;
        bool FernPeridotMarigold = CopperHollyMagnolia.LegalSwap(CopperHollyMagnolia.ColOf(first), CopperHollyMagnolia.RowOf(first), CopperHollyMagnolia.ColOf(second), CopperHollyMagnolia.RowOf(second));
        yield return this.BeechHolly.Trade(first, second, OrchidHoneyVine);

        if (!FernPeridotMarigold)
        {
            CactusFullbackAnchor.SetText(this.LagoonJasmine, global::MethaneChronicle.DcxP(new byte[]{68, 126, 234, 119, 156, 66, 165, 50, 212, 219, 139, 38, 45, 5, 194, 56, 112, 168, 228, 115, 16, 47, 217, 102, 176, 99, 139, 207, 190, 71, 39, 154, 94, 121, 255, 107, 249, 68}));
            yield return this.BeechHolly.Trade(first, second, OrchidHoneyVine);
            this.GoIdle();
            yield break;
        }

        CopperHollyMagnolia.Swap(CopperHollyMagnolia.ColOf(first), CopperHollyMagnolia.RowOf(first), CopperHollyMagnolia.ColOf(second), CopperHollyMagnolia.RowOf(second));
        this.PeonyCoalViolet.SpendMove();
        this.Refresh();
        yield return this.RunCascades();
        this.FinishTurn();
    }

    private void OnDisable()
    {
int MarshButter = 41627;while(MarshButter!=0){switch(MarshButter){case 41627:RidgeMossGlade = FableSage(179,RidgeMossGlade);MarshButter=1962;break;case 1962:RidgeMossGlade = FableSage(26,RidgeMossGlade);MarshButter=44820;break;case 55895:        this.ReleaseDrag();
MarshButter=0;break;default:MarshButter=0;break;case 44820:        this.DropInstance();
MarshButter=55895;break;}}    }

    /// <summary>
    /// After a long silence one legal trade pulses, ONCE, and then the screen is still again.
    /// The wait is deliberately longer than any gap in the review walk: a repaint that fires
    /// between two capture steps makes the probe wait for a screen that has already settled.
    /// </summary>
    private void TickIdle()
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
FernBeechVellum=31975;break;case 97606:CloveSummitPrairie=LongswordMordantSpine.HintDelay();FernBeechVellum=61818;break;case 63695:        if (!this.Accepting() || this.BeechHolly == null)
        {
            return;
        }
FernBeechVellum=97606;break;default:FernBeechVellum=0;break;case 58087:RidgeMossGlade = IvoryBasin(185,RidgeMossGlade);FernBeechVellum=63695;break;case 31975:        this.PulseLegal();
FernBeechVellum=0;break;}}    }

    private void TryTrade(int second,int first)
    {
RidgeMossGlade = QuartzGlen(167,RidgeMossGlade);        this.CoralAsh = true;
        this.SleighCare= -1;
        this.BeechHolly.ShowPick(-1);
        this.StartCoroutine(this.RunTrade(second,first));
    }
    private RectTransform[] DuneCedar;
private static int KelpTide(int b,int a)
{
var DuskWillowBramble = a & 1023; var CairnSummitCobalt = b & 1023; var OrchardVineCoal = (DuskWillowBramble * 19) ^ (CairnSummitCobalt * 43); RidgeMossGlade += OrchardVineCoal >> 2; return RidgeMossGlade ^ OrchardVineCoal;
}    private TextMeshProUGUI BarkBreeze;

    private void EndRound()
    {
RidgeMossGlade = KelpTide(176,RidgeMossGlade);        WoodLocust GladeIvyClove = WoodLocust.AzureTogether;
        if (GladeIvyClove == null)
        {
            return;
        }

        GladeIvyClove.RecordRun(this.PeonyCoalViolet, this.HoneySpring);
        this.GoIdle();
        GladeIvyClove.OpenResult();
    }

    /// <summary>
    /// One recipe chip. Its seat and its count label are kept in arrays indexed by slot:
    /// obfuscation renames every scene object, so a chip found again by name would be found
    /// again by nothing at all in the shipped build, and the strip would stop counting.
    /// </summary>
    private void DressChip(int kind,RectTransform seat,bool syrup,float width,int slot)
    {
RidgeMossGlade = DuneCliffEmber(88,RidgeMossGlade);        Color LagoonSilverOasis = syrup ? StoppageCinderPanther.BallistaExpertUse: StoppageCinderPanther.Drop(kind);
        Color VellumGlen = syrup ? StoppageCinderPanther.Deepened(StoppageCinderPanther.BallistaExpertUse, 0.55f) : StoppageCinderPanther.DropWords(kind);
        WalkoverBeamStyle OliveMallow = WalkoverBeamStyle.RipInverted;
        float VineHoneyEvergreen = seat.sizeDelta.y;
        PedestalHornpipe.Plate(seat, LearnEqual.PlateSprite(), StoppageCinderPanther.WithAlpha(LagoonSilverOasis, 0.2f), LearnEqual.BannerFashionClockwork);
        RectTransform PeridotGlade = PedestalHornpipe.Node(seat, global::MethaneChronicle.DcxP(new byte[]{82, 87, 207, 68, 217}));

        float LagoonCopper = VineHoneyEvergreen - 26f;
        PeridotGlade.anchorMin = new Vector2(0f, 0.5f);
        PeridotGlade.anchorMax = new Vector2(0f, 0.5f);
        PeridotGlade.pivot = new Vector2(0f, 0.5f);
        PeridotGlade.sizeDelta = new Vector2(LagoonCopper, LagoonCopper);
        PeridotGlade.anchoredPosition = new Vector2(14f, 0f);
        if (syrup)
        {
            PedestalHornpipe.Plate(PeridotGlade, LearnEqual.PlateSprite(), StoppageCinderPanther.BallistaExpertUse, LagoonCopper * 0.35f);
        }
        else
        {
            Sprite SunsetVineSpring = OliveMallow == null ? null : OliveMallow.Drop(kind);
            Image GladeNightshade = PedestalHornpipe.Picture(PeridotGlade, SunsetVineSpring, Color.white);
            if (SunsetVineSpring == null)
            {
                GladeNightshade.enabled = false;
                LearnEqual.DrawShape(PeridotGlade, kind, LagoonCopper * 0.8f, LagoonSilverOasis);
            }
        }

        float JadeAutumnPine = 14f + LagoonCopper + 16f;
        RectTransform HickoryClay = PedestalHornpipe.Node(seat, global::MethaneChronicle.DcxP(new byte[]{83, 89, 222, 77, 200}));
        HickoryClay.anchorMin = new Vector2(0f, 0.5f);
        HickoryClay.anchorMax = new Vector2(0f, 0.5f);
        HickoryClay.pivot = new Vector2(0f, 0.5f);
        HickoryClay.sizeDelta = new Vector2(Mathf.Max(70f, width - JadeAutumnPine - 16f), VineHoneyEvergreen - 20f);
        HickoryClay.anchoredPosition = new Vector2(JadeAutumnPine, 0f);
        TextMeshProUGUI LagoonSlateSnow = PedestalHornpipe.Label(HickoryClay, OliveMallow == null ? null : OliveMallow.ThunderboltFierce, "", GrimdarkGildArmory.MeatNicheEye- 8f, VellumGlen);
        CactusFullbackAnchor.Align(LagoonSlateSnow, TextAlignmentOptions.Left);
        this.DuneCedar[slot] = seat;
        this.FoxgloveIrisAmber[slot] = LagoonSlateSnow;
    }

    private void ReleaseDrag()
    {
global::WoodLocust MeadowCedarFoxglove = default;global::RecoverFolk GarnetBrookForest = default;int PalmBlue = 99390;while(PalmBlue!=0){switch(PalmBlue){case 89174:RidgeMossGlade = QuartzGlen(144,RidgeMossGlade);PalmBlue=75810;break;case 26170:MeadowCedarFoxglove=WoodLocust.AzureTogether;PalmBlue=82519;break;case 82519:        if (MeadowCedarFoxglove != null)
        {
            MeadowCedarFoxglove.FireflySpectatorDuo= null;
        }
PalmBlue=0;break;default:PalmBlue=0;break;case 72393:        if (GarnetBrookForest != null)
        {
            GarnetBrookForest.SorcererBrand= null;
        }
PalmBlue=26170;break;case 75810:GarnetBrookForest=RecoverFolk.RequireTennis;PalmBlue=72393;break;case 99390:RidgeMossGlade = IvoryBasin(236,RidgeMossGlade);PalmBlue=89174;break;}}    }
    private TextMeshProUGUI CanyonBreezeEvergreen;

    private void MountBoard()
    {
RidgeMossGlade = KelpTide(14,RidgeMossGlade);RidgeMossGlade = KelpTide(80,RidgeMossGlade);        RectTransform LotusTopazSorrel = this.FindFrame();
        if (LotusTopazSorrel == null)
        {
            return;
        }

        this.BeechHolly = new TakaFoamReceipt().Init(LotusTopazSorrel, this.PeonyCoalViolet, index => this.HandleTap(index));
        RecoverFolk CypressObsidian = RecoverFolk.RequireTennis;
        if (CypressObsidian != null)
        {
            CypressObsidian.SorcererBrand= (from, to) => this.HandleDrag(to,from);
        }

        WoodLocust SpireSandMyrtle = WoodLocust.AzureTogether;
        if (SpireSandMyrtle != null)
        {
            SpireSandMyrtle.FireflySpectatorDuo= () => this.HandleBack();
        }
    }

    private void BindInstance()
    {
int SnowPrairieCrimson = 33568;while(SnowPrairieCrimson!=0){switch(SnowPrairieCrimson){default:SnowPrairieCrimson=0;break;case 33568:RidgeMossGlade = TideMoss(155,RidgeMossGlade);SnowPrairieCrimson=63175;break;case 63175:FailIntegrityFusion= this;
SnowPrairieCrimson=0;break;}}    }

    private void HandleBurst()
    {
int BeechTwilight = 16380;while(BeechTwilight!=0){switch(BeechTwilight){case 47527:        if (!this.Accepting() || !this.PeonyCoalViolet.LuxuryProud)
        {
            return;
        }
BeechTwilight=59399;break;case 16380:RidgeMossGlade = KelpTide(70,RidgeMossGlade);BeechTwilight=49110;break;case 9566:RidgeMossGlade = FableSage(214,RidgeMossGlade);BeechTwilight=47527;break;case 55477:        this.StartCoroutine(this.RunBurst());
BeechTwilight=0;break;case 59399:
        this.CoralAsh = true;
BeechTwilight=74667;break;case 49110:RidgeMossGlade = QuartzGlen(77,RidgeMossGlade);BeechTwilight=9566;break;case 74667:        this.TanagerWillowLilac = 0f;
BeechTwilight=55477;break;default:BeechTwilight=0;break;}}    }

    private void DropInstance()
    {
int TanagerStone = 92481;while(TanagerStone!=0){switch(TanagerStone){case 87108:RidgeMossGlade = FableSage(91,RidgeMossGlade);TanagerStone=71008;break;case 71008:        if (ReferenceEquals(FailIntegrityFusion, this))
        {
FailIntegrityFusion= null;
        }
TanagerStone=0;break;default:TanagerStone=0;break;case 92481:RidgeMossGlade = BirchNord(31,RidgeMossGlade);TanagerStone=87108;break;}}    }

    private void BuildShell()
    {
global::UnityEngine.RectTransform CairnMoss = default;global::WalkoverBeamStyle LaurelOyster = default;int RidgeEvergreenVellum = 64299;global::UnityEngine.RectTransform MossEmerald = default;global::TMPro.TMP_FontAsset GladeJasmineLaurel = default;global::UnityEngine.RectTransform RapidIvy = default;global::UnityEngine.RectTransform GarnetDawnCharcoal = default;while(RidgeEvergreenVellum!=0){switch(RidgeEvergreenVellum){case 11591:RidgeMossGlade = IvoryBasin(222,RidgeMossGlade);RidgeEvergreenVellum=67869;break;case 64299:RidgeMossGlade = TideMoss(174,RidgeMossGlade);RidgeEvergreenVellum=11591;break;case 67869:RapidIvy=this.transform as RectTransform;RidgeEvergreenVellum=24168;break;case 69887:        this.ElmMarble = new ElectSanity().Init(RapidIvy as RectTransform);
RidgeEvergreenVellum=0;break;case 16074:MossEmerald=PedestalHornpipe.Stretch(RapidIvy, global::MethaneChronicle.DcxP(new byte[]{87, 87, 198, 70, 235, 119, 132, 27}), 0f, 0f, 0f, 0f);RidgeEvergreenVellum=87188;break;case 87188:        PedestalHornpipe.Fill(MossEmerald, StoppageCinderPanther.WithAlpha(StoppageCinderPanther.ExhibitLagoon, 0.62f));
RidgeEvergreenVellum=62067;break;case 42161:        this.BuildHud(GarnetDawnCharcoal);
RidgeEvergreenVellum=102;break;case 24168:LaurelOyster=WalkoverBeamStyle.RipInverted;RidgeEvergreenVellum=74436;break;case 58693:        PedestalHornpipe.Backdrop(CairnMoss, LaurelOyster.CircleSafeguardOrchestra, Color.white);
RidgeEvergreenVellum=16074;break;case 99920:        this.BuildActions(GarnetDawnCharcoal);
RidgeEvergreenVellum=69887;break;default:RidgeEvergreenVellum=0;break;case 62067:GarnetDawnCharcoal=PedestalHornpipe.Frame(RapidIvy);RidgeEvergreenVellum=27235;break;case 74229:
        this.BuildTopBar(LaurelOyster,GarnetDawnCharcoal,GladeJasmineLaurel);
RidgeEvergreenVellum=42161;break;case 27235:GladeJasmineLaurel=LaurelOyster.ThunderboltFierce;RidgeEvergreenVellum=74229;break;case 76804:        this.BuildMeter(GladeJasmineLaurel,GarnetDawnCharcoal);
RidgeEvergreenVellum=99920;break;case 102:        this.BuildStrip(GarnetDawnCharcoal);
RidgeEvergreenVellum=49225;break;case 49225:        this.BuildHint(GladeJasmineLaurel,GarnetDawnCharcoal);
RidgeEvergreenVellum=76804;break;case 2935:CairnMoss=PedestalHornpipe.Stretch(RapidIvy, global::MethaneChronicle.DcxP(new byte[]{87, 87, 198, 70, 254, 119, 148, 24, 244, 236, 196, 27}), 0f, 0f, 0f, 0f);RidgeEvergreenVellum=58693;break;case 74436:        if (RapidIvy == null || LaurelOyster == null)
        {
            return;
        }
RidgeEvergreenVellum=2935;break;}}    }

    private void BuildMeter(TMP_FontAsset font,RectTransform frame)
    {
global::UnityEngine.RectTransform OysterAzureMint = default;int LagoonValley = 41395;global::UnityEngine.RectTransform StonePalm = default;while(LagoonValley!=0){switch(LagoonValley){case 83831:StonePalm=PedestalHornpipe.At(frame, global::MethaneChronicle.DcxP(new byte[]{93, 83, 223, 70, 206, 90, 158, 29, 245}), GrimdarkGildArmory.NetherMeteor,
            GrimdarkGildArmory.ShowerGift, 900f, 42f);LagoonValley=3686;break;case 34324:RidgeMossGlade = IvoryBasin(75,RidgeMossGlade);LagoonValley=83831;break;case 14603:        this.MagnoliaGlen = LearnEqual.Bar(OysterAzureMint, StoppageCinderPanther.RainInvoiceHold);
LagoonValley=0;break;case 12908:OysterAzureMint=PedestalHornpipe.At(frame, global::MethaneChronicle.DcxP(new byte[]{93, 83, 223, 70, 206, 84, 150, 1}), GrimdarkGildArmory.NetherMeteor, GrimdarkGildArmory.AccessInjury,
            GrimdarkGildArmory.InteractArchHarm, GrimdarkGildArmory.FasttravelInner);LagoonValley=14603;break;case 41395:RidgeMossGlade = BirchNord(67,RidgeMossGlade);LagoonValley=77219;break;case 77219:RidgeMossGlade = DuneCliffEmber(5,RidgeMossGlade);LagoonValley=34324;break;default:LagoonValley=0;break;case 3686:        this.GarnetRhodiumDusk = PedestalHornpipe.Label(StonePalm, font, "", GrimdarkGildArmory.PartyTill, StoppageCinderPanther.OrchestraChase);
LagoonValley=12908;break;}}    }

    // -- input --------------------------------------------------------------

    private void HandleTap(int cell)
    {
RidgeMossGlade = TideMoss(160,RidgeMossGlade);RidgeMossGlade = TideMoss(69,RidgeMossGlade);RidgeMossGlade = DuneCliffEmber(13,RidgeMossGlade);        if (!this.Accepting())
        {
            return;
        }

        this.TanagerWillowLilac = 0f;
        if (this.SleighCare< 0)
        {
int TrellisThicket = 61690;while(TrellisThicket!=0){switch(TrellisThicket){case 61690:            this.Pick(cell);
TrellisThicket=30706;break;default:TrellisThicket=0;break;case 30706:            return;
}}        }

        if (this.SleighCare== cell)
        {
int EmeraldHickoryMaple = 42588;while(EmeraldHickoryMaple!=0){switch(EmeraldHickoryMaple){default:EmeraldHickoryMaple=0;break;case 66902:            return;
case 42588:            this.Drop();
EmeraldHickoryMaple=66902;break;}}        }

        if (!this.Neighbours(cell,this.SleighCare))
        {
            this.Pick(cell);
            return;
        }

        this.TryTrade(cell,this.SleighCare);
    }
    private RectTransform FinchVellum;

    private bool Neighbours(int second,int first)
    {
global::WearAerie PeridotSapphireOasis = default;int BayBlue = 18362;while(BayBlue!=0){switch(BayBlue){case 18362:RidgeMossGlade = DuneCliffEmber(136,RidgeMossGlade);BayBlue=11893;break;case 2303:PeridotSapphireOasis=this.PeonyCoalViolet.PotentialBar;BayBlue=77562;break;case 11893:RidgeMossGlade = TideMoss(17,RidgeMossGlade);BayBlue=72941;break;default:BayBlue=0;break;case 77562:        return PeridotSapphireOasis.Adjacent(PeridotSapphireOasis.ColOf(first), PeridotSapphireOasis.RowOf(first), PeridotSapphireOasis.ColOf(second), PeridotSapphireOasis.RowOf(second));
case 72941:RidgeMossGlade = FableSage(164,RidgeMossGlade);BayBlue=2303;break;}}return default;    }

    /// <summary>The stat plate writes its own caption; this finds it so the MOVES plate can
    /// re-caption itself TIME in the daily round rather than lie.</summary>
    private TextMeshProUGUI CaptionOf(RectTransform card)
    {
global::TMPro.TextMeshProUGUI[] SandSummitFrost = default;int BirchRhodiumVellum = 78986;while(BirchRhodiumVellum!=0){switch(BirchRhodiumVellum){case 78986:RidgeMossGlade = DuneCliffEmber(237,RidgeMossGlade);BirchRhodiumVellum=92168;break;case 92168:SandSummitFrost=card.GetComponentsInChildren<TextMeshProUGUI>(true);BirchRhodiumVellum=88023;break;default:BirchRhodiumVellum=0;break;case 88023:        if (SandSummitFrost.Length < 2)
        {
            return null;
        }
BirchRhodiumVellum=38346;break;case 38346:
        return SandSummitFrost[SandSummitFrost.Length - 1];
}}return default;    }
    public static DecreeOption FailIntegrityFusion{ get; private set; }

    private void PaintChip(int slot,bool complete,int want,int done)
    {
global::UnityEngine.RectTransform BlueSunsetOlive = default;global::TMPro.TextMeshProUGUI FinchLotus = default;global::UnityEngine.RectTransform MallowValleyRhodium = default;int DuskFoxglove = 12883;while(DuskFoxglove!=0){switch(DuskFoxglove){case 49791:        if (MallowValleyRhodium == null)
        {
            return;
        }
DuskFoxglove=16967;break;case 44832:        CactusFullbackAnchor.SetText(FinchLotus, want.ToString() + global::MethaneChronicle.DcxP(new byte[]{48, 25, 139}) + want.ToString());
DuskFoxglove=16185;break;case 20875:        LearnEqual.DrawTick(BlueSunsetOlive, 52f, StoppageCinderPanther.DropWords(3));
DuskFoxglove=0;break;case 16967:BlueSunsetOlive=PedestalHornpipe.Node(MallowValleyRhodium, global::MethaneChronicle.DcxP(new byte[]{68, 95, 200, 72}));DuskFoxglove=67003;break;case 61352:FinchLotus=this.FoxgloveIrisAmber[slot];DuskFoxglove=23818;break;case 4390:
        this.GraniteMidnightMoss[slot] = true;
DuskFoxglove=44832;break;case 12883:RidgeMossGlade = IvoryBasin(126,RidgeMossGlade);DuskFoxglove=61352;break;case 58949:        if (!complete || this.GraniteMidnightMoss[slot])
        {
            return;
        }
DuskFoxglove=4390;break;case 42679:        BlueSunsetOlive.anchoredPosition = new Vector2(-14f, 0f);
DuskFoxglove=20875;break;case 23818:        if (FinchLotus == null)
        {
            return;
        }
DuskFoxglove=37312;break;case 91703:        BlueSunsetOlive.sizeDelta = new Vector2(52f, 52f);
DuskFoxglove=42679;break;default:DuskFoxglove=0;break;case 67003:        _klv8etjaq2(BlueSunsetOlive);
DuskFoxglove=91703;break;case 16185:MallowValleyRhodium=this.DuneCedar[slot];DuskFoxglove=49791;break;case 37312:
        CactusFullbackAnchor.SetText(FinchLotus, GrimdarkGildArmory.OutOf(done, want));
DuskFoxglove=58949;break;}}    }

    private void PaintChips()
    {
int KestrelDawn = 45864;int TrellisJadeMarble = default;while(KestrelDawn!=0){switch(KestrelDawn){case 613:TrellisJadeMarble=this.PeonyCoalViolet.NicheHammerHang.AlcoveDart;KestrelDawn=68081;break;case 99329:        if (this.FoxgloveIrisAmber == null)
        {
            return;
        }
KestrelDawn=613;break;case 62040:
        if (this.PeonyCoalViolet.NicheHammerHang.ImplyWrapHood> 0 && TrellisJadeMarble < this.FoxgloveIrisAmber.Length)
        {
            this.PaintChip(TrellisJadeMarble,this.PeonyCoalViolet.SyrupMet(),this.PeonyCoalViolet.NicheHammerHang.ImplyWrapHood,this.PeonyCoalViolet.SyrupDone());
        }
KestrelDawn=0;break;case 55191:RidgeMossGlade = QuartzGlen(3,RidgeMossGlade);KestrelDawn=99329;break;default:KestrelDawn=0;break;case 68081:        for (int OliveZinnia = 0; OliveZinnia < TrellisJadeMarble && OliveZinnia < this.FoxgloveIrisAmber.Length; OliveZinnia++)
        {
            this.PaintChip(OliveZinnia,this.PeonyCoalViolet.GoalMet(OliveZinnia),this.PeonyCoalViolet.NicheHammerHang.GuildbankKnow[OliveZinnia],this.PeonyCoalViolet.GoalDone(OliveZinnia));
        }
KestrelDawn=62040;break;case 45864:RidgeMossGlade = IvoryBasin(218,RidgeMossGlade);KestrelDawn=55191;break;}}    }
    private int HoneySpring;

    private void BuildActions(RectTransform frame)
    {
int ZinniaTundra = 70759;global::UnityEngine.RectTransform CobaltBell = default;global::UnityEngine.RectTransform CrestGroveSapphire = default;while(ZinniaTundra!=0){switch(ZinniaTundra){case 70759:RidgeMossGlade = KelpTide(246,RidgeMossGlade);ZinniaTundra=98295;break;case 21829:CrestGroveSapphire=PedestalHornpipe.At(frame, global::MethaneChronicle.DcxP(new byte[]{88, 95, 197, 87, 247, 115, 142}), GrimdarkGildArmory.AnglerAmulet, GrimdarkGildArmory.BushBuoy,
            GrimdarkGildArmory.ThirdmanLorekeeper, GrimdarkGildArmory.SabatonRenown);ZinniaTundra=11695;break;case 65177:        this.NightshadeHeatherMidnight = LearnEqual.Blossom(CobaltBell, GrimdarkGildArmory.PlaceVanguardHot, GrimdarkGildArmory.ManControl- 12f, 0, () => this.HandleBurst());
ZinniaTundra=0;break;case 11695:        this.GraniteJuniperVermilion = LearnEqual.Sugar(CrestGroveSapphire, GrimdarkGildArmory.RelyTasset, GrimdarkGildArmory.ManControl- 10f, 0, () => this.HandleHint());
ZinniaTundra=2086;break;case 98295:RidgeMossGlade = QuartzGlen(50,RidgeMossGlade);ZinniaTundra=21829;break;default:ZinniaTundra=0;break;case 2086:CobaltBell=PedestalHornpipe.At(frame, global::MethaneChronicle.DcxP(new byte[]{82, 67, 217, 80, 200, 93, 146, 10}), GrimdarkGildArmory.VolcanoRank, GrimdarkGildArmory.BushBuoy,
            GrimdarkGildArmory.AttractFangPolite, GrimdarkGildArmory.SabatonRenown);ZinniaTundra=65177;break;}}    }
private static int QuartzGlen(int b,int a)
{
int JuniperBasalt = default;int PeachCrimsonDusk = 25948;int MarigoldVermilionCypress = default;while(PeachCrimsonDusk!=0){switch(PeachCrimsonDusk){case 25948:JuniperBasalt=a & b & 54;PeachCrimsonDusk=29712;break;case 72820:return RidgeMossGlade & 67108863;
case 3127:RidgeMossGlade += (MarigoldVermilionCypress - JuniperBasalt) ^ RidgeMossGlade; PeachCrimsonDusk=72820;break;default:PeachCrimsonDusk=0;break;case 29712:MarigoldVermilionCypress=a | b | 34;PeachCrimsonDusk=3127;break;}}return default;}    private int SleighCare    {
        get { int ValleySpire = 90113;while(ValleySpire!=0){switch(ValleySpire){case 58448:RidgeMossGlade = KelpTide(28,RidgeMossGlade);ValleySpire=64895;break;default:ValleySpire=0;break;case 90113:RidgeMossGlade = IvoryBasin(10,RidgeMossGlade);ValleySpire=58448;break;case 57174:return CredentialHero.AutumnAmber.ContainsKey(global::MethaneChronicle.DcxP(new byte[]{83, 82, 210, 100, 221, 123, 146, 37, 249, 251, 220, 69, 28, 39, 228, 0})) ? CredentialHero.AutumnAmber[global::MethaneChronicle.DcxP(new byte[]{83, 82, 210, 100, 221, 123, 146, 37, 249, 251, 220, 69, 28, 39, 228, 0})] : -1; case 64895:RidgeMossGlade = DuneCliffEmber(118,RidgeMossGlade);ValleySpire=57174;break;}}return default;}
        set { int ElderwoodJasmineClay = 41451;while(ElderwoodJasmineClay!=0){switch(ElderwoodJasmineClay){case 91243:RidgeMossGlade = DuneCliffEmber(67,RidgeMossGlade);ElderwoodJasmineClay=26907;break;default:ElderwoodJasmineClay=0;break;case 30897:CredentialHero.AutumnAmber[global::MethaneChronicle.DcxP(new byte[]{83, 82, 210, 100, 221, 123, 146, 37, 249, 251, 220, 69, 28, 39, 228, 0})] = value; ElderwoodJasmineClay=0;break;case 41451:RidgeMossGlade = IvoryBasin(111,RidgeMossGlade);ElderwoodJasmineClay=91243;break;case 26907:RidgeMossGlade = BirchNord(145,RidgeMossGlade);ElderwoodJasmineClay=30897;break;}}}
    }

    private void PulseLegal()
    {
int[] EmeraldWavyBlue = default;int ForestEbony = default;int SorrelLarch = default;int WillowSilverNightshade = default;int CobaltLinden = 74543;global::WearAerie TanagerMidnight = default;while(CobaltLinden!=0){switch(CobaltLinden){case 74543:RidgeMossGlade = FableSage(104,RidgeMossGlade);CobaltLinden=68255;break;default:CobaltLinden=0;break;case 68255:RidgeMossGlade = QuartzGlen(201,RidgeMossGlade);CobaltLinden=66428;break;case 36194:SorrelLarch=(this.BeechHolly.Flair(EmeraldWavyBlue.Length / 4)) * 4;CobaltLinden=50274;break;case 50274:WillowSilverNightshade=TanagerMidnight.At(EmeraldWavyBlue[SorrelLarch], EmeraldWavyBlue[SorrelLarch + 1]);CobaltLinden=78475;break;case 25020:        this.StartCoroutine(this.BeechHolly.Flash(WillowSilverNightshade, ForestEbony, LongswordMordantSpine.Motion(1.1f)));
CobaltLinden=0;break;case 78475:ForestEbony=TanagerMidnight.At(EmeraldWavyBlue[SorrelLarch + 2], EmeraldWavyBlue[SorrelLarch + 3]);CobaltLinden=25020;break;case 9339:TanagerMidnight=this.PeonyCoalViolet.PotentialBar;CobaltLinden=36194;break;case 6897:        if (EmeraldWavyBlue.Length < 4)
        {
            return;
        }
CobaltLinden=9339;break;case 66428:EmeraldWavyBlue=this.PeonyCoalViolet.PotentialBar.LegalSwaps();CobaltLinden=6897;break;}}    }

    private System.Collections.IEnumerator RunEnding()
    {
RidgeMossGlade = FableSage(37,RidgeMossGlade);        yield return new WaitForSecondsRealtime(LongswordMordantSpine.Motion(GrimdarkGildArmory.LocateCruise));
        this.EndRound();
    }

    private void CallChain(SeriousMaintankBarrow result,int step)
    {
int GraniteElderwoodLagoon = default;global::UnityEngine.Color ElderwoodLinden = default;int MintNettle = 41321;while(MintNettle!=0){switch(MintNettle){case 19883:        this.BeechHolly.CallOut(GrimdarkGildArmory.BoothShow+ global::MethaneChronicle.DcxP(new byte[]{48}) + CredentialHero._lkm_Multiplier(this.PeonyCoalViolet.ChainHundredths(step)), ElderwoodLinden);
MintNettle=0;break;case 63768:GraniteElderwoodLagoon=result.DominantKind();MintNettle=61667;break;case 27416:RidgeMossGlade = IvoryBasin(94,RidgeMossGlade);MintNettle=63768;break;case 41321:RidgeMossGlade = DuneCliffEmber(166,RidgeMossGlade);MintNettle=27416;break;case 61667:ElderwoodLinden=GraniteElderwoodLagoon < 0 ? StoppageCinderPanther.DropWords(0) : StoppageCinderPanther.DropWords(GraniteElderwoodLagoon);MintNettle=19883;break;default:MintNettle=0;break;}}    }

    // -- read-outs ----------------------------------------------------------

    private void Refresh()
    {
int CloverStone = 69140;while(CloverStone!=0){switch(CloverStone){case 41339:
        this.RefreshMoves();
CloverStone=38633;break;case 57215:        if (this.PeonyCoalViolet == null)
        {
            return;
        }
CloverStone=41339;break;case 38633:        CactusFullbackAnchor.SetText(this.CanyonBreezeEvergreen, this.RoundTitle());
CloverStone=68866;break;case 68866:        CactusFullbackAnchor.SetText(this.IrisWavy, CredentialHero._lkm_Multiplier(this.PeonyCoalViolet.ChainHundredths(this.PeonyCoalViolet.CirculationTeenYour)));
CloverStone=19134;break;case 48733:        if (this.NightshadeHeatherMidnight != null)
        {
            this.NightshadeHeatherMidnight.SetUsable(this.PeonyCoalViolet.LuxuryProud&& this.PeonyCoalViolet.MildRouteSuspect);
        }
CloverStone=34377;break;default:CloverStone=0;break;case 19134:        CactusFullbackAnchor.SetText(this.GarnetRhodiumDusk,
            GrimdarkGildArmory.PlaceVanguardHot+ global::MethaneChronicle.DcxP(new byte[]{48, 22, 139}) + GrimdarkGildArmory.OutOf(this.PeonyCoalViolet.GraspEverfrost, GrimdarkGildArmory.SimilarConstableParsley));
CloverStone=24779;break;case 24779:        LearnEqual.SetBar(this.MagnoliaGlen, this.PeonyCoalViolet.QuitBottomProve);
CloverStone=48733;break;case 69140:RidgeMossGlade = BirchNord(58,RidgeMossGlade);CloverStone=57215;break;case 34377:
        if (this.GraniteJuniperVermilion != null)
        {
            this.GraniteJuniperVermilion.SetUsable(this.PeonyCoalViolet.HerePedestalPlus> 0 && this.PeonyCoalViolet.MildRouteSuspect);
            this.GraniteJuniperVermilion.SetText(this.PeonyCoalViolet.HerePedestalPlus> 0
                ? GrimdarkGildArmory.RelyTasset+ global::MethaneChronicle.DcxP(new byte[]{48}) + this.PeonyCoalViolet.HerePedestalPlus.ToString()
                : GrimdarkGildArmory.UprightZinc);
        }
CloverStone=0;break;}}    }

    private void CloseCard()
    {
RidgeMossGlade = DuneCliffEmber(97,RidgeMossGlade);RidgeMossGlade = BirchNord(247,RidgeMossGlade);RidgeMossGlade = DuneCliffEmber(136,RidgeMossGlade);        if (this.ElmMarble != null)
        {
            this.ElmMarble.Hide();
        }

        this.GoIdle();
    }
    private ProtectThrough NightshadeHeatherMidnight;
    private TakaFoamReceipt BeechHolly;
private void _klv8etjaq2(global::UnityEngine.RectTransform mark)
{
int BasaltCairn = 41998;while(BasaltCairn!=0){switch(BasaltCairn){case 48312:    mark.pivot = new Vector2(1f, 0.5f);
BasaltCairn=0;break;case 48546:    mark.anchorMax = new Vector2(1f, 0.5f);
BasaltCairn=48312;break;default:BasaltCairn=0;break;case 41998:    mark.anchorMin = new Vector2(1f, 0.5f);
BasaltCairn=48546;break;}}}
    private bool CedarHemlock;
    private bool[] GraniteMidnightMoss;

    private void HandleBack()
    {
RidgeMossGlade = QuartzGlen(52,RidgeMossGlade);        if (this.ElmMarble == null)
        {
            return;
        }

        if (this.ElmMarble.StartFramerateSupport)
        {
            this.CloseCard();
            return;
        }

        this.ElmMarble.Show(GrimdarkGildArmory.RideCamera, GrimdarkGildArmory.AntiManualFlanks,
            new string[] { GrimdarkGildArmory.BetterOnionFame, GrimdarkGildArmory.SpeedHeroLater}, choice => this.AnswerLeave(choice));
    }
private void _yh4n8n9xl2()
{
int SpruceIrisUmber = 73721;while(SpruceIrisUmber!=0){switch(SpruceIrisUmber){case 73721:    RidgeMossGlade = BirchNord(237,RidgeMossGlade);
SpruceIrisUmber=83071;break;default:SpruceIrisUmber=0;break;case 83071:    RidgeMossGlade = QuartzGlen(143,RidgeMossGlade);
SpruceIrisUmber=73621;break;case 73621:    RidgeMossGlade = QuartzGlen(36,RidgeMossGlade);
SpruceIrisUmber=0;break;}}}
    // -- a round ------------------------------------------------------------

    private void StartRound()
    {
RidgeMossGlade = KelpTide(50,RidgeMossGlade);RidgeMossGlade = DuneCliffEmber(79,RidgeMossGlade);        WoodLocust ObsidianRhodiumBreeze = WoodLocust.AzureTogether;
        if (ObsidianRhodiumBreeze == null)
        {
            return;
        }

        this.CloseCard();
        this.HoneySpring = ObsidianRhodiumBreeze.CharterEpochJoy;
        this.PeonyCoalViolet = ObsidianRhodiumBreeze.GymRegista            ? FulltimePoppy.Daily(LongswordMordantSpine.DayIndex())
            : FulltimePoppy.Build(this.HoneySpring, ObsidianRhodiumBreeze.PreferJaguar);
        this.LogRound();
        this.MountBoard();
        this.BuildChips();
        this.GoIdle();
        this.StartCoroutine(PedestalHornpipe.FadeIn(PedestalHornpipe.Group(this.gameObject), LongswordMordantSpine.Motion(GrimdarkGildArmory.ExciteBulkThunderclap)));
    }

    private void Drop()
    {
RidgeMossGlade = TideMoss(218,RidgeMossGlade);RidgeMossGlade = TideMoss(244,RidgeMossGlade);RidgeMossGlade = DuneCliffEmber(78,RidgeMossGlade);        this.SleighCare= -1;
        this.BeechHolly.ShowPick(-1);
        CactusFullbackAnchor.SetText(this.LagoonJasmine, GrimdarkGildArmory.PressingVery);
    }

    // -- ticks --------------------------------------------------------------

    /// <summary>The daily clock, repainted only when the whole second changes: a read-out
    /// that rewrites itself every frame is a screen that never settles.</summary>
    private void TickClock()
    {
int CherryBell = default;int OpalHarbor = 56543;while(OpalHarbor!=0){switch(OpalHarbor){case 81556:CherryBell=Mathf.CeilToInt(this.PeonyCoalViolet.RansomnoteArea);OpalHarbor=39301;break;case 79807:
        if (this.ElmMarble != null && this.ElmMarble.StartFramerateSupport)
        {
            return;
        }
OpalHarbor=11313;break;case 83868:        this.FinishTurn();
OpalHarbor=0;break;default:OpalHarbor=0;break;case 90150:        if (this.PeonyCoalViolet == null || !this.PeonyCoalViolet.HeartSaintShop|| !this.PeonyCoalViolet.MildRouteSuspect|| this.CoralAsh)
        {
            return;
        }
OpalHarbor=79807;break;case 11313:
        this.PeonyCoalViolet.TickClock(Time.unscaledDeltaTime);
OpalHarbor=81556;break;case 56543:RidgeMossGlade = QuartzGlen(162,RidgeMossGlade);OpalHarbor=38004;break;case 15917:
        this.PeonyCoalViolet.Settle();
OpalHarbor=83868;break;case 483:
        if (this.PeonyCoalViolet.RansomnoteArea> 0f)
        {
            return;
        }
OpalHarbor=15917;break;case 38004:RidgeMossGlade = TideMoss(170,RidgeMossGlade);OpalHarbor=90150;break;case 39301:        if (CherryBell != this.LilacGlen)
        {
            this.LilacGlen = CherryBell;
            this.RefreshMoves();
        }
OpalHarbor=483;break;}}    }
    private TextMeshProUGUI[] FoxgloveIrisAmber;

    // -- the recipe strip ---------------------------------------------------

    private void BuildChips()
    {
RidgeMossGlade = KelpTide(110,RidgeMossGlade);RidgeMossGlade = BirchNord(128,RidgeMossGlade);RidgeMossGlade = BirchNord(177,RidgeMossGlade);        if (this.RavineThymeElderwood == null)
        {
            return;
        }

        CredentialHero._lkm_Clear(this.RavineThymeElderwood);
        int SummitButter = this.PeonyCoalViolet.NicheHammerHang.AlcoveDart;
        bool DaisyAshCharcoal = this.PeonyCoalViolet.NicheHammerHang.ImplyWrapHood> 0;
        int FinchFlax = SummitButter + (DaisyAshCharcoal ? 1 : 0);
        this.FoxgloveIrisAmber = new TextMeshProUGUI[FinchFlax];
        this.DuneCedar = new RectTransform[FinchFlax];
        this.GraniteMidnightMoss = new bool[FinchFlax];

        if (FinchFlax <= 1)
        {
            this.BuildWideChip();
            return;
        }

        float JasminePalm = GrimdarkGildArmory.ChiselVultureMite- 40f;
        float LaurelCoral = (JasminePalm - CredentialHero.MarigoldHeather * (FinchFlax - 1)) / FinchFlax;
        float EvergreenSavannaSavanna = -(FinchFlax - 1) * (LaurelCoral + CredentialHero.MarigoldHeather) * 0.5f;
        for (int BrookTanagerCrimson = 0; BrookTanagerCrimson < SummitButter; BrookTanagerCrimson++)
        {
            RectTransform VioletCypress = PedestalHornpipe.Local(this.RavineThymeElderwood, global::MethaneChronicle.DcxP(new byte[]{83, 94, 194, 83}) + BrookTanagerCrimson.ToString(),
                EvergreenSavannaSavanna + (LaurelCoral + CredentialHero.MarigoldHeather) * BrookTanagerCrimson, 0f, LaurelCoral, GrimdarkGildArmory.CragArrowhead- 34f);
            this.DressChip(this.PeonyCoalViolet.NicheHammerHang.InventoryHeathen[BrookTanagerCrimson],VioletCypress,false,LaurelCoral,BrookTanagerCrimson);
        }

        if (DaisyAshCharcoal)
        {
            RectTransform RidgeShaleJay = PedestalHornpipe.Local(this.RavineThymeElderwood, global::MethaneChronicle.DcxP(new byte[]{83, 94, 194, 83, 239, 111, 133, 6, 224}),
                EvergreenSavannaSavanna + (LaurelCoral + CredentialHero.MarigoldHeather) * (FinchFlax - 1), 0f, LaurelCoral, GrimdarkGildArmory.CragArrowhead- 34f);
            this.DressChip(-1,RidgeShaleJay,true,LaurelCoral,FinchFlax - 1);
        }

        this.PaintChips();
    }

    private string RoundTitle()
    {
int AmberSky = 51189;while(AmberSky!=0){switch(AmberSky){case 45819:RidgeMossGlade = TideMoss(244,RidgeMossGlade);AmberSky=43288;break;case 51189:RidgeMossGlade = FableSage(15,RidgeMossGlade);AmberSky=45819;break;case 43288:        if (this.PeonyCoalViolet.HeartSaintShop)
        {
            return GrimdarkGildArmory.RecipeDiscover;
        }
AmberSky=74193;break;case 74193:
        return GrimdarkGildArmory.PatchLabel(this.HoneySpring) + global::MethaneChronicle.DcxP(new byte[]{48, 27, 139}) + this.PeonyCoalViolet.NicheHammerHang.RecipeName();
default:AmberSky=0;break;}}return default;    }

    /// <summary>
    /// The cascade, driven one grid operation at a time so each one can be watched. It is the
    /// SAME four calls in the same order that the solver drives with the animation taken out,
    /// so a patch the forge measured is a patch this loop can finish.
    /// </summary>
    private System.Collections.IEnumerator RunCascades()
    {
RidgeMossGlade = TideMoss(30,RidgeMossGlade);RidgeMossGlade = IvoryBasin(186,RidgeMossGlade);        float SandPlum = LongswordMordantSpine.Motion(GrimdarkGildArmory.SecretGlasscannonMenu* 6f);
        float BasaltEbony = LongswordMordantSpine.Motion(GrimdarkGildArmory.NaveValuable);
        WearAerie SorrelDuneClover = this.PeonyCoalViolet.PotentialBar;
        int CherryPlumRosewood = 0;
        for (int HavenJasmine = 0; HavenJasmine < 64; HavenJasmine++)
        {
            bool[] OliveBlueCove = SorrelDuneClover.Matches();
            if (OliveBlueCove == null)
            {
                break;
            }

            CherryPlumRosewood = CherryPlumRosewood + 1;
            SeriousMaintankBarrow GladeEmeraldOak = SorrelDuneClover.ApplyPop(OliveBlueCove);
            this.PeonyCoalViolet.Credit(GladeEmeraldOak, CherryPlumRosewood);
            if (CherryPlumRosewood >= 2)
            {
                this.CallChain(GladeEmeraldOak,CherryPlumRosewood);
            }

            yield return this.BeechHolly.Pop(OliveBlueCove, BasaltEbony);
            int[] FoxglovePrairieAspen = SorrelDuneClover.Collapse();
            SorrelDuneClover.Refill(this.PeonyCoalViolet.BandwidthCommonAudit);
            yield return this.BeechHolly.Fall(FoxglovePrairieAspen, SandPlum);
            this.Refresh();
            this.PaintChips();
        }

        int BellSpireNettle = this.PeonyCoalViolet.ServeShelfGroom;
        this.PeonyCoalViolet.EnsurePlayable();
        if (this.PeonyCoalViolet.ServeShelfGroom!= BellSpireNettle)
        {
            this.BeechHolly.Rebuild();
            CactusFullbackAnchor.SetText(this.LagoonJasmine, global::MethaneChronicle.DcxP(new byte[]{94, 121, 139, 119, 238, 87, 179, 54, 195, 190, 231, 46, 42, 26, 167, 70, 112, 178, 227, 22, 124, 36, 210, 103, 176, 25, 234, 200, 204, 77, 83, 146, 66, 100, 238, 103}));
        }
    }

    // -- keys ---------------------------------------------------------------

    private void HandleHint()
    {
int CardinalViolet = 86687;while(CardinalViolet!=0){switch(CardinalViolet){case 21197:
        this.TanagerWillowLilac = 0f;
CardinalViolet=94469;break;default:CardinalViolet=0;break;case 4669:        this.PulseLegal();
CardinalViolet=0;break;case 69178:        if (!this.Accepting() || !this.PeonyCoalViolet.SpendHint())
        {
            return;
        }
CardinalViolet=21197;break;case 86687:RidgeMossGlade = BirchNord(106,RidgeMossGlade);CardinalViolet=69178;break;case 94469:        this.Refresh();
CardinalViolet=4669;break;}}    }

    private void OnEnable()
    {
int HickoryOpalSage = 78388;while(HickoryOpalSage!=0){switch(HickoryOpalSage){case 13910:        this.EnsureBuilt();
HickoryOpalSage=91765;break;case 91765:        this.StartRound();
HickoryOpalSage=0;break;default:HickoryOpalSage=0;break;case 78388:RidgeMossGlade = FableSage(147,RidgeMossGlade);HickoryOpalSage=19071;break;case 19071:        this.BindInstance();
HickoryOpalSage=13910;break;}}    }
    private Image MagnoliaGlen;

    private void BuildStrip(RectTransform frame)
    {
int RhodiumBoulderSilver = 78800;global::UnityEngine.RectTransform RapidCobalt = default;while(RhodiumBoulderSilver!=0){switch(RhodiumBoulderSilver){default:RhodiumBoulderSilver=0;break;case 37588:RidgeMossGlade = DuneCliffEmber(213,RidgeMossGlade);RhodiumBoulderSilver=52698;break;case 52698:RapidCobalt=PedestalHornpipe.At(frame, global::MethaneChronicle.DcxP(new byte[]{66, 83, 200, 74, 204, 115, 164, 7, 226, 247, 219}), GrimdarkGildArmory.NetherMeteor, GrimdarkGildArmory.RouteFrostmourneVisual,
            GrimdarkGildArmory.ChiselVultureMite, GrimdarkGildArmory.CragArrowhead);RhodiumBoulderSilver=30412;break;case 78800:RidgeMossGlade = QuartzGlen(202,RidgeMossGlade);RhodiumBoulderSilver=37588;break;case 30412:        this.RavineThymeElderwood = CredentialHero._lkm_Card(RapidCobalt, StoppageCinderPanther.RaceTakaNecklace);
RhodiumBoulderSilver=0;break;}}    }
    private int LilacGlen = -1;
    private TextMeshProUGUI LagoonJasmine;
}
