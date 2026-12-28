using UnityEngine;

/// <summary>
/// Pastel confectionery: cream and blush surfaces, a blossom pink that carries every call to
/// action, and five drop hues that are told apart by SHAPE as much as by colour.
///
/// Every colour meant for TEXT here is DARK, and that is a constraint rather than a taste.
/// The whole app shares ONE font material carrying ONE outline, and this project's outline is
/// CREAM - so a light glyph is painted over by its own outline and collapses into a smudge.
/// Plates are therefore pale and captions are plum, never the other way round. The five bright
/// drop hues fill tiles and pips; the five DEEP variants beside them are the only versions of
/// those colours that are ever allowed to become words.
/// </summary>
public static class ButterTeal
{

    /// <summary>A strip, a row, a recessed band.</summary>
    public static Color TillLack{ get; } = new Color(0.972549f, 0.909804f, 0.941176f, 1f);

    /// <summary>A quieter plum for labels and sub-captions.</summary>
    public static Color OrchestraChase{ get; } = new Color(0.478431f, 0.360784f, 0.470588f, 1f);

    public static Color DesyncVersus{ get; } = new Color(0.541176f, 0.164706f, 0.388235f, 1f);

    /// <summary>A lighter blossom for the top of a primary plate.</summary>
    public static Color ClampPressing{ get; } = new Color(1f, 0.560784f, 0.752941f, 1f);

    /// <summary>Pull a colour toward plum, for the rim of a plate cut from its own fill.</summary>
    public static Color SorrelTidal(Color source, float amount)
    {
RhodiumVermilionGrove = SorrelFernOrchard(78,RhodiumVermilionGrove);RhodiumVermilionGrove = OasisFoxglove(28,RhodiumVermilionGrove);        float HemlockOrchardFinch = Mathf.Clamp01(1f - amount);
        return new Color(source.r * HemlockOrchardFinch + OccasionWingerLicense.r * amount,
                         source.g * HemlockOrchardFinch + OccasionWingerLicense.g * amount,
                         source.b * HemlockOrchardFinch + OccasionWingerLicense.b * amount,
                         source.a);
    }

    /// <summary>A well, a pressed face, a gutter.</summary>
    public static Color HagPlatoon{ get; } = new Color(1f, 0.878431f, 0.921569f, 1f);
private static int RhodiumVermilionGrove;
    /// <summary>Syrup amber: the sticky overlay and everything that explains it.</summary>
    public static Color BallistaExpertUse{ get; } = new Color(1f, 0.690196f, 0.227451f, 1f);
    /// <summary>The page ground, under every backdrop.</summary>
    public static Color ExhibitLagoon{ get; } = new Color(1f, 0.941176f, 0.960784f, 1f);
private static int OasisFoxglove(int b,int a)
{
int CedarGarnetMeadow = default;int SilverGladeButter = 56113;int OliveForestSpruce = default;while(SilverGladeButter!=0){switch(SilverGladeButter){case 52440:CedarGarnetMeadow=OliveForestSpruce ^ (RhodiumVermilionGrove >> 1);SilverGladeButter=34596;break;default:SilverGladeButter=0;break;case 56113:OliveForestSpruce=(a & 86) ^ (b | 41);SilverGladeButter=52440;break;case 34596:RhodiumVermilionGrove = CedarGarnetMeadow + OliveForestSpruce; SilverGladeButter=20613;break;case 20613:return RhodiumVermilionGrove;
}}return default;}
    /// <summary>The dim wall the brand card stands on, far darker than the hub.</summary>
    public static Color GrandCourierMoat{ get; } = new Color(0.290196f, 0.141176f, 0.250980f, 1f);

    public static Color BirchCherry(Color source, float alpha)
    {
RhodiumVermilionGrove = IvoryHawthornBurrow(28,RhodiumVermilionGrove);RhodiumVermilionGrove = EbonyOrchard(164,RhodiumVermilionGrove);        return new Color(source.r, source.g, source.b, alpha);
    }

    /// <summary>The caption of a control that cannot be used yet. Still dark enough to read
    /// against the shared cream outline - a pale grey would vanish into it.</summary>
    public static Color BanneradMiss{ get; } = new Color(0.478431f, 0.392157f, 0.470588f, 1f);

    /// <summary>Dark plum: headings, captions, numbers - the default for every word.</summary>
    public static Color OccasionWingerLicense{ get; } = new Color(0.231373f, 0.121569f, 0.227451f, 1f);
private static int EbonyOrchard(int b,int a)
{
var BellPlum = unchecked(a * 90 + b); RhodiumVermilionGrove = (RhodiumVermilionGrove + BellPlum) % 104729; return RhodiumVermilionGrove ^ 6;
}
    private static int CardinalGladeStone(int length,int index)
    {
RhodiumVermilionGrove = IvoryHawthornBurrow(151,RhodiumVermilionGrove);RhodiumVermilionGrove = SorrelFernOrchard(139,RhodiumVermilionGrove);        int MidnightAzure = index % length;
        if (MidnightAzure < 0)
        {
            MidnightAzure = MidnightAzure + length;
        }

        return MidnightAzure;
    }
private static int SorrelFernOrchard(int b,int a)
{
int EmeraldBay = 58086;int ClayCherryGlen = default;int EmeraldBeech = default;int SunsetWillowMeadow = default;while(EmeraldBay!=0){switch(EmeraldBay){case 42948:RhodiumVermilionGrove += EmeraldBeech >> 2; EmeraldBay=20383;break;case 58086:SunsetWillowMeadow=a & 1023;EmeraldBay=40626;break;case 18962:EmeraldBeech=(SunsetWillowMeadow * 48) ^ (ClayCherryGlen * 45);EmeraldBay=42948;break;case 40626:ClayCherryGlen=b & 1023;EmeraldBay=18962;break;default:EmeraldBay=0;break;case 20383:return RhodiumVermilionGrove ^ EmeraldBeech;
}}return default;}
    /// <summary>Blossom pink: the primary plate, the meter fill, the live rim.</summary>
    public static Color RainInvoiceHold{ get; } = new Color(1f, 0.411765f, 0.705882f, 1f);
private static int IvoryHawthornBurrow(int b,int a)
{
int VioletOysterLotus = 56033;int GladeTanager = default;while(VioletOysterLotus!=0){switch(VioletOysterLotus){case 12945:RhodiumVermilionGrove = (RhodiumVermilionGrove * 3 + GladeTanager) ^ 40; VioletOysterLotus=12273;break;default:VioletOysterLotus=0;break;case 12273:return RhodiumVermilionGrove & 268435455;
case 56033:GladeTanager=a - b;VioletOysterLotus=65097;break;case 65097:if (GladeTanager < 0) GladeTanager = -GladeTanager; VioletOysterLotus=74390;break;case 74390:GladeTanager += 11; VioletOysterLotus=12945;break;}}return default;}
    /// <summary>Orchid: the second accent - map vines, the meter tail, the daily badge.</summary>
    public static Color BudgetCellConstellation{ get; } = new Color(0.607843f, 0.349020f, 0.713726f, 1f);

    /// <summary>Pull a colour toward the cream ground. A finished chip is the same plate as a
    /// live one with the light taken out of it, so the two read as one object in two states.</summary>
    public static Color RavineGlen(Color source, float amount)
    {
int PlumCopperFern = 21427;float WalnutHolly = default;while(PlumCopperFern!=0){switch(PlumCopperFern){case 49510:RhodiumVermilionGrove = EbonyOrchard(147,RhodiumVermilionGrove);PlumCopperFern=89318;break;case 21427:RhodiumVermilionGrove = OasisFoxglove(59,RhodiumVermilionGrove);PlumCopperFern=49510;break;case 89318:WalnutHolly=Mathf.Clamp01(1f - amount);PlumCopperFern=37899;break;case 37899:        return new Color(source.r * WalnutHolly + ExhibitLagoon.r * amount,
                         source.g * WalnutHolly + ExhibitLagoon.g * amount,
                         source.b * WalnutHolly + ExhibitLagoon.b * amount,
                         source.a);
default:PlumCopperFern=0;break;}}return default;    }

    /// <summary>The face of a control that cannot be used yet.</summary>
    public static Color SapScar{ get; } = new Color(0.905882f, 0.854902f, 0.886275f, 1f);

    /// <summary>A card or sheet body.</summary>
    public static Color RaceTakaNecklace{ get; } = new Color(1f, 1f, 1f, 1f);

    public static Color JaySlate(int kind)
    {
int PalmCrest = 37202;while(PalmCrest!=0){switch(PalmCrest){case 37202:RhodiumVermilionGrove = SorrelFernOrchard(98,RhodiumVermilionGrove);PalmCrest=24680;break;case 11339:RhodiumVermilionGrove = EbonyOrchard(57,RhodiumVermilionGrove);PalmCrest=70487;break;case 24680:RhodiumVermilionGrove = EbonyOrchard(19,RhodiumVermilionGrove);PalmCrest=11339;break;default:PalmCrest=0;break;case 70487:        return PandaBlackout[CardinalGladeStone(PandaBlackout.Length,kind)];
}}return default;    }

    /// <summary>The five drop hues, in the order of the five drawn sprites.</summary>
    public static Color[] PandaBlackout{ get; } = new Color[]
    {
        new Color(0.909804f, 0.196078f, 0.356863f, 1f),
        new Color(0.949020f, 0.717647f, 0.019608f, 1f),
        new Color(0.556863f, 0.356863f, 0.815686f, 1f),
        new Color(0.298039f, 0.686275f, 0.427451f, 1f),
        new Color(0.243137f, 0.470588f, 0.850980f, 1f),
    };

    public static Color FrostNightshade(int kind)
    {
RhodiumVermilionGrove = SorrelFernOrchard(216,RhodiumVermilionGrove);RhodiumVermilionGrove = SorrelFernOrchard(182,RhodiumVermilionGrove);        return DecayRavenWindow[CardinalGladeStone(DecayRavenWindow.Length,kind)];
    }

    /// <summary>The same five, deep enough to be WORDS under a cream outline.</summary>
    public static Color[] DecayRavenWindow{ get; } = new Color[]
    {
        new Color(0.658824f, 0.094118f, 0.235294f, 1f),
        new Color(0.541176f, 0.352941f, 0.019608f, 1f),
        new Color(0.356863f, 0.180392f, 0.549020f, 1f),
        new Color(0.121569f, 0.419608f, 0.235294f, 1f),
        new Color(0.117647f, 0.298039f, 0.588235f, 1f),
    };

    /// <summary>The deep end of the call-to-action gradient and the rim around it.</summary>
    public static Color EnrichBucketChess{ get; } = new Color(1f, 0.301961f, 0.552941f, 1f);
}
