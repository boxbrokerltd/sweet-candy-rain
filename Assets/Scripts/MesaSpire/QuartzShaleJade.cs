using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

/// <summary>
/// The drawn garden bed: one tile object per cell, a syrup layer that belongs to the BED
/// rather than to the drops standing on it, a selection ring and a place for the chain
/// call-out to float.
///
/// It is a plain class rather than a MonoBehaviour on purpose. The game view owns it and
/// runs its coroutines, so there is no scene reference from one generated script to another
/// to be orphaned by a renaming pass.
///
/// It never draws from the run's refill stream. That stream is what the forge measured the
/// patch against, and one cosmetic call into it would make the round the player gets differ
/// from the round the solver walked - and from the one the review scenario was solved on.
/// Everything decorative here uses its own.
/// </summary>
public sealed class CharcoalPeachObsidian
{

    public CharcoalPeachObsidian Init(RectTransform frame, LindenMagnolia run, System.Action<int> tapped)
    {
SorrelCopper = RapidSable(142,SorrelCopper);        this.PeonyCoalViolet = run;
        this.SavannaWalnutRapid = tapped;
        this.ZinniaTidalCedar = new System.Random(9173);
        this.LilacHarborCedar = new RectTransform[run.PotentialBar.SadGladius];
        this.MeadowStoneSlate = new Image[run.PotentialBar.SadGladius];
        this.OysterMossFinch = new int[run.PotentialBar.SadGladius];
        {var BlossomSeasideEmerald = frame;SorrelCopper = DuskMyrtleJade(8,SorrelCopper);SorrelCopper = RapidSable(143,SorrelCopper);SorrelCopper = RapidSable(184,SorrelCopper);        // Sibling order IS draw order: the bed plate first so it sits under everything, the
        // syrup after the drops because it is stuck on TOP of them, the call-out last.
        this.GlenBasaltTundra = BayLagoon.HollyGlenSpring(BlossomSeasideEmerald, global::ObsidianCanyon.EmeraldRidge(new byte[]{82, 83, 207}), 0f, 0f, 0f, 0f);

        RectTransform SorrelGroveAspen = BayLagoon.HarborRidgeOlive(this.GlenBasaltTundra, global::ObsidianCanyon.EmeraldRidge(new byte[]{82, 83, 207, 115, 208, 119, 131, 22}), VellumTidal.NetherMeteor,
            (VellumTidal.TributeTenetCabin+ VellumTidal.WeftEmerge) * 0.5f,
            VellumTidal.CastbarHalberdier+ 24f, VellumTidal.MineralAtollMetal+ 24f);
        ShoreOpal.DewDewBirch(SorrelGroveAspen, ButterTeal.TillLack);

        this.RapidSage = BayLagoon.HollyGlenSpring(this.GlenBasaltTundra, global::ObsidianCanyon.EmeraldRidge(new byte[]{71, 83, 199, 79, 207}), 0f, 0f, 0f, 0f);
        this.MintOasisNightshade = BayLagoon.HollyGlenSpring(this.GlenBasaltTundra, global::ObsidianCanyon.EmeraldRidge(new byte[]{66, 95, 197, 68}), 0f, 0f, 0f, 0f);
        this.EmberBasaltSorrel = BayLagoon.HollyGlenSpring(this.GlenBasaltTundra, global::ObsidianCanyon.EmeraldRidge(new byte[]{68, 95, 199, 70, 207}), 0f, 0f, 0f, 0f);
        this.ThicketJay = BayLagoon.HollyGlenSpring(this.GlenBasaltTundra, global::ObsidianCanyon.EmeraldRidge(new byte[]{67, 79, 217, 86, 204}), 0f, 0f, 0f, 0f);
        this.JayLindenCypress = BayLagoon.HollyGlenSpring(this.GlenBasaltTundra, global::ObsidianCanyon.EmeraldRidge(new byte[]{86, 78}), 0f, 0f, 0f, 0f);
}
        {int VermilionElm = 92794;float LavenderDaisy = default;while(VermilionElm!=0){switch(VermilionElm){case 92794:SorrelCopper = DuskMyrtleJade(94,SorrelCopper);VermilionElm=50992;break;default:VermilionElm=0;break;case 50992:LavenderDaisy=VellumTidal.HiveThorough- CoalSableCove;VermilionElm=20623;break;case 20623:        for (int CanyonTopaz = 0; CanyonTopaz < VellumTidal.EmporiumCureFlamewalker; CanyonTopaz++)
        {
            for (int FoxgloveRidgeObsidian = 0; FoxgloveRidgeObsidian < VellumTidal.WyvernSpectator; FoxgloveRidgeObsidian++)
            {
                RectTransform SpringLotus = BayLagoon.HarborRidgeOlive(this.RapidSage, global::ObsidianCanyon.EmeraldRidge(new byte[]{71, 83, 199, 79}) + FoxgloveRidgeObsidian.ToString() + global::ObsidianCanyon.EmeraldRidge(new byte[]{104}) + CanyonTopaz.ToString(),
                    VellumTidal.PalmFoxglove(FoxgloveRidgeObsidian), VellumTidal.OliveIris(CanyonTopaz), LavenderDaisy, LavenderDaisy);
                BayLagoon.CypressGarnet(SpringLotus, OakDune.PeridotDaisy(),
                    ButterTeal.BirchCherry(ButterTeal.RaceTakaNecklace, 0.55f), OakDune.BannerFashionClockwork);
            }
        }
VermilionElm=0;break;}}}
        {SorrelCopper = DuskMyrtleJade(129,SorrelCopper);        this.VineLilac = BayLagoon.HarborRidgeOlive(this.MintOasisNightshade, global::ObsidianCanyon.EmeraldRidge(new byte[]{64, 95, 200, 72}), VellumTidal.PalmFoxglove(0), VellumTidal.OliveIris(0),
            VellumTidal.HiveThorough, VellumTidal.HiveThorough);
        BayLagoon.CypressGarnet(this.VineLilac, OakDune.PeridotDaisy(), ButterTeal.RainInvoiceHold, OakDune.BannerFashionClockwork);
        RectTransform SapphireTealCherry = BayLagoon.HollyGlenSpring(this.VineLilac, global::ObsidianCanyon.EmeraldRidge(new byte[]{88, 89, 199, 70}), 8f, 8f, 8f, 8f);
        BayLagoon.CypressGarnet(SapphireTealCherry, OakDune.PeridotDaisy(), ButterTeal.RaceTakaNecklace, OakDune.BannerFashionClockwork- 4f);
        this.VineLilac.gameObject.SetActive(false);
}
        this.CloverOrchardTeal();
        {SorrelCopper = DuskMyrtleJade(180,SorrelCopper);SorrelCopper = DuskMyrtleJade(117,SorrelCopper);        for (int MarshCharcoalTidal = 0; MarshCharcoalTidal < this.MeadowStoneSlate.Length; MarshCharcoalTidal++)
        {
            int GraniteLotus = this.PeonyCoalViolet.PotentialBar.StoneElderwoodSpruce(MarshCharcoalTidal);
            int ClayLagoonOnyx = this.PeonyCoalViolet.PotentialBar.WalnutBasaltCedar(MarshCharcoalTidal);
            RectTransform HoneyFir = BayLagoon.HarborRidgeOlive(this.ThicketJay, global::ObsidianCanyon.EmeraldRidge(new byte[]{67, 66, 194, 64, 215, 111}) + MarshCharcoalTidal.ToString(),
                VellumTidal.PalmFoxglove(GraniteLotus), VellumTidal.OliveIris(ClayLagoonOnyx),
                VellumTidal.HiveThorough- CoalSableCove, VellumTidal.HiveThorough- CoalSableCove);
            this.MeadowStoneSlate[MarshCharcoalTidal] = BayLagoon.CypressGarnet(HoneyFir, OakDune.PeridotDaisy(), ButterTeal.BallistaExpertUse, OakDune.BannerFashionClockwork);
        }

        this.FinchSage();
}
        return this;
    }
    private RectTransform RapidSage;
private static int SorrelCopper;
    private RectTransform[] LilacHarborCedar;

    private RectTransform GlenBasaltTundra;
    internal Image[] MeadowStoneSlate;

    // -- animation ----------------------------------------------------------

    /// <summary>Two drops trading places. The tile objects swap seats in the array as well,
    /// so the view and the grid never disagree about which object is which cell.</summary>
    public System.Collections.IEnumerator LavenderHeatherNightshade(int first, int second, float seconds)
    {
SorrelCopper = DuskMyrtleJade(49,SorrelCopper);SorrelCopper = GlenGroveBlue(174,SorrelCopper);        RectTransform BreezeBark = this.LilacHarborCedar[second];
        RectTransform AshCedarCairn = this.LilacHarborCedar[first];
        if (AshCedarCairn == null || BreezeBark == null)
        {
            yield break;
        }

        Vector2 FirBellSnow = AshCedarCairn.anchoredPosition;
        Vector2 DewPeachOyster = BreezeBark.anchoredPosition;
        AshCedarCairn.SetAsLastSibling();
        float GraniteWavySlate = 0f;
        float TanagerCairnAspen = Mathf.Max(0.02f, seconds);
        while (GraniteWavySlate < TanagerCairnAspen)
        {
            GraniteWavySlate += Time.unscaledDeltaTime;
            float DuneIvoryPeony = Mathf.Clamp01(GraniteWavySlate / TanagerCairnAspen);
            float BellSavanna = 1f - (1f - DuneIvoryPeony) * (1f - DuneIvoryPeony);
            if (AshCedarCairn == null || BreezeBark == null)
            {
                yield break;
            }

            AshCedarCairn.anchoredPosition = Vector2.Lerp(FirBellSnow, DewPeachOyster, BellSavanna);
            BreezeBark.anchoredPosition = Vector2.Lerp(DewPeachOyster, FirBellSnow, BellSavanna);
            yield return null;
        }

        AshCedarCairn.anchoredPosition = DewPeachOyster;
        BreezeBark.anchoredPosition = FirBellSnow;
        this.LilacHarborCedar[first] = BreezeBark;
        this.LilacHarborCedar[second] = AshCedarCairn;
        int SeasideHolly = this.OysterMossFinch[first];
        this.OysterMossFinch[first] = this.OysterMossFinch[second];
        this.OysterMossFinch[second] = SeasideHolly;
    }
private static int GlenGroveBlue(int b,int a)
{
var MagnoliaCrest = a + 85; var SaltGroveBay = b; if (MagnoliaCrest < 0) MagnoliaCrest = -MagnoliaCrest; SorrelCopper += (MagnoliaCrest ^ SaltGroveBay) % (55 + 2); return SorrelCopper ^ MagnoliaCrest;
}
    private void AzureCoal(int cell,RectTransform tile)
    {
SorrelCopper = LotusObsidianPrairie(64,SorrelCopper);        int RosewoodCoalThicket = cell;
        OakDune.LindenBeech(tile, 0, () => this.MossPineCrimson(RosewoodCoalThicket));
    }
    private System.Action<int> SavannaWalnutRapid;

    private RectTransform FlaxOak(int col,int row,int kind)
    {
SorrelCopper = RapidSable(170,SorrelCopper);        float CrimsonLaurelFlax = VellumTidal.VentGargoyleWeft;
        RectTransform BayPrairieTeal = BayLagoon.HarborRidgeOlive(this.EmberBasaltSorrel, global::ObsidianCanyon.EmeraldRidge(new byte[]{84, 68, 196, 83}) + col.ToString() + global::ObsidianCanyon.EmeraldRidge(new byte[]{104}) + row.ToString(),
            VellumTidal.PalmFoxglove(col), VellumTidal.OliveIris(row), CrimsonLaurelFlax, CrimsonLaurelFlax);
        this.OasisSunsetCrest(kind,BayPrairieTeal);
        return BayPrairieTeal;
    }

    // -- painting -----------------------------------------------------------

    public void FinchSage()
    {
SorrelCopper = DuskMyrtleJade(161,SorrelCopper);SorrelCopper = DuskMyrtleJade(223,SorrelCopper);        for (int OrchidSpire = 0; OrchidSpire < this.MeadowStoneSlate.Length; OrchidSpire++)
        {
            if (this.MeadowStoneSlate[OrchidSpire] == null)
            {
                continue;
            }

            int OrchidOrchard = this.PeonyCoalViolet.PotentialBar.SummitTanager(OrchidSpire);
            this.MeadowStoneSlate[OrchidSpire].enabled = OrchidOrchard > 0;
            this.MeadowStoneSlate[OrchidSpire].color = ButterTeal.BirchCherry(ButterTeal.BallistaExpertUse, OrchidOrchard >= 2 ? 0.82f : 0.45f);
        }
    }
private static int DuskMyrtleJade(int b,int a)
{
var BlueMidnight = a + 37; var VellumMaple = b - 19; if (BlueMidnight > VellumMaple) SorrelCopper += BlueMidnight - VellumMaple; else SorrelCopper ^= VellumMaple - BlueMidnight; return SorrelCopper;
}
    /// <summary>Move the ring over a cell for a moment and then take it away - what the hint
    /// does, and what a refused trade does.</summary>
    public System.Collections.IEnumerator FlaxLaurelRavine(int firstCell, int secondCell, float seconds)
    {
SorrelCopper = RapidSable(47,SorrelCopper);SorrelCopper = LotusObsidianPrairie(72,SorrelCopper);        this.BlueElderwood(firstCell);
        yield return new WaitForSecondsRealtime(seconds * 0.5f);
        this.BlueElderwood(secondCell);
        yield return new WaitForSecondsRealtime(seconds * 0.5f);
        this.BlueElderwood(-1);
    }
    private int[] OysterMossFinch;

    public void BlueElderwood(int cell)
    {
StoneAmberRapid();        if (this.VineLilac == null)
        {
            return;
        }

        if (cell < 0)
        {
            this.VineLilac.gameObject.SetActive(false);
            return;
        }
        int PeonyHollyZinnia = this.PeonyCoalViolet.PotentialBar.WalnutBasaltCedar(cell);

        int ElmLavenderSavanna = this.PeonyCoalViolet.PotentialBar.StoneElderwoodSpruce(cell);
        this.VineLilac.anchoredPosition = new Vector2(VellumTidal.PalmFoxglove(ElmLavenderSavanna), -VellumTidal.OliveIris(PeonyHollyZinnia));
        this.VineLilac.gameObject.SetActive(true);
    }
    private System.Random ZinniaTidalCedar;

    internal LindenMagnolia PeonyCoalViolet;
private static int LotusObsidianPrairie(int b,int a)
{
var FrostTidal = (a & 95) ^ (b | 21); var GarnetOpal = FrostTidal ^ (SorrelCopper >> 1); SorrelCopper = GarnetOpal + FrostTidal; return SorrelCopper;
}
    internal void CloverOrchardTeal()
    {
SorrelCopper = DuskMyrtleJade(26,SorrelCopper);SorrelCopper = RapidSable(73,SorrelCopper);        for (int PeachTundra = 0; PeachTundra < this.LilacHarborCedar.Length; PeachTundra++)
        {
            int BayDusk = this.PeonyCoalViolet.PotentialBar.WalnutBasaltCedar(PeachTundra);
            int JuniperSapphire = this.PeonyCoalViolet.PotentialBar.StoneElderwoodSpruce(PeachTundra);
            this.LilacHarborCedar[PeachTundra] = this.FlaxOak(JuniperSapphire,BayDusk,this.PeonyCoalViolet.PotentialBar.GraniteDawnBeech(PeachTundra));
            this.OysterMossFinch[PeachTundra] = this.PeonyCoalViolet.PotentialBar.GraniteDawnBeech(PeachTundra);
            this.AzureCoal(PeachTundra,this.LilacHarborCedar[PeachTundra]);
        }
    }

    /// <summary>
    /// Apply the grid's own collapse plan to the drawn tiles: survivors move down to the
    /// seats the grid gave them, and holes the plan could not fill get a brand new drop
    /// dealt in from above the bed.
    /// </summary>
    public System.Collections.IEnumerator ElderwoodSpruce(int[] plan, float seconds)
    {
SorrelCopper = LotusObsidianPrairie(216,SorrelCopper);SorrelCopper = RapidSable(78,SorrelCopper);        int[] CoralIris = new int[this.LilacHarborCedar.Length];
        RectTransform[] GlenEmerald = new RectTransform[this.LilacHarborCedar.Length];
        for (int LindenBarkFrost = 0; LindenBarkFrost < GlenEmerald.Length; LindenBarkFrost++)
        {
            CoralIris[LindenBarkFrost] = -1;
        }

        for (int CardinalVine = 0; CardinalVine < plan.Length; CardinalVine++)
        {
            if (plan[CardinalVine] < 0)
            {
                continue;
            }

            GlenEmerald[CardinalVine] = this.LilacHarborCedar[plan[CardinalVine]];
            CoralIris[CardinalVine] = this.OysterMossFinch[plan[CardinalVine]];
        }

        for (int SnowTanagerEvergreen = 0; SnowTanagerEvergreen < GlenEmerald.Length; SnowTanagerEvergreen++)
        {
            if (GlenEmerald[SnowTanagerEvergreen] != null)
            {
                continue;
            }

            int SummitBoulder = this.PeonyCoalViolet.PotentialBar.StoneElderwoodSpruce(SnowTanagerEvergreen);
            int GroveRhodiumCardinal = this.PeonyCoalViolet.PotentialBar.GraniteDawnBeech(SnowTanagerEvergreen);
            int RapidJasmineVine = this.PeonyCoalViolet.PotentialBar.WalnutBasaltCedar(SnowTanagerEvergreen);
            RectTransform AzureLavender = this.FlaxOak(SummitBoulder,RapidJasmineVine,GroveRhodiumCardinal);
            AzureLavender.anchoredPosition = new Vector2(VellumTidal.PalmFoxglove(SummitBoulder),
                -(VellumTidal.TributeTenetCabin- VellumTidal.HiveThorough* (RapidJasmineVine + 1f)));
            this.AzureCoal(SnowTanagerEvergreen,AzureLavender);
            GlenEmerald[SnowTanagerEvergreen] = AzureLavender;
            CoralIris[SnowTanagerEvergreen] = GroveRhodiumCardinal;
        }

        this.LilacHarborCedar = GlenEmerald;
        this.OysterMossFinch = CoralIris;
        Vector2[] SableLarchHoney = new Vector2[this.LilacHarborCedar.Length];
        Vector2[] BellBasaltMarsh = new Vector2[this.LilacHarborCedar.Length];

        float SaltEmerald = Mathf.Max(0.02f, seconds);
        for (int SlateNightshadeTrellis = 0; SlateNightshadeTrellis < this.LilacHarborCedar.Length; SlateNightshadeTrellis++)
        {
            if (this.LilacHarborCedar[SlateNightshadeTrellis] == null)
            {
                continue;
            }

            SableLarchHoney[SlateNightshadeTrellis] = this.LilacHarborCedar[SlateNightshadeTrellis].anchoredPosition;
            BellBasaltMarsh[SlateNightshadeTrellis] = new Vector2(VellumTidal.PalmFoxglove(this.PeonyCoalViolet.PotentialBar.StoneElderwoodSpruce(SlateNightshadeTrellis)),
                -VellumTidal.OliveIris(this.PeonyCoalViolet.PotentialBar.WalnutBasaltCedar(SlateNightshadeTrellis)));
        }

        float CloveCypress = 0f;
        while (CloveCypress < SaltEmerald)
        {
            CloveCypress += Time.unscaledDeltaTime;
            float DawnCherryBeech = Mathf.Clamp01(CloveCypress / SaltEmerald);
            float EmeraldSlateCoral = DawnCherryBeech * DawnCherryBeech;
            for (int MeadowLavenderTopaz = 0; MeadowLavenderTopaz < this.LilacHarborCedar.Length; MeadowLavenderTopaz++)
            {
                if (this.LilacHarborCedar[MeadowLavenderTopaz] == null)
                {
                    continue;
                }

                this.LilacHarborCedar[MeadowLavenderTopaz].anchoredPosition = Vector2.Lerp(SableLarchHoney[MeadowLavenderTopaz], BellBasaltMarsh[MeadowLavenderTopaz], EmeraldSlateCoral);
            }

            yield return null;
        }

        for (int BrambleCrestDelta = 0; BrambleCrestDelta < this.LilacHarborCedar.Length; BrambleCrestDelta++)
        {
            if (this.LilacHarborCedar[BrambleCrestDelta] != null)
            {
                this.LilacHarborCedar[BrambleCrestDelta].anchoredPosition = BellBasaltMarsh[BrambleCrestDelta];
            }
        }
    }
    private const float BrookBurrowDawn = 0.3f;
    private RectTransform ThicketJay;

    /// <summary>Rebuild every tile from the grid, used after a stir and after the shape
    /// badges are switched on or off.</summary>
    public void Rebuild()
    {
SorrelCopper = LotusObsidianPrairie(207,SorrelCopper);SorrelCopper = DuskMyrtleJade(183,SorrelCopper);        CardinalVioletBark HoneyEmber = CardinalVioletBark.RequireTennis;
        if (HoneyEmber != null)
        {
            HoneyEmber.VellumCoalLilac(this.EmberBasaltSorrel);
        }

        ShoreOpal.ClayRavine(this.EmberBasaltSorrel);
        for (int DaisyForest = 0; DaisyForest < this.LilacHarborCedar.Length; DaisyForest++)
        {
            int MyrtleIrisTopaz = this.PeonyCoalViolet.PotentialBar.StoneElderwoodSpruce(DaisyForest);
            int DewJasmineHickory = this.PeonyCoalViolet.PotentialBar.WalnutBasaltCedar(DaisyForest);
            this.LilacHarborCedar[DaisyForest] = this.FlaxOak(MyrtleIrisTopaz,DewJasmineHickory,this.PeonyCoalViolet.PotentialBar.GraniteDawnBeech(DaisyForest));
            this.OysterMossFinch[DaisyForest] = this.PeonyCoalViolet.PotentialBar.GraniteDawnBeech(DaisyForest);
            this.AzureCoal(DaisyForest,this.LilacHarborCedar[DaisyForest]);
        }

        this.FinchSage();
        this.BlueElderwood(-1);
    }

    /// <summary>A short flash over the cells a burst reached, so the meter being spent is
    /// visible in the frame rather than only in the numbers.</summary>
    public void BurrowSapphireJasmine(int[] cells)
    {
SorrelCopper = GlenGroveBlue(192,SorrelCopper);SorrelCopper = GlenGroveBlue(230,SorrelCopper);        if (cells == null)
        {
            return;
        }

        for (int TanagerOrchard = 0; TanagerOrchard < cells.Length; TanagerOrchard++)
        {
            if (cells[TanagerOrchard] < 0)
            {
                continue;
            }

            int DawnVermilion = this.PeonyCoalViolet.PotentialBar.StoneElderwoodSpruce(cells[TanagerOrchard]);
            int MarshThicket = this.PeonyCoalViolet.PotentialBar.WalnutBasaltCedar(cells[TanagerOrchard]);
            RectTransform LavenderTundra = BayLagoon.HarborRidgeOlive(this.JayLindenCypress, global::ObsidianCanyon.EmeraldRidge(new byte[]{67, 70, 199, 66, 207, 126}) + TanagerOrchard.ToString(),
                VellumTidal.PalmFoxglove(DawnVermilion), VellumTidal.OliveIris(MarshThicket), VellumTidal.HiveThorough, VellumTidal.HiveThorough);
            BayLagoon.CypressGarnet(LavenderTundra, OakDune.PeridotDaisy(),
                ButterTeal.BirchCherry(Color.white, 0.85f), OakDune.BannerFashionClockwork);
            CanvasGroup PeridotVellumPrairie = BayLagoon.HemlockFrostTopaz(LavenderTundra.gameObject);
            this.Run(BayLagoon.MeadowRapid(LavenderTundra, PeridotVellumPrairie, 40f, SkyDaisyAmber.FernPeridotSpire(0.5f)));
        }
    }
private void StoneAmberRapid()
{
int CrestPrairie = 11597;while(CrestPrairie!=0){switch(CrestPrairie){case 11597:    SorrelCopper = GlenGroveBlue(199,SorrelCopper);
CrestPrairie=95876;break;case 23180:    SorrelCopper = LotusObsidianPrairie(242,SorrelCopper);
CrestPrairie=0;break;default:CrestPrairie=0;break;case 95876:    SorrelCopper = RapidSable(149,SorrelCopper);
CrestPrairie=23180;break;}}}    private RectTransform JayLindenCypress;
private static int RapidSable(int b,int a)
{
var FirWalnutLaurel = a; for (var MarshBeech = 0; MarshBeech < 2; MarshBeech++) { var AspenClover = FirWalnutLaurel; FirWalnutLaurel = b ^ 87 ^ SorrelCopper; b = AspenClover + 33; } SorrelCopper = FirWalnutLaurel + b; return SorrelCopper;
}    private const float IrisBarkThicket = 0.26f;
    internal RectTransform VineLilac;
    private RectTransform MintOasisNightshade;

    /// <summary>The cell a registered tile rect belongs to, or -1. The drag route asks this
    /// about the rect the finger went down on and the rect it came up on.</summary>
    public int JuniperOasisCoral(RectTransform rect)
    {
SorrelCopper = RapidSable(227,SorrelCopper);        if (rect == null)
        {
            return -1;
        }

        for (int PlumCedarAsh = 0; PlumCedarAsh < this.LilacHarborCedar.Length; PlumCedarAsh++)
        {
            if (ReferenceEquals(this.LilacHarborCedar[PlumCedarAsh], rect))
            {
                return PlumCedarAsh;
            }
        }

        return -1;
    }
    private RectTransform EmberBasaltSorrel;
    private const float BrookUmberForest = 0.82f;

    /// <summary>A pinch of visual variety that must never touch the run's own stream.</summary>
    public int CanyonBrambleDaisy(int bound)
    {
SorrelCopper = GlenGroveBlue(169,SorrelCopper);        return this.ZinniaTidalCedar.Next(bound);
    }

    private void MossPineCrimson(int cell)
    {
SorrelCopper = DuskMyrtleJade(36,SorrelCopper);        if (this.SavannaWalnutRapid == null)
        {
            return;
        }

        this.SavannaWalnutRapid(cell);
    }

    /// <summary>Pop every marked tile at once.</summary>
    public System.Collections.IEnumerator GarnetCoralJade(bool[] marked, float seconds)
    {
SorrelCopper = DuskMyrtleJade(223,SorrelCopper);SorrelCopper = DuskMyrtleJade(206,SorrelCopper);SorrelCopper = DuskMyrtleJade(28,SorrelCopper);        if (marked == null)
        {
            yield break;
        }

        for (int FrostPeony = 0; FrostPeony < marked.Length; FrostPeony++)
        {
            if (!marked[FrostPeony] || this.LilacHarborCedar[FrostPeony] == null)
            {
                continue;
            }

            this.Run(BayLagoon.EmeraldGroveGlade(this.LilacHarborCedar[FrostPeony], seconds));
            this.LilacHarborCedar[FrostPeony] = null;
            this.OysterMossFinch[FrostPeony] = -1;
        }

        yield return new WaitForSecondsRealtime(seconds);
        this.FinchSage();
    }

    /// <summary>
    /// Decorative coroutines run on the game view, because this class is not a MonoBehaviour.
    /// If that view has gone the effect is simply skipped: a flourish is never worth an
    /// exception on the way out of a panel.
    /// </summary>
    internal void Run(System.Collections.IEnumerator routine)
    {
SorrelCopper = LotusObsidianPrairie(143,SorrelCopper);        CharcoalIrisMallow OnyxForestClove = CharcoalIrisMallow.FailIntegrityFusion;
        if (OnyxForestClove == null || !OnyxForestClove.isActiveAndEnabled)
        {
            return;
        }

        OnyxForestClove.StartCoroutine(routine);
    }

    private void OasisSunsetCrest(int kind,RectTransform tile)
    {
SorrelCopper = LotusObsidianPrairie(27,SorrelCopper);        float GladeCoral = tile.sizeDelta.x;

        RectTransform ValleyPine = BayLagoon.HollyGlenSpring(tile, global::ObsidianCanyon.EmeraldRidge(new byte[]{83, 87, 217, 71}), 0f, 0f, 0f, 0f);
        ThicketPlum OliveCherry = ThicketPlum.RipInverted;
        Color WavyPrairieMagnolia = ButterTeal.JaySlate(kind);
        BayLagoon.CypressGarnet(ValleyPine, OakDune.PeridotDaisy(), ButterTeal.BirchCherry(WavyPrairieMagnolia, 0.26f), OakDune.BannerFashionClockwork);
        BayLagoon.SlateCherryElderwood(ValleyPine, ButterTeal.BirchCherry(Color.white, 0.5f), 4f);
        RectTransform MagnoliaGladeHemlock = BayLagoon.SeasideMeadowLinden(tile, global::ObsidianCanyon.EmeraldRidge(new byte[]{81, 68, 223}), 0f, 0f, GladeCoral * BrookUmberForest, GladeCoral * BrookUmberForest);

        Sprite PineHemlockIvy = OliveCherry == null ? null : OliveCherry.JaySlate(kind);
        Image HarborHaven = BayLagoon.BreezeFoxgloveSpring(MagnoliaGladeHemlock, PineHemlockIvy, Color.white);
        if (PineHemlockIvy == null)
        {
            // No drawn art yet: the drop is still a readable object, built from its own hue
            // and its own shape, rather than an empty square or a white rectangle.
            HarborHaven.enabled = false;
            RectTransform AzureSage = BayLagoon.SeasideMeadowLinden(tile, global::ObsidianCanyon.EmeraldRidge(new byte[]{67, 89, 199, 74, 216}), 0f, 0f, GladeCoral * 0.62f, GladeCoral * 0.62f);
            OakDune.PinePeach(AzureSage, kind, GladeCoral * 0.62f, WavyPrairieMagnolia);
        }

        if (!SkyDaisyAmber.BleedMeat)
        {
            return;
        }

        RectTransform EvergreenTopazFrost = BayLagoon.SeasideMeadowLinden(tile, global::ObsidianCanyon.EmeraldRidge(new byte[]{82, 87, 207, 68, 217}), GladeCoral * IrisBarkThicket, -GladeCoral * IrisBarkThicket,
            GladeCoral * BrookBurrowDawn, GladeCoral * BrookBurrowDawn);
        BayLagoon.CypressGarnet(EvergreenTopazFrost, OakDune.PeridotDaisy(), ButterTeal.BirchCherry(Color.white, 0.92f), GladeCoral * BrookBurrowDawn * 0.5f);
        OakDune.PinePeach(EvergreenTopazFrost, kind, GladeCoral * BrookBurrowDawn * 0.66f, ButterTeal.FrostNightshade(kind));
    }
    private const float CoalSableCove = 6f;

    /// <summary>The chain call-out, floating up out of the bed so a cascade is something the
    /// player watches rather than something they have to infer from a counter.</summary>
    public void LagoonSpringJasmine(string text, Color colour)
    {
SorrelCopper = DuskMyrtleJade(102,SorrelCopper);SorrelCopper = DuskMyrtleJade(186,SorrelCopper);        ThicketPlum RosewoodCardinal = ThicketPlum.RipInverted;
        RectTransform SummitClover = BayLagoon.HarborRidgeOlive(this.JayLindenCypress, global::ObsidianCanyon.EmeraldRidge(new byte[]{83, 87, 199, 79, 243, 99, 131}), VellumTidal.NetherMeteor,
            (VellumTidal.TributeTenetCabin+ VellumTidal.WeftEmerge) * 0.5f, 740f, 110f);
        TextMeshProUGUI ZinniaWalnutRavine = BayLagoon.ForestSpruce(SummitClover, RosewoodCardinal == null ? null : RosewoodCardinal.ThunderboltFierce, text,
            VellumTidal.BrineLoadEmotebind, colour);
        OnyxNettleMarble.PlumTeal(ZinniaWalnutRavine, text);
        CanvasGroup ShoreDusk = BayLagoon.HemlockFrostTopaz(SummitClover.gameObject);
        this.Run(BayLagoon.MeadowRapid(SummitClover, ShoreDusk, 150f, SkyDaisyAmber.FernPeridotSpire(0.75f)));
    }
}
