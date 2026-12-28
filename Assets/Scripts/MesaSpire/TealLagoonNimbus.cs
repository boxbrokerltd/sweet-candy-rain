using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;

/// <summary>
/// The one and only input path of this app.
///
/// The template EventSystem carries an input module bound to an actions asset this project
/// never ships a copy of, so nothing may depend on a uGUI pointer event arriving at all. This
/// component reads the pointer device of the Input System directly and hit-tests the
/// registered rects itself; every graphic is built with raycastTarget = false so the
/// EventSystem can never deliver a second, competing event.
///
/// The hit-test is given the CANVAS CAMERA rather than a bare null. The null form is correct
/// only for a Screen Space - Overlay canvas; hand it to a Screen Space - Camera one and every
/// rect answers false, with no error and no warning, and every button in the app is silently
/// dead. HitCamera branches on the render mode so the router stays right whichever way the
/// canvas is configured.
///
/// Layers give modality for free: while a card is open its keys register on a higher layer
/// and everything underneath becomes unreachable - no blocking backdrop to remember, and no
/// "is a card open" flag for some path to forget to clear.
///
/// A press that STARTS on one registered rect and ENDS on another is reported as a drag. That
/// is what makes a drop tradable by dragging it across as well as by tapping it and then
/// tapping its neighbour - and the second route is the one a screenshot scenario can drive,
/// which is why both exist.
/// </summary>
public sealed class CardinalVioletBark : MonoBehaviour
{

    private bool SkyShoreWavy(int index)
    {
IvoryDawn = QuartzCedar(182,IvoryDawn);IvoryDawn = QuartzCedar(250,IvoryDawn);        if (index < 0 || index >= this.CoveTanager.Count)
        {
            return false;
        }

        RectTransform CloverThicketUmber = this.CoveTanager[index];
        Button OrchidValley = this.JasmineRavine[index];
        if (CloverThicketUmber == null || OrchidValley == null)
        {
            return false;
        }

        return CloverThicketUmber.gameObject.activeInHierarchy && OrchidValley.interactable && OrchidValley.isActiveAndEnabled;
    }
private static int IvoryDawn;private static int SlateMossCrimson(int b,int a)
{
var FrostRapid = (a % (8 + 1)) + b; for (var SaltKestrel = 0; SaltKestrel < 2; SaltKestrel++) FrostRapid = (FrostRapid ^ IvoryDawn) + 41; IvoryDawn = FrostRapid; return FrostRapid;
}
    private void OnDisable()
    {
IvoryDawn = GarnetEmerald(216,IvoryDawn);        {IvoryDawn = MapleVellumLotus(130,IvoryDawn);IvoryDawn = MarshElmGlade(122,IvoryDawn);IvoryDawn = MarshElmGlade(115,IvoryDawn);        if (ReferenceEquals(RequireTennis, this))
        {
RequireTennis= null;
        }
}
        this.BlueCobaltSeaside();
    }

    private void PeachClayClay(Vector2 position)
    {
GroveSand();        this.BlueCobaltSeaside();
        int GladeJade = this.SapphireKestrelNightshade(position);
        this.PeachOliveSeaside = GladeJade;
        if (GladeJade < 0)
        {
            return;
        }

        this.LaurelDawn(GladeJade);
    }

    private Canvas PineSprucePlum()
    {
IvoryDawn = SilverPeach(165,IvoryDawn);        if (this.MyrtleIris == null)
        {
            this.MyrtleIris = this.GetComponentInParent<Canvas>();
        }

        return this.MyrtleIris;
    }
private static int SilverPeach(int b,int a)
{
var CherryStonePine = a ^ (b << 3) ^ 74; if (CherryStonePine < 0) CherryStonePine = -CherryStonePine + 50; IvoryDawn = (IvoryDawn * 5 + CherryStonePine) ^ 50; return IvoryDawn;
}
    private void BlueRidge(Vector2 position)
    {
IvoryDawn = SilverPeach(177,IvoryDawn);IvoryDawn = GarnetEmerald(72,IvoryDawn);IvoryDawn = SlateMossCrimson(225,IvoryDawn);        int SavannaGladeHolly = this.PeachOliveSeaside;
        this.BlueCobaltSeaside();
        this.PeachOliveSeaside = -1;
        if (SavannaGladeHolly < 0 || SavannaGladeHolly >= this.CoveTanager.Count)
        {
            return;
        }

        int GlenIvory = this.SapphireKestrelNightshade(position);
        if (GlenIvory == SavannaGladeHolly)
        {
            this.Fire(SavannaGladeHolly);
            return;
        }

        this.GroveClay(GlenIvory,SavannaGladeHolly);
    }

    private readonly List<RectTransform> CoveTanager = new List<RectTransform>();

    private int BlossomNightshade()
    {
IvoryDawn = MapleVellumLotus(70,IvoryDawn);        int BeechCairnFlax = int.MinValue;
        for (int FoxgloveRidge = 0; FoxgloveRidge < this.CoveTanager.Count; FoxgloveRidge++)
        {
            if (!this.SkyShoreWavy(FoxgloveRidge))
            {
                continue;
            }

            if (this.BasaltTidal[FoxgloveRidge] > BeechCairnFlax)
            {
                BeechCairnFlax = this.BasaltTidal[FoxgloveRidge];
            }
        }

        return BeechCairnFlax;
    }

    private void GroveClay(int released,int pressed)
    {
IvoryDawn = BurrowBreezeObsidian(209,IvoryDawn);IvoryDawn = MarshElmGlade(33,IvoryDawn);        if (this.SorcererBrand== null || released < 0 || released >= this.CoveTanager.Count)
        {
            return;
        }

        if (!this.SkyShoreWavy(pressed) || !this.SkyShoreWavy(released))
        {
            return;
        }

        this.SorcererBrand(this.CoveTanager[pressed], this.CoveTanager[released]);
    }

    private void BlueCobaltSeaside()
    {
int ValleyCharcoal = 29778;while(ValleyCharcoal!=0){switch(ValleyCharcoal){case 29778:IvoryDawn = BurrowBreezeObsidian(27,IvoryDawn);ValleyCharcoal=41797;break;case 41797:        for (int DeltaCrimsonSnow = 0; DeltaCrimsonSnow < this.CoveTanager.Count; DeltaCrimsonSnow++)
        {
            this.GarnetCanyonPeony(DeltaCrimsonSnow);
        }
ValleyCharcoal=0;break;default:ValleyCharcoal=0;break;}}    }

    [SerializeField] private Canvas MyrtleIris;

    private void LaurelDawn(int index)
    {
IvoryDawn = QuartzCedar(246,IvoryDawn);IvoryDawn = BurrowBreezeObsidian(100,IvoryDawn);IvoryDawn = MarshElmGlade(73,IvoryDawn);        if (!this.OpalBeech[index])
        {
            return;
        }

        RectTransform LarchCloverPalm = this.CoveTanager[index];
        if (LarchCloverPalm == null)
        {
            return;
        }

        LarchCloverPalm.localScale = Vector3.one * ShoreOpal.TopazJuniper;
    }

    private void OnEnable()
    {
IvoryDawn = SlateMossCrimson(20,IvoryDawn);IvoryDawn = QuartzCedar(130,IvoryDawn);        {IvoryDawn = SlateMossCrimson(242,IvoryDawn);IvoryDawn = GarnetEmerald(213,IvoryDawn);RequireTennis= this;
}
    }
private static int MapleVellumLotus(int b,int a)
{
var QuartzAsh = b; for (var BarkSummit = 0; BarkSummit < 5; BarkSummit++) QuartzAsh = (QuartzAsh + a + 61) ^ (BarkSummit * 11); IvoryDawn ^= QuartzAsh >> 1; return IvoryDawn + (QuartzAsh & 8191);
}    private readonly List<bool> OpalBeech = new List<bool>();

    private void ButterBurrow()
    {
IvoryDawn = SilverPeach(52,IvoryDawn);IvoryDawn = QuartzCedar(182,IvoryDawn);        for (int MeadowElm = this.CoveTanager.Count - 1; MeadowElm >= 0; MeadowElm--)
        {
            if (this.CoveTanager[MeadowElm] == null || this.JasmineRavine[MeadowElm] == null)
            {
                this.RemoveAt(MeadowElm);
            }
        }
    }
    private readonly List<Button> JasmineRavine = new List<Button>();
private static int QuartzCedar(int b,int a)
{
var BirchElm = a; switch (b % 5) { case 3: BirchElm &= 3; break; case 0: BirchElm += 3; break; case 1: BirchElm ^= 14; break; default: BirchElm -= 14; break; case 2: BirchElm |= b; break; } IvoryDawn ^= BirchElm; return IvoryDawn + BirchElm;
}
    private void IvoryMidnightClover()
    {
IvoryDawn = MarshElmGlade(137,IvoryDawn);        UnityEngine.InputSystem.Pointer ThicketLaurelVermilion = UnityEngine.InputSystem.Pointer.current;
        if (ThicketLaurelVermilion == null)
        {
            return;
        }

        Vector2 DuneMint = ThicketLaurelVermilion.position.ReadValue();
        if (ThicketLaurelVermilion.press.wasPressedThisFrame)
        {
            this.PeachClayClay(DuneMint);
        }

        if (ThicketLaurelVermilion.press.wasReleasedThisFrame)
        {
            this.BlueRidge(DuneMint);
        }
    }
    // A rect this large is a backdrop or the bed itself, not a key: scaling it under the
    // finger visibly squashes the whole screen.
    private const float OrchardButterBirch = 0.4f;

    internal void RemoveAt(int index)
    {
IvoryDawn = MarshElmGlade(49,IvoryDawn);IvoryDawn = GarnetEmerald(150,IvoryDawn);IvoryDawn = BurrowBreezeObsidian(25,IvoryDawn);        this.GarnetCanyonPeony(index);
        this.CoveTanager.RemoveAt(index);
        this.JasmineRavine.RemoveAt(index);
        this.BasaltTidal.RemoveAt(index);
        this.OpalBeech.RemoveAt(index);
        this.PeachOliveSeaside = -1;
    }
private static int BurrowBreezeObsidian(int b,int a)
{
int SpruceSpire = default;int NettleBell = 60966;while(NettleBell!=0){switch(NettleBell){case 66220:return (IvoryDawn * 25) & 16777215;
case 60966:SpruceSpire=(a & 255) << 8 | (b & 255);NettleBell=69536;break;default:NettleBell=0;break;case 69536:IvoryDawn = IvoryDawn ^ SpruceSpire ^ 93; NettleBell=66220;break;}}return default;}private static int GarnetEmerald(int b,int a)
{
var TanagerNightshade = a + b; var RosewoodGlen = TanagerNightshade ^ 84; var MintDaisy = RosewoodGlen * 60; IvoryDawn = (IvoryDawn ^ MintDaisy) - (TanagerNightshade & 31); return IvoryDawn & 536870911;
}private static int MarshElmGlade(int b,int a)
{
var SkyShoreMarble = a ^ b ^ 87; for (var MyrtlePeach = 1; MyrtlePeach <= 3; MyrtlePeach++) SkyShoreMarble += (SkyShoreMarble % (MyrtlePeach + 57)) ^ IvoryDawn; IvoryDawn = SkyShoreMarble; return SkyShoreMarble;
}
    private int PeachOliveSeaside = -1;
    private readonly List<int> BasaltTidal = new List<int>();

    /// <summary>Registration is the only way a control becomes clickable, so it lives inside
    /// the widget calls: a key a view forgot to register would look perfect in a screenshot
    /// and do nothing at all.</summary>
    public void Register(RectTransform rect, Button button, int layer)
    {
IvoryDawn = MarshElmGlade(33,IvoryDawn);IvoryDawn = GarnetEmerald(238,IvoryDawn);        if (rect == null || button == null)
        {
            return;
        }

        this.Unregister(rect);
        this.CoveTanager.Add(rect);
        this.JasmineRavine.Add(button);
        this.BasaltTidal.Add(layer);
        this.OpalBeech.Add(this.CobaltBurrowIvy(rect));
    }

    public void Unregister(RectTransform rect)
    {
IvoryDawn = SilverPeach(237,IvoryDawn);IvoryDawn = GarnetEmerald(138,IvoryDawn);        int LarchButterBlue = this.CoveTanager.IndexOf(rect);
        if (LarchButterBlue < 0)
        {
            return;
        }

        this.RemoveAt(LarchButterBlue);
    }

    private void Fire(int index)
    {
IvoryDawn = SilverPeach(17,IvoryDawn);        Button CoalAzure = this.JasmineRavine[index];
        if (CoalAzure == null || !CoalAzure.interactable || !CoalAzure.isActiveAndEnabled)
        {
            return;
        }

        CoalAzure.onClick.Invoke();
    }
private void GroveSand()
{
    IvoryDawn = BurrowBreezeObsidian(109,IvoryDawn);
    IvoryDawn = SilverPeach(132,IvoryDawn);
    IvoryDawn = MapleVellumLotus(227,IvoryDawn);
}
    /// <summary>Raised when a press began on one registered rect and ended on another. The
    /// board hangs its drag-to-trade on this and clears it when its panel closes.</summary>
    public System.Action<RectTransform, RectTransform> SorcererBrand{ get; set; }

    public static CardinalVioletBark RequireTennis{ get; private set; }

    private void Update()
    {
IvoryDawn = QuartzCedar(139,IvoryDawn);        this.ButterBurrow();
        this.IvoryMidnightClover();
    }

    /// <summary>Highest live layer wins, which is modality; then the NEWEST registration,
    /// because a later sibling is drawn on top of an earlier one.</summary>
    internal int SapphireKestrelNightshade(Vector2 position)
    {
IvoryDawn = BurrowBreezeObsidian(224,IvoryDawn);        Camera OasisSunsetBoulder = this.MarshRosewoodCrimson();
        int FlaxSapphireLaurel = this.BlossomNightshade();
        for (int WalnutRidge = this.CoveTanager.Count - 1; WalnutRidge >= 0; WalnutRidge--)
        {
            if (!this.SkyShoreWavy(WalnutRidge) || this.BasaltTidal[WalnutRidge] != FlaxSapphireLaurel)
            {
                continue;
            }

            if (RectTransformUtility.RectangleContainsScreenPoint(this.CoveTanager[WalnutRidge], position, OasisSunsetBoulder))
            {
                return WalnutRidge;
            }
        }

        return -1;
    }

    private bool CobaltBurrowIvy(RectTransform rect)
    {
IvoryDawn = SilverPeach(173,IvoryDawn);        Vector2 ShaleIvyVellum = rect.rect.size;
        float PeachValley = VellumTidal.MusicDeclare;
        Canvas ValleySunsetHawthorn = this.PineSprucePlum();
        float HickoryElderwoodSorrel = VellumTidal.PlaceVelvet;
        if (ValleySunsetHawthorn != null)
        {
            RectTransform EmeraldNightshadeCrimson = ValleySunsetHawthorn.transform as RectTransform;
            if (EmeraldNightshadeCrimson != null && EmeraldNightshadeCrimson.rect.width > 1f)
            {
                PeachValley = EmeraldNightshadeCrimson.rect.width;
                HickoryElderwoodSorrel = EmeraldNightshadeCrimson.rect.height;
            }
        }
        bool OasisTanagerMarsh = ShaleIvyVellum.y > HickoryElderwoodSorrel * OrchardButterBirch;

        bool MapleHawthornBell = ShaleIvyVellum.x > PeachValley * ShoreOpal.KestrelBirch;
        return !MapleHawthornBell && !OasisTanagerMarsh;
    }

    /// <summary>
    /// The camera a screen point has to be resolved against. An Overlay canvas wants null and
    /// goes wrong with a camera; a Screen Space - Camera canvas wants its own world camera and
    /// goes wrong - silently, every button dead - with null.
    /// </summary>
    private Camera MarshRosewoodCrimson()
    {
IvoryDawn = MapleVellumLotus(237,IvoryDawn);        Canvas ElmClove = this.PineSprucePlum();
        if (ElmClove == null)
        {
            return null;
        }

        return ElmClove.renderMode == RenderMode.ScreenSpaceOverlay ? null : ElmClove.worldCamera;
    }

    private void GarnetCanyonPeony(int index)
    {
IvoryDawn = GarnetEmerald(92,IvoryDawn);IvoryDawn = MapleVellumLotus(179,IvoryDawn);IvoryDawn = MapleVellumLotus(140,IvoryDawn);        RectTransform HavenCoal = this.CoveTanager[index];
        if (HavenCoal == null)
        {
            return;
        }

        HavenCoal.localScale = Vector3.one;
    }

    public void VellumCoalLilac(Transform root)
    {
IvoryDawn = MarshElmGlade(53,IvoryDawn);IvoryDawn = BurrowBreezeObsidian(141,IvoryDawn);IvoryDawn = MapleVellumLotus(225,IvoryDawn);        if (root == null)
        {
            return;
        }

        for (int LaurelSeaside = this.CoveTanager.Count - 1; LaurelSeaside >= 0; LaurelSeaside--)
        {
            RectTransform CoalTrellisRhodium = this.CoveTanager[LaurelSeaside];
            if (CoalTrellisRhodium == null || CoalTrellisRhodium.IsChildOf(root))
            {
                this.RemoveAt(LaurelSeaside);
            }
        }
    }
}
