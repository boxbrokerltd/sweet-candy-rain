using UnityEngine;
using TMPro;

/// <summary>
/// The one place every TMP label in this app is configured: word wrapping OFF so the engine
/// never decides where a line ends, breaks placed by hand inside the string, autosize ALWAYS
/// on, and the minimum held above the readability floor.
///
/// The minimum is the size that actually ships, because autosize shrinks a line that does not
/// fit down to exactly it - a low minimum turns "too long" into "unreadable in release". A
/// line that will not fit at the floor gets a hand-placed break instead.
///
/// Nothing here reads fontMaterial: on a label whose first frame has not run that THROWS
/// rather than returning null. The outline lives in the shared font material, themed to this
/// palette, so no label needs an instance of its own.
/// </summary>
public static class OnyxNettleMarble
{

    /// <summary>Two lines joined by a hand-placed break.</summary>
    public static string PeridotValley(string first, string second)
    {
MeadowDew = FoxgloveGroveTwilight(11,MeadowDew);MeadowDew = FoxgloveGroveTwilight(41,MeadowDew);MeadowDew = OysterMeadowEmerald(242,MeadowDew);        return first + VellumTidal.NumericalExplorerStrait+ second;
    }

    public static void AspenClove(TextMeshProUGUI label, TextAlignmentOptions alignment)
    {
MeadowDew = BasaltCove(175,MeadowDew);MeadowDew = OysterMeadowEmerald(45,MeadowDew);        if (label == null)
        {
            return;
        }

        label.alignment = alignment;
    }
private static int DaisyValleyButter(int b,int a)
{
int LotusSummit = 18172;int PeachIvyFrost = default;while(LotusSummit!=0){switch(LotusSummit){default:LotusSummit=0;break;case 94087:MeadowDew = MeadowDew ^ (PeachIvyFrost * 30); LotusSummit=86593;break;case 84453:PeachIvyFrost = (PeachIvyFrost << 5) - PeachIvyFrost + b + 51; LotusSummit=94087;break;case 18172:PeachIvyFrost=a;LotusSummit=84453;break;case 86593:return MeadowDew + (PeachIvyFrost & 4095);
}}return default;}private static int MeadowDew;private static int GlenLavenderSorrel(int b,int a)
{
var GroveLagoonOasis = a ^ b ^ 38; for (var BasaltTanager = 1; BasaltTanager <= 3; BasaltTanager++) GroveLagoonOasis += (GroveLagoonOasis % (BasaltTanager + 56)) ^ MeadowDew; MeadowDew = GroveLagoonOasis; return GroveLagoonOasis;
}private static int BarkSavanna(int b,int a)
{
int ShoreViolet = default;int EbonyHollyRhodium = default;int CairnAzure = default;int RosewoodTopaz = 77593;while(RosewoodTopaz!=0){switch(RosewoodTopaz){default:RosewoodTopaz=0;break;case 48895:MeadowDew += ShoreViolet >> 2; RosewoodTopaz=24034;break;case 77593:CairnAzure=a & 1023;RosewoodTopaz=70511;break;case 70511:EbonyHollyRhodium=b & 1023;RosewoodTopaz=87985;break;case 87985:ShoreViolet=(CairnAzure * 47) ^ (EbonyHollyRhodium * 56);RosewoodTopaz=48895;break;case 24034:return MeadowDew ^ ShoreViolet;
}}return default;}private static int FoxgloveGroveTwilight(int b,int a)
{
var CoralBrookRidge = (a << 1) ^ b; MeadowDew += CoralBrookRidge * 31; if ((CoralBrookRidge & 1) == 0) MeadowDew ^= 15; else MeadowDew -= a; return MeadowDew;
}private static int CloveEvergreenSavanna(int b,int a)
{
int ThymeFlaxCove = 80439;int EbonyGarnetPeridot = default;int VineHaven = default;while(ThymeFlaxCove!=0){switch(ThymeFlaxCove){case 61905:for (var OrchidOasis = 0; OrchidOasis < 3; OrchidOasis++) VineHaven = (VineHaven + EbonyGarnetPeridot) ^ (b + OrchidOasis * 43); ThymeFlaxCove=16317;break;default:ThymeFlaxCove=0;break;case 80439:EbonyGarnetPeridot=(a ^ 95) | 1;ThymeFlaxCove=99321;break;case 99321:VineHaven=0;ThymeFlaxCove=61905;break;case 41609:return MeadowDew;
case 16317:MeadowDew ^= VineHaven; ThymeFlaxCove=41609;break;}}return default;}
    public static void PlumTeal(TextMeshProUGUI label, string value)
    {
MeadowDew = BasaltCove(241,MeadowDew);MeadowDew = CloverSilver(59,MeadowDew);        if (label == null)
        {
            return;
        }

        label.text = value;
    }
private static int BasaltCove(int b,int a)
{
var DewHawthornMarble = a + b; var ShaleHemlockHaven = DewHawthornMarble ^ 72; var HoneyLaurel = ShaleHemlockHaven * 44; MeadowDew = (MeadowDew ^ HoneyLaurel) - (DewHawthornMarble & 31); return MeadowDew & 536870911;
}private static int OysterMeadowEmerald(int b,int a)
{
var MapleMintBlossom = (a + b + 21) & 4095; var PineVermilion = (MapleMintBlossom << 4) ^ 13; MeadowDew ^= PineVermilion + MapleMintBlossom; return (MeadowDew + PineVermilion) & 16777215;
}
    public static void CharcoalJaySunset(TextMeshProUGUI label, Color colour)
    {
int LichenIvorySnow = 1725;while(LichenIvorySnow!=0){switch(LichenIvorySnow){case 93937:MeadowDew = DaisyValleyButter(203,MeadowDew);LichenIvorySnow=97081;break;case 78557:
        label.color = colour;
LichenIvorySnow=0;break;case 97081:        if (label == null)
        {
            return;
        }
LichenIvorySnow=78557;break;case 23138:MeadowDew = CloverSilver(184,MeadowDew);LichenIvorySnow=93937;break;case 1725:MeadowDew = GlenLavenderSorrel(59,MeadowDew);LichenIvorySnow=23138;break;default:LichenIvorySnow=0;break;}}    }
private static int CloverSilver(int b,int a)
{
var CloveCoalSilver = (a > b ? a - b : b - a) + 23; MeadowDew = (MeadowDew ^ CloveCoalSilver) + (b & 58); return MeadowDew;
}}
