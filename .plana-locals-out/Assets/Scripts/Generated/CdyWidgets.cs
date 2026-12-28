using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The controls and read-outs every screen is assembled from, so a key on the hub and a key
/// in the recipe book are the same object with the same height, the same inner highlight and
/// the same press feedback.
///
/// The grammar is claymorphic: a pale body inside a slightly deeper rim, generously rounded,
/// with a light inner edge along the top and a soft shade laid under it BEFORE it is drawn.
/// The corner radius is the one lever the engine 9-slice gives, and the four values below are
/// the whole vocabulary - card 34, key 30, chip 22, track 28.
///
/// Every key registers itself with CdyRouter as it is built. Registration is not something a
/// view can forget: a key that was never registered would look perfect in a screenshot and do
/// nothing at all.
///
/// Captions are DARK everywhere. One font material means one shared outline, and this
/// project's outline is cream, so a pale caption would merge into it. Bright blossom and the
/// five drop hues are spent on plates, rims, pips and bars; the words on them are plum.
/// </summary>
public static class LearnEqual
{


    /// <summary>A recessed well: a bar track, a strip bed, the inside of a chip.</summary>
    public static RectTransform Well(RectTransform rect, float radius)
    {
int DuneMarbleBlossom = 46517;while(DuneMarbleBlossom!=0){switch(DuneMarbleBlossom){case 46517:PeridotDewTeal = BasinKelp(62,PeridotDewTeal);DuneMarbleBlossom=66265;break;default:DuneMarbleBlossom=0;break;case 66265:        return PedestalHornpipe.Surface(rect, PlateSprite(), StoppageCinderPanther.HagPlatoon, radius,
            StoppageCinderPanther.WithAlpha(StoppageCinderPanther.BudgetCellConstellation, 0.22f), 3f);
}}return default;    }

    public static float BannerFashionClockwork{ get; } = 22f;

    private static void Bind(System.Action handler,Button button)
    {
PeridotDewTeal = MapleNord(226,PeridotDewTeal);PeridotDewTeal = LumenIvory(193,PeridotDewTeal);        if (button == null || handler == null)
        {
            return;
        }

        button.onClick.AddListener(() => handler());
    }

    // -- surfaces -----------------------------------------------------------

    /// <summary>
    /// A claymorph card: a pale body inside a deeper rim, a light inner edge along the top
    /// and a soft shade underneath. Returns the BODY, so nothing a caller adds can be laid
    /// over the rim and clipped by it.
    /// </summary>
    public static RectTransform Card(RectTransform rect, Color fill)
    {
int BrookMidnightHawthorn = 27341;global::UnityEngine.RectTransform LaurelButter = default;while(BrookMidnightHawthorn!=0){switch(BrookMidnightHawthorn){case 22050:PeridotDewTeal = MapleNord(39,PeridotDewTeal);BrookMidnightHawthorn=76855;break;case 2633:LaurelButter=PedestalHornpipe.Surface(rect, PlateSprite(), fill, LeadQuartzLanceknight,
            StoppageCinderPanther.Deepened(fill, 0.1f), 4f);BrookMidnightHawthorn=97942;break;default:BrookMidnightHawthorn=0;break;case 97942:        PedestalHornpipe.TopRule(LaurelButter, StoppageCinderPanther.WithAlpha(Color.white, 0.6f), 5f);
BrookMidnightHawthorn=34640;break;case 69644:PeridotDewTeal = MapleNord(123,PeridotDewTeal);BrookMidnightHawthorn=22050;break;case 34640:        return LaurelButter;
case 27341:PeridotDewTeal = MapleNord(119,PeridotDewTeal);BrookMidnightHawthorn=69644;break;case 76855:        PedestalHornpipe.DropShadow(rect, StoppageCinderPanther.WithAlpha(StoppageCinderPanther.BudgetCellConstellation, 0.16f), 10f, 8f);
BrookMidnightHawthorn=2633;break;}}return default;    }

    /// <summary>Set a bar's fill by SHARE, through its anchors. A width written in units
    /// would be wrong the moment the bar is laid out at a different size.</summary>
    public static void SetBar(Image fill, float share)
    {
int SnowCoalLotus = 7369;while(SnowCoalLotus!=0){switch(SnowCoalLotus){case 7369:PeridotDewTeal = VineClover(128,PeridotDewTeal);SnowCoalLotus=56381;break;case 56381:PeridotDewTeal = MapleNord(198,PeridotDewTeal);SnowCoalLotus=53850;break;default:SnowCoalLotus=0;break;case 53850:        if (fill == null)
        {
            return;
        }
SnowCoalLotus=95785;break;case 95785:
        _x5b8f8yqhl(share,fill);
SnowCoalLotus=0;break;}}    }

    public static void PaintSegments(ProtectThrough[] keys, int selected)
    {
PeridotDewTeal = MapleNord(75,PeridotDewTeal);        if (keys == null)
        {
            return;
        }

        for (int BoulderAmber = 0; BoulderAmber < keys.Length; BoulderAmber++)
        {
            if (keys[BoulderAmber] == null)
            {
                continue;
            }

            bool WavyFernRidge = BoulderAmber == selected;
            if (keys[BoulderAmber].WearCurtain!= null)
            {
                keys[BoulderAmber].WearCurtain.color = WavyFernRidge ? StoppageCinderPanther.ClampPressing: StoppageCinderPanther.RaceTakaNecklace;
            }

            if (keys[BoulderAmber].EraBorealisCombine!= null)
            {
                keys[BoulderAmber].EraBorealisCombine.color = WavyFernRidge ? StoppageCinderPanther.OccasionWingerLicense: StoppageCinderPanther.OrchestraChase;
            }
        }
    }

    /// <summary>
    /// The shell every secondary screen opens with: the terrace backdrop under a pale wash,
    /// the design column, a heading over its rule and one key back to the hub. Returns the
    /// COLUMN, which is what the screen lays its own content into.
    /// </summary>
    public static RectTransform Sheet(RectTransform root, string heading, System.Action back)
    {
PeridotDewTeal = VineClover(93,PeridotDewTeal);PeridotDewTeal = VineClover(149,PeridotDewTeal);PeridotDewTeal = BasinKelp(231,PeridotDewTeal);        WalkoverBeamStyle HickorySableMallow = WalkoverBeamStyle.RipInverted;
        RectTransform SunsetTundraTundra = PedestalHornpipe.Stretch(root, global::MethaneChronicle.DcxP(new byte[]{67, 94, 206, 70, 200, 84, 150, 16, 251, 250, 217, 4, 28}), 0f, 0f, 0f, 0f);
        PedestalHornpipe.Backdrop(SunsetTundraTundra, HickorySableMallow == null ? null : HickorySableMallow.PumpkinObjective, Color.white);
        RectTransform CrimsonUmberMallow = PedestalHornpipe.Stretch(root, global::MethaneChronicle.DcxP(new byte[]{67, 94, 206, 70, 200, 65, 150, 0, 248}), 0f, 0f, 0f, 0f);
        PedestalHornpipe.Fill(CrimsonUmberMallow, StoppageCinderPanther.WithAlpha(StoppageCinderPanther.ExhibitLagoon, 0.82f));

        RectTransform OasisLaurel = PedestalHornpipe.Frame(root);
        Heading(OasisLaurel, heading, GrimdarkGildArmory.FunCinderRabona);

        RectTransform BlossomCedarElm = PedestalHornpipe.At(OasisLaurel, global::MethaneChronicle.DcxP(new byte[]{67, 94, 206, 70, 200, 84, 150, 16, 251}), GrimdarkGildArmory.NetherMeteor, GrimdarkGildArmory.ChipLate,
            GrimdarkGildArmory.SheMeatBlank, GrimdarkGildArmory.InvadeSolutionMount);
        Sugar(BlossomCedarElm, GrimdarkGildArmory.MeltCooldown, GrimdarkGildArmory.ManControl- 8f, 0, back);
        return OasisLaurel;
    }

    // -- headings and notes -------------------------------------------------

    /// <summary>The heading every secondary screen opens with, over a blossom rule.</summary>
    public static void Heading(RectTransform parent, string text, float centreY)
    {
global::UnityEngine.RectTransform OrchidCopper = default;global::UnityEngine.RectTransform IrisBramble = default;int HemlockOasisWavy = 18659;while(HemlockOasisWavy!=0){switch(HemlockOasisWavy){case 67636:        PedestalHornpipe.Plate(IrisBramble, PlateSprite(), StoppageCinderPanther.RainInvoiceHold, 4f);
HemlockOasisWavy=0;break;case 95032:PeridotDewTeal = JadeGlen(81,PeridotDewTeal);HemlockOasisWavy=36686;break;case 67231:        PedestalHornpipe.Label(OrchidCopper, Font(), text, GrimdarkGildArmory.SizeTeachConsul, StoppageCinderPanther.OccasionWingerLicense);
HemlockOasisWavy=63930;break;case 63930:IrisBramble=PedestalHornpipe.At(parent, global::MethaneChronicle.DcxP(new byte[]{88, 83, 202, 71, 213, 120, 144, 33, 229, 242, 206}), GrimdarkGildArmory.NetherMeteor, centreY + 64f, 420f, 8f);HemlockOasisWavy=67636;break;default:HemlockOasisWavy=0;break;case 36686:OrchidCopper=PedestalHornpipe.At(parent, global::MethaneChronicle.DcxP(new byte[]{88, 83, 202, 71, 213, 120, 144}), GrimdarkGildArmory.NetherMeteor, centreY, 940f, 96f);HemlockOasisWavy=67231;break;case 18659:PeridotDewTeal = JadeGlen(133,PeridotDewTeal);HemlockOasisWavy=95032;break;}}    }
private static void _yomycd76vu(float width,global::System.Action<int> handler,global::ProtectThrough[] keys,float height,int layer,float gap,global::UnityEngine.RectTransform host,string[] choices)
{
    float BirchEvergreen = (width - gap * (choices.Length - 1)) / choices.Length;
    float MarigoldSilver = -(choices.Length - 1) * (BirchEvergreen + gap) * 0.5f;
    for (int WavyMapleSavanna = 0; WavyMapleSavanna < choices.Length; WavyMapleSavanna++)
    {
global::UnityEngine.UI.Button CedarFirGlen = default;int SavannaPeonyBell = default;global::UnityEngine.RectTransform FoxgloveFern = default;global::TMPro.TextMeshProUGUI MallowTeal = default;int PeridotPine = 73016;global::UnityEngine.RectTransform CairnBeechGranite = default;global::UnityEngine.UI.Image SableBlossom = default;while(PeridotPine!=0){switch(PeridotPine){case 30154:        CedarFirGlen.onClick.AddListener(() => handler(SavannaPeonyBell));
PeridotPine=97534;break;default:PeridotPine=0;break;case 97430:CairnBeechGranite=PedestalHornpipe.Stretch(FoxgloveFern, global::MethaneChronicle.DcxP(new byte[] { 82, 89, 207, 90 }), 3f, 3f, 3f, 3f);PeridotPine=70323;break;case 1760:        PedestalHornpipe.Plate(FoxgloveFern, PlateSprite(), StoppageCinderPanther.WithAlpha(StoppageCinderPanther.RainInvoiceHold, 0.45f), BannerFashionClockwork);
PeridotPine=97430;break;case 11366:        keys[WavyMapleSavanna] = new ProtectThrough().Init(FoxgloveFern, CedarFirGlen, SableBlossom, MallowTeal, StoppageCinderPanther.RaceTakaNecklace, StoppageCinderPanther.OrchestraChase, StoppageCinderPanther.RaceTakaNecklace, StoppageCinderPanther.OrchestraChase);
PeridotPine=0;break;case 14571:MallowTeal=PedestalHornpipe.Caption(FoxgloveFern, Font(), choices[WavyMapleSavanna], GrimdarkGildArmory.PartyTill+ 2f, StoppageCinderPanther.OrchestraChase, 14f);PeridotPine=67941;break;case 73016:SavannaPeonyBell=WavyMapleSavanna;PeridotPine=67451;break;case 70323:SableBlossom=PedestalHornpipe.Plate(CairnBeechGranite, PlateSprite(), StoppageCinderPanther.RaceTakaNecklace, BannerFashionClockwork- 1f);PeridotPine=14571;break;case 67451:FoxgloveFern=PedestalHornpipe.Local(host, global::MethaneChronicle.DcxP(new byte[] { 67, 83, 204 }) + WavyMapleSavanna.ToString(), MarigoldSilver + (BirchEvergreen + gap) * WavyMapleSavanna, 0f, BirchEvergreen, height);PeridotPine=1760;break;case 97534:        Listen(layer,FoxgloveFern,CedarFirGlen);
PeridotPine=11366;break;case 67941:CedarFirGlen=PedestalHornpipe.Press(FoxgloveFern);PeridotPine=30154;break;}}    }
}
    public static float ToothAmphoraCycle{ get; } = 30f;
private static void _vrfldk5rzy(global::UnityEngine.RectTransform fillRect)
{
int AmberElderwoodCanyon = 18578;while(AmberElderwoodCanyon!=0){switch(AmberElderwoodCanyon){case 18578:    fillRect.anchorMin = new Vector2(0f, 0.18f);
AmberElderwoodCanyon=31254;break;case 31254:    fillRect.anchorMax = new Vector2(1f, 0.82f);
AmberElderwoodCanyon=41613;break;case 41613:    fillRect.pivot = new Vector2(0f, 0.5f);
AmberElderwoodCanyon=23177;break;default:AmberElderwoodCanyon=0;break;case 23177:    fillRect.offsetMin = new Vector2(4f, 0f);
AmberElderwoodCanyon=0;break;}}}
    /// <summary>A themed line for a container with nothing in it yet. An empty area with no
    /// explanation reads as a broken screen.</summary>
    public static void EmptyNote(RectTransform host, string message)
    {
global::UnityEngine.RectTransform KestrelOyster = default;int OrchardMaple = 65574;while(OrchardMaple!=0){switch(OrchardMaple){case 65574:PeridotDewTeal = VineClover(55,PeridotDewTeal);OrchardMaple=30759;break;default:OrchardMaple=0;break;case 88642:        PedestalHornpipe.Label(KestrelOyster, Font(), message, GrimdarkGildArmory.FrustumScarfHalftime, StoppageCinderPanther.OrchestraChase);
OrchardMaple=0;break;case 30759:KestrelOyster=PedestalHornpipe.Local(host, global::MethaneChronicle.DcxP(new byte[]{85, 91, 219, 87, 197}), 0f, 0f,
            Mathf.Max(200f, host.sizeDelta.x - 60f), Mathf.Max(70f, host.sizeDelta.y - 40f));OrchardMaple=88642;break;}}    }

    /// <summary>
    /// A hub tile: a secondary key with a coloured pip in its own gutter on the left and the
    /// caption in a column that never shares x-space with that gutter.
    /// </summary>
    public static ProtectThrough Tile(RectTransform rect, string text, Color pip, int layer, System.Action handler)
    {
global::UnityEngine.UI.Image SavannaMagnoliaJade = default;global::UnityEngine.RectTransform WalnutVellumPrairie = default;float BellMintOyster = default;global::TMPro.TextMeshProUGUI RosewoodOlive = default;int MarshPeachMallow = 82174;global::UnityEngine.RectTransform SaltBasaltSable = default;float PalmPineWavy = default;float EbonyLarchTanager = default;global::UnityEngine.UI.Button BreezeEmberMaple = default;float BlossomSunset = default;global::UnityEngine.RectTransform FlaxCoral = default;while(MarshPeachMallow!=0){switch(MarshPeachMallow){case 88532:        PedestalHornpipe.Plate(SaltBasaltSable, PlateSprite(), pip, EbonyLarchTanager * 0.5f);
MarshPeachMallow=66466;break;case 29117:WalnutVellumPrairie=PedestalHornpipe.Stretch(rect, global::MethaneChronicle.DcxP(new byte[]{82, 89, 207, 90}), 4f, 4f, 4f, 6f);MarshPeachMallow=20893;break;case 82174:PeridotDewTeal = LumenIvory(38,PeridotDewTeal);MarshPeachMallow=74951;break;case 86996:EbonyLarchTanager=56f;MarshPeachMallow=89630;break;case 81867:        PedestalHornpipe.Plate(rect, PlateSprite(), StoppageCinderPanther.WithAlpha(pip, 0.5f), ToothAmphoraCycle);
MarshPeachMallow=29117;break;case 69526:        FlaxCoral.sizeDelta = new Vector2(PalmPineWavy, rect.sizeDelta.y - 44f);
MarshPeachMallow=14501;break;case 95473:        Bind(handler,BreezeEmberMaple);
MarshPeachMallow=51820;break;case 66315:        SaltBasaltSable.anchorMax = new Vector2(0f, 0.5f);
MarshPeachMallow=66283;break;case 63516:        return new ProtectThrough().Init(rect, BreezeEmberMaple, SavannaMagnoliaJade, RosewoodOlive,
            StoppageCinderPanther.RaceTakaNecklace, StoppageCinderPanther.OccasionWingerLicense, StoppageCinderPanther.SapScar, StoppageCinderPanther.BanneradMiss);
case 16844:        SaltBasaltSable.anchorMin = new Vector2(0f, 0.5f);
MarshPeachMallow=66315;break;case 89630:SaltBasaltSable=PedestalHornpipe.Node(WalnutVellumPrairie, global::MethaneChronicle.DcxP(new byte[]{64, 95, 219}));MarshPeachMallow=16844;break;case 97988:        FlaxCoral.anchorMax = new Vector2(0f, 0.5f);
MarshPeachMallow=16039;break;case 83327:        PedestalHornpipe.DropShadow(rect, StoppageCinderPanther.WithAlpha(StoppageCinderPanther.BudgetCellConstellation, 0.16f), 9f, 8f);
MarshPeachMallow=81867;break;case 74951:PeridotDewTeal = BasinKelp(82,PeridotDewTeal);MarshPeachMallow=83327;break;case 16039:        FlaxCoral.pivot = new Vector2(0f, 0.5f);
MarshPeachMallow=69526;break;default:MarshPeachMallow=0;break;case 95334:BreezeEmberMaple=PedestalHornpipe.Press(rect);MarshPeachMallow=95473;break;case 71825:RosewoodOlive=PedestalHornpipe.Label(FlaxCoral, Font(), text, GrimdarkGildArmory.FrustumScarfHalftime+ 6f, StoppageCinderPanther.OccasionWingerLicense);MarshPeachMallow=24095;break;case 20893:SavannaMagnoliaJade=PedestalHornpipe.Plate(WalnutVellumPrairie, PlateSprite(), StoppageCinderPanther.RaceTakaNecklace, ToothAmphoraCycle- 2f);MarshPeachMallow=34985;break;case 96479:PalmPineWavy=Mathf.Max(80f, rect.sizeDelta.x - BellMintOyster - 30f);MarshPeachMallow=52150;break;case 14501:        FlaxCoral.anchoredPosition = new Vector2(BellMintOyster, 0f);
MarshPeachMallow=71825;break;case 66466:BellMintOyster=BlossomSunset + EbonyLarchTanager + 24f;MarshPeachMallow=96479;break;case 51820:        Listen(layer,rect,BreezeEmberMaple);
MarshPeachMallow=63516;break;case 81888:BlossomSunset=26f;MarshPeachMallow=86996;break;case 52150:FlaxCoral=PedestalHornpipe.Node(WalnutVellumPrairie, global::MethaneChronicle.DcxP(new byte[]{83, 87, 219, 87, 213, 121, 153}));MarshPeachMallow=57290;break;case 57290:        FlaxCoral.anchorMin = new Vector2(0f, 0.5f);
MarshPeachMallow=97988;break;case 34985:        PedestalHornpipe.TopRule(WalnutVellumPrairie, StoppageCinderPanther.WithAlpha(Color.white, 0.6f), 4f);
MarshPeachMallow=81888;break;case 24095:        CactusFullbackAnchor.Align(RosewoodOlive, TextAlignmentOptions.Left);
MarshPeachMallow=95334;break;case 66283:        _haqtfxfgqz(EbonyLarchTanager,BlossomSunset,SaltBasaltSable);
MarshPeachMallow=88532;break;}}return default;    }
private static int OnyxIvory(int b,int a)
{
var FinchCherryLichen = 36; var HawthornLilacLilac = a; while (FinchCherryLichen > 0) { int MeadowDusk = 14984;while(MeadowDusk!=0){switch(MeadowDusk){default:MeadowDusk=0;break;case 14984:HawthornLilacLilac ^= b + FinchCherryLichen; MeadowDusk=87458;break;case 87458:FinchCherryLichen--; MeadowDusk=0;break;}}} PeridotDewTeal ^= HawthornLilacLilac + 48; return PeridotDewTeal;
}
    /// <summary>The shape badge on a drop: five silhouettes built from plates, so two drops
    /// of similar lightness are still told apart in a greyscale screenshot.</summary>
    public static void DrawShape(RectTransform host, int kind, float size, Color colour)
    {
PeridotDewTeal = SlateRiver(99,PeridotDewTeal);PeridotDewTeal = VineClover(6,PeridotDewTeal);PeridotDewTeal = OnyxIvory(185,PeridotDewTeal);        if (kind == 1)
        {
int HickoryRavinePalm = 79846;global::UnityEngine.RectTransform OakHarborSeaside = default;while(HickoryRavinePalm!=0){switch(HickoryRavinePalm){case 11759:            DrawStar(OakHarborSeaside, size, colour);
HickoryRavinePalm=40939;break;case 40939:            return;
default:HickoryRavinePalm=0;break;case 79846:OakHarborSeaside=PedestalHornpipe.Local(host, global::MethaneChronicle.DcxP(new byte[]{82, 87, 207, 68, 217, 69, 131, 18, 226}), 0f, 0f, size, size);HickoryRavinePalm=11759;break;}}        }

        if (kind == 2)
        {
            RectTransform SkyOrchid = PedestalHornpipe.Local(host, global::MethaneChronicle.DcxP(new byte[]{82, 87, 207, 68, 217, 82, 158, 0, 243}), 0f, 0f, size, size);
            PedestalHornpipe.Plate(SkyOrchid, PlateSprite(), colour, size * 0.5f);
            return;
        }

        if (kind == 3)
        {
global::UnityEngine.RectTransform LichenCrimson = default;global::UnityEngine.RectTransform OliveObsidianPalm = default;global::UnityEngine.RectTransform AutumnMeadowCedar = default;int SunsetCypress = 52825;while(SunsetCypress!=0){switch(SunsetCypress){case 23160:            PedestalHornpipe.Plate(LichenCrimson, PlateSprite(), colour, size * 0.1f);
SunsetCypress=17722;break;default:SunsetCypress=0;break;case 28597:            PedestalHornpipe.Plate(AutumnMeadowCedar, PlateSprite(), colour, size * 0.26f);
SunsetCypress=98852;break;case 52110:            return;
case 17722:            PedestalHornpipe.SetAngle(LichenCrimson, 45f);
SunsetCypress=52110;break;case 52825:AutumnMeadowCedar=PedestalHornpipe.Local(host, global::MethaneChronicle.DcxP(new byte[]{82, 87, 207, 68, 217, 94, 146, 18, 226, 234, 231}), -size * 0.19f, -size * 0.14f, size * 0.52f, size * 0.52f);SunsetCypress=28597;break;case 98852:OliveObsidianPalm=PedestalHornpipe.Local(host, global::MethaneChronicle.DcxP(new byte[]{82, 87, 207, 68, 217, 94, 146, 18, 226, 234, 249}), size * 0.19f, -size * 0.14f, size * 0.52f, size * 0.52f);SunsetCypress=49176;break;case 49176:            PedestalHornpipe.Plate(OliveObsidianPalm, PlateSprite(), colour, size * 0.26f);
SunsetCypress=27857;break;case 27857:LichenCrimson=PedestalHornpipe.Local(host, global::MethaneChronicle.DcxP(new byte[]{82, 87, 207, 68, 217, 94, 146, 18, 226, 234, 251}), 0f, size * 0.12f, size * 0.56f, size * 0.56f);SunsetCypress=23160;break;}}        }

        if (kind == 4)
        {
global::UnityEngine.RectTransform WillowZinniaJay = default;int JuniperForestHoney = 12174;while(JuniperForestHoney!=0){switch(JuniperForestHoney){case 12174:WillowZinniaJay=PedestalHornpipe.Local(host, global::MethaneChronicle.DcxP(new byte[]{82, 87, 207, 68, 217, 84, 146, 18, 254}), 0f, 0f, size * 0.62f, size);JuniperForestHoney=69354;break;default:JuniperForestHoney=0;break;case 69354:            PedestalHornpipe.Plate(WillowZinniaJay, PlateSprite(), colour, size * 0.31f);
JuniperForestHoney=17586;break;case 17586:            PedestalHornpipe.SetAngle(WillowZinniaJay, 20f);
JuniperForestHoney=27574;break;case 27574:            return;
}}        }

        _n0ygact7o0(size,colour,host);
    }
private static void _o3dhzelqvy()
{
int SunsetRapidBoulder = 91410;while(SunsetRapidBoulder!=0){switch(SunsetRapidBoulder){default:SunsetRapidBoulder=0;break;case 20971:    PeridotDewTeal = MapleNord(139,PeridotDewTeal);
SunsetRapidBoulder=74479;break;case 74479:    PeridotDewTeal = MapleNord(75,PeridotDewTeal);
SunsetRapidBoulder=0;break;case 91410:    PeridotDewTeal = LumenIvory(25,PeridotDewTeal);
SunsetRapidBoulder=20971;break;}}}
    // -- choosers -----------------------------------------------------------

    /// <summary>A segmented selector: one lit segment, the rest pale. The choice itself is
    /// the feedback, so a tap always changes the picture.</summary>
    public static ProtectThrough[] Segments(RectTransform host, string[] choices, float width, float height, int layer, System.Action<int> handler)
    {
int OasisOrchid = 63714;global::ProtectThrough[] WalnutElmZinnia = default;float OpalOrchardUmber = default;while(OasisOrchid!=0){switch(OasisOrchid){case 28167:WalnutElmZinnia=new ProtectThrough[choices.Length];OasisOrchid=56080;break;default:OasisOrchid=0;break;case 78620:        _yomycd76vu(width,handler,WalnutElmZinnia,height,layer,OpalOrchardUmber,host,choices);
OasisOrchid=94217;break;case 63714:PeridotDewTeal = LumenIvory(140,PeridotDewTeal);OasisOrchid=68061;break;case 56080:OpalOrchardUmber=12f;OasisOrchid=78620;break;case 68061:PeridotDewTeal = SlateRiver(93,PeridotDewTeal);OasisOrchid=28167;break;case 94217:
        return WalnutElmZinnia;
}}return default;    }

    /// <summary>An icon-only key: the two top-bar glyphs. It carries no caption at all rather
    /// than a glyph character, because the font atlas this app ships is ASCII and every
    /// decorative character outside it draws as an empty box.</summary>
    public static ProtectThrough IconKey(RectTransform rect, Sprite icon, int layer, System.Action handler)
    {
global::UnityEngine.UI.Button PeridotTrellisPrairie = default;int FlaxOpal = 47347;global::UnityEngine.RectTransform MossCherryJade = default;global::UnityEngine.UI.Image VineRhodiumMallow = default;global::UnityEngine.RectTransform GroveOrchard = default;while(FlaxOpal!=0){switch(FlaxOpal){case 53553:PeridotDewTeal = JadeGlen(83,PeridotDewTeal);FlaxOpal=18665;break;case 34439:        PedestalHornpipe.DropShadow(rect, StoppageCinderPanther.WithAlpha(StoppageCinderPanther.BudgetCellConstellation, 0.18f), 8f, 8f);
FlaxOpal=12764;break;case 38055:        return new ProtectThrough().Init(rect, PeridotTrellisPrairie, VineRhodiumMallow, null,
            StoppageCinderPanther.RaceTakaNecklace, StoppageCinderPanther.OccasionWingerLicense, StoppageCinderPanther.SapScar, StoppageCinderPanther.BanneradMiss);
case 47347:PeridotDewTeal = OnyxIvory(198,PeridotDewTeal);FlaxOpal=53553;break;case 62767:VineRhodiumMallow=PedestalHornpipe.Plate(GroveOrchard, PlateSprite(), StoppageCinderPanther.RaceTakaNecklace, ToothAmphoraCycle- 2f);FlaxOpal=19347;break;case 19347:MossCherryJade=PedestalHornpipe.Stretch(rect, global::MethaneChronicle.DcxP(new byte[]{87, 90, 210, 83, 212}), 30f, 30f, 30f, 32f);FlaxOpal=52950;break;default:FlaxOpal=0;break;case 61499:GroveOrchard=PedestalHornpipe.Stretch(rect, global::MethaneChronicle.DcxP(new byte[]{82, 89, 207, 90}), 4f, 4f, 4f, 6f);FlaxOpal=62767;break;case 52950:        PedestalHornpipe.Picture(MossCherryJade, icon, Color.white);
FlaxOpal=16087;break;case 16087:PeridotTrellisPrairie=PedestalHornpipe.Press(rect);FlaxOpal=3643;break;case 3643:        Bind(handler,PeridotTrellisPrairie);
FlaxOpal=24083;break;case 18665:PeridotDewTeal = VineClover(140,PeridotDewTeal);FlaxOpal=34439;break;case 12764:        PedestalHornpipe.Plate(rect, PlateSprite(), StoppageCinderPanther.WithAlpha(StoppageCinderPanther.RainInvoiceHold, 0.6f), ToothAmphoraCycle);
FlaxOpal=61499;break;case 24083:        Listen(layer,rect,PeridotTrellisPrairie);
FlaxOpal=38055;break;}}return default;    }

    /// <summary>A padlock on a patch that is not open yet: a body plate under a drawn shackle.</summary>
    public static void DrawLock(RectTransform host, float size, Color colour)
    {
global::UnityEngine.RectTransform UmberRapidSilver = default;global::UnityEngine.RectTransform VellumViolet = default;int CloveMarsh = 78152;global::UnityEngine.RectTransform HickoryMallowNightshade = default;global::UnityEngine.RectTransform BellBlossomBell = default;while(CloveMarsh!=0){switch(CloveMarsh){case 89355:UmberRapidSilver=PedestalHornpipe.Local(host, global::MethaneChronicle.DcxP(new byte[]{92, 89, 200, 72, 232, 121, 135}), 0f, -size * 0.25f, size * 0.34f, size * 0.1f);CloveMarsh=70939;break;case 2732:        PedestalHornpipe.Plate(VellumViolet, PlateSprite(), colour, 4f);
CloveMarsh=40926;break;case 43267:BellBlossomBell=PedestalHornpipe.Local(host, global::MethaneChronicle.DcxP(new byte[]{92, 89, 200, 72, 254, 121, 147, 10}), 0f, size * 0.16f, size * 0.6f, size * 0.44f);CloveMarsh=59595;break;default:CloveMarsh=0;break;case 59595:        PedestalHornpipe.Plate(BellBlossomBell, PlateSprite(), colour, 8f);
CloveMarsh=72076;break;case 78152:PeridotDewTeal = LumenIvory(157,PeridotDewTeal);CloveMarsh=43267;break;case 40926:HickoryMallowNightshade=PedestalHornpipe.Local(host, global::MethaneChronicle.DcxP(new byte[]{92, 89, 200, 72, 238, 127, 144, 27, 228}), size * 0.17f, -size * 0.1f, size * 0.1f, size * 0.32f);CloveMarsh=63591;break;case 72076:VellumViolet=PedestalHornpipe.Local(host, global::MethaneChronicle.DcxP(new byte[]{92, 89, 200, 72, 240, 115, 145, 7}), -size * 0.17f, -size * 0.1f, size * 0.1f, size * 0.32f);CloveMarsh=2732;break;case 63591:        PedestalHornpipe.Plate(HickoryMallowNightshade, PlateSprite(), colour, 4f);
CloveMarsh=89355;break;case 70939:        PedestalHornpipe.Plate(UmberRapidSilver, PlateSprite(), colour, 4f);
CloveMarsh=0;break;}}    }
private static int VineClover(int b,int a)
{
var EmberQuartzWalnut = (a > b ? a - b : b - a) + 73; PeridotDewTeal = (PeridotDewTeal ^ EmberQuartzWalnut) + (b & 50); return PeridotDewTeal;
}
    /// <summary>A tick, for a recipe line that is done. Two leaning bars, again because the
    /// atlas has no check mark.</summary>
    public static void DrawTick(RectTransform host, float size, Color colour)
    {
int AshGlade = 45472;global::UnityEngine.RectTransform MarshForestPrairie = default;global::UnityEngine.RectTransform CoalCrimson = default;while(AshGlade!=0){switch(AshGlade){case 99167:CoalCrimson=PedestalHornpipe.Local(host, global::MethaneChronicle.DcxP(new byte[]{68, 95, 200, 72, 240, 121, 153, 20}), size * 0.1f, -size * 0.02f, size * 0.12f, size * 0.74f);AshGlade=65722;break;case 45472:PeridotDewTeal = JadeGlen(201,PeridotDewTeal);AshGlade=8644;break;case 8644:PeridotDewTeal = MapleNord(137,PeridotDewTeal);AshGlade=75735;break;default:AshGlade=0;break;case 75735:MarshForestPrairie=PedestalHornpipe.Local(host, global::MethaneChronicle.DcxP(new byte[]{68, 95, 200, 72, 239, 126, 152, 1, 228}), -size * 0.2f, size * 0.1f, size * 0.12f, size * 0.42f);AshGlade=96472;break;case 73026:        PedestalHornpipe.SetAngle(CoalCrimson, -35f);
AshGlade=0;break;case 65722:        PedestalHornpipe.Plate(CoalCrimson, PlateSprite(), colour, size * 0.06f);
AshGlade=73026;break;case 96472:        PedestalHornpipe.Plate(MarshForestPrairie, PlateSprite(), colour, size * 0.06f);
AshGlade=54500;break;case 54500:        PedestalHornpipe.SetAngle(MarshForestPrairie, 45f);
AshGlade=99167;break;}}    }

    /// <summary>A secondary key: a cream body inside a blossom hairline, with a plum caption.</summary>
    public static ProtectThrough Sugar(RectTransform rect, string text, float textSize, int layer, System.Action handler)
    {
global::UnityEngine.RectTransform MossThyme = default;global::UnityEngine.UI.Button MarigoldAzureWalnut = default;global::UnityEngine.UI.Image VellumOasisMyrtle = default;int BarkIrisLotus = 67990;global::TMPro.TextMeshProUGUI VermilionHeather = default;while(BarkIrisLotus!=0){switch(BarkIrisLotus){case 22832:VellumOasisMyrtle=PedestalHornpipe.Plate(MossThyme, PlateSprite(), StoppageCinderPanther.RaceTakaNecklace, ToothAmphoraCycle- 2f);BarkIrisLotus=25625;break;case 29639:        PedestalHornpipe.DropShadow(rect, StoppageCinderPanther.WithAlpha(StoppageCinderPanther.BudgetCellConstellation, 0.16f), 9f, 8f);
BarkIrisLotus=40949;break;case 68745:        Bind(handler,MarigoldAzureWalnut);
BarkIrisLotus=42500;break;case 18928:MossThyme=PedestalHornpipe.Stretch(rect, global::MethaneChronicle.DcxP(new byte[]{82, 89, 207, 90}), 4f, 4f, 4f, 6f);BarkIrisLotus=22832;break;case 67990:PeridotDewTeal = BasinKelp(126,PeridotDewTeal);BarkIrisLotus=99911;break;case 99911:PeridotDewTeal = JadeGlen(226,PeridotDewTeal);BarkIrisLotus=29639;break;case 25625:        PedestalHornpipe.TopRule(MossThyme, StoppageCinderPanther.WithAlpha(Color.white, 0.6f), 4f);
BarkIrisLotus=31281;break;case 42500:        Listen(layer,rect,MarigoldAzureWalnut);
BarkIrisLotus=89143;break;case 40949:        PedestalHornpipe.Plate(rect, PlateSprite(), StoppageCinderPanther.WithAlpha(StoppageCinderPanther.RainInvoiceHold, 0.55f), ToothAmphoraCycle);
BarkIrisLotus=18928;break;case 89143:        return new ProtectThrough().Init(rect, MarigoldAzureWalnut, VellumOasisMyrtle, VermilionHeather,
            StoppageCinderPanther.RaceTakaNecklace, StoppageCinderPanther.OccasionWingerLicense, StoppageCinderPanther.SapScar, StoppageCinderPanther.BanneradMiss);
default:BarkIrisLotus=0;break;case 54287:MarigoldAzureWalnut=PedestalHornpipe.Press(rect);BarkIrisLotus=68745;break;case 31281:VermilionHeather=PedestalHornpipe.Caption(rect, Font(), text, textSize, StoppageCinderPanther.OccasionWingerLicense, 26f);BarkIrisLotus=54287;break;}}return default;    }

    // -- read-outs ----------------------------------------------------------

    /// <summary>A labelled number: the value is the big element and the caption the small
    /// one, so the thing worth reading is the thing that reads first.</summary>
    public static TextMeshProUGUI Readout(RectTransform host, string caption, string value, Color valueColour)
    {
PeridotDewTeal = VineClover(35,PeridotDewTeal);        float SnowHemlockJuniper = Mathf.Max(80f, host.sizeDelta.x - 24f);

        RectTransform SnowAutumnRidge = PedestalHornpipe.Node(host, global::MethaneChronicle.DcxP(new byte[]{70, 87, 199, 86, 217}));
        float LagoonJuniper = host.sizeDelta.y;
        SnowAutumnRidge.anchorMin = new Vector2(0.5f, 0.5f);
        _ff701weeh6(SnowAutumnRidge,SnowHemlockJuniper,LagoonJuniper);
        TextMeshProUGUI LarchSilver = PedestalHornpipe.Label(SnowAutumnRidge, Font(), value, GrimdarkGildArmory.MeatNicheEye, valueColour);

        RectTransform MeadowTwilight = PedestalHornpipe.Node(host, global::MethaneChronicle.DcxP(new byte[]{83, 87, 219, 87, 213, 121, 153}));
        MeadowTwilight.anchorMin = new Vector2(0.5f, 0.5f);
        MeadowTwilight.anchorMax = new Vector2(0.5f, 0.5f);
        MeadowTwilight.pivot = new Vector2(0.5f, 0.5f);
        MeadowTwilight.sizeDelta = new Vector2(SnowHemlockJuniper, LagoonJuniper * 0.3f);
        MeadowTwilight.anchoredPosition = new Vector2(0f, -LagoonJuniper * 0.27f);
        PedestalHornpipe.Label(MeadowTwilight, Font(), caption, GrimdarkGildArmory.PartyTill, StoppageCinderPanther.OrchestraChase);
        return LarchSilver;
    }

    /// <summary>A five-point star built from a disc and five leaning bars. Drawn rather than
    /// typed, for the ASCII reason above.</summary>
    public static void DrawStar(RectTransform host, float size, Color colour)
    {
_rfen5v05zp();        float CrimsonCharcoal = size * 0.3f;
        float TwilightQuartz = size * 0.46f;
        for (int OysterSpireValley = 0; OysterSpireValley < 5; OysterSpireValley++)
        {
            RectTransform PineBramble = PedestalHornpipe.Local(host, global::MethaneChronicle.DcxP(new byte[]{66, 87, 210}) + OysterSpireValley.ToString(), 0f, 0f, CrimsonCharcoal, TwilightQuartz * 2f);
            PedestalHornpipe.Plate(PineBramble, PlateSprite(), colour, CrimsonCharcoal * 0.45f);
            PedestalHornpipe.SetAngle(PineBramble, OysterSpireValley * 72f);
        }

        RectTransform SlateGlen = PedestalHornpipe.Local(host, global::MethaneChronicle.DcxP(new byte[]{83, 89, 217, 70}), 0f, 0f, size * 0.5f, size * 0.5f);
        PedestalHornpipe.Plate(SlateGlen, PlateSprite(), colour, size * 0.25f);
    }

    /// <summary>
    /// A row of stars, drawn from plates rather than from a glyph: the atlas this app ships
    /// is ASCII, and a star character would be an empty box on every card that used one. An
    /// earned star is amber, an unearned one is drained to the cream ground.
    /// </summary>
    public static RectTransform[] Stars(RectTransform host, int count, float diameter, float gap)
    {
PeridotDewTeal = SlateRiver(227,PeridotDewTeal);PeridotDewTeal = MapleNord(172,PeridotDewTeal);        float ClayDelta = diameter + gap;
        RectTransform[] HoneyPeridotEvergreen = new RectTransform[count];
        float LagoonGraniteCharcoal = -(count - 1) * ClayDelta * 0.5f;
        for (int WalnutCloverAzure = 0; WalnutCloverAzure < count; WalnutCloverAzure++)
        {
global::UnityEngine.RectTransform AutumnTanager = default;int CoalFinchSpruce = 86247;while(CoalFinchSpruce!=0){switch(CoalFinchSpruce){default:CoalFinchSpruce=0;break;case 86247:AutumnTanager=PedestalHornpipe.Local(host, global::MethaneChronicle.DcxP(new byte[]{67, 66, 202, 81}) + WalnutCloverAzure.ToString(), LagoonGraniteCharcoal + ClayDelta * WalnutCloverAzure, 0f, diameter, diameter);CoalFinchSpruce=73990;break;case 73990:            DrawStar(AutumnTanager, diameter, StoppageCinderPanther.SapScar);
CoalFinchSpruce=31633;break;case 31633:            HoneyPeridotEvergreen[WalnutCloverAzure] = AutumnTanager;
CoalFinchSpruce=0;break;}}        }

        return HoneyPeridotEvergreen;
    }
    /// <summary>The smallest any control is allowed to be: a fingertip is about this wide on
    /// a 1080 unit presentation.</summary>
    public static float BenefitBattalion{ get; } = 132f;
private static int BasinKelp(int b,int a)
{
var SorrelHeather = (a | 7) ^ (b & 16); var CoralOlive = (SorrelHeather + PeridotDewTeal) ^ (SorrelHeather - a); PeridotDewTeal = CoralOlive; return CoralOlive ^ 7;
}
    public static float HeathPyreTelescope{ get; } = 28f;
private static void _jwht5punm2(global::UnityEngine.RectTransform bar,global::UnityEngine.Color accent)
{
int ElderwoodNightshade = 1198;while(ElderwoodNightshade!=0){switch(ElderwoodNightshade){case 1198:    bar.sizeDelta = new Vector2(68f, 9f);
ElderwoodNightshade=21888;break;case 21888:    bar.anchoredPosition = new Vector2(0f, -14f);
ElderwoodNightshade=3750;break;default:ElderwoodNightshade=0;break;case 3750:    PedestalHornpipe.Plate(bar, PlateSprite(), accent, 5f);
ElderwoodNightshade=0;break;}}}private static void _ff701weeh6(global::UnityEngine.RectTransform valueRect,float width,float height)
{
int BluePlumBark = 88846;while(BluePlumBark!=0){switch(BluePlumBark){case 64402:    valueRect.sizeDelta = new Vector2(width, height * 0.48f);
BluePlumBark=63030;break;case 63030:    valueRect.anchoredPosition = new Vector2(0f, height * 0.16f);
BluePlumBark=0;break;case 74055:    valueRect.pivot = new Vector2(0.5f, 0.5f);
BluePlumBark=64402;break;default:BluePlumBark=0;break;case 88846:    valueRect.anchorMax = new Vector2(0.5f, 0.5f);
BluePlumBark=74055;break;}}}private static void _x5b8f8yqhl(float share,global::UnityEngine.UI.Image fill)
{
    RectTransform LichenFrost = fill.rectTransform;
    float DewMarble = Mathf.Clamp01(share);
    LichenFrost.anchorMin = new Vector2(0f, 0.18f);
    LichenFrost.anchorMax = new Vector2(Mathf.Max(0.015f, DewMarble), 0.82f);
    fill.enabled = DewMarble > 0.001f;
}
    /// <summary>A progress bar: a recessed track with an anchor-driven fill, so the fill is a
    /// SHARE of the track rather than a measured width that drifts when the track resizes.</summary>
    public static Image Bar(RectTransform rect, Color fillColour)
    {
PeridotDewTeal = JadeGlen(101,PeridotDewTeal);PeridotDewTeal = SlateRiver(39,PeridotDewTeal);PeridotDewTeal = OnyxIvory(48,PeridotDewTeal);        RectTransform SpireSpruceBoulder = Well(rect, HeathPyreTelescope);
        RectTransform BirchMeadow = PedestalHornpipe.Node(SpireSpruceBoulder, global::MethaneChronicle.DcxP(new byte[]{86, 95, 199, 79}));
        _vrfldk5rzy(BirchMeadow);
        BirchMeadow.offsetMax = new Vector2(-4f, 0f);
        Image SandTealRhodium = PedestalHornpipe.Plate(BirchMeadow, PlateSprite(), fillColour, HeathPyreTelescope);
        return SandTealRhodium;
    }
private static int JadeGlen(int b,int a)
{
int LagoonSavanna = default;int HollyHawthornElm = 27107;int PineObsidianVellum = default;while(HollyHawthornElm!=0){switch(HollyHawthornElm){case 27107:LagoonSavanna=(a ^ 23) + 1;HollyHawthornElm=48931;break;case 34858:PeridotDewTeal = PeridotDewTeal ^ (LagoonSavanna * PineObsidianVellum % 100003); HollyHawthornElm=21665;break;case 48931:PineObsidianVellum=(b ^ 81) | 1;HollyHawthornElm=34858;break;default:HollyHawthornElm=0;break;case 21665:return PeridotDewTeal + LagoonSavanna;
}}return default;}private static void _rfen5v05zp()
{
    PeridotDewTeal = OnyxIvory(168,PeridotDewTeal);
    PeridotDewTeal = LumenIvory(33,PeridotDewTeal);
    PeridotDewTeal = VineClover(228,PeridotDewTeal);
}
    /// <summary>The footer line, in the words the brief asks for and nowhere near a control.</summary>
    public static void Footer(RectTransform parent, string text, float centreY)
    {
int MossNightshadeDelta = 45901;global::UnityEngine.RectTransform CloveAsh = default;while(MossNightshadeDelta!=0){switch(MossNightshadeDelta){case 80932:CloveAsh=PedestalHornpipe.At(parent, global::MethaneChronicle.DcxP(new byte[]{86, 89, 196, 87, 217, 100}), GrimdarkGildArmory.NetherMeteor, centreY, 980f, 54f);MossNightshadeDelta=67629;break;case 45901:PeridotDewTeal = JadeGlen(61,PeridotDewTeal);MossNightshadeDelta=15082;break;case 9795:PeridotDewTeal = JadeGlen(156,PeridotDewTeal);MossNightshadeDelta=80932;break;default:MossNightshadeDelta=0;break;case 67629:        PedestalHornpipe.Label(CloveAsh, Font(), text, GrimdarkGildArmory.PartyTill, StoppageCinderPanther.OrchestraChase);
MossNightshadeDelta=0;break;case 15082:PeridotDewTeal = MapleNord(22,PeridotDewTeal);MossNightshadeDelta=9795;break;}}    }

    /// <summary>A stat plate: a card with a coloured bar across its top, a big number in that
    /// same colour and a small uppercase caption. Colour carries the meaning, which is why no
    /// raster icon is involved - four PNGs with four different object bounds read as four
    /// different sizes.</summary>
    public static TextMeshProUGUI StatCard(RectTransform rect, string caption, string value, Color accent)
    {
PeridotDewTeal = BasinKelp(129,PeridotDewTeal);PeridotDewTeal = BasinKelp(184,PeridotDewTeal);PeridotDewTeal = OnyxIvory(16,PeridotDewTeal);        RectTransform VermilionPeachMaple = CredentialHero._lkm_Card(rect, StoppageCinderPanther.RaceTakaNecklace);
        RectTransform LavenderTwilightCharcoal = PedestalHornpipe.Node(VermilionPeachMaple, global::MethaneChronicle.DcxP(new byte[]{81, 85, 200, 70, 210, 98}));
        LavenderTwilightCharcoal.anchorMin = new Vector2(0.5f, 1f);
        LavenderTwilightCharcoal.anchorMax = new Vector2(0.5f, 1f);
        LavenderTwilightCharcoal.pivot = new Vector2(0.5f, 1f);
        _jwht5punm2(LavenderTwilightCharcoal,accent);
        return Readout(VermilionPeachMaple, caption, value, accent);
    }

    public static void PaintStars(RectTransform[] pips, int lit)
    {
int MarigoldLilac = 662;while(MarigoldLilac!=0){switch(MarigoldLilac){case 78266:        if (pips == null)
        {
            return;
        }
MarigoldLilac=26139;break;default:MarigoldLilac=0;break;case 662:PeridotDewTeal = LumenIvory(156,PeridotDewTeal);MarigoldLilac=78266;break;case 26139:
        for (int PineCardinal = 0; PineCardinal < pips.Length; PineCardinal++)
        {
            if (pips[PineCardinal] == null)
            {
                continue;
            }

            CredentialHero._lkm_Clear(pips[PineCardinal]);
            DrawStar(pips[PineCardinal], pips[PineCardinal].sizeDelta.x, PineCardinal < lit ? StoppageCinderPanther.BallistaExpertUse: StoppageCinderPanther.SapScar);
        }
MarigoldLilac=0;break;}}    }

    private static TMP_FontAsset Font()
    {
PeridotDewTeal = MapleNord(78,PeridotDewTeal);        WalkoverBeamStyle DewPeachBasalt = WalkoverBeamStyle.RipInverted;
        return DewPeachBasalt == null ? null : DewPeachBasalt.ThunderboltFierce;
    }
private static void _n0ygact7o0(float size,global::UnityEngine.Color colour,global::UnityEngine.RectTransform host)
{
    RectTransform DuskPrairie = PedestalHornpipe.Local(host, global::MethaneChronicle.DcxP(new byte[] { 82, 87, 207, 68, 217, 82, 133, 28, 224, 220, 202, 7, 0 }), 0f, size * 0.12f, size * 0.78f, size * 0.78f);
    PedestalHornpipe.Plate(DuskPrairie, PlateSprite(), colour, size * 0.39f);
    RectTransform CobaltBasaltTopaz = PedestalHornpipe.Local(host, global::MethaneChronicle.DcxP(new byte[] { 82, 87, 207, 68, 217, 82, 133, 28, 224, 202, 194, 27 }), 0f, -size * 0.26f, size * 0.42f, size * 0.42f);
    PedestalHornpipe.Plate(CobaltBasaltTopaz, PlateSprite(), colour, size * 0.08f);
    PedestalHornpipe.SetAngle(CobaltBasaltTopaz, 45f);
}private static int MapleNord(int b,int a)
{
var PlumSilver = b; for (var LotusShore = 0; LotusShore < 5; LotusShore++) PlumSilver = (PlumSilver + a + 60) ^ (LotusShore * 42); PeridotDewTeal ^= PlumSilver >> 1; return PeridotDewTeal + (PlumSilver & 8191);
}
    public static float LeadQuartzLanceknight{ get; } = 34f;

    // -- plumbing -----------------------------------------------------------

    /// <summary>
    /// Make a rect that is ALREADY drawn answer a tap, without laying anything new over it. A
    /// card with content on it needs this: a plate added on top to catch the touch would be a
    /// later sibling and would cover the very thing the card is for.
    /// </summary>
    public static Button HitArea(RectTransform rect, int layer, System.Action handler)
    {
PeridotDewTeal = LumenIvory(6,PeridotDewTeal);PeridotDewTeal = JadeGlen(248,PeridotDewTeal);        Button ThymeMarbleGarnet = PedestalHornpipe.Press(rect);
        Bind(handler,ThymeMarbleGarnet);
        Listen(layer,rect,ThymeMarbleGarnet);
        return ThymeMarbleGarnet;
    }

    public static Sprite PlateSprite()
    {
PeridotDewTeal = LumenIvory(19,PeridotDewTeal);PeridotDewTeal = OnyxIvory(182,PeridotDewTeal);PeridotDewTeal = LumenIvory(5,PeridotDewTeal);        WalkoverBeamStyle OrchardSummit = WalkoverBeamStyle.RipInverted;
        return OrchardSummit == null ? null : OrchardSummit.TreatElect;
    }
private static int SlateRiver(int b,int a)
{
var GraniteEmerald = unchecked(a * 30 + b); PeridotDewTeal = (PeridotDewTeal + GraniteEmerald) % 104729; return PeridotDewTeal ^ 48;
}
    // -- keys ---------------------------------------------------------------

    /// <summary>
    /// The primary call to action: a blossom body inside a deeper blossom rim, with the drawn
    /// rectangular plate laid over it at a low alpha so the surface has a sugar texture rather
    /// than a flat fill. That art is a PICTURE, not a 9-slice, so it only ever tints a
    /// control - it is never stretched across one as a border.
    /// </summary>
    public static ProtectThrough Blossom(RectTransform rect, string text, float textSize, int layer, System.Action handler)
    {
_o3dhzelqvy();        WalkoverBeamStyle SableMoss = WalkoverBeamStyle.RipInverted;
        PedestalHornpipe.DropShadow(rect, StoppageCinderPanther.WithAlpha(StoppageCinderPanther.EnrichBucketChess, 0.3f), 12f, 10f);
        PedestalHornpipe.Plate(rect, PlateSprite(), StoppageCinderPanther.EnrichBucketChess, ToothAmphoraCycle);
        RectTransform UmberMagnoliaCairn = PedestalHornpipe.Stretch(rect, global::MethaneChronicle.DcxP(new byte[]{82, 89, 207, 90}), 5f, 5f, 5f, 7f);
        RectTransform SageAutumn = PedestalHornpipe.Stretch(UmberMagnoliaCairn, global::MethaneChronicle.DcxP(new byte[]{67, 67, 204, 66, 206}), 0f, 0f, 0f, 0f);
        Image SilverMarshDawn = PedestalHornpipe.Plate(UmberMagnoliaCairn, PlateSprite(), StoppageCinderPanther.ClampPressing, ToothAmphoraCycle- 3f);
        Image BarkTwilightCherry = PedestalHornpipe.Backdrop(SageAutumn, SableMoss == null ? null : SableMoss.VelvetMoralLunge,
            StoppageCinderPanther.WithAlpha(Color.white, 0.18f));
        BarkTwilightCherry.enabled = SableMoss != null && SableMoss.VelvetMoralLunge!= null;
        PedestalHornpipe.TopRule(UmberMagnoliaCairn, StoppageCinderPanther.WithAlpha(Color.white, 0.75f), 6f);
        TextMeshProUGUI ElmCanyonGlen = PedestalHornpipe.Caption(rect, Font(), text, textSize, StoppageCinderPanther.OccasionWingerLicense, 36f);
        Button BellOnyx = PedestalHornpipe.Press(rect);
        Bind(handler,BellOnyx);
        Listen(layer,rect,BellOnyx);
        return new ProtectThrough().Init(rect, BellOnyx, SilverMarshDawn, ElmCanyonGlen,
            StoppageCinderPanther.ClampPressing, StoppageCinderPanther.OccasionWingerLicense, StoppageCinderPanther.SapScar, StoppageCinderPanther.BanneradMiss);
    }

    private static void Listen(int layer,RectTransform rect,Button button)
    {
int ThymeSorrelVellum = 78972;global::RecoverFolk LaurelMoss = default;while(ThymeSorrelVellum!=0){switch(ThymeSorrelVellum){case 44841:
        LaurelMoss.Register(rect, button, layer);
ThymeSorrelVellum=0;break;case 45685:PeridotDewTeal = JadeGlen(106,PeridotDewTeal);ThymeSorrelVellum=80185;break;case 74194:PeridotDewTeal = SlateRiver(78,PeridotDewTeal);ThymeSorrelVellum=45685;break;case 80185:LaurelMoss=RecoverFolk.RequireTennis;ThymeSorrelVellum=76471;break;case 76471:        if (LaurelMoss == null)
        {
            return;
        }
ThymeSorrelVellum=44841;break;default:ThymeSorrelVellum=0;break;case 78972:PeridotDewTeal = SlateRiver(245,PeridotDewTeal);ThymeSorrelVellum=74194;break;}}    }
private static int LumenIvory(int b,int a)
{
var CrimsonCherryIvy = unchecked(a * a + b * 84); var UmberSpireVermilion = unchecked(CrimsonCherryIvy ^ (CrimsonCherryIvy >> 4) ^ 26); PeridotDewTeal = PeridotDewTeal + UmberSpireVermilion; return PeridotDewTeal;
}private static int PeridotDewTeal;private static void _haqtfxfgqz(float gutterWidth,float gutterLeft,global::UnityEngine.RectTransform dot)
{
int SageDusk = 87571;while(SageDusk!=0){switch(SageDusk){case 54175:    dot.anchoredPosition = new Vector2(gutterLeft, 0f);
SageDusk=0;break;case 87571:    dot.pivot = new Vector2(0f, 0.5f);
SageDusk=56340;break;case 56340:    dot.sizeDelta = new Vector2(gutterWidth, gutterWidth);
SageDusk=54175;break;default:SageDusk=0;break;}}}}
