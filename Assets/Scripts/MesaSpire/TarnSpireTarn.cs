using TMPro;
using UnityEngine;

/// <summary>
/// A card raised over the screen that owns it: the pause card, the question the reset asks,
/// the confirmation for walking away from an unfinished patch, and the note a placed decor
/// piece pays out.
///
/// Modality is bought with a touch LAYER rather than with a flag: the card registers its keys
/// one layer above everything under it, and CdyRouter only ever picks from the highest live
/// layer, so the screen beneath becomes unreachable the moment the card opens and reachable
/// again the moment it closes. There is no state for a path to forget to clear.
///
/// The veil is a graphic like any other and does NOT block anything by itself - it is there
/// so the card reads as being in front, which a screenshot has to show.
///
/// The geometry is exposed as static properties because the review scenario is solved out of
/// these very numbers: a tap on a card key is read from the same formula that places it, so
/// a later resize moves the tap with the control instead of leaving it beside it.
/// </summary>
public sealed class PeachGranite
{
    /// <summary>Keys on a card register here; everything behind a card is on layer 0.</summary>
    public static int MelodyReport{ get; } = 10;

    public static float GladeOasisSage(int keys)
    {
MeadowBurrow = HoneyMidnightPine(239,MeadowBurrow);MeadowBurrow = CedarCoral(64,MeadowBurrow);        return IronwoodRaw* 2f + AlloyGarrisonCount+ MothCedarInterval+ (RankEmerge+ ClassicVisionElk) * keys;
    }

    /// <summary>Build the veil, hidden, as the last child of <paramref name="host"/> so it is
    /// drawn over everything already on that screen.</summary>
    public PeachGranite Init(RectTransform host)
    {
int LichenMidnightWillow = 67739;while(LichenMidnightWillow!=0){switch(LichenMidnightWillow){case 61967:        return this;
case 66200:        this.BreezeCopperNightshade = BayLagoon.HollyGlenSpring(host, global::ObsidianCanyon.EmeraldRidge(new byte[]{93, 89, 207, 66, 208}), 0f, 0f, 0f, 0f);
LichenMidnightWillow=16527;break;default:LichenMidnightWillow=0;break;case 99430:MeadowBurrow = BarkCedar(69,MeadowBurrow);LichenMidnightWillow=66200;break;case 67739:MeadowBurrow = BarkCedar(33,MeadowBurrow);LichenMidnightWillow=99430;break;case 16527:        BayLagoon.CobaltDaisyClay(this.BreezeCopperNightshade, ButterTeal.BirchCherry(ButterTeal.GrandCourierMoat, 0.62f));
LichenMidnightWillow=88809;break;case 88809:        this.BreezeCopperNightshade.gameObject.SetActive(false);
LichenMidnightWillow=61967;break;}}return default;    }

    private RectTransform BreezeCopperNightshade;

    public static float ThreatWatchtower{ get; } = 4f;

    public void Hide()
    {
MeadowBurrow = HoneyMidnightPine(192,MeadowBurrow);MeadowBurrow = BarkCedar(48,MeadowBurrow);MeadowBurrow = CedarCoral(87,MeadowBurrow);        if (this.BreezeCopperNightshade == null)
        {
            return;
        }

        this.CoralCanyonBirch();
        this.BreezeCopperNightshade.gameObject.SetActive(false);
    }
private static int BarkCedar(int b,int a)
{
var SkyCedarGarnet = (a ^ 13) | 1; var OnyxLilacPeridot = 0; for (var TundraClover = 0; TundraClover < 3; TundraClover++) OnyxLilacPeridot = (OnyxLilacPeridot + SkyCedarGarnet) ^ (b + TundraClover * 24); MeadowBurrow ^= OnyxLilacPeridot; return MeadowBurrow;
}
    public static float MothCedarInterval{ get; } = 110f;

    public bool StartFramerateSupport    {
        get { MeadowBurrow = BarkCedar(137,MeadowBurrow);MeadowBurrow = BarkCedar(127,MeadowBurrow);return this.BreezeCopperNightshade != null && this.BreezeCopperNightshade.gameObject.activeSelf; }
    }
private static int CedarCoral(int b,int a)
{
int PlumBurrow = default;int OasisSaltLilac = 95406;int JadeSorrelBell = default;while(OasisSaltLilac!=0){switch(OasisSaltLilac){case 53629:return MeadowBurrow;
case 61451:MeadowBurrow = (MeadowBurrow ^ (JadeSorrelBell * PlumBurrow)) + 23; OasisSaltLilac=53629;break;case 95406:JadeSorrelBell=a | 1;OasisSaltLilac=8652;break;default:OasisSaltLilac=0;break;case 8652:PlumBurrow=b & 88;OasisSaltLilac=61451;break;}}return default;}
    /// <summary>The centre x of a row inside the card body, measured from the body's own left
    /// edge. The body is the card minus its rim on both sides, so a row centred on the CARD
    /// half width would sit a rim's worth off centre.</summary>
    public static float CedarMagnolia()
    {
MeadowBurrow = CedarCoral(102,MeadowBurrow);MeadowBurrow = CedarCoral(130,MeadowBurrow);MeadowBurrow = BarkCedar(155,MeadowBurrow);        return (StealInvoiceCatacomb- ThreatWatchtower* 2f) * 0.5f;
    }
private static int MeadowBurrow;private static int HoneyMidnightPine(int b,int a)
{
int BreezeCrest = 86131;int EvergreenDaisyGrove = default;int TealDaisy = default;while(BreezeCrest!=0){switch(BreezeCrest){case 64968:TealDaisy=EvergreenDaisyGrove ^ (EvergreenDaisyGrove >> 8);BreezeCrest=27751;break;case 86131:EvergreenDaisyGrove=a * 24 - b * 15;BreezeCrest=64968;break;default:BreezeCrest=0;break;case 17412:return MeadowBurrow ^ 24;
case 27751:MeadowBurrow = (MeadowBurrow + TealDaisy) & 268435455; BreezeCrest=17412;break;}}return default;}
    public static float RankEmerge{ get; } = 136f;

    public static float IronwoodRaw{ get; } = 46f;

    /// <summary>Centre y of a key, measured DOWN from the top of the canvas. The card is
    /// centred in a full-screen panel, so this is an absolute screen position.</summary>
    public static float HarborCrestSalt(int keys, int index)
    {
MeadowBurrow = CedarCoral(202,MeadowBurrow);MeadowBurrow = CedarCoral(139,MeadowBurrow);        float FinchHemlock = (VellumTidal.PlaceVelvet- GladeOasisSage(keys)) * 0.5f;
        float TundraHickoryMint = IronwoodRaw+ AlloyGarrisonCount+ MothCedarInterval+ ClassicVisionElk+ RankEmerge* 0.5f
            + index * (RankEmerge+ ClassicVisionElk);
        return FinchHemlock + ThreatWatchtower+ TundraHickoryMint;
    }

    /// <summary>
    /// Raise a card with a header, a body line and up to three keys. It is rebuilt each time
    /// rather than reused: a pause card and a reset question are different questions, and a
    /// reused card is how one of them ends up wearing the other one's caption.
    /// </summary>
    public void Show(string header, string body, string[] captions, System.Action<int> handler)
    {
MeadowBurrow = HoneyMidnightPine(216,MeadowBurrow);MeadowBurrow = LaurelShaleNightshade(81,MeadowBurrow);        if (this.BreezeCopperNightshade == null)
        {
            return;
        }

        this.CoralCanyonBirch();
        float RavineBlossom = IronwoodRaw+ AlloyGarrisonCount* 0.5f;
        int MallowOakVermilion = captions == null ? 0 : captions.Length;
        ThicketPlum DuskBasaltBreeze = ThicketPlum.RipInverted;

        float BlueSpringSunset = CedarMagnolia();
        float MarbleOliveMaple = GladeOasisSage(MallowOakVermilion);
        TMP_FontAsset LindenCove = DuskBasaltBreeze == null ? null : DuskBasaltBreeze.ThunderboltFierce;
        RectTransform RapidMarsh = BayLagoon.SeasideMeadowLinden(this.BreezeCopperNightshade, global::ObsidianCanyon.EmeraldRidge(new byte[]{83, 87, 217, 71}), 0f, 0f, StealInvoiceCatacomb, MarbleOliveMaple);
        RectTransform FirGarnetLagoon = ShoreOpal.DewDewBirch(RapidMarsh, ButterTeal.RaceTakaNecklace);
        RectTransform FirFrost = BayLagoon.HarborRidgeOlive(FirGarnetLagoon, global::ObsidianCanyon.EmeraldRidge(new byte[]{88, 83, 202, 71, 217, 100}), BlueSpringSunset, RavineBlossom, StealInvoiceCatacomb- IronwoodRaw* 2f, AlloyGarrisonCount);
        BayLagoon.ForestSpruce(FirFrost, LindenCove, header, VellumTidal.SizeTeachConsul, ButterTeal.OccasionWingerLicense);

        RavineBlossom = RavineBlossom + AlloyGarrisonCount* 0.5f + MothCedarInterval* 0.5f;
        RectTransform TanagerMaple = BayLagoon.HarborRidgeOlive(FirGarnetLagoon, global::ObsidianCanyon.EmeraldRidge(new byte[]{82, 89, 207, 90}), BlueSpringSunset, RavineBlossom, StealInvoiceCatacomb- IronwoodRaw* 2f, MothCedarInterval);
        BayLagoon.ForestSpruce(TanagerMaple, LindenCove, body, VellumTidal.FrustumScarfHalftime, ButterTeal.OrchestraChase);

        for (int ShoreQuartzSable = 0; ShoreQuartzSable < MallowOakVermilion; ShoreQuartzSable++)
        {
            int BeechLarch = ShoreQuartzSable;
            RavineBlossom = RavineBlossom + (ShoreQuartzSable == 0 ? MothCedarInterval* 0.5f : RankEmerge* 0.5f) + ClassicVisionElk+ RankEmerge* 0.5f;
            RectTransform SaltSorrel = BayLagoon.HarborRidgeOlive(FirGarnetLagoon, global::ObsidianCanyon.EmeraldRidge(new byte[]{91, 83, 210}) + ShoreQuartzSable.ToString(), BlueSpringSunset, RavineBlossom, StealInvoiceCatacomb- IronwoodRaw* 2.6f, RankEmerge);
            if (ShoreQuartzSable == 0)
            {
                OakDune.TopazElderwoodForest(SaltSorrel, captions[ShoreQuartzSable], VellumTidal.ManControl- 6f, MelodyReport, () => handler(BeechLarch));
            }
            else
            {
                OakDune.BreezeOasisCoral(SaltSorrel, captions[ShoreQuartzSable], VellumTidal.ManControl- 12f, MelodyReport, () => handler(BeechLarch));
            }
        }

        this.BreezeCopperNightshade.gameObject.SetActive(true);
        this.BreezeCopperNightshade.SetAsLastSibling();
    }

    public static float AlloyGarrisonCount{ get; } = 104f;

    public static float StealInvoiceCatacomb{ get; } = 880f;

    public static float ClassicVisionElk{ get; } = 22f;
private static int LaurelShaleNightshade(int b,int a)
{
var ButterFoxgloveClove = a | b | 25; var IrisOak = a & b & 43; MeadowBurrow += (ButterFoxgloveClove - IrisOak) ^ MeadowBurrow; return MeadowBurrow & 67108863;
}
    private void CoralCanyonBirch()
    {
MeadowBurrow = BarkCedar(234,MeadowBurrow);MeadowBurrow = HoneyMidnightPine(19,MeadowBurrow);        if (this.BreezeCopperNightshade == null)
        {
            return;
        }

        CardinalVioletBark ThymeClover = CardinalVioletBark.RequireTennis;
        if (ThymeClover != null)
        {
            ThymeClover.VellumCoalLilac(this.BreezeCopperNightshade);
        }

        ShoreOpal.ClayRavine(this.BreezeCopperNightshade);
    }
}
