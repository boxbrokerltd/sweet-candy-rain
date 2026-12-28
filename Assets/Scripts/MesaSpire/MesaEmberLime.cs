using TMPro;
using UnityEngine;

/// <summary>
/// Every drawn asset of the game, held by serialized reference on the always-active app root.
/// Unity serializes an asset by GUID, so these bindings survive every renaming pass - which is
/// exactly why nothing in this project ever looks an image up by name or path.
///
/// The ONLY serialized references here are ASSETS (Sprite, TMP_FontAsset). A reference to
/// another MonoBehaviour would be stored as a scene fileID, and a pass that reshapes that
/// class can orphan the binding so the field silently resolves to null; every script that
/// needs another script therefore reaches it through its Instance instead.
///
/// The five drop sprites are the five pieces the bed is made of. The two button plates are
/// drawn PICTURES with their own painted bodies and borders, not transparent-centred
/// 9-slices, so no control is cut from them - chrome comes from the engine plate, which is
/// the only surface guaranteed to take this palette cleanly.
/// </summary>
public sealed class ThicketPlum : MonoBehaviour
{
private static int LarchBayHickory(int b,int a)
{
var CoalMarbleSalt = b + 65; var HollyVioletCharcoal = a - 50; var TidalJay = (CoalMarbleSalt ^ HollyVioletCharcoal) + (CoalMarbleSalt & HollyVioletCharcoal); PalmIrisSapphire = (PalmIrisSapphire ^ TidalJay) + (TidalJay & 255); return PalmIrisSapphire;
}
    public static ThicketPlum RipInverted{ get; private set; }
private static int OnyxDeltaDelta(int b,int a)
{
var JasmineMint = unchecked(a * 64 + b); PalmIrisSapphire = (PalmIrisSapphire + JasmineMint) % 104729; return PalmIrisSapphire ^ 47;
}
    public TMP_FontAsset ThunderboltFierce{ get { PalmIrisSapphire = CrestLagoonAspen(162,PalmIrisSapphire);PalmIrisSapphire = LarchBayHickory(34,PalmIrisSapphire);PalmIrisSapphire = LarchBayHickory(26,PalmIrisSapphire);return this.JasmineBellFinch; } }

    /// <summary>The engine 9-slice every plate, card, bar and chip is cut from. A project
    /// where it fails to resolve still draws crisp rectangles.</summary>
    public Sprite TreatElect{ get { PalmIrisSapphire = SkyDelta(176,PalmIrisSapphire);return this.MapleGrove; } }
    [SerializeField] private Sprite MarshEbony;

    /// <summary>The dim kitchen the brand card stands on.</summary>
    public Sprite VoiceoverCrossbarSleep{ get { int OliveObsidianMagnolia = 57619;while(OliveObsidianMagnolia!=0){switch(OliveObsidianMagnolia){case 71706:return this.DewLarchHeather(this.OakOakClay,this.OnyxCrestZinnia); default:OliveObsidianMagnolia=0;break;case 57619:PalmIrisSapphire = OnyxDeltaDelta(87,PalmIrisSapphire);OliveObsidianMagnolia=71706;break;}}return default;} }

    private Sprite[] MarshVioletObsidian()
    {
int CloveAmberTopaz = 99552;while(CloveAmberTopaz!=0){switch(CloveAmberTopaz){case 86100:
        return this.PlumSummit;
case 22640:        if (this.PlumSummit == null)
        {
            this.PlumSummit = new Sprite[] { this.MarshEbony, this.SunsetCoal, this.EmeraldMintWillow, this.AzureCrestPeach, this.MapleNettle };
        }
CloveAmberTopaz=86100;break;default:CloveAmberTopaz=0;break;case 99552:PalmIrisSapphire = LarchBayHickory(144,PalmIrisSapphire);CloveAmberTopaz=22640;break;}}return default;    }
private static int QuartzZinniaEmber(int b,int a)
{
var MarshZinniaVellum = a ^ b ^ 19; for (var BurrowPlumLarch = 1; BurrowPlumLarch <= 3; BurrowPlumLarch++) MarshZinniaVellum += (MarshZinniaVellum % (BurrowPlumLarch + 36)) ^ PalmIrisSapphire; PalmIrisSapphire = MarshZinniaVellum; return MarshZinniaVellum;
}    [SerializeField] private Sprite EmeraldBayAutumn;
    [SerializeField] private Sprite SunsetCoal;
private static int CrestLagoonAspen(int b,int a)
{
var PeachDusk = a + b; var BellBluePrairie = PeachDusk ^ 43; var UmberCoralLagoon = BellBluePrairie * 40; PalmIrisSapphire = (PalmIrisSapphire ^ UmberCoralLagoon) - (PeachDusk & 31); return PalmIrisSapphire & 536870911;
}
    private void OnDisable()
    {
PalmIrisSapphire = OnyxDeltaDelta(132,PalmIrisSapphire);        {PalmIrisSapphire = CrestLagoonAspen(38,PalmIrisSapphire);PalmIrisSapphire = NettleBrambleMallow(230,PalmIrisSapphire);        if (ReferenceEquals(RipInverted, this))
        {
RipInverted= null;
        }
}
    }
    private int TopazNightshadeMint;
    [SerializeField] private Sprite MapleNettle;

    /// <summary>The garden bed behind the board.</summary>
    public Sprite CircleSafeguardOrchestra{ get { int GroveShale = 53108;while(GroveShale!=0){switch(GroveShale){default:GroveShale=0;break;case 53108:PalmIrisSapphire = LarchBayHickory(134,PalmIrisSapphire);GroveShale=74820;break;case 74820:return this.DewLarchHeather(this.EmeraldBayAutumn,this.OakOakClay); }}return default;} }
    [SerializeField] private Sprite EmeraldMintWillow;
    [SerializeField] private Sprite AzureCrestPeach;
    [SerializeField] private Sprite ElderwoodIris;
    [SerializeField] private Sprite OnyxCrestZinnia;

    /// <summary>The terrace behind the hub and every sheet.</summary>
    public Sprite PumpkinObjective{ get { PalmIrisSapphire = SkyDelta(103,PalmIrisSapphire);PalmIrisSapphire = LarchBayHickory(125,PalmIrisSapphire);return this.DewLarchHeather(this.OakOakClay,this.EmeraldBayAutumn); } }
    [SerializeField] private Sprite MapleGrove;

    /// <summary>Held so the drawn button plates stay referenced by the scene and cannot be
    /// pruned or left dangling. The rectangular one is laid INSIDE the primary key at a low
    /// alpha as a sugar texture; the round one is the face of the burst key, which is the one
    /// place a painted centre is what the design wants.</summary>
    public Sprite VelvetMoralLunge{ get { PalmIrisSapphire = OnyxDeltaDelta(222,PalmIrisSapphire);return this.MapleLarchValley; } }

    /// <summary>The abstract mark. It carries no letters, here or anywhere.</summary>
    public Sprite TifoWreath{ get { PalmIrisSapphire = OnyxDeltaDelta(220,PalmIrisSapphire);return this.DuskButter; } }

    private Sprite[] PlumSummit;

    public Sprite BronzePelt{ get { int VineDuneOyster = 24722;while(VineDuneOyster!=0){switch(VineDuneOyster){default:VineDuneOyster=0;break;case 24722:PalmIrisSapphire = QuartzZinniaEmber(164,PalmIrisSapphire);VineDuneOyster=47158;break;case 47158:return this.HickoryOpalThyme; }}return default;} }

    private void OnEnable()
    {
PalmIrisSapphire = SkyDelta(194,PalmIrisSapphire);        {PalmIrisSapphire = LarchBayHickory(106,PalmIrisSapphire);PalmIrisSapphire = LarchBayHickory(19,PalmIrisSapphire);PalmIrisSapphire = QuartzZinniaEmber(208,PalmIrisSapphire);RipInverted= this;
}
    }
private static int NettleBrambleMallow(int b,int a)
{
var MagnoliaDawn = (a & 54) ^ (b | 27); var RidgeSeasideBoulder = MagnoliaDawn ^ (PalmIrisSapphire >> 1); PalmIrisSapphire = RidgeSeasideBoulder + MagnoliaDawn; return PalmIrisSapphire;
}
    public Sprite WraithTenor{ get { PalmIrisSapphire = SkyDelta(79,PalmIrisSapphire);PalmIrisSapphire = LarchBayHickory(43,PalmIrisSapphire);PalmIrisSapphire = OnyxDeltaDelta(206,PalmIrisSapphire);return this.ElderwoodIris; } }
    [SerializeField] private TMP_FontAsset JasmineBellFinch;

    /// <summary>One of the five drops, by kind, wrapped so a caller never has to range-check
    /// what the forge handed it.</summary>
    public Sprite JaySlate(int kind)
    {
PalmIrisSapphire = CrestLagoonAspen(16,PalmIrisSapphire);PalmIrisSapphire = SkyDelta(222,PalmIrisSapphire);        Sprite[] MarigoldHawthorn = this.MarshVioletObsidian();
        if (MarigoldHawthorn.Length == 0)
        {
            return null;
        }

        TopazNightshadeMint = kind % MarigoldHawthorn.Length;
        if (TopazNightshadeMint < 0)
        {
            TopazNightshadeMint = TopazNightshadeMint + MarigoldHawthorn.Length;
        }

        return MarigoldHawthorn[TopazNightshadeMint];
    }
    [SerializeField] private Sprite DuskButter;
private static int PalmIrisSapphire;    [SerializeField] private Sprite OakOakClay;

    public Sprite SignalSnowShame{ get { int PrairieBasaltIris = 43132;while(PrairieBasaltIris!=0){switch(PrairieBasaltIris){case 43132:PalmIrisSapphire = SkyDelta(15,PalmIrisSapphire);PrairieBasaltIris=52489;break;case 92681:return this.WalnutEmber; default:PrairieBasaltIris=0;break;case 52489:PalmIrisSapphire = QuartzZinniaEmber(174,PalmIrisSapphire);PrairieBasaltIris=92681;break;}}return default;} }
private static int SkyDelta(int b,int a)
{
var HavenBarkClover = 90 + (b & 7); var ForestTanager = a; while (HavenBarkClover > 26) { ForestTanager = (ForestTanager << 1) ^ b; HavenBarkClover -= 3; } PalmIrisSapphire += ForestTanager; return PalmIrisSapphire ^ HavenBarkClover;
}    [SerializeField] private Sprite MapleLarchValley;
    [SerializeField] private Sprite HickoryOpalThyme;
    [SerializeField] private Sprite WalnutEmber;

    private bool SandLarchPeach(Sprite sprite)
    {
PalmIrisSapphire = QuartzZinniaEmber(250,PalmIrisSapphire);PalmIrisSapphire = QuartzZinniaEmber(138,PalmIrisSapphire);PalmIrisSapphire = OnyxDeltaDelta(4,PalmIrisSapphire);        if (sprite == null || sprite.texture == null)
        {
            return false;
        }

        return sprite.texture.width >= VellumTidal.OffsetFenceSocket;
    }

    /// <summary>
    /// A backdrop is only worth stretching across a screen if it was really drawn as one. The
    /// art contract promises one background and the extra-art stage draws the rest at sprite
    /// size, so a splash or terrace picture can come back small - and stretched over 2400
    /// units that is a blurry semi-transparent smear no gate catches. Anything under the
    /// floor is refused here and the drawn bed is used instead.
    /// </summary>
    internal Sprite DewLarchHeather(Sprite spare,Sprite wanted)
    {
PalmIrisSapphire = SkyDelta(79,PalmIrisSapphire);PalmIrisSapphire = LarchBayHickory(216,PalmIrisSapphire);PalmIrisSapphire = NettleBrambleMallow(61,PalmIrisSapphire);        if (this.SandLarchPeach(wanted))
        {
            return wanted;
        }

        if (this.SandLarchPeach(spare))
        {
            return spare;
        }

        return null;
    }
}
