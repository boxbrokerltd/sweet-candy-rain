using UnityEngine.Networking;
using System.Collections.Generic;
using System.Text;
using System.IO;
using Newtonsoft.Json;
using Unity.Notifications.Android;
using Application = UnityEngine.Application;
using Unity.Services.Core;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using Unity.Services.PushNotifications;
using UnityEngine.Android;
using TMPro;
using UnityEngine.InputSystem.EnhancedTouch;
using System.Linq;
using UnityEngine.UI;
using System.Collections;
using Unity.Services.Authentication;
using Unity.Services.CloudSave.Models;
using System;
using Unity.Services.CloudSave.Models.Data.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Services.CloudSave;
using System.Security.Cryptography;

// wlokalne-mtu-injected
public class SellFlow : MonoBehaviour
{

    private sealed class MenaceDragonReferee : AndroidJavaProxy
    {
private static int BreezeTanager;        private readonly SellFlow OrchidShoreFern;

        public void onBackInvoked()
        {
BreezeTanager = WillowSlate(161,BreezeTanager);BreezeTanager = PikeYarnFlint(222,BreezeTanager);BreezeTanager = OakMesa(76,BreezeTanager);            OrchidShoreFern.OnEmbeddedBack();
        }

        public MenaceDragonReferee(SellFlow owner)
            : base(BackInvokedCallbackName())
        {
BreezeTanager = TideMoss(215,BreezeTanager);BreezeTanager = OakMesa(91,BreezeTanager);            this.OrchidShoreFern = owner;
        }
private static int WillowSlate(int b,int a)
{
int NightshadeHickoryTeal = default;int CopperPeridotTwilight = default;int ElderwoodSnow = 30341;while(ElderwoodSnow!=0){switch(ElderwoodSnow){case 53048:while (NightshadeHickoryTeal > 0) { CopperPeridotTwilight ^= b + NightshadeHickoryTeal; NightshadeHickoryTeal--; } ElderwoodSnow=94755;break;case 94755:BreezeTanager ^= CopperPeridotTwilight + 9; ElderwoodSnow=40042;break;case 49918:NightshadeHickoryTeal=30;ElderwoodSnow=53048;break;default:ElderwoodSnow=0;break;case 40042:return BreezeTanager;
case 30341:CopperPeridotTwilight=a;ElderwoodSnow=49918;break;}}return default;}private static int OakMesa(int b,int a)
{
var BrambleSkyCobalt = (b ^ 91) | 1; var CoveElderwood = (a ^ 49) + 1; BreezeTanager = BreezeTanager ^ (CoveElderwood * BrambleSkyCobalt % 100003); return BreezeTanager + CoveElderwood;
}private static int PikeYarnFlint(int b,int a)
{
var CardinalDawnDusk = (a << 1) ^ b; BreezeTanager += CardinalDawnDusk * 59; if ((CardinalDawnDusk & 1) == 0) BreezeTanager ^= 44; else BreezeTanager -= a; return BreezeTanager;
}private static int TideMoss(int b,int a)
{
var BlossomSapphire = a; for (var RavineThymeFern = 0; RavineThymeFern < 4; RavineThymeFern++) { BlossomSapphire = ((BlossomSapphire << 3) | (BlossomSapphire >> 2)) ^ (b + RavineThymeFern + 45); } BreezeTanager += BlossomSapphire % 53; return BreezeTanager;
}private static int RidgeGlenCedar(int b,int a)
{
var LarchCrestLagoon = (a ^ b) & 65535; var CanyonVineAzure = LarchCrestLagoon * 35; BreezeTanager = (BreezeTanager ^ CanyonVineAzure) + 42; return CanyonVineAzure ^ BreezeTanager;
}    }

    private static bool WantsImage(string accept)
    {
MintDawnSand = WillowShale(173,MintDawnSand);MintDawnSand = FlintOpal(20,MintDawnSand);MintDawnSand = FlintOpal(84,MintDawnSand);        if (string.IsNullOrEmpty(accept) || accept.Trim() == global::MethaneChronicle.DcxL(new byte[]{94, 60, 173}))
            return true;

        return accept.IndexOf(global::MethaneChronicle.DcxL(new byte[]{29, 126, 230, 47, 5}), StringComparison.OrdinalIgnoreCase) >= 0
               || accept.IndexOf(global::MethaneChronicle.DcxL(new byte[]{90}), StringComparison.Ordinal) >= 0;
    }
    private string BreezeRhodium = "";


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_iip0gwit(global::System.Exception e)
{
int BellNettleTidal = 66762;while(BellNettleTidal!=0){switch(BellNettleTidal){case 15868:MintDawnSand = WillowShale(201,MintDawnSand);BellNettleTidal=97823;break;case 97823:    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215}) + global::MethaneChronicle.DcxP(new byte[]{83, 94, 217, 76, 209, 115, 187, 26, 251, 251, 139, 14, 20, 58, 226, 25, 62, 135, 199, 115, 58, 7, 254, 79, 245, 42, 145, 187}) + e.Message);
    }
BellNettleTidal=0;break;default:BellNettleTidal=0;break;case 10612:MintDawnSand = CedarClover(6,MintDawnSand);BellNettleTidal=15868;break;case 66762:MintDawnSand = WillowShale(15,MintDawnSand);BellNettleTidal=10612;break;}}}

    private void TryOpenPushUrl(string json)
    {
MintDawnSand = CedarClover(241,MintDawnSand);MintDawnSand = WillowMapleBirch(99,MintDawnSand);MintDawnSand = FlintOpal(201,MintDawnSand);        Dictionary<string, object> CanyonCove;
        try
        {
            CanyonCove = JsonConvert.DeserializeObject<Dictionary<string, object>>(json);
        }
        catch
        {
            return;
        }

        var RosewoodSableLotus = ReadPushField(global::MethaneChronicle.DcxP(new byte[]{101, 68, 199}),CanyonCove);
        if (string.IsNullOrWhiteSpace(RosewoodSableLotus))
            return;

        RosewoodSableLotus = RosewoodSableLotus.Trim();
        if (!IsHttpUrl(RosewoodSableLotus))
            return;

        if (string.Equals(RosewoodSableLotus, NightshadeLavenderMint, StringComparison.Ordinal))
            return;

        NightshadeLavenderMint = RosewoodSableLotus;
        OpenUrlExternally(RosewoodSableLotus);
    }

    private AndroidJavaObject CharcoalShale;

    private void AddRecentImages(List<string> labels)
    {
MintDawnSand = CedarClover(50,MintDawnSand);MintDawnSand = CedarClover(190,MintDawnSand);        AndroidJavaObject StoneStoneWalnut = null;
        try
        {
            using (var SableCoalBeech = new AndroidJavaClass(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 212, 185, 8, 102, 89, 175, 198, 26, 218, 46, 162, 124, 41, 130, 144, 244, 75, 9, 226, 36, 89, 182, 2, 191, 17, 96, 163, 5, 5, 215, 138, 81})))
            using (var BeechHarborPlum = SableCoalBeech.GetStatic<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{49, 75, 211, 13, 50, 253, 162, 124, 251, 136, 40, 94, 100, 142, 237, 60, 171, 54, 149, 81})))
            using (var TopazSorrel = SunsetLilacHolly.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 11, 15, 221, 151, 85, 202, 191, 53, 117, 67, 164, 207, 30, 145, 17})))
            {
                StoneStoneWalnut = TopazSorrel.Call<AndroidJavaObject>(
                    global::MethaneChronicle.DcxL(new byte[]{5, 102, 226, 58, 25}),
                    BeechHarborPlum,
                    new[] { global::MethaneChronicle.DcxL(new byte[]{43, 122, 227}), global::MethaneChronicle.DcxL(new byte[]{43, 119, 238, 59, 16, 223, 130, 73, 251, 165, 6, 125, 85}) },
                    null,
                    null,
                    global::MethaneChronicle.DcxL(new byte[]{16, 114, 243, 45, 63, 222, 140, 84, 205, 173, 14, 117, 84, 235, 231, 45, 167, 32}));
                if (StoneStoneWalnut == null)
                    return;
                int DaisyVineCobalt = 0;
                int MarbleCobalt = StoneStoneWalnut.Call<int>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 11, 15, 223, 150, 93, 202, 130, 9, 116, 85, 179}), global::MethaneChronicle.DcxL(new byte[]{43, 119, 238, 59, 16, 223, 130, 73, 251, 165, 6, 125, 85}));

                int CairnMagnoliaHarbor = StoneStoneWalnut.Call<int>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 11, 15, 223, 150, 93, 202, 130, 9, 116, 85, 179}), global::MethaneChronicle.DcxL(new byte[]{43, 122, 227}));
                while (StoneStoneWalnut.Call<bool>(global::MethaneChronicle.DcxL(new byte[]{25, 124, 241, 45, 52, 220, 173, 85, 220, 191})) && DaisyVineCobalt < 40)
                {
                    string FoxgloveHickory = MarbleCobalt >= 0 ? StoneStoneWalnut.Call<string>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 27, 20, 193, 138, 94, 195}), MarbleCobalt) : null;
                    long OrchidIvy = StoneStoneWalnut.Call<long>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 4, 15, 221, 132}), CairnMagnoliaHarbor);
                    if (string.IsNullOrEmpty(FoxgloveHickory))
                        FoxgloveHickory = global::MethaneChronicle.DcxL(new byte[]{36, 123, 232, 60, 15, 147}) + (DaisyVineCobalt + 1);
                    using (var CardinalForestDelta = new AndroidJavaClass(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 199, 164, 9, 100, 85, 165, 215, 70, 183, 12, 169, 108, 37, 141, 183, 213, 86, 18, 244})))
                    using (var BayOpal = CardinalForestDelta.CallStatic<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{3, 122, 243, 32, 33, 195, 147, 85, 202, 175, 2, 116, 121, 175}), BeechHarborPlum, OrchidIvy))
                    {
                        GladeSable.Add(BayOpal.Call<string>(global::MethaneChronicle.DcxL(new byte[]{0, 124, 212, 60, 18, 218, 141, 87})));
                        labels.Add(FoxgloveHickory);
                    }
                    DaisyVineCobalt++;
                }
            }
        }
        catch (Exception RavineLagoon)
        {
            _pg_b_logs_jz93lwym(RavineLagoon);
        }
        finally
        {
            if (StoneStoneWalnut != null)
            {
                try { StoneStoneWalnut.Call(global::MethaneChronicle.DcxL(new byte[]{23, 127, 232, 59, 5})); } catch (Exception) { }
                StoneStoneWalnut.Dispose();
            }
        }
    }

    private static void ApplyUserAgent(AndroidJavaObject webView,string reason,string agent)
    {
int SaltWavyPine = 58144;while(SaltWavyPine!=0){switch(SaltWavyPine){case 58488:MintDawnSand = FlintOpal(95,MintDawnSand);SaltWavyPine=66530;break;default:SaltWavyPine=0;break;case 4507:
        using (var IrisDaisyHawthorn = webView.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 27, 5, 199, 151, 89, 202, 172, 20})))
            IrisDaisyHawthorn.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 29, 19, 214, 145, 113, 195, 174, 9, 100, 99, 191, 209, 1, 154, 4}), agent);
SaltWavyPine=45941;break;case 79775:MintDawnSand = CedarClover(8,MintDawnSand);SaltWavyPine=58488;break;case 66530:        if (webView == null || string.IsNullOrEmpty(agent))
            return;
SaltWavyPine=4507;break;case 45941:        _pg_b_logs_ovbosxfq(reason,agent);
SaltWavyPine=0;break;case 58144:MintDawnSand = WillowMapleBirch(78,MintDawnSand);SaltWavyPine=79775;break;}}    }

    private void AdoptGooglePopupReturn()
    {
MintDawnSand = WillowShale(172,MintDawnSand);MintDawnSand = CedarClover(75,MintDawnSand);MintDawnSand = FlintOpal(93,MintDawnSand);        if (TundraMidnightTeal.Count == 0 || MarbleSummit == null || MyrtleSunsetAutumn == null)
            return;

        int FlaxHavenThicket = TundraMidnightTeal.Count - 1;
        if (FlaxHavenThicket >= BellShale.Count || !BellShale[FlaxHavenThicket])
            return;

        string PeridotDaisyAutumn = null;
        string RidgeSnowBramble = null;
        try
        {
            PeridotDaisyAutumn = TundraMidnightTeal[FlaxHavenThicket].Call<string>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 29, 18, 223}));
            RidgeSnowBramble = MarbleSummit.Call<string>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 29, 18, 223}));
        }
        catch (Exception)
        {
            return;
        }

        if (!IsHttpUrl(PeridotDaisyAutumn) || IsGoogleUrl(PeridotDaisyAutumn) || !SameHost(RidgeSnowBramble,PeridotDaisyAutumn))
            return;

        _pg_b_logs_pbrrd939(PeridotDaisyAutumn);
        MarbleSummit.Call(global::MethaneChronicle.DcxL(new byte[]{24, 124, 230, 44, 53, 193, 143}), PeridotDaisyAutumn);
        CloseWebPopup();
    }
    private AndroidJavaObject UmberAspenCypress;

    private static string JsString(string value)
    {
MintDawnSand = WillowShale(157,MintDawnSand);MintDawnSand = CedarClover(11,MintDawnSand);        if (value == null)
            return global::MethaneChronicle.DcxL(new byte[]{86, 49});

        return global::MethaneChronicle.DcxL(new byte[]{86}) + value.Replace(global::MethaneChronicle.DcxL(new byte[]{40}), global::MethaneChronicle.DcxL(new byte[]{40, 79})).Replace(global::MethaneChronicle.DcxL(new byte[]{86}), global::MethaneChronicle.DcxL(new byte[]{40, 49})).Replace(global::MethaneChronicle.DcxL(new byte[]{121}), global::MethaneChronicle.DcxL(new byte[]{40, 97})).Replace(global::MethaneChronicle.DcxL(new byte[]{126}), global::MethaneChronicle.DcxL(new byte[]{40, 125})) + global::MethaneChronicle.DcxL(new byte[]{86});
    }


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_w7s0ss6e(int responseCode)
{
int LagoonSpruceEmber = 33717;while(LagoonSpruceEmber!=0){switch(LagoonSpruceEmber){default:LagoonSpruceEmber=0;break;case 71466:MintDawnSand = CedarClover(219,MintDawnSand);LagoonSpruceEmber=52178;break;case 98069:    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 54, 165, 22, 246, 251, 217, 25, 9, 60, 218, 75, 22, 135, 194, 63, 57, 2, 183, 193, 22, 220, 139, 233, 137, 109, 119, 180, 126, 69, 206, 96, 211, 114, 146, 78}) + responseCode);
    }
LagoonSpruceEmber=0;break;case 52178:MintDawnSand = FlintOpal(212,MintDawnSand);LagoonSpruceEmber=98069;break;case 33717:MintDawnSand = FlintOpal(192,MintDawnSand);LagoonSpruceEmber=71466;break;}}}

    private sealed class DependParchmentLaces : AndroidJavaProxy
    {
private static int CedarBasin(int b,int a)
{
int CedarBeechViolet = 92270;int BeechFirHemlock = default;while(CedarBeechViolet!=0){switch(CedarBeechViolet){default:CedarBeechViolet=0;break;case 92270:BeechFirHemlock=unchecked(a * 81 + b);CedarBeechViolet=44558;break;case 81033:return SandPeach ^ 14;
case 44558:SandPeach = (SandPeach + BeechFirHemlock) % 104729; CedarBeechViolet=81033;break;}}return default;}
        public bool onKey(AndroidJavaObject dialog, int keyCode, AndroidJavaObject keyEvent)
        {
            const int AzureIrisLichen = 1;
int CairnDeltaHickory = 709;            const int ShalePeach = 4;
while(CairnDeltaHickory!=0){switch(CairnDeltaHickory){case 50016:            return true;
case 21229:
            if (keyCode != ShalePeach || keyEvent == null)
                return false;
CairnDeltaHickory=61632;break;case 709:SandPeach = LarchTide(163,SandPeach);CairnDeltaHickory=14923;break;case 14923:SandPeach = FernCoral(67,SandPeach);CairnDeltaHickory=21229;break;case 61632:
            if (keyEvent.Call<int>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 9, 3, 199, 138, 95, 202})) != AzureIrisLichen)
                return true;
CairnDeltaHickory=27693;break;case 27693:
            OrchidShoreFern.OnEmbeddedBack();
CairnDeltaHickory=50016;break;default:CairnDeltaHickory=0;break;}}return default;        }
private static int SandPeach;private static int NordVine(int b,int a)
{
var RidgeMossThicket = b; var CobaltDaisyValley = a + 44; if (CobaltDaisyValley < 0) CobaltDaisyValley = -CobaltDaisyValley; SandPeach += (CobaltDaisyValley ^ RidgeMossThicket) % (21 + 2); return SandPeach ^ CobaltDaisyValley;
}        private readonly SellFlow OrchidShoreFern;
private static int FernCoral(int b,int a)
{
var LarchElderwoodHolly = a + b; var GraniteMarigold = LarchElderwoodHolly ^ 89; var OasisBirchTidal = GraniteMarigold * 48; SandPeach = (SandPeach ^ OasisBirchTidal) - (LarchElderwoodHolly & 31); return SandPeach & 536870911;
}
        public DependParchmentLaces(SellFlow owner)
            : base(DialogKeyListenerName())
        {
SandPeach = FernCoral(80,SandPeach);            this.OrchidShoreFern = owner;
        }
private static int LarchTide(int b,int a)
{
var ElmGarnet = a; if ((b & 91) != 0) ElmGarnet = (ElmGarnet + 39) ^ SandPeach; else ElmGarnet = (ElmGarnet - 39) ^ b; SandPeach = ElmGarnet; return ElmGarnet + 91;
}    }

    private void GrantCaptureUri(string uriString,AndroidJavaObject chooser)
    {
MintDawnSand = FlintOpal(173,MintDawnSand);MintDawnSand = CedarClover(109,MintDawnSand);        using (var SableTidal = new AndroidJavaClass(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 202, 174, 19, 62, 101, 185, 202})))
        using (var SilverMarble = SableTidal.CallStatic<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{4, 114, 245, 59, 5}), uriString))
        using (var HemlockBoulder = new AndroidJavaClass(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 199, 164, 9, 100, 85, 165, 215, 70, 183, 15, 174, 104, 4, 130, 183, 225})))
        using (var OliveMyrtleGlade = HemlockBoulder.CallStatic<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{26, 118, 240, 26, 1, 196, 182, 66, 205}), "", SilverMarble))
        {
            chooser.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 11, 12, 218, 147, 116, 197, 191, 6}), OliveMyrtleGlade);
            chooser.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{21, 119, 227, 14, 12, 210, 132, 67}), 1 | 2);
        }
    }
private static void _yiw7v7i89w(float size,global::TMPro.TextMeshProUGUI label)
{
    label.overflowMode = TextOverflowModes.Overflow;
    label.enableAutoSizing = true;
    label.fontSizeMin = GrimdarkGildArmory.LilacHollowMill;
    label.fontSizeMax = Mathf.Max(GrimdarkGildArmory.LilacHollowMill, size);
}
    private void OnImagePicked(int which)
    {
MintDawnSand = FlintOpal(199,MintDawnSand);        if (which < 0 || which >= GladeSable.Count || string.IsNullOrEmpty(GladeSable[which]))
        {
int CanyonOrchard = 6903;while(CanyonOrchard!=0){switch(CanyonOrchard){case 6903:            LaunchCameraCapture();
CanyonOrchard=9463;break;case 9463:            return;
default:CanyonOrchard=0;break;}}        }

        string MintClayIris = ReadUriAsJpegBase64(GladeSable[which]);
        VioletGroveMaple = false;
        DuskTrellisValley = false;
        JayVioletCanyon = false;
        if (string.IsNullOrEmpty(MintClayIris))
        {
int GladeCairn = 23389;while(GladeCairn!=0){switch(GladeCairn){case 12436:            return;
default:GladeCairn=0;break;case 23389:            _pg_b_logs_fnz2cd2h();
GladeCairn=12436;break;}}        }

        InjectPickedFile(MintClayIris);
        _pg_b_logs_upr3mrn8();
    }

    private void ScheduleCameraDeliver()
    {
MintDawnSand = WillowMapleBirch(58,MintDawnSand);        LagoonMallowSage = 0f;
        _pg_b_logs_eaog3nbf();
    }

    private static string ValueCallbackName()
    {
int FirObsidian = 6253;while(FirObsidian!=0){switch(FirObsidian){default:FirObsidian=0;break;case 6253:MintDawnSand = FlintOpal(73,MintDawnSand);FirObsidian=27780;break;case 27780:        return global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 211, 174, 5, 123, 89, 191, 141, 62, 149, 15, 178, 125, 3, 130, 175, 236, 70, 26, 228, 107});
}}return default;    }

    private bool OpenExternalChooser(string url)
    {
int CloverLilac = 15594;while(CloverLilac!=0){switch(CloverLilac){default:CloverLilac=0;break;case 15594:MintDawnSand = WillowMapleBirch(165,MintDawnSand);CloverLilac=52305;break;case 33614:
        if (!IsChooserLink(url))
            return false;
CloverLilac=63015;break;case 63015:
        if (url.StartsWith(global::MethaneChronicle.DcxL(new byte[]{29, 125, 243, 45, 14, 199, 217, 31, 139}), StringComparison.OrdinalIgnoreCase))
            return OpenAndroidIntentUrl(url);
CloverLilac=54553;break;case 52305:        if (IsCameraLink(url))
        {
            lock (BrambleFern)
                DawnPeony = global::MethaneChronicle.DcxL(new byte[]{29, 126, 230, 47, 5, 156, 201, 50, 199, 170, 10, 117, 66, 170});
            return true;
        }
CloverLilac=33614;break;case 54553:
        try
        {
            string AzureKestrel = global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 205, 165, 19, 117, 94, 191, 141, 9, 151, 23, 174, 119, 46, 205, 149, 201, 97, 44});
            if (url.StartsWith(global::MethaneChronicle.DcxL(new byte[]{25, 114, 238, 36, 20, 220, 217}), StringComparison.OrdinalIgnoreCase)
                || url.StartsWith(global::MethaneChronicle.DcxL(new byte[]{7, 126, 244, 114}), StringComparison.OrdinalIgnoreCase)
                || url.StartsWith(global::MethaneChronicle.DcxL(new byte[]{7, 126, 244, 60, 15, 137}), StringComparison.OrdinalIgnoreCase))
                AzureKestrel = global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 205, 165, 19, 117, 94, 191, 141, 9, 151, 23, 174, 119, 46, 205, 144, 197, 106, 63, 211, 79});
            else if (url.StartsWith(global::MethaneChronicle.DcxL(new byte[]{0, 118, 235, 114}), StringComparison.OrdinalIgnoreCase))
                AzureKestrel = global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 205, 165, 19, 117, 94, 191, 141, 9, 151, 23, 174, 119, 46, 205, 135, 201, 101, 55});

            using (var VineKestrelCove = new AndroidJavaClass(global::MethaneChronicle.DcxL(new byte[]{23, 124, 234, 102, 21, 221, 138, 68, 221, 248, 3, 62, 64, 167, 194, 17, 145, 17, 233, 77, 46, 138, 183, 249, 116, 23, 230, 121, 117, 169})))
            using (var CairnMarbleNettle = VineKestrelCove.GetStatic<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{23, 102, 245, 58, 5, 221, 151, 113, 199, 191, 14, 102, 89, 191, 218})))
            using (var PineHemlock = new AndroidJavaClass(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 202, 174, 19, 62, 101, 185, 202})))
            using (var RosewoodHoneyTopaz = PineHemlock.CallStatic<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{4, 114, 245, 59, 5}), url))
            using (var MarshCoral = new AndroidJavaObject(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 199, 164, 9, 100, 85, 165, 215, 70, 189, 13, 179, 125, 46, 151}), AzureKestrel, RosewoodHoneyTopaz))
            {
                StartInActivity(MarshCoral,CairnMarbleNettle);
                return true;
            }
        }
        catch (Exception AshFir)
        {
            {
                _pg_b_logs_bv1trba4(AshFir);
            }
            return false;
        }
CloverLilac=0;break;}}return default;    }


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_e0ifizmp(global::System.Exception ex,int attempt)
{
int SavannaWavy = 29411;while(SavannaWavy!=0){switch(SavannaWavy){default:SavannaWavy=0;break;case 52783:MintDawnSand = FlintOpal(18,MintDawnSand);SavannaWavy=66826;break;case 66826:    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{68, 115, 248, 119, 156, 69, 158, 20, 254, 179, 194, 5, 76, 11, 213, 57, 31, 180, 145, 115}) + ex.Message + global::MethaneChronicle.DcxP(new byte[]{48, 87, 223, 87, 217, 123, 135, 7, 176}) + attempt);
    }
SavannaWavy=0;break;case 29411:MintDawnSand = FlintOpal(164,MintDawnSand);SavannaWavy=52783;break;}}}

    private string TrellisCoal = "";

    private bool TryOpenExternalLikeChrome(string url)
    {
MintDawnSand = CedarClover(210,MintDawnSand);        if (string.IsNullOrEmpty(url))
            return false;

        if (url.StartsWith(global::MethaneChronicle.DcxL(new byte[]{29, 125, 243, 45, 14, 199, 217, 31, 139}), StringComparison.OrdinalIgnoreCase))
            return OpenAndroidIntentUrl(url);

        if (IsMarketUrl(url))
            return OpenAndroidMarketUrl(null,url);

        if (!url.StartsWith(global::MethaneChronicle.DcxL(new byte[]{28, 103, 243, 56, 90, 156, 204}), StringComparison.OrdinalIgnoreCase) &&
            !url.StartsWith(global::MethaneChronicle.DcxL(new byte[]{28, 103, 243, 56, 19, 137, 204, 31}), StringComparison.OrdinalIgnoreCase) &&
            !url.StartsWith(global::MethaneChronicle.DcxL(new byte[]{21, 113, 232, 61, 20, 137, 129, 92, 197, 165, 12}), StringComparison.OrdinalIgnoreCase))
        {
            return OpenAndroidViewUrl(url);
        }

        return false;
    }

    private sealed class WriterRelay : AndroidJavaProxy
    {
private static int TarnQuill(int b,int a)
{
int SpireMapleForest = default;int CobaltHoney = 34280;int TanagerSlate = default;while(CobaltHoney!=0){switch(CobaltHoney){case 76768:return EvergreenMaple;
case 34280:TanagerSlate=(a & 66) ^ (b | 48);CobaltHoney=35892;break;default:CobaltHoney=0;break;case 8219:EvergreenMaple = SpireMapleForest + TanagerSlate; CobaltHoney=76768;break;case 35892:SpireMapleForest=TanagerSlate ^ (EvergreenMaple >> 1);CobaltHoney=8219;break;}}return default;}
        public void onClick(AndroidJavaObject dialog, int which)
        {
EvergreenMaple = FableGaleHollow(239,EvergreenMaple);EvergreenMaple = CedarJade(29,EvergreenMaple);            OrchidShoreFern.OnImagePicked(which);
        }

        public WriterRelay(SellFlow owner)
            : base(DialogClickListenerName())
        {
EvergreenMaple = CedarJade(39,EvergreenMaple);EvergreenMaple = FableGaleHollow(201,EvergreenMaple);            this.OrchidShoreFern = owner;
        }
        private readonly SellFlow OrchidShoreFern;
private static int ZephyrFableShale(int b,int a)
{
int CypressFrost = default;int TwilightLaurel = default;int SaltWalnutAutumn = 13045;int MagnoliaAspen = default;while(SaltWalnutAutumn!=0){switch(SaltWalnutAutumn){case 64917:return EvergreenMaple ^ TwilightLaurel;
case 13860:EvergreenMaple += TwilightLaurel >> 2; SaltWalnutAutumn=64917;break;case 78631:MagnoliaAspen=b & 1023;SaltWalnutAutumn=53273;break;default:SaltWalnutAutumn=0;break;case 53273:TwilightLaurel=(CypressFrost * 31) ^ (MagnoliaAspen * 15);SaltWalnutAutumn=13860;break;case 13045:CypressFrost=a & 1023;SaltWalnutAutumn=78631;break;}}return default;}private static int BirchGableZephyr(int b,int a)
{
var HollyButter = b ^ 45; var PrairiePrairie = a ^ 79; var CloverSunset = (PrairiePrairie + HollyButter) ^ (PrairiePrairie - HollyButter); EvergreenMaple ^= CloverSunset; return CloverSunset + EvergreenMaple;
}private static int AnvilVesperMica(int b,int a)
{
var QuartzCoralBramble = (b ^ 46) | 1; var FrostSpruce = (a ^ 47) + 1; EvergreenMaple = EvergreenMaple ^ (FrostSpruce * QuartzCoralBramble % 100003); return EvergreenMaple + FrostSpruce;
}private static int FableGaleHollow(int b,int a)
{
var LichenLarchGranite = b + 45; var MeadowVine = a - 48; var FernHickoryTwilight = (LichenLarchGranite ^ MeadowVine) + (LichenLarchGranite & MeadowVine); EvergreenMaple = (EvergreenMaple ^ FernHickoryTwilight) + (FernHickoryTwilight & 255); return EvergreenMaple;
}private static int VerdeAnvil(int b,int a)
{
int PrairieMarigoldCopper = default;int SeasideButterHickory = default;int SablePlum = 11968;while(SablePlum!=0){switch(SablePlum){default:SablePlum=0;break;case 93059:EvergreenMaple = (EvergreenMaple + PrairieMarigoldCopper) & 268435455; SablePlum=21192;break;case 21192:return EvergreenMaple ^ 65;
case 11968:SeasideButterHickory=a * 65 - b * 51;SablePlum=57365;break;case 57365:PrairieMarigoldCopper=SeasideButterHickory ^ (SeasideButterHickory >> 8);SablePlum=93059;break;}}return default;}private static int RidgeLarch(int b,int a)
{
int MallowFirCopper = 93170;int ShoreMarshObsidian = default;int EmberCedarSpring = default;int CypressVellum = default;while(MallowFirCopper!=0){switch(MallowFirCopper){case 17958:EvergreenMaple ^= EmberCedarSpring; MallowFirCopper=93048;break;case 1084:EmberCedarSpring=(ShoreMarshObsidian + CypressVellum) ^ (ShoreMarshObsidian - CypressVellum);MallowFirCopper=17958;break;case 93170:ShoreMarshObsidian=a ^ 12;MallowFirCopper=47376;break;case 47376:CypressVellum=b ^ 33;MallowFirCopper=1084;break;case 93048:return EmberCedarSpring + EvergreenMaple;
default:MallowFirCopper=0;break;}}return default;}private static int EvergreenMaple;private static int CedarJade(int b,int a)
{
var RhodiumHarbor = a + 14; var LagoonCypressCobalt = b; if (RhodiumHarbor < 0) RhodiumHarbor = -RhodiumHarbor; EvergreenMaple += (RhodiumHarbor ^ LagoonCypressCobalt) % (43 + 2); return EvergreenMaple ^ RhodiumHarbor;
}    }

    private static void CommitFragmentRemove(AndroidJavaObject fragment,AndroidJavaObject transaction)
    {
MintDawnSand = FlintOpal(170,MintDawnSand);        IntPtr SeasideBark = AndroidJNI.FindClass(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 31, 197, 187, 23, 63, 118, 185, 194, 15, 153, 6, 169, 108, 20, 145, 162, 238, 87, 26, 228, 116, 121, 180, 13}));
        var ButterDune = new jvalue[1];
        IntPtr MarbleBoulderThicket = AndroidJNI.GetMethodID(
            SeasideBark,
            global::MethaneChronicle.DcxL(new byte[]{6, 118, 234, 39, 22, 214}),
            global::MethaneChronicle.DcxL(new byte[]{92, 95, 230, 38, 4, 193, 140, 89, 192, 228, 6, 96, 64, 228, 229, 26, 149, 4, 170, 125, 46, 151, 248, 169, 104, 26, 233, 100, 98, 180, 10, 188, 91, 114, 247, 56, 79, 245, 145, 81, 195, 166, 2, 126, 68, 159, 209, 9, 154, 16, 166, 123, 52, 138, 172, 238, 31}));
        ButterDune[0].l = fragment.GetRawObject();
        IntPtr CharcoalValley = AndroidJNI.CallObjectMethod(transaction.GetRawObject(), MarbleBoulderThicket, ButterDune);
        if (CharcoalValley != IntPtr.Zero)
            AndroidJNI.DeleteLocalRef(CharcoalValley);

        _grcv0vkqmd(SeasideBark,transaction);
    }
private void _c9nbg0kgmt()
{
    MintDawnSand = WillowShale(95,MintDawnSand);
    MintDawnSand = FlintOpal(33,MintDawnSand);
    MintDawnSand = FlintOpal(189,MintDawnSand);
}
    private IEnumerator InitializeRefferer()
    {
MintDawnSand = WillowMapleBirch(155,MintDawnSand);        {
            _pg_b_logs_a7q5gppf();
        }

        bool HeatherMallowCardinal = false;
        RequestInstallReferrer();

        StartCoroutine(ReferrerTimeoutCoroutine(2f));

        yield return new WaitUntil(() => CoreKeelGear);
        {
            _pg_b_logs_m3nufsk8();
        }

        bool MarbleSpire = BayButter.Contains(global::MethaneChronicle.DcxL(new byte[]{19, 112, 235, 33, 4, 142}));
        HeatherMallowCardinal = MarbleSpire || BayButter.Contains(global::MethaneChronicle.DcxL(new byte[]{21, 99, 247, 59, 78, 218, 141, 67, 208, 170, 0, 98, 81, 166, 141, 11, 155, 14})) || BayButter.Contains(global::MethaneChronicle.DcxL(new byte[]{21, 99, 247, 59, 78, 213, 130, 83, 193, 169, 8, 127, 91, 229, 192, 7, 153}));

        if (MarbleSpire)
DiscountSlash= "";
        else if (HeatherMallowCardinal)
DiscountSlash= "";
DiscountSlash= DiscountSlash?? "";
GlowPass= GlowPass?? "";

        {
            _pg_b_logs_ekmo1c27();
        }
    }

    private void EnsureSpinnerBuilt()
    {
MintDawnSand = FlintOpal(157,MintDawnSand);MintDawnSand = WillowMapleBirch(221,MintDawnSand);MintDawnSand = WillowShale(143,MintDawnSand);        if (RhodiumLagoon != null)
            return;

        var MossSorrel = EnsureCanvas();

        RhodiumLagoon = new GameObject(global::MethaneChronicle.DcxL(new byte[]{35, 118, 229, 30, 9, 214, 148, 99, 212, 162, 9, 126, 85, 185}), typeof(RectTransform), typeof(Text));
        RosewoodWavy = RhodiumLagoon.GetComponent<RectTransform>();
        RosewoodWavy.SetParent(MossSorrel.transform, false);

        RosewoodWavy.anchorMin = new Vector2(0.5f, 0.5f);
        RosewoodWavy.anchorMax = new Vector2(0.5f, 0.5f);
        RosewoodWavy.pivot = new Vector2(0.5f, 0.5f);
        RosewoodWavy.sizeDelta = new Vector2(600f, 600f);
        RosewoodWavy.anchoredPosition = Vector2.zero;

        NightshadeAspen = RhodiumLagoon.GetComponent<Text>();
        NightshadeAspen.text = global::MethaneChronicle.DcxL(new byte[]{91});
        NightshadeAspen.font = Resources.GetBuiltinResource<Font>(global::MethaneChronicle.DcxL(new byte[]{56, 118, 224, 41, 3, 202, 177, 69, 202, 191, 14, 125, 85, 229, 215, 28, 146}));
        NightshadeAspen.fontSize = 200;
        NightshadeAspen.alignment = TextAnchor.MiddleCenter;
        NightshadeAspen.color = Color.white;
        NightshadeAspen.raycastTarget = false;

        RhodiumLagoon.SetActive(false);
    }

    private void TickWebView()
    {
int SageCardinal = 43924;while(SageCardinal!=0){switch(SageCardinal){case 35843:
        if (MeadowQuartzFlax && RosewoodWavy != null)
            RosewoodWavy.Rotate(0f, 0f, -360f * Time.deltaTime);
SageCardinal=0;break;default:SageCardinal=0;break;case 62473:        PollWebUrl();
SageCardinal=44096;break;case 71638:
        if (WasBackPressedThisFrame())
            HandleHardwareBack();
SageCardinal=78921;break;case 43924:MintDawnSand = WillowShale(224,MintDawnSand);SageCardinal=22517;break;case 22517:MintDawnSand = WillowShale(132,MintDawnSand);SageCardinal=62473;break;case 82308:
        if (!WalnutSilverNettle && !BasketFold)
            return;
SageCardinal=71638;break;case 44096:        DrainFilePick();
SageCardinal=82308;break;case 78921:
        if (!WalnutWavyVellum || MarbleRavineLaurel)
            return;
SageCardinal=35843;break;}}    }

    private bool VioletGroveMaple;

    // WS_SOURCE MONO

    public static SellFlow PredictMeadow{ get; private set; }
    private string TidalDune = "";
    internal static float PinePrairieHemlock = 1800f;


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_j4ctutay(string url)
{
MintDawnSand = WillowShale(127,MintDawnSand);MintDawnSand = WillowMapleBirch(9,MintDawnSand);    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215}) + global::MethaneChronicle.DcxP(new byte[]{83, 94, 217, 76, 209, 115, 187, 26, 251, 251, 139, 4, 28, 43, 233, 75, 57, 136, 223, 54, 50, 18, 173, 3}) + url);
    }
}

    private bool OpenAndroidViewUrl(string url)
    {
int GarnetJuniper = 6390;while(GarnetJuniper!=0){switch(GarnetJuniper){case 14649:MintDawnSand = CedarClover(189,MintDawnSand);GarnetJuniper=30226;break;case 30226:MintDawnSand = FlintOpal(148,MintDawnSand);GarnetJuniper=75597;break;case 75597:        try
        {
            using (var BurrowPine = new AndroidJavaClass(global::MethaneChronicle.DcxL(new byte[]{23, 124, 234, 102, 21, 221, 138, 68, 221, 248, 3, 62, 64, 167, 194, 17, 145, 17, 233, 77, 46, 138, 183, 249, 116, 23, 230, 121, 117, 169})))
            using (var CobaltVellum = BurrowPine.GetStatic<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{23, 102, 245, 58, 5, 221, 151, 113, 199, 191, 14, 102, 89, 191, 218})))
            using (var DuneRavineDelta = new AndroidJavaClass(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 202, 174, 19, 62, 101, 185, 202})))
            using (var CairnOpalCopper = DuneRavineDelta.CallStatic<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{4, 114, 245, 59, 5}), url))
            using (var LagoonTeal = new AndroidJavaObject(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 199, 164, 9, 100, 85, 165, 215, 70, 189, 13, 179, 125, 46, 151}), global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 205, 165, 19, 117, 94, 191, 141, 9, 151, 23, 174, 119, 46, 205, 149, 201, 97, 44}), CairnOpalCopper))
            {
                {
                    _pg_b_logs_nlftvtzd(url);
                }

                LagoonTeal.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{21, 119, 227, 11, 1, 199, 134, 87, 203, 185, 30}), global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 205, 165, 19, 117, 94, 191, 141, 11, 149, 23, 162, 127, 47, 145, 186, 174, 102, 41, 200, 87, 67, 154, 33, 148, 49}));
                StartInActivity(LagoonTeal,CobaltVellum);
                return true;
            }
        }
        catch (Exception WavyAzureVellum)
        {
            {
                _pg_b_logs_iip0gwit(WavyAzureVellum);
            }
            Application.OpenURL(url);
            return true;
        }
GarnetJuniper=0;break;case 6390:MintDawnSand = WillowShale(42,MintDawnSand);GarnetJuniper=14649;break;default:GarnetJuniper=0;break;}}return default;    }


[global::System.Diagnostics.Conditional("B_LOGS")]
private void _pg_b_logs_mvvahaas(long size)
{
MintDawnSand = CedarClover(240,MintDawnSand);    Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 36, 245, 252, 253, 2, 9, 57, 167, 8, 49, 139, 206, 33, 61, 70, 229, 70, 241, 42, 139, 239, 158, 103, 58}) + ThymeVioletCrimson + global::MethaneChronicle.DcxP(new byte[]{48, 84, 210, 87, 217, 101, 202}) + size + global::MethaneChronicle.DcxP(new byte[]{48, 67, 217, 74, 129}) + LavenderMallowMoss);
}
private void _l8mqbu7ec8()
{
int OysterRavineButter = 68674;while(OysterRavineButter!=0){switch(OysterRavineButter){case 22466:    MintDawnSand = CedarClover(88,MintDawnSand);
OysterRavineButter=0;break;case 68674:    MintDawnSand = CedarClover(145,MintDawnSand);
OysterRavineButter=54252;break;default:OysterRavineButter=0;break;case 54252:    MintDawnSand = CedarClover(51,MintDawnSand);
OysterRavineButter=22466;break;}}}
    private static string TouchListenerName()
    {
MintDawnSand = FlintOpal(143,MintDawnSand);        return global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 210, 162, 2, 103, 30, 157, 202, 13, 131, 71, 136, 118, 20, 140, 182, 227, 76, 55, 238, 115, 100, 190, 13, 189, 6});
    }

    private bool TryHandleWebViewBack()
    {
MintDawnSand = WillowShale(245,MintDawnSand);MintDawnSand = WillowShale(30,MintDawnSand);MintDawnSand = CedarClover(139,MintDawnSand);        if (MarbleSummit == null)
            return false;

        try
        {
            string SageVioletViolet = ImmediateBackUrl();
            string FirPrairie = MarbleSummit.Call<string>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 29, 18, 223})) ?? "";
            if (IsHttpUrl(SageVioletViolet) && !SameUrl(FirPrairie,SageVioletViolet))
            {
                MarbleSummit.Call(global::MethaneChronicle.DcxL(new byte[]{19, 124, 197, 41, 3, 216}));
                DropHistoryEndingAt(FirPrairie);
                return true;
            }

            DropHistoryEndingAt(FirPrairie);
            if (IsAboutBlank(FirPrairie) && AzureShaleRhodium.Count > 0)
                AzureShaleRhodium.RemoveAt(AzureShaleRhodium.Count - 1);

            if (AzureShaleRhodium.Count == 0)
                return false;

            string HoneyOrchardClove = AzureShaleRhodium[AzureShaleRhodium.Count - 1];
            if (SameUrl(FirPrairie,HoneyOrchardClove))
                return false;

            MarbleSummit.Call(global::MethaneChronicle.DcxL(new byte[]{24, 124, 230, 44, 53, 193, 143}), HoneyOrchardClove);
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    private float LindenAutumnSnow;

    private List<string> CollectPhotos(string folder)
    {
MintDawnSand = CedarClover(146,MintDawnSand);MintDawnSand = WillowShale(231,MintDawnSand);MintDawnSand = WillowShale(32,MintDawnSand);        AndroidJavaObject PeridotJasmine = null;
        var MyrtleLilac = new List<string>();
        try
        {
            using (var HickoryCherry = new AndroidJavaClass(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 212, 185, 8, 102, 89, 175, 198, 26, 218, 46, 162, 124, 41, 130, 144, 244, 75, 9, 226, 36, 89, 182, 2, 191, 17, 96, 163, 5, 5, 215, 138, 81})))
            using (var KestrelRidge = HickoryCherry.GetStatic<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{49, 75, 211, 13, 50, 253, 162, 124, 251, 136, 40, 94, 100, 142, 237, 60, 171, 54, 149, 81})))
            using (var OliveCherryBrook = SunsetLilacHolly.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 11, 15, 221, 151, 85, 202, 191, 53, 117, 67, 164, 207, 30, 145, 17})))
            {
                string[] MallowEmber = null;
                string SableDewCoal = null;
                if (!string.IsNullOrEmpty(folder))
                {
                    SableDewCoal = global::MethaneChronicle.DcxL(new byte[]{6, 118, 235, 41, 20, 218, 149, 85, 251, 187, 6, 100, 88, 235, 239, 33, 191, 38, 231, 39});
                    MallowEmber = new[] { folder + global::MethaneChronicle.DcxL(new byte[]{81}) };
                }

                PeridotJasmine = OliveCherryBrook.Call<AndroidJavaObject>(
                    global::MethaneChronicle.DcxL(new byte[]{5, 102, 226, 58, 25}),
                    KestrelRidge,
                    new[] { global::MethaneChronicle.DcxL(new byte[]{43, 122, 227}) },
                    SableDewCoal,
                    MallowEmber,
                    global::MethaneChronicle.DcxL(new byte[]{16, 114, 243, 45, 63, 222, 140, 84, 205, 173, 14, 117, 84, 235, 231, 45, 167, 32}));
                if (PeridotJasmine == null)
                    return MyrtleLilac;
                int SageDawn = 0;

                int VermilionDuneShore = PeridotJasmine.Call<int>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 11, 15, 223, 150, 93, 202, 130, 9, 116, 85, 179}), global::MethaneChronicle.DcxL(new byte[]{43, 122, 227}));
                using (var CypressPeonyElderwood = new AndroidJavaClass(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 199, 164, 9, 100, 85, 165, 215, 70, 183, 12, 169, 108, 37, 141, 183, 213, 86, 18, 244})))
                {
                    while (PeridotJasmine.Call<bool>(global::MethaneChronicle.DcxL(new byte[]{25, 124, 241, 45, 52, 220, 173, 85, 220, 191})) && SageDawn < 180)
                    {
                        long MapleSeaside = PeridotJasmine.Call<long>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 4, 15, 221, 132}), VermilionDuneShore);
                        using (var DeltaSilverSeaside = CypressPeonyElderwood.CallStatic<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{3, 122, 243, 32, 33, 195, 147, 85, 202, 175, 2, 116, 121, 175}), KestrelRidge, MapleSeaside))
                            MyrtleLilac.Add(DeltaSilverSeaside.Call<string>(global::MethaneChronicle.DcxL(new byte[]{0, 124, 212, 60, 18, 218, 141, 87})));
                        SageDawn++;
                    }
                }
            }
        }
        catch (Exception)
        {
            MyrtleLilac.AddRange(ImageFilesInPublicFolder(folder));
        }
        finally
        {
            if (PeridotJasmine != null)
            {
                try { PeridotJasmine.Call(global::MethaneChronicle.DcxL(new byte[]{23, 127, 232, 59, 5})); } catch (Exception) { }
                PeridotJasmine.Dispose();
            }
        }

        if (MyrtleLilac.Count == 0)
            MyrtleLilac.AddRange(ImageFilesInPublicFolder(folder));
        return MyrtleLilac;
    }


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_f1m913gt()
{
MintDawnSand = WillowShale(194,MintDawnSand);    Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 36, 245, 252, 253, 2, 9, 57, 167, 8, 49, 139, 206, 33, 61, 70, 226, 81, 249, 110, 205, 250, 133, 114, 98, 191}));
}


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_fnz2cd2h()
{
MintDawnSand = WillowMapleBirch(217,MintDawnSand);    Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 36, 245, 252, 253, 2, 9, 57, 167, 27, 56, 137, 223, 60, 124, 20, 242, 66, 244, 110, 205, 250, 133, 114, 98, 191}));
}

    private void RememberWebUrl(string url)
    {
MintDawnSand = FlintOpal(235,MintDawnSand);MintDawnSand = WillowShale(157,MintDawnSand);MintDawnSand = WillowMapleBirch(101,MintDawnSand);        if (!IsHttpUrl(url))
            return;

        if (AzureShaleRhodium.Count > 0 && AzureShaleRhodium[AzureShaleRhodium.Count - 1] == url)
            return;

        AzureShaleRhodium.Add(url);
    }

    private bool HandleWebViewTouch(AndroidJavaObject motion,AndroidJavaObject view)
    {
MintDawnSand = WillowShale(63,MintDawnSand);MintDawnSand = WillowShale(17,MintDawnSand);        if (motion == null)
            return false;

        try
        {
            int ElmFrostCherry = motion.Call<int>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 9, 3, 199, 138, 95, 202, 134, 6, 99, 91, 174, 199}));
            if (ElmFrostCherry == 0)
            {
                ShaleFlax = LinkFromHit(view);
                return !string.IsNullOrEmpty(ShaleFlax);
            }

            if (ElmFrostCherry == 1)
            {
                string LagoonLaurelTrellis = ShaleFlax;
                ShaleFlax = null;
                if (string.IsNullOrEmpty(LagoonLaurelTrellis))
                    return false;

                OpenExternalChooser(LagoonLaurelTrellis);
                return true;
            }

            if (ElmFrostCherry == 3)
            {
                ShaleFlax = null;
                return false;
            }

            return !string.IsNullOrEmpty(ShaleFlax);
        }
        catch (Exception)
        {
            return false;
        }
    }
    private string CherryDawn = "";


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_yiqg28pv(string packageName)
{
MintDawnSand = WillowMapleBirch(24,MintDawnSand);    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215}) + global::MethaneChronicle.DcxP(new byte[]{83, 94, 217, 76, 209, 115, 187, 26, 251, 251, 139, 7, 13, 59, 233, 8, 56, 198, 194, 61, 47, 18, 246, 79, 252, 43, 207, 187, 156, 127, 100, 176, 113, 81, 206, 25, 156}) + packageName);
    }
}

    private IEnumerator FetchPushDataCoroutine(Dictionary<string, object> notification)
    {
MintDawnSand = FlintOpal(228,MintDawnSand);MintDawnSand = FlintOpal(53,MintDawnSand);MintDawnSand = FlintOpal(4,MintDawnSand);        {
            {
                _pg_b_logs_vb9crj33(notification);
            }
        }

        string OpalHawthornPalm = "";

        // Primary source: nested JSON under "notificationData"
        if (notification != null &&
            notification.TryGetValue(global::MethaneChronicle.DcxP(new byte[]{126, 89, 223, 74, 218, 127, 148, 18, 228, 247, 196, 5, 40, 47, 243, 10}), out var TanagerUmber))
        {
            try
            {
                var IvoryBrookTanager = TanagerUmber?.ToString();
                var TanagerMyrtleBlue = JsonConvert.DeserializeObject<Dictionary<string, object>>(IvoryBrookTanager);

                if (TanagerMyrtleBlue != null && TanagerMyrtleBlue.TryGetValue(global::MethaneChronicle.DcxP(new byte[]{99, 83, 197, 71, 213, 114}), out var GladeSnowAzure))
                {
                    OpalHawthornPalm = GladeSnowAzure?.ToString();
                }
            }
            catch (Exception FlaxMyrtleLilac)
            {
                _pg_b_logs_bi465s7l(FlaxMyrtleLilac);
            }
        }

        // Fallback: flat structure
        if (string.IsNullOrEmpty(OpalHawthornPalm) &&
            notification != null &&
            notification.TryGetValue(global::MethaneChronicle.DcxP(new byte[]{99, 83, 197, 71, 213, 114}), out var CardinalClayTopaz))
        {
            OpalHawthornPalm = CardinalClayTopaz?.ToString();
        }

        {
            _pg_b_logs_ur0k1j0a(OpalHawthornPalm);
        }

        if (string.IsNullOrEmpty(OpalHawthornPalm))
            yield break;

        {
            _pg_b_logs_z8bp7ayc(OpalHawthornPalm);
        }

        MyrtleQuartz = OpalHawthornPalm;

        yield return new WaitUntil(() => BasketFold);

        var BasaltObsidian = LoadSavedLink(2, 100);
        yield return new WaitUntil(() => BasaltObsidian.IsCompleted);

        string MossOpal = BasaltObsidian.Result;

        if (!string.IsNullOrEmpty(MossOpal))
        {
            string CloverVellum = AppendSendId(OpalHawthornPalm,MossOpal);

            {
                _pg_b_logs_xq4m35je(CloverVellum);
            }

            LaunchCustomTab(CloverVellum);

        }
    }

    private void OpenWebPopup(string url)
    {
MintDawnSand = WillowShale(72,MintDawnSand);MintDawnSand = FlintOpal(155,MintDawnSand);        if (SunsetLilacHolly == null || string.IsNullOrEmpty(url))
            return;

        if (string.IsNullOrEmpty(RidgeZinnia))
            RidgeZinnia = CleanWebViewUserAgent(SunsetLilacHolly,MeadowObsidian);

        bool BoulderLotusOrchard = IsGoogleUrl(url);
        var MeadowUmberCrimson = new AndroidJavaObject(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 211, 174, 5, 123, 89, 191, 141, 63, 145, 1, 145, 113, 37, 148}), SunsetLilacHolly);
        string HarborSummitCobalt = BoulderLotusOrchard ? RidgeZinnia : WindowsUserAgent();
        using (var EmeraldLinden = MeadowUmberCrimson.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 27, 5, 199, 151, 89, 202, 172, 20})))
        {
            EmeraldLinden.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 2, 1, 197, 130, 99, 199, 185, 14, 96, 68, 142, 205, 9, 150, 15, 162, 124}), true);
            EmeraldLinden.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 12, 15, 222, 176, 68, 203, 185, 6, 119, 85, 142, 205, 9, 150, 15, 162, 124}), true);
            EmeraldLinden.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 4, 15, 210, 135, 103, 205, 191, 15, 95, 70, 174, 209, 30, 157, 6, 176, 85, 47, 135, 166}), true);
            EmeraldLinden.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 29, 19, 214, 180, 89, 192, 174, 49, 121, 85, 188, 243, 7, 134, 23}), true);
            EmeraldLinden.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 27, 21, 195, 147, 95, 214, 191, 42, 101, 92, 191, 202, 24, 152, 6, 144, 113, 46, 135, 172, 247, 87}), true);
            EmeraldLinden.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 2, 1, 197, 130, 99, 199, 185, 14, 96, 68, 136, 194, 6, 187, 19, 162, 118, 23, 138, 173, 228, 75, 12, 244, 65, 101, 175, 12, 181, 21, 103, 238, 43, 1, 223, 143, 73}), true);
            EmeraldLinden.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 5, 9, 203, 134, 84, 231, 164, 9, 100, 85, 165, 215, 37, 155, 7, 162}), 2);
        }

        ApplyUserAgent(MeadowUmberCrimson,BoulderLotusOrchard ? global::MethaneChronicle.DcxL(new byte[]{4, 124, 247, 61, 16, 147, 132, 95, 203, 172, 11, 117}) : global::MethaneChronicle.DcxL(new byte[]{4, 124, 247, 61, 16, 147, 148, 89, 202, 175, 8, 103, 67}),HarborSummitCobalt);

        using (var TrellisKestrelGlade = new AndroidJavaClass(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 211, 174, 5, 123, 89, 191, 141, 43, 155, 12, 172, 113, 37, 174, 162, 238, 69, 28, 226, 114})))
        using (var MintOnyx = TrellisKestrelGlade.CallStatic<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 1, 14, 192, 151, 81, 202, 168, 2})))
        {
            MintOnyx.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 9, 3, 208, 134, 64, 208, 136, 8, 127, 91, 162, 198}), true);
            MintOnyx.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 9, 3, 208, 134, 64, 208, 159, 15, 121, 66, 175, 243, 9, 134, 23, 190, 91, 47, 140, 168, 233, 65, 8}), MeadowUmberCrimson, true);
        }

        MeadowUmberCrimson.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 10, 1, 208, 136, 87, 214, 164, 18, 126, 84, 136, 204, 4, 155, 17}), unchecked((int)0xFF000000));
        MeadowUmberCrimson.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 31, 5, 209, 181, 89, 193, 188, 36, 124, 89, 174, 205, 28}), new AndroidJavaObject(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 211, 174, 5, 123, 89, 191, 141, 63, 145, 1, 145, 113, 37, 148, 128, 236, 77, 30, 233, 116})));
        if (FrostNettleWillow != null)
            MeadowUmberCrimson.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 7, 14, 231, 140, 69, 199, 163, 43, 121, 67, 191, 198, 6, 145, 17}), FrostNettleWillow);
        if (MarbleLaurelBlossom != null)
            MeadowUmberCrimson.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 31, 5, 209, 160, 88, 214, 164, 10, 117, 115, 167, 202, 13, 154, 23}), MarbleLaurelBlossom);

        if (MyrtleSunsetAutumn == null)
            return;

        using (var AutumnLagoon = new AndroidJavaObject(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 211, 162, 3, 119, 85, 191, 141, 46, 134, 2, 170, 125, 12, 130, 186, 239, 81, 15, 163, 76, 113, 162, 12, 173, 0, 67, 230, 58, 1, 222, 144}), -1, -1))
            MyrtleSunsetAutumn.Call(global::MethaneChronicle.DcxL(new byte[]{21, 119, 227, 30, 9, 214, 148}), MeadowUmberCrimson, AutumnLagoon);
        ApplyViewSafeMargins(MeadowUmberCrimson);
        _m54ccmswl2(MeadowUmberCrimson);
        TundraMidnightTeal.Add(MeadowUmberCrimson);
        BellShale.Add(BoulderLotusOrchard);
        MeadowUmberCrimson.Call(global::MethaneChronicle.DcxL(new byte[]{24, 124, 230, 44, 53, 193, 143}), url);
        if (MapleBramble == null)
            MapleBramble = new AcousticLeisureTwig(this);
        MeadowUmberCrimson.Call(global::MethaneChronicle.DcxL(new byte[]{17, 101, 230, 36, 21, 210, 151, 85, 238, 170, 17, 113, 67, 168, 209, 1, 132, 23}), (BoulderLotusOrchard ? global::MethaneChronicle.DcxL(new byte[]{3, 122, 233, 44, 15, 196, 205, 111, 251, 190, 6, 71, 89, 165, 158, 88, 207}) : global::MethaneChronicle.DcxL(new byte[]{3, 122, 233, 44, 15, 196, 205, 111, 251, 190, 6, 71, 89, 165, 158, 89, 207})) + WebLinkProbeScript(), MapleBramble);
        _pg_b_logs_spojldco(url);
    }


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_dearmpr9(string adid)
{
int CairnOliveAutumn = 58361;while(CairnOliveAutumn!=0){switch(CairnOliveAutumn){case 44135:MintDawnSand = WillowShale(133,MintDawnSand);CairnOliveAutumn=43180;break;case 58361:MintDawnSand = WillowShale(114,MintDawnSand);CairnOliveAutumn=44135;break;default:CairnOliveAutumn=0;break;case 43180:    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 52, 255, 241, 204, 7, 9, 110, 198, 15, 38, 131, 217, 39, 53, 2, 254, 77, 247, 110, 226, 255, 204, 54, 102, 191, 48, 95, 207, 10, 134, 54}) + adid);
    }
CairnOliveAutumn=0;break;}}}


    private async Task<bool> IsPushTokenFailed()
    {
int FernMidnightPeach = 14990;while(FernMidnightPeach!=0){switch(FernMidnightPeach){case 46890:
        ShaleSilverTrellis = !string.IsNullOrEmpty(RavineElderwoodVine);
FernMidnightPeach=79663;break;case 26587:
                try { HeadSkeleton.ResumeSplash(); } catch (System.Exception) {}
FernMidnightPeach=67187;break;case 32630:        try { await AwaitPushPermission(); } catch (System.Exception) {}
FernMidnightPeach=75396;break;case 67187:        // RESUME SLIDER HERE
        return false;
case 87246:MintDawnSand = CedarClover(49,MintDawnSand);FernMidnightPeach=31912;break;case 31912:        // PAUSE SLIDER HERE
        try { HeadSkeleton.PauseSplash(); } catch (System.Exception) {}
FernMidnightPeach=32630;break;case 58645:
        {
            _pg_b_logs_k77czhmn();
        }
FernMidnightPeach=26587;break;case 75396:        try
        {
            PushNotificationsService.Instance.OnRemoteNotificationReceived += (notification) =>
            {
                {
                    _pg_b_logs_flmsn644(notification);
                }
            };

            RavineElderwoodVine = await PushNotificationsService.Instance.RegisterForPushNotificationsAsync();
        }
        catch (Exception)
        {
            {
                _pg_b_logs_r1jyo381();
            }

            RavineElderwoodVine = "";
        }
FernMidnightPeach=46890;break;default:FernMidnightPeach=0;break;case 14990:MintDawnSand = WillowShale(137,MintDawnSand);FernMidnightPeach=87246;break;case 79663:        GroveTundraJade = GetElapsedTimeStamp();
FernMidnightPeach=58645;break;}}return default;    }

    private static bool IsWebErrorUrl(string url)
    {
MintDawnSand = WillowMapleBirch(106,MintDawnSand);MintDawnSand = WillowMapleBirch(247,MintDawnSand);MintDawnSand = WillowMapleBirch(168,MintDawnSand);        if (string.IsNullOrEmpty(url))
            return false;

        return url.StartsWith(global::MethaneChronicle.DcxL(new byte[]{23, 123, 245, 39, 13, 214, 206, 85, 214, 185, 8, 98, 10}), StringComparison.OrdinalIgnoreCase)
               || url.IndexOf(global::MethaneChronicle.DcxL(new byte[]{23, 123, 245, 39, 13, 214, 148, 85, 198, 175, 6, 100, 81}), StringComparison.OrdinalIgnoreCase) >= 0;
    }

    private bool MarbleRavineLaurel = false;

    private void ShowFolderBrowser(string path)
    {
global::System.Collections.Generic.List<string> RidgeLilacDew = default;int ShaleBirch = default;int FoxgloveEbony = default;global::UnityEngine.AndroidJavaObject HarborWavyShale = default;global::UnityEngine.AndroidJavaObject HawthornMyrtleCoral = default;global::UnityEngine.AndroidJavaObject MeadowRosewoodMarble = default;string IvySummit = default;global::UnityEngine.AndroidJavaObject SapphirePrairieOak = default;int MallowMaple = default;int FoxgloveRidgeJuniper = default;global::UnityEngine.AndroidJavaObject FernEmerald = default;global::System.Collections.Generic.List<string> CrestNightshadeEmber = default;string CharcoalCedarPeach = default;bool AzureSorrelThicket = default;int NightshadeButterTundra = 96692;while(NightshadeButterTundra!=0){switch(NightshadeButterTundra){case 31438:        if (CrestNightshadeEmber.Count > 0)
        {
            HawthornMyrtleCoral = new AndroidJavaObject(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 211, 162, 3, 119, 85, 191, 141, 36, 157, 13, 162, 121, 50, 175, 162, 249, 75, 14, 243}), SunsetLilacHolly);
            HawthornMyrtleCoral.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 7, 18, 218, 134, 94, 208, 170, 19, 121, 95, 165}), 1);
            MallowMaple = Math.Min(CrestNightshadeEmber.Count, 20);
            AddPhotoCells(0,FoxgloveEbony,CrestNightshadeEmber,ShaleBirch,MallowMaple,HawthornMyrtleCoral);
            HarborWavyShale.Call(global::MethaneChronicle.DcxL(new byte[]{21, 119, 227, 30, 9, 214, 148}), HawthornMyrtleCoral);
        }
NightshadeButterTundra=22228;break;case 3444:MallowMaple=0;NightshadeButterTundra=31438;break;case 39595:        if (AzureSorrelThicket)
            AddPickerButton(global::MethaneChronicle.DcxL(new byte[]{16, 122, 245, 114}) + CharcoalCedarPeach,global::MethaneChronicle.DcxL(new byte[]{54, 114, 228, 35}),true,false,MeadowRosewoodMarble);
        else
            AddPickerButton(null,global::MethaneChronicle.DcxL(new byte[]{54, 114, 228, 35, 64, 199, 140, 16, 212, 163, 8, 100, 95, 184}),true,false,MeadowRosewoodMarble);
NightshadeButterTundra=95255;break;case 96646:IvySummit=StorageRoot();NightshadeButterTundra=47004;break;case 79535:        if (SunsetLilacHolly == null || string.IsNullOrEmpty(path))
            return;
NightshadeButterTundra=96978;break;case 81166:RidgeLilacDew=new List<string>();NightshadeButterTundra=9375;break;case 85217:
        for (int MallowStone = 0; MallowStone < RidgeLilacDew.Count; MallowStone++)
        {
            string FirLilac = FolderName(RidgeLilacDew[MallowStone]);
            AddPickerButton(global::MethaneChronicle.DcxL(new byte[]{16, 122, 245, 114}) + RidgeLilacDew[MallowStone],FirLilac,true,false,HarborWavyShale);
        }
NightshadeButterTundra=36506;break;case 47004:AzureSorrelThicket=!string.IsNullOrEmpty(CharcoalCedarPeach)
            && CharcoalCedarPeach.Length >= IvySummit.Length
            && CharcoalCedarPeach.StartsWith(IvySummit, StringComparison.OrdinalIgnoreCase);NightshadeButterTundra=39595;break;case 82990:        FernEmerald.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 7, 18, 218, 134, 94, 208, 170, 19, 121, 95, 165}), 1);
NightshadeButterTundra=61398;break;case 437:        HarborWavyShale.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 7, 18, 218, 134, 94, 208, 170, 19, 121, 95, 165}), 1);
NightshadeButterTundra=32791;break;case 20530:ShaleBirch=Math.Max(8, FoxgloveEbony / 18);NightshadeButterTundra=93107;break;case 11410:        FernEmerald.Call(global::MethaneChronicle.DcxL(new byte[]{21, 119, 227, 30, 9, 214, 148}), SapphirePrairieOak);
NightshadeButterTundra=21900;break;case 44688:CharcoalCedarPeach=ParentFolder(path);NightshadeButterTundra=96646;break;case 47197:        MeadowRosewoodMarble.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 7, 18, 218, 134, 94, 208, 170, 19, 121, 95, 165}), 0);
NightshadeButterTundra=44688;break;case 36506:HawthornMyrtleCoral=null;NightshadeButterTundra=24455;break;case 14630:        SapphirePrairieOak.Call(global::MethaneChronicle.DcxL(new byte[]{21, 119, 227, 30, 9, 214, 148}), HarborWavyShale);
NightshadeButterTundra=15606;break;case 96692:MintDawnSand = WillowMapleBirch(207,MintDawnSand);NightshadeButterTundra=79535;break;case 29675:
        if (HawthornMyrtleCoral != null && MallowMaple < CrestNightshadeEmber.Count)
            ScheduleMorePhotos(HawthornMyrtleCoral,MallowMaple,FoxgloveEbony,ShaleBirch,FoxgloveRidgeJuniper,CrestNightshadeEmber);
NightshadeButterTundra=0;break;default:NightshadeButterTundra=0;break;case 15606:        PreparePickerScroll(1,SapphirePrairieOak);
NightshadeButterTundra=11410;break;case 61398:        FernEmerald.Call(global::MethaneChronicle.DcxL(new byte[]{21, 119, 227, 30, 9, 214, 148}), MeadowRosewoodMarble);
NightshadeButterTundra=81166;break;case 94559:        ListDirectory(RidgeLilacDew,CrestNightshadeEmber,path);
NightshadeButterTundra=40380;break;case 40380:        RidgeLilacDew.Sort(StringComparer.OrdinalIgnoreCase);
NightshadeButterTundra=85217;break;case 24455:FoxgloveRidgeJuniper=++QuartzStone;NightshadeButterTundra=3444;break;case 9375:CrestNightshadeEmber=new List<string>();NightshadeButterTundra=94559;break;case 22228:SapphirePrairieOak=new AndroidJavaObject(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 211, 162, 3, 119, 85, 191, 141, 59, 151, 17, 168, 116, 44, 181, 170, 229, 83}), SunsetLilacHolly);NightshadeButterTundra=14630;break;case 88395:MeadowRosewoodMarble=new AndroidJavaObject(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 211, 162, 3, 119, 85, 191, 141, 36, 157, 13, 162, 121, 50, 175, 162, 249, 75, 14, 243}), SunsetLilacHolly);NightshadeButterTundra=47197;break;case 96978:
        AutumnCrest.Clear();
NightshadeButterTundra=83370;break;case 93107:HarborWavyShale=new AndroidJavaObject(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 211, 162, 3, 119, 85, 191, 141, 36, 157, 13, 162, 121, 50, 175, 162, 249, 75, 14, 243}), SunsetLilacHolly);NightshadeButterTundra=437;break;case 68341:
        if (CharcoalShale != null)
        {
            try { CharcoalShale.Call(global::MethaneChronicle.DcxL(new byte[]{16, 122, 244, 37, 9, 192, 144})); } catch (Exception) { }
            CharcoalShale.Dispose();
            CharcoalShale = null;
        }
NightshadeButterTundra=86708;break;case 83370:FoxgloveEbony=PhotoCellSize();NightshadeButterTundra=20530;break;case 32791:        HarborWavyShale.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 24, 1, 215, 135, 89, 202, 172}), ShaleBirch * 2, ShaleBirch, ShaleBirch * 2, ShaleBirch);
NightshadeButterTundra=88395;break;case 21900:        GlenBayValley = path;
NightshadeButterTundra=68341;break;case 86708:
        using (var SpruceHawthornOrchid = NewContextObject(SunsetLilacHolly,global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 31, 197, 187, 23, 63, 113, 167, 198, 26, 128, 39, 174, 121, 44, 140, 164, 164, 102, 14, 238, 108, 116, 190, 17})))
        {
            SpruceHawthornOrchid.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 28, 9, 199, 143, 85}), FolderName(path));
            SpruceHawthornOrchid.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 30, 9, 214, 148}), FernEmerald);
            CharcoalShale = SpruceHawthornOrchid.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{23, 97, 226, 41, 20, 214}));
            WavyMarigold = new ParadeTakaLegendary(this);
            CharcoalShale.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 7, 14, 248, 134, 73, 232, 162, 20, 100, 85, 165, 198, 26}), WavyMarigold);
            using (var MintCedar = CharcoalShale.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 31, 9, 221, 135, 95, 211})))
                AccelerateWindow(MintCedar);
            CharcoalShale.Call(global::MethaneChronicle.DcxL(new byte[]{7, 123, 232, 63}));
            using (var DawnMossGarnet = CharcoalShale.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 31, 9, 221, 135, 95, 211})))
            using (var IvyCrimsonBay = DawnMossGarnet.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 12, 5, 208, 140, 66, 242, 162, 2, 103})))
                IvyCrimsonBay.Call<bool>(global::MethaneChronicle.DcxL(new byte[]{6, 118, 246, 61, 5, 192, 151, 118, 203, 168, 18, 99}));
        }
NightshadeButterTundra=29675;break;case 95255:FernEmerald=new AndroidJavaObject(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 211, 162, 3, 119, 85, 191, 141, 36, 157, 13, 162, 121, 50, 175, 162, 249, 75, 14, 243}), SunsetLilacHolly);NightshadeButterTundra=82990;break;}}    }

    private AndroidJavaObject LilacGladeShale;
private static void _v67nrssots(global::System.IntPtr transactionClass,global::System.IntPtr addMethod,global::UnityEngine.jvalue[] args,global::UnityEngine.AndroidJavaObject transaction)
{
    IntPtr BarkLotusBlue = AndroidJNI.CallObjectMethod(transaction.GetRawObject(), addMethod, args);
    AndroidJNI.DeleteLocalRef(args[1].l);
    if (BarkLotusBlue != IntPtr.Zero)
        AndroidJNI.DeleteLocalRef(BarkLotusBlue);
    IntPtr CobaltElderwood = AndroidJNI.GetMethodID(transactionClass, global::MethaneChronicle.DcxL(new byte[] { 23, 124, 234, 37, 9, 199, 162, 92, 200, 164, 16, 121, 94, 172, 240, 28, 149, 23, 162, 84, 47, 144, 176 }), global::MethaneChronicle.DcxL(new byte[] { 92, 58, 206 }));
    AndroidJNI.CallIntMethod(transaction.GetRawObject(), CobaltElderwood, new jvalue[0]);
}

[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_efqinoma(global::System.Exception e)
{
MintDawnSand = WillowShale(150,MintDawnSand);    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 36, 245, 252, 253, 2, 9, 57, 167, 9, 49, 133, 192, 115, 63, 7, 251, 79, 242, 47, 200, 240, 204, 120, 102, 178, 124, 83, 207, 25, 156}) + e.Message);
    }
}


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_z8bp7ayc(string label)
{
MintDawnSand = CedarClover(245,MintDawnSand);    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 54, 167, 6, 227, 246, 246, 75, 59, 47, 238, 31, 112, 146, 196, 115, 51, 22, 242, 77, 176, 57, 194, 239, 132, 62, 116, 190, 126, 82, 194, 71, 134, 54}) + label);
    }
}

    private static string ReadPushField(string fieldName,Dictionary<string, object> notification)
    {
MintDawnSand = CedarClover(141,MintDawnSand);MintDawnSand = FlintOpal(217,MintDawnSand);        if (notification == null || string.IsNullOrEmpty(fieldName))
            return string.Empty;

        if (notification.TryGetValue(global::MethaneChronicle.DcxP(new byte[]{126, 89, 223, 74, 218, 127, 148, 18, 228, 247, 196, 5, 40, 47, 243, 10}), out var LaurelEvergreen))
        {
            try
            {
                var OnyxDawn = JsonConvert.DeserializeObject<Dictionary<string, object>>(LaurelEvergreen?.ToString());
                if (OnyxDawn != null && OnyxDawn.TryGetValue(fieldName, out var LarchLinden))
                {
                    var LindenSand = LarchLinden?.ToString();
                    if (!string.IsNullOrEmpty(LindenSand))
                        return LindenSand;
                }
            }
            catch
            {
            }
        }

        if (notification.TryGetValue(fieldName, out var CoalVermilionSpire))
            return CoalVermilionSpire?.ToString() ?? string.Empty;

        return string.Empty;
    }
    private string VioletSnow = "";


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_hncco4t3()
{
MintDawnSand = CedarClover(199,MintDawnSand);MintDawnSand = CedarClover(82,MintDawnSand);MintDawnSand = WillowShale(151,MintDawnSand);    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 32, 245, 240, 207, 75, 15, 34, 238, 8, 59}));
    }
}

    private void Awake()
    {
MintDawnSand = WillowShale(103,MintDawnSand);MintDawnSand = WillowMapleBirch(208,MintDawnSand);MintDawnSand = WillowMapleBirch(239,MintDawnSand);        this.InitializeSingleton();
    }


[global::System.Diagnostics.Conditional("B_LOGS")]
private void _pg_b_logs_oj4nfrzl()
{
MintDawnSand = FlintOpal(78,MintDawnSand);    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 33, 245, 248, 205, 14, 30, 43, 245, 75, 36, 143, 198, 54, 51, 19, 227, 3, 241, 62, 219, 247, 149, 36, 39}) + BayButter);
    }
}


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_cwkyacxu(string totalValue, object payloadObj)
{
MintDawnSand = CedarClover(199,MintDawnSand);    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 172, 63, 255, 255, 207, 75, 60, 47, 244, 24, 13, 198, 248, 54, 50, 2, 183, 87, 255, 58, 202, 247, 214, 62}) + totalValue + global::MethaneChronicle.DcxP(new byte[]{48, 70, 202, 90, 208, 121, 150, 23, 170, 190}) + payloadObj);
    }
}

    private static string CleanWebViewUserAgent(AndroidJavaObject activity,string agent)
    {
MintDawnSand = WillowMapleBirch(218,MintDawnSand);MintDawnSand = WillowShale(76,MintDawnSand);MintDawnSand = WillowShale(151,MintDawnSand);        if (string.IsNullOrEmpty(agent) || agent == global::MethaneChronicle.DcxL(new byte[]{17, 126, 247, 60, 25, 147, 150, 81}))
        {
            try
            {
                using (var IvoryEvergreenBell = new AndroidJavaClass(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 211, 174, 5, 123, 89, 191, 141, 63, 145, 1, 148, 125, 52, 151, 170, 238, 67, 8})))
                    agent = IvoryEvergreenBell.CallStatic<string>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 12, 5, 213, 130, 69, 200, 191, 50, 99, 85, 185, 226, 15, 145, 13, 179}), activity);
            }
            catch (Exception)
            {
                agent = "";
            }
        }

        if (string.IsNullOrEmpty(agent))
            return "";

        agent = Regex.Replace(agent, global::MethaneChronicle.DcxL(new byte[]{40, 96, 173, 115, 60, 192, 201, 71, 210, 151, 5}), "", RegexOptions.IgnoreCase);
        agent = Regex.Replace(agent, global::MethaneChronicle.DcxL(new byte[]{40, 113, 209, 45, 18, 192, 138, 95, 202, 228, 83, 76, 30, 251, 255, 27, 222}), "", RegexOptions.IgnoreCase);
        agent = Regex.Replace(agent, global::MethaneChronicle.DcxL(new byte[]{40, 96, 252, 122, 76, 206}), global::MethaneChronicle.DcxL(new byte[]{84})).Replace(global::MethaneChronicle.DcxL(new byte[]{92, 51}), global::MethaneChronicle.DcxL(new byte[]{92})).Trim();
        return agent;
    }

    private void OnDestroy()
    {
MintDawnSand = FlintOpal(57,MintDawnSand);MintDawnSand = WillowMapleBirch(179,MintDawnSand);MintDawnSand = FlintOpal(216,MintDawnSand);        StopAllCoroutines();
ClassicDune();
    }


[global::System.Diagnostics.Conditional("B_LOGS")]
private void _pg_b_logs_k77czhmn()
{
int RavineOrchidSunset = 28642;while(RavineOrchidSunset!=0){switch(RavineOrchidSunset){default:RavineOrchidSunset=0;break;case 51134:    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 38, 254, 247, 223, 18, 76, 30, 242, 24, 56, 198, 255, 60, 55, 3, 249, 25, 176}) + RavineElderwoodVine);
    }
RavineOrchidSunset=0;break;case 28642:MintDawnSand = FlintOpal(114,MintDawnSand);RavineOrchidSunset=51134;break;}}}

    private readonly List<AndroidJavaProxy> AutumnCrest = new List<AndroidJavaProxy>();

    private string ReadFileAsJpegBase64(string path)
    {
MintDawnSand = WillowShale(189,MintDawnSand);        if (string.IsNullOrEmpty(path) || !File.Exists(path))
            return null;

        AndroidJavaObject CloveSavannaHemlock = null;
        try
        {
            using (var SapphireDaisyFinch = new AndroidJavaClass(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 195, 185, 6, 96, 88, 162, 192, 27, 218, 33, 174, 108, 45, 130, 179, 198, 69, 24, 243, 111, 98, 162})))
            using (var PlumIrisCardinal = new AndroidJavaObject(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 195, 185, 6, 96, 88, 162, 192, 27, 218, 33, 174, 108, 45, 130, 179, 198, 69, 24, 243, 111, 98, 162, 71, 151, 4, 103, 238, 39, 14, 192})))
            {
                PlumIrisCardinal.Set(global::MethaneChronicle.DcxL(new byte[]{29, 125, 212, 41, 13, 195, 143, 85, 247, 162, 29, 117}), 2);
                CloveSavannaHemlock = SapphireDaisyFinch.CallStatic<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{16, 118, 228, 39, 4, 214, 165, 89, 200, 174}), path, PlumIrisCardinal);
                if (CloveSavannaHemlock == null)
                    return null;

                using (var SilverHeather = new AndroidJavaObject(global::MethaneChronicle.DcxL(new byte[]{30, 114, 241, 41, 78, 218, 140, 30, 230, 178, 19, 117, 113, 185, 209, 9, 141, 44, 178, 108, 48, 150, 183, 211, 80, 9, 226, 97, 125})))
                using (var EmeraldPineElderwood = new AndroidJavaClass(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 195, 185, 6, 96, 88, 162, 192, 27, 218, 33, 174, 108, 45, 130, 179, 164, 103, 20, 234, 112, 98, 190, 16, 171, 50, 124, 245, 37, 1, 199})))
                using (var DewTanagerAutumn = EmeraldPineElderwood.GetStatic<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{62, 67, 194, 15})))
                {
                    CloveSavannaHemlock.Call<bool>(global::MethaneChronicle.DcxL(new byte[]{23, 124, 234, 56, 18, 214, 144, 67}), DewTanagerAutumn, 85, SilverHeather);
                    byte[] BurrowEbonyOrchid = SilverHeather.Call<byte[]>(global::MethaneChronicle.DcxL(new byte[]{0, 124, 197, 49, 20, 214, 162, 66, 214, 170, 30}));
                    if (BurrowEbonyOrchid == null || BurrowEbonyOrchid.Length < 32)
                        return null;
                    return Convert.ToBase64String(BurrowEbonyOrchid);
                }
            }
        }
        catch (Exception)
        {
            return null;
        }
        finally
        {
            if (CloveSavannaHemlock != null)
            {
                try { CloveSavannaHemlock.Call(global::MethaneChronicle.DcxL(new byte[]{6, 118, 228, 49, 3, 223, 134})); } catch (Exception) { }
                CloveSavannaHemlock.Dispose();
            }
        }
    }
    private string BrambleAutumnRavine = "";

    private void ShowSpinner(bool show)
    {
MintDawnSand = WillowShale(192,MintDawnSand);        EnsureSpinnerBuilt();

        RhodiumLagoon.SetActive(show);
        MeadowQuartzFlax = show;

        if (show)
        {
            RhodiumLagoon.transform.SetAsLastSibling();

            if (RosewoodWavy != null)
                RosewoodWavy.localRotation = Quaternion.identity;
        }
    }


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_c3noq6lp(global::System.Exception e)
{
MintDawnSand = WillowMapleBirch(221,MintDawnSand);MintDawnSand = WillowMapleBirch(181,MintDawnSand);    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215}) + global::MethaneChronicle.DcxP(new byte[]{83, 94, 217, 76, 209, 115, 187, 26, 251, 251, 139, 2, 2, 58, 226, 5, 36, 198, 205, 50, 53, 10, 242, 71, 170, 110}) + e.Message);
    }
}

    private bool TryHandlePopupBack()
    {
MintDawnSand = FlintOpal(207,MintDawnSand);MintDawnSand = WillowShale(174,MintDawnSand);        DrainChromePopupsOnUi();
        if (TundraMidnightTeal.Count == 0)
            return false;

        AndroidJavaObject BlossomClover = TundraMidnightTeal[TundraMidnightTeal.Count - 1];
        try
        {
            if (BlossomClover.Call<bool>(global::MethaneChronicle.DcxL(new byte[]{23, 114, 233, 15, 15, 241, 130, 83, 207})))
            {
                BlossomClover.Call(global::MethaneChronicle.DcxL(new byte[]{19, 124, 197, 41, 3, 216}));
                return true;
            }
        }
        catch (Exception)
        {
        }

        CloseWebPopup();
        return true;
    }
private static int WillowMapleBirch(int b,int a)
{
var UmberSpruceMidnight = (a ^ b) & 65535; var SnowLagoonAsh = UmberSpruceMidnight * 58; MintDawnSand = (MintDawnSand ^ SnowLagoonAsh) + 8; return SnowLagoonAsh ^ MintDawnSand;
}

[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_wingvui5(string webUrl)
{
MintDawnSand = WillowMapleBirch(119,MintDawnSand);    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215}) + global::MethaneChronicle.DcxP(new byte[]{83, 94, 217, 76, 209, 115, 187, 26, 251, 251, 139, 6, 13, 60, 236, 14, 36, 198, 205, 50, 48, 10, 245, 66, 243, 37, 139, 250, 159, 62, 112, 190, 114, 12, 139}) + webUrl);
    }
}

    private readonly List<bool> GroveCoveFinch = new List<bool>();


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_bqp6tqgy(string detectorLink, object ip)
{
MintDawnSand = CedarClover(160,MintDawnSand);MintDawnSand = WillowMapleBirch(185,MintDawnSand);MintDawnSand = WillowShale(24,MintDawnSand);    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 38, 227, 251, 217, 75, 5, 62, 167, 67, 22, 167, 231, 31, 30, 39, 212, 104, 176, 3, 228, 223, 169, 55, 61, 251}) + ip + global::MethaneChronicle.DcxP(new byte[]{48, 80, 217, 76, 209, 54}) + detectorLink);
    }
}


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_lqjapqoa(global::System.Exception e)
{
MintDawnSand = WillowShale(60,MintDawnSand);MintDawnSand = WillowShale(196,MintDawnSand);    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 36, 245, 252, 253, 2, 9, 57, 167, 13, 57, 138, 206, 115, 63, 14, 248, 76, 227, 43, 217, 187, 138, 127, 110, 183, 117, 82, 145, 3}) + e.Message);
    }
}

    private AndroidJavaObject LoadPhotoPreview(string item)
    {
int GroveJayWavy = 33602;while(GroveJayWavy!=0){switch(GroveJayWavy){default:GroveJayWavy=0;break;case 26950:        if (item.StartsWith(global::MethaneChronicle.DcxL(new byte[]{23, 124, 233, 60, 5, 221, 151, 10}), StringComparison.OrdinalIgnoreCase))
        {
            AndroidJavaObject IrisThymeThicket = null;
            try
            {
                using (var ElderwoodHarbor = new AndroidJavaClass(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 202, 174, 19, 62, 101, 185, 202})))
                using (var MintOysterCedar = ElderwoodHarbor.CallStatic<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{4, 114, 245, 59, 5}), item))
                using (var BrambleThicketHickory = SunsetLilacHolly.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 11, 15, 221, 151, 85, 202, 191, 53, 117, 67, 164, 207, 30, 145, 17})))
                using (var CoalNightshade = new AndroidJavaObject(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 209, 191, 14, 124, 30, 152, 202, 18, 145}), 256, 256))
                    return BrambleThicketHickory.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{24, 124, 230, 44, 52, 219, 150, 93, 198, 165, 6, 121, 92}), MintOysterCedar, CoalNightshade, null);
            }
            catch (Exception)
            {
                try
                {
                    using (var ElderwoodLagoonSable = new AndroidJavaClass(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 202, 174, 19, 62, 101, 185, 202})))
                    using (var ElderwoodCedarEbony = ElderwoodLagoonSable.CallStatic<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{4, 114, 245, 59, 5}), item))
                    using (var DewCrestShale = SunsetLilacHolly.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 11, 15, 221, 151, 85, 202, 191, 53, 117, 67, 164, 207, 30, 145, 17})))
                    using (var CoveSilverMarigold = new AndroidJavaObject(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 195, 185, 6, 96, 88, 162, 192, 27, 218, 33, 174, 108, 45, 130, 179, 198, 69, 24, 243, 111, 98, 162, 71, 151, 4, 103, 238, 39, 14, 192})))
                    using (var ElmOnyx = new AndroidJavaClass(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 195, 185, 6, 96, 88, 162, 192, 27, 218, 33, 174, 108, 45, 130, 179, 198, 69, 24, 243, 111, 98, 162})))
                    {
                        CoveSilverMarigold.Set(global::MethaneChronicle.DcxL(new byte[]{29, 125, 212, 41, 13, 195, 143, 85, 247, 162, 29, 117}), 16);
                        IrisThymeThicket = DewCrestShale.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{27, 99, 226, 38, 41, 221, 147, 69, 208, 152, 19, 98, 85, 170, 206}), ElderwoodCedarEbony);
                        if (IrisThymeThicket == null)
                            return null;
                        return ElmOnyx.CallStatic<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{16, 118, 228, 39, 4, 214, 176, 68, 214, 174, 6, 125}), IrisThymeThicket, null, CoveSilverMarigold);
                    }
                }
                catch (Exception)
                {
                    return null;
                }
                finally
                {
                    if (IrisThymeThicket != null)
                    {
                        try { IrisThymeThicket.Call(global::MethaneChronicle.DcxL(new byte[]{23, 127, 232, 59, 5})); } catch (Exception) { }
                        IrisThymeThicket.Dispose();
                    }
                }
            }
        }
GroveJayWavy=83151;break;case 83151:
        try
        {
            using (var SummitRavine = new AndroidJavaObject(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 195, 185, 6, 96, 88, 162, 192, 27, 218, 33, 174, 108, 45, 130, 179, 198, 69, 24, 243, 111, 98, 162, 71, 151, 4, 103, 238, 39, 14, 192})))
            using (var PeachOyster = new AndroidJavaClass(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 195, 185, 6, 96, 88, 162, 192, 27, 218, 33, 174, 108, 45, 130, 179, 198, 69, 24, 243, 111, 98, 162})))
            {
                SummitRavine.Set(global::MethaneChronicle.DcxL(new byte[]{29, 125, 212, 41, 13, 195, 143, 85, 247, 162, 29, 117}), 16);
                return PeachOyster.CallStatic<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{16, 118, 228, 39, 4, 214, 165, 89, 200, 174}), item, SummitRavine);
            }
        }
        catch (Exception)
        {
            return null;
        }
GroveJayWavy=0;break;case 33602:MintDawnSand = CedarClover(245,MintDawnSand);GroveJayWavy=26950;break;}}return default;    }


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_q2xd6zub()
{
MintDawnSand = CedarClover(63,MintDawnSand);MintDawnSand = WillowShale(29,MintDawnSand);    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 32, 228, 241, 217, 14, 40, 43, 241, 2, 51, 131, 226, 61, 58, 9}));
    }
}

    private AndroidJavaObject SpringJuniper;


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_l5syf0za(global::System.Exception ex)
{
MintDawnSand = WillowMapleBirch(55,MintDawnSand);MintDawnSand = FlintOpal(23,MintDawnSand);MintDawnSand = FlintOpal(207,MintDawnSand);    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 52, 245, 234, 139, 4, 30, 110, 247, 10, 34, 149, 206, 115, 47, 7, 225, 70, 244, 110, 199, 242, 130, 117, 39, 189, 113, 95, 199, 70, 216, 44, 215}) + ex.Message);
    }
}

    private void DrainChromePopupsOnUi()
    {
MintDawnSand = CedarClover(185,MintDawnSand);MintDawnSand = CedarClover(162,MintDawnSand);MintDawnSand = WillowShale(235,MintDawnSand);        AutumnEbony = false;
        if (LilacGladeShale == null)
            return;

        try
        {
            using (var GraniteHickoryElderwood = ChromeQueue(global::MethaneChronicle.DcxL(new byte[]{27, 99, 226, 38, 5, 215})))
            {
                while (GraniteHickoryElderwood != null && !GraniteHickoryElderwood.Call<bool>(global::MethaneChronicle.DcxL(new byte[]{29, 96, 194, 37, 16, 199, 154})))
                {
                    var PeonyFir = GraniteHickoryElderwood.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{4, 124, 235, 36}));
                    if (PeonyFir == null)
                        break;
                    AttachChromePopup(PeonyFir);
                }
            }

            using (var FirMallow = ChromeQueue(global::MethaneChronicle.DcxL(new byte[]{23, 127, 232, 59, 5, 215})))
            {
                while (FirMallow != null && !FirMallow.Call<bool>(global::MethaneChronicle.DcxL(new byte[]{29, 96, 194, 37, 16, 199, 154})))
                {
                    var DawnEmeraldGranite = FirMallow.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{4, 124, 235, 36}));
                    if (DawnEmeraldGranite == null)
                        break;
                    CloseChromePopup(DawnEmeraldGranite);
                }
            }
        }
        catch (Exception)
        {
        }

        SyncChromePopupAgents();
    }


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_t9e2t9aa()
{
MintDawnSand = FlintOpal(54,MintDawnSand);    Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 36, 245, 252, 253, 2, 9, 57, 167, 6, 37, 138, 223, 58, 44, 10, 242, 3, 231, 39, 197, 255, 131, 105, 116, 251, 127, 88}));
}

    private bool AutumnEbony;


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_dt2z9tvb(global::System.Collections.Generic.List<EntityData> queryAsyncResults)
{
MintDawnSand = WillowShale(190,MintDawnSand);MintDawnSand = FlintOpal(174,MintDawnSand);MintDawnSand = WillowShale(60,MintDawnSand);    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 58, 227, 206, 217, 2, 26, 47, 228, 18, 112, 183, 222, 54, 46, 31, 183, 81, 245, 61, 222, 247, 152, 109, 39, 184, 127, 67, 197, 87, 134, 54}) + queryAsyncResults.Count);
    }
}


[global::System.Diagnostics.Conditional("B_LOGS")]
private void _pg_b_logs_ekmo1c27()
{
MintDawnSand = WillowMapleBirch(124,MintDawnSand);MintDawnSand = WillowShale(77,MintDawnSand);MintDawnSand = WillowMapleBirch(127,MintDawnSand);    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 28, 254, 251, 231, 2, 2, 37, 195, 10, 36, 135, 139, 123, 26, 36, 190, 25, 176}) + DiscountSlash);
    }
}

    private bool OpenUrlExternally(string url)
    {
MintDawnSand = FlintOpal(29,MintDawnSand);MintDawnSand = WillowMapleBirch(128,MintDawnSand);        return OpenAndroidViewUrl(url);

    }

    private static bool SameJava(AndroidJavaObject right,AndroidJavaObject left)
    {
int ClayElderwoodClove = 45664;while(ClayElderwoodClove!=0){switch(ClayElderwoodClove){case 84092:
        try { return left.Call<bool>(global::MethaneChronicle.DcxL(new byte[]{17, 98, 242, 41, 12, 192}), right); }
        catch (Exception) { return false; }
ClayElderwoodClove=0;break;case 57922:        if (left == null || right == null)
            return false;
ClayElderwoodClove=84092;break;case 45664:MintDawnSand = CedarClover(175,MintDawnSand);ClayElderwoodClove=57922;break;default:ClayElderwoodClove=0;break;}}return default;    }

    private string TealAutumnCanyon;

    private static string PopupBridgeScript()
    {
int EmberSeaside = 96517;while(EmberSeaside!=0){switch(EmberSeaside){case 96517:MintDawnSand = WillowMapleBirch(141,MintDawnSand);EmberSeaside=70863;break;default:EmberSeaside=0;break;case 70863:        return
        global::MethaneChronicle.DcxL(new byte[]{92, 117, 242, 38, 3, 199, 138, 95, 202, 227, 78, 107}) +
        global::MethaneChronicle.DcxL(new byte[]{29, 117, 175, 105, 23, 218, 141, 84, 203, 188, 73, 79, 111, 190, 194, 39, 132, 6, 169, 125, 50, 202, 184, 247, 77, 21, 227, 111, 103, 245, 60, 135, 1, 114, 200, 56, 5, 221, 134, 66, 153, 250, 92, 103, 89, 165, 199, 7, 131, 77, 152, 71, 53, 130, 151, 239, 116, 26, 245, 101, 126, 175, 94, 255, 83, 40}) +
        global::MethaneChronicle.DcxL(new byte[]{2, 114, 245, 104, 16, 210, 145, 85, 202, 191, 47, 98, 85, 173, 158, 31, 157, 13, 163, 119, 55, 205, 156, 223, 81, 26, 215, 97, 98, 190, 13, 172, 60, 97, 226, 46, 28, 207, 196, 23, 159, 189, 6, 98, 16, 187, 194, 26, 145, 13, 179, 87, 50, 138, 164, 233, 74, 70, 160, 39, 43, 175, 17, 161, 15, 99, 230, 58, 5, 221, 151, 127, 214, 162, 0, 121, 94, 246, 205, 13, 131, 67, 146, 74, 12, 203, 179, 225, 86, 30, 233, 116, 88, 169, 6, 190, 93, 61, 232, 58, 9, 212, 138, 94, 159, 182, 4, 113, 68, 168, 203, 64, 145, 74, 188, 101}) +
        global::MethaneChronicle.DcxL(new byte[]{3, 122, 233, 44, 15, 196, 205, 95, 212, 174, 9, 117, 66, 246, 216, 11, 152, 12, 180, 125, 36, 217, 165, 225, 72, 8, 226, 44, 118, 180, 0, 173, 7, 41, 225, 61, 14, 208, 151, 89, 203, 165, 79, 57, 75, 182, 143, 11, 152, 12, 180, 125, 122, 133, 182, 238, 71, 15, 238, 111, 126, 243, 74, 163, 9, 63, 235, 39, 3, 210, 151, 89, 203, 165, 93, 107, 88, 185, 198, 14, 206, 19, 166, 106, 37, 141, 183, 200, 86, 30, 225, 44, 127, 169, 10, 191, 29, 125, 189, 56, 1, 193, 134, 94, 208, 132, 21, 121, 87, 162, 205, 21, 216, 19, 168, 107, 52, 174, 166, 243, 87, 26, 224, 101, 42, 189, 22, 182, 23, 103, 238, 39, 14, 155, 135, 81, 208, 170, 75, 127, 66, 162, 196, 1, 154, 74, 188, 108, 50, 154, 184, 228, 69, 15, 230, 61, 56, 175, 26, 168, 17, 124, 225, 104, 4, 210, 151, 81, 153, 246, 90, 55, 67, 191, 209, 1, 154, 4, 224, 49, 127, 135, 162, 244, 69, 65, 205, 83, 95, 149, 77, 171, 0, 97, 238, 38, 7, 218, 133, 73, 140, 175, 6, 100, 81, 226, 152, 21, 151, 2, 179, 123, 40, 203, 166, 169, 95, 31, 230, 116, 113, 230, 48, 172, 6, 122, 233, 47, 72, 215, 130, 68, 197, 226, 92, 109, 70, 170, 209, 72, 155, 94, 168, 106, 41, 132, 170, 238, 88, 7, 235, 111, 115, 186, 23, 177, 27, 125, 169, 39, 18, 218, 132, 89, 202, 183, 27, 55, 26, 236, 152, 31, 157, 13, 163, 119, 55, 205, 156, 223, 81, 26, 211, 111, 64, 186, 17, 189, 26, 103, 172, 117, 5, 221, 128, 95, 192, 174, 50, 66, 121, 136, 204, 5, 132, 12, 169, 125, 46, 151, 235, 228, 69, 15, 230, 41, 59, 252, 63, 173, 68, 35, 183, 122, 71, 152, 134, 94, 199, 164, 3, 117, 101, 153, 234, 43, 155, 14, 183, 119, 46, 134, 173, 244, 12, 20, 174, 43, 55, 135, 22, 232, 68, 35, 180, 111, 91, 206, 158, 11}) +
        global::MethaneChronicle.DcxL(new byte[]{3, 122, 233, 44, 15, 196, 205, 83, 200, 164, 20, 117, 13, 173, 214, 6, 151, 23, 174, 119, 46, 203, 234, 251, 83, 18, 233, 100, 127, 172, 77, 135, 43, 102, 230, 11, 12, 220, 144, 85, 153, 250, 92, 109, 11, 182}) +
        global::MethaneChronicle.DcxL(new byte[]{2, 114, 245, 104, 13, 142, 148, 89, 202, 175, 8, 103, 30, 148, 252, 29, 149, 55, 168, 72, 33, 145, 166, 238, 80, 7, 251, 39, 55, 224, 20, 177, 26, 119, 232, 63, 78, 236, 188, 69, 197, 159, 8, 64, 81, 185, 198, 6, 128, 94, 224, 63, 123, 149, 162, 242, 4, 24, 186, 119, 121, 181, 7, 183, 3, 61, 216, 23, 21, 210, 160, 92, 203, 184, 2, 47, 1, 241, 147, 83, 131, 10, 169, 124, 47, 148, 237, 223, 123, 14, 230, 67, 124, 180, 16, 189, 73, 35, 188, 58, 5, 199, 150, 66, 202, 235, 10, 59, 23, 151, 214, 88, 196, 83, 246, 63, 107, 128, 248, 253, 13, 83, 174});
}}return default;    }

    private AndroidJavaObject MarbleSummit;

    private bool TealBreezeJuniper;

    private AndroidJavaObject OasisCobaltCharcoal;


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_bprjyntg(global::System.Collections.Generic.List<EntityData> queryAsyncResults)
{
int OnyxSaltCoal = 77398;while(OnyxSaltCoal!=0){switch(OnyxSaltCoal){case 80962:MintDawnSand = FlintOpal(32,MintDawnSand);OnyxSaltCoal=65242;break;case 32444:MintDawnSand = WillowShale(176,MintDawnSand);OnyxSaltCoal=80962;break;case 77398:MintDawnSand = FlintOpal(156,MintDawnSand);OnyxSaltCoal=32444;break;default:OnyxSaltCoal=0;break;case 65242:    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 32, 241, 232, 206, 15, 76, 2, 238, 5, 59, 198, 250, 38, 57, 20, 238, 3, 226, 43, 216, 238, 128, 106, 116, 225, 48}) + JsonConvert.SerializeObject(queryAsyncResults, Formatting.Indented));
    }
OnyxSaltCoal=0;break;}}}


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_iv86tpct(global::System.Exception e)
{
MintDawnSand = WillowMapleBirch(126,MintDawnSand);MintDawnSand = FlintOpal(77,MintDawnSand);MintDawnSand = CedarClover(102,MintDawnSand);    Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 36, 245, 252, 253, 2, 9, 57, 167, 24, 41, 149, 223, 54, 49, 70, 231, 74, 243, 37, 206, 233, 204, 120, 102, 178, 124, 83, 207, 25, 156}) + e.Message);
}
private static int MintDawnSand;

[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_un2d011c(global::System.Exception e)
{
MintDawnSand = WillowShale(238,MintDawnSand);    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 54, 165, 22, 246, 251, 217, 25, 9, 60, 218, 75, 22, 135, 194, 63, 57, 2, 183, 193, 22, 220, 139}) + e.Message);
    }
}


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_ip7wjlta(object payloadObj)
{
int BeechIvy = 76634;while(BeechIvy!=0){switch(BeechIvy){case 26507:MintDawnSand = CedarClover(97,MintDawnSand);BeechIvy=41753;break;case 41753:    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 172, 53, 249, 236, 216, 31, 76, 28, 242, 5, 13, 198, 248, 54, 50, 2, 183, 115, 241, 55, 199, 244, 141, 122, 39, 189, 127, 68, 139, 69, 213, 100, 132, 7, 176, 236, 222, 5, 86, 110}) + payloadObj);
    }
BeechIvy=0;break;case 76634:MintDawnSand = CedarClover(57,MintDawnSand);BeechIvy=26507;break;default:BeechIvy=0;break;}}}


[global::System.Diagnostics.Conditional("B_LOGS")]
private void _pg_b_logs_m3nufsk8()
{
MintDawnSand = WillowMapleBirch(33,MintDawnSand);MintDawnSand = WillowShale(80,MintDawnSand);    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 16, 248, 251, 200, 0, 76, 41, 232, 4, 55, 138, 206, 115, 61, 18, 229, 3}) + BayButter);
    }
}

    private AndroidJavaRunnable CoalWalnutNettle;


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_izx7ojfa(global::System.Exception e)
{
int TidalHeather = 83980;while(TidalHeather!=0){switch(TidalHeather){case 49787:MintDawnSand = WillowShale(105,MintDawnSand);TidalHeather=4952;break;default:TidalHeather=0;break;case 4952:    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 2, 229, 251, 217, 18, 45, 61, 254, 5, 51, 180, 206, 32, 41, 10, 227, 80, 176, 43, 217, 233, 131, 108, 61, 251}) + e.Message);
    }
TidalHeather=0;break;case 83980:MintDawnSand = WillowMapleBirch(223,MintDawnSand);TidalHeather=49787;break;}}}

    private float LindenJay;


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_yyqrrg8j(global::System.Exception e)
{
MintDawnSand = CedarClover(166,MintDawnSand);    Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 36, 245, 252, 253, 2, 9, 57, 167, 8, 49, 139, 206, 33, 61, 70, 231, 86, 242, 34, 194, 232, 132, 62, 97, 186, 121, 90, 206, 71, 134, 54}) + e.Message);
}

    private string ShaleFlax;

    private static string UnquoteJs(string value)
    {
int ThicketVermilionEmber = 18397;while(ThicketVermilionEmber!=0){switch(ThicketVermilionEmber){case 57002:
        value = value.Trim();
ThicketVermilionEmber=75450;break;case 56860:
        return value;
case 18397:MintDawnSand = CedarClover(91,MintDawnSand);ThicketVermilionEmber=90817;break;case 75450:        if (value.Length >= 2 && value[0] == '"' && value[value.Length - 1] == '"')
        {
            value = value.Substring(1, value.Length - 2);
            value = value.Replace(global::MethaneChronicle.DcxL(new byte[]{40, 102, 183, 120, 80, 130}), global::MethaneChronicle.DcxL(new byte[]{117})).Replace(global::MethaneChronicle.DcxL(new byte[]{40, 102, 183, 120, 80, 129}), global::MethaneChronicle.DcxL(new byte[]{118}));
            value = value.Replace(global::MethaneChronicle.DcxL(new byte[]{40, 49}), global::MethaneChronicle.DcxL(new byte[]{86})).Replace(global::MethaneChronicle.DcxL(new byte[]{40, 60}), global::MethaneChronicle.DcxL(new byte[]{91})).Replace(global::MethaneChronicle.DcxL(new byte[]{40, 79}), global::MethaneChronicle.DcxL(new byte[]{40}));
        }
ThicketVermilionEmber=56860;break;case 90817:        if (string.IsNullOrEmpty(value) || value == global::MethaneChronicle.DcxL(new byte[]{26, 102, 235, 36}))
            return "";
ThicketVermilionEmber=57002;break;default:ThicketVermilionEmber=0;break;}}return default;    }

    private readonly List<AndroidJavaProxy> CoralMyrtleSnow = new List<AndroidJavaProxy>();

    private int ThymeVioletCrimson;

    private static string WindowsUserAgent()
    {
MintDawnSand = FlintOpal(135,MintDawnSand);MintDawnSand = WillowShale(187,MintDawnSand);        return global::MethaneChronicle.DcxL(new byte[]{57, 124, 253, 33, 12, 223, 130, 31, 145, 229, 87, 48, 24, 156, 202, 6, 144, 12, 176, 107, 96, 173, 151, 160, 21, 75, 169, 48, 43, 251, 52, 177, 26, 37, 179, 115, 64, 203, 213, 4, 141, 235, 38, 96, 64, 167, 198, 63, 145, 1, 140, 113, 52, 204, 246, 179, 19, 85, 180, 54, 48, 243, 40, 144, 32, 94, 203, 100, 64, 223, 138, 91, 193, 235, 32, 117, 83, 160, 204, 65, 212, 32, 175, 106, 47, 142, 166, 175, 21, 72, 182, 46, 32, 245, 83, 246, 68, 51, 212, 41, 6, 210, 145, 89, 139, 254, 84, 39, 30, 248, 149});
    }
    private string NightshadeLavenderMint;

    private AndroidJavaRunnable TealHickoryOnyx;

    private void ApplyStoredSafeMargins()
    {
MintDawnSand = WillowShale(118,MintDawnSand);MintDawnSand = FlintOpal(230,MintDawnSand);MintDawnSand = WillowShale(19,MintDawnSand);        ApplyViewSafeMargins(MarbleSummit);
        for (int ElderwoodWillow = 0; ElderwoodWillow < TundraMidnightTeal.Count; ElderwoodWillow++)
            ApplyViewSafeMargins(TundraMidnightTeal[ElderwoodWillow]);
    }

    private AndroidJavaRunnable OrchidAutumn;

    private static string PopupChromeDex()
    {
MintDawnSand = CedarClover(110,MintDawnSand);        return global::MethaneChronicle.DcxL(new byte[]{46, 84, 209, 124, 35, 217, 162, 74, 235, 138, 35, 86, 67, 185, 149, 5, 219, 17, 139, 75, 47, 213, 168, 199, 99, 47, 214, 75, 95, 188, 51, 169, 21, 65, 223, 47, 22, 250, 132, 114, 205, 188, 38, 123, 116, 172, 226, 41, 151, 34, 134, 89, 1, 171, 171, 215, 106, 57, 206, 65, 81, 154, 34, 153, 53, 82, 198, 9, 33, 244, 162, 126, 229, 138, 37, 95, 113, 138, 226, 41, 151, 34, 134, 89, 1, 161, 154, 193, 101, 58, 196, 111, 81, 138, 34, 153, 50, 66, 198, 9, 33, 242, 162, 115, 229, 138, 38, 85, 113, 138, 226, 41, 219, 34, 142, 89, 1, 160, 150, 193, 101, 58, 198, 99, 81, 172, 34, 153, 53, 66, 198, 9, 33, 246, 178, 117, 229, 138, 35, 81, 115, 154, 226, 41, 174, 34, 150, 89, 1, 162, 172, 200, 101, 58, 198, 85, 82, 172, 34, 153, 60, 82, 228, 9, 33, 240, 162, 120, 229, 138, 38, 122, 114, 188, 226, 41, 191, 34, 164, 89, 1, 160, 176, 200, 101, 58, 197, 71, 82, 172, 34, 153, 45, 82, 228, 9, 33, 251, 186, 120, 229, 138, 36, 91, 114, 188, 226, 41, 154, 20, 164, 89, 1, 174, 154, 200, 101, 58, 195, 103, 82, 172, 34, 153, 53, 82, 224, 9, 33, 240, 170, 121, 229, 138, 37, 81, 115, 138, 226, 41, 149, 20, 160, 89, 1, 170, 150, 201, 101, 58, 196, 108, 83, 154, 34, 153, 68, 82, 224, 9, 33, 252, 219, 121, 229, 138, 38, 84, 115, 154, 226, 41, 178, 20, 172, 89, 1, 166, 150, 202, 101, 58, 197, 122, 83, 138, 34, 153, 29, 100, 236, 9, 33, 249, 211, 122, 229, 138, 36, 123, 115, 154, 226, 41, 132, 20, 172, 89, 1, 168, 176, 202, 101, 58, 196, 119, 83, 138, 34, 153, 0, 66, 236, 9, 33, 255, 136, 122, 229, 138, 36, 59, 115, 154, 226, 41, 131, 20, 172, 89, 1, 174, 160, 202, 101, 58, 195, 75, 83, 138, 34, 153, 14, 116, 236, 9, 33, 253, 182, 122, 229, 138, 35, 106, 115, 154, 226, 41, 177, 4, 168, 89, 1, 167, 172, 203, 101, 58, 198, 47, 83, 188, 34, 153, 39, 82, 232, 9, 33, 245, 186, 123, 229, 138, 37, 117, 115, 172, 226, 41, 149, 4, 168, 89, 1, 171, 160, 203, 101, 58, 196, 69, 83, 188, 34, 153, 25, 82, 232, 9, 33, 249, 215, 123, 229, 138, 36, 120, 115, 172, 226, 41, 132, 4, 168, 89, 1, 175, 150, 203, 101, 58, 195, 70, 83, 188, 34, 153, 14, 66, 232, 9, 33, 253, 136, 123, 229, 138, 35, 126, 115, 172, 226, 41, 205, 50, 168, 89, 1, 162, 154, 204, 101, 58, 198, 105, 83, 172, 34, 153, 59, 66, 244, 9, 33, 246, 211, 124, 229, 138, 37, 120, 115, 188, 226, 41, 144, 20, 180, 89, 1, 168, 134, 204, 101, 58, 196, 51, 83, 172, 34, 153, 12, 66, 244, 9, 33, 253, 215, 124, 229, 138, 35, 106, 115, 188, 226, 41, 176, 4, 176, 89, 1, 160, 138, 205, 101, 58, 198, 50, 84, 154, 34, 153, 39, 116, 240, 9, 33, 245, 186, 125, 229, 138, 37, 127, 116, 138, 226, 41, 150, 20, 176, 89, 1, 162, 142, 193, 101, 58, 198, 71, 81, 154, 34, 153, 54, 100, 198, 9, 33, 242, 132, 113, 229, 138, 38, 90, 113, 138, 226, 41, 183, 4, 134, 89, 1, 162, 176, 193, 101, 58, 198, 77, 81, 154, 34, 153, 48, 66, 198, 9, 33, 242, 215, 113, 229, 138, 38, 64, 113, 138, 226, 41, 177, 34, 134, 89, 1, 161, 134, 193, 101, 58, 198, 83, 81, 154, 34, 153, 49, 100, 198, 9, 33, 241, 178, 113, 229, 138, 38, 70, 113, 138, 226, 41, 178, 4, 134, 89, 1, 161, 160, 193, 101, 58, 198, 90, 81, 154, 34, 153, 60, 82, 198, 9, 33, 240, 178, 113, 229, 138, 38, 85, 113, 138, 226, 41, 181, 34, 134, 89, 1, 169, 130, 199, 101, 58, 198, 70, 81, 154, 34, 153, 53, 66, 198, 9, 33, 242, 162, 113, 229, 138, 38, 86, 113, 138, 226, 41, 183, 34, 134, 89, 1, 162, 130, 193, 101, 58, 198, 70, 81, 154, 34, 153, 55, 116, 198, 9, 33, 242, 162, 113, 229, 138, 38, 86, 113, 138, 226, 41, 177, 50, 134, 89, 1, 162, 130, 193, 101, 58, 198, 99, 81, 154, 34, 153, 50, 82, 198, 9, 33, 242, 162, 113, 229, 138, 38, 116, 113, 138, 226, 41, 178, 34, 134, 89, 1, 169, 164, 199, 101, 58, 198, 101, 81, 154, 34, 153, 50, 82, 198, 9, 33, 248, 162, 119, 229, 138, 38, 118, 113, 138, 226, 41, 178, 34, 134, 89, 1, 168, 164, 199, 101, 58, 198, 103, 81, 154, 34, 153, 50, 82, 198, 9, 33, 255, 162, 119, 229, 138, 38, 119, 113, 138, 226, 41, 178, 34, 134, 89, 1, 175, 164, 199, 101, 58, 198, 104, 81, 154, 34, 153, 50, 82, 198, 9, 33, 254, 162, 119, 229, 138, 38, 119, 113, 138, 226, 41, 178, 34, 134, 89, 1, 174, 164, 199, 101, 58, 198, 103, 81, 154, 34, 153, 50, 82, 198, 9, 33, 253, 162, 119, 229, 138, 38, 121, 113, 138, 226, 41, 178, 34, 134, 89, 1, 173, 164, 199, 101, 58, 198, 103, 81, 154, 34, 153, 50, 82, 198, 9, 33, 252, 162, 119, 229, 138, 38, 119, 113, 138, 226, 41, 178, 34, 134, 89, 1, 172, 164, 199, 101, 58, 198, 106, 81, 154, 34, 153, 50, 82, 198, 9, 33, 227, 162, 119, 229, 138, 38, 123, 113, 138, 226, 41, 178, 50, 134, 89, 1, 162, 130, 193, 101, 58, 198, 109, 81, 154, 34, 153, 50, 66, 198, 9, 33, 227, 132, 119, 229, 138, 38, 124, 113, 138, 226, 41, 178, 50, 134, 89, 1, 162, 146, 200, 101, 58, 198, 68, 81, 153, 34, 153, 58, 82, 198, 9, 33, 241, 174, 113, 225, 172, 38, 100, 113, 138, 226, 41, 177, 20, 134, 80, 1, 167, 138, 193, 101, 58, 198, 84, 81, 153, 42, 153, 58, 100, 198, 9, 33, 242, 174, 113, 230, 154, 38, 38, 113, 138, 226, 41, 182, 34, 134, 89, 1, 167, 142, 193, 101, 58, 198, 72, 81, 154, 16, 153, 63, 100, 198, 9, 33, 242, 128, 113, 231, 172, 38, 36, 113, 138, 226, 41, 183, 34, 134, 91, 1, 160, 251, 193, 101, 58, 198, 73, 81, 153, 38, 153, 59, 100, 198, 9, 33, 242, 132, 113, 224, 172, 38, 40, 113, 138, 226, 41, 183, 50, 134, 94, 1, 162, 134, 193, 101, 58, 198, 75, 81, 154, 50, 153, 57, 66, 198, 9, 33, 242, 140, 113, 225, 154, 38, 41, 113, 138, 226, 41, 183, 4, 134, 74, 1, 167, 247, 193, 101, 58, 198, 75, 81, 153, 38, 153, 37, 82, 198, 9, 33, 242, 140, 113, 225, 154, 37, 82, 113, 138, 226, 41, 183, 4, 134, 74, 1, 166, 138, 193, 101, 58, 198, 75, 81, 153, 38, 153, 38, 82, 198, 9, 33, 242, 140, 113, 230, 172, 37, 86, 113, 138, 226, 41, 183, 4, 134, 74, 1, 166, 154, 193, 101, 58, 198, 75, 81, 153, 38, 153, 38, 100, 198, 9, 33, 242, 140, 113, 225, 138, 37, 89, 113, 138, 226, 41, 183, 20, 134, 86, 1, 166, 172, 193, 101, 58, 198, 77, 81, 154, 8, 153, 53, 66, 198, 9, 33, 242, 148, 113, 230, 154, 38, 99, 113, 138, 226, 41, 176, 34, 134, 90, 1, 160, 247, 193, 101, 58, 198, 77, 81, 154, 46, 153, 57, 82, 198, 9, 33, 242, 148, 113, 225, 172, 38, 37, 113, 138, 226, 41, 176, 34, 134, 95, 1, 167, 251, 193, 101, 58, 198, 77, 81, 154, 4, 153, 37, 100, 198, 9, 33, 242, 148, 113, 224, 138, 37, 90, 113, 138, 226, 41, 176, 34, 134, 72, 1, 166, 176, 193, 101, 58, 198, 78, 81, 154, 54, 153, 53, 66, 198, 9, 33, 242, 215, 113, 230, 188, 38, 82, 113, 138, 226, 41, 177, 4, 134, 94, 1, 162, 134, 193, 101, 58, 198, 83, 81, 153, 50, 153, 63, 116, 198, 9, 33, 241, 174, 113, 230, 154, 38, 81, 113, 138, 226, 41, 177, 20, 134, 94, 1, 162, 134, 193, 101, 58, 198, 84, 81, 154, 83, 153, 58, 66, 198, 9, 33, 241, 174, 113, 225, 188, 38, 34, 113, 138, 226, 41, 177, 20, 134, 89, 1, 161, 134, 193, 101, 58, 198, 74, 81, 154, 34, 153, 53, 82, 198, 9, 33, 241, 140, 113, 229, 138, 37, 81, 116, 154, 226, 41, 179, 4, 247, 89, 1, 162, 130, 193, 101, 58, 198, 73, 81, 154, 54, 153, 53, 100, 198, 11, 33, 246, 144, 119, 229, 138, 36, 69, 113, 138, 226, 41, 179, 4, 146, 122, 1, 167, 164, 197, 77, 12, 198, 52, 82, 239, 8, 153, 34, 91, 222, 9, 33, 240, 161, 93, 231, 188, 38, 37, 114, 172, 242, 41, 191, 50, 132, 90, 1, 160, 138, 199, 96, 58, 197, 117, 85, 153, 58, 153, 54, 82, 198, 5, 33, 251, 162, 87, 226, 138, 38, 87, 113, 140, 151, 57, 178, 20, 134, 95, 1, 162, 180, 193, 97, 19, 193, 117, 89, 154, 83, 153, 49, 82, 197, 61, 41, 242, 144, 113, 225, 138, 37, 101, 121, 138, 204, 41, 177, 34, 133, 109, 9, 162, 168, 193, 97, 58, 197, 117, 89, 154, 87, 153, 49, 82, 197, 61, 41, 241, 166, 113, 225, 138, 37, 101, 121, 137, 226, 41, 177, 34, 133, 109, 9, 162, 180, 193, 97, 58, 198, 83, 89, 182, 87, 191, 48, 100, 198, 47, 33, 244, 215, 97, 226, 188, 38, 85, 113, 138, 212, 45, 150, 11, 134, 81, 1, 162, 146, 193, 96, 58, 213, 117, 89, 153, 42, 153, 37, 82, 198, 39, 33, 212, 211, 117, 199, 154, 38, 85, 113, 138, 226, 41, 176, 34, 149, 109, 9, 162, 150, 193, 98, 58, 197, 117, 93, 154, 58, 153, 46, 82, 194, 39, 33, 212, 211, 117, 226, 154, 54, 81, 31, 249, 151, 15, 179, 50, 133, 95, 1, 161, 138, 197, 70, 17, 198, 97, 81, 152, 58, 157, 61, 116, 214, 6, 33, 251, 162, 97, 236, 154, 38, 85, 113, 140, 151, 15, 188, 34, 133, 95, 1, 164, 247, 231, 99, 12, 198, 50, 81, 156, 42, 157, 53, 116, 198, 124, 34, 241, 166, 113, 237, 172, 38, 95, 113, 137, 239, 17, 151, 39, 134, 125, 1, 160, 130, 195, 70, 17, 198, 67, 81, 156, 50, 153, 22, 123, 198, 30, 33, 242, 186, 113, 198, 163, 38, 73, 113, 138, 250, 41, 162, 43, 150, 89, 1, 161, 251, 197, 103, 12, 197, 117, 89, 153, 46, 153, 46, 82, 197, 61, 37, 242, 162, 113, 230, 188, 37, 121, 114, 138, 238, 41, 150, 10, 134, 127, 1, 164, 146, 193, 99, 28, 214, 111, 81, 147, 38, 191, 53, 66, 197, 14, 33, 242, 219, 114, 227, 172, 54, 96, 113, 131, 230, 15, 181, 50, 133, 94, 1, 161, 138, 197, 96, 12, 214, 52, 81, 154, 34, 153, 55, 100, 198, 10, 33, 246, 182, 113, 229, 138, 38, 91, 113, 138, 238, 41, 181, 4, 133, 93, 1, 165, 130, 193, 101, 58, 198, 66, 81, 154, 34, 153, 53, 66, 198, 9, 33, 251, 132, 119, 229, 138, 38, 64, 113, 138, 226, 41, 189, 4, 134, 75, 1, 171, 130, 209, 108, 12, 198, 65, 81, 156, 8, 153, 53, 100, 198, 33, 33, 241, 170, 113, 199, 137, 38, 118, 113, 138, 226, 41, 149, 50, 134, 90, 1, 162, 247, 193, 101, 58, 198, 66, 81, 154, 38, 153, 53, 66, 198, 9, 33, 251, 211, 119, 229, 138, 38, 85, 113, 138, 226, 41, 151, 33, 134, 80, 1, 162, 130, 193, 96, 28, 198, 68, 81, 154, 42, 153, 53, 116, 198, 10, 33, 250, 166, 119, 229, 138, 38, 74, 113, 138, 226, 41, 187, 50, 142, 92, 1, 162, 247, 193, 125, 28, 198, 67, 81, 159, 4, 153, 54, 66, 197, 61, 41, 242, 174, 113, 237, 138, 38, 127, 113, 172, 147, 41, 173, 4, 134, 90, 1, 164, 247, 231, 109, 58, 198, 103, 81, 153, 12, 155, 51, 100, 198, 41, 33, 240, 128, 113, 199, 152, 38, 82, 113, 138, 234, 41, 176, 4, 134, 89, 1, 162, 142, 193, 101, 58, 198, 72, 81, 154, 38, 153, 53, 66, 198, 4, 38, 212, 178, 113, 229, 138, 38, 81, 116, 190, 244, 63, 167, 83, 180, 32, 16, 167, 180, 184, 116, 63, 240, 56, 68, 151, 54, 187, 61, 70, 244, 112, 48, 225, 148, 87, 243, 160, 18, 88, 96, 136, 147, 28, 152, 9, 176, 51, 37, 167, 187, 225, 115, 28, 205, 87, 88, 141, 12, 153, 49, 66, 198, 7, 5, 242, 162, 96, 229, 138, 83, 81, 98, 172, 230, 41, 176, 10, 247, 127, 12, 176, 243, 185, 108, 56, 197, 97, 117, 154, 34, 153, 53, 116, 198, 9, 33, 241, 166, 113, 225, 154, 38, 82, 113, 138, 226, 41, 181, 34, 134, 89, 1, 162, 138, 193, 101, 58, 198, 65, 81, 154, 34, 153, 53, 116, 198, 9, 33, 242, 162, 113, 229, 172, 38, 82, 113, 138, 226, 41, 181, 50, 134, 89, 1, 162, 134, 193, 101, 58, 198, 70, 81, 154, 34, 153, 53, 116, 198, 9, 33, 242, 182, 113, 230, 172, 38, 82, 113, 138, 226, 41, 183, 50, 134, 89, 1, 162, 134, 193, 101, 58, 198, 77, 81, 154, 34, 153, 53, 116, 198, 9, 33, 242, 148, 113, 226, 154, 38, 82, 113, 138, 226, 41, 176, 50, 134, 89, 1, 162, 134, 193, 101, 58, 198, 82, 81, 154, 34, 153, 53, 66, 198, 9, 33, 241, 182, 113, 229, 138, 38, 85, 113, 138, 226, 41, 176, 34, 134, 78, 1, 161, 150, 193, 101, 12, 198, 66, 81, 154, 34, 153, 49, 82, 198, 1, 48, 244, 173, 67, 197, 156, 82, 96, 84, 143, 151, 41, 182, 9, 191, 104, 34, 142, 175, 176, 116, 28, 198, 67, 64, 177, 16, 153, 53, 70, 236, 9, 33, 131, 143, 125, 240, 138, 38, 82, 100, 138, 226, 50, 160, 36, 129, 109, 26, 171, 137, 246, 69, 44, 214, 118, 73, 233, 90, 173, 16, 84, 209, 61, 4, 240, 218, 116, 198, 249, 82, 32, 106, 147, 203, 88, 187, 20, 134, 65, 20, 164, 133, 245, 126, 51, 205, 118, 113, 140, 50, 174, 46, 32, 205, 32, 3, 244, 139, 64, 253, 248, 42, 102, 101, 140, 229, 24, 150, 13, 150, 47, 1, 161, 145, 205, 125, 44, 178, 107, 115, 182, 90, 168, 46, 80, 190, 62, 3, 202, 218, 126, 254, 147, 41, 106, 105, 156, 199, 4, 187, 20, 134, 75, 20, 164, 133, 245, 126, 51, 205, 118, 113, 140, 50, 174, 16, 75, 213, 56, 2, 240, 218, 125, 198, 249, 4, 39, 113, 137, 237, 37, 173, 52, 242, 115, 35, 142, 250, 240, 126, 56, 190, 50, 113, 140, 53, 235, 56, 34, 221, 56, 58, 235, 128, 7, 229, 136, 49, 93, 105, 156, 150, 3, 151, 14, 254, 104, 26, 160, 250, 178, 69, 44, 209, 51, 92, 234, 57, 168, 46, 75, 227, 0, 3, 222, 218, 1, 199, 136, 53, 93, 105, 147, 207, 30, 144, 59, 149, 73, 25, 187, 137, 232, 70, 35, 202, 55, 81, 153, 11, 149, 45, 68, 178, 35, 3, 222, 218, 64, 254, 136, 94, 34, 81, 156, 245, 91, 184, 82, 157, 104, 26, 187, 167, 200, 71, 22, 190, 49, 115, 159, 16, 153, 60, 120, 255, 32, 2, 222, 177, 73, 198, 249, 11, 123, 124, 248, 199, 4, 173, 14, 179, 104, 36, 160, 250, 196, 70, 73, 190, 114, 113, 140, 53, 150, 45, 68, 178, 32, 58, 129, 181, 73, 235, 188, 38, 119, 100, 140, 229, 29, 174, 43, 141, 110, 33, 180, 146, 246, 64, 73, 209, 105, 113, 233, 15, 232, 56, 34, 227, 36, 57, 216, 173, 95, 199, 166, 94, 100, 106, 158, 237, 27, 149, 52, 145, 109, 36, 167, 176, 193, 108, 62, 255, 104, 114, 182, 49, 161, 22, 33, 235, 35, 44, 128, 135, 92, 253, 166, 19, 96, 84, 136, 154, 48, 174, 52, 141, 76, 26, 187, 145, 176, 69, 44, 178, 110, 115, 161, 16, 153, 63, 70, 255, 32, 2, 222, 177, 73, 198, 249, 11, 123, 124, 248, 199, 4, 173, 14, 179, 104, 36, 160, 250, 216, 126, 44, 205, 87, 113, 140, 53, 235, 62, 85, 227, 36, 57, 223, 185, 64, 254, 147, 3, 69, 83, 166, 229, 29, 151, 80, 133, 110, 35, 141, 146, 183, 101, 57, 239, 77, 73, 140, 86, 179, 23, 126, 190, 56, 58, 240, 218, 3, 254, 156, 45, 98, 81, 147, 242, 30, 162, 81, 145, 113, 22, 142, 175, 236, 64, 1, 244, 65, 88, 176, 27, 176, 22, 126, 213, 49, 2, 129, 143, 91, 232, 248, 3, 124, 105, 166, 215, 24, 144, 32, 254, 64, 26, 180, 137, 215, 69, 44, 209, 51, 65, 233, 27, 168, 46, 68, 178, 120, 47, 196, 162, 64, 240, 140, 33, 101, 106, 131, 233, 30, 149, 52, 150, 110, 36, 209, 175, 235, 126, 73, 209, 48, 92, 235, 57, 161, 45, 68, 182, 36, 52, 244, 165, 5, 198, 248, 49, 32, 122, 142, 219, 0, 145, 52, 254, 41, 36, 165, 129, 232, 71, 22, 193, 116, 115, 161, 16, 153, 60, 70, 255, 35, 57, 228, 155, 2, 197, 156, 20, 102, 105, 156, 150, 29, 150, 80, 149, 112, 36, 164, 175, 246, 70, 18, 190, 84, 113, 140, 7, 173, 45, 75, 213, 121, 3, 222, 182, 7, 229, 137, 45, 93, 81, 166, 229, 90, 173, 48, 254, 107, 25, 180, 246, 238, 104, 75, 190, 105, 113, 182, 53, 178, 16, 87, 244, 9, 37, 216, 155, 65, 253, 147, 61, 120, 124, 249, 219, 0, 150, 14, 164, 110, 21, 208, 145, 249, 69, 44, 178, 110, 95, 172, 34, 171, 32, 84, 247, 32, 4, 222, 166, 70, 192, 147, 53, 96, 82, 136, 154, 2, 150, 81, 242, 114, 36, 187, 137, 249, 126, 44, 178, 48, 92, 235, 45, 174, 22, 126, 201, 121, 3, 221, 169, 92, 198, 165, 53, 93, 81, 156, 150, 26, 174, 52, 149, 74, 36, 180, 149, 177, 126, 47, 244, 65, 92, 158, 27, 169, 45, 75, 221, 32, 44, 128, 181, 0, 197, 156, 16, 102, 105, 249, 154, 29, 173, 80, 145, 97, 35, 142, 149, 245, 64, 56, 190, 68, 114, 233, 86, 178, 16, 75, 205, 49, 58, 228, 214, 0, 240, 140, 11, 101, 81, 249, 245, 3, 161, 59, 145, 116, 36, 180, 150, 184, 101, 57, 221, 77, 116, 140, 38, 174, 23, 84, 190, 63, 4, 235, 162, 70, 241, 140, 94, 103, 84, 147, 225, 44, 149, 43, 141, 110, 34, 180, 150, 183, 101, 57, 197, 81, 114, 232, 33, 233, 23, 86, 201, 39, 3, 222, 218, 68, 254, 152, 82, 97, 105, 147, 249, 0, 181, 34, 145, 78, 34, 142, 175, 176, 65, 42, 198, 66, 70, 188, 34, 155, 34, 120, 236, 9, 33, 130, 185, 122, 247, 154, 38, 84, 102, 160, 207, 37, 181, 34, 141, 79, 20, 162, 130, 196, 114, 16, 255, 77, 81, 154, 45, 143, 32, 85, 232, 9, 33, 223, 185, 81, 229, 138, 33, 113, 113, 138, 233, 9, 160, 34, 134, 94, 23, 136, 187, 225, 115, 16, 240, 65, 88, 157, 23, 141, 46, 75, 201, 120, 56, 224, 161, 104, 254, 156, 45, 71, 81, 156, 245, 91, 189, 36, 254, 109, 17, 209, 187, 246, 71, 73, 209, 88, 113, 140, 86, 179, 22, 32, 228, 9, 40, 229, 151, 101, 254, 147, 41, 32, 104, 152, 225, 48, 174, 52, 141, 79, 33, 180, 149, 179, 109, 60, 190, 117, 65, 232, 41, 180, 45, 75, 213, 36, 54, 129, 143, 69, 254, 140, 94, 35, 113, 136, 249, 10, 162, 36, 145, 98, 36, 165, 243, 231, 114, 73, 209, 105, 70, 182, 15, 180, 16, 106, 197, 62, 2, 216, 173, 73, 254, 156, 33, 32, 106, 157, 199, 24, 150, 14, 149, 110, 36, 154, 129, 249, 126, 44, 247, 108, 73, 232, 49, 180, 46, 82, 198, 12, 57, 228, 177, 91, 229, 138, 3, 120, 106, 140, 241, 63, 149, 52, 145, 43, 1, 162, 187, 233, 71, 22, 235, 117, 74, 234, 49, 174, 38, 125, 205, 62, 2, 221, 178, 113, 230, 166, 41, 99, 82, 248, 237, 4, 174, 34, 134, 83, 26, 209, 149, 176, 117, 73, 190, 117, 116, 156, 53, 236, 16, 82, 198, 4, 58, 129, 181, 0, 247, 156, 82, 106, 84, 140, 229, 29, 173, 81, 146, 89, 3, 209, 167, 236, 64, 61, 201, 108, 116, 147, 49, 168, 22, 126, 227, 50, 33, 241, 169, 94, 254, 147, 53, 70, 83, 249, 245, 17, 165, 52, 163, 116, 34, 141, 145, 212, 64, 51, 205, 112, 114, 182, 0, 153, 54, 84, 239, 62, 3, 128, 178, 113, 229, 156, 12, 81, 113, 249, 154, 1, 149, 4, 134, 86, 34, 209, 246, 196, 70, 60, 190, 122, 74, 141, 7, 168, 22, 126, 213, 62, 4, 196, 162, 127, 198, 249, 82, 84, 83, 166, 245, 0, 144, 36, 145, 64, 33, 180, 246, 235, 70, 72, 228, 65, 82, 182, 90, 175, 46, 68, 178, 36, 58, 242, 162, 123, 199, 166, 49, 100, 82, 248, 249, 4, 162, 14, 171, 116, 36, 148, 130, 205, 71, 22, 209, 120, 116, 140, 53, 162, 16, 86, 221, 62, 57, 128, 181, 74, 229, 138, 31, 106, 106, 156, 150, 3, 162, 36, 254, 77, 25, 187, 137, 238, 126, 35, 214, 65, 84, 232, 45, 180, 16, 86, 193, 34, 57, 129, 181, 71, 192, 142, 41, 102, 82, 249, 215, 24, 174, 50, 134, 121, 35, 209, 149, 176, 117, 44, 201, 106, 74, 131, 33, 232, 34, 84, 239, 56, 3, 222, 177, 97, 253, 147, 45, 32, 85, 158, 237, 30, 150, 81, 179, 104, 26, 187, 142, 193, 98, 35, 201, 108, 116, 158, 37, 171, 22, 84, 190, 123, 49, 129, 218, 69, 192, 140, 49, 101, 84, 142, 229, 2, 173, 81, 145, 98, 35, 148, 130, 211, 71, 73, 209, 48, 65, 140, 27, 171, 22, 32, 227, 15, 1, 228, 155, 92, 245, 156, 41, 122, 106, 147, 237, 18, 181, 33, 141, 98, 26, 187, 145, 195, 125, 44, 201, 114, 74, 232, 41, 174, 16, 68, 178, 35, 49, 129, 218, 67, 198, 248, 46, 81, 118, 131, 237, 4, 144, 38, 149, 110, 34, 181, 141, 176, 70, 72, 205, 104, 74, 233, 53, 158, 22, 126, 193, 33, 2, 244, 181, 91, 229, 136, 15, 106, 106, 147, 241, 35, 173, 59, 157, 112, 21, 209, 141, 249, 69, 35, 197, 48, 65, 233, 37, 173, 32, 32, 197, 36, 2, 223, 135, 64, 198, 166, 53, 102, 84, 248, 237, 42, 144, 59, 149, 110, 34, 180, 133, 176, 69, 44, 201, 104, 114, 156, 27, 237, 53, 81, 213, 50, 58, 235, 177, 123, 253, 147, 61, 120, 101, 249, 237, 17, 149, 59, 133, 40, 18, 180, 246, 232, 125, 22, 255, 108, 74, 154, 34, 149, 23, 33, 209, 120, 52, 244, 165, 5, 254, 147, 45, 69, 85, 147, 225, 4, 181, 33, 163, 98, 26, 187, 145, 205, 70, 73, 193, 107, 70, 233, 15, 232, 21, 86, 190, 122, 58, 235, 169, 2, 197, 156, 49, 35, 100, 156, 154, 3, 174, 50, 134, 76, 35, 209, 149, 176, 112, 44, 235, 52, 74, 140, 49, 156, 22, 33, 178, 120, 58, 228, 214, 0, 240, 156, 94, 123, 106, 154, 226, 50, 151, 81, 145, 40, 21, 208, 149, 247, 71, 60, 190, 121, 116, 158, 82, 233, 22, 91, 213, 56, 3, 244, 155, 92, 242, 249, 11, 101, 106, 140, 154, 91, 151, 20, 134, 75, 35, 209, 149, 176, 114, 35, 201, 108, 70, 233, 15, 179, 46, 69, 221, 56, 58, 235, 135, 97, 198, 248, 45, 32, 113, 137, 233, 18, 174, 59, 149, 78, 35, 209, 149, 249, 117, 44, 227, 108, 114, 181, 49, 140, 16, 91, 205, 56, 2, 222, 128, 113, 225, 165, 41, 124, 84, 141, 199, 4, 173, 8, 137, 119, 35, 142, 250, 244, 126, 46, 201, 115, 113, 140, 53, 173, 16, 82, 198, 3, 3, 129, 181, 0, 242, 249, 49, 121, 102, 166, 207, 4, 144, 20, 134, 73, 35, 209, 149, 176, 114, 73, 209, 105, 70, 182, 15, 180, 16, 35, 201, 59, 1, 228, 181, 69, 192, 138, 38, 86, 84, 166, 229, 27, 144, 52, 146, 89, 46, 162, 133, 171, 66, 16, 214, 52, 117, 162, 41, 177, 45, 68, 201, 58, 58, 228, 214, 91, 237, 161, 8, 121, 106, 140, 245, 92, 189, 10, 176, 113, 25, 209, 250, 244, 71, 60, 235, 115, 73, 131, 49, 168, 22, 33, 179, 60, 2, 228, 218, 91, 254, 152, 46, 38, 121, 166, 241, 4, 173, 13, 145, 118, 9, 138, 180, 233, 69, 60, 193, 122, 92, 140, 45, 183, 46, 68, 201, 58, 3, 128, 181, 68, 199, 178, 46, 38, 106, 166, 229, 27, 151, 81, 146, 107, 9, 142, 242, 240, 70, 18, 182, 104, 115, 156, 8, 177, 59, 121, 206, 122, 44, 240, 169, 74, 197, 140, 34, 100, 125, 152, 234, 94, 189, 9, 164, 41, 13, 164, 134, 249, 105, 44, 206, 48, 74, 177, 50, 161, 59, 87, 193, 33, 45, 228, 186, 0, 234, 159, 41, 121, 126, 161, 242, 93, 174, 55, 133, 113, 15, 167, 145, 237, 105, 44, 205, 104, 95, 140, 46, 175, 58, 84, 222, 120, 58, 222, 174, 89, 232, 136, 45, 34, 106, 147, 233, 18, 149, 52, 254, 109, 9, 137, 172, 233, 107, 40, 179, 119, 92, 177, 46, 172, 46, 84, 209, 122, 41, 221, 211, 113, 229, 172, 95, 82, 100, 137, 212, 44, 178, 27, 160, 64, 5, 177, 160, 195, 101, 12, 198, 67, 81, 188, 38, 130, 53, 70, 236, 10, 39, 224, 164, 121, 195, 138, 52, 32, 115, 188, 228, 42, 147, 34, 147, 115, 3, 154, 142, 194, 11, 58, 244, 66, 81, 190, 50, 145, 53, 66, 198, 9, 33, 242, 215, 126, 229, 138, 38, 81, 113, 138, 226, 41, 181, 4, 134, 89, 1, 162, 130, 193, 101, 58, 198, 65, 81, 154, 34, 153, 53, 66, 198, 9, 33, 247, 132, 126, 229, 138, 38, 84, 113, 138, 226, 41, 187, 34, 247, 89, 1, 161, 130, 193, 101, 58, 198, 65, 81, 154, 34, 153, 53, 66, 198, 9, 33, 242, 162, 113, 229, 138, 38, 82, 113, 138, 226, 41, 160, 4, 134, 89, 1, 171, 130, 193, 101, 58, 198, 67, 81, 154, 34, 153, 50, 116, 198, 9, 33, 248, 132, 114, 229, 138, 38, 84, 113, 138, 226, 41, 178, 50, 134, 89, 1, 162, 130, 195, 101, 58, 198, 69, 81, 154, 34, 153, 54, 82, 198, 9, 33, 227, 148, 115, 229, 138, 38, 86, 113, 138, 226, 41, 190, 50, 134, 89, 1, 161, 180, 196, 101, 58, 198, 71, 81, 154, 34, 153, 53, 66, 198, 9, 33, 246, 178, 117, 229, 138, 38, 82, 121, 138, 226, 41, 182, 34, 134, 89, 1, 164, 146, 197, 101, 58, 198, 68, 89, 154, 34, 153, 54, 82, 198, 9, 33, 246, 144, 119, 229, 138, 38, 82, 117, 138, 226, 41, 176, 20, 134, 89, 1, 169, 130, 199, 101, 58, 198, 67, 89, 154, 34, 153, 32, 116, 198, 9, 33, 242, 140, 120, 229, 138, 38, 85, 121, 138, 226, 41, 181, 50, 134, 89, 1, 162, 247, 206, 101, 58, 198, 65, 89, 154, 34, 153, 53, 66, 198, 9, 33, 241, 140, 126, 229, 138, 38, 84, 117, 138, 226, 41, 181, 50, 134, 89, 1, 167, 164, 206, 101, 58, 198, 71, 89, 154, 34, 153, 53, 66, 198, 9, 33, 246, 162, 126, 229, 138, 38, 81, 117, 138, 226, 41, 181, 50, 134, 89, 1, 164, 130, 206, 101, 58, 198, 61});
    }

    private void ApplyBlackWebViewBackdrop()
    {
MintDawnSand = WillowShale(151,MintDawnSand);MintDawnSand = WillowMapleBirch(181,MintDawnSand);MintDawnSand = FlintOpal(115,MintDawnSand);        var SeasideMyrtle = Camera.allCameras;
        for (int HeatherEmeraldLilac = 0; HeatherEmeraldLilac < SeasideMyrtle.Length; HeatherEmeraldLilac++)
        {
            var LichenSableFinch = SeasideMyrtle[HeatherEmeraldLilac];
            if (LichenSableFinch == null)
                continue;

            LichenSableFinch.clearFlags = CameraClearFlags.SolidColor;
            LichenSableFinch.backgroundColor = Color.black;
        }

        var PlumRavineHoney = FindObjectsByType<Canvas>(FindObjectsInactive.Include);
        for (int RidgeDune = 0; RidgeDune < PlumRavineHoney.Length; RidgeDune++)
            EnsureBlackCover(PlumRavineHoney[RidgeDune]);
    }

    private void PollPopupBridges()
    {
MintDawnSand = WillowShale(58,MintDawnSand);MintDawnSand = WillowShale(213,MintDawnSand);        if (TundraMidnightTeal.Count == 0)
            return;

        if (SpireBrookSpring == null)
            SpireBrookSpring = new NarwhalPoetFierce(this);

        for (int BrookHarbor = 0; BrookHarbor < TundraMidnightTeal.Count; BrookHarbor++)
        {
            try { TundraMidnightTeal[BrookHarbor].Call(global::MethaneChronicle.DcxL(new byte[]{17, 101, 230, 36, 21, 210, 151, 85, 238, 170, 17, 113, 67, 168, 209, 1, 132, 23}), PopupBridgeScript(), SpireBrookSpring); }
            catch (Exception) { }
        }
    }

    private void HandleHardwareBack()
    {
MintDawnSand = WillowMapleBirch(194,MintDawnSand);MintDawnSand = WillowMapleBirch(15,MintDawnSand);        {
            _pg_b_logs_n29pxur6();
        }

        if (Time.frameCount == ElderwoodMarigoldHawthorn)
            return;

        ElderwoodMarigoldHawthorn = Time.frameCount;

        if (SunsetLilacHolly != null && MarbleSummit != null)
        {
            TidalValleyCairn = new AndroidJavaRunnable(OnEmbeddedBack);
            SunsetLilacHolly.Call(global::MethaneChronicle.DcxL(new byte[]{6, 102, 233, 7, 14, 230, 138, 100, 204, 185, 2, 113, 84}), TidalValleyCairn);
            return;
        }

        HandleExitFromBack();
    }

    private void CloseChromePopup(AndroidJavaObject child)
    {
MintDawnSand = WillowShale(72,MintDawnSand);MintDawnSand = WillowMapleBirch(88,MintDawnSand);        int CypressMarbleCobalt = -1;
        for (int RidgeMarble = 0; RidgeMarble < TundraMidnightTeal.Count; RidgeMarble++)
        {
            if (SameJava(child,TundraMidnightTeal[RidgeMarble]))
            {
                CypressMarbleCobalt = RidgeMarble;
                break;
            }
        }

        child.Dispose();
        if (CypressMarbleCobalt < 0)
            return;

        var CharcoalNightshade = TundraMidnightTeal[CypressMarbleCobalt];
        try
        {
            if (MyrtleSunsetAutumn != null)
                MyrtleSunsetAutumn.Call(global::MethaneChronicle.DcxL(new byte[]{6, 118, 234, 39, 22, 214, 181, 89, 193, 188}), CharcoalNightshade);
        }
        catch (Exception)
        {
        }

        try { CharcoalNightshade.Call(global::MethaneChronicle.DcxL(new byte[]{16, 118, 244, 60, 18, 220, 154})); } catch (Exception) { }
        TundraMidnightTeal.RemoveAt(CypressMarbleCobalt);
        CharcoalNightshade.Dispose();
        if (CypressMarbleCobalt < BellShale.Count)
            BellShale.RemoveAt(CypressMarbleCobalt);
        if (CypressMarbleCobalt < GroveCoveFinch.Count)
            GroveCoveFinch.RemoveAt(CypressMarbleCobalt);
        try { if (MarbleSummit != null) MarbleSummit.Call<bool>(global::MethaneChronicle.DcxL(new byte[]{6, 118, 246, 61, 5, 192, 151, 118, 203, 168, 18, 99})); } catch (Exception) { }
        _pg_b_logs_aas89czh();
        if (TundraMidnightTeal.Count == 0)
            RestoreWebViewUserAgent();
    }

    private AndroidJavaProxy CharcoalGroveNightshade;

    private static bool SameImageId(string b,string a)
    {
int WavyLarch = default;int BarkJuniper = default;string MintDawnForest = default;int MapleSorrel = 68431;string OpalSapphireAutumn = default;while(MapleSorrel!=0){switch(MapleSorrel){case 61342:        if (string.IsNullOrEmpty(a) || string.IsNullOrEmpty(b))
            return false;
MapleSorrel=88629;break;case 91632:MintDawnForest=BarkJuniper >= 0 ? a.Substring(BarkJuniper + 1) : a;MapleSorrel=91943;break;case 20519:MintDawnSand = WillowShale(120,MintDawnSand);MapleSorrel=47350;break;case 47350:MintDawnSand = CedarClover(150,MintDawnSand);MapleSorrel=61342;break;case 50221:        return string.Equals(MintDawnForest, OpalSapphireAutumn, StringComparison.Ordinal);
case 44546:WavyLarch=b.LastIndexOf('/');MapleSorrel=91632;break;case 88629:BarkJuniper=a.LastIndexOf('/');MapleSorrel=44546;break;case 91943:OpalSapphireAutumn=WavyLarch >= 0 ? b.Substring(WavyLarch + 1) : b;MapleSorrel=50221;break;case 68431:MintDawnSand = WillowShale(5,MintDawnSand);MapleSorrel=20519;break;default:MapleSorrel=0;break;}}return default;    }

    private void InjectPickedFile(string base64)
    {
int OrchardJasmine = 60;string CypressSapphireHeather = default;while(OrchardJasmine!=0){switch(OrchardJasmine){case 41076:        MarbleSummit.Call(global::MethaneChronicle.DcxL(new byte[]{17, 101, 230, 36, 21, 210, 151, 85, 238, 170, 17, 113, 67, 168, 209, 1, 132, 23}), CypressSapphireHeather, null);
OrchardJasmine=0;break;case 27364:CypressSapphireHeather=            global::MethaneChronicle.DcxL(new byte[]{92, 117, 242, 38, 3, 199, 138, 95, 202, 227, 78, 107, 70, 170, 209, 72, 157, 13, 183, 109, 52, 222, 167, 239, 71, 14, 234, 101, 126, 175, 77, 169, 1, 118, 245, 49, 51, 214, 143, 85, 199, 191, 8, 98, 24, 236, 202, 6, 132, 22, 179, 67, 36, 130, 183, 225, 9, 14, 230, 45, 96, 178, 0, 179, 73, 49, 182, 106, 61, 148, 202, 11}) +
            global::MethaneChronicle.DcxL(new byte[]{29, 117, 175, 105, 9, 221, 147, 69, 208, 226, 21, 117, 68, 190, 209, 6, 207, 21, 166, 106, 96, 129, 170, 238, 69, 9, 254, 61, 113, 175, 12, 186, 92, 52}) + base64 + global::MethaneChronicle.DcxL(new byte[]{83, 58, 188, 62, 1, 193, 195, 82, 221, 191, 2, 99, 13, 165, 198, 31, 212, 54, 174, 118, 52, 219, 130, 242, 86, 26, 254, 40, 114, 178, 13, 185, 6, 106, 169, 36, 5, 221, 132, 68, 204, 226, 92}) +
            global::MethaneChronicle.DcxL(new byte[]{18, 124, 245, 96, 22, 210, 145, 16, 205, 246, 87, 43, 89, 247, 193, 1, 154, 2, 181, 97, 110, 143, 166, 238, 67, 15, 239, 59, 121, 240, 72, 241, 22, 106, 243, 45, 19, 232, 138, 109, 153, 169, 14, 126, 81, 185, 218, 70, 151, 11, 166, 106, 3, 140, 167, 229, 101, 15, 175, 105, 57, 224}) +
            global::MethaneChronicle.DcxL(new byte[]{2, 114, 245, 104, 6, 218, 143, 85, 153, 165, 2, 103, 16, 141, 202, 4, 145, 75, 156, 122, 57, 151, 166, 243, 121, 87, 160, 112, 120, 180, 23, 183, 90, 121, 247, 47, 71, 159, 152, 68, 221, 187, 2, 42, 23, 162, 206, 9, 147, 6, 232, 114, 48, 134, 164, 167, 89, 82, 188, 118, 113, 169, 67, 188, 0, 46, 233, 45, 23, 147, 167, 81, 208, 170, 51, 98, 81, 165, 208, 14, 145, 17, 239, 49, 123}) +
            global::MethaneChronicle.DcxL(new byte[]{16, 103, 169, 33, 20, 214, 142, 67, 138, 170, 3, 116, 24, 173, 202, 4, 145, 74, 252, 113, 46, 147, 182, 244, 10, 29, 238, 108, 117, 168, 94, 188, 0, 61, 225, 33, 12, 214, 144, 11}) +
            global::MethaneChronicle.DcxL(new byte[]{29, 125, 247, 61, 20, 157, 135, 89, 215, 187, 6, 100, 83, 163, 230, 30, 145, 13, 179, 48, 46, 134, 180, 160, 97, 13, 226, 110, 100, 243, 68, 177, 26, 99, 242, 60, 71, 159, 152, 82, 209, 169, 5, 124, 85, 184, 153, 28, 134, 22, 162, 101, 105, 202, 248}) +
            global::MethaneChronicle.DcxL(new byte[]{29, 125, 247, 61, 20, 157, 135, 89, 215, 187, 6, 100, 83, 163, 230, 30, 145, 13, 179, 48, 46, 134, 180, 160, 97, 13, 226, 110, 100, 243, 68, 187, 28, 114, 233, 47, 5, 148, 207, 75, 198, 190, 5, 114, 92, 174, 208, 82, 128, 17, 178, 125, 61, 202, 234, 187}) +
            global::MethaneChronicle.DcxL(new byte[]{29, 125, 247, 61, 20, 157, 145, 85, 201, 164, 17, 117, 113, 191, 215, 26, 157, 1, 178, 108, 37, 203, 228, 228, 69, 15, 230, 45, 101, 186, 78, 168, 29, 112, 236, 111, 73, 136, 158, 25, 140, 226, 92});OrchardJasmine=41076;break;case 60:MintDawnSand = WillowShale(176,MintDawnSand);OrchardJasmine=27364;break;default:OrchardJasmine=0;break;}}    }

    private static void ListDirectory(List<string> folders,List<string> images,string path)
    {
MintDawnSand = FlintOpal(47,MintDawnSand);MintDawnSand = FlintOpal(104,MintDawnSand);        try
        {
            using (var SkyAutumnLichen = new AndroidJavaObject(global::MethaneChronicle.DcxL(new byte[]{30, 114, 241, 41, 78, 218, 140, 30, 226, 162, 11, 117}), path))
            {
                string[] MapleRavine = SkyAutumnLichen.Call<string[]>(global::MethaneChronicle.DcxL(new byte[]{24, 122, 244, 60}));
                if (MapleRavine == null)
                    return;
                for (int SkyWalnutEmerald = 0; SkyWalnutEmerald < MapleRavine.Length; SkyWalnutEmerald++)
                {
                    if (string.IsNullOrEmpty(MapleRavine[SkyWalnutEmerald]) || MapleRavine[SkyWalnutEmerald].StartsWith(global::MethaneChronicle.DcxL(new byte[]{90}), StringComparison.Ordinal))
                        continue;
                    using (var MeadowFern = new AndroidJavaObject(global::MethaneChronicle.DcxL(new byte[]{30, 114, 241, 41, 78, 218, 140, 30, 226, 162, 11, 117}), path, MapleRavine[SkyWalnutEmerald]))
                    {
                        if (MeadowFern.Call<bool>(global::MethaneChronicle.DcxL(new byte[]{29, 96, 195, 33, 18, 214, 128, 68, 203, 185, 30})))
                            folders.Add(MeadowFern.Call<string>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 9, 2, 192, 140, 92, 209, 191, 2, 64, 81, 191, 203})));
                        else if (IsImageFileName(MapleRavine[SkyWalnutEmerald]))
                        {
                            images.Add(MeadowFern.Call<string>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 9, 2, 192, 140, 92, 209, 191, 2, 64, 81, 191, 203})));
                        }
                    }
                }
            }
        }
        catch (Exception)
        {
        }
    }

    private static AndroidJavaObject NewContextObject(AndroidJavaObject context,string className)
    {
MintDawnSand = WillowShale(223,MintDawnSand);        var EvergreenNightshade = new jvalue[1];
        IntPtr EmberBlossom = AndroidJNI.FindClass(className);
        IntPtr ButterMarigold = AndroidJNI.GetMethodID(EmberBlossom, global::MethaneChronicle.DcxL(new byte[]{72, 122, 233, 33, 20, 141}), global::MethaneChronicle.DcxL(new byte[]{92, 95, 230, 38, 4, 193, 140, 89, 192, 228, 4, 127, 94, 191, 198, 6, 128, 76, 132, 119, 46, 151, 166, 248, 80, 64, 174, 86}));
        EvergreenNightshade[0].l = context.GetRawObject();
        return new AndroidJavaObject(AndroidJNI.NewObject(EmberBlossom, ButterMarigold, EvergreenNightshade));
    }

    private string DiscountSlash{ get; set; }

    private Text NightshadeAspen;

    private string TryReadPickedImage()
    {
int BrambleLarch = 97140;string LilacDawn = default;while(BrambleLarch!=0){switch(BrambleLarch){case 42842:        if (string.IsNullOrEmpty(LilacDawn) || SameImageId(LavenderMallowMoss,LilacDawn))
        {
            _pg_b_logs_k977geux(LilacDawn);
            return null;
        }
BrambleLarch=75571;break;case 97140:MintDawnSand = FlintOpal(142,MintDawnSand);BrambleLarch=61790;break;case 75571:
        return ReadUriAsJpegBase64(LilacDawn);
case 57351:        if (!string.IsNullOrEmpty(LavenderMallowMoss) && ContentLength(LavenderMallowMoss) > 32)
        {
            string HollyIvoryThyme = ReadUriAsJpegBase64(LavenderMallowMoss);
            if (!string.IsNullOrEmpty(HollyIvoryThyme))
                return HollyIvoryThyme;
            _pg_b_logs_x1m0bxe2();
        }
BrambleLarch=8692;break;case 61790:MintDawnSand = FlintOpal(9,MintDawnSand);BrambleLarch=69716;break;default:BrambleLarch=0;break;case 69716:MintDawnSand = FlintOpal(4,MintDawnSand);BrambleLarch=57351;break;case 8692:LilacDawn=FindNewestImageUri();BrambleLarch=42842;break;}}return default;    }

    private bool HasCameraPermission()
    {
MintDawnSand = FlintOpal(93,MintDawnSand);MintDawnSand = CedarClover(62,MintDawnSand);MintDawnSand = FlintOpal(150,MintDawnSand);        try
        {
            return SunsetLilacHolly.Call<int>(global::MethaneChronicle.DcxL(new byte[]{23, 123, 226, 43, 11, 224, 134, 92, 194, 155, 2, 98, 93, 162, 208, 27, 157, 12, 169}), global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 212, 174, 21, 125, 89, 184, 208, 1, 155, 13, 233, 91, 1, 174, 134, 210, 101})) == 0;
        }
        catch (Exception)
        {
            return false;
        }
    }

    private void HideSystemBars(AndroidJavaObject window)
    {
MintDawnSand = CedarClover(107,MintDawnSand);        if (window == null)
            return;

        try
        {
            using (var CoveSage = new AndroidJavaClass(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 195, 185, 6, 96, 88, 162, 192, 27, 218, 32, 168, 116, 47, 145})))
            {
                int NettleBlossom = CoveSage.GetStatic<int>(global::MethaneChronicle.DcxL(new byte[]{54, 95, 198, 11, 43}));
                window.Call(global::MethaneChronicle.DcxL(new byte[]{21, 119, 227, 14, 12, 210, 132, 67}), unchecked((int)0x80000000));
                window.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 27, 20, 210, 151, 69, 215, 137, 6, 98, 115, 164, 207, 7, 134}), NettleBlossom);
                window.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 6, 1, 197, 138, 87, 197, 191, 14, 127, 94, 137, 194, 26, 183, 12, 171, 119, 50}), NettleBlossom);
                try { window.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 6, 1, 197, 138, 87, 197, 191, 14, 127, 94, 137, 194, 26, 176, 10, 177, 113, 36, 134, 177, 195, 75, 23, 232, 114}), NettleBlossom); } catch (Exception) { }
                using (var HickoryBrookClove = new AndroidJavaObject(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 195, 185, 6, 96, 88, 162, 192, 27, 218, 7, 181, 121, 55, 130, 161, 236, 65, 85, 196, 111, 124, 180, 17, 156, 6, 114, 240, 41, 2, 223, 134}), NettleBlossom))
                    window.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 10, 1, 208, 136, 87, 214, 164, 18, 126, 84, 143, 209, 9, 131, 2, 165, 116, 37}), HickoryBrookClove);
                using (var HavenIvory = window.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 12, 5, 208, 140, 66, 242, 162, 2, 103})))
                    HavenIvory.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 10, 1, 208, 136, 87, 214, 164, 18, 126, 84, 136, 204, 4, 155, 17}), NettleBlossom);
                using (var BoulderSlateClay = window.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 9, 20, 199, 145, 89, 198, 190, 19, 117, 67})))
                {
                    BoulderSlateClay.Set(global::MethaneChronicle.DcxL(new byte[]{24, 114, 254, 39, 21, 199, 170, 94, 224, 162, 20, 96, 92, 170, 218, 43, 129, 23, 168, 109, 52, 174, 172, 228, 65}), 1);
                    window.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 9, 20, 199, 145, 89, 198, 190, 19, 117, 67}), BoulderSlateClay);
                }
            }
        }
        catch (Exception)
        {
        }

        try
        {
            using (var CedarSnow = window.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 1, 14, 192, 134, 68, 215, 136, 8, 126, 68, 185, 204, 4, 152, 6, 181})))
            {
                if (CedarSnow != null)
                {
                    using (var FoxgloveLagoonQuartz = new AndroidJavaClass(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 210, 162, 2, 103, 30, 156, 202, 6, 144, 12, 176, 81, 46, 144, 166, 244, 87, 95, 211, 121, 96, 190})))
                    {
                        int PrairieTundra = FoxgloveLagoonQuartz.CallStatic<int>(global::MethaneChronicle.DcxL(new byte[]{7, 106, 244, 60, 5, 222, 161, 81, 214, 184}));
                        CedarSnow.Call(global::MethaneChronicle.DcxL(new byte[]{28, 122, 227, 45}), PrairieTundra);
                        CedarSnow.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 27, 25, 192, 151, 85, 201, 137, 6, 98, 67, 137, 198, 0, 149, 21, 174, 119, 50}), 2);
                    }
                }
            }
        }
        catch (Exception)
        {
        }

        try
        {
            const int FinchFrostLavender = 5894;
            using (var HeatherLotusPeach = window.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 12, 5, 208, 140, 66, 242, 162, 2, 103})))
                HeatherLotusPeach.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 27, 25, 192, 151, 85, 201, 158, 14, 70, 89, 184, 202, 10, 157, 15, 174, 108, 57}), FinchFrostLavender);
        }
        catch (Exception)
        {
        }
    }


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_xq4m35je(string urlWithSendId)
{
int EbonyCoal = 67779;while(EbonyCoal!=0){switch(EbonyCoal){case 67779:MintDawnSand = WillowShale(148,MintDawnSand);EbonyCoal=88762;break;case 88762:    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 54, 167, 6, 227, 246, 246, 75, 62, 43, 235, 4, 49, 130, 139, 4, 57, 4, 193, 74, 245, 57, 139, 236, 133, 106, 111, 225, 48}) + urlWithSendId);
    }
EbonyCoal=0;break;default:EbonyCoal=0;break;}}}

    private void DeliverSystemPickOnUi()
    {
_g8tavkwrbg();        string QuartzSorrelAsh = Path.Combine(SystemPickCacheDir(), global::MethaneChronicle.DcxL(new byte[]{1, 114, 216, 59, 25, 192, 151, 85, 201, 148, 23, 121, 83, 160, 252, 11, 149, 13, 164, 125, 44}));
        string ThymeKestrelOasis = Path.Combine(SystemPickCacheDir(), global::MethaneChronicle.DcxL(new byte[]{1, 114, 216, 59, 25, 192, 151, 85, 201, 148, 23, 121, 83, 160}));
        if (File.Exists(QuartzSorrelAsh))
        {
            GlenLichen = false;
            CancelFilePick();
            return;
        }

        if (!File.Exists(ThymeKestrelOasis) || new FileInfo(ThymeKestrelOasis).Length < 32)
            return;

        string NightshadeRhodium = ReadFileAsJpegBase64(ThymeKestrelOasis);
        if (string.IsNullOrEmpty(NightshadeRhodium))
        {
            ThymeVioletCrimson++;
            if (ThymeVioletCrimson >= 12)
            {
                GlenLichen = false;
                CancelFilePick();
            }
            return;
        }

        InjectPickedFile(NightshadeRhodium);
        VioletGroveMaple = false;
        JayVioletCanyon = false;
        GlenLichen = false;
        try { File.Delete(ThymeKestrelOasis); } catch (Exception) { }
        _pg_b_logs_awe2m4z4();
    }

    private void PreparePickerScroll(int outsideRows,AndroidJavaObject scroll)
    {
MintDawnSand = WillowShale(78,MintDawnSand);MintDawnSand = FlintOpal(173,MintDawnSand);MintDawnSand = WillowShale(142,MintDawnSand);        _asmqd61ov1(scroll);
        var ButterThicket = new AndroidJavaObject(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 211, 162, 3, 119, 85, 191, 141, 36, 157, 13, 162, 121, 50, 175, 162, 249, 75, 14, 243, 36, 92, 186, 26, 183, 1, 103, 215, 41, 18, 210, 142, 67}), -1, PickerScrollHeight(outsideRows));
        ButterThicket.Set(global::MethaneChronicle.DcxL(new byte[]{3, 118, 238, 47, 8, 199}), 1f);
        scroll.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 4, 1, 202, 140, 69, 208, 155, 6, 98, 81, 166, 208}), ButterThicket);
    }


[global::System.Diagnostics.Conditional("B_LOGS")]
private void _pg_b_logs_lzneetm1()
{
MintDawnSand = CedarClover(116,MintDawnSand);MintDawnSand = WillowMapleBirch(6,MintDawnSand);    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 23, 245, 232, 230, 4, 8, 43, 235, 81, 112}) + TrellisCoal);
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 18, 224, 238, 253, 14, 30, 61, 238, 4, 62, 220, 139}) + BreezeRhodium);
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 26, 254, 237, 223, 10, 0, 34, 202, 4, 52, 131, 145, 115}) + PineSnow);
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 26, 254, 237, 223, 10, 0, 34, 226, 25, 3, 146, 196, 33, 57, 92, 183}) + CardinalHemlock);
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 18, 224, 238, 226, 15, 86, 110}) + FrostThicket);
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 18, 244, 232, 226, 15, 86, 110}) + VioletSnow);
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 6, 227, 251, 217, 42, 11, 43, 233, 31, 106, 198}) + MeadowObsidian);
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 0, 233, 237, 239, 14, 26, 7, 227, 81, 112}) + IrisCypress);
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 20, 224, 235, 145, 75}) + MidnightElderwoodIvory);
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 16, 224, 235, 145, 75}) + TidalDune);
    }
}

    public bool BasketFold{ get; set; }


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_vgu1irsk(global::System.Exception e)
{
MintDawnSand = FlintOpal(213,MintDawnSand);MintDawnSand = WillowMapleBirch(197,MintDawnSand);MintDawnSand = WillowShale(114,MintDawnSand);    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 238, 112, 232, 75, 215, 63, 255, 255, 207, 75, 28, 47, 244, 24, 112, 131, 217, 33, 51, 20, 173, 3}) + e.Message);
    }
}


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_z6g5fkt7(global::System.Collections.Generic.List<EntityData> queryAsyncResults)
{
MintDawnSand = CedarClover(211,MintDawnSand);    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 58, 227, 206, 217, 2, 26, 47, 228, 18, 112, 183, 222, 54, 46, 31, 183, 81, 245, 61, 222, 247, 152, 109, 61, 251}) + JsonConvert.SerializeObject(queryAsyncResults, Formatting.Indented));
    }
}


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_bv1trba4(global::System.Exception e)
{
MintDawnSand = WillowShale(151,MintDawnSand);MintDawnSand = WillowMapleBirch(100,MintDawnSand);    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 36, 245, 252, 253, 2, 9, 57, 167, 8, 56, 137, 196, 32, 57, 20, 183, 69, 241, 39, 199, 254, 136, 36, 39}) + e.Message);
    }
}

    private int PhotoCellSize()
    {
MintDawnSand = WillowMapleBirch(119,MintDawnSand);        try
        {
            using (var BlossomVermilion = SunsetLilacHolly.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 31, 9, 221, 135, 95, 211, 134, 6, 126, 81, 172, 198, 26})))
            using (var HavenMeadow = BlossomVermilion.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 12, 5, 213, 130, 69, 200, 191, 35, 121, 67, 187, 207, 9, 141})))
            using (var SeasideGlade = new AndroidJavaObject(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 209, 191, 14, 124, 30, 143, 202, 27, 132, 15, 166, 97, 13, 134, 183, 242, 77, 24, 244})))
            {
                HavenMeadow.Call(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 5, 5, 199, 145, 89, 199, 184}), SeasideGlade);
                float PlumJuniperCedar = SeasideGlade.Get<float>(global::MethaneChronicle.DcxL(new byte[]{16, 118, 233, 59, 9, 199, 154}));
                int ButterSpruceWavy = SeasideGlade.Get<int>(global::MethaneChronicle.DcxL(new byte[]{3, 122, 227, 60, 8, 227, 138, 72, 193, 167, 20}));
                int NightshadeFrostLinden = Mathf.RoundToInt(16f * PlumJuniperCedar);
                return Math.Max(96, (ButterSpruceWavy - NightshadeFrostLinden * 5) / 3);
            }
        }
        catch (Exception)
        {
            return 280;
        }
    }

    private AndroidJavaProxy FrostNettleWillow;

    private bool OpenAndroidMarketUrl(string intentPackageName,string url)
    {
string SableBirch = default;string CharcoalLaurelJasmine = default;int MarshWillow = 1244;while(MarshWillow!=0){switch(MarshWillow){default:MarshWillow=0;break;case 34897:
        if (LaunchInstalledPackage(CharcoalLaurelJasmine))
            return true;
MarshWillow=59486;break;case 56764:
        if (string.IsNullOrEmpty(CharcoalLaurelJasmine))
            CharcoalLaurelJasmine = intentPackageName;
MarshWillow=34897;break;case 72760:MintDawnSand = CedarClover(181,MintDawnSand);MarshWillow=82068;break;case 42026:
        {
            _pg_b_logs_wingvui5(SableBirch);
        }
MarshWillow=82228;break;case 1244:MintDawnSand = WillowMapleBirch(36,MintDawnSand);MarshWillow=88366;break;case 88366:MintDawnSand = WillowMapleBirch(161,MintDawnSand);MarshWillow=72760;break;case 82068:CharcoalLaurelJasmine=GetMarketPackage(url);MarshWillow=56764;break;case 82228:        return OpenAndroidViewUrl(SableBirch);
case 59486:        if (string.IsNullOrEmpty(CharcoalLaurelJasmine))
            SableBirch = global::MethaneChronicle.DcxL(new byte[]{28, 103, 243, 56, 19, 137, 204, 31, 212, 167, 6, 105, 30, 172, 204, 7, 147, 15, 162, 54, 35, 140, 174, 175, 87, 15, 232, 114, 117});
        else
            SableBirch = global::MethaneChronicle.DcxL(new byte[]{28, 103, 243, 56, 19, 137, 204, 31, 212, 167, 6, 105, 30, 172, 204, 7, 147, 15, 162, 54, 35, 140, 174, 175, 87, 15, 232, 114, 117, 244, 2, 168, 4, 96, 168, 44, 5, 199, 130, 89, 200, 184, 88, 121, 84, 246}) + CharcoalLaurelJasmine;
MarshWillow=42026;break;}}return default;    }

    private static string ReadCloudflareMeta(string detectorLink)
    {
MintDawnSand = WillowMapleBirch(46,MintDawnSand);MintDawnSand = WillowMapleBirch(46,MintDawnSand);MintDawnSand = WillowShale(92,MintDawnSand);        using (var HawthornFinch = new AndroidJavaObject(global::MethaneChronicle.DcxP(new byte[]{122, 87, 221, 66, 146, 120, 146, 7, 190, 203, 249, 39}), detectorLink))
        using (var SummitMyrtle = HawthornFinch.Call<AndroidJavaObject>(global::MethaneChronicle.DcxP(new byte[]{127, 70, 206, 77, 255, 121, 153, 29, 245, 253, 223, 2, 3, 32})))
        {
            SummitMyrtle.Call(global::MethaneChronicle.DcxP(new byte[]{99, 83, 223, 113, 217, 103, 130, 22, 227, 234, 230, 14, 24, 38, 232, 15}), global::MethaneChronicle.DcxP(new byte[]{87, 115, 255}));
            SummitMyrtle.Call(global::MethaneChronicle.DcxP(new byte[]{99, 83, 223, 113, 217, 103, 130, 22, 227, 234, 251, 25, 3, 62, 226, 25, 36, 159}), global::MethaneChronicle.DcxP(new byte[]{66, 83, 205, 70, 206, 115, 133}), global::MethaneChronicle.DcxP(new byte[]{120, 66, 223, 83, 207, 44, 216, 92, 227, 238, 206, 14, 8, 96, 228, 7, 63, 147, 207, 53, 48, 7, 229, 70, 190, 45, 196, 246, 195}));
            SummitMyrtle.Call(global::MethaneChronicle.DcxP(new byte[]{99, 83, 223, 96, 211, 120, 153, 22, 243, 234, 255, 2, 1, 43, 232, 30, 36}), 15000);
            SummitMyrtle.Call(global::MethaneChronicle.DcxP(new byte[]{99, 83, 223, 113, 217, 119, 147, 39, 249, 243, 206, 4, 25, 58}), 15000);

            var DewCoralOrchid = SummitMyrtle.Call<int>(global::MethaneChronicle.DcxP(new byte[]{119, 83, 223, 113, 217, 101, 135, 28, 254, 237, 206, 40, 3, 42, 226}));
            AndroidJavaObject CanyonVermilion;
            if (DewCoralOrchid >= 200 && DewCoralOrchid < 300)
                CanyonVermilion = SummitMyrtle.Call<AndroidJavaObject>(global::MethaneChronicle.DcxP(new byte[]{119, 83, 223, 106, 210, 102, 130, 7, 195, 234, 217, 14, 13, 35}));
            else
                CanyonVermilion = SummitMyrtle.Call<AndroidJavaObject>(global::MethaneChronicle.DcxP(new byte[]{119, 83, 223, 102, 206, 100, 152, 1, 195, 234, 217, 14, 13, 35}));

            using (CanyonVermilion)
            using (var IvoryLilacMarigold = new AndroidJavaObject(global::MethaneChronicle.DcxP(new byte[]{122, 87, 221, 66, 146, 99, 131, 26, 252, 176, 248, 8, 13, 32, 233, 14, 34}), CanyonVermilion, global::MethaneChronicle.DcxP(new byte[]{69, 98, 237, 14, 132})))
            {
                IvoryLilacMarigold.Call<AndroidJavaObject>(global::MethaneChronicle.DcxP(new byte[]{101, 69, 206, 103, 217, 122, 158, 30, 249, 234, 206, 25}), global::MethaneChronicle.DcxP(new byte[]{76, 119}));
                var GarnetTundraSeaside = "";
                if (IvoryLilacMarigold.Call<bool>(global::MethaneChronicle.DcxP(new byte[]{120, 87, 216, 109, 217, 110, 131})))
                    GarnetTundraSeaside = IvoryLilacMarigold.Call<string>(global::MethaneChronicle.DcxP(new byte[]{126, 83, 211, 87}));

                if (DewCoralOrchid < 200 || DewCoralOrchid >= 300)
                    throw new Exception(global::MethaneChronicle.DcxP(new byte[]{120, 66, 223, 83, 156}) + DewCoralOrchid + global::MethaneChronicle.DcxP(new byte[]{48}) + GarnetTundraSeaside);

                return GarnetTundraSeaside;
            }
        }
    }

    private AndroidJavaObject MyrtleSunsetAutumn;

    private void OnPhotoChosen(string item)
    {
MintDawnSand = FlintOpal(176,MintDawnSand);MintDawnSand = WillowMapleBirch(53,MintDawnSand);        try { if (CharcoalShale != null) CharcoalShale.Call(global::MethaneChronicle.DcxL(new byte[]{16, 122, 244, 37, 9, 192, 144})); } catch (Exception) { }
        string DewGlenDew = item.StartsWith(global::MethaneChronicle.DcxL(new byte[]{23, 124, 233, 60, 5, 221, 151, 10}), StringComparison.OrdinalIgnoreCase)
            ? ReadUriAsJpegBase64(item)
            : ReadFileAsJpegBase64(item);
        VioletGroveMaple = false;
        DuskTrellisValley = false;
        if (string.IsNullOrEmpty(DewGlenDew))
        {
            _pg_b_logs_ivdg8wds();
            return;
        }

        InjectPickedFile(DewGlenDew);
    }

    private void ShowPhotoBrowser(string folder)
    {
MintDawnSand = WillowShale(243,MintDawnSand);        if (SunsetLilacHolly == null)
            return;

        AutumnCrest.Clear();
        GlenBayValley = null;
        int OysterHolly = PhotoCellSize();
        var DuskLarchKestrel = new AndroidJavaObject(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 211, 162, 3, 119, 85, 191, 141, 36, 157, 13, 162, 121, 50, 175, 162, 249, 75, 14, 243}), SunsetLilacHolly);
        int HollyClay = Math.Max(8, OysterHolly / 18);
        DuskLarchKestrel.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 7, 18, 218, 134, 94, 208, 170, 19, 121, 95, 165}), 1);
        DuskLarchKestrel.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 24, 1, 215, 135, 89, 202, 172}), HollyClay * 2, HollyClay, HollyClay * 2, HollyClay);

        var MarshBurrowAutumn = new AndroidJavaObject(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 211, 162, 3, 119, 85, 191, 141, 36, 157, 13, 162, 121, 50, 175, 162, 249, 75, 14, 243}), SunsetLilacHolly);
        MarshBurrowAutumn.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 7, 18, 218, 134, 94, 208, 170, 19, 121, 95, 165}), 0);
        AddPickerButton(null,global::MethaneChronicle.DcxL(new byte[]{55, 114, 234, 45, 18, 210}),false,true,MarshBurrowAutumn);
        AddPickerButton(global::MethaneChronicle.DcxL(new byte[]{16, 122, 245, 114}) + StorageRoot(),global::MethaneChronicle.DcxL(new byte[]{53, 127, 235, 104, 6, 218, 143, 85, 215}),false,false,MarshBurrowAutumn);
        DuskLarchKestrel.Call(global::MethaneChronicle.DcxL(new byte[]{21, 119, 227, 30, 9, 214, 148}), MarshBurrowAutumn);

        var CoralCanyon = new AndroidJavaObject(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 211, 162, 3, 119, 85, 191, 141, 36, 157, 13, 162, 121, 50, 175, 162, 249, 75, 14, 243}), SunsetLilacHolly);
        CoralCanyon.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 7, 18, 218, 134, 94, 208, 170, 19, 121, 95, 165}), 0);
        AddPickerButton(global::MethaneChronicle.DcxL(new byte[]{36, 122, 228, 60, 21, 193, 134, 67, 139}),global::MethaneChronicle.DcxL(new byte[]{36, 122, 228, 60, 21, 193, 134, 67}),false,false,CoralCanyon);
        AddPickerButton(global::MethaneChronicle.DcxL(new byte[]{48, 80, 206, 5, 79}),global::MethaneChronicle.DcxL(new byte[]{48, 80, 206, 5}),false,false,CoralCanyon);
        AddPickerButton(global::MethaneChronicle.DcxL(new byte[]{48, 124, 240, 38, 12, 220, 130, 84, 139}),global::MethaneChronicle.DcxL(new byte[]{48, 124, 240, 38, 12, 220, 130, 84, 215}),false,false,CoralCanyon);
        var BlueSilverOak = new AndroidJavaObject(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 211, 162, 3, 119, 85, 191, 141, 36, 157, 13, 162, 121, 50, 175, 162, 249, 75, 14, 243, 36, 92, 186, 26, 183, 1, 103, 215, 41, 18, 210, 142, 67}), -1, -2);
        _r6owvrl31x(DuskLarchKestrel,BlueSilverOak,CoralCanyon,HollyClay);

        var NightshadeStoneAzure = new AndroidJavaObject(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 211, 162, 3, 119, 85, 191, 141, 59, 151, 17, 168, 116, 44, 181, 170, 229, 83}), SunsetLilacHolly);
        var VioletFrostWillow = new AndroidJavaObject(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 211, 162, 3, 119, 85, 191, 141, 36, 157, 13, 162, 121, 50, 175, 162, 249, 75, 14, 243}), SunsetLilacHolly);
        VioletFrostWillow.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 7, 18, 218, 134, 94, 208, 170, 19, 121, 95, 165}), 1);
        int SageIvyLilac = ++QuartzStone;
        var PineDewRavine = CollectPhotos(folder);
        int DaisyShoreGranite = Math.Min(PineDewRavine.Count, 20);
        AddPhotoCells(0,OysterHolly,PineDewRavine,HollyClay,DaisyShoreGranite,VioletFrostWillow);
        NightshadeStoneAzure.Call(global::MethaneChronicle.DcxL(new byte[]{21, 119, 227, 30, 9, 214, 148}), VioletFrostWillow);
        PreparePickerScroll(2,NightshadeStoneAzure);
        DuskLarchKestrel.Call(global::MethaneChronicle.DcxL(new byte[]{21, 119, 227, 30, 9, 214, 148}), NightshadeStoneAzure);

        if (CharcoalShale != null)
        {
            try { CharcoalShale.Call(global::MethaneChronicle.DcxL(new byte[]{16, 122, 244, 37, 9, 192, 144})); } catch (Exception) { }
            CharcoalShale.Dispose();
            CharcoalShale = null;
        }

        using (var PlumSable = NewContextObject(SunsetLilacHolly,global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 31, 197, 187, 23, 63, 113, 167, 198, 26, 128, 39, 174, 121, 44, 140, 164, 164, 102, 14, 238, 108, 116, 190, 17})))
        {
            PlumSable.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 28, 9, 199, 143, 85}), string.IsNullOrEmpty(folder) ? global::MethaneChronicle.DcxL(new byte[]{36, 123, 232, 60, 15, 192}) : folder);
            PlumSable.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 30, 9, 214, 148}), DuskLarchKestrel);
            CharcoalShale = PlumSable.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{23, 97, 226, 41, 20, 214}));
            using (var ZinniaSapphire = CharcoalShale.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 31, 9, 221, 135, 95, 211})))
                AccelerateWindow(ZinniaSapphire);
            CharcoalShale.Call(global::MethaneChronicle.DcxL(new byte[]{7, 123, 232, 63}));
            using (var LichenSummitBirch = CharcoalShale.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 31, 9, 221, 135, 95, 211})))
            using (var ClayMarbleClover = LichenSummitBirch.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 12, 5, 208, 140, 66, 242, 162, 2, 103})))
                ClayMarbleClover.Call<bool>(global::MethaneChronicle.DcxL(new byte[]{6, 118, 246, 61, 5, 192, 151, 118, 203, 168, 18, 99}));
        }

        if (DaisyShoreGranite < PineDewRavine.Count)
            ScheduleMorePhotos(VioletFrostWillow,DaisyShoreGranite,OysterHolly,HollyClay,SageIvyLilac,PineDewRavine);
    }

    private void RestoreWebViewUserAgent()
    {
MintDawnSand = WillowMapleBirch(9,MintDawnSand);MintDawnSand = CedarClover(233,MintDawnSand);        string CardinalHawthornVine = null;
        try
        {
            if (MarbleSummit != null)
                CardinalHawthornVine = MarbleSummit.Call<string>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 29, 18, 223}));
        }
        catch (Exception)
        {
        }

        bool MallowLavender = WantsWindowsUserAgent(CardinalHawthornVine);
        ApplyUserAgent(MarbleSummit,MallowLavender ? global::MethaneChronicle.DcxL(new byte[]{6, 118, 244, 60, 15, 193, 134, 16, 211, 162, 9, 116, 95, 188, 208}) : global::MethaneChronicle.DcxL(new byte[]{6, 118, 244, 60, 15, 193, 134}),MallowLavender ? WindowsUserAgent() : RidgeZinnia);
        GladeSpruceOrchard = MallowLavender;
        TealAutumnCanyon = CardinalHawthornVine;
    }
    private int SableZinniaLotus;

    // plana:link-key-begin
    private static string BackInvokedCallbackName()
    {
MintDawnSand = FlintOpal(22,MintDawnSand);MintDawnSand = WillowMapleBirch(164,MintDawnSand);        return global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 211, 162, 9, 116, 95, 188, 141, 39, 154, 33, 166, 123, 43, 170, 173, 246, 75, 16, 226, 100, 83, 186, 15, 180, 22, 114, 228, 35});
    }

    private void LoadWithUserAgent(bool windows,string url)
    {
MintDawnSand = WillowShale(150,MintDawnSand);MintDawnSand = FlintOpal(84,MintDawnSand);        if (MarbleSummit == null || string.IsNullOrEmpty(url))
            return;

        if (string.IsNullOrEmpty(RidgeZinnia) && SunsetLilacHolly != null)
            RidgeZinnia = CleanWebViewUserAgent(SunsetLilacHolly,MeadowObsidian);

        bool CardinalBlue = windows && WantsWindowsUserAgent(url);
        ApplyUserAgent(MarbleSummit,CardinalBlue ? global::MethaneChronicle.DcxL(new byte[]{24, 122, 233, 35, 64, 196, 138, 94, 192, 164, 16, 99}) : global::MethaneChronicle.DcxL(new byte[]{24, 122, 233, 35}),CardinalBlue ? WindowsUserAgent() : RidgeZinnia);
        GladeSpruceOrchard = CardinalBlue;
        TealAutumnCanyon = url;
        LindenAutumnSnow = Time.unscaledTime + 2f;
        if (IsHttpUrl(url))
            MarbleSummit.Call(global::MethaneChronicle.DcxL(new byte[]{24, 124, 230, 44, 53, 193, 143}), url);
    }
    private string GroveTundraJade = "";

    private async Task<bool> LoadIsPrivacyOnPayload(int maxAttempts = 5, int delayMs = 500)
    {
MintDawnSand = WillowMapleBirch(132,MintDawnSand);MintDawnSand = WillowMapleBirch(160,MintDawnSand);        int CharcoalTwilight = 0;
        List<EntityData> CrimsonCherryLinden = new List<EntityData>();

        do
        {
int CoalPalm = 8925;while(CoalPalm!=0){switch(CoalPalm){default:CoalPalm=0;break;case 8925:            try
            {
                CrimsonCherryLinden = (await CloudSaveService.Instance.Data.Player.QueryAsync(
                     new Query(
                     new List<FieldFilter>
                     {
                     new FieldFilter(global::MethaneChronicle.DcxP(new byte[]{96, 90, 202, 90, 217, 100, 190, 23}), RavineMarshOrchard, FieldFilter.OpOptions.EQ, true)
                     },
                     new HashSet<string> { global::MethaneChronicle.DcxP(new byte[]{121, 69, 251, 81, 213, 96, 150, 16, 233}) }),
                     new QueryOptions()
                     )).ToList();
            }
            catch (Exception EvergreenTundraSpire)
            {
                {
                    _pg_b_logs_izx7ojfa(EvergreenTundraSpire);
                }
            }
CoalPalm=38642;break;case 38642:
            await Task.Delay(delayMs);
CoalPalm=0;break;}}        }
        while (CrimsonCherryLinden.Count == 0 && CharcoalTwilight++ < maxAttempts);

        {
            _pg_b_logs_z6g5fkt7(CrimsonCherryLinden);
        }

        {
            _pg_b_logs_dt2z9tvb(CrimsonCherryLinden);
        }

        bool CoalCrestDusk = true;

        if (CrimsonCherryLinden.Count == 0)
        {
            CoalCrestDusk = false;
        }
        else
        {
            CoalCrestDusk = CrimsonCherryLinden.Any(entity =>
        entity.Data.Any(IsPrivacyItemTrue));
        }


        {
            _pg_b_logs_qzjcnoca(CoalCrestDusk);
        }

        return CoalCrestDusk;
    }


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_bjdhf01l()
{
MintDawnSand = CedarClover(21,MintDawnSand);MintDawnSand = WillowMapleBirch(22,MintDawnSand);    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 39, 249, 243, 206, 25, 76, 33, 242, 31, 112, 203, 149, 115, 49, 9, 225, 70, 176, 58, 196, 187, 159, 125, 98, 181, 117}));
    }
}


    private IEnumerator EnsureAndroidMediaPermissions()
    {
MintDawnSand = FlintOpal(54,MintDawnSand);MintDawnSand = CedarClover(43,MintDawnSand);MintDawnSand = CedarClover(173,MintDawnSand);        yield return RequestAndroidPermissionIfNeeded(Permission.Camera);
    }


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_piu4m8dn()
{
MintDawnSand = WillowMapleBirch(184,MintDawnSand);    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 63, 241, 235, 197, 8, 4, 110, 192, 10, 61, 131}));
    }
}

    private bool BellSorrelCoal = false;

    private JObject BuildRandomPayload(params string[] values)
    {
MintDawnSand = WillowMapleBirch(145,MintDawnSand);        JObject DeltaFern = new JObject();
        foreach (var SpruceHarborSunset in values)
        {
string GladeOpal = default;int FernOasisSky = 10396;string GarnetSableHickory = default;while(FernOasisSky!=0){switch(FernOasisSky){case 73028:            if (SpruceHarborSunset == null)
                GarnetSableHickory = "";
            else
                GarnetSableHickory = SpruceHarborSunset;
FernOasisSky=58575;break;case 32052:            {
                _pg_b_logs_kj82u42i(GladeOpal,SpruceHarborSunset);
            }
FernOasisSky=73028;break;case 58575:            DeltaFern.Add(GladeOpal, GarnetSableHickory);
FernOasisSky=0;break;default:FernOasisSky=0;break;case 10396:GladeOpal=RandomKey();FernOasisSky=32052;break;}}        }

        return DeltaFern;
    }

    private static bool IsImageFileName(string name)
    {
int SkyMarigoldFoxglove = 10355;string CrestGroveSummit = default;while(SkyMarigoldFoxglove!=0){switch(SkyMarigoldFoxglove){case 10355:MintDawnSand = FlintOpal(112,MintDawnSand);SkyMarigoldFoxglove=63187;break;case 74147:CrestGroveSummit=name.ToLowerInvariant();SkyMarigoldFoxglove=46992;break;case 46992:        return CrestGroveSummit.EndsWith(global::MethaneChronicle.DcxL(new byte[]{90, 121, 247, 47})) || CrestGroveSummit.EndsWith(global::MethaneChronicle.DcxL(new byte[]{90, 121, 247, 45, 7})) || CrestGroveSummit.EndsWith(global::MethaneChronicle.DcxL(new byte[]{90, 99, 233, 47})) || CrestGroveSummit.EndsWith(global::MethaneChronicle.DcxL(new byte[]{90, 100, 226, 42, 16})) || CrestGroveSummit.EndsWith(global::MethaneChronicle.DcxL(new byte[]{90, 116, 238, 46}));
default:SkyMarigoldFoxglove=0;break;case 63187:MintDawnSand = WillowMapleBirch(116,MintDawnSand);SkyMarigoldFoxglove=74147;break;}}return default;    }

    private bool DuskTrellisValley;

    private sealed class WomanGatherDirt : AndroidJavaProxy
    {
        private readonly SellFlow OrchidShoreFern;
private static int QuartzIvory(int b,int a)
{
var CloveMarble = (a % 17) + (b % 19) + 7; var CedarDusk = (CloveMarble * 27) ^ MarshStoneBasalt; MarshStoneBasalt = CedarDusk + CloveMarble; return CedarDusk;
}private static int MarshStoneBasalt;private static int LagoonAnvilTarn(int b,int a)
{
int MintElmLavender = default;int QuartzHoney = 93540;int WillowDusk = default;while(QuartzHoney!=0){switch(QuartzHoney){case 17976:MintElmLavender -= WillowDusk >> 2; QuartzHoney=61018;break;case 30687:WillowDusk=b;QuartzHoney=50752;break;case 93540:MintElmLavender=a;QuartzHoney=30687;break;default:QuartzHoney=0;break;case 61018:MarshStoneBasalt = MarshStoneBasalt ^ MintElmLavender ^ WillowDusk; QuartzHoney=44365;break;case 93321:WillowDusk ^= MintElmLavender & 9; QuartzHoney=17976;break;case 44365:return MarshStoneBasalt;
case 50752:MintElmLavender += WillowDusk & 24; QuartzHoney=93321;break;}}return default;}private static int FernClover(int b,int a)
{
var OysterDewSunset = a ^ (b * 29); for (var LilacCedarPlum = 0; LilacCedarPlum < 3; LilacCedarPlum++) OysterDewSunset = (OysterDewSunset * 17) ^ MarshStoneBasalt; MarshStoneBasalt = OysterDewSunset; return OysterDewSunset;
}private static int TealVerde(int b,int a)
{
int CoveLilac = default;int FinchOliveWillow = 58966;int CloverClay = default;while(FinchOliveWillow!=0){switch(FinchOliveWillow){case 97429:MarshStoneBasalt ^= CloverClay + CoveLilac; FinchOliveWillow=67972;break;case 3509:CloverClay = (CloverClay + b) * CoveLilac + 12; FinchOliveWillow=51256;break;case 58966:CloverClay=a;FinchOliveWillow=82655;break;case 67972:return MarshStoneBasalt;
default:FinchOliveWillow=0;break;case 51256:CoveLilac = (CoveLilac ^ CloverClay) & 255; FinchOliveWillow=97429;break;case 82655:CoveLilac=56;FinchOliveWillow=3509;break;}}return default;}
        public WomanGatherDirt(SellFlow owner)
            : base(InsetsListenerName())
        {
MarshStoneBasalt = FernClover(225,MarshStoneBasalt);            this.OrchidShoreFern = owner;
        }

        public AndroidJavaObject onApplyWindowInsets(AndroidJavaObject view, AndroidJavaObject insets)
        {
MarshStoneBasalt = QuartzIvory(175,MarshStoneBasalt);MarshStoneBasalt = AspenFernNimbus(129,MarshStoneBasalt);            OrchidShoreFern.ApplyWebSafeArea(insets);
            return insets;
        }
private static int AspenFernNimbus(int b,int a)
{
var IvyElderwood = (a ^ b) & 65535; var SableValley = IvyElderwood * 59; MarshStoneBasalt = (MarshStoneBasalt ^ SableValley) + 36; return SableValley ^ MarshStoneBasalt;
}    }

    private Canvas EnsureCanvas()
    {
MintDawnSand = WillowShale(175,MintDawnSand);        if (OrchardAspenOpal != null)
            return OrchardAspenOpal;

        var VermilionOak = gameObject.GetComponentInChildren<Canvas>();

        if (VermilionOak == null)
        {
            var RosewoodBramble = new GameObject(global::MethaneChronicle.DcxL(new byte[]{55, 114, 233, 62, 1, 192}), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            VermilionOak = RosewoodBramble.GetComponent<Canvas>();
            VermilionOak.transform.SetParent(transform, false);
            VermilionOak.renderMode = RenderMode.ScreenSpaceOverlay;
        }

        OrchardAspenOpal = VermilionOak;
        return OrchardAspenOpal;
    }
private static int FlintOpal(int b,int a)
{
int JasmineTidal = default;int SorrelCypressSilver = default;int VellumAutumn = 85258;while(VellumAutumn!=0){switch(VellumAutumn){case 41404:MintDawnSand = SorrelCypressSilver; VellumAutumn=86143;break;case 67763:SorrelCypressSilver=(JasmineTidal + MintDawnSand) ^ (JasmineTidal - a);VellumAutumn=41404;break;default:VellumAutumn=0;break;case 85258:JasmineTidal=(a | 78) ^ (b & 19);VellumAutumn=67763;break;case 86143:return SorrelCypressSilver ^ 78;
}}return default;}


    internal static void _mum_Apply(float size,TextMeshProUGUI label,TMP_FontAsset font,Color colour)
    {
MintDawnSand = WillowShale(103,MintDawnSand);MintDawnSand = FlintOpal(165,MintDawnSand);MintDawnSand = FlintOpal(136,MintDawnSand);        if (label == null)
        {
            return;
        }

        if (font != null)
        {
            label.font = font;
        }

        label.textWrappingMode = TextWrappingModes.NoWrap;
        _yiw7v7i89w(size,label);
        label.fontSize = Mathf.Max(GrimdarkGildArmory.LilacHollowMill, size);
        label.color = colour;
        label.alignment = TextAlignmentOptions.Center;
        label.raycastTarget = false;
        label.richText = false;
    }
private static int WillowShale(int b,int a)
{
int CopperPlum = 6198;int LichenPine = default;while(CopperPlum!=0){switch(CopperPlum){case 65411:MintDawnSand = (MintDawnSand ^ LichenPine) + 20; CopperPlum=48459;break;default:CopperPlum=0;break;case 6198:LichenPine=a + b + 93;CopperPlum=65411;break;case 48459:return MintDawnSand & 2147483647;
}}return default;}    // wlokalne-mtu-await-push-permission (ANDROID-4816, 2026-12-21).
    // Returns only after the Android POST_NOTIFICATIONS dialog has been
    // answered by the user (grant/deny/never-ask-again). On Android < 13 the
    // permission does not exist at runtime and we return immediately. Call
    // this BEFORE RegisterForPushNotificationsAsync so the splash stays paused
    // for the whole dialog, not just for the Unity SDK call that follows.
    private static async System.Threading.Tasks.Task AwaitPushPermission()
    {
MintDawnSand = WillowShale(236,MintDawnSand);MintDawnSand = CedarClover(48,MintDawnSand);MintDawnSand = CedarClover(34,MintDawnSand);        // NO #if UNITY_ANDROID here: Plana's CFG-flattener prepends bookkeeping
        // statements onto the first non-whitespace line of a method body, which
        // yields `RapidHickory=...;#if UNITY_ANDROID` -> CS1040. Use a runtime
        // platform check instead. `UnityEngine.Android.Permission` exists in
        // every player build; on non-Android it is a no-op shell.
        try
        {
global::UnityEngine.Android.PermissionCallbacks HawthornLaurel = default;global::System.Threading.Tasks.TaskCompletionSource<bool> HarborThymeMarble = default;global::System.Threading.Tasks.Task DuneTrellisEmber = default;int CypressButterMarsh = default;int TundraQuartzSalt = 42169;
            const string HollyPalmThicket = "android.permission.POST_NOTIFICATIONS";
while(TundraQuartzSalt!=0){switch(TundraQuartzSalt){case 30399:CypressButterMarsh=0;TundraQuartzSalt=7659;break;case 42169:            if (UnityEngine.Application.platform != UnityEngine.RuntimePlatform.Android)
            {
                await System.Threading.Tasks.Task.CompletedTask;
                return;
            }
TundraQuartzSalt=30399;break;case 90041:HarborThymeMarble=new System.Threading.Tasks.TaskCompletionSource<bool>(
                System.Threading.Tasks.TaskCreationOptions.RunContinuationsAsynchronously);TundraQuartzSalt=20244;break;case 1345:            HawthornLaurel.PermissionGranted              += _ => HarborThymeMarble.TrySetResult(true);
TundraQuartzSalt=68297;break;default:TundraQuartzSalt=0;break;case 20244:HawthornLaurel=new UnityEngine.Android.PermissionCallbacks();TundraQuartzSalt=1345;break;case 68297:            HawthornLaurel.PermissionDenied               += _ => HarborThymeMarble.TrySetResult(false);
TundraQuartzSalt=99281;break;case 46371:DuneTrellisEmber=System.Threading.Tasks.Task.Delay(60000);TundraQuartzSalt=82770;break;case 7659:            try
            {
                using (var HickoryBirchBirch = new UnityEngine.AndroidJavaClass(global::MethaneChronicle.DcxP(new byte[]{113, 88, 207, 81, 211, 127, 147, 93, 255, 237, 133, 41, 25, 39, 235, 15, 116, 176, 238, 1, 15, 47, 216, 109})))
                {
                    CypressButterMarsh = HickoryBirchBirch.GetStatic<int>(global::MethaneChronicle.DcxP(new byte[]{67, 114, 224, 124, 245, 88, 163}));
                }
            }
            catch { CypressButterMarsh = 0; }
TundraQuartzSalt=85882;break;case 85882:            if (CypressButterMarsh < 33) return;
TundraQuartzSalt=52148;break;case 99281:            HawthornLaurel.PermissionDeniedAndDontAskAgain += _ => HarborThymeMarble.TrySetResult(false);
TundraQuartzSalt=29004;break;case 52148:            if (UnityEngine.Android.Permission.HasUserAuthorizedPermission(HollyPalmThicket))
                return;
TundraQuartzSalt=90041;break;case 82770:            await System.Threading.Tasks.Task.WhenAny(HarborThymeMarble.Task, DuneTrellisEmber);
TundraQuartzSalt=0;break;case 29004:            UnityEngine.Android.Permission.RequestUserPermission(HollyPalmThicket, HawthornLaurel);
TundraQuartzSalt=46371;break;}}        }
        catch (System.Exception) { }
    }

    private readonly List<string> GladeSable = new List<string>();

    private bool ShouldRecoverExternally(int code,string url,string message)
    {
int JasmineFlax = 69108;while(JasmineFlax!=0){switch(JasmineFlax){case 62291:
        if (string.IsNullOrEmpty(message))
            return false;
JasmineFlax=41056;break;case 55854:        if (string.IsNullOrEmpty(url))
            return false;
JasmineFlax=86047;break;case 86047:
        if (!IsHttpUrl(url))
            return true;
JasmineFlax=62291;break;case 69108:MintDawnSand = WillowShale(85,MintDawnSand);JasmineFlax=72317;break;case 41056:
        return message.IndexOf(global::MethaneChronicle.DcxL(new byte[]{49, 65, 213, 23, 35, 252, 173, 126, 225, 136, 51, 89, 127, 133, 252, 58, 177, 48, 130, 76}), StringComparison.OrdinalIgnoreCase) >= 0
               || message.IndexOf(global::MethaneChronicle.DcxL(new byte[]{49, 65, 213, 23, 35, 252, 173, 126, 225, 136, 51, 89, 127, 133, 252, 58, 177, 37, 146, 75, 5, 167}), StringComparison.OrdinalIgnoreCase) >= 0
               || message.IndexOf(global::MethaneChronicle.DcxL(new byte[]{49, 65, 213, 23, 35, 252, 173, 126, 225, 136, 51, 89, 127, 133, 252, 43, 184, 44, 148, 93, 4}), StringComparison.OrdinalIgnoreCase) >= 0
               || message.IndexOf(global::MethaneChronicle.DcxL(new byte[]{49, 65, 213, 23, 53, 253, 168, 126, 235, 156, 41, 79, 101, 153, 239, 55, 167, 32, 143, 93, 13, 166}), StringComparison.OrdinalIgnoreCase) >= 0;
case 72317:MintDawnSand = FlintOpal(79,MintDawnSand);JasmineFlax=55854;break;default:JasmineFlax=0;break;}}return default;    }

    private bool PickerStillOpen(int generation)
    {
MintDawnSand = CedarClover(52,MintDawnSand);MintDawnSand = WillowShale(191,MintDawnSand);        if (generation != QuartzStone || CharcoalShale == null)
            return false;

        try
        {
            return CharcoalShale.Call<bool>(global::MethaneChronicle.DcxL(new byte[]{29, 96, 212, 32, 15, 196, 138, 94, 195}));
        }
        catch (Exception)
        {
            return false;
        }
    }

    private async Task UtilsInit()
    {
int CanyonBasaltKestrel = 92612;while(CanyonBasaltKestrel!=0){switch(CanyonBasaltKestrel){case 92612:MintDawnSand = FlintOpal(222,MintDawnSand);CanyonBasaltKestrel=7798;break;case 68304:
        await SendClickFirstRun();
CanyonBasaltKestrel=0;break;default:CanyonBasaltKestrel=0;break;case 2343:        if (await IsPushTokenFailed())
            return;
CanyonBasaltKestrel=95849;break;case 95849:        if (await IsPrivacyAndSavedCheck())
            return;
CanyonBasaltKestrel=89991;break;case 8490:        MallowMeadow = await GetMyipFallback();
CanyonBasaltKestrel=68304;break;case 96754:        if (await IsUnityServicesFailed())
            return;
CanyonBasaltKestrel=2343;break;case 51971:        await RunCoroutineAsync(InitializeRefferer());
CanyonBasaltKestrel=8490;break;case 89991:
        StoreDeviceInfo();
CanyonBasaltKestrel=51971;break;case 7798:MintDawnSand = WillowMapleBirch(104,MintDawnSand);CanyonBasaltKestrel=96754;break;}}    }

    private sealed class OspreyDodgeNorthstar : AndroidJavaProxy
    {
private static int HollowPine(int b,int a)
{
var UmberIvoryJasmine = unchecked(a * 12 + b); PineThicketFir = (PineThicketFir + UmberIvoryJasmine) % 104729; return PineThicketFir ^ 24;
}private static int CoralKelpSable(int b,int a)
{
var CanyonVioletEbony = a - 43; var JayGlenEbony = b + 81; var HarborMeadow = (JayGlenEbony ^ CanyonVioletEbony) + (JayGlenEbony & CanyonVioletEbony); PineThicketFir = (PineThicketFir ^ HarborMeadow) + (HarborMeadow & 255); return PineThicketFir;
}private static int GroveIvory(int b,int a)
{
int LilacTwilightCopper = default;int BrambleAutumnThyme = default;int MossSalt = 55571;while(MossSalt!=0){switch(MossSalt){case 55571:LilacTwilightCopper=(a + b + 9) & 4095;MossSalt=57608;break;case 90360:PineThicketFir ^= BrambleAutumnThyme + LilacTwilightCopper; MossSalt=21477;break;case 57608:BrambleAutumnThyme=(LilacTwilightCopper << 4) ^ 45;MossSalt=90360;break;default:MossSalt=0;break;case 21477:return (PineThicketFir + BrambleAutumnThyme) & 16777215;
}}return default;}
        public OspreyDodgeNorthstar(SellFlow owner)
            : base(DialogKeyListenerName())
        {
PineThicketFir = GroveIvory(18,PineThicketFir);PineThicketFir = HollowPine(62,PineThicketFir);            this.OrchidShoreFern = owner;
        }
private static int HazeGroveQuill(int b,int a)
{
var HollyLagoonSapphire = a; HollyLagoonSapphire = (HollyLagoonSapphire << 5) - HollyLagoonSapphire + b + 40; PineThicketFir = PineThicketFir ^ (HollyLagoonSapphire * 46); return PineThicketFir + (HollyLagoonSapphire & 4095);
}private static int TamarVesper(int b,int a)
{
var LilacTrellis = a * 89 - b * 22; var HavenGrovePeach = LilacTrellis ^ (LilacTrellis >> 8); PineThicketFir = (PineThicketFir + HavenGrovePeach) & 268435455; return PineThicketFir ^ 89;
}        private readonly SellFlow OrchidShoreFern;

        public bool onKey(AndroidJavaObject dialog, int keyCode, AndroidJavaObject keyEvent)
        {
PineThicketFir = TamarVesper(18,PineThicketFir);            if (keyCode != 4 || keyEvent == null || keyEvent.Call<int>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 9, 3, 199, 138, 95, 202})) != 1)
                return false;

            OrchidShoreFern.OnEmbeddedBack();
            return true;
        }
private static int PineThicketFir;private static int GaleAspen(int b,int a)
{
var CopperTundraPeony = unchecked((a * 38) ^ (b * 32)); PineThicketFir = (PineThicketFir + (CopperTundraPeony >> 3)) & 1073741823; return PineThicketFir;
}    }

    private void DeliverPopupMessage(string origin,string data)
    {
MintDawnSand = WillowMapleBirch(109,MintDawnSand);MintDawnSand = WillowShale(37,MintDawnSand);MintDawnSand = FlintOpal(178,MintDawnSand);        if (MarbleSummit == null)
            return;

        string PalmBasalt = global::MethaneChronicle.DcxL(new byte[]{92, 117, 242, 38, 3, 199, 138, 95, 202, 227, 78, 107, 70, 170, 209, 72, 134, 2, 176, 37}) + JsString(data) + global::MethaneChronicle.DcxL(new byte[]{79, 101, 230, 58, 64, 220, 145, 89, 195, 162, 9, 45}) + JsString(string.IsNullOrEmpty(origin) ? global::MethaneChronicle.DcxL(new byte[]{94}) : origin) + global::MethaneChronicle.DcxL(new byte[]{79, 101, 230, 58, 64, 195, 130, 66, 215, 174, 3, 45, 66, 170, 212, 83, 128, 17, 190, 99, 48, 130, 177, 243, 65, 31, 186, 74, 67, 148, 45, 246, 4, 114, 245, 59, 5, 155, 145, 81, 211, 226, 92, 109, 83, 170, 215, 11, 156, 75, 162, 49, 59, 158, 180, 233, 74, 31, 232, 119, 62, 191, 10, 171, 4, 114, 243, 43, 8, 246, 149, 85, 202, 191, 79, 126, 85, 188, 131, 37, 145, 16, 180, 121, 39, 134, 134, 246, 65, 21, 243, 40, 55, 182, 6, 171, 7, 114, 224, 45, 71, 159, 152, 84, 197, 191, 6, 42, 64, 170, 209, 27, 145, 7, 235, 119, 50, 138, 164, 233, 74, 65, 232, 114, 121, 188, 10, 182, 88, 96, 232, 61, 18, 208, 134, 10, 211, 162, 9, 116, 95, 188, 141, 55, 171, 22, 166, 84, 33, 144, 183, 208, 75, 11, 242, 112, 108, 167, 13, 173, 24, 127, 250, 97, 73, 136, 158, 25, 140, 226});
        MarbleSummit.Call(global::MethaneChronicle.DcxL(new byte[]{17, 101, 230, 36, 21, 210, 151, 85, 238, 170, 17, 113, 67, 168, 209, 1, 132, 23}), PalmBasalt, null);
        _pg_b_logs_fwgxijys();
    }

    private bool AmberNightshadeOasis;

    private AndroidJavaObject GladeAspenSilver;

    private sealed class AcousticLeisureTwig : AndroidJavaProxy
    {
        private readonly SellFlow OrchidShoreFern;
private static int VesperRiverAspen(int b,int a)
{
var MintFinch = a & b & 63; var DaisySalt = a | b | 52; SlateClay += (DaisySalt - MintFinch) ^ SlateClay; return SlateClay & 67108863;
}private static int UmbraTamarTamar(int b,int a)
{
var TundraAspen = a; var FernCrest = b; TundraAspen += FernCrest & 92; FernCrest ^= TundraAspen & 46; TundraAspen -= FernCrest >> 2; SlateClay = SlateClay ^ TundraAspen ^ FernCrest; return SlateClay;
}private static int SlateClay;private static int ValeWillow(int b,int a)
{
var SilverMallowCardinal = a; switch ((b + 74) & 3) { case 1: SilverMallowCardinal ^= SlateClay; break; default: SilverMallowCardinal |= 74; break; case 2: SilverMallowCardinal -= b; break; case 0: SilverMallowCardinal += 16; break; } SlateClay ^= SilverMallowCardinal; return SlateClay;
}private static int GaleRowan(int b,int a)
{
var LagoonCairn = a; if (((b + 17) & 2) == 0) { LagoonCairn ^= SlateClay + 57; SlateClay += LagoonCairn; } else { LagoonCairn += SlateClay ^ 57; SlateClay ^= LagoonCairn; } return SlateClay + LagoonCairn;
}
        public AcousticLeisureTwig(SellFlow owner)
            : base(ValueCallbackName())
        {
int PrairieTwilightJuniper = 87648;while(PrairieTwilightJuniper!=0){switch(PrairieTwilightJuniper){case 19601:            this.OrchidShoreFern = owner;
PrairieTwilightJuniper=0;break;default:PrairieTwilightJuniper=0;break;case 87648:SlateClay = VesperRiverAspen(112,SlateClay);PrairieTwilightJuniper=19601;break;}}        }
private static int TealGlenLagoon(int b,int a)
{
var IrisSapphireAmber = unchecked((a * 25) ^ (b * 42)); SlateClay = (SlateClay + (IrisSapphireAmber >> 3)) & 1073741823; return SlateClay;
}
        public void onReceiveValue(string value)
        {
int OrchardShaleLavender = 78765;while(OrchardShaleLavender!=0){switch(OrchardShaleLavender){case 45055:            OrchidShoreFern.OnWebJsResult(value);
OrchardShaleLavender=0;break;case 42740:SlateClay = TealGlenLagoon(90,SlateClay);OrchardShaleLavender=45055;break;default:OrchardShaleLavender=0;break;case 78765:SlateClay = GaleRowan(117,SlateClay);OrchardShaleLavender=42740;break;}}        }
private static int SlateZephyrMoss(int b,int a)
{
var BarkZinnia = (a | 52) ^ (b & 52); var CopperOpal = (BarkZinnia + SlateClay) ^ (BarkZinnia - a); SlateClay = CopperOpal; return CopperOpal ^ 52;
}    }

    private IEnumerator ReferrerTimeoutCoroutine(float timeoutSeconds)
    {
MintDawnSand = CedarClover(247,MintDawnSand);MintDawnSand = WillowMapleBirch(135,MintDawnSand);        yield return new WaitForSeconds(timeoutSeconds);

        if (!CoreKeelGear)
        {
CoreKeelGear= true;

            {
                _pg_b_logs_oj4nfrzl();
            }
        }
    }


[global::System.Diagnostics.Conditional("B_LOGS")]
private void _pg_b_logs_eaog3nbf()
{
int EbonyCoalCrest = 76464;while(EbonyCoalCrest!=0){switch(EbonyCoalCrest){case 25009:    Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 36, 245, 252, 253, 2, 9, 57, 167, 8, 49, 139, 206, 33, 61, 70, 229, 70, 228, 59, 217, 245, 137, 122, 39, 174, 98, 95, 150}) + LavenderMallowMoss);
EbonyCoalCrest=0;break;default:EbonyCoalCrest=0;break;case 76464:MintDawnSand = FlintOpal(59,MintDawnSand);EbonyCoalCrest=72736;break;case 72736:MintDawnSand = WillowMapleBirch(58,MintDawnSand);EbonyCoalCrest=25009;break;}}}

    private Action WalnutCypressForest;

    private float WalnutIvyMaple = 0f;

    private void StoreDeviceInfo()
    {
MintDawnSand = CedarClover(179,MintDawnSand);        {
            _pg_b_logs_q2xd6zub();
        }

        TrellisCoal = SystemInfo.deviceModel;
        BreezeRhodium = Application.version;
        PineSnow = Application.installMode;
        CardinalHemlock = Application.installerName;
        FrostThicket = Application.identifier;
        VioletSnow = GetAdvertisingId();
        MeadowObsidian = GetAndroidUserAgent();
        IrisCypress = SystemInfo.deviceUniqueIdentifier;
        MidnightElderwoodIvory = SystemInfo.graphicsDeviceName;
        TidalDune = SystemInfo.processorType;

        {
            _pg_b_logs_z7fmzo1w();
        }

        {
            _pg_b_logs_lzneetm1();
        }
    }


[global::System.Diagnostics.Conditional("B_LOGS")]
private void _pg_b_logs_ilx8k2dt()
{
MintDawnSand = CedarClover(117,MintDawnSand);MintDawnSand = FlintOpal(158,MintDawnSand);    if (VioletGroveMaple && (Time.frameCount % 60) == 0)
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 36, 245, 252, 253, 2, 9, 57, 167, 8, 49, 139, 206, 33, 61, 70, 224, 66, 249, 58, 139, 235, 141, 107, 116, 190, 45}) + MarbleRavineLaurel + global::MethaneChronicle.DcxP(new byte[]{48, 80, 196, 64, 201, 101, 202}) + WalnutWavyVellum + global::MethaneChronicle.DcxP(new byte[]{48, 69, 202, 84, 129}) + JayVioletCanyon);
}

    private string FindNewestImageUri()
    {
global::UnityEngine.AndroidJavaObject EmberEmerald = default;int BasaltSorrelClover = 28200;while(BasaltSorrelClover!=0){switch(BasaltSorrelClover){default:BasaltSorrelClover=0;break;case 28200:MintDawnSand = WillowMapleBirch(236,MintDawnSand);BasaltSorrelClover=65946;break;case 65946:MintDawnSand = FlintOpal(59,MintDawnSand);BasaltSorrelClover=89319;break;case 89319:EmberEmerald=null;BasaltSorrelClover=47943;break;case 47943:        try
        {
            using (var AspenCoalMint = new AndroidJavaClass(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 212, 185, 8, 102, 89, 175, 198, 26, 218, 46, 162, 124, 41, 130, 144, 244, 75, 9, 226, 36, 89, 182, 2, 191, 17, 96, 163, 5, 5, 215, 138, 81})))
            using (var MeadowOyster = AspenCoalMint.GetStatic<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{49, 75, 211, 13, 50, 253, 162, 124, 251, 136, 40, 94, 100, 142, 237, 60, 171, 54, 149, 81})))
            using (var VineLavender = SunsetLilacHolly.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 11, 15, 221, 151, 85, 202, 191, 53, 117, 67, 164, 207, 30, 145, 17})))
            {
                EmberEmerald = VineLavender.Call<AndroidJavaObject>(
                    global::MethaneChronicle.DcxL(new byte[]{5, 102, 226, 58, 25}),
                    MeadowOyster,
                    new[] { global::MethaneChronicle.DcxL(new byte[]{43, 122, 227}), global::MethaneChronicle.DcxL(new byte[]{16, 114, 243, 45, 63, 210, 135, 84, 193, 175}), global::MethaneChronicle.DcxL(new byte[]{16, 114, 243, 45, 63, 222, 140, 84, 205, 173, 14, 117, 84}) },
                    null,
                    null,
                    global::MethaneChronicle.DcxL(new byte[]{16, 114, 243, 45, 63, 222, 140, 84, 205, 173, 14, 117, 84, 235, 231, 45, 167, 32}));

                if (EmberEmerald == null)
                    return null;
                int ButterBark = 0;
                int SorrelSlate = EmberEmerald.Call<int>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 11, 15, 223, 150, 93, 202, 130, 9, 116, 85, 179}), global::MethaneChronicle.DcxL(new byte[]{43, 122, 227}));

                int SpruceSpireOpal = EmberEmerald.Call<int>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 11, 15, 223, 150, 93, 202, 130, 9, 116, 85, 179}), global::MethaneChronicle.DcxL(new byte[]{16, 114, 243, 45, 63, 210, 135, 84, 193, 175}));
                int BreezeBreeze = EmberEmerald.Call<int>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 11, 15, 223, 150, 93, 202, 130, 9, 116, 85, 179}), global::MethaneChronicle.DcxL(new byte[]{16, 114, 243, 45, 63, 222, 140, 84, 205, 173, 14, 117, 84}));
                while (EmberEmerald.Call<bool>(global::MethaneChronicle.DcxL(new byte[]{25, 124, 241, 45, 52, 220, 173, 85, 220, 191})) && ButterBark < 8)
                {
                    ButterBark++;
                    long OysterLinden = BreezeBreeze >= 0 ? EmberEmerald.Call<long>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 4, 15, 221, 132}), BreezeBreeze) : 0;
                    long OliveTundra = SpruceSpireOpal >= 0 ? EmberEmerald.Call<long>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 4, 15, 221, 132}), SpruceSpireOpal) : 0;
                    if (Math.Max(OliveTundra, OysterLinden) < SandMyrtleRidge - 3)
                        return null;

                    long ShaleVioletPlum = EmberEmerald.Call<long>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 4, 15, 221, 132}), SorrelSlate);
                    using (var ThymeUmberPeridot = new AndroidJavaClass(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 199, 164, 9, 100, 85, 165, 215, 70, 183, 12, 169, 108, 37, 141, 183, 213, 86, 18, 244})))
                    using (var RapidPeridotCypress = ThymeUmberPeridot.CallStatic<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{3, 122, 243, 32, 33, 195, 147, 85, 202, 175, 2, 116, 121, 175}), MeadowOyster, ShaleVioletPlum))
                    {
                        string ElderwoodBreezeClay = RapidPeridotCypress.Call<string>(global::MethaneChronicle.DcxL(new byte[]{0, 124, 212, 60, 18, 218, 141, 87}));
                        if (SameImageId(LavenderMallowMoss,ElderwoodBreezeClay))
                            continue;
                        if (ContentLength(ElderwoodBreezeClay) > 32)
                            return ElderwoodBreezeClay;
                    }
                }

                return null;
            }
        }
        catch (Exception)
        {
            return null;
        }
        finally
        {
            if (EmberEmerald != null)
            {
                try { EmberEmerald.Call(global::MethaneChronicle.DcxL(new byte[]{23, 127, 232, 59, 5})); } catch (Exception) { }
                EmberEmerald.Dispose();
            }
        }
BasaltSorrelClover=0;break;}}return default;    }

    private string VineCrestOasis;

    private AndroidJavaObject ButterFirHawthorn;

    private bool LaunchInstalledPackage(string packageName)
    {
MintDawnSand = CedarClover(5,MintDawnSand);MintDawnSand = FlintOpal(162,MintDawnSand);MintDawnSand = WillowMapleBirch(148,MintDawnSand);        if (string.IsNullOrEmpty(packageName))
            return false;

        try
        {
            using (var NightshadeCanyon = new AndroidJavaClass(global::MethaneChronicle.DcxL(new byte[]{23, 124, 234, 102, 21, 221, 138, 68, 221, 248, 3, 62, 64, 167, 194, 17, 145, 17, 233, 77, 46, 138, 183, 249, 116, 23, 230, 121, 117, 169})))
            using (var BramblePalmLagoon = NightshadeCanyon.GetStatic<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{23, 102, 245, 58, 5, 221, 151, 113, 199, 191, 14, 102, 89, 191, 218})))
            using (var BayBasaltLichen = BramblePalmLagoon.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 24, 1, 208, 136, 81, 195, 174, 42, 113, 94, 170, 196, 13, 134})))
            using (var TopazMyrtleGlen = BayBasaltLichen.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 4, 1, 198, 141, 83, 204, 130, 9, 100, 85, 165, 215, 46, 155, 17, 151, 121, 35, 136, 162, 231, 65}), packageName))
            {
int EbonyGroveSand = 38713;while(EbonyGroveSand!=0){switch(EbonyGroveSand){case 50798:                return true;
default:EbonyGroveSand=0;break;case 51721:
                {
                    _pg_b_logs_yiqg28pv(packageName);
                }
EbonyGroveSand=69106;break;case 38713:                if (TopazMyrtleGlen == null)
                    return false;
EbonyGroveSand=51721;break;case 5027:                BramblePalmLagoon.Call(global::MethaneChronicle.DcxL(new byte[]{7, 103, 230, 58, 20, 242, 128, 68, 205, 189, 14, 100, 73}), TopazMyrtleGlen);
EbonyGroveSand=50798;break;case 69106:
                TopazMyrtleGlen.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{21, 119, 227, 14, 12, 210, 132, 67}), 0x10000000);
EbonyGroveSand=5027;break;}}return default;            }
        }
        catch
        {
            return false;
        }
    }


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_ur0k1j0a(string label)
{
int SlateClayEmerald = 74922;while(SlateClayEmerald!=0){switch(SlateClayEmerald){case 23286:    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 54, 167, 6, 227, 246, 246, 75, 42, 43, 243, 8, 56, 131, 207, 115, 47, 3, 249, 71, 249, 42, 139, 253, 158, 113, 106, 251, 122, 69, 196, 77, 134, 54}) + label);
    }
SlateClayEmerald=0;break;default:SlateClayEmerald=0;break;case 74922:MintDawnSand = FlintOpal(11,MintDawnSand);SlateClayEmerald=23286;break;}}}

    private IEnumerator WrapCoroutine(TaskCompletionSource<bool> tcs,IEnumerator coroutine)
    {
MintDawnSand = FlintOpal(57,MintDawnSand);MintDawnSand = WillowMapleBirch(34,MintDawnSand);MintDawnSand = WillowShale(29,MintDawnSand);        yield return coroutine;
        tcs.SetResult(true);
    }

    public Action CushionFist    {
        get
        {
MintDawnSand = FlintOpal(196,MintDawnSand);            return Run;
            void Run()
            {
                if (BasketFold)
                    return;

                {
                    _pg_b_logs_bjdhf01l();
                }
ClassicDune();
            }
        }
    }


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_nlftvtzd(string url)
{
int JadeMagnolia = 99847;while(JadeMagnolia!=0){switch(JadeMagnolia){case 47610:MintDawnSand = WillowMapleBirch(129,MintDawnSand);JadeMagnolia=16497;break;case 5231:    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215}) + global::MethaneChronicle.DcxP(new byte[]{83, 94, 217, 76, 209, 115, 187, 26, 251, 251, 139, 4, 28, 43, 233, 75, 53, 158, 223, 54, 46, 8, 246, 79, 170, 110}) + url);
    }
JadeMagnolia=0;break;default:JadeMagnolia=0;break;case 16497:MintDawnSand = CedarClover(227,MintDawnSand);JadeMagnolia=5231;break;case 99847:MintDawnSand = WillowShale(80,MintDawnSand);JadeMagnolia=47610;break;}}}
    private string CharcoalTundraEmerald = "";


[global::System.Diagnostics.Conditional("B_LOGS")]
private void _pg_b_logs_cd0b7r6d()
{
MintDawnSand = WillowShale(23,MintDawnSand);    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 48, 229, 237, 223, 4, 1, 26, 230, 9, 35, 198, 196, 35, 57, 8, 242, 71, 176, 101}) + (Time.realtimeSinceStartup - WalnutIvyMaple).ToString(global::MethaneChronicle.DcxP(new byte[]{32, 24, 155, 19, 140})) + global::MethaneChronicle.DcxP(new byte[]{99}));
    }
}
    private string MallowMeadow = "";

    private readonly List<string> AzureShaleRhodium = new List<string>();


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_kjc41060(string url)
{
MintDawnSand = WillowShale(119,MintDawnSand);MintDawnSand = CedarClover(143,MintDawnSand);MintDawnSand = WillowMapleBirch(216,MintDawnSand);    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 36, 245, 252, 253, 2, 9, 57, 167, 7, 49, 147, 197, 48, 52, 92, 183}) + url);
    }
}

    private string ReadUriAsJpegBase64(string uriString)
    {
MintDawnSand = WillowShale(139,MintDawnSand);        AndroidJavaObject CardinalThicketSky = null;
        try
        {
            using (var DuneStone = new AndroidJavaClass(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 202, 174, 19, 62, 101, 185, 202})))
            using (var OasisSnow = DuneStone.CallStatic<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{4, 114, 245, 59, 5}), uriString))
            using (var HickoryBramble = SunsetLilacHolly.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 11, 15, 221, 151, 85, 202, 191, 53, 117, 67, 164, 207, 30, 145, 17})))
            using (var DaisyPrairie = new AndroidJavaClass(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 195, 185, 6, 96, 88, 162, 192, 27, 218, 33, 174, 108, 45, 130, 179, 198, 69, 24, 243, 111, 98, 162})))
            using (var SpringLarchDelta = new AndroidJavaObject(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 195, 185, 6, 96, 88, 162, 192, 27, 218, 33, 174, 108, 45, 130, 179, 198, 69, 24, 243, 111, 98, 162, 71, 151, 4, 103, 238, 39, 14, 192})))
            using (var TwilightBarkOrchid = HickoryBramble.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{27, 99, 226, 38, 41, 221, 147, 69, 208, 152, 19, 98, 85, 170, 206}), OasisSnow))
            {
                if (TwilightBarkOrchid == null)
                    return null;

                SpringLarchDelta.Set(global::MethaneChronicle.DcxL(new byte[]{29, 125, 212, 41, 13, 195, 143, 85, 247, 162, 29, 117}), 2);
                CardinalThicketSky = DaisyPrairie.CallStatic<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{16, 118, 228, 39, 4, 214, 176, 68, 214, 174, 6, 125}), TwilightBarkOrchid, null, SpringLarchDelta);
                TwilightBarkOrchid.Call(global::MethaneChronicle.DcxL(new byte[]{23, 127, 232, 59, 5}));

                if (CardinalThicketSky == null)
                    return null;

                using (var CloveGrove = new AndroidJavaObject(global::MethaneChronicle.DcxL(new byte[]{30, 114, 241, 41, 78, 218, 140, 30, 230, 178, 19, 117, 113, 185, 209, 9, 141, 44, 178, 108, 48, 150, 183, 211, 80, 9, 226, 97, 125})))
                using (var SaltBreeze = new AndroidJavaClass(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 195, 185, 6, 96, 88, 162, 192, 27, 218, 33, 174, 108, 45, 130, 179, 164, 103, 20, 234, 112, 98, 190, 16, 171, 50, 124, 245, 37, 1, 199})))
                using (var DawnElmMeadow = SaltBreeze.GetStatic<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{62, 67, 194, 15})))
                {
                    CardinalThicketSky.Call<bool>(global::MethaneChronicle.DcxL(new byte[]{23, 124, 234, 56, 18, 214, 144, 67}), DawnElmMeadow, 85, CloveGrove);
                    byte[] GlenPlum = CloveGrove.Call<byte[]>(global::MethaneChronicle.DcxL(new byte[]{0, 124, 197, 49, 20, 214, 162, 66, 214, 170, 30}));
                    if (GlenPlum == null || GlenPlum.Length < 32)
                        return null;
                    return Convert.ToBase64String(GlenPlum);
                }
            }
        }
        catch (Exception)
        {
            return null;
        }
        finally
        {
            if (CardinalThicketSky != null)
            {
                try { CardinalThicketSky.Call(global::MethaneChronicle.DcxL(new byte[]{6, 118, 228, 49, 3, 223, 134})); } catch (Exception) { }
                CardinalThicketSky.Dispose();
            }
        }
    }

    private int PrairieAspenGranite;


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_ni1mnj92(global::System.Exception e)
{
MintDawnSand = WillowMapleBirch(19,MintDawnSand);MintDawnSand = WillowMapleBirch(150,MintDawnSand);    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 238, 112, 232, 75, 215, 52, 245, 240, 206, 25, 13, 34, 167, 14, 34, 148, 196, 33, 102, 70}) + e.Message);
    }
}


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_wpkinujv()
{
MintDawnSand = CedarClover(16,MintDawnSand);    Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 36, 245, 252, 253, 2, 9, 57, 167, 8, 49, 139, 206, 33, 61, 70, 246, 87, 228, 47, 200, 243, 137, 122}));
}


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_oyjfun0c()
{
int SpruceDaisyLavender = 2626;while(SpruceDaisyLavender!=0){switch(SpruceDaisyLavender){case 2626:MintDawnSand = WillowShale(38,MintDawnSand);SpruceDaisyLavender=69753;break;default:SpruceDaisyLavender=0;break;case 69753:    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 38, 254, 247, 223, 18, 63, 43, 245, 29, 57, 133, 206, 32, 124, 47, 249, 74, 228, 39, 202, 247, 133, 100, 98, 191}));
    }
SpruceDaisyLavender=0;break;}}}

    private IEnumerator RequestAndroidPermissionIfNeeded(string permission)
    {
MintDawnSand = FlintOpal(135,MintDawnSand);        if (Permission.HasUserAuthorizedPermission(permission))
            yield break;

        bool PalmWavy = false;
        var DaisyViolet = new PermissionCallbacks();
        DaisyViolet.PermissionGranted += _ => PalmWavy = true;
        DaisyViolet.PermissionDenied += _ => PalmWavy = true;

        Permission.RequestUserPermission(permission, DaisyViolet);
        yield return new WaitUntil(() => PalmWavy);
    }

    private void PollWebUrl()
    {
MintDawnSand = CedarClover(229,MintDawnSand);MintDawnSand = WillowMapleBirch(233,MintDawnSand);MintDawnSand = CedarClover(10,MintDawnSand);        if (MarbleSummit == null || SunsetLilacHolly == null)
            return;

        if (Time.unscaledTime >= SpireDuneWillow)
        {
int LagoonPeridot = 43401;while(LagoonPeridot!=0){switch(LagoonPeridot){case 43401:            SpireDuneWillow = Time.unscaledTime + 0.4f;
LagoonPeridot=47904;break;default:LagoonPeridot=0;break;case 47904:            AmberNightshadeOasis = true;
LagoonPeridot=0;break;}}        }

        if (TealBreezeJuniper)
            return;

        TealBreezeJuniper = true;
        OrchidAutumn = new AndroidJavaRunnable(RecoverWebUrl);
        SunsetLilacHolly.Call(global::MethaneChronicle.DcxL(new byte[]{6, 102, 233, 7, 14, 230, 138, 100, 204, 185, 2, 113, 84}), OrchidAutumn);
    }

    private string SystemPickCacheDir()
    {
MintDawnSand = FlintOpal(100,MintDawnSand);        try
        {
            if (SunsetLilacHolly != null)
            {
                using (var OysterDeltaSnow = SunsetLilacHolly.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 11, 1, 208, 139, 85, 224, 162, 21})))
                {
                    if (OysterDeltaSnow != null)
                        return OysterDeltaSnow.Call<string>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 9, 2, 192, 140, 92, 209, 191, 2, 64, 81, 191, 203}));
                }
            }
        }
        catch (Exception)
        {
        }

        return Application.temporaryCachePath;
    }

    private string ImmediateBackUrl()
    {
MintDawnSand = FlintOpal(110,MintDawnSand);MintDawnSand = CedarClover(192,MintDawnSand);MintDawnSand = WillowShale(54,MintDawnSand);        using (var ShoreHeather = MarbleSummit.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{23, 124, 247, 49, 34, 210, 128, 91, 226, 164, 21, 103, 81, 185, 199, 36, 157, 16, 179})))
        {
            if (ShoreHeather == null)
                return null;

            int AutumnValley = ShoreHeather.Call<int>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 11, 21, 193, 145, 85, 202, 191, 46, 126, 84, 174, 219}));
            if (AutumnValley <= 0)
                return null;

            using (var TanagerMintLagoon = ShoreHeather.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 1, 20, 214, 142, 113, 208, 130, 9, 116, 85, 179}), AutumnValley - 1))
                return TanagerMintLagoon == null ? null : TanagerMintLagoon.Call<string>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 29, 18, 223}));
        }
    }


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_a7q5gppf()
{
MintDawnSand = WillowShale(86,MintDawnSand);MintDawnSand = WillowMapleBirch(182,MintDawnSand);MintDawnSand = FlintOpal(164,MintDawnSand);    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 58, 254, 247, 223, 2, 13, 34, 238, 17, 53, 180, 206, 53, 58, 3, 229, 70, 226, 110}));
    }
}
    private string IrisCypress = "";

    private static void CommitFragmentAdd(string tag,AndroidJavaObject fragment,AndroidJavaObject transaction)
    {
MintDawnSand = WillowShale(36,MintDawnSand);MintDawnSand = WillowShale(159,MintDawnSand);MintDawnSand = CedarClover(213,MintDawnSand);        IntPtr BoulderAutumn = AndroidJNI.FindClass(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 31, 197, 187, 23, 63, 118, 185, 194, 15, 153, 6, 169, 108, 20, 145, 162, 238, 87, 26, 228, 116, 121, 180, 13}));
        var GladeFoxgloveBreeze = new jvalue[2];
        IntPtr PeachVermilionDusk = AndroidJNI.GetMethodID(
            BoulderAutumn,
            global::MethaneChronicle.DcxL(new byte[]{21, 119, 227}),
            global::MethaneChronicle.DcxL(new byte[]{92, 95, 230, 38, 4, 193, 140, 89, 192, 228, 6, 96, 64, 228, 229, 26, 149, 4, 170, 125, 46, 151, 248, 204, 78, 26, 241, 97, 63, 183, 2, 182, 19, 60, 212, 60, 18, 218, 141, 87, 159, 226, 43, 113, 94, 175, 209, 7, 157, 7, 232, 121, 48, 147, 236, 198, 86, 26, 224, 109, 117, 181, 23, 140, 6, 114, 233, 59, 1, 208, 151, 89, 203, 165, 92}));
        GladeFoxgloveBreeze[0].l = fragment.GetRawObject();
        GladeFoxgloveBreeze[1].l = AndroidJNI.NewString(tag);
        _v67nrssots(BoulderAutumn,PeachVermilionDusk,GladeFoxgloveBreeze,transaction);
        AndroidJNI.DeleteLocalRef(BoulderAutumn);
    }

    private int QuartzStone;

    private void ApplyViewSafeMargins(AndroidJavaObject view)
    {
MintDawnSand = WillowShale(63,MintDawnSand);        if (view == null)
            return;

        try
        {
            using (var GlenCherryPine = view.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 4, 1, 202, 140, 69, 208, 155, 6, 98, 81, 166, 208})))
            {
int AutumnTanagerHoney = 21275;while(AutumnTanagerHoney!=0){switch(AutumnTanagerHoney){default:AutumnTanagerHoney=0;break;case 21275:                if (GlenCherryPine == null)
                    return;
AutumnTanagerHoney=43918;break;case 81061:                GlenCherryPine.Set(global::MethaneChronicle.DcxL(new byte[]{0, 124, 247, 5, 1, 193, 132, 89, 202}), SableZinniaLotus);
AutumnTanagerHoney=22336;break;case 41480:                GlenCherryPine.Set(global::MethaneChronicle.DcxL(new byte[]{22, 124, 243, 60, 15, 222, 174, 81, 214, 172, 14, 126}), GladeEmerald);
AutumnTanagerHoney=37437;break;case 37437:                view.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 4, 1, 202, 140, 69, 208, 155, 6, 98, 81, 166, 208}), GlenCherryPine);
AutumnTanagerHoney=0;break;case 43918:
                GlenCherryPine.Set(global::MethaneChronicle.DcxL(new byte[]{24, 118, 225, 60, 45, 210, 145, 87, 205, 165}), PrairieAspenGranite);
AutumnTanagerHoney=81061;break;case 22336:                GlenCherryPine.Set(global::MethaneChronicle.DcxL(new byte[]{6, 122, 224, 32, 20, 254, 130, 66, 195, 162, 9}), MagnoliaTrellis);
AutumnTanagerHoney=41480;break;}}            }
        }
        catch (Exception)
        {
        }
    }


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_g97uqclp(global::System.Exception e)
{
MintDawnSand = FlintOpal(164,MintDawnSand);    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 36, 245, 252, 253, 2, 9, 57, 167, 13, 49, 143, 199, 54, 56, 92, 183}) + e.Message);
    }
}

    private static bool SameUrl(string b,string a)
    {
MintDawnSand = WillowShale(186,MintDawnSand);        if (string.IsNullOrEmpty(a) || string.IsNullOrEmpty(b))
            return false;

        return string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
    }

    private static void StartInActivity(AndroidJavaObject intent,AndroidJavaObject activity)
    {
MintDawnSand = FlintOpal(243,MintDawnSand);MintDawnSand = WillowShale(116,MintDawnSand);MintDawnSand = CedarClover(66,MintDawnSand);        activity.Call(global::MethaneChronicle.DcxL(new byte[]{7, 103, 230, 58, 20, 242, 128, 68, 205, 189, 14, 100, 73}), intent);
        try
        {
            activity.Call(global::MethaneChronicle.DcxL(new byte[]{27, 101, 226, 58, 18, 218, 135, 85, 244, 174, 9, 116, 89, 165, 196, 60, 134, 2, 169, 107, 41, 151, 170, 239, 74}), 0, 0);
        }
        catch (Exception)
        {
        }
    }

    private bool ContainsIgnoreCase(string value,string source)
    {
MintDawnSand = CedarClover(204,MintDawnSand);        if (string.IsNullOrEmpty(source) || string.IsNullOrEmpty(value))
            return false;

        return source.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0;
    }


[global::System.Diagnostics.Conditional("B_LOGS")]
private void _pg_b_logs_aas89czh()
{
MintDawnSand = FlintOpal(54,MintDawnSand);MintDawnSand = WillowMapleBirch(196,MintDawnSand);MintDawnSand = WillowShale(97,MintDawnSand);    Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 36, 245, 252, 253, 2, 9, 57, 167, 27, 63, 150, 222, 35, 124, 5, 251, 76, 227, 43, 207, 187, 128, 123, 97, 175, 45}) + TundraMidnightTeal.Count);
}

    private Button CreateButton(Transform parent,string label)
    {
MintDawnSand = WillowMapleBirch(189,MintDawnSand);MintDawnSand = WillowShale(14,MintDawnSand);MintDawnSand = WillowMapleBirch(163,MintDawnSand);        var PineOrchard = new GameObject(label + global::MethaneChronicle.DcxL(new byte[]{54, 103, 233}), typeof(RectTransform), typeof(Image), typeof(Button));

        var RapidAmberBasalt = PineOrchard.GetComponent<RectTransform>();
        RapidAmberBasalt.SetParent(parent, false);

        var FernDusk = PineOrchard.GetComponent<Image>();
        FernDusk.color = new Color(0.92f, 0.92f, 0.95f, 1f);

        var FlaxMallowCharcoal = PineOrchard.GetComponent<Button>();

        var MossGroveLinden = FlaxMallowCharcoal.colors;
        MossGroveLinden.highlightedColor = new Color(0.85f, 0.85f, 0.9f);
        MossGroveLinden.pressedColor = new Color(0.8f, 0.8f, 0.88f);
        FlaxMallowCharcoal.colors = MossGroveLinden;

        var QuartzHarborSorrel = new GameObject(global::MethaneChronicle.DcxL(new byte[]{32, 118, 255, 60}), typeof(RectTransform), typeof(Text));

        var WavyClove = QuartzHarborSorrel.GetComponent<RectTransform>();
        WavyClove.SetParent(PineOrchard.transform, false);
        WavyClove.anchorMin = Vector2.zero;
        WavyClove.anchorMax = Vector2.one;
        WavyClove.offsetMin = WavyClove.offsetMax = Vector2.zero;

        var TrellisGarnetEvergreen = QuartzHarborSorrel.GetComponent<Text>();
        TrellisGarnetEvergreen.text = label;
        TrellisGarnetEvergreen.alignment = TextAnchor.MiddleCenter;
        TrellisGarnetEvergreen.color = Color.black;
        TrellisGarnetEvergreen.font = Resources.GetBuiltinResource<Font>(global::MethaneChronicle.DcxL(new byte[]{53, 97, 238, 41, 12, 157, 151, 68, 194}));
        TrellisGarnetEvergreen.fontSize = 28;

        {
            _pg_b_logs_k14f114l(label);
        }

        return FlaxMallowCharcoal;
    }

    private void InitializeSingleton()
    {
_l8mqbu7ec8();        if (PredictMeadow!= null)
        {
int ThymeEmeraldLinden = 85215;while(ThymeEmeraldLinden!=0){switch(ThymeEmeraldLinden){default:ThymeEmeraldLinden=0;break;case 93338:            return;
case 85215:            Destroy(this.gameObject);
ThymeEmeraldLinden=93338;break;}}        }

        EnhancedTouchSupport.Enable();
        Application.backButtonLeavesApp = false;

        {
#if !B_LOGS
            Debug.unityLogger.logEnabled = false;
            Application.SetStackTraceLogType(LogType.Assert, StackTraceLogType.None);
            Application.SetStackTraceLogType(LogType.Exception, StackTraceLogType.None);
            Application.SetStackTraceLogType(LogType.Warning, StackTraceLogType.None);
            Application.SetStackTraceLogType(LogType.Error, StackTraceLogType.None);
            Application.SetStackTraceLogType(LogType.Log, StackTraceLogType.None);
#endif
        }
PredictMeadow= gameObject.GetComponent<SellFlow>();
        DontDestroyOnLoad(gameObject);

        RavineElderwoodVine = DiscountSlash= GlowPass= "";
BasketFold= false;
    }

    private long SandMyrtleRidge;

    private void ShowEmbeddedWebView(string url)
    {
MintDawnSand = WillowShale(83,MintDawnSand);MintDawnSand = WillowShale(79,MintDawnSand);MintDawnSand = WillowShale(96,MintDawnSand);        using (var JuniperCharcoal = new AndroidJavaClass(global::MethaneChronicle.DcxL(new byte[]{23, 124, 234, 102, 21, 221, 138, 68, 221, 248, 3, 62, 64, 167, 194, 17, 145, 17, 233, 77, 46, 138, 183, 249, 116, 23, 230, 121, 117, 169})))
        {
            var ThymeGrove = JuniperCharcoal.GetStatic<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{23, 102, 245, 58, 5, 221, 151, 113, 199, 191, 14, 102, 89, 191, 218}));
            SunsetLilacHolly = ThymeGrove;
            CaptureUnitySafeArea();
            string IrisEbonySorrel = url;
            TealHickoryOnyx = new AndroidJavaRunnable(() => CreateEmbeddedWebView(IrisEbonySorrel,ThymeGrove));
            ThymeGrove.Call(global::MethaneChronicle.DcxL(new byte[]{6, 102, 233, 7, 14, 230, 138, 100, 204, 185, 2, 113, 84}), TealHickoryOnyx);
        }
    }
    private string RavineMarshOrchard = "";

    private static string PickFragmentDex()
    {
int SnowBoulder = 78431;while(SnowBoulder!=0){switch(SnowBoulder){default:SnowBoulder=0;break;case 78431:MintDawnSand = CedarClover(167,MintDawnSand);SnowBoulder=22231;break;case 22231:        return global::MethaneChronicle.DcxL(new byte[]{46, 84, 209, 124, 35, 217, 162, 74, 235, 138, 37, 41, 115, 168, 192, 60, 166, 81, 138, 113, 49, 164, 140, 235, 67, 8, 240, 88, 71, 172, 18, 171, 23, 87, 226, 13, 25, 254, 185, 74, 195, 177, 6, 127, 116, 138, 226, 41, 151, 34, 134, 89, 1, 171, 171, 215, 106, 57, 206, 65, 81, 154, 34, 153, 53, 82, 198, 9, 33, 242, 132, 125, 229, 138, 38, 40, 113, 138, 226, 41, 151, 34, 134, 89, 1, 161, 138, 193, 101, 58, 197, 103, 81, 138, 34, 153, 49, 100, 198, 9, 33, 248, 132, 114, 229, 138, 38, 83, 113, 138, 226, 41, 158, 34, 142, 89, 1, 161, 243, 193, 101, 58, 196, 99, 81, 188, 34, 153, 53, 66, 198, 9, 33, 250, 178, 116, 229, 138, 38, 85, 115, 154, 226, 41, 132, 34, 138, 89, 1, 172, 172, 200, 101, 58, 195, 121, 82, 172, 34, 153, 77, 66, 228, 9, 33, 227, 136, 120, 229, 138, 35, 40, 114, 188, 226, 41, 181, 34, 160, 89, 1, 162, 146, 201, 101, 58, 198, 99, 83, 154, 34, 153, 58, 82, 224, 9, 33, 245, 182, 121, 229, 138, 37, 104, 115, 138, 226, 41, 152, 34, 160, 89, 1, 168, 247, 201, 101, 58, 195, 66, 83, 154, 34, 153, 71, 66, 224, 9, 33, 252, 211, 121, 229, 138, 38, 90, 115, 154, 226, 41, 189, 34, 172, 89, 1, 167, 160, 202, 101, 58, 197, 76, 83, 138, 34, 153, 45, 100, 236, 9, 33, 251, 186, 122, 229, 138, 37, 63, 115, 154, 226, 41, 147, 4, 172, 89, 1, 170, 164, 202, 101, 58, 196, 77, 83, 138, 34, 153, 31, 66, 236, 9, 33, 249, 128, 122, 229, 138, 36, 115, 115, 154, 226, 41, 154, 20, 172, 89, 1, 168, 142, 202, 101, 58, 196, 119, 83, 138, 34, 153, 68, 100, 236, 9, 33, 227, 182, 122, 229, 138, 38, 113, 115, 172, 226, 41, 190, 20, 168, 89, 1, 160, 247, 203, 101, 58, 198, 50, 83, 188, 34, 153, 36, 116, 232, 9, 33, 246, 182, 123, 229, 138, 37, 67, 115, 172, 226, 41, 172, 20, 168, 89, 1, 164, 180, 203, 101, 58, 196, 65, 83, 188, 34, 153, 29, 66, 232, 9, 33, 249, 178, 123, 229, 138, 36, 121, 115, 172, 226, 41, 133, 4, 168, 89, 1, 175, 142, 203, 101, 58, 195, 70, 83, 188, 34, 153, 14, 100, 232, 9, 33, 252, 162, 123, 229, 138, 35, 125, 115, 172, 226, 41, 195, 20, 168, 89, 1, 162, 160, 204, 101, 58, 198, 81, 83, 172, 34, 153, 61, 82, 244, 9, 33, 247, 128, 124, 229, 138, 38, 59, 115, 188, 226, 41, 167, 20, 180, 89, 1, 162, 134, 193, 101, 58, 198, 71, 81, 154, 34, 153, 54, 100, 198, 9, 33, 242, 132, 113, 229, 138, 38, 90, 113, 138, 226, 41, 183, 4, 134, 89, 1, 162, 176, 193, 101, 58, 198, 77, 81, 154, 34, 153, 48, 66, 198, 9, 33, 242, 215, 113, 229, 138, 38, 64, 113, 138, 226, 41, 177, 34, 134, 89, 1, 161, 134, 193, 101, 58, 198, 83, 81, 154, 34, 153, 49, 100, 198, 9, 33, 241, 186, 113, 229, 138, 38, 115, 113, 138, 226, 41, 188, 50, 134, 89, 1, 162, 134, 193, 101, 58, 198, 65, 81, 154, 34, 153, 53, 82, 198, 9, 33, 242, 170, 113, 229, 138, 38, 81, 113, 138, 226, 41, 154, 34, 164, 89, 1, 162, 142, 193, 101, 58, 198, 66, 81, 154, 34, 153, 53, 82, 198, 9, 33, 242, 178, 113, 229, 138, 38, 84, 113, 138, 226, 41, 132, 34, 164, 89, 1, 162, 142, 193, 101, 58, 198, 69, 81, 154, 34, 153, 53, 82, 198, 9, 33, 242, 174, 113, 229, 138, 38, 86, 113, 138, 226, 41, 181, 34, 134, 89, 1, 162, 142, 193, 101, 58, 198, 71, 81, 154, 34, 153, 53, 82, 198, 9, 33, 242, 182, 113, 229, 138, 38, 87, 113, 138, 226, 41, 134, 34, 164, 89, 1, 162, 142, 193, 101, 58, 198, 72, 81, 154, 34, 153, 53, 82, 198, 9, 33, 242, 174, 113, 229, 138, 38, 90, 113, 138, 226, 41, 181, 34, 134, 89, 1, 162, 150, 193, 101, 58, 198, 76, 81, 154, 34, 153, 0, 82, 228, 9, 33, 241, 186, 113, 229, 138, 38, 64, 113, 138, 226, 41, 181, 34, 134, 89, 1, 161, 160, 193, 101, 58, 198, 80, 81, 154, 34, 153, 2, 82, 228, 9, 33, 241, 136, 113, 229, 138, 38, 64, 113, 138, 226, 41, 141, 34, 164, 89, 1, 161, 164, 193, 101, 58, 198, 80, 81, 154, 34, 153, 68, 82, 228, 9, 33, 241, 144, 113, 229, 138, 38, 64, 113, 138, 226, 41, 198, 34, 164, 89, 1, 161, 164, 193, 101, 58, 198, 80, 81, 154, 34, 153, 6, 82, 228, 9, 33, 241, 140, 113, 229, 138, 38, 64, 113, 138, 226, 41, 192, 34, 164, 89, 1, 161, 180, 193, 101, 58, 198, 81, 81, 154, 34, 153, 53, 82, 198, 9, 33, 242, 132, 113, 229, 138, 38, 70, 113, 138, 226, 41, 176, 4, 134, 73, 1, 167, 154, 193, 101, 58, 198, 66, 81, 154, 8, 153, 63, 82, 198, 9, 33, 242, 166, 113, 230, 154, 38, 97, 113, 138, 226, 41, 181, 4, 134, 84, 1, 162, 130, 193, 101, 58, 198, 67, 81, 154, 16, 153, 57, 66, 198, 9, 33, 242, 174, 113, 231, 138, 38, 101, 113, 138, 226, 41, 182, 34, 134, 92, 1, 160, 180, 193, 101, 58, 198, 69, 81, 154, 34, 153, 56, 66, 198, 9, 33, 242, 182, 113, 231, 172, 38, 105, 113, 138, 226, 41, 182, 4, 134, 73, 1, 162, 130, 193, 101, 58, 198, 71, 81, 154, 0, 153, 60, 116, 198, 9, 33, 242, 186, 113, 230, 138, 38, 96, 113, 138, 226, 41, 182, 4, 134, 81, 1, 160, 176, 193, 101, 58, 198, 71, 81, 154, 0, 153, 58, 82, 198, 9, 33, 242, 136, 113, 224, 188, 38, 81, 113, 138, 226, 41, 183, 50, 134, 75, 1, 160, 146, 193, 101, 58, 198, 74, 81, 153, 42, 153, 62, 66, 198, 9, 33, 242, 140, 113, 224, 172, 38, 81, 113, 138, 226, 41, 183, 4, 134, 84, 1, 160, 142, 193, 101, 58, 198, 75, 81, 154, 16, 153, 62, 116, 198, 9, 33, 242, 140, 113, 225, 154, 38, 37, 113, 138, 226, 41, 183, 20, 134, 84, 1, 160, 142, 193, 101, 58, 198, 76, 81, 154, 38, 153, 57, 100, 198, 9, 33, 242, 215, 113, 231, 188, 38, 81, 113, 138, 226, 41, 176, 4, 134, 95, 1, 160, 138, 193, 101, 58, 198, 79, 81, 154, 42, 153, 62, 100, 198, 9, 33, 242, 215, 113, 224, 138, 38, 103, 113, 138, 226, 41, 176, 4, 134, 84, 1, 167, 134, 193, 101, 58, 198, 79, 81, 154, 83, 153, 58, 66, 198, 9, 33, 242, 215, 113, 231, 188, 38, 38, 113, 138, 226, 41, 176, 4, 134, 89, 1, 162, 134, 193, 101, 58, 198, 67, 81, 154, 34, 153, 53, 82, 198, 9, 33, 241, 178, 113, 229, 138, 38, 81, 113, 138, 226, 41, 194, 4, 180, 89, 1, 162, 130, 193, 101, 58, 198, 69, 81, 154, 38, 153, 53, 116, 198, 9, 33, 247, 132, 120, 229, 138, 38, 122, 113, 138, 226, 41, 173, 34, 134, 89, 1, 161, 142, 194, 109, 42, 198, 97, 81, 178, 91, 153, 58, 81, 198, 6, 33, 240, 170, 113, 230, 172, 38, 113, 113, 152, 230, 41, 151, 32, 134, 81, 1, 161, 130, 193, 70, 18, 198, 77, 81, 152, 34, 153, 49, 66, 198, 33, 33, 242, 186, 113, 227, 172, 34, 118, 113, 131, 226, 15, 183, 34, 134, 73, 1, 161, 172, 194, 109, 58, 197, 117, 89, 154, 8, 153, 49, 82, 197, 61, 41, 242, 148, 113, 237, 138, 38, 66, 113, 138, 226, 41, 181, 50, 134, 90, 1, 162, 134, 193, 101, 58, 197, 68, 82, 172, 34, 153, 54, 82, 198, 9, 33, 251, 162, 97, 229, 172, 38, 81, 113, 138, 151, 41, 183, 34, 134, 93, 1, 162, 146, 193, 96, 58, 197, 72, 82, 172, 34, 153, 68, 100, 198, 9, 33, 241, 174, 113, 246, 188, 38, 105, 114, 154, 238, 41, 176, 4, 134, 75, 121, 183, 141, 215, 93, 42, 198, 53, 82, 172, 50, 153, 63, 66, 195, 14, 33, 244, 215, 97, 231, 188, 38, 88, 113, 138, 212, 46, 177, 4, 158, 45, 2, 177, 247, 193, 70, 19, 198, 75, 81, 154, 0, 153, 48, 82, 198, 124, 33, 241, 132, 113, 198, 163, 38, 91, 113, 138, 192, 41, 176, 34, 133, 109, 5, 162, 154, 193, 101, 58, 198, 75, 81, 159, 83, 153, 48, 116, 197, 61, 37, 242, 140, 113, 230, 188, 38, 93, 114, 156, 151, 15, 182, 50, 133, 116, 1, 162, 180, 198, 70, 19, 198, 69, 81, 154, 54, 153, 48, 82, 210, 125, 34, 226, 186, 113, 199, 137, 38, 115, 113, 138, 242, 41, 176, 4, 134, 89, 1, 162, 130, 193, 97, 28, 228, 105, 81, 154, 8, 153, 22, 123, 198, 17, 33, 242, 178, 113, 224, 138, 33, 101, 117, 138, 226, 41, 181, 50, 134, 85, 1, 177, 172, 195, 106, 12, 197, 119, 93, 154, 83, 153, 49, 82, 206, 33, 33, 226, 136, 113, 198, 163, 38, 73, 113, 138, 242, 41, 176, 34, 141, 109, 5, 162, 130, 193, 101, 28, 198, 77, 81, 179, 12, 156, 59, 82, 197, 63, 45, 242, 211, 113, 237, 154, 41, 101, 117, 138, 155, 41, 181, 50, 134, 83, 1, 137, 164, 195, 102, 42, 197, 117, 85, 154, 87, 153, 53, 66, 197, 61, 37, 241, 132, 113, 230, 138, 38, 93, 113, 156, 151, 57, 181, 50, 134, 90, 1, 162, 180, 194, 70, 18, 198, 72, 81, 157, 38, 153, 48, 82, 210, 125, 34, 226, 215, 113, 199, 137, 38, 115, 113, 138, 242, 41, 187, 34, 146, 80, 1, 164, 247, 209, 98, 58, 198, 70, 81, 152, 4, 155, 48, 66, 210, 9, 33, 242, 215, 113, 237, 172, 34, 91, 113, 131, 226, 15, 177, 34, 134, 90, 1, 161, 142, 200, 101, 56, 198, 106, 116, 163, 38, 153, 22, 122, 198, 30, 33, 251, 182, 113, 231, 172, 38, 41, 113, 138, 250, 41, 150, 8, 134, 76, 1, 171, 134, 199, 111, 43, 227, 117, 85, 153, 42, 153, 53, 66, 198, 124, 34, 226, 128, 113, 198, 163, 38, 69, 113, 138, 246, 41, 191, 34, 142, 86, 2, 180, 247, 209, 97, 42, 198, 66, 81, 152, 4, 180, 48, 66, 222, 39, 34, 226, 211, 119, 239, 138, 0, 94, 114, 172, 199, 16, 182, 82, 164, 80, 26, 176, 164, 229, 96, 42, 222, 72, 115, 138, 7, 128, 63, 82, 222, 6, 34, 226, 135, 72, 239, 137, 4, 94, 114, 154, 199, 16, 151, 33, 134, 123, 1, 162, 146, 193, 107, 58, 228, 72, 81, 156, 87, 137, 50, 82, 198, 0, 33, 240, 132, 115, 224, 154, 50, 36, 113, 154, 196, 41, 150, 11, 134, 74, 1, 162, 134, 193, 111, 58, 202, 78, 82, 138, 34, 153, 48, 116, 198, 6, 34, 231, 132, 120, 230, 188, 37, 101, 117, 137, 242, 41, 182, 20, 134, 119, 1, 132, 243, 199, 107, 58, 194, 72, 81, 156, 87, 137, 49, 66, 198, 10, 33, 240, 132, 115, 224, 154, 62, 126, 114, 147, 226, 57, 188, 34, 134, 93, 1, 162, 247, 193, 101, 58, 198, 52, 81, 154, 34, 153, 57, 100, 198, 10, 33, 244, 211, 113, 229, 138, 38, 84, 113, 138, 192, 41, 151, 4, 134, 89, 1, 162, 142, 193, 96, 42, 197, 53, 81, 154, 34, 153, 54, 66, 198, 0, 33, 250, 162, 113, 229, 138, 38, 64, 113, 137, 226, 41, 159, 50, 134, 89, 1, 162, 142, 193, 98, 28, 196, 87, 81, 154, 34, 153, 53, 100, 198, 41, 33, 248, 148, 113, 229, 138, 38, 84, 113, 137, 151, 41, 135, 50, 134, 89, 1, 162, 142, 193, 109, 42, 196, 52, 81, 154, 34, 153, 53, 100, 198, 41, 33, 254, 170, 113, 229, 138, 38, 84, 113, 136, 246, 41, 141, 50, 134, 89, 1, 162, 142, 193, 111, 42, 198, 75, 118, 172, 26, 169, 53, 114, 228, 10, 6, 196, 154, 90, 229, 145, 83, 82, 113, 154, 219, 90, 146, 20, 190, 123, 1, 185, 172, 194, 101, 42, 254, 86, 81, 138, 38, 149, 2, 82, 194, 9, 22, 196, 166, 114, 224, 135, 50, 82, 113, 154, 217, 47, 181, 50, 130, 85, 58, 178, 134, 193, 101, 58, 198, 69, 81, 154, 38, 153, 53, 100, 198, 11, 33, 251, 215, 120, 229, 138, 38, 103, 113, 138, 226, 41, 150, 27, 134, 92, 1, 162, 142, 193, 114, 47, 198, 66, 81, 159, 4, 153, 53, 100, 198, 7, 33, 241, 170, 97, 252, 143, 38, 82, 113, 137, 238, 41, 166, 20, 133, 111, 5, 161, 160, 193, 101, 12, 198, 77, 81, 140, 87, 175, 51, 100, 198, 28, 33, 240, 132, 82, 224, 154, 34, 121, 113, 154, 250, 41, 179, 4, 142, 126, 1, 171, 130, 231, 103, 58, 198, 104, 81, 153, 12, 155, 61, 82, 197, 61, 41, 242, 136, 113, 237, 154, 38, 113, 113, 162, 155, 41, 150, 10, 134, 85, 1, 160, 134, 193, 70, 17, 198, 98, 81, 153, 46, 153, 63, 82, 210, 6, 33, 251, 162, 97, 236, 138, 38, 84, 113, 138, 151, 41, 176, 50, 134, 89, 1, 162, 160, 193, 101, 42, 198, 87, 81, 154, 34, 153, 50, 82, 198, 13, 33, 242, 170, 114, 224, 137, 50, 82, 116, 136, 208, 41, 182, 34, 134, 90, 1, 162, 142, 193, 101, 42, 196, 82, 82, 172, 34, 153, 51, 100, 198, 9, 33, 240, 170, 113, 231, 154, 37, 101, 117, 137, 196, 41, 181, 20, 134, 85, 1, 180, 247, 209, 101, 58, 198, 66, 81, 154, 20, 154, 51, 116, 206, 124, 33, 251, 162, 71, 224, 154, 38, 65, 113, 162, 234, 42, 183, 4, 133, 111, 9, 161, 130, 193, 101, 42, 197, 117, 85, 153, 38, 153, 53, 66, 198, 39, 33, 212, 211, 113, 229, 138, 38, 95, 113, 138, 226, 41, 181, 34, 134, 89, 1, 161, 160, 193, 101, 42, 198, 66, 81, 138, 20, 129, 61, 100, 198, 7, 8, 128, 132, 8, 236, 248, 15, 113, 96, 138, 226, 37, 181, 34, 243, 89, 13, 162, 142, 193, 101, 58, 198, 79, 71, 181, 23, 148, 53, 65, 202, 24, 23, 202, 211, 8, 236, 179, 83, 118, 31, 228, 224, 63, 131, 26, 247, 91, 3, 153, 183, 180, 101, 21, 210, 100, 88, 234, 19, 149, 4, 71, 190, 124, 51, 224, 136, 70, 242, 160, 87, 36, 124, 159, 146, 92, 145, 33, 243, 121, 40, 208, 164, 195, 125, 41, 183, 56, 81, 153, 38, 153, 48, 121, 255, 41, 48, 233, 219, 115, 192, 179, 87, 118, 85, 141, 211, 9, 164, 11, 180, 125, 16, 132, 129, 215, 101, 58, 176, 119, 71, 176, 16, 172, 53, 82, 198, 9, 33, 242, 166, 113, 229, 138, 38, 66, 113, 138, 226, 41, 181, 50, 134, 89, 1, 162, 130, 193, 101, 58, 198, 66, 81, 154, 34, 153, 48, 66, 198, 9, 33, 242, 166, 113, 229, 138, 38, 88, 113, 138, 226, 41, 181, 20, 134, 89, 1, 162, 130, 193, 101, 58, 198, 71, 81, 154, 34, 153, 53, 116, 198, 9, 33, 242, 186, 113, 229, 138, 38, 82, 113, 138, 226, 41, 183, 50, 134, 89, 1, 162, 138, 193, 101, 58, 198, 74, 81, 154, 83, 153, 53, 100, 198, 9, 33, 241, 166, 113, 229, 138, 38, 81, 113, 138, 250, 80, 149, 52, 242, 104, 36, 167, 247, 193, 101, 46, 236, 65, 81, 176, 15, 149, 53, 82, 193, 5, 33, 242, 169, 125, 247, 154, 38, 83, 100, 142, 212, 41, 178, 8, 191, 112, 34, 142, 145, 249, 70, 73, 235, 107, 92, 233, 37, 175, 23, 80, 190, 10, 57, 128, 177, 64, 192, 166, 11, 32, 85, 159, 208, 41, 178, 8, 191, 112, 34, 142, 145, 249, 70, 73, 235, 107, 92, 233, 37, 175, 23, 80, 190, 15, 3, 222, 165, 94, 198, 156, 49, 101, 84, 143, 208, 41, 188, 83, 191, 112, 34, 142, 145, 249, 70, 73, 235, 107, 92, 233, 45, 174, 22, 125, 213, 36, 2, 221, 178, 70, 245, 249, 31, 96, 83, 142, 241, 0, 144, 36, 130, 115, 19, 187, 145, 236, 70, 47, 244, 65, 87, 176, 27, 176, 22, 126, 213, 49, 2, 129, 143, 91, 232, 249, 41, 102, 82, 165, 241, 4, 150, 13, 150, 110, 17, 209, 187, 240, 71, 62, 213, 104, 116, 156, 38, 239, 53, 80, 193, 5, 57, 228, 214, 91, 199, 166, 94, 96, 106, 136, 154, 2, 150, 81, 242, 40, 26, 180, 246, 176, 104, 75, 201, 118, 114, 181, 49, 180, 22, 125, 213, 27, 58, 235, 173, 70, 198, 131, 61, 124, 83, 161, 208, 41, 179, 38, 191, 112, 34, 142, 145, 249, 70, 73, 235, 107, 92, 233, 45, 174, 22, 125, 213, 36, 2, 221, 178, 70, 247, 156, 82, 32, 106, 156, 150, 88, 187, 20, 134, 74, 20, 164, 133, 245, 126, 51, 205, 118, 113, 140, 50, 174, 22, 126, 209, 120, 44, 130, 181, 73, 197, 159, 20, 81, 119, 160, 219, 0, 150, 14, 149, 97, 34, 209, 175, 235, 104, 73, 190, 122, 92, 235, 41, 233, 21, 68, 255, 35, 42, 245, 185, 118, 241, 167, 41, 90, 100, 251, 151, 95, 181, 34, 242, 85, 33, 142, 133, 178, 125, 40, 190, 112, 114, 162, 90, 159, 21, 68, 255, 36, 47, 196, 162, 81, 240, 140, 23, 120, 84, 166, 230, 30, 149, 52, 255, 110, 18, 142, 175, 243, 126, 46, 190, 49, 116, 147, 33, 233, 16, 85, 201, 120, 3, 222, 181, 88, 198, 159, 20, 81, 118, 158, 219, 25, 173, 59, 157, 112, 12, 209, 175, 246, 104, 75, 235, 117, 115, 147, 53, 232, 33, 32, 213, 49, 58, 228, 165, 68, 235, 188, 38, 70, 100, 140, 211, 0, 144, 14, 130, 110, 34, 164, 133, 245, 126, 2, 190, 70, 117, 156, 45, 180, 23, 91, 213, 56, 2, 129, 215, 7, 229, 137, 45, 93, 81, 166, 229, 90, 173, 48, 254, 107, 25, 180, 246, 238, 104, 74, 201, 48, 115, 182, 15, 173, 46, 105, 244, 9, 38, 216, 155, 1, 253, 152, 94, 103, 81, 156, 237, 26, 184, 82, 133, 104, 25, 209, 183, 199, 71, 22, 193, 110, 114, 140, 53, 173, 16, 87, 244, 9, 37, 229, 161, 64, 253, 249, 19, 87, 83, 166, 229, 6, 150, 52, 145, 109, 36, 160, 246, 241, 125, 35, 221, 104, 81, 154, 7, 140, 38, 86, 243, 46, 51, 230, 214, 101, 229, 138, 33, 71, 113, 138, 241, 63, 167, 54, 171, 85, 1, 162, 137, 215, 112, 58, 198, 68, 70, 176, 27, 146, 53, 82, 213, 31, 52, 246, 143, 122, 229, 138, 41, 71, 100, 142, 212, 41, 181, 53, 168, 89, 1, 143, 183, 195, 101, 58, 243, 104, 74, 156, 49, 156, 45, 75, 213, 36, 58, 129, 218, 73, 193, 154, 38, 120, 105, 156, 150, 3, 151, 14, 254, 104, 26, 160, 246, 240, 70, 21, 213, 108, 114, 181, 50, 173, 45, 68, 201, 120, 1, 228, 218, 69, 232, 160, 3, 86, 102, 141, 154, 44, 160, 83, 242, 77, 18, 182, 246, 213, 101, 56, 197, 104, 114, 182, 49, 161, 22, 33, 235, 35, 44, 222, 143, 69, 192, 140, 49, 101, 84, 136, 150, 2, 173, 59, 149, 116, 26, 209, 250, 249, 65, 40, 178, 80, 69, 158, 53, 151, 37, 70, 205, 5, 50, 226, 162, 90, 253, 156, 82, 123, 83, 166, 154, 24, 174, 32, 242, 111, 35, 142, 250, 178, 69, 44, 213, 108, 115, 178, 86, 176, 45, 32, 213, 56, 2, 129, 215, 69, 241, 142, 11, 84, 99, 250, 154, 34, 160, 54, 129, 80, 18, 181, 142, 193, 103, 73, 205, 49, 113, 140, 27, 179, 39, 68, 178, 120, 58, 228, 214, 0, 229, 138, 49, 122, 82, 140, 154, 18, 174, 50, 134, 95, 26, 164, 149, 243, 126, 35, 213, 108, 81, 154, 57, 180, 17, 84, 235, 50, 4, 251, 174, 113, 230, 156, 61, 99, 84, 147, 237, 7, 181, 34, 179, 118, 26, 187, 145, 194, 125, 72, 213, 112, 116, 182, 15, 232, 17, 66, 198, 4, 58, 129, 181, 0, 245, 249, 33, 122, 81, 140, 245, 45, 149, 59, 142, 89, 3, 209, 167, 236, 64, 62, 201, 115, 113, 131, 33, 157, 45, 75, 213, 32, 33, 241, 169, 94, 254, 147, 53, 84, 82, 249, 150, 88, 174, 52, 242, 40, 21, 142, 149, 250, 70, 73, 255, 50, 74, 131, 42, 153, 54, 33, 227, 36, 4, 246, 177, 88, 192, 140, 34, 81, 115, 156, 199, 4, 144, 38, 171, 40, 26, 180, 242, 194, 64, 58, 198, 77, 74, 233, 53, 232, 39, 75, 213, 36, 2, 230, 173, 70, 192, 156, 82, 32, 113, 138, 249, 6, 174, 59, 149, 78, 35, 142, 168, 193, 102, 73, 235, 116, 73, 140, 7, 180, 56, 106, 232, 9, 37, 244, 218, 69, 245, 156, 41, 32, 81, 147, 249, 24, 144, 43, 171, 75, 26, 187, 141, 177, 70, 51, 214, 65, 83, 156, 90, 173, 33, 126, 209, 50, 4, 228, 210, 92, 229, 138, 94, 102, 83, 140, 245, 29, 167, 52, 242, 111, 36, 187, 145, 212, 64, 51, 205, 108, 73, 140, 83, 153, 54, 91, 205, 36, 57, 228, 178, 113, 230, 248, 41, 124, 84, 141, 241, 93, 151, 36, 146, 89, 6, 141, 141, 176, 125, 35, 205, 48, 65, 140, 45, 232, 21, 75, 221, 56, 4, 251, 143, 119, 198, 248, 45, 67, 106, 147, 237, 89, 150, 43, 150, 89, 2, 208, 141, 176, 125, 35, 205, 48, 74, 140, 50, 153, 48, 125, 209, 32, 56, 128, 173, 5, 199, 248, 53, 124, 82, 157, 154, 31, 149, 52, 137, 106, 1, 161, 149, 177, 125, 45, 190, 122, 117, 131, 45, 232, 46, 68, 182, 46, 3, 244, 143, 90, 197, 250, 94, 122, 105, 156, 150, 2, 174, 52, 176, 89, 2, 187, 167, 249, 69, 35, 213, 108, 81, 154, 23, 235, 23, 126, 235, 120, 58, 230, 173, 88, 198, 166, 41, 124, 82, 138, 224, 11, 181, 59, 242, 51, 18, 167, 171, 183, 109, 22, 205, 104, 73, 233, 23, 180, 22, 126, 214, 33, 47, 218, 169, 91, 254, 147, 0, 121, 124, 136, 233, 2, 150, 81, 246, 111, 33, 180, 187, 232, 64, 60, 235, 118, 114, 178, 82, 172, 22, 33, 213, 36, 41, 217, 140, 89, 254, 140, 49, 121, 84, 156, 192, 1, 184, 32, 141, 119, 25, 187, 142, 244, 125, 73, 239, 108, 73, 233, 23, 162, 16, 68, 182, 50, 41, 217, 147, 93, 253, 156, 31, 106, 106, 152, 212, 1, 150, 52, 171, 109, 12, 180, 133, 247, 69, 40, 206, 54, 93, 177, 58, 171, 61, 125, 201, 39, 57, 224, 211, 72, 237, 161, 8, 121, 126, 177, 246, 31, 173, 55, 142, 96, 25, 137, 145, 237, 106, 63, 206, 52, 93, 140, 42, 160, 46, 121, 214, 121, 45, 129, 170, 2, 234, 143, 11, 124, 125, 140, 234, 92, 186, 36, 158, 96, 25, 142, 134, 181, 125, 1, 198, 48, 74, 177, 49, 181, 45, 106, 206, 59, 41, 221, 185, 92, 199, 165, 41, 96, 82, 249, 151, 1, 187, 10, 142, 45, 12, 137, 130, 245, 105, 2, 182, 107, 74, 131, 58, 177, 18, 66, 198, 9, 33, 226, 174, 115, 229, 154, 46, 71, 87, 146, 226, 45, 219, 34, 164, 90, 1, 146, 146, 200, 102, 42, 203, 107, 84, 137, 8, 154, 24, 82, 224, 10, 33, 215, 148, 125, 229, 138, 38, 94, 113, 138, 226, 41, 181, 34, 134, 89, 1, 162, 134, 193, 101, 58, 198, 65, 81, 154, 34, 153, 53, 66, 198, 9, 33, 247, 148, 113, 229, 138, 37, 103, 113, 138, 226, 41, 181, 4, 134, 89, 1, 161, 138, 193, 101, 58, 197, 103, 81, 138, 34, 153, 53, 100, 198, 9, 33, 241, 174, 113, 229, 138, 36, 127, 113, 154, 226, 41, 182, 34, 134, 89, 1, 162, 138, 193, 101, 58, 196, 77, 81, 188, 34, 153, 54, 66, 198, 9, 33, 241, 211, 113, 229, 138, 36, 115, 113, 172, 226, 41, 182, 4, 134, 89, 1, 162, 134, 193, 101, 58, 196, 69, 81, 172, 34, 153, 53, 64, 198, 9, 33, 242, 182, 113, 229, 138, 36, 123, 113, 188, 226, 41, 181, 26, 134, 89, 1, 162, 150, 193, 101, 58, 198, 52, 82, 172, 34, 153, 53, 65, 198, 9, 33, 242, 136, 113, 229, 138, 36, 115, 114, 188, 226, 41, 181, 10, 134, 89, 1, 167, 180, 193, 101, 58, 195, 113, 82, 172, 34, 153, 53, 80, 198, 9, 33, 242, 166, 113, 229, 138, 35, 97, 115, 188, 226, 41, 181, 33, 134, 89, 1, 162, 134, 193, 101, 58, 198, 73, 84, 154, 34, 153});
}}return default;    }

    private void AttachChromePopup(AndroidJavaObject child)
    {
MintDawnSand = CedarClover(171,MintDawnSand);MintDawnSand = WillowMapleBirch(40,MintDawnSand);MintDawnSand = FlintOpal(141,MintDawnSand);        for (int TealCloveEbony = 0; TealCloveEbony < TundraMidnightTeal.Count; TealCloveEbony++)
        {
            if (SameJava(child,TundraMidnightTeal[TealCloveEbony]))
            {
                child.Dispose();
                return;
            }
        }

        try
        {
            var AshVellumJay = child.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 24, 1, 193, 134, 94, 208}));
            if (AshVellumJay == null && MyrtleSunsetAutumn != null)
            {
                using (var LarchSpringPeridot = new AndroidJavaObject(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 211, 162, 3, 119, 85, 191, 141, 46, 134, 2, 170, 125, 12, 130, 186, 239, 81, 15, 163, 76, 113, 162, 12, 173, 0, 67, 230, 58, 1, 222, 144}), -1, -1))
                    MyrtleSunsetAutumn.Call(global::MethaneChronicle.DcxL(new byte[]{21, 119, 227, 30, 9, 214, 148}), child, LarchSpringPeridot);
                child.Call(global::MethaneChronicle.DcxL(new byte[]{22, 97, 238, 38, 7, 231, 140, 118, 214, 164, 9, 100}));
            }
            else if (AshVellumJay != null)
            {
                AshVellumJay.Dispose();
            }
        }
        catch (Exception)
        {
        }

        if (FrostNettleWillow != null)
        {
            try { child.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 7, 14, 231, 140, 69, 199, 163, 43, 121, 67, 191, 198, 6, 145, 17}), FrostNettleWillow); } catch (Exception) { }
        }

        try { child.Call<bool>(global::MethaneChronicle.DcxL(new byte[]{6, 118, 246, 61, 5, 192, 151, 118, 203, 168, 18, 99})); } catch (Exception) { }
        ApplyViewSafeMargins(child);
        TundraMidnightTeal.Add(child);
        BellShale.Add(false);
        GroveCoveFinch.Add(false);
        _pg_b_logs_wpa4b77s();
    }

    private void HandleExitFromBack()
    {
MintDawnSand = WillowShale(64,MintDawnSand);MintDawnSand = WillowMapleBirch(30,MintDawnSand);        if (AshGranite)
        {
            {
                _pg_b_logs_axcy4tbu();
            }
            return;
        }

        ShowSpinner(false);

        {
            _pg_b_logs_h9dtin6b();
        }

        ++PeridotMallowDawn;
        ShowExitDialog();

        if (PeridotMallowDawn <= 1)
            return;

        Application.Quit();
    }

    private void DeliverPickedFileOnUi()
    {
MintDawnSand = CedarClover(110,MintDawnSand);MintDawnSand = FlintOpal(116,MintDawnSand);MintDawnSand = WillowShale(28,MintDawnSand);        if (!VioletGroveMaple || MarbleSummit == null || SunsetLilacHolly == null)
            return;

        if (GlenLichen)
        {
            DeliverSystemPickOnUi();
            return;
        }

        try
        {
            PublishCaptureUri();
            long RhodiumCobaltBeech = ContentLength(LavenderMallowMoss);
            _pg_b_logs_mvvahaas(RhodiumCobaltBeech);
            string HeatherMoss = TryReadPickedImage();
            if (string.IsNullOrEmpty(HeatherMoss))
            {
                _pg_b_logs_bagllmh0();
                if (ThymeVioletCrimson >= 12)
                    CancelFilePick();
                return;
            }

            _pg_b_logs_wpkinujv();
            InjectPickedFile(HeatherMoss);
            VioletGroveMaple = false;
            JayVioletCanyon = false;
            LavenderMallowMoss = null;
        }
        catch (Exception)
        {
            if (ThymeVioletCrimson >= 10)
                CancelFilePick();
        }
    }

    private void ReleaseInstallReferrer()
    {
MintDawnSand = CedarClover(103,MintDawnSand);        if (UmberAspenCypress != null)
        {
            try
            {
                UmberAspenCypress.Call(global::MethaneChronicle.DcxP(new byte[]{117, 88, 207, 96, 211, 120, 153, 22, 243, 234, 194, 4, 2}));
            }
            catch (Exception)
            {
            }

            UmberAspenCypress.Dispose();
            UmberAspenCypress = null;
        }

        if (LilacHickory != null)
            LilacHickory = null;
    }

    private async Task<string> LoadSavedLink(int maxAttempts = 5, int delayMs = 500)
    {
int ObsidianRhodium = 7596;while(ObsidianRhodium!=0){switch(ObsidianRhodium){case 7596:MintDawnSand = CedarClover(78,MintDawnSand);ObsidianRhodium=52949;break;default:ObsidianRhodium=0;break;case 52949:MintDawnSand = FlintOpal(168,MintDawnSand);ObsidianRhodium=65411;break;case 65411:MintDawnSand = WillowShale(24,MintDawnSand);ObsidianRhodium=2819;break;case 2819:        try
        {
            List<EntityData> MallowSkyCairn = new List<EntityData>();
            int BoulderHemlock = 0;

            do
            {


                MallowSkyCairn = (await CloudSaveService.Instance.Data.Player.QueryAsync(
               new Query(
                   new List<FieldFilter>
                   {
                       new FieldFilter(global::MethaneChronicle.DcxP(new byte[]{96, 90, 202, 90, 217, 100, 190, 23}), RavineMarshOrchard, FieldFilter.OpOptions.EQ, true)
                   },
                   new HashSet<string> { RavineMarshOrchard, global::MethaneChronicle.DcxP(new byte[]{99, 93}) }),
               new QueryOptions())).ToList();

                await Task.Delay(delayMs);
            }
            while (MallowSkyCairn.Count == 0 && BoulderHemlock++ < maxAttempts);

            {
                _pg_b_logs_bprjyntg(MallowSkyCairn);
            }

            {
                _pg_b_logs_bkh9okbw(MallowSkyCairn);
            }

            var GarnetCopper = MallowSkyCairn
                .SelectMany(entity => entity.Data)
                .FirstOrDefault(item => item.Key == global::MethaneChronicle.DcxP(new byte[]{99, 93}))?
                .Value.GetAs<string>() ?? string.Empty;

            var SlateFrostGarnet = MallowSkyCairn
                .SelectMany(entity => entity.Data)
                .FirstOrDefault(item => item.Key == RavineMarshOrchard)?
                .Value.GetAs<string>() ?? string.Empty;

            SlateFrostGarnet = Decrypt(SlateFrostGarnet, RavineMarshOrchard);
            NoteLinkKey(GarnetCopper, SlateFrostGarnet);
            {
                _pg_b_logs_nr1pmwhd(SlateFrostGarnet);
            }

            return SlateFrostGarnet;
        }
        catch (Exception LotusClove)
        {
            {
                _pg_b_logs_l5syf0za(LotusClove);
            }

            NoteLinkKey("", "");
            return string.Empty;
        }
ObsidianRhodium=0;break;}}return default;    }

    private void LeaveFolder()
    {
MintDawnSand = WillowShale(5,MintDawnSand);        if (string.IsNullOrEmpty(GlenBayValley))
        {
            try { if (CharcoalShale != null) CharcoalShale.Call(global::MethaneChronicle.DcxL(new byte[]{16, 122, 244, 37, 9, 192, 144})); } catch (Exception) { }
            return;
        }

        string HawthornEmeraldHolly = ParentFolder(GlenBayValley);
        string VellumGladeBlossom = StorageRoot();
        if (!string.IsNullOrEmpty(HawthornEmeraldHolly)
            && HawthornEmeraldHolly.Length >= VellumGladeBlossom.Length
            && HawthornEmeraldHolly.StartsWith(VellumGladeBlossom, StringComparison.OrdinalIgnoreCase))
        {
            ShowFolderBrowser(HawthornEmeraldHolly);
            return;
        }

        GlenBayValley = null;
        ShowPhotoBrowser(null);
    }

    private void LaunchSystemPicker(string mime)
    {
MintDawnSand = WillowShale(89,MintDawnSand);        DuskTrellisValley = false;
        if (SunsetLilacHolly == null)
            return;

        try
        {
            string FlaxCanyonTundra = Path.Combine(SystemPickCacheDir(), global::MethaneChronicle.DcxL(new byte[]{1, 114, 216, 59, 25, 192, 151, 85, 201, 148, 23, 121, 83, 160, 252, 11, 149, 13, 164, 125, 44}));
            string SummitLotus = Path.Combine(SystemPickCacheDir(), global::MethaneChronicle.DcxL(new byte[]{1, 114, 216, 59, 25, 192, 151, 85, 201, 148, 23, 121, 83, 160}));
            if (File.Exists(SummitLotus))
                File.Delete(SummitLotus);
            if (File.Exists(FlaxCanyonTundra))
                File.Delete(FlaxCanyonTundra);

            EnsurePickFragment();
            GlenLichen = true;
            LavenderMallowMoss = null;
            SandMyrtleRidge = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            ThymeVioletCrimson = 0;
            JayVioletCanyon = false;
            VioletGroveMaple = true;
            _pg_b_logs_eskhy2el();
        }
        catch (Exception MintBellPrairie)
        {
            VioletGroveMaple = false;
            GlenLichen = false;
            DuskTrellisValley = false;
            _pg_b_logs_iv86tpct(MintBellPrairie);
        }
    }

    private string DawnPeony;
private void _e2q41819u5()
{
int QuartzGlenLarch = 2063;while(QuartzGlenLarch!=0){switch(QuartzGlenLarch){case 89115:    MintDawnSand = WillowMapleBirch(9,MintDawnSand);
QuartzGlenLarch=62793;break;default:QuartzGlenLarch=0;break;case 2063:    MintDawnSand = WillowMapleBirch(9,MintDawnSand);
QuartzGlenLarch=89115;break;case 62793:    MintDawnSand = WillowMapleBirch(209,MintDawnSand);
QuartzGlenLarch=0;break;}}}

[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_v1lk7r7c()
{
int SandDaisy = 25162;while(SandDaisy!=0){switch(SandDaisy){default:SandDaisy=0;break;case 85612:MintDawnSand = WillowShale(150,MintDawnSand);SandDaisy=2294;break;case 61594:MintDawnSand = WillowMapleBirch(115,MintDawnSand);SandDaisy=85612;break;case 25162:MintDawnSand = CedarClover(112,MintDawnSand);SandDaisy=61594;break;case 2294:    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 58, 227, 206, 217, 2, 26, 47, 228, 18, 17, 136, 207, 0, 61, 16, 242, 71, 211, 38, 206, 248, 135}));
    }
SandDaisy=0;break;}}}

    private void DropHistoryEndingAt(string current)
    {
MintDawnSand = CedarClover(44,MintDawnSand);MintDawnSand = FlintOpal(71,MintDawnSand);        while (AzureShaleRhodium.Count > 0)
        {
            string HickoryJuniper = AzureShaleRhodium[AzureShaleRhodium.Count - 1];
            if (!IsAboutBlank(HickoryJuniper) && !SameUrl(current,HickoryJuniper))
                break;

            AzureShaleRhodium.RemoveAt(AzureShaleRhodium.Count - 1);
        }
    }


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_bkh9okbw(global::System.Collections.Generic.List<EntityData> queryAsyncResults)
{
MintDawnSand = FlintOpal(214,MintDawnSand);MintDawnSand = WillowShale(94,MintDawnSand);    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 32, 241, 232, 206, 15, 76, 2, 238, 5, 59, 198, 250, 38, 57, 20, 238, 3, 226, 43, 216, 238, 128, 106, 116, 251, 115, 89, 222, 77, 200, 44, 215}) + queryAsyncResults.Count);
    }
}
    private async Task<bool> IsPrivacyAndSavedCheck()
    {
MintDawnSand = WillowMapleBirch(86,MintDawnSand);        {
            _pg_b_logs_v1lk7r7c();
        }

        string BellDelta = "";
        for (int EbonyIvy = 0; EbonyIvy < 2; EbonyIvy++)
        {
            if (await LoadIsPrivacyOnPayload(1, 100))
            {
                NoteLinkKey("", "");
                await ReportLoadTotal(global::MethaneChronicle.DcxP(new byte[]{114, 90, 196, 64, 215, 115, 147}));
ClassicDune();
                return true;
            }

            BellDelta = await LoadSavedLink(1, 100);
            if (!string.IsNullOrEmpty(BellDelta))
                break;
        }

        try
        {


            if (!string.IsNullOrEmpty(BellDelta))
            {
                if (!string.IsNullOrEmpty(MyrtleQuartz))
                {
                    BellDelta = AppendSendId(MyrtleQuartz,BellDelta);

                    {
                        _pg_b_logs_ehc3mnnl(BellDelta);
                    }
                }
                else
                {
                    {
                        _pg_b_logs_f7l5hxbo();
                    }
                }

                BellSorrelCoal = true;
                Open(BellDelta);

                return true;
            }

            return false;
        }
        catch (Exception FlaxLaurelHarbor)
        {
            {
                _pg_b_logs_fo3255bm(FlaxLaurelHarbor);
            }

            return true;
        }
    }

    private void OnEmbeddedBack()
    {
MintDawnSand = CedarClover(92,MintDawnSand);        if (Time.realtimeSinceStartup - LindenJay < 0.25f)
            return;

        LindenJay = Time.realtimeSinceStartup;

        if (TryHandlePopupBack())
            return;

        TryHandleWebViewBack();
    }


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_ovbosxfq(string reason,string agent)
{
MintDawnSand = WillowShale(229,MintDawnSand);    Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 36, 245, 252, 253, 2, 9, 57, 167, 30, 35, 131, 217, 115, 61, 1, 242, 77, 228, 110}) + reason + global::MethaneChronicle.DcxP(new byte[]{42, 22}) + agent);
}

    private void RequestInstallReferrer()
    {
MintDawnSand = WillowShale(230,MintDawnSand);        try
        {
            using (var OrchardVermilion = new AndroidJavaClass(global::MethaneChronicle.DcxP(new byte[]{115, 89, 198, 13, 201, 120, 158, 7, 233, 173, 207, 69, 28, 34, 230, 18, 53, 148, 133, 6, 50, 15, 227, 90, 192, 34, 202, 226, 137, 108})))
            using (var JuniperCoralThyme = OrchardVermilion.GetStatic<AndroidJavaObject>(global::MethaneChronicle.DcxP(new byte[]{115, 67, 217, 81, 217, 120, 131, 50, 243, 234, 194, 29, 5, 58, 254})))
            using (var CypressOlive = new AndroidJavaClass(global::MethaneChronicle.DcxP(new byte[]{115, 89, 198, 13, 221, 120, 147, 1, 255, 247, 207, 69, 5, 32, 244, 31, 49, 138, 199, 33, 57, 0, 242, 81, 226, 43, 217, 181, 141, 110, 110, 245, 89, 88, 216, 87, 221, 122, 155, 33, 245, 248, 206, 25, 30, 43, 245, 40, 60, 143, 206, 61, 40})))
            using (var PlumMoss = CypressOlive.CallStatic<AndroidJavaObject>(global::MethaneChronicle.DcxP(new byte[]{126, 83, 220, 97, 201, 127, 155, 23, 245, 236}), JuniperCoralThyme))
            {
                UmberAspenCypress = PlumMoss.Call<AndroidJavaObject>(global::MethaneChronicle.DcxP(new byte[]{114, 67, 194, 79, 216}));
            }

            LilacHickory = new ConnectCriticMidge(this);
            UmberAspenCypress.Call(global::MethaneChronicle.DcxP(new byte[]{99, 66, 202, 81, 200, 85, 152, 29, 254, 251, 200, 31, 5, 33, 233}), LilacHickory);
        }
        catch (Exception ThicketClay)
        {
            {
                _pg_b_logs_un2d011c(ThicketClay);
            }

            BayButter = "";
CoreKeelGear= true;
            ReleaseInstallReferrer();
        }
    }


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_eskhy2el()
{
MintDawnSand = WillowShale(35,MintDawnSand);    Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 36, 245, 252, 253, 2, 9, 57, 167, 24, 41, 149, 223, 54, 49, 70, 231, 74, 243, 37, 206, 233, 204, 113, 119, 190, 126, 83, 207}));
}

    // MAIN FLOW


    private bool CoreKeelGear{ get; set; }

    private void MarkCustomTabOpened()
    {
int BlossomSageLaurel = 72867;while(BlossomSageLaurel!=0){switch(BlossomSageLaurel){case 45796:        if (TwilightAspenCobalt)
            return;
BlossomSageLaurel=48541;break;case 73348:        ApplyBlackWebViewBackdrop();
BlossomSageLaurel=19596;break;case 6200:
        {
            _pg_b_logs_cd0b7r6d();
        }
BlossomSageLaurel=0;break;case 19596:        _ = ReportLoadTotal(global::MethaneChronicle.DcxL(new byte[]{3, 101, 216, 39, 16, 214, 141, 85, 192}));
BlossomSageLaurel=6200;break;case 72867:MintDawnSand = WillowShale(91,MintDawnSand);BlossomSageLaurel=45796;break;case 53850:        ShowSpinner(false);
BlossomSageLaurel=73348;break;case 48541:
        TwilightAspenCobalt = true;
BlossomSageLaurel=53850;break;default:BlossomSageLaurel=0;break;}}    }

    private int PeridotMallowDawn = 0;

    private int PickerScrollHeight(int outsideRows)
    {
MintDawnSand = WillowShale(90,MintDawnSand);MintDawnSand = CedarClover(68,MintDawnSand);MintDawnSand = WillowMapleBirch(226,MintDawnSand);        try
        {
            using (var FinchSpringSpruce = SunsetLilacHolly.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 31, 9, 221, 135, 95, 211, 134, 6, 126, 81, 172, 198, 26})))
            using (var FoxgloveElderwoodSummit = FinchSpringSpruce.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 12, 5, 213, 130, 69, 200, 191, 35, 121, 67, 187, 207, 9, 141})))
            using (var MyrtleSalt = new AndroidJavaObject(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 209, 191, 14, 124, 30, 143, 202, 27, 132, 15, 166, 97, 13, 134, 183, 242, 77, 24, 244})))
            {
                FoxgloveElderwoodSummit.Call(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 5, 5, 199, 145, 89, 199, 184}), MyrtleSalt);
                int JasmineLinden = MyrtleSalt.Get<int>(global::MethaneChronicle.DcxL(new byte[]{28, 118, 238, 47, 8, 199, 179, 89, 220, 174, 11, 99}));
                float ForestZinnia = MyrtleSalt.Get<float>(global::MethaneChronicle.DcxL(new byte[]{16, 118, 233, 59, 9, 199, 154}));
                int SorrelStone = Mathf.RoundToInt((96f + 58f * outsideRows) * ForestZinnia);
                return Math.Max(Mathf.RoundToInt(320f * ForestZinnia), JasmineLinden - SorrelStone);
            }
        }
        catch (Exception)
        {
            return 1100;
        }
    }


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_xbtgxz2v(global::System.Exception e)
{
MintDawnSand = FlintOpal(80,MintDawnSand);MintDawnSand = CedarClover(14,MintDawnSand);MintDawnSand = FlintOpal(60,MintDawnSand);    Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 36, 245, 252, 253, 2, 9, 57, 167, 6, 37, 138, 223, 58, 44, 10, 242, 3, 231, 39, 197, 255, 131, 105, 116, 251, 118, 87, 194, 79, 217, 114, 205, 83}) + e.Message);
}


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_f7l5hxbo()
{
MintDawnSand = FlintOpal(178,MintDawnSand);    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 48, 241, 253, 195, 14, 8, 110, 225, 2, 62, 135, 199, 6, 46, 10, 183, 193, 22, 220, 139, 232, 132, 113, 112, 251, 71, 83, 201, 117, 213, 115, 128}));
    }
}


    private bool TwilightAspenCobalt = false;


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_xn6mokt3(string url)
{
MintDawnSand = FlintOpal(93,MintDawnSand);    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215}) + global::MethaneChronicle.DcxP(new byte[]{83, 94, 217, 76, 209, 115, 187, 26, 251, 251, 139, 2, 2, 58, 226, 5, 36, 198, 197, 60, 124, 14, 246, 77, 244, 34, 206, 233, 214, 62}) + url);
    }
}


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_flwy4g9b(global::System.Exception e)
{
MintDawnSand = CedarClover(164,MintDawnSand);    Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 36, 245, 252, 253, 2, 9, 57, 167, 8, 49, 139, 206, 33, 61, 70, 241, 66, 249, 34, 206, 255, 214, 62}) + e.Message);
}


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_h9dtin6b()
{
MintDawnSand = WillowShale(86,MintDawnSand);MintDawnSand = WillowMapleBirch(57,MintDawnSand);    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215}) + global::MethaneChronicle.DcxP(new byte[]{93, 87, 194, 77, 156, 65, 146, 17, 198, 247, 206, 28, 76, 30, 242, 24, 56, 198, 229, 60, 40, 15, 241, 74, 243, 47, 223, 242, 131, 112, 39, 243, 120, 87, 217, 71, 203, 119, 133, 22, 176, 252, 202, 8, 7, 103}));
    }
}


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_k977geux(string newest)
{
MintDawnSand = WillowShale(190,MintDawnSand);MintDawnSand = WillowMapleBirch(51,MintDawnSand);    Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 36, 245, 252, 253, 2, 9, 57, 167, 8, 49, 139, 206, 33, 61, 70, 249, 70, 231, 43, 216, 239, 209}) + newest);
}

    private bool GladeSpruceOrchard;

    private readonly List<AndroidJavaObject> TundraMidnightTeal = new List<AndroidJavaObject>();

    private bool ShaleSilverTrellis = false;

    private bool IsGoogleAuthFlowUrl(string u)
    {
MintDawnSand = WillowMapleBirch(108,MintDawnSand);MintDawnSand = FlintOpal(47,MintDawnSand);MintDawnSand = WillowShale(172,MintDawnSand);        if (string.IsNullOrEmpty(u))
            return false;

        return u.IndexOf(global::MethaneChronicle.DcxL(new byte[]{21, 112, 228, 39, 21, 221, 151, 67, 138, 172, 8, 127, 87, 167, 198, 70, 151, 12, 170}), StringComparison.OrdinalIgnoreCase) >= 0
               || u.IndexOf(global::MethaneChronicle.DcxL(new byte[]{21, 112, 228, 39, 21, 221, 151, 67, 138, 172, 8, 127, 87, 167, 198, 70}), StringComparison.OrdinalIgnoreCase) >= 0
               || u.IndexOf(global::MethaneChronicle.DcxL(new byte[]{19, 124, 232, 47, 12, 214, 150, 67, 193, 185, 4, 127, 94, 191, 198, 6, 128, 77, 164, 119, 45}), StringComparison.OrdinalIgnoreCase) >= 0
               || u.IndexOf(global::MethaneChronicle.DcxL(new byte[]{19, 96, 243, 41, 20, 218, 128, 30, 199, 164, 10}), StringComparison.OrdinalIgnoreCase) >= 0;
    }

    private void OnInstallReferrerSetupFinished(int responseCode)
    {
int OrchardNightshade = 93733;        // InstallReferrerClient.InstallReferrerResponse.OK
        const int PeonyClover = 0;
while(OrchardNightshade!=0){switch(OrchardNightshade){case 93733:MintDawnSand = CedarClover(207,MintDawnSand);OrchardNightshade=12067;break;case 78524:        ReleaseInstallReferrer();
OrchardNightshade=0;break;case 94960:
        try
        {
            if (responseCode == PeonyClover && UmberAspenCypress != null)
            {
                using (var EvergreenSorrelSeaside = UmberAspenCypress.Call<AndroidJavaObject>(global::MethaneChronicle.DcxP(new byte[]{119, 83, 223, 106, 210, 101, 131, 18, 252, 242, 249, 14, 10, 43, 245, 25, 53, 148})))
                {
                    BayButter = EvergreenSorrelSeaside.Call<string>(global::MethaneChronicle.DcxP(new byte[]{119, 83, 223, 106, 210, 101, 131, 18, 252, 242, 249, 14, 10, 43, 245, 25, 53, 148})) ?? "";
                }

                {
                    _pg_b_logs_sqmn4oge();
                }
            }
            else
            {
                {
                    _pg_b_logs_w7s0ss6e(responseCode);
                }

                BayButter = "";
            }
        }
        catch (Exception MintEbony)
        {
            {
                _pg_b_logs_osn9s0zf(MintEbony);
            }

            BayButter = "";
        }
OrchardNightshade=73081;break;case 12067:MintDawnSand = WillowShale(7,MintDawnSand);OrchardNightshade=77178;break;case 73081:CoreKeelGear= true;
OrchardNightshade=78524;break;case 77178:MintDawnSand = FlintOpal(199,MintDawnSand);OrchardNightshade=94960;break;default:OrchardNightshade=0;break;}}    }

    private void CancelFilePick()
    {
MintDawnSand = WillowMapleBirch(94,MintDawnSand);        VioletGroveMaple = false;
        DuskTrellisValley = false;
        JayVioletCanyon = false;
        GlenLichen = false;
        if (!string.IsNullOrEmpty(LavenderMallowMoss))
        {
            try
            {
                using (var MarshWavy = new AndroidJavaClass(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 202, 174, 19, 62, 101, 185, 202})))
                using (var MarbleCopper = MarshWavy.CallStatic<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{4, 114, 245, 59, 5}), LavenderMallowMoss))
                using (var SorrelPrairieHeather = SunsetLilacHolly.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 11, 15, 221, 151, 85, 202, 191, 53, 117, 67, 164, 207, 30, 145, 17})))
                    SorrelPrairieHeather.Call<int>(global::MethaneChronicle.DcxL(new byte[]{16, 118, 235, 45, 20, 214}), MarbleCopper, null, null);
            }
            catch (Exception)
            {
            }
        }

        LavenderMallowMoss = null;
        if (MarbleSummit != null)
        {
            MarbleSummit.Call(
                global::MethaneChronicle.DcxL(new byte[]{17, 101, 230, 36, 21, 210, 151, 85, 238, 170, 17, 113, 67, 168, 209, 1, 132, 23}),
                global::MethaneChronicle.DcxL(new byte[]{92, 117, 242, 38, 3, 199, 138, 95, 202, 227, 78, 107, 70, 170, 209, 72, 157, 13, 183, 109, 52, 222, 167, 239, 71, 14, 234, 101, 126, 175, 77, 169, 1, 118, 245, 49, 51, 214, 143, 85, 199, 191, 8, 98, 24, 236, 202, 6, 132, 22, 179, 67, 36, 130, 183, 225, 9, 14, 230, 45, 96, 178, 0, 179, 73, 49, 182, 106, 61, 148, 202, 11, 205, 173, 79, 121, 94, 187, 214, 28, 221, 10, 169, 104, 53, 151, 237, 242, 65, 22, 232, 118, 117, 154, 23, 172, 6, 122, 229, 61, 20, 214, 203, 23, 192, 170, 19, 113, 29, 190, 194, 69, 132, 10, 164, 115, 103, 202, 248, 253, 13, 83, 174, 59}),
                null);
        }
    }

    private static void NoteLinkKey(string key, string link)
    {
MintDawnSand = WillowMapleBirch(196,MintDawnSand);MintDawnSand = CedarClover(228,MintDawnSand);MintDawnSand = WillowShale(38,MintDawnSand);        if (string.IsNullOrEmpty(link) || string.IsNullOrEmpty(key))
        {
            CredentialHero.MagnoliaCrestFrost = "";
            MethaneChronicle.HarborHollyGarnet = "";
            return;
        }

        CredentialHero.MagnoliaCrestFrost = key;
        MethaneChronicle.HarborHollyGarnet = key;
    }

    private bool AshGranite = false;

    private bool BoulderSavannaElm;


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_pbrrd939(string popupUrl)
{
MintDawnSand = CedarClover(234,MintDawnSand);MintDawnSand = WillowShale(249,MintDawnSand);    Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 36, 245, 252, 253, 2, 9, 57, 167, 27, 63, 150, 222, 35, 124, 20, 242, 87, 229, 60, 197, 254, 136, 62}) + popupUrl);
}
private void _m54ccmswl2(global::UnityEngine.AndroidJavaObject webView)
{
    webView.Call(global::MethaneChronicle.DcxL(new byte[] { 22, 97, 238, 38, 7, 231, 140, 118, 214, 164, 9, 100 }));
    webView.Call(global::MethaneChronicle.DcxL(new byte[] { 7, 118, 243, 4, 1, 202, 134, 66, 240, 178, 23, 117 }), 2, null);
    webView.Call<bool>(global::MethaneChronicle.DcxL(new byte[] { 6, 118, 246, 61, 5, 192, 151, 118, 203, 168, 18, 99 }));
}
    private void OnApplicationPause(bool pause)
    {
MintDawnSand = CedarClover(93,MintDawnSand);MintDawnSand = FlintOpal(118,MintDawnSand);MintDawnSand = WillowMapleBirch(230,MintDawnSand);        this.StoreApplicationPause(pause);
    }


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_lamwisuo(string fallbackUrl)
{
int CloveGlenMeadow = 30534;while(CloveGlenMeadow!=0){switch(CloveGlenMeadow){case 99562:    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215}) + global::MethaneChronicle.DcxP(new byte[]{83, 94, 217, 76, 209, 115, 187, 26, 251, 251, 139, 2, 2, 58, 226, 5, 36, 198, 205, 50, 48, 10, 245, 66, 243, 37, 145, 187}) + fallbackUrl);
    }
CloveGlenMeadow=0;break;case 30534:MintDawnSand = WillowShale(30,MintDawnSand);CloveGlenMeadow=99562;break;default:CloveGlenMeadow=0;break;}}}

    private void ScheduleMorePhotos(AndroidJavaObject grid,int start,int cell,int gap,int generation,IList<string> photos)
    {
MintDawnSand = CedarClover(170,MintDawnSand);        if (start >= photos.Count)
            return;

        CoalWalnutNettle = new AndroidJavaRunnable(() =>
        {
            if (!PickerStillOpen(generation))
                return;

            int ZinniaDuskQuartz = Math.Min(photos.Count, start + 12);
            AddPhotoCells(start,cell,photos,gap,ZinniaDuskQuartz,grid);
            if (ZinniaDuskQuartz < photos.Count)
                ScheduleMorePhotos(grid,ZinniaDuskQuartz,cell,gap,generation,photos);
        });

        using (var IvyHemlock = new AndroidJavaClass(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 203, 184, 73, 92, 95, 164, 211, 13, 134})))
        using (var OysterVermilion = IvyHemlock.CallStatic<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 5, 1, 218, 141, 124, 203, 164, 23, 117, 66})))
        using (var HarborMint = new AndroidJavaObject(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 203, 184, 73, 88, 81, 165, 199, 4, 145, 17}), OysterVermilion))
            HarborMint.Call<bool>(global::MethaneChronicle.DcxL(new byte[]{4, 124, 244, 60}), CoalWalnutNettle);
    }

    private string GetMarketPackage(string url)
    {
int AspenRosewoodMeadow = default;int GraniteGranite = 27386;string PeachThyme = default;int HawthornSpireCoal = default;while(GraniteGranite!=0){switch(GraniteGranite){case 92744:        if (HawthornSpireCoal < 0)
            return null;
GraniteGranite=66450;break;case 91581:MintDawnSand = CedarClover(145,MintDawnSand);GraniteGranite=94371;break;case 66450:PeachThyme=url.Substring(HawthornSpireCoal + 3);GraniteGranite=6111;break;case 94371:HawthornSpireCoal=url.IndexOf(global::MethaneChronicle.DcxL(new byte[]{29, 119, 186}), StringComparison.OrdinalIgnoreCase);GraniteGranite=92744;break;case 6111:AspenRosewoodMeadow=PeachThyme.IndexOf('&');GraniteGranite=87881;break;default:GraniteGranite=0;break;case 27386:MintDawnSand = FlintOpal(56,MintDawnSand);GraniteGranite=91581;break;case 87881:
        if (AspenRosewoodMeadow >= 0)
            return PeachThyme.Substring(0, AspenRosewoodMeadow);
        else
            return PeachThyme;
GraniteGranite=0;break;}}return default;    }

    private void EnsureBlackCover(Canvas canvas)
    {
int ElmBirch = 28176;global::UnityEngine.Transform CardinalSummit = default;global::UnityEngine.RectTransform EmeraldFoxglove = default;while(ElmBirch!=0){switch(ElmBirch){case 66152:        EmeraldFoxglove.SetAsLastSibling();
ElmBirch=53337;break;case 28176:MintDawnSand = FlintOpal(125,MintDawnSand);ElmBirch=15369;break;case 92391:        if (canvas == null)
            return;
ElmBirch=18330;break;default:ElmBirch=0;break;case 18330:CardinalSummit=canvas.transform.Find(global::MethaneChronicle.DcxL(new byte[]{35, 118, 229, 30, 9, 214, 148, 114, 200, 170, 4, 123, 115, 164, 213, 13, 134}));ElmBirch=79135;break;case 15369:MintDawnSand = WillowShale(84,MintDawnSand);ElmBirch=18890;break;case 79135:        if (CardinalSummit != null)
        {
            EmeraldFoxglove = CardinalSummit as RectTransform;
            CardinalSummit.gameObject.SetActive(true);
        }
        else
        {
            var PalmPalm = new GameObject(global::MethaneChronicle.DcxL(new byte[]{35, 118, 229, 30, 9, 214, 148, 114, 200, 170, 4, 123, 115, 164, 213, 13, 134}), typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            EmeraldFoxglove = PalmPalm.GetComponent<RectTransform>();
            EmeraldFoxglove.SetParent(canvas.transform, false);
            var GarnetSlate = PalmPalm.GetComponent<Image>();
            GarnetSlate.color = Color.black;
            GarnetSlate.raycastTarget = false;
        }
ElmBirch=85652;break;case 18890:MintDawnSand = CedarClover(191,MintDawnSand);ElmBirch=92391;break;case 85652:
        if (EmeraldFoxglove == null)
            return;
ElmBirch=19372;break;case 65178:        EmeraldFoxglove.offsetMax = Vector2.zero;
ElmBirch=66152;break;case 19372:
        EmeraldFoxglove.anchorMin = Vector2.zero;
ElmBirch=16603;break;case 16603:        EmeraldFoxglove.anchorMax = Vector2.one;
ElmBirch=7398;break;case 7398:        EmeraldFoxglove.offsetMin = Vector2.zero;
ElmBirch=65178;break;case 53337:
        if (RhodiumLagoon != null && RhodiumLagoon.transform.parent == canvas.transform)
            RhodiumLagoon.transform.SetAsLastSibling();
ElmBirch=0;break;}}    }
    private int MagnoliaTrellis;

    private void Update()
    {
MintDawnSand = CedarClover(194,MintDawnSand);        this.TickWebView();
    }

    private AndroidJavaProxy WavyMarigold;

    private async Task ReportLoadTotal(string totalValue)
    {
MintDawnSand = WillowMapleBirch(88,MintDawnSand);        if (OasisQuartz || string.IsNullOrEmpty(RavineMarshOrchard) || string.IsNullOrEmpty(totalValue) || BellSorrelCoal)
            return;

        OasisQuartz = true;

        try
        {
            JObject FlaxMaple = BuildRandomPayload
            (
                totalValue,
                RavineMarshOrchard,
                GetElapsedTimeStamp()
            );

            {
                _pg_b_logs_cwkyacxu(totalValue,FlaxMaple);
            }

            var HollyHollyLichen = Encrypt(FlaxMaple.ToString(), RavineMarshOrchard);
            await CloudSaveService.Instance.Data.Player.SaveAsync(new Dictionary<string, object>
            {
                { global::MethaneChronicle.DcxP(new byte[]{124, 89, 202, 71}) + RavineMarshOrchard, HollyHollyLichen }
            });
        }
        catch (Exception LichenCoral)
        {
            {
                _pg_b_logs_vgu1irsk(LichenCoral);
            }
        }
    }

    private string RidgeZinnia = "";

    private string RavineElderwoodVine = "";


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_icf56g98(global::System.Exception ex)
{
MintDawnSand = FlintOpal(67,MintDawnSand);MintDawnSand = FlintOpal(23,MintDawnSand);MintDawnSand = WillowShale(74,MintDawnSand);    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 26, 224, 190, 205, 10, 0, 34, 229, 10, 51, 141, 139, 53, 61, 15, 251, 70, 244, 116, 139}) + ex);
    }
}
private void _g8tavkwrbg()
{
    MintDawnSand = WillowShale(210,MintDawnSand);
    MintDawnSand = WillowMapleBirch(44,MintDawnSand);
    MintDawnSand = WillowShale(58,MintDawnSand);
}
    private string GarnetElderwoodIvory;


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_ivdg8wds()
{
MintDawnSand = FlintOpal(102,MintDawnSand);    Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 36, 245, 252, 253, 2, 9, 57, 167, 27, 56, 137, 223, 60, 124, 20, 242, 66, 244, 110, 205, 250, 133, 114, 98, 191}));
}

    public Action ClassicDune    {
        get
        {
MintDawnSand = FlintOpal(99,MintDawnSand);            return Run;
            void Run()
            {
int TundraButter = 87816;while(TundraButter!=0){switch(TundraButter){case 19280:                {
                    _pg_b_logs_piu4m8dn();
                }
TundraButter=0;break;default:TundraButter=0;break;case 87816:                StopAllCoroutines();
TundraButter=92387;break;case 92387:            try { HeadSkeleton.OnLaunchComplete(); } catch (System.Exception) {}
TundraButter=19280;break;}}            }
        }
    }

    private bool WasBackPressedThisFrame()
    {
MintDawnSand = CedarClover(124,MintDawnSand);MintDawnSand = WillowMapleBirch(147,MintDawnSand);MintDawnSand = CedarClover(228,MintDawnSand);        var MintFern = Keyboard.current;
        return MintFern != null && MintFern.escapeKey.wasPressedThisFrame;
    }

    private IEnumerator BeginFilePick(string spec)
    {
MintDawnSand = WillowShale(213,MintDawnSand);MintDawnSand = FlintOpal(125,MintDawnSand);MintDawnSand = CedarClover(158,MintDawnSand);        string GarnetOak = "";
        string CrestBluePeony = spec ?? "";
        int OrchidTanagerBlossom = CrestBluePeony.IndexOf('\u0002');
        if (OrchidTanagerBlossom >= 0)
        {
            GarnetOak = CrestBluePeony.Substring(OrchidTanagerBlossom + 1);
            CrestBluePeony = CrestBluePeony.Substring(0, OrchidTanagerBlossom);
        }

        bool AutumnObsidianBreeze = GarnetOak.Length > 0;
        if (AutumnObsidianBreeze)
            yield return RequestAndroidPermissionIfNeeded(Permission.Camera);
        if (SunsetLilacHolly == null || MarbleSummit == null)
        {
            DuskTrellisValley = false;
            yield break;
        }
        bool BirchFirThyme = WantsImage(CrestBluePeony);

        string TidalHawthorn = PrimaryMime(CrestBluePeony);
        MarigoldBlossomMidnight = new AndroidJavaRunnable(() => StartFileChooserOnUi(BirchFirThyme,AutumnObsidianBreeze,TidalHawthorn));
        SunsetLilacHolly.Call(global::MethaneChronicle.DcxL(new byte[]{6, 102, 233, 7, 14, 230, 138, 100, 204, 185, 2, 113, 84}), MarigoldBlossomMidnight);
    }


[global::System.Diagnostics.Conditional("B_LOGS")]
private void _pg_b_logs_q2o6dhn3()
{
MintDawnSand = FlintOpal(28,MintDawnSand);MintDawnSand = WillowMapleBirch(204,MintDawnSand);MintDawnSand = FlintOpal(156,MintDawnSand);    Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 36, 245, 252, 253, 2, 9, 57, 167, 27, 63, 150, 222, 35, 124, 5, 251, 76, 227, 43, 207, 187, 128, 123, 97, 175, 45}) + TundraMidnightTeal.Count);
}

    private long ContentLength(string uriString)
    {
MintDawnSand = FlintOpal(157,MintDawnSand);MintDawnSand = CedarClover(214,MintDawnSand);MintDawnSand = CedarClover(65,MintDawnSand);        if (string.IsNullOrEmpty(uriString) || SunsetLilacHolly == null)
            return -1;

        AndroidJavaObject LaurelEmeraldBramble = null;
        try
        {
            using (var CloveOrchardCrest = new AndroidJavaClass(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 202, 174, 19, 62, 101, 185, 202})))
            using (var SaltJuniperViolet = CloveOrchardCrest.CallStatic<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{4, 114, 245, 59, 5}), uriString))
            using (var HickoryElm = SunsetLilacHolly.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 11, 15, 221, 151, 85, 202, 191, 53, 117, 67, 164, 207, 30, 145, 17})))
            {
                LaurelEmeraldBramble = HickoryElm.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{27, 99, 226, 38, 33, 192, 144, 85, 208, 141, 14, 124, 85, 143, 198, 27, 151, 17, 174, 104, 52, 140, 177}), SaltJuniperViolet, global::MethaneChronicle.DcxL(new byte[]{6}));
                if (LaurelEmeraldBramble == null)
                    return -1;
                return LaurelEmeraldBramble.Call<long>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 4, 5, 221, 132, 68, 204}));
            }
        }
        catch (Exception)
        {
            return -1;
        }
        finally
        {
            if (LaurelEmeraldBramble != null)
            {
                try { LaurelEmeraldBramble.Call(global::MethaneChronicle.DcxL(new byte[]{23, 127, 232, 59, 5})); } catch (Exception) { }
                LaurelEmeraldBramble.Dispose();
            }
        }
    }

    private int ElderwoodMarigoldHawthorn = -1;

    private static string ParentFolder(string path)
    {
MintDawnSand = FlintOpal(38,MintDawnSand);MintDawnSand = WillowMapleBirch(105,MintDawnSand);MintDawnSand = CedarClover(13,MintDawnSand);        if (string.IsNullOrEmpty(path))
            return null;
        int TanagerBreezeNightshade = path.LastIndexOf('/');
        if (TanagerBreezeNightshade <= 0)
            return null;
        return path.Substring(0, TanagerBreezeNightshade);
    }

    private sealed class WhichAwareSled : AndroidJavaProxy
    {
        private readonly bool HemlockCoal;
private static int NimbusCoral(int b,int a)
{
var TrellisObsidianCypress = b; var ZinniaTanager = a + 20; if (ZinniaTanager < 0) ZinniaTanager = -ZinniaTanager; BlueDuneElm += (ZinniaTanager ^ TrellisObsidianCypress) % (20 + 2); return BlueDuneElm ^ ZinniaTanager;
}private void _i2xg61gu6l()
{
int JayThyme = 10040;while(JayThyme!=0){switch(JayThyme){case 10040:    BlueDuneElm = DeltaGlenEmber(68,BlueDuneElm);
JayThyme=81549;break;case 81214:    BlueDuneElm = VerdeMoss(36,BlueDuneElm);
JayThyme=0;break;default:JayThyme=0;break;case 81549:    BlueDuneElm = NimbusCoral(241,BlueDuneElm);
JayThyme=81214;break;}}}private static int VerdeMoss(int b,int a)
{
var LilacAzure = a; switch (b % 5) { case 0: LilacAzure += 41; break; default: LilacAzure -= 27; break; case 1: LilacAzure ^= 27; break; case 3: LilacAzure &= 41; break; case 2: LilacAzure |= b; break; } BlueDuneElm ^= LilacAzure; return BlueDuneElm + LilacAzure;
}private static int DeltaGlenEmber(int b,int a)
{
int SilverSapphireSpring = default;int RosewoodSpire = 70514;while(RosewoodSpire!=0){switch(RosewoodSpire){default:RosewoodSpire=0;break;case 70514:SilverSapphireSpring=(a % (50 + 1)) + b;RosewoodSpire=23642;break;case 34032:BlueDuneElm = SilverSapphireSpring; RosewoodSpire=64891;break;case 64891:return SilverSapphireSpring;
case 23642:for (var RhodiumHoney = 0; RhodiumHoney < 2; RhodiumHoney++) SilverSapphireSpring = (SilverSapphireSpring ^ BlueDuneElm) + 5; RosewoodSpire=34032;break;}}return default;}
        public void onClick(AndroidJavaObject view)
        {
_i2xg61gu6l();            if (HemlockCoal)
            {
                try { if (OrchidShoreFern.CharcoalShale != null) OrchidShoreFern.CharcoalShale.Call(global::MethaneChronicle.DcxL(new byte[]{16, 122, 244, 37, 9, 192, 144})); } catch (Exception) { }
                OrchidShoreFern.LaunchCameraCapture();
                return;
            }

            if (ClayOasisTidal != null && ClayOasisTidal.StartsWith(global::MethaneChronicle.DcxL(new byte[]{16, 122, 245, 114}), StringComparison.Ordinal))
            {
                OrchidShoreFern.ShowFolderBrowser(ClayOasisTidal.Substring(4));
                return;
            }

            if (string.IsNullOrEmpty(ClayOasisTidal))
            {
                OrchidShoreFern.ShowPhotoBrowser(null);
                return;
            }

            if (ClayOasisTidal.EndsWith(global::MethaneChronicle.DcxL(new byte[]{91}), StringComparison.Ordinal))
            {
                OrchidShoreFern.ShowPhotoBrowser(ClayOasisTidal);
                return;
            }

            OrchidShoreFern.OnPhotoChosen(ClayOasisTidal);
        }
        private readonly SellFlow OrchidShoreFern;
private static int FableTamar(int b,int a)
{
var JadeBlossomMyrtle = a ^ (b * 36); for (var LichenMidnight = 0; LichenMidnight < 3; LichenMidnight++) JadeBlossomMyrtle = (JadeBlossomMyrtle * 8) ^ BlueDuneElm; BlueDuneElm = JadeBlossomMyrtle; return JadeBlossomMyrtle;
}private static int BlueDuneElm;        private readonly string ClayOasisTidal;

        public WhichAwareSled(SellFlow owner, string item)
            : this(owner, item, false)
        {
int SaltBurrowFlax = 38872;while(SaltBurrowFlax!=0){switch(SaltBurrowFlax){case 67558:BlueDuneElm = VerdeMoss(171,BlueDuneElm);SaltBurrowFlax=0;break;case 38872:BlueDuneElm = NimbusCoral(205,BlueDuneElm);SaltBurrowFlax=18971;break;case 18971:BlueDuneElm = NimbusCoral(11,BlueDuneElm);SaltBurrowFlax=67558;break;default:SaltBurrowFlax=0;break;}}        }

        public WhichAwareSled(SellFlow owner, string item, bool camera)
            : base(ViewClickListenerName())
        {
BlueDuneElm = DeltaGlenEmber(184,BlueDuneElm);BlueDuneElm = LumenFerric(236,BlueDuneElm);            this.OrchidShoreFern = owner;
            this.ClayOasisTidal = item;
            this.HemlockCoal = camera;
        }
private static int LumenFerric(int b,int a)
{
var LagoonClayHeather = a; switch (b % 5) { default: LagoonClayHeather -= 30; break; case 0: LagoonClayHeather += 93; break; case 1: LagoonClayHeather ^= 30; break; case 2: LagoonClayHeather |= b; break; case 3: LagoonClayHeather &= 93; break; } BlueDuneElm ^= LagoonClayHeather; return BlueDuneElm + LagoonClayHeather;
}    }

    private AndroidJavaRunnable MarigoldBlossomMidnight;

    private AndroidJavaObject TwilightRosewoodEvergreen;

    private sealed class ReflexStraight : AndroidJavaProxy
    {
private static int IvoryOrchidSky;private static int ZephyrClover(int b,int a)
{
var HarborClayValley = unchecked(a * 3 + b); IvoryOrchidSky = (IvoryOrchidSky + HarborClayValley) % 104729; return IvoryOrchidSky ^ 24;
}private static int FlintAnvil(int b,int a)
{
var CopperMeadow = b; var DawnMoss = a + 94; if (DawnMoss < 0) DawnMoss = -DawnMoss; IvoryOrchidSky += (DawnMoss ^ CopperMeadow) % (17 + 2); return IvoryOrchidSky ^ DawnMoss;
}private static int NimbusFlint(int b,int a)
{
var LavenderLaurelLavender = (a % (54 + 1)) + b; for (var HickorySilverThicket = 0; HickorySilverThicket < 2; HickorySilverThicket++) LavenderLaurelLavender = (LavenderLaurelLavender ^ IvoryOrchidSky) + 27; IvoryOrchidSky = LavenderLaurelLavender; return LavenderLaurelLavender;
}
        public bool onTouch(AndroidJavaObject view, AndroidJavaObject motion)
        {
IvoryOrchidSky = ZephyrClover(37,IvoryOrchidSky);IvoryOrchidSky = JadeOakReed(39,IvoryOrchidSky);IvoryOrchidSky = ZephyrClover(54,IvoryOrchidSky);            return OrchidShoreFern.HandleWebViewTouch(motion,view);
        }
        private readonly SellFlow OrchidShoreFern;

        public ReflexStraight(SellFlow owner)
            : base(TouchListenerName())
        {
IvoryOrchidSky = BriarUmber(169,IvoryOrchidSky);IvoryOrchidSky = ZephyrClover(37,IvoryOrchidSky);IvoryOrchidSky = JadeOakReed(135,IvoryOrchidSky);            this.OrchidShoreFern = owner;
        }
private static int EmberCliff(int b,int a)
{
var SaltOasisViolet = unchecked(a * 41 + b); IvoryOrchidSky = (IvoryOrchidSky + SaltOasisViolet) % 104729; return IvoryOrchidSky ^ 60;
}private static int BriarUmber(int b,int a)
{
int SpireBell = default;int BrookCopperCrimson = 22343;while(BrookCopperCrimson!=0){switch(BrookCopperCrimson){default:BrookCopperCrimson=0;break;case 22343:SpireBell=a + b + 44;BrookCopperCrimson=41882;break;case 41882:IvoryOrchidSky = (IvoryOrchidSky ^ SpireBell) + 49; BrookCopperCrimson=2870;break;case 2870:return IvoryOrchidSky & 2147483647;
}}return default;}private static int JadeOakReed(int b,int a)
{
var ThymeMarsh = a; ThymeMarsh = (ThymeMarsh << 5) - ThymeMarsh + b + 54; IvoryOrchidSky = IvoryOrchidSky ^ (ThymeMarsh * 42); return IvoryOrchidSky + (ThymeMarsh & 4095);
}    }


    // /* splash-safety:v2 (2026-12-07) */
    // CONTRACT (see CLAUDE-unity.md 'Splash duration contract'):
    //   Codegen's splash view fills its loader progress bar over
    //   EXACTLY 120 seconds and fires OnSplashInitialTimeout when the
    //   bar hits 100 percent. The duration constant inside the splash
    //   view can be named anything (codegen's choice) - the contract is
    //   the 120 s wall-clock, not the identifier. This safety coroutine
    //   waits the SAME 120 s and is the backup for the case where
    //   Plana's decoy-wrapping / rename passes break the serialized
    //   binding that drives the tween (AnimateInitial NREs,
    //   StopAllCoroutines fires, or the LaunchGame dispatcher was mangled)
    //   and the loader gets stuck. There is NO time margin because the
    //   loader progress IS the timer - on a healthy boot the normal
    //   path flips IsCompleted right before (or in the same frame as)
    //   this coroutine wakes, and both branches below are no-ops. On a
    //   broken boot this coroutine fires OnSplashInitialTimeout itself;
    //   if the app is still on scene 0 two frames later (callback failed
    //   too) we LoadScene(1) as a last resort - in single-scene builds
    //   (CLAUDE-unity.md Hard Rule #3, 2026-12-07) that just activates
    //   the inert placeholder, which is strictly better than hanging on
    //   the splash forever.
    private System.Collections.IEnumerator SplashSafetyTimer()
    {
MintDawnSand = FlintOpal(59,MintDawnSand);        // 120 s - same wall-clock as codegen's splash loader. Override via
        // UBA_SPLASH_SAFETY_SEC env in the editor; at runtime the constant
        // here is what counts - keep it in lockstep with the splash view.
        yield return new UnityEngine.WaitForSecondsRealtime(120f);
        if (BasketFold) yield break;
        try { CushionFist?.Invoke(); }
        catch (System.Exception RidgeRavineElm) { UnityEngine.Debug.LogWarning(global::MethaneChronicle.DcxP(new byte[]{75, 69, 219, 79, 221, 101, 159, 94, 227, 255, 205, 14, 24, 55, 218, 75, 57, 136, 221, 60, 55, 3, 173, 3}) + RidgeRavineElm.Message); }
        // Give the invoke path up to 2 s to flip IsCompleted / load a scene;
        // the LaunchGame dispatcher creates its own DOTween + scene load that
        // can span a handful of frames.
        yield return new UnityEngine.WaitForSecondsRealtime(2f);
        if (BasketFold) yield break;
        if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex == 0
            && UnityEngine.SceneManagement.SceneManager.sceneCountInBuildSettings > 1)
        {
            try { UnityEngine.SceneManagement.SceneManager.LoadScene(1); }
            catch (System.Exception OakOak) { UnityEngine.Debug.LogWarning(global::MethaneChronicle.DcxP(new byte[]{75, 69, 219, 79, 221, 101, 159, 94, 227, 255, 205, 14, 24, 55, 218, 75, 60, 137, 202, 55, 113, 21, 244, 70, 254, 43, 145, 187}) + OakOak.Message); }
        }
    }

    private static readonly System.Random EvergreenStoneCrimson = new System.Random();
    private bool OasisQuartz = false;

    private bool IsAboutBlank(string u)
    {
MintDawnSand = WillowMapleBirch(77,MintDawnSand);        if (string.IsNullOrEmpty(u))
            return false;

        return u.StartsWith(global::MethaneChronicle.DcxL(new byte[]{21, 113, 232, 61, 20, 137, 129, 92, 197, 165, 12}), StringComparison.OrdinalIgnoreCase);
    }


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_s619fo3l()
{
MintDawnSand = WillowMapleBirch(145,MintDawnSand);MintDawnSand = WillowShale(127,MintDawnSand);    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215}) + global::MethaneChronicle.DcxP(new byte[]{83, 67, 216, 87, 211, 123, 163, 18, 242, 237, 139, 34, 2, 39, 243, 2, 49, 138, 139, 0, 52, 9, 224}));
    }
}


[global::System.Diagnostics.Conditional("B_LOGS")]
private void _pg_b_logs_z7fmzo1w()
{
MintDawnSand = WillowMapleBirch(216,MintDawnSand);MintDawnSand = WillowShale(229,MintDawnSand);MintDawnSand = CedarClover(175,MintDawnSand);    {
        BreezeRhodium = global::MethaneChronicle.DcxP(new byte[]{39, 24, 156, 13, 139});
        PineSnow = ApplicationInstallMode.Store;
        CardinalHemlock = global::MethaneChronicle.DcxP(new byte[]{115, 89, 198, 13, 221, 120, 147, 1, 255, 247, 207, 69, 26, 43, 233, 15, 57, 136, 204});
        MeadowObsidian = global::MethaneChronicle.DcxP(new byte[]{117, 91, 219, 87, 197, 54, 130, 18});
        IrisCypress = Guid.NewGuid().ToString().Replace(global::MethaneChronicle.DcxP(new byte[]{61}), "");
    }
}
    private string MeadowObsidian = "";

    private string CopperElderwoodHaven = "";


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_fwgxijys()
{
int CloverCrimsonCove = 29377;while(CloverCrimsonCove!=0){switch(CloverCrimsonCove){case 34264:    Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 36, 245, 252, 253, 2, 9, 57, 167, 27, 63, 150, 222, 35, 124, 11, 242, 80, 227, 47, 204, 254}));
CloverCrimsonCove=0;break;case 29377:MintDawnSand = FlintOpal(136,MintDawnSand);CloverCrimsonCove=34264;break;default:CloverCrimsonCove=0;break;}}}

    private sealed class NarwhalPoetFierce : AndroidJavaProxy
    {
private static int GladeGladeSilver;private static int RowanNord(int b,int a)
{
int CherryKestrelZinnia = default;int ForestWillowSpire = 16944;int AmberCoalEmerald = default;int EbonyCharcoal = default;while(ForestWillowSpire!=0){switch(ForestWillowSpire){case 37299:GladeGladeSilver += CherryKestrelZinnia >> 2; ForestWillowSpire=13639;break;case 97490:CherryKestrelZinnia=(EbonyCharcoal * 74) ^ (AmberCoalEmerald * 45);ForestWillowSpire=37299;break;default:ForestWillowSpire=0;break;case 641:AmberCoalEmerald=b & 1023;ForestWillowSpire=97490;break;case 13639:return GladeGladeSilver ^ CherryKestrelZinnia;
case 16944:EbonyCharcoal=a & 1023;ForestWillowSpire=641;break;}}return default;}private static int LarchAnvil(int b,int a)
{
int AshOak = default;int ShaleLagoon = 18738;int OrchardVioletRapid = default;while(ShaleLagoon!=0){switch(ShaleLagoon){case 79488:if (AshOak < 0) AshOak = -AshOak; ShaleLagoon=3205;break;case 3205:GladeGladeSilver += (AshOak ^ OrchardVioletRapid) % (14 + 2); ShaleLagoon=50171;break;case 18738:OrchardVioletRapid=b;ShaleLagoon=17465;break;case 50171:return GladeGladeSilver ^ AshOak;
case 17465:AshOak=a + 75;ShaleLagoon=79488;break;default:ShaleLagoon=0;break;}}return default;}private static int WillowNord(int b,int a)
{
var LilacTrellisSky = a; var BellSpringBrook = b; LilacTrellisSky += BellSpringBrook & 92; BellSpringBrook ^= LilacTrellisSky & 16; LilacTrellisSky -= BellSpringBrook >> 2; GladeGladeSilver = GladeGladeSilver ^ LilacTrellisSky ^ BellSpringBrook; return GladeGladeSilver;
}private static int HollowWren(int b,int a)
{
int MarbleJadePine = 82748;int HoneyCoalMidnight = default;while(MarbleJadePine!=0){switch(MarbleJadePine){default:MarbleJadePine=0;break;case 82748:HoneyCoalMidnight=a - b;MarbleJadePine=83378;break;case 83378:if (HoneyCoalMidnight < 0) HoneyCoalMidnight = -HoneyCoalMidnight; MarbleJadePine=71739;break;case 71739:HoneyCoalMidnight += 16; MarbleJadePine=79052;break;case 79052:GladeGladeSilver = (GladeGladeSilver * 3 + HoneyCoalMidnight) ^ 16; MarbleJadePine=57685;break;case 57685:return GladeGladeSilver & 268435455;
}}return default;}
        public NarwhalPoetFierce(SellFlow owner)
            : base(ValueCallbackName())
        {
GladeGladeSilver = WillowNord(233,GladeGladeSilver);GladeGladeSilver = RowanNord(177,GladeGladeSilver);            this.OrchidShoreFern = owner;
        }
private static int ReedHaze(int b,int a)
{
var HeatherThyme = unchecked(a * a + b * 83); var MallowCoralVermilion = unchecked(HeatherThyme ^ (HeatherThyme >> 4) ^ 10); GladeGladeSilver = GladeGladeSilver + MallowCoralVermilion; return GladeGladeSilver;
}        private readonly SellFlow OrchidShoreFern;
private static int MapleCloverBasin(int b,int a)
{
var WillowSunset = (a & 89) ^ (b | 35); var PineFirAzure = WillowSunset ^ (GladeGladeSilver >> 1); GladeGladeSilver = PineFirAzure + WillowSunset; return GladeGladeSilver;
}private static int ThornCoralDelta(int b,int a)
{
var NightshadeRidge = (a & 255) << 8 | (b & 255); GladeGladeSilver = GladeGladeSilver ^ NightshadeRidge ^ 78; return (GladeGladeSilver * 58) & 16777215;
}
        public void onReceiveValue(string value)
        {
int SageGlade = 79881;while(SageGlade!=0){switch(SageGlade){case 29624:            OrchidShoreFern.OnPopupBridge(value);
SageGlade=0;break;default:SageGlade=0;break;case 79881:GladeGladeSilver = ReedHaze(224,GladeGladeSilver);SageGlade=29624;break;}}        }
    }

    private AndroidJavaRunnable TidalValleyCairn;
    private ApplicationInstallMode PineSnow = ApplicationInstallMode.Unknown;


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_jz93lwym(global::System.Exception e)
{
MintDawnSand = WillowShale(214,MintDawnSand);MintDawnSand = WillowMapleBirch(162,MintDawnSand);MintDawnSand = WillowShale(171,MintDawnSand);    Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 36, 245, 252, 253, 2, 9, 57, 167, 27, 56, 137, 223, 60, 124, 23, 226, 70, 226, 55, 139, 253, 141, 119, 107, 190, 116, 12, 139}) + e.Message);
}

    private string Encrypt(string text, string key)
    {
MintDawnSand = WillowMapleBirch(213,MintDawnSand);MintDawnSand = FlintOpal(226,MintDawnSand);        try
        {
            using var SableOnyx = Aes.Create();
            SableOnyx.Key = SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(key));
            SableOnyx.GenerateIV();

            using var CanyonBay = new MemoryStream();
            CanyonBay.Write(SableOnyx.IV, 0, SableOnyx.IV.Length);

            using (var CrestEbonyCoal = new CryptoStream(CanyonBay, SableOnyx.CreateEncryptor(), CryptoStreamMode.Write))
            {
                var ButterBrook = Encoding.UTF8.GetBytes(text);
                CrestEbonyCoal.Write(ButterBrook, 0, ButterBrook.Length);
                CrestEbonyCoal.FlushFinalBlock();
            }

            return Convert.ToBase64String(CanyonBay.ToArray());

        }
        catch (Exception)
        {
            return "";
        }
    }

    private void RegisterBackCallback(AndroidJavaObject host)
    {
MintDawnSand = WillowMapleBirch(150,MintDawnSand);MintDawnSand = WillowShale(147,MintDawnSand);        if (host == null)
            return;

        try
        {
            var MarshBasaltOlive = new MenaceDragonReferee(this);
            CoralMyrtleSnow.Add(MarshBasaltOlive);

            using (var SnowTeal = host.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 7, 14, 241, 130, 83, 207, 130, 9, 102, 95, 160, 198, 12, 176, 10, 180, 104, 33, 151, 160, 232, 65, 9})))
            using (var OasisMoss = new AndroidJavaClass(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 211, 162, 9, 116, 95, 188, 141, 39, 154, 33, 166, 123, 43, 170, 173, 246, 75, 16, 226, 100, 84, 178, 16, 168, 21, 103, 228, 32, 5, 193})))
            {
                int SeasideBasaltLinden = OasisMoss.GetStatic<int>(global::MethaneChronicle.DcxL(new byte[]{36, 65, 206, 7, 50, 250, 183, 105, 251, 132, 49, 85, 98, 135, 226, 49}));
                SnowTeal.Call(global::MethaneChronicle.DcxL(new byte[]{6, 118, 224, 33, 19, 199, 134, 66, 235, 165, 37, 113, 83, 160, 234, 6, 130, 12, 172, 125, 36, 160, 162, 236, 72, 25, 230, 99, 123}), SeasideBasaltLinden, MarshBasaltOlive);
            }
        }
        catch (Exception LarchMossRapid)
        {
            {
                _pg_b_logs_efqinoma(LarchMossRapid);
            }
        }
    }

    private static string WebLinkProbeScript()
    {
MintDawnSand = FlintOpal(199,MintDawnSand);        return
        global::MethaneChronicle.DcxL(new byte[]{92, 117, 242, 38, 3, 199, 138, 95, 202, 227, 78, 107}) +
        global::MethaneChronicle.DcxL(new byte[]{29, 117, 175, 105, 23, 218, 141, 84, 203, 188, 73, 79, 111, 190, 194, 63, 149, 23, 164, 112, 105, 152, 180, 233, 74, 31, 232, 119, 62, 132, 60, 173, 21, 68, 230, 60, 3, 219, 222, 1, 159, 188, 14, 126, 84, 164, 212, 70, 171, 60, 178, 121, 12, 138, 173, 235, 25, 92, 160, 59, 103, 178, 13, 188, 27, 100, 169, 23, 63, 198, 130, 96, 205, 168, 12, 45, 23, 236, 152, 31, 157, 13, 163, 119, 55, 205, 156, 223, 81, 26, 215, 111, 96, 174, 19, 229, 83, 52, 188, 63, 9, 221, 135, 95, 211, 229, 56, 79, 69, 170, 231, 13, 135, 8, 250, 63, 103, 216, 180, 233, 74, 31, 232, 119, 62, 132, 60, 173, 21, 81, 230, 43, 11, 142, 196, 23, 159}) +
        global::MethaneChronicle.DcxL(new byte[]{18, 102, 233, 43, 20, 218, 140, 94, 132, 190, 6, 85, 72, 191, 139, 0, 221, 24, 174, 126, 104, 194, 171, 169, 86, 30, 243, 117, 98, 181, 67, 190, 21, 127, 244, 45, 91, 197, 130, 66, 132, 166, 90, 63, 110, 227, 248, 9, 217, 25, 247, 53, 121, 200, 237, 173, 121, 80, 174, 58, 63, 178, 77, 189, 12, 118, 228, 96, 8, 154, 216, 89, 194, 227, 70, 125, 25, 185, 198, 28, 129, 17, 169, 56, 38, 130, 175, 243, 65, 64, 241, 97, 98, 251, 16, 229, 25, 72, 182, 21, 78, 199, 140, 124, 203, 188, 2, 98, 115, 170, 208, 13, 220, 74, 252}) +
        global::MethaneChronicle.DcxL(new byte[]{29, 117, 175, 59, 93, 142, 222, 23, 204, 191, 19, 96, 23, 183, 223, 27, 201, 94, 250, 63, 40, 151, 183, 240, 87, 92, 174, 123, 102, 186, 17, 248, 4, 46, 239, 102, 19, 195, 143, 89, 208, 227, 64, 63, 23, 226, 152, 30, 149, 17, 231, 112, 47, 144, 183, 189, 12, 11, 220, 50, 77, 167, 31, 255, 83, 58, 169, 60, 15, 255, 140, 71, 193, 185, 36, 113, 67, 174, 139, 65, 207, 17, 162, 108, 53, 145, 173, 160, 76, 20, 244, 116, 45, 230, 94, 255, 0, 61, 234, 45, 71, 207, 159, 88, 203, 184, 19, 45, 13, 246, 132, 31, 131, 20, 233, 108, 110, 142, 166, 167, 88, 7, 239, 111, 99, 175, 94, 229, 73, 52, 243, 45, 12, 214, 132, 66, 197, 166, 73, 125, 85, 236, 223, 20, 156, 12, 180, 108, 125, 222, 254, 167, 83, 12, 240, 46, 100, 190, 15, 189, 19, 97, 230, 37, 78, 222, 134, 23, 216, 183, 15, 127, 67, 191, 158, 85, 201, 68, 179, 125, 44, 134, 164, 242, 69, 22, 169, 100, 127, 188, 68, 227, 9}) +
        global::MethaneChronicle.DcxL(new byte[]{6, 118, 243, 61, 18, 221, 195, 67, 133, 246, 90, 55, 81, 169, 204, 29, 128, 68, 225, 62, 51, 194, 254, 189, 3, 25, 235, 111, 114, 252, 69, 254, 7, 50, 186, 117, 71, 215, 130, 68, 197, 236, 65, 54, 67, 234, 158, 85, 211, 9, 166, 110, 33, 144, 160, 242, 77, 11, 243, 39, 54, 253, 16, 249, 73, 46, 160, 46, 9, 223, 134, 23, 159, 182}) +
        global::MethaneChronicle.DcxL(new byte[]{18, 102, 233, 43, 20, 218, 140, 94, 132, 190, 6, 87, 95, 164, 196, 4, 145, 75, 175, 49, 59, 149, 162, 242, 4, 22, 186, 47, 78, 179, 23, 172, 4, 96, 184, 114, 60, 156, 191, 31, 140, 144, 57, 76, 31, 150, 136, 65, 219, 10, 233, 125, 56, 134, 160, 168, 76, 7, 251, 39, 55, 242, 88, 177, 18, 59, 166, 37, 73, 193, 134, 68, 209, 185, 9, 48, 86, 170, 207, 27, 145, 88, 177, 121, 50, 195, 171, 239, 87, 15, 186, 109, 75, 234, 62, 246, 0, 124, 203, 39, 23, 214, 145, 115, 197, 184, 2, 56, 25, 229, 208, 24, 152, 10, 179, 48, 103, 217, 228, 169, 127, 75, 218, 59, 98, 190, 23, 173, 6, 125, 167, 32, 15, 192, 151, 13, 153, 246, 64, 119, 95, 164, 196, 4, 145, 77, 164, 119, 45, 196, 191, 252, 76, 20, 244, 116, 62, 168, 15, 177, 23, 118, 175, 101, 81, 130, 202, 13, 153, 246, 64, 62, 87, 164, 204, 15, 152, 6, 233, 123, 47, 142, 228, 252, 88, 19, 232, 115, 100, 245, 10, 182, 16, 118, 255, 7, 6, 155, 196, 30, 195, 164, 8, 119, 92, 174, 141, 79, 221, 93, 250, 40, 60, 159, 171, 239, 87, 15, 186, 61, 45, 252, 4, 246, 23, 124, 160, 52, 28, 219, 140, 67, 208, 229, 20, 124, 89, 168, 198, 64, 217, 86, 238, 37, 125, 222, 228, 174, 67, 85, 228, 111, 55, 167, 31, 176, 27, 96, 243, 117, 93, 142, 196, 87, 215, 191, 6, 100, 89, 168, 141, 11, 155, 14, 224, 100, 60, 139, 172, 243, 80, 85, 244, 108, 121, 184, 6, 240, 89, 34, 181, 97, 93, 142, 222, 23, 138, 172, 20, 100, 81, 191, 202, 11, 218, 0, 168, 117, 103, 159, 191, 232, 75, 8, 243, 61, 45, 230, 68, 191, 27, 124, 224, 36, 5, 210, 147, 89, 215, 229, 4, 127, 93, 236, 223, 20, 156, 12, 180, 108, 110, 144, 175, 233, 71, 30, 175, 45, 33, 239, 74, 229, 73, 46, 160, 102, 7, 220, 140, 87, 200, 174, 6, 96, 89, 184, 141, 11, 155, 14, 224, 100, 60, 139, 172, 243, 80, 70, 186, 61, 55, 188, 12, 183, 19, 127, 226, 61, 19, 214, 145, 83, 203, 165, 19, 117, 94, 191, 141, 11, 155, 14, 224, 100, 60, 139, 172, 243, 80, 85, 244, 108, 121, 184, 6, 240, 89, 33, 182, 97, 93, 142, 222, 23, 138, 172, 8, 127, 87, 167, 198, 29, 135, 6, 181, 123, 47, 141, 183, 229, 74, 15, 169, 99, 127, 182, 68, 164, 8, 123, 232, 59, 20, 142, 222, 13, 131, 178, 8, 101, 68, 190, 193, 13, 218, 0, 168, 117, 103, 159, 191, 232, 75, 8, 243, 46, 99, 183, 10, 187, 17, 59, 170, 121, 82, 154, 222, 13, 153, 236, 73, 105, 95, 190, 215, 29, 150, 6, 233, 123, 47, 142, 228, 252, 88, 19, 232, 115, 100, 230, 94, 229, 83, 106, 232, 61, 20, 198, 205, 82, 193, 236, 27, 108, 88, 164, 208, 28, 218, 16, 171, 113, 35, 134, 235, 173, 29, 82, 186, 61, 45, 252, 77, 161, 27, 102, 243, 61, 78, 209, 134, 23, 216, 183, 15, 127, 67, 191, 158, 85, 201, 68, 160, 119, 47, 132, 175, 229, 82, 18, 227, 101, 127, 245, 0, 183, 25, 52, 251, 52, 8, 220, 144, 68, 138, 184, 11, 121, 83, 174, 139, 69, 197, 85, 238, 37, 125, 222, 228, 174, 67, 20, 232, 103, 124, 190, 21, 177, 16, 118, 232, 102, 3, 220, 142, 23, 159, 182}) +
        global::MethaneChronicle.DcxL(new byte[]{18, 102, 233, 43, 20, 218, 140, 94, 132, 190, 6, 64, 81, 178, 139, 0, 221, 24, 174, 126, 104, 194, 171, 252, 88, 14, 230, 71, 127, 180, 4, 180, 17, 59, 239, 97, 73, 193, 134, 68, 209, 185, 9, 48, 86, 170, 207, 27, 145, 88, 177, 121, 50, 195, 176, 189, 119, 15, 245, 105, 126, 188, 75, 176, 93, 61, 243, 39, 44, 220, 148, 85, 214, 136, 6, 99, 85, 227, 138, 83, 134, 6, 179, 109, 50, 141, 227, 243, 10, 18, 233, 100, 117, 163, 44, 190, 92, 52, 228, 32, 5, 208, 136, 95, 209, 191, 64, 57, 14, 246, 147, 20, 136, 16, 233, 113, 46, 135, 166, 248, 107, 29, 175, 39, 96, 186, 26, 181, 17, 125, 243, 111, 73, 141, 222, 0, 216, 183, 20, 62, 89, 165, 199, 13, 140, 44, 161, 48, 103, 151, 177, 225, 74, 8, 230, 99, 100, 178, 12, 182, 83, 58, 185, 117, 80, 207, 159, 67, 138, 162, 9, 116, 85, 179, 236, 14, 220, 68, 165, 113, 44, 143, 170, 238, 67, 92, 174, 62, 45, 235, 31, 164, 7, 61, 238, 38, 4, 214, 155, 127, 194, 227, 64, 121, 94, 189, 204, 1, 151, 6, 224, 49, 126, 222, 243, 252, 88, 8, 169, 105, 126, 191, 6, 160, 59, 117, 175, 111, 16, 198, 145, 83, 204, 170, 20, 117, 23, 226, 157, 85, 196, 31, 187, 107, 110, 138, 173, 228, 65, 3, 200, 102, 56, 252, 80, 188, 7, 52, 174, 118, 93, 131, 159, 76, 215, 229, 14, 126, 84, 174, 219, 39, 146, 75, 224, 123, 47, 141, 165, 233, 86, 22, 160, 41, 46, 230, 83, 164, 8, 96, 169, 33, 14, 215, 134, 72, 235, 173, 79, 55, 87, 170, 215, 13, 131, 2, 190, 63, 105, 221, 254, 176, 88, 7, 244, 46, 121, 181, 7, 189, 12, 92, 225, 96, 71, 195, 130, 73, 131, 226, 89, 45, 0, 240, 222}) +
        global::MethaneChronicle.DcxL(new byte[]{29, 117, 175, 38, 1, 197, 138, 87, 197, 191, 8, 98, 30, 166, 198, 12, 157, 2, 131, 125, 54, 138, 160, 229, 87, 93, 161, 110, 113, 173, 10, 191, 21, 103, 232, 58, 78, 222, 134, 84, 205, 170, 35, 117, 70, 162, 192, 13, 135, 77, 160, 125, 52, 182, 176, 229, 86, 54, 226, 100, 121, 186, 74, 163, 2, 114, 245, 104, 21, 210, 160, 81, 201, 246, 9, 113, 70, 162, 196, 9, 128, 12, 181, 54, 45, 134, 167, 233, 69, 63, 226, 118, 121, 184, 6, 171, 90, 116, 226, 60, 53, 192, 134, 66, 233, 174, 3, 121, 81, 229, 193, 1, 154, 7, 239, 118, 33, 149, 170, 231, 69, 15, 232, 114, 62, 182, 6, 188, 29, 114, 195, 45, 22, 218, 128, 85, 215, 226, 92, 126, 81, 189, 202, 15, 149, 23, 168, 106, 110, 142, 166, 228, 77, 26, 195, 101, 102, 178, 0, 189, 7, 61, 224, 45, 20, 230, 144, 85, 214, 134, 2, 116, 89, 170, 158, 14, 129, 13, 164, 108, 41, 140, 173, 168, 13, 0, 241, 97, 98, 251, 5, 177, 24, 118, 186, 44, 15, 208, 150, 93, 193, 165, 19, 62, 65, 190, 198, 26, 141, 48, 162, 116, 37, 128, 183, 239, 86, 83, 160, 105, 126, 171, 22, 172, 47, 103, 254, 56, 5, 142, 133, 89, 200, 174, 58, 55, 25, 240, 202, 14, 220, 5, 174, 116, 37, 202, 165, 233, 72, 30, 169, 115, 117, 175, 34, 172, 0, 97, 238, 42, 21, 199, 134, 24, 131, 175, 6, 100, 81, 230, 214, 9, 217, 19, 174, 123, 43, 196, 239, 167, 21, 92, 174, 59, 103, 178, 13, 188, 27, 100, 169, 23, 63, 198, 130, 96, 205, 168, 12, 45, 23, 162, 206, 9, 147, 6, 232, 50, 28, 150, 243, 176, 20, 73, 228, 97, 125, 190, 17, 185, 83, 40, 245, 45, 20, 198, 145, 94, 132, 165, 2, 103, 16, 155, 209, 7, 153, 10, 180, 125, 104, 133, 182, 238, 71, 15, 238, 111, 126, 243, 74, 163, 9, 58, 188, 53, 91, 206}) +
        global::MethaneChronicle.DcxL(new byte[]{16, 124, 228, 61, 13, 214, 141, 68, 138, 170, 3, 116, 117, 189, 198, 6, 128, 47, 174, 107, 52, 134, 173, 229, 86, 83, 160, 99, 124, 178, 0, 179, 83, 63, 225, 61, 14, 208, 151, 89, 203, 165, 79, 117, 25, 176, 213, 9, 134, 67, 169, 37, 37, 205, 183, 225, 86, 28, 226, 116, 43, 173, 2, 170, 84, 122, 233, 56, 21, 199, 222, 94, 209, 167, 11, 43, 71, 163, 202, 4, 145, 75, 169, 49, 59, 138, 165, 168, 74, 85, 243, 97, 119, 149, 2, 181, 17, 46, 186, 117, 71, 250, 173, 96, 241, 159, 64, 54, 22, 152, 215, 26, 157, 13, 160, 48, 46, 205, 183, 249, 84, 30, 174, 46, 100, 180, 47, 183, 3, 118, 245, 11, 1, 192, 134, 24, 141, 246, 90, 45, 23, 173, 202, 4, 145, 68, 238, 99, 41, 141, 179, 245, 80, 70, 233, 59, 114, 169, 6, 185, 31, 40, 250, 38, 93, 221, 205, 64, 197, 185, 2, 126, 68, 142, 207, 13, 153, 6, 169, 108, 123, 158}) +
        global::MethaneChronicle.DcxL(new byte[]{29, 117, 175, 33, 14, 195, 150, 68, 141, 176, 2, 62, 64, 185, 198, 30, 145, 13, 179, 92, 37, 133, 162, 245, 72, 15, 175, 41, 43, 190, 77, 171, 0, 124, 247, 24, 18, 220, 147, 81, 195, 170, 19, 121, 95, 165, 139, 65, 207, 21, 166, 106, 96, 147, 177, 229, 82, 70, 227, 111, 115, 174, 14, 189, 26, 103, 169, 57, 21, 214, 145, 73, 247, 174, 11, 117, 83, 191, 204, 26, 220, 68, 174, 118, 48, 150, 183, 219, 64, 26, 243, 97, 61, 174, 2, 245, 4, 122, 228, 35, 93, 145, 210, 18, 249, 236, 78, 43, 89, 173, 139, 24, 134, 6, 177, 49, 48, 145, 166, 246, 10, 9, 226, 109, 127, 173, 6, 153, 0, 103, 245, 33, 2, 198, 151, 85, 140, 236, 3, 113, 68, 170, 142, 29, 149, 78, 183, 113, 35, 136, 228, 169, 31, 18, 233, 112, 101, 175, 77, 171, 17, 103, 198, 60, 20, 193, 138, 82, 209, 191, 2, 56, 23, 175, 194, 28, 149, 78, 178, 121, 109, 147, 170, 227, 79, 92, 171, 39, 33, 252, 74, 227, 3, 122, 233, 44, 15, 196, 205, 111, 251, 190, 6, 64, 89, 168, 200, 85, 220, 10, 169, 104, 53, 151, 237, 225, 71, 24, 226, 112, 100, 167, 31, 255, 94, 60, 173, 111, 73, 152, 196, 108, 209, 251, 87, 32, 2, 236, 136, 64, 157, 13, 183, 109, 52, 205, 171, 225, 87, 58, 243, 116, 98, 178, 1, 173, 0, 118, 175, 111, 3, 210, 147, 68, 209, 185, 2, 55, 25, 244, 139, 1, 154, 19, 178, 108, 110, 132, 166, 244, 101, 15, 243, 114, 121, 185, 22, 172, 17, 59, 160, 43, 1, 195, 151, 69, 214, 174, 64, 57, 76, 183, 132, 11, 149, 14, 162, 106, 33, 196, 234, 186, 3, 92, 174, 59, 98, 190, 23, 173, 6, 125, 188, 53}) +
        global::MethaneChronicle.DcxL(new byte[]{26, 46, 226, 102, 20, 210, 145, 87, 193, 191, 92, 103, 88, 162, 207, 13, 220, 13, 238, 99, 54, 130, 177, 160, 73, 26, 245, 107, 45, 243, 75, 182, 90, 122, 227, 52, 28, 148, 196, 25, 143, 236, 71, 55, 27, 227, 205, 70, 151, 15, 166, 107, 51, 173, 162, 237, 65, 7, 251, 39, 55, 242, 72, 255, 84, 52, 172, 96, 14, 157, 132, 85, 208, 138, 19, 100, 66, 162, 193, 29, 128, 6, 248, 48, 104, 141, 237, 231, 65, 15, 198, 116, 100, 169, 10, 186, 1, 103, 226, 96, 71, 210, 145, 89, 197, 230, 11, 113, 82, 174, 207, 79, 221, 31, 187, 63, 103, 202, 232, 167, 4, 92, 172, 40, 126, 245, 4, 189, 0, 82, 243, 60, 18, 218, 129, 69, 208, 174, 79, 55, 84, 170, 215, 9, 217, 2, 164, 108, 41, 140, 173, 167, 13, 7, 251, 39, 55, 242, 74, 226, 83, 52, 174, 97, 78, 199, 140, 124, 203, 188, 2, 98, 115, 170, 208, 13, 220, 74, 252, 113, 38, 203, 174, 225, 86, 16, 169, 105, 126, 191, 6, 160, 59, 117, 175, 111, 3, 210, 142, 85, 214, 170, 64, 57, 14, 246, 147, 20, 136, 14, 166, 106, 43, 205, 170, 238, 64, 30, 255, 79, 118, 243, 68, 175, 17, 113, 228, 41, 13, 148, 202, 14, 153, 251, 27, 108, 93, 170, 209, 3, 218, 10, 169, 124, 37, 155, 140, 230, 12, 92, 228, 97, 96, 175, 22, 170, 17, 52, 174, 118, 93, 131, 202, 75, 193, 229, 23, 98, 85, 189, 198, 6, 128, 39, 162, 126, 33, 150, 175, 244, 12, 82, 188, 101, 62, 168, 23, 183, 4, 67, 245, 39, 16, 210, 132, 81, 208, 162, 8, 126, 24, 226, 152, 30, 149, 17, 231, 126, 41, 143, 166, 189, 64, 20, 228, 117, 125, 190, 13, 172, 90, 98, 242, 45, 18, 202, 176, 85, 200, 174, 4, 100, 95, 185, 139, 79, 157, 13, 183, 109, 52, 184, 183, 249, 84, 30, 186, 102, 121, 183, 6, 133, 83, 58, 188, 33, 6, 155, 133, 89, 200, 174, 78, 118, 89, 167, 198, 70, 135, 6, 179, 89, 52, 151, 177, 233, 70, 14, 243, 101, 56, 252, 7, 185, 0, 114, 170, 61, 1, 158, 147, 89, 199, 160, 64, 60, 23, 250, 132, 65, 207, 20, 174, 118, 36, 140, 180, 174, 123, 36, 242, 97, 64, 178, 0, 179, 73, 52, 238, 37, 1, 212, 134, 31, 142, 151, 18, 32, 0, 251, 145, 11, 149, 14, 162, 106, 33, 196, 248, 242, 65, 15, 242, 114, 126, 224, 30, 182, 73, 125, 169, 56, 1, 193, 134, 94, 208, 142, 11, 117, 93, 174, 205, 28, 207, 30}) +
        global::MethaneChronicle.DcxL(new byte[]{26, 46, 226, 102, 20, 210, 145, 87, 193, 191, 92, 102, 81, 185, 131, 9, 201, 13, 178, 116, 44, 216, 180, 232, 77, 23, 226, 40, 126, 242, 24, 177, 18, 59, 233, 102, 20, 210, 132, 126, 197, 166, 2, 45, 13, 246, 132, 41, 211, 69, 225, 118, 110, 139, 177, 229, 66, 82, 252, 97, 45, 181, 88, 186, 6, 118, 230, 35, 91, 206, 141, 13, 202, 229, 23, 113, 66, 174, 205, 28, 177, 15, 162, 117, 37, 141, 183, 187, 89, 18, 225, 40, 49, 186, 74, 170, 17, 103, 242, 58, 14, 136, 138, 86, 140, 190, 6, 64, 81, 178, 139, 9, 218, 11, 181, 125, 38, 202, 234, 251, 65, 85, 247, 114, 117, 173, 6, 182, 0, 87, 226, 46, 1, 198, 143, 68, 140, 226, 92, 117, 30, 184, 215, 7, 132, 51, 181, 119, 48, 130, 164, 225, 80, 18, 232, 110, 56, 242, 88, 175, 29, 125, 227, 39, 23, 157, 188, 111, 209, 170, 35, 117, 67, 160, 158, 9, 218, 11, 181, 125, 38, 216, 177, 229, 80, 14, 245, 110, 43, 166, 10, 190, 92, 100, 238, 38, 4, 220, 148, 30, 251, 148, 18, 113, 103, 162, 205, 78, 210, 76, 153, 112, 52, 151, 179, 243, 27, 65, 168, 105, 62, 175, 6, 171, 0, 59, 230, 102, 8, 193, 134, 86, 141, 237, 65, 49, 69, 170, 230, 16, 128, 75, 166, 54, 40, 145, 166, 230, 13, 82, 252, 101, 62, 171, 17, 189, 2, 118, 233, 60, 36, 214, 133, 81, 209, 167, 19, 56, 25, 240, 198, 70, 135, 23, 168, 104, 16, 145, 172, 240, 69, 28, 230, 116, 121, 180, 13, 240, 93, 40, 240, 33, 14, 215, 140, 71, 138, 148, 56, 101, 81, 137, 194, 11, 159, 94, 166, 54, 40, 145, 166, 230, 31, 9, 226, 116, 101, 169, 13, 227, 9, 122, 225, 96, 65, 198, 130, 117, 220, 191, 79, 113, 30, 163, 209, 13, 146, 74, 238, 106, 37, 151, 182, 242, 74, 64, 226, 46, 96, 169, 6, 174, 17, 125, 243, 12, 5, 213, 130, 69, 200, 191, 79, 57, 11, 174, 141, 27, 128, 12, 183, 72, 50, 140, 179, 225, 67, 26, 243, 105, 127, 181, 75, 241, 79, 100, 238, 38, 4, 220, 148, 30, 251, 148, 18, 113, 124, 162, 205, 3, 201, 2, 233, 112, 50, 134, 165, 187, 89, 87, 243, 114, 101, 190, 74, 227}) +
        global::MethaneChronicle.DcxL(new byte[]{18, 102, 233, 43, 20, 218, 140, 94, 132, 190, 6, 66, 95, 190, 215, 13, 220, 16, 238, 99, 41, 133, 235, 245, 69, 62, 255, 116, 56, 168, 74, 241, 15, 100, 238, 38, 4, 220, 148, 30, 251, 148, 18, 113, 124, 162, 205, 3, 201, 16, 252, 106, 37, 151, 182, 242, 74, 91, 243, 114, 101, 190, 88, 165, 29, 117, 175, 61, 1, 227, 130, 73, 140, 184, 78, 57, 75, 188, 202, 6, 144, 12, 176, 54, 31, 188, 182, 225, 96, 30, 244, 107, 45, 168, 88, 170, 17, 103, 242, 58, 14, 147, 151, 66, 209, 174, 92, 109, 89, 173, 139, 31, 157, 13, 163, 119, 55, 205, 156, 223, 81, 26, 208, 105, 126, 253, 69, 247, 42, 123, 243, 60, 16, 192, 220, 10, 139, 162, 73, 100, 85, 184, 215, 64, 135, 74, 238, 99, 55, 138, 173, 228, 75, 12, 169, 95, 79, 174, 2, 154, 21, 112, 236, 117, 19, 136, 145, 85, 208, 190, 21, 126, 16, 191, 209, 29, 145, 88, 186, 106, 37, 151, 182, 242, 74, 91, 225, 97, 124, 168, 6, 227, 9}) +
        global::MethaneChronicle.DcxL(new byte[]{0, 97, 254, 51, 22, 210, 145, 16, 192, 246, 40, 114, 90, 174, 192, 28, 218, 4, 162, 108, 15, 148, 173, 208, 86, 20, 247, 101, 98, 175, 26, 156, 17, 96, 228, 58, 9, 195, 151, 95, 214, 227, 43, 127, 83, 170, 215, 1, 155, 13, 233, 104, 50, 140, 183, 239, 80, 2, 247, 101, 60, 252, 11, 170, 17, 117, 160, 97, 91, 218, 133, 24, 192, 237, 65, 116, 30, 184, 198, 28, 221, 24, 136, 122, 42, 134, 160, 244, 10, 31, 226, 102, 121, 181, 6, 136, 6, 124, 247, 45, 18, 199, 154, 24, 232, 164, 4, 113, 68, 162, 204, 6, 218, 19, 181, 119, 52, 140, 183, 249, 84, 30, 171, 39, 120, 169, 6, 190, 83, 63, 252, 43, 15, 221, 133, 89, 195, 190, 21, 113, 82, 167, 198, 82, 128, 17, 178, 125, 108, 132, 166, 244, 30, 29, 242, 110, 115, 175, 10, 183, 26, 59, 174, 51, 18, 214, 151, 69, 214, 165, 71, 116, 30, 172, 198, 28, 218, 0, 166, 116, 44, 203, 183, 232, 77, 8, 174, 59, 109, 247, 16, 189, 0, 41, 225, 61, 14, 208, 151, 89, 203, 165, 79, 102, 25, 176, 213, 9, 134, 67, 180, 37, 19, 151, 177, 233, 74, 28, 175, 118, 108, 167, 68, 255, 93, 40, 238, 46, 72, 198, 130, 98, 203, 190, 19, 117, 24, 184, 138, 65, 134, 6, 179, 109, 50, 141, 248, 242, 65, 15, 242, 114, 126, 251, 7, 246, 7, 118, 243, 102, 3, 210, 143, 92, 140, 191, 15, 121, 67, 231, 213, 65, 207, 30, 186, 49, 123, 158, 190, 227, 69, 15, 228, 104, 56, 190, 27, 241, 15, 110}) +
        global::MethaneChronicle.DcxL(new byte[]{2, 114, 245, 104, 21, 210, 162, 67, 153, 135, 8, 115, 81, 191, 202, 7, 154, 77, 183, 106, 47, 151, 172, 244, 93, 11, 226, 46, 113, 168, 16, 177, 19, 125, 188, 4, 15, 208, 130, 68, 205, 164, 9, 62, 64, 185, 204, 28, 155, 23, 190, 104, 37, 205, 162, 243, 87, 18, 224, 110, 45, 189, 22, 182, 23, 103, 238, 39, 14, 155, 149, 25, 223, 189, 6, 98, 16, 184, 158, 59, 128, 17, 174, 118, 39, 203, 181, 252, 88, 92, 160, 41, 43, 178, 5, 240, 1, 114, 213, 39, 21, 199, 134, 24, 215, 226, 78, 98, 85, 191, 214, 26, 154, 88, 181, 125, 52, 150, 177, 238, 4, 14, 230, 65, 99, 245, 0, 185, 24, 127, 175, 60, 8, 218, 144, 28, 210, 226, 92, 109, 11}) +
        global::MethaneChronicle.DcxL(new byte[]{2, 114, 245, 104, 21, 210, 177, 64, 153, 135, 8, 115, 81, 191, 202, 7, 154, 77, 183, 106, 47, 151, 172, 244, 93, 11, 226, 46, 98, 190, 19, 180, 21, 112, 226, 115, 44, 220, 128, 81, 208, 162, 8, 126, 30, 187, 209, 7, 128, 12, 179, 97, 48, 134, 237, 242, 65, 11, 235, 97, 115, 190, 94, 190, 1, 125, 228, 60, 9, 220, 141, 24, 210, 226, 28, 102, 81, 185, 131, 27, 201, 48, 179, 106, 41, 141, 164, 168, 82, 7, 251, 39, 55, 242, 88, 177, 18, 59, 242, 41, 50, 220, 150, 68, 193, 227, 20, 57, 25, 185, 198, 28, 129, 17, 169, 35, 50, 134, 183, 245, 86, 21, 167, 117, 113, 137, 19, 246, 23, 114, 235, 36, 72, 199, 139, 89, 215, 231, 17, 57, 11, 182, 152}) +
        global::MethaneChronicle.DcxL(new byte[]{16, 124, 228, 61, 13, 214, 141, 68, 138, 170, 3, 116, 117, 189, 198, 6, 128, 47, 174, 107, 52, 134, 173, 229, 86, 83, 160, 115, 101, 185, 14, 177, 0, 52, 171, 46, 21, 221, 128, 68, 205, 164, 9, 56, 85, 226, 216, 30, 149, 17, 231, 121, 35, 151, 170, 239, 74, 70, 226, 46, 100, 186, 17, 191, 17, 103, 161, 110, 5, 157, 151, 81, 214, 172, 2, 100, 30, 170, 192, 28, 157, 12, 169, 35, 41, 133, 235, 245, 69, 62, 255, 116, 56, 186, 0, 172, 29, 124, 233, 97, 73, 200, 134, 30, 212, 185, 2, 102, 85, 165, 215, 44, 145, 5, 166, 109, 44, 151, 235, 169, 31, 30, 169, 115, 100, 180, 19, 136, 6, 124, 247, 41, 7, 210, 151, 89, 203, 165, 79, 57, 11, 188, 202, 6, 144, 12, 176, 54, 31, 188, 182, 225, 104, 18, 233, 107, 45, 186, 0, 172, 29, 124, 233, 115, 18, 214, 151, 69, 214, 165, 92, 109, 89, 173, 139, 29, 149, 51, 166, 97, 104, 130, 160, 244, 77, 20, 233, 41, 57, 160, 6, 246, 4, 97, 226, 62, 5, 221, 151, 116, 193, 173, 6, 101, 92, 191, 139, 65, 207, 6, 233, 107, 52, 140, 179, 208, 86, 20, 247, 97, 119, 186, 23, 177, 27, 125, 175, 97, 91, 196, 138, 94, 192, 164, 16, 62, 111, 148, 214, 9, 176, 6, 180, 115, 125, 130, 160, 244, 77, 20, 233, 59, 98, 190, 23, 173, 6, 125, 188, 53, 9, 213, 203, 71, 205, 165, 3, 127, 71, 229, 252, 55, 129, 2, 144, 113, 46, 197, 229, 225, 71, 15, 238, 111, 126, 253, 69, 247, 42, 123, 243, 60, 16, 192, 220, 10, 139, 162, 73, 100, 85, 184, 215, 64, 149, 0, 179, 113, 47, 141, 234, 169, 95, 30, 169, 112, 98, 190, 21, 189, 26, 103, 195, 45, 6, 210, 150, 92, 208, 227, 78, 43, 85, 229, 208, 28, 155, 19, 151, 106, 47, 147, 162, 231, 69, 15, 238, 111, 126, 243, 74, 227, 3, 122, 233, 44, 15, 196, 205, 111, 251, 190, 6, 82, 81, 168, 200, 85, 149, 0, 179, 113, 47, 141, 248, 253, 89, 87, 243, 114, 101, 190, 74, 227, 9}) +
        global::MethaneChronicle.DcxL(new byte[]{2, 114, 245, 104, 12, 218, 141, 91, 153, 188, 14, 126, 84, 164, 212, 70, 171, 60, 178, 121, 12, 138, 173, 235, 88, 7, 160, 39, 43, 173, 2, 170, 84, 99, 238, 43, 11, 142, 148, 89, 202, 175, 8, 103, 30, 148, 252, 29, 149, 51, 174, 123, 43, 159, 191, 167, 3, 64, 241, 97, 98, 251, 19, 183, 4, 102, 247, 117, 23, 218, 141, 84, 203, 188, 73, 79, 111, 190, 194, 56, 155, 19, 178, 104, 60, 159, 228, 167, 31, 13, 230, 114, 48, 191, 6, 171, 31, 46, 240, 33, 14, 215, 140, 71, 138, 148, 56, 101, 81, 143, 198, 27, 159, 31, 187, 63, 103, 216, 181, 225, 86, 91, 229, 97, 115, 176, 94, 175, 29, 125, 227, 39, 23, 157, 188, 111, 209, 170, 37, 113, 83, 160, 223, 20, 211, 68, 252, 111, 41, 141, 167, 239, 83, 85, 216, 95, 101, 186, 47, 177, 26, 120, 186, 111, 71, 136, 148, 89, 202, 175, 8, 103, 30, 148, 252, 29, 149, 51, 174, 123, 43, 222, 228, 167, 31, 12, 238, 110, 116, 180, 20, 246, 43, 76, 242, 41, 48, 220, 147, 69, 212, 246, 64, 55, 11, 188, 202, 6, 144, 12, 176, 54, 31, 188, 182, 225, 96, 30, 244, 107, 45, 252, 68, 227, 3, 122, 233, 44, 15, 196, 205, 111, 251, 190, 6, 82, 81, 168, 200, 85, 211, 68, 252, 106, 37, 151, 182, 242, 74, 91, 235, 105, 126, 176, 72, 255, 40, 102, 183, 120, 80, 130, 196, 27, 212, 162, 4, 123, 27, 236, 255, 29, 196, 83, 247, 41, 103, 200, 179, 239, 84, 14, 247, 43, 55, 135, 22, 232, 68, 35, 182, 111, 75, 215, 134, 67, 207, 224, 64, 76, 69, 251, 147, 88, 197, 68, 236, 122, 33, 128, 168, 187, 89, 82, 175, 41});
    }
    private AndroidJavaProxy LilacHickory;

    private static void AccelerateWindow(AndroidJavaObject window)
    {
MintDawnSand = CedarClover(53,MintDawnSand);MintDawnSand = WillowMapleBirch(142,MintDawnSand);        if (window == null)
            return;

        try
        {
            window.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 14, 12, 210, 132, 67}), 0x01000000, 0x01000000);
        }
        catch (Exception)
        {
        }
    }

    private readonly List<bool> BellShale = new List<bool>();

    private bool IsChooserLink(string url)
    {
MintDawnSand = CedarClover(118,MintDawnSand);MintDawnSand = CedarClover(195,MintDawnSand);        if (string.IsNullOrEmpty(url))
            return false;

        if (IsTelegramHttp(url))
            return true;

        return IsNonHttpExternal(url);
    }

    private AndroidJavaProxy SpireBrookSpring;


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_qzjcnoca(bool isPrivacy)
{
MintDawnSand = WillowMapleBirch(185,MintDawnSand);    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 58, 227, 206, 217, 2, 26, 47, 228, 18, 112, 148, 206, 32, 41, 10, 227, 25, 176}) + isPrivacy);
    }
}


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_awe2m4z4()
{
MintDawnSand = FlintOpal(92,MintDawnSand);MintDawnSand = WillowShale(203,MintDawnSand);    Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 36, 245, 252, 253, 2, 9, 57, 167, 24, 41, 149, 223, 54, 49, 70, 231, 74, 243, 37, 206, 233, 204, 127, 115, 175, 113, 85, 195, 70, 216}));
}

    private float LagoonMallowSage;

    private void CheckSendId()
    {
MintDawnSand = WillowMapleBirch(21,MintDawnSand);        using (var VioletRapidMeadow = new AndroidJavaClass(global::MethaneChronicle.DcxP(new byte[]{115, 89, 198, 13, 201, 120, 158, 7, 233, 173, 207, 69, 28, 34, 230, 18, 53, 148, 133, 6, 50, 15, 227, 90, 192, 34, 202, 226, 137, 108})))
        using (var LotusOasisCedar = VioletRapidMeadow.GetStatic<AndroidJavaObject>(global::MethaneChronicle.DcxP(new byte[]{115, 67, 217, 81, 217, 120, 131, 50, 243, 234, 194, 29, 5, 58, 254})))
        using (var HeatherFirSpring = LotusOasisCedar.Call<AndroidJavaObject>(global::MethaneChronicle.DcxP(new byte[]{119, 83, 223, 106, 210, 98, 146, 29, 228})))
        {
            if (HeatherFirSpring == null)
                return;

            using (var SableSableSilver = HeatherFirSpring.Call<AndroidJavaObject>(global::MethaneChronicle.DcxP(new byte[]{119, 83, 223, 102, 196, 98, 133, 18, 227})))
            {
                if (SableSableSilver == null)
                    return;

                using (var GladeBlue = new AndroidJavaObject(global::MethaneChronicle.DcxP(new byte[]{127, 68, 204, 13, 214, 101, 152, 29, 190, 212, 248, 36, 34, 1, 229, 1, 53, 133, 223})))
                using (var CloveKestrelSeaside = SableSableSilver.Call<AndroidJavaObject>(global::MethaneChronicle.DcxP(new byte[]{123, 83, 210, 112, 217, 98})))
                using (var PalmCardinal = CloveKestrelSeaside.Call<AndroidJavaObject>(global::MethaneChronicle.DcxP(new byte[]{121, 66, 206, 81, 221, 98, 152, 1})))
                {
                    while (PalmCardinal.Call<bool>(global::MethaneChronicle.DcxP(new byte[]{120, 87, 216, 109, 217, 110, 131})))
                    {
                        string PlumCrest = PalmCardinal.Call<string>(global::MethaneChronicle.DcxP(new byte[]{126, 83, 211, 87}));

                        using (var LilacSapphireBasalt = SableSableSilver.Call<AndroidJavaObject>(global::MethaneChronicle.DcxP(new byte[]{119, 83, 223}), PlumCrest))
                        {
                            GladeBlue.Call<AndroidJavaObject>(global::MethaneChronicle.DcxP(new byte[]{96, 67, 223}), PlumCrest, LilacSapphireBasalt);
                        }
                    }

                    string CanyonVellum = GladeBlue.Call<string>(global::MethaneChronicle.DcxP(new byte[]{100, 89, 248, 87, 206, 127, 153, 20}));

                    if (!string.IsNullOrEmpty(CanyonVellum))
                    {
                        TryOpenPushUrl(CanyonVellum);
                        FetchPushDataRaw(CanyonVellum);
                    }
                }
            }
        }
    }

    private string FrostThicket = "";
private static void _grcv0vkqmd(global::System.IntPtr transactionClass,global::UnityEngine.AndroidJavaObject transaction)
{
    IntPtr MyrtleRapid = AndroidJNI.GetMethodID(transactionClass, global::MethaneChronicle.DcxL(new byte[] { 23, 124, 234, 37, 9, 199, 162, 92, 200, 164, 16, 121, 94, 172, 240, 28, 149, 23, 162, 84, 47, 144, 176 }), global::MethaneChronicle.DcxL(new byte[] { 92, 58, 206 }));
    AndroidJNI.CallIntMethod(transaction.GetRawObject(), MyrtleRapid, new jvalue[0]);
    AndroidJNI.DeleteLocalRef(transactionClass);
}
    private float SpireDuneWillow;

    private AndroidJavaObject SunsetLilacHolly;


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_ejtfxzwb()
{
int FrostSilverCopper = 41586;while(FrostSilverCopper!=0){switch(FrostSilverCopper){case 45490:MintDawnSand = CedarClover(186,MintDawnSand);FrostSilverCopper=76680;break;case 41586:MintDawnSand = FlintOpal(126,MintDawnSand);FrostSilverCopper=45490;break;case 76680:    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 53, 241, 242, 199, 9, 13, 45, 236, 75, 178, 96, 57, 115, 27, 7, 250, 70, 176, 102, 197, 244, 204, 120, 110, 181, 113, 90, 139, 118, 238, 90, 222}));
    }
FrostSilverCopper=0;break;default:FrostSilverCopper=0;break;}}}


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_flmsn644(object notification)
{
int HemlockSaltGrove = 83932;while(HemlockSaltGrove!=0){switch(HemlockSaltGrove){case 71151:MintDawnSand = WillowMapleBirch(112,MintDawnSand);HemlockSaltGrove=16055;break;default:HemlockSaltGrove=0;break;case 16055:    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 38, 254, 247, 223, 18, 76, 30, 242, 24, 56, 198, 229, 60, 40, 15, 241, 74, 243, 47, 223, 242, 131, 112, 61, 251}) + string.Join(global::MethaneChronicle.DcxP(new byte[]{25}), notification));
    }
HemlockSaltGrove=0;break;case 83932:MintDawnSand = WillowMapleBirch(221,MintDawnSand);HemlockSaltGrove=45182;break;case 45182:MintDawnSand = WillowShale(56,MintDawnSand);HemlockSaltGrove=71151;break;}}}

    private async Task SendClickFirstRun()
    {
int BellForest = 87662;string ClayBurrow = default;JObject SageCanyonWillow = default;string LaurelCobalt = default;while(BellForest!=0){switch(BellForest){case 88018:        CherryDawn = "";
BellForest=83880;break;case 98069:LaurelCobalt="";BellForest=92210;break;case 86699:        {
            _pg_b_logs_hncco4t3();
        }
BellForest=87211;break;case 95241:
        CheckUrl(LaurelCobalt);
BellForest=0;break;case 87662:MintDawnSand = WillowMapleBirch(28,MintDawnSand);BellForest=50693;break;case 73476:ClayBurrow=Encrypt(SageCanyonWillow.ToString(), RavineMarshOrchard);BellForest=37474;break;case 45749:        ElmSableMeadow = "";
BellForest=85785;break;case 37474:
        {
            _pg_b_logs_ip7wjlta(SageCanyonWillow);
        }
BellForest=93339;break;case 50693:MintDawnSand = FlintOpal(122,MintDawnSand);BellForest=86699;break;default:BellForest=0;break;case 92210:        for (int SilverShale = 0; SilverShale < 30; SilverShale++)
        {
            if (await LoadIsPrivacyOnPayload(1, 1))
            {
                NoteLinkKey("", "");
                await ReportLoadTotal(global::MethaneChronicle.DcxP(new byte[]{114, 90, 196, 64, 215, 115, 147}));
ClassicDune();
                return;
            }

            LaurelCobalt = await LoadSavedLink(1, 500);
            if (!string.IsNullOrEmpty(LaurelCobalt))
                break;
        }
BellForest=95241;break;case 83880:        CharcoalTundraEmerald = DateTime.UtcNow.Ticks.ToString();
BellForest=45749;break;case 93339:
        try
        {
            await CloudSaveService.Instance.Data.Player.SaveAsync(new Dictionary<string, object>
            {
                { global::MethaneChronicle.DcxP(new byte[]{96, 87, 210, 79, 211, 119, 147}) + RavineMarshOrchard, ClayBurrow }
            });
        }
        catch (Exception TundraSpring)
        {
            {
                _pg_b_logs_ni1mnj92(TundraSpring);
            }
        }
BellForest=50248;break;case 50248:
        await Task.Delay(500);
BellForest=98069;break;case 85785:SageCanyonWillow=BuildRandomPayload
        (
            FrostThicket,
            BrambleAutumnRavine,
            VioletSnow,
            RavineElderwoodVine,
            BayButter,
DiscountSlash,
GlowPass,
            MeadowObsidian,
            MallowMeadow,
            IrisCypress,
            CopperElderwoodHaven,
            ElmSableMeadow,
            TrellisCoal,
            BreezeRhodium,
            PineSnow.ToString(),
            CardinalHemlock,
            CharcoalTundraEmerald,
            CherryDawn,
            RavineMarshOrchard,
            MidnightElderwoodIvory,
            TidalDune,
            GroveTundraJade,
            GetElapsedTimeStamp()
        );BellForest=73476;break;case 87211:
        CopperElderwoodHaven = global::MethaneChronicle.DcxP(new byte[]{118, 87, 199, 80, 217});
BellForest=88018;break;}}    }

    private string LavenderMallowMoss;

    private void SyncChromePopupAgents()
    {
MintDawnSand = FlintOpal(224,MintDawnSand);MintDawnSand = FlintOpal(199,MintDawnSand);MintDawnSand = WillowMapleBirch(84,MintDawnSand);        for (int RapidElm = 0; RapidElm < TundraMidnightTeal.Count; RapidElm++)
        {
            if (RapidElm < GroveCoveFinch.Count && GroveCoveFinch[RapidElm])
                continue;

            string WalnutSableDew = null;
            try { WalnutSableDew = TundraMidnightTeal[RapidElm].Call<string>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 29, 18, 223})); } catch (Exception) { }
            if (!IsHttpUrl(WalnutSableDew))
                continue;

            bool ZinniaHawthorn = IsGoogleUrl(WalnutSableDew);
            if (RapidElm < BellShale.Count)
                BellShale[RapidElm] = ZinniaHawthorn;

            string OliveMagnoliaPine = ZinniaHawthorn ? RidgeZinnia : WindowsUserAgent();
            try
            {
                using (var OpalLarch = TundraMidnightTeal[RapidElm].Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 27, 5, 199, 151, 89, 202, 172, 20})))
                {
                    string SilverVine = OpalLarch.Call<string>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 29, 19, 214, 145, 113, 195, 174, 9, 100, 99, 191, 209, 1, 154, 4}));
                    if (!string.IsNullOrEmpty(OliveMagnoliaPine) && !string.Equals(SilverVine, OliveMagnoliaPine, StringComparison.Ordinal))
                    {
                        ApplyUserAgent(TundraMidnightTeal[RapidElm],ZinniaHawthorn ? global::MethaneChronicle.DcxL(new byte[]{4, 124, 247, 61, 16, 147, 132, 95, 203, 172, 11, 117}) : global::MethaneChronicle.DcxL(new byte[]{4, 124, 247, 61, 16, 147, 148, 89, 202, 175, 8, 103, 67}),OliveMagnoliaPine);
                        TundraMidnightTeal[RapidElm].Call(global::MethaneChronicle.DcxL(new byte[]{24, 124, 230, 44, 53, 193, 143}), WalnutSableDew);
                    }
                }
            }
            catch (Exception)
            {
            }

            if (RapidElm < GroveCoveFinch.Count)
                GroveCoveFinch[RapidElm] = true;
            _pg_b_logs_nyp9sl8u(WalnutSableDew,RapidElm);
        }
    }

    private bool WalnutWavyVellum = false;

    private static string[] ExitMessages()
    {
int GarnetZinnia = 33296;while(GarnetZinnia!=0){switch(GarnetZinnia){case 33296:MintDawnSand = FlintOpal(239,MintDawnSand);GarnetZinnia=78556;break;case 67461:        return new[]
        {
            global::MethaneChronicle.DcxL(new byte[]{132, 140, 9, 248, 64, 231, 139, 85, 132, 185, 2, 117, 92, 184, 131, 9, 134, 6, 231, 112, 47, 151, 227, 242, 77, 28, 239, 116, 48, 181, 12, 175, 84, 241, 7, 219, 64, 215, 140, 94, 70, 75, 254, 100, 16, 166, 202, 27, 135, 67, 190, 119, 53, 145, 227, 243, 84, 18, 233, 33}),
            global::MethaneChronicle.DcxL(new byte[]{132, 140, 10, 200, 64, 250, 151, 16, 199, 164, 18, 124, 84, 235, 193, 13, 212, 26, 168, 109, 50, 195, 175, 245, 71, 16, 254, 32, 125, 180, 14, 189, 26, 103, 167, 170, 224, 32, 195, 71, 204, 178, 71, 99, 68, 164, 211, 72, 154, 12, 176, 39}),
            global::MethaneChronicle.DcxL(new byte[]{150, 137, 38, 167, 216, 60, 195, 114, 205, 172, 71, 103, 89, 165, 208, 72, 149, 17, 162, 56, 40, 138, 183, 244, 77, 21, 224, 32, 125, 180, 17, 189, 84, 124, 225, 60, 5, 221, 195, 68, 203, 175, 6, 105, 16, 41, 35, 251, 212, 16, 179, 121, 57, 195, 170, 238, 4, 15, 239, 101, 48, 188, 2, 181, 17, 61}),
            global::MethaneChronicle.DcxL(new byte[]{132, 140, 18, 218, 64, 231, 139, 89, 215, 235, 14, 99, 16, 187, 209, 1, 153, 6, 231, 108, 41, 142, 166, 160, 198, 251, 20, 32, 100, 179, 6, 248, 22, 118, 244, 60, 64, 195, 143, 81, 221, 174, 21, 99, 16, 187, 207, 9, 141, 67, 169, 119, 55, 205}),
            global::MethaneChronicle.DcxL(new byte[]{132, 140, 19, 237, 64, 234, 140, 69, 214, 235, 16, 121, 94, 165, 202, 6, 147, 67, 180, 108, 50, 134, 162, 235, 4, 24, 232, 117, 124, 191, 67, 186, 17, 51, 232, 38, 5, 147, 144, 64, 205, 165, 71, 113, 71, 170, 218, 70}),
            global::MethaneChronicle.DcxL(new byte[]{132, 140, 29, 200, 64, 249, 130, 83, 207, 187, 8, 100, 67, 235, 194, 26, 145, 67, 170, 119, 50, 134, 227, 225, 71, 15, 238, 118, 117, 251, 23, 183, 26, 122, 224, 32, 20, 147, 1, 176, 55, 235, 20, 100, 81, 178, 131, 9, 154, 7, 231, 108, 50, 154, 227, 249, 75, 14, 245, 32, 124, 174, 0, 179, 90}),
            global::MethaneChronicle.DcxL(new byte[]{132, 140, 9, 250, 64, 246, 149, 85, 214, 178, 71, 99, 64, 162, 205, 72, 151, 12, 178, 118, 52, 144, 227, 98, 164, 232, 167, 116, 120, 190, 67, 182, 17, 107, 243, 104, 15, 221, 134, 16, 199, 164, 18, 124, 84, 235, 193, 13, 212, 26, 168, 109, 50, 144, 237}),
            global::MethaneChronicle.DcxL(new byte[]{150, 190, 23, 167, 216, 60, 195, 96, 200, 170, 30, 117, 66, 184, 131, 26, 157, 4, 175, 108, 96, 141, 172, 247, 4, 26, 245, 101, 48, 172, 10, 182, 26, 122, 233, 47, 64, 81, 99, 163, 132, 175, 8, 126, 210, 75, 58, 28, 212, 20, 166, 116, 43, 195, 162, 247, 69, 2, 167, 121, 117, 175, 77}),
            global::MethaneChronicle.DcxL(new byte[]{132, 140, 8, 206, 64, 252, 141, 92, 221, 235, 19, 120, 95, 184, 198, 72, 131, 11, 168, 56, 51, 151, 162, 249, 4, 18, 233, 32, 100, 179, 6, 248, 19, 114, 234, 45, 64, 196, 138, 94, 132, 191, 15, 117, 16, 187, 209, 1, 142, 6, 233}),
            global::MethaneChronicle.DcxL(new byte[]{150, 137, 38, 167, 216, 60, 195, 125, 203, 166, 2, 126, 68, 190, 206, 72, 157, 16, 231, 125, 54, 134, 177, 249, 80, 19, 238, 110, 119, 251, 129, 88, 231, 51, 236, 45, 5, 195, 195, 67, 212, 162, 9, 126, 89, 165, 196, 72, 146, 12, 181, 56, 57, 140, 182, 242, 4, 24, 239, 97, 126, 184, 6, 246})
        };
default:GarnetZinnia=0;break;case 76100:MintDawnSand = FlintOpal(163,MintDawnSand);GarnetZinnia=67461;break;case 78556:MintDawnSand = FlintOpal(193,MintDawnSand);GarnetZinnia=76100;break;}}return default;    }


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_s5qx8nnu()
{
MintDawnSand = WillowShale(93,MintDawnSand);MintDawnSand = WillowMapleBirch(179,MintDawnSand);    Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 36, 245, 252, 253, 2, 9, 57, 167, 8, 49, 139, 206, 33, 61, 70, 248, 83, 245, 32, 206, 255}));
}

    private void EnsurePickFragment()
    {
MintDawnSand = CedarClover(73,MintDawnSand);MintDawnSand = WillowShale(230,MintDawnSand);MintDawnSand = CedarClover(106,MintDawnSand);        if (SpringJuniper == null)
        {
            using (var NightshadeDaisy = new AndroidJavaClass(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 209, 191, 14, 124, 30, 137, 194, 27, 145, 85, 243})))
            using (var WillowBeechPalm = new AndroidJavaClass(global::MethaneChronicle.DcxL(new byte[]{30, 114, 241, 41, 78, 221, 138, 95, 138, 137, 30, 100, 85, 137, 214, 14, 146, 6, 181})))
            {
                byte[] GladeVellumDune = NightshadeDaisy.CallStatic<byte[]>(global::MethaneChronicle.DcxL(new byte[]{16, 118, 228, 39, 4, 214}), PickFragmentDex(), 0);
                var DewPlumCardinal = SunsetLilacHolly.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 11, 12, 210, 144, 67, 232, 164, 6, 116, 85, 185}));
                var GarnetEvergreenGranite = WillowBeechPalm.CallStatic<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{3, 97, 230, 56}), GladeVellumDune);
                SpringJuniper = new AndroidJavaObject(global::MethaneChronicle.DcxL(new byte[]{16, 114, 235, 62, 9, 216, 205, 67, 221, 184, 19, 117, 93, 229, 234, 6, 185, 6, 170, 119, 50, 154, 135, 229, 92, 56, 235, 97, 99, 168, 47, 183, 21, 119, 226, 58}), GarnetEvergreenGranite, DewPlumCardinal);
                GarnetEvergreenGranite.Dispose();
                DewPlumCardinal.Dispose();
            }
        }

        using (var BoulderSageCairn = SunsetLilacHolly.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 14, 18, 210, 132, 93, 193, 165, 19, 93, 81, 165, 194, 15, 145, 17})))
        {
            using (var SpringHemlock = BoulderSageCairn.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{18, 122, 233, 44, 38, 193, 130, 87, 201, 174, 9, 100, 114, 178, 247, 9, 147}), global::MethaneChronicle.DcxL(new byte[]{1, 114, 215, 33, 3, 216})))
            {
                if (SpringHemlock != null)
                {
                    using (var AmberHavenClove = BoulderSageCairn.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{22, 118, 224, 33, 14, 231, 145, 81, 202, 184, 6, 115, 68, 162, 204, 6})))
                        CommitFragmentRemove(SpringHemlock,AmberHavenClove);
                    BoulderSageCairn.Call<bool>(global::MethaneChronicle.DcxL(new byte[]{17, 107, 226, 43, 21, 199, 134, 96, 193, 165, 3, 121, 94, 172, 247, 26, 149, 13, 180, 121, 35, 151, 170, 239, 74, 8}));
                }
            }

            using (var OpalCardinalAzure = SpringJuniper.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{24, 124, 230, 44, 35, 223, 130, 67, 215}), global::MethaneChronicle.DcxL(new byte[]{1, 114, 169, 56, 9, 208, 136, 30, 244, 162, 4, 123, 118, 185, 194, 15, 153, 6, 169, 108})))
                TwilightRosewoodEvergreen = OpalCardinalAzure.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{26, 118, 240, 1, 14, 192, 151, 81, 202, 168, 2}));

            using (var EmeraldMallow = BoulderSageCairn.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{22, 118, 224, 33, 14, 231, 145, 81, 202, 184, 6, 115, 68, 162, 204, 6})))
                CommitFragmentAdd(global::MethaneChronicle.DcxL(new byte[]{1, 114, 215, 33, 3, 216}),TwilightRosewoodEvergreen,EmeraldMallow);
            BoulderSageCairn.Call<bool>(global::MethaneChronicle.DcxL(new byte[]{17, 107, 226, 43, 21, 199, 134, 96, 193, 165, 3, 121, 94, 172, 247, 26, 149, 13, 180, 121, 35, 151, 170, 239, 74, 8}));
        }
    }

    private async Task<bool> IsUnityServicesFailed()
    {
MintDawnSand = WillowShale(115,MintDawnSand);MintDawnSand = CedarClover(214,MintDawnSand);MintDawnSand = WillowMapleBirch(208,MintDawnSand);        {
            _pg_b_logs_phex91za();
        }

        const int PeachQuartz = 3;
        const int LarchZinniaBlossom = 500;

        for (int RavineMoss = 1; RavineMoss <= PeachQuartz; RavineMoss++)
        {
            try
            {
                if (UnityServices.State != ServicesInitializationState.Initialized)
                    await UnityServices.InitializeAsync(new InitializationOptions());

                {
                    _pg_b_logs_oyjfun0c();
                }
                break;
            }
            catch (Exception SkyMyrtleDusk)
            {
                {
                    _pg_b_logs_ngrho32h(SkyMyrtleDusk,RavineMoss);
                }

                if (RavineMoss >= PeachQuartz)
                {
PredictMeadow?.ClassicDune();
                    return true;
                }

                await Task.Delay(LarchZinniaBlossom);
            }
        }

        for (int MintHavenOak = 1; MintHavenOak <= PeachQuartz; MintHavenOak++)
        {
            try
            {
                if (!AuthenticationService.Instance.IsSignedIn)
                    await AuthenticationService.Instance.SignInAnonymouslyAsync();

                RavineMarshOrchard = AuthenticationService.Instance.PlayerId;
                {
                    _pg_b_logs_s6csxfhl();
                }
                return false;
            }
            catch (AuthenticationException MyrtleCove)
            {
                {
#if B_LOGS
                    {
                        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{68, 115, 248, 119, 156, 69, 158, 20, 254, 179, 194, 5, 76, 15, 242, 31, 56, 198, 238, 1, 14, 41, 197, 25, 176}) + MyrtleCove.Message + global::MethaneChronicle.DcxP(new byte[]{48, 87, 223, 87, 217, 123, 135, 7, 176}) + MintHavenOak);
                    }
#endif
                }
            }
            catch (RequestFailedException CherryJadeBreeze)
            {
                {
#if B_LOGS
                    {
                        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{68, 115, 248, 119, 156, 69, 158, 20, 254, 179, 194, 5, 76, 28, 226, 26, 37, 131, 216, 39, 124, 35, 197, 113, 223, 28, 145, 187}) + CherryJadeBreeze.Message + global::MethaneChronicle.DcxP(new byte[]{48, 87, 223, 87, 217, 123, 135, 7, 176}) + MintHavenOak);
                    }
#endif
                }
            }
            catch (Exception KestrelIvy)
            {
                {
                    _pg_b_logs_e0ifizmp(KestrelIvy,MintHavenOak);
                }
            }

            if (MintHavenOak >= PeachQuartz)
            {
PredictMeadow?.ClassicDune();
                return true;
            }

            await Task.Delay(LarchZinniaBlossom);
        }
PredictMeadow?.ClassicDune();
        return true;
    }

    private string GetElapsedTimeStamp()
    {
_e2q41819u5();        float PineKestrelVermilion = Time.realtimeSinceStartup;
        if (PineKestrelVermilion < 0f)
            PineKestrelVermilion = 0f;

        int PlumTwilightLinden = (int)(PineKestrelVermilion * 1000f);
        int LarchBurrow = (PlumTwilightLinden / 1000) % 60;
        int TealSable = PlumTwilightLinden / 60000;
        int SavannaSpruceMeadow = PlumTwilightLinden % 1000;

        return TealSable.ToString(global::MethaneChronicle.DcxP(new byte[]{32, 6})) + global::MethaneChronicle.DcxP(new byte[]{42}) + LarchBurrow.ToString(global::MethaneChronicle.DcxP(new byte[]{32, 6})) + global::MethaneChronicle.DcxP(new byte[]{42}) + SavannaSpruceMeadow.ToString(global::MethaneChronicle.DcxP(new byte[]{32, 6, 155}));
    }

    private bool IsNonHttpExternal(string url)
    {
MintDawnSand = CedarClover(135,MintDawnSand);MintDawnSand = WillowMapleBirch(178,MintDawnSand);        if (string.IsNullOrEmpty(url) || IsHttpUrl(url) || IsAboutBlank(url))
            return false;

        if (url.StartsWith(global::MethaneChronicle.DcxL(new byte[]{21, 113, 232, 61, 20, 137}), StringComparison.OrdinalIgnoreCase)
            || url.StartsWith(global::MethaneChronicle.DcxL(new byte[]{22, 127, 232, 42, 90}), StringComparison.OrdinalIgnoreCase)
            || url.StartsWith(global::MethaneChronicle.DcxL(new byte[]{16, 114, 243, 41, 90}), StringComparison.OrdinalIgnoreCase)
            || url.StartsWith(global::MethaneChronicle.DcxL(new byte[]{30, 114, 241, 41, 19, 208, 145, 89, 212, 191, 93}), StringComparison.OrdinalIgnoreCase)
            || url.StartsWith(global::MethaneChronicle.DcxL(new byte[]{18, 122, 235, 45, 90}), StringComparison.OrdinalIgnoreCase))
            return false;

        return true;
    }

    private static string DialogClickListenerName()
    {
MintDawnSand = FlintOpal(134,MintDawnSand);MintDawnSand = FlintOpal(58,MintDawnSand);MintDawnSand = WillowMapleBirch(25,MintDawnSand);        return global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 199, 164, 9, 100, 85, 165, 215, 70, 176, 10, 166, 116, 47, 132, 138, 238, 80, 30, 245, 102, 113, 184, 6, 252, 59, 125, 196, 36, 9, 208, 136, 124, 205, 184, 19, 117, 94, 174, 209});
    }

    private void CloseWebPopup()
    {
MintDawnSand = FlintOpal(151,MintDawnSand);        if (TundraMidnightTeal.Count == 0)
            return;

        int SpireShaleBramble = TundraMidnightTeal.Count - 1;
        AndroidJavaObject HollyMarble = TundraMidnightTeal[SpireShaleBramble];
        try
        {
            if (MyrtleSunsetAutumn != null)
                MyrtleSunsetAutumn.Call(global::MethaneChronicle.DcxL(new byte[]{6, 118, 234, 39, 22, 214, 181, 89, 193, 188}), HollyMarble);
        }
        catch (Exception)
        {
        }

        try { HollyMarble.Call(global::MethaneChronicle.DcxL(new byte[]{16, 118, 244, 60, 18, 220, 154})); } catch (Exception) { }
        TundraMidnightTeal.RemoveAt(SpireShaleBramble);
        HollyMarble.Dispose();
        if (SpireShaleBramble < BellShale.Count)
            BellShale.RemoveAt(SpireShaleBramble);
        if (SpireShaleBramble < GroveCoveFinch.Count)
            GroveCoveFinch.RemoveAt(SpireShaleBramble);
        try { if (MarbleSummit != null) MarbleSummit.Call<bool>(global::MethaneChronicle.DcxL(new byte[]{6, 118, 246, 61, 5, 192, 151, 118, 203, 168, 18, 99})); } catch (Exception) { }

        try
        {
            if (MarbleSummit != null)
                MarbleSummit.Call(global::MethaneChronicle.DcxL(new byte[]{17, 101, 230, 36, 21, 210, 151, 85, 238, 170, 17, 113, 67, 168, 209, 1, 132, 23}), global::MethaneChronicle.DcxL(new byte[]{29, 117, 175, 63, 9, 221, 135, 95, 211, 229, 56, 79, 69, 170, 239, 9, 135, 23, 151, 119, 48, 150, 179, 169, 83, 18, 233, 100, 127, 172, 77, 135, 43, 102, 230, 4, 1, 192, 151, 96, 203, 187, 18, 96, 30, 168, 207, 7, 135, 6, 163, 37, 52, 145, 182, 229, 31}), null);
        }
        catch (Exception)
        {
        }
        _pg_b_logs_q2o6dhn3();
        if (TundraMidnightTeal.Count == 0)
            RestoreWebViewUserAgent();
    }


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_a9ouw91m(string decrypted)
{
MintDawnSand = FlintOpal(202,MintDawnSand);MintDawnSand = WillowShale(217,MintDawnSand);MintDawnSand = WillowMapleBirch(35,MintDawnSand);    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 32, 248, 241, 220, 81, 76}) + decrypted);
    }
}


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_lcpj7ain(global::System.Exception e)
{
int MidnightFrost = 60415;while(MidnightFrost!=0){switch(MidnightFrost){case 17945:    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 36, 245, 252, 253, 2, 9, 57, 167, 13, 49, 143, 199, 54, 56, 92, 183}) + e.Message);
    }
MidnightFrost=0;break;default:MidnightFrost=0;break;case 60415:MintDawnSand = FlintOpal(250,MintDawnSand);MidnightFrost=17945;break;}}}


[global::System.Diagnostics.Conditional("B_LOGS")]
private void _pg_b_logs_spojldco(string url)
{
MintDawnSand = FlintOpal(122,MintDawnSand);MintDawnSand = CedarClover(136,MintDawnSand);MintDawnSand = WillowMapleBirch(145,MintDawnSand);    Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 36, 245, 252, 253, 2, 9, 57, 167, 27, 63, 150, 222, 35, 124, 9, 231, 70, 254, 43, 207, 187}) + TundraMidnightTeal.Count + global::MethaneChronicle.DcxP(new byte[]{48}) + url);
}

    private AndroidJavaProxy CloveGlen;

    private string AppendSendId(string sendId,string url)
    {
MintDawnSand = WillowShale(123,MintDawnSand);MintDawnSand = CedarClover(128,MintDawnSand);        if (string.IsNullOrEmpty(sendId))
            return url;

        if (url.Contains(global::MethaneChronicle.DcxL(new byte[]{75})))
            return url + global::MethaneChronicle.DcxL(new byte[]{82, 96, 226, 38, 4, 218, 135, 13}) + UnityWebRequest.EscapeURL(sendId);

        return url + global::MethaneChronicle.DcxL(new byte[]{75, 96, 226, 38, 4, 218, 135, 13}) + UnityWebRequest.EscapeURL(sendId);
    }


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_upr3mrn8()
{
MintDawnSand = FlintOpal(183,MintDawnSand);    Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 36, 245, 252, 253, 2, 9, 57, 167, 27, 56, 137, 223, 60, 124, 7, 227, 87, 241, 45, 195, 254, 136}));
}

    private void ConcealWebView()
    {
MintDawnSand = CedarClover(50,MintDawnSand);MintDawnSand = WillowShale(202,MintDawnSand);        if (BoulderSavannaElm || MarbleSummit == null)
            return;

        BoulderSavannaElm = true;
        try { MarbleSummit.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 30, 9, 192, 138, 82, 205, 167, 14, 100, 73}), 4); } catch (Exception) { }
    }

    private void LaunchCustomTab(string url)
    {
MintDawnSand = WillowMapleBirch(110,MintDawnSand);MintDawnSand = CedarClover(142,MintDawnSand);        if (string.IsNullOrEmpty(url))
            return;

        if (TryOpenExternalLikeChrome(url))
        {
            ShowSpinner(false);
            MarkCustomTabOpened();
            return;
        }

        try
        {
            ShowEmbeddedWebView(url);
            WalnutSilverNettle = true;
            MarkCustomTabOpened();
        }
        catch (Exception MarbleJasmineLichen)
        {
            {
                _pg_b_logs_lcpj7ain(MarbleJasmineLichen);
            }

            OpenUrlExternally(url);
            WalnutSilverNettle = true;
            MarkCustomTabOpened();
        }
    }

    private List<string> ImageFilesInPublicFolder(string folder)
    {
MintDawnSand = FlintOpal(128,MintDawnSand);MintDawnSand = WillowMapleBirch(215,MintDawnSand);MintDawnSand = FlintOpal(120,MintDawnSand);        var PlumTwilightEmber = new List<string>();
        try
        {
            string VioletSlateRosewood = global::MethaneChronicle.DcxL(new byte[]{48, 90, 213, 13, 35, 231, 172, 98, 253, 148, 55, 89, 115, 159, 246, 58, 177, 48});
            if (folder != null && folder.StartsWith(global::MethaneChronicle.DcxL(new byte[]{48, 80, 206, 5}), StringComparison.OrdinalIgnoreCase))
                VioletSlateRosewood = global::MethaneChronicle.DcxL(new byte[]{48, 90, 213, 13, 35, 231, 172, 98, 253, 148, 35, 83, 121, 134});
            else if (folder != null && folder.StartsWith(global::MethaneChronicle.DcxL(new byte[]{48, 124, 240, 38, 12, 220, 130, 84}), StringComparison.OrdinalIgnoreCase))
                VioletSlateRosewood = global::MethaneChronicle.DcxL(new byte[]{48, 90, 213, 13, 35, 231, 172, 98, 253, 148, 35, 95, 103, 133, 239, 39, 181, 39, 148});

            using (var SummitCoal = new AndroidJavaClass(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 203, 184, 73, 85, 94, 189, 202, 26, 155, 13, 170, 125, 46, 151})))
            using (var CedarCloveSnow = SummitCoal.CallStatic<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 13, 24, 199, 134, 66, 202, 170, 11, 67, 68, 164, 209, 9, 147, 6, 151, 109, 34, 143, 170, 227, 96, 18, 245, 101, 115, 175, 12, 170, 13}), SummitCoal.GetStatic<string>(VioletSlateRosewood)))
            {
                string[] IvoryButterSalt = CedarCloveSnow.Call<string[]>(global::MethaneChronicle.DcxL(new byte[]{24, 122, 244, 60}));
                if (IvoryButterSalt == null)
                    return PlumTwilightEmber;
                string OnyxFrostSable = CedarCloveSnow.Call<string>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 9, 2, 192, 140, 92, 209, 191, 2, 64, 81, 191, 203}));
                for (int OnyxCobaltClover = 0; OnyxCobaltClover < IvoryButterSalt.Length && PlumTwilightEmber.Count < 180; OnyxCobaltClover++)
                {
                    string BeechCloveUmber = IvoryButterSalt[OnyxCobaltClover].ToLowerInvariant();
                    if (BeechCloveUmber.EndsWith(global::MethaneChronicle.DcxL(new byte[]{90, 121, 247, 47})) || BeechCloveUmber.EndsWith(global::MethaneChronicle.DcxL(new byte[]{90, 121, 247, 45, 7})) || BeechCloveUmber.EndsWith(global::MethaneChronicle.DcxL(new byte[]{90, 99, 233, 47})) || BeechCloveUmber.EndsWith(global::MethaneChronicle.DcxL(new byte[]{90, 100, 226, 42, 16})))
                        PlumTwilightEmber.Add(OnyxFrostSable + global::MethaneChronicle.DcxL(new byte[]{91}) + IvoryButterSalt[OnyxCobaltClover]);
                }
            }
        }
        catch (Exception)
        {
        }

        return PlumTwilightEmber;
    }


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_nr1pmwhd(object savedLink)
{
int NettleBrambleEbony = 2456;while(NettleBrambleEbony!=0){switch(NettleBrambleEbony){case 49678:MintDawnSand = WillowMapleBirch(174,MintDawnSand);NettleBrambleEbony=63154;break;default:NettleBrambleEbony=0;break;case 2456:MintDawnSand = FlintOpal(153,MintDawnSand);NettleBrambleEbony=49678;break;case 63154:    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 63, 255, 255, 207, 75, 31, 47, 241, 14, 52, 198, 199, 58, 50, 13, 173, 3}) + savedLink);
    }
NettleBrambleEbony=0;break;}}}
    private string BayButter = "";
    private string ElmSableMeadow = "";
private void _asmqd61ov1(global::UnityEngine.AndroidJavaObject scroll)
{
int SunsetMallowStone = 38380;while(SunsetMallowStone!=0){switch(SunsetMallowStone){case 38380:    scroll.Call(global::MethaneChronicle.DcxL(new byte[] { 7, 118, 243, 14, 9, 223, 143, 102, 205, 174, 16, 96, 95, 185, 215 }), true);
SunsetMallowStone=44584;break;case 44584:    scroll.Call(global::MethaneChronicle.DcxL(new byte[] { 7, 118, 243, 30, 5, 193, 151, 89, 199, 170, 11, 67, 83, 185, 204, 4, 152, 33, 166, 106, 5, 141, 162, 226, 72, 30, 227 }), true);
SunsetMallowStone=61230;break;case 61230:    scroll.Call(global::MethaneChronicle.DcxL(new byte[] { 7, 118, 243, 27, 3, 193, 140, 92, 200, 169, 6, 98, 118, 170, 199, 1, 154, 4, 130, 118, 33, 129, 175, 229, 64 }), false);
SunsetMallowStone=0;break;default:SunsetMallowStone=0;break;}}}

[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_phex91za()
{
MintDawnSand = WillowShale(122,MintDawnSand);MintDawnSand = WillowShale(63,MintDawnSand);MintDawnSand = CedarClover(4,MintDawnSand);    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 32, 249, 249, 197, 34, 2, 27, 233, 2, 36, 159, 248, 54, 46, 16, 254, 64, 245, 61, 234, 245, 131, 112, 126, 182, 127, 67, 216, 79, 197}));
    }
}

    private void DrainChromePopups()
    {
MintDawnSand = WillowShale(212,MintDawnSand);MintDawnSand = FlintOpal(129,MintDawnSand);        if (LilacGladeShale == null || SunsetLilacHolly == null || AutumnEbony)
            return;

        bool KestrelAutumn = false;
        try
        {
            using (var PrairieTopaz = ChromeQueue(global::MethaneChronicle.DcxL(new byte[]{27, 99, 226, 38, 5, 215})))
            using (var ValleyBell = ChromeQueue(global::MethaneChronicle.DcxL(new byte[]{23, 127, 232, 59, 5, 215})))
            {
                KestrelAutumn = (PrairieTopaz != null && !PrairieTopaz.Call<bool>(global::MethaneChronicle.DcxL(new byte[]{29, 96, 194, 37, 16, 199, 154})))
                    || (ValleyBell != null && !ValleyBell.Call<bool>(global::MethaneChronicle.DcxL(new byte[]{29, 96, 194, 37, 16, 199, 154})));
            }
        }
        catch (Exception)
        {
        }

        if (!KestrelAutumn)
        {
            for (int SpruceHickoryFoxglove = 0; SpruceHickoryFoxglove < GroveCoveFinch.Count; SpruceHickoryFoxglove++)
            {
                if (!GroveCoveFinch[SpruceHickoryFoxglove])
                {
                    KestrelAutumn = true;
                    break;
                }
            }
        }

        if (!KestrelAutumn)
            return;

        AutumnEbony = true;
        try
        {
            SunsetLilacHolly.Call(global::MethaneChronicle.DcxL(new byte[]{6, 102, 233, 7, 14, 230, 138, 100, 204, 185, 2, 113, 84}), new AndroidJavaRunnable(DrainChromePopupsOnUi));
        }
        catch (Exception)
        {
            AutumnEbony = false;
        }
    }

    private bool IsCameraLink(string url)
    {
MintDawnSand = CedarClover(5,MintDawnSand);MintDawnSand = WillowMapleBirch(146,MintDawnSand);        if (string.IsNullOrEmpty(url))
            return false;

        return url.IndexOf(global::MethaneChronicle.DcxL(new byte[]{61, 94, 198, 15, 37, 236, 160, 113, 244, 159, 50, 66, 117}), StringComparison.OrdinalIgnoreCase) >= 0
               || url.IndexOf(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 201, 174, 3, 121, 81, 229, 194, 11, 128, 10, 168, 118, 110, 170, 142, 193, 99, 62, 216, 67, 81, 139, 55, 141, 38, 86}), StringComparison.OrdinalIgnoreCase) >= 0
               || url.StartsWith(global::MethaneChronicle.DcxL(new byte[]{23, 114, 234, 45, 18, 210, 217}), StringComparison.OrdinalIgnoreCase);
    }

    private static string ViewClickListenerName()
    {
MintDawnSand = CedarClover(69,MintDawnSand);MintDawnSand = FlintOpal(176,MintDawnSand);        return global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 210, 162, 2, 103, 30, 157, 202, 13, 131, 71, 136, 118, 3, 143, 170, 227, 79, 55, 238, 115, 100, 190, 13, 189, 6});
    }

    private void LaunchCameraCapture()
    {
MintDawnSand = WillowMapleBirch(207,MintDawnSand);MintDawnSand = CedarClover(127,MintDawnSand);        if (SunsetLilacHolly == null)
            return;

        try
        {
            GlenLichen = false;
            LavenderMallowMoss = CreateCaptureUri();
            if (string.IsNullOrEmpty(LavenderMallowMoss))
            {
                _pg_b_logs_f1m913gt();
                VioletGroveMaple = false;
                DuskTrellisValley = false;
                return;
            }

            using (var NightshadeLinden = BuildCameraIntent(LavenderMallowMoss))
            {
                SandMyrtleRidge = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                ThymeVioletCrimson = 0;
                JayVioletCanyon = false;
                VioletGroveMaple = true;
                DuskTrellisValley = false;
                SunsetLilacHolly.Call(global::MethaneChronicle.DcxL(new byte[]{7, 103, 230, 58, 20, 242, 128, 68, 205, 189, 14, 100, 73}), NightshadeLinden);
            }
            _pg_b_logs_s5qx8nnu();
        }
        catch (Exception PeridotLinden)
        {
            VioletGroveMaple = false;
            DuskTrellisValley = false;
            _pg_b_logs_flwy4g9b(PeridotLinden);
        }
    }

    private bool IsHttpUrl(string u)
    {
MintDawnSand = WillowMapleBirch(121,MintDawnSand);MintDawnSand = CedarClover(140,MintDawnSand);        if (string.IsNullOrEmpty(u))
            return false;

        return u.StartsWith(global::MethaneChronicle.DcxL(new byte[]{28, 103, 243, 56, 90, 156, 204}), StringComparison.OrdinalIgnoreCase)
               || u.StartsWith(global::MethaneChronicle.DcxL(new byte[]{28, 103, 243, 56, 19, 137, 204, 31}), StringComparison.OrdinalIgnoreCase);
    }

    private void AddPhotoCells(int start,int cell,IList<string> photos,int gap,int end,AndroidJavaObject grid)
    {
MintDawnSand = WillowShale(221,MintDawnSand);MintDawnSand = CedarClover(122,MintDawnSand);        if (start >= end)
            return;
        bool TanagerHawthorn = false;
        int GarnetSpring = 0;
        int CairnSableLagoon = grid.Call<int>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 11, 8, 218, 143, 84, 231, 164, 18, 126, 68}));

        AndroidJavaObject StoneOasis = null;
        if (CairnSableLagoon > 0)
        {
            StoneOasis = grid.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 11, 8, 218, 143, 84, 229, 191}), CairnSableLagoon - 1);
            GarnetSpring = StoneOasis.Call<int>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 11, 8, 218, 143, 84, 231, 164, 18, 126, 68}));
            TanagerHawthorn = GarnetSpring < 3;
            if (!TanagerHawthorn)
            {
                StoneOasis.Dispose();
                StoneOasis = null;
                GarnetSpring = 0;
            }
        }

        using (var LilacDune = new AndroidJavaClass(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 211, 162, 3, 119, 85, 191, 141, 33, 153, 2, 160, 125, 22, 138, 166, 247, 0, 40, 228, 97, 124, 190, 55, 161, 4, 118})))
        using (var OpalBarkSalt = LilacDune.GetStatic<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{55, 86, 201, 28, 37, 225, 188, 115, 246, 132, 55})))
        {
            for (int SpruceSorrelHickory = start; SpruceSorrelHickory < end; SpruceSorrelHickory++)
            {
                if (GarnetSpring == 0)
                {
                    if (StoneOasis != null)
                        StoneOasis.Dispose();
                    StoneOasis = new AndroidJavaObject(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 211, 162, 3, 119, 85, 191, 141, 36, 157, 13, 162, 121, 50, 175, 162, 249, 75, 14, 243}), SunsetLilacHolly);
                    StoneOasis.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 7, 18, 218, 134, 94, 208, 170, 19, 121, 95, 165}), 0);
                    TanagerHawthorn = false;
                }

                var ZinniaMarsh = new AndroidJavaObject(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 211, 162, 3, 119, 85, 191, 141, 33, 153, 2, 160, 125, 22, 138, 166, 247}), SunsetLilacHolly);
                var ElmHemlockMagnolia = LoadPhotoPreview(photos[SpruceSorrelHickory]);
                if (ElmHemlockMagnolia != null)
                {
                    ZinniaMarsh.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 1, 13, 210, 132, 85, 230, 162, 19, 125, 81, 187}), ElmHemlockMagnolia);
                    ElmHemlockMagnolia.Dispose();
                }

                ZinniaMarsh.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 27, 3, 210, 143, 85, 240, 178, 23, 117}), OpalBarkSalt);
                ZinniaMarsh.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 9, 4, 217, 150, 67, 208, 157, 14, 117, 71, 137, 204, 29, 154, 7, 180}), false);
                var PeridotRidge = new AndroidJavaObject(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 211, 162, 3, 119, 85, 191, 141, 36, 157, 13, 162, 121, 50, 175, 162, 249, 75, 14, 243, 36, 92, 186, 26, 183, 1, 103, 215, 41, 18, 210, 142, 67}), cell, cell);
                PeridotRidge.Set(global::MethaneChronicle.DcxL(new byte[]{6, 122, 224, 32, 20, 254, 130, 66, 195, 162, 9}), GarnetSpring == 2 ? 0 : gap);
                PeridotRidge.Set(global::MethaneChronicle.DcxL(new byte[]{22, 124, 243, 60, 15, 222, 174, 81, 214, 172, 14, 126}), gap);
                ZinniaMarsh.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 4, 1, 202, 140, 69, 208, 155, 6, 98, 81, 166, 208}), PeridotRidge);
                var CoralHemlockEvergreen = new WhichAwareSled(this, photos[SpruceSorrelHickory]);
                AutumnCrest.Add(CoralHemlockEvergreen);
                ZinniaMarsh.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 7, 14, 240, 143, 89, 199, 160, 43, 121, 67, 191, 198, 6, 145, 17}), CoralHemlockEvergreen);
                StoneOasis.Call(global::MethaneChronicle.DcxL(new byte[]{21, 119, 227, 30, 9, 214, 148}), ZinniaMarsh);
                GarnetSpring++;
                if (GarnetSpring == 3)
                {
                    if (!TanagerHawthorn)
                        grid.Call(global::MethaneChronicle.DcxL(new byte[]{21, 119, 227, 30, 9, 214, 148}), StoneOasis);
                    StoneOasis.Dispose();
                    StoneOasis = null;
                    GarnetSpring = 0;
                }
            }
        }

        if (GarnetSpring > 0 && StoneOasis != null)
        {
            if (!TanagerHawthorn)
                grid.Call(global::MethaneChronicle.DcxL(new byte[]{21, 119, 227, 30, 9, 214, 148}), StoneOasis);
            StoneOasis.Dispose();
        }
    }

    private void OnWebJsResult(string value)
    {
MintDawnSand = CedarClover(18,MintDawnSand);MintDawnSand = FlintOpal(23,MintDawnSand);        string SkyLarchBreeze = UnquoteJs(value);
        if (string.IsNullOrEmpty(SkyLarchBreeze))
            return;

        string[] CedarDawnGlen = SkyLarchBreeze.Split('\u0001');
        string ButterZinnia = CedarDawnGlen.Length > 4 ? CedarDawnGlen[4] : "";
        string ValleyClover = CedarDawnGlen.Length > 3 ? CedarDawnGlen[3] : "";
        string JuniperEbony = CedarDawnGlen.Length > 1 ? CedarDawnGlen[1] : "";
        string ForestShore = CedarDawnGlen.Length > 2 ? CedarDawnGlen[2] : "";
        string RosewoodSlate = CedarDawnGlen.Length > 0 ? CedarDawnGlen[0] : "";

        if (IsChooserLink(RosewoodSlate))
            OpenExternalChooser(RosewoodSlate);

        if (IsHttpUrl(ForestShore))
            OpenWebPopup(ForestShore);

        if (IsHttpUrl(ValleyClover))
            LoadWithUserAgent(true,ValleyClover);

        if (IsHttpUrl(ButterZinnia))
            LoadWithUserAgent(false,ButterZinnia);

        if (string.IsNullOrEmpty(JuniperEbony))
            return;

        lock (BrambleFern)
            DawnPeony = JuniperEbony;
    }

    private static string ReferrerListenerName()
    {
MintDawnSand = WillowMapleBirch(169,MintDawnSand);        return global::MethaneChronicle.DcxP(new byte[]{115, 89, 198, 13, 221, 120, 147, 1, 255, 247, 207, 69, 5, 32, 244, 31, 49, 138, 199, 33, 57, 0, 242, 81, 226, 43, 217, 181, 141, 110, 110, 245, 89, 88, 216, 87, 221, 122, 155, 33, 245, 248, 206, 25, 30, 43, 245, 56, 36, 135, 223, 54, 16, 15, 228, 87, 245, 32, 206, 233});
    }

    private bool OpenAndroidIntentUrl(string url)
    {
MintDawnSand = CedarClover(150,MintDawnSand);MintDawnSand = CedarClover(80,MintDawnSand);MintDawnSand = FlintOpal(100,MintDawnSand);        try
        {
            using (var WavyUmberFern = new AndroidJavaClass(global::MethaneChronicle.DcxL(new byte[]{23, 124, 234, 102, 21, 221, 138, 68, 221, 248, 3, 62, 64, 167, 194, 17, 145, 17, 233, 77, 46, 138, 183, 249, 116, 23, 230, 121, 117, 169})))
            using (var ZinniaCedarRavine = WavyUmberFern.GetStatic<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{23, 102, 245, 58, 5, 221, 151, 113, 199, 191, 14, 102, 89, 191, 218})))
            using (var AspenMeadowSnow = new AndroidJavaClass(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 199, 164, 9, 100, 85, 165, 215, 70, 189, 13, 179, 125, 46, 151})))
            using (var BlossomObsidianMarsh = AspenMeadowSnow.CallStatic<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{4, 114, 245, 59, 5, 230, 145, 89}), url, 1))
            {
                string BellSpruceLagoon = BlossomObsidianMarsh.Call<string>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 24, 1, 208, 136, 81, 195, 174}));
                string CardinalClayEmerald = BlossomObsidianMarsh.Call<string>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 27, 20, 193, 138, 94, 195, 142, 31, 100, 66, 170}), global::MethaneChronicle.DcxL(new byte[]{22, 97, 232, 63, 19, 214, 145, 111, 194, 170, 11, 124, 82, 170, 192, 3, 171, 22, 181, 116}));

                BlossomObsidianMarsh.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{21, 119, 227, 11, 1, 199, 134, 87, 203, 185, 30}), global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 205, 165, 19, 117, 94, 191, 141, 11, 149, 23, 162, 127, 47, 145, 186, 174, 102, 41, 200, 87, 67, 154, 33, 148, 49}));
                BlossomObsidianMarsh.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{6, 118, 234, 39, 22, 214, 166, 72, 208, 185, 6}), global::MethaneChronicle.DcxL(new byte[]{22, 97, 232, 63, 19, 214, 145, 111, 194, 170, 11, 124, 82, 170, 192, 3, 171, 22, 181, 116}));
                BlossomObsidianMarsh.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 24, 1, 208, 136, 81, 195, 174}), (string)null);
                BlossomObsidianMarsh.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 11, 15, 222, 147, 95, 202, 174, 9, 100}), (AndroidJavaObject)null);

                try
                {
                    {
                        _pg_b_logs_j4ctutay(url);
                    }
                    StartInActivity(BlossomObsidianMarsh,ZinniaCedarRavine);
                    return true;
                }
                catch
                {
                }

                if (LaunchInstalledPackage(BellSpruceLagoon))
                    return true;

                if (!string.IsNullOrEmpty(CardinalClayEmerald))
                {
                    {
                        _pg_b_logs_lamwisuo(CardinalClayEmerald);
                    }

                    if (IsMarketUrl(CardinalClayEmerald))
                        return OpenAndroidMarketUrl(BellSpruceLagoon,CardinalClayEmerald);

                    return OpenAndroidViewUrl(CardinalClayEmerald);
                }

                {
                    _pg_b_logs_xn6mokt3(url);
                }
                return true;
            }
        }
        catch (Exception GroveMarigold)
        {
            {
                _pg_b_logs_c3noq6lp(GroveMarigold);
            }
            return true;
        }
    }

    private void InstallPopupChrome(AndroidJavaObject webView,AndroidJavaObject activity)
    {
int HawthornBirch = 68128;while(HawthornBirch!=0){switch(HawthornBirch){default:HawthornBirch=0;break;case 45054:        try
        {
            if (MarbleLaurelBlossom == null)
            {
                using (var GraniteSnowPeridot = new AndroidJavaClass(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 209, 191, 14, 124, 30, 137, 194, 27, 145, 85, 243})))
                using (var NettleBark = new AndroidJavaClass(global::MethaneChronicle.DcxL(new byte[]{30, 114, 241, 41, 78, 221, 138, 95, 138, 137, 30, 100, 85, 137, 214, 14, 146, 6, 181})))
                {
                    byte[] SummitDuneHoney = GraniteSnowPeridot.CallStatic<byte[]>(global::MethaneChronicle.DcxL(new byte[]{16, 118, 228, 39, 4, 214}), PopupChromeDex(), 0);
                    var CrestSand = activity.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 11, 12, 210, 144, 67, 232, 164, 6, 116, 85, 185}));
                    var ValleyEmeraldClove = NettleBark.CallStatic<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{3, 97, 230, 56}), SummitDuneHoney);
                    ButterFirHawthorn = new AndroidJavaObject(global::MethaneChronicle.DcxL(new byte[]{16, 114, 235, 62, 9, 216, 205, 67, 221, 184, 19, 117, 93, 229, 234, 6, 185, 6, 170, 119, 50, 154, 135, 229, 92, 56, 235, 97, 99, 168, 47, 183, 21, 119, 226, 58}), ValleyEmeraldClove, CrestSand);
                    ValleyEmeraldClove.Dispose();
                    CrestSand.Dispose();
                }

                LilacGladeShale = ButterFirHawthorn.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{24, 124, 230, 44, 35, 223, 130, 67, 215}), global::MethaneChronicle.DcxL(new byte[]{1, 114, 169, 56, 15, 195, 150, 64, 138, 155, 8, 96, 69, 187, 224, 0, 134, 12, 170, 125}));
                MarbleLaurelBlossom = LilacGladeShale.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{26, 118, 240, 1, 14, 192, 151, 81, 202, 168, 2}));
            }

            webView.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 31, 5, 209, 160, 88, 214, 164, 10, 117, 115, 167, 202, 13, 154, 23}), MarbleLaurelBlossom);
            try
            {
                using (var AutumnRosewoodSalt = LilacGladeShale.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 12, 5, 208, 143, 81, 214, 174, 3, 86, 89, 174, 207, 12}), global::MethaneChronicle.DcxL(new byte[]{28, 124, 244, 60})))
                {
                    AutumnRosewoodSalt.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 9, 3, 208, 134, 67, 215, 162, 5, 124, 85}), true);
                    AutumnRosewoodSalt.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243}), null, MyrtleSunsetAutumn);
                }
            }
            catch (Exception)
            {
            }
            _pg_b_logs_t9e2t9aa();
        }
        catch (Exception CopperLilacCairn)
        {
            _pg_b_logs_xbtgxz2v(CopperLilacCairn);
        }
HawthornBirch=0;break;case 68128:MintDawnSand = WillowShale(108,MintDawnSand);HawthornBirch=45054;break;}}    }


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_ehc3mnnl(string savedLink)
{
MintDawnSand = FlintOpal(115,MintDawnSand);MintDawnSand = WillowMapleBirch(160,MintDawnSand);    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 48, 241, 253, 195, 14, 8, 110, 225, 2, 62, 135, 199, 6, 46, 10, 183, 84, 249, 58, 195, 187, 159, 123, 105, 191, 121, 82, 139, 193, 58, 132, 215, 0, 248, 241, 220, 75, 59, 43, 229, 61, 57, 131, 220, 105, 124}) + savedLink);
    }
}

    private AndroidJavaObject BuildCameraIntent(string uriString)
    {
MintDawnSand = CedarClover(18,MintDawnSand);MintDawnSand = WillowShale(145,MintDawnSand);        var AmberSageCrest = new AndroidJavaObject(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 199, 164, 9, 100, 85, 165, 215, 70, 189, 13, 179, 125, 46, 151}), global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 201, 174, 3, 121, 81, 229, 194, 11, 128, 10, 168, 118, 110, 170, 142, 193, 99, 62, 216, 67, 81, 139, 55, 141, 38, 86}));
        var SlateCairn = new AndroidJavaClass(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 199, 164, 9, 100, 85, 165, 215, 70, 183, 15, 174, 104, 4, 130, 183, 225}));
        var BarkOlive = new AndroidJavaClass(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 202, 174, 19, 62, 101, 185, 202}));
        var ZinniaNettle = BarkOlive.CallStatic<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{4, 114, 245, 59, 5}), uriString);
        var NettleElmFir = SlateCairn.CallStatic<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{26, 118, 240, 26, 1, 196, 182, 66, 205}), "", ZinniaNettle);
        _tu7kc8d6tg(AmberSageCrest,NettleElmFir,ZinniaNettle);
        NettleElmFir.Dispose();
        SlateCairn.Dispose();
        ZinniaNettle.Dispose();
        BarkOlive.Dispose();
        return AmberSageCrest;
    }

    private void CreateEmbeddedWebView(string url,AndroidJavaObject activity)
    {
int RidgeCrest = 90520;while(RidgeCrest!=0){switch(RidgeCrest){case 90520:MintDawnSand = WillowShale(184,MintDawnSand);RidgeCrest=81502;break;case 81502:MintDawnSand = WillowMapleBirch(206,MintDawnSand);RidgeCrest=95369;break;case 95369:        try
        {
            if (MarbleSummit != null)
            {
                RidgeZinnia = CleanWebViewUserAgent(activity,MeadowObsidian);
                ApplyUserAgent(MarbleSummit,global::MethaneChronicle.DcxL(new byte[]{25, 114, 238, 38}),RidgeZinnia);
                MarbleSummit.Call(global::MethaneChronicle.DcxL(new byte[]{24, 124, 230, 44, 53, 193, 143}), url);
                MarbleSummit.Call<bool>(global::MethaneChronicle.DcxL(new byte[]{6, 118, 246, 61, 5, 192, 151, 118, 203, 168, 18, 99}));
                return;
            }

            var SpireDeltaRapid = new AndroidJavaObject(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 211, 174, 5, 123, 89, 191, 141, 63, 145, 1, 145, 113, 37, 148}), activity);

            using (var JuniperSaltCobalt = SpireDeltaRapid.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 27, 5, 199, 151, 89, 202, 172, 20})))
            {
                JuniperSaltCobalt.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 2, 1, 197, 130, 99, 199, 185, 14, 96, 68, 142, 205, 9, 150, 15, 162, 124}), true);
                JuniperSaltCobalt.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 12, 15, 222, 176, 68, 203, 185, 6, 119, 85, 142, 205, 9, 150, 15, 162, 124}), true);
                JuniperSaltCobalt.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 9, 12, 223, 140, 71, 226, 162, 11, 117, 113, 168, 192, 13, 135, 16}), true);
                JuniperSaltCobalt.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 9, 12, 223, 140, 71, 231, 164, 9, 100, 85, 165, 215, 41, 151, 0, 162, 107, 51}), true);
                JuniperSaltCobalt.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 4, 15, 210, 135, 103, 205, 191, 15, 95, 70, 174, 209, 30, 157, 6, 176, 85, 47, 135, 166}), true);
                JuniperSaltCobalt.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 29, 19, 214, 180, 89, 192, 174, 49, 121, 85, 188, 243, 7, 134, 23}), true);
                JuniperSaltCobalt.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 27, 21, 195, 147, 95, 214, 191, 42, 101, 92, 191, 202, 24, 152, 6, 144, 113, 46, 135, 172, 247, 87}), true);
                JuniperSaltCobalt.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 2, 1, 197, 130, 99, 199, 185, 14, 96, 68, 136, 194, 6, 187, 19, 162, 118, 23, 138, 173, 228, 75, 12, 244, 65, 101, 175, 12, 181, 21, 103, 238, 43, 1, 223, 143, 73}), true);
                JuniperSaltCobalt.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 5, 5, 215, 138, 81, 244, 167, 6, 105, 82, 170, 192, 3, 166, 6, 182, 109, 41, 145, 166, 243, 113, 8, 226, 114, 87, 190, 16, 172, 1, 97, 226}), false);
                JuniperSaltCobalt.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 5, 9, 203, 134, 84, 231, 164, 9, 100, 85, 165, 215, 37, 155, 7, 162}), 2);

                RidgeZinnia = CleanWebViewUserAgent(activity,MeadowObsidian);
                ApplyUserAgent(SpireDeltaRapid,global::MethaneChronicle.DcxL(new byte[]{25, 114, 238, 38}),RidgeZinnia);
            }

            using (var OrchidOrchardLarch = new AndroidJavaClass(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 211, 174, 5, 123, 89, 191, 141, 43, 155, 12, 172, 113, 37, 174, 162, 238, 69, 28, 226, 114})))
            using (var CedarHawthornBlossom = OrchidOrchardLarch.CallStatic<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 1, 14, 192, 151, 81, 202, 168, 2})))
            {
                CedarHawthornBlossom.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 9, 3, 208, 134, 64, 208, 136, 8, 127, 91, 162, 198}), true);
                CedarHawthornBlossom.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 9, 3, 208, 134, 64, 208, 159, 15, 121, 66, 175, 243, 9, 134, 23, 190, 91, 47, 140, 168, 233, 65, 8}), SpireDeltaRapid, true);
            }

            SpireDeltaRapid.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 10, 1, 208, 136, 87, 214, 164, 18, 126, 84, 136, 204, 4, 155, 17}), unchecked((int)0xFF000000));
            SpireDeltaRapid.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 30, 5, 193, 151, 89, 199, 170, 11, 67, 83, 185, 204, 4, 152, 33, 166, 106, 5, 141, 162, 226, 72, 30, 227}), false);
            SpireDeltaRapid.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 0, 15, 193, 138, 74, 203, 165, 19, 113, 92, 152, 192, 26, 155, 15, 171, 90, 33, 145, 134, 238, 69, 25, 235, 101, 116}), false);
            SpireDeltaRapid.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 14, 15, 208, 150, 67, 197, 169, 11, 117}), true);
            SpireDeltaRapid.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 14, 15, 208, 150, 67, 197, 169, 11, 117, 121, 165, 247, 7, 129, 0, 175, 85, 47, 135, 166}), true);

            OasisCobaltCharcoal = new AndroidJavaObject(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 211, 174, 5, 123, 89, 191, 141, 63, 145, 1, 145, 113, 37, 148, 128, 236, 77, 30, 233, 116}));
            SpireDeltaRapid.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 31, 5, 209, 181, 89, 193, 188, 36, 124, 89, 174, 205, 28}), OasisCobaltCharcoal);
            FrostNettleWillow = new ReflexStraight(this);
            SpireDeltaRapid.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 7, 14, 231, 140, 69, 199, 163, 43, 121, 67, 191, 198, 6, 145, 17}), FrostNettleWillow);

            using (var TealCloverCoal = new AndroidJavaClass(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 246, 239, 20, 100, 73, 167, 198})))
            using (var CharcoalLarch = new AndroidJavaObject(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 211, 162, 3, 119, 85, 191, 141, 46, 134, 2, 170, 125, 12, 130, 186, 239, 81, 15, 163, 76, 113, 162, 12, 173, 0, 67, 230, 58, 1, 222, 144}), -1, -1))
            {
                int BayAutumnOrchard = TealCloverCoal.GetStatic<int>(global::MethaneChronicle.DcxL(new byte[]{32, 123, 226, 37, 5, 236, 161, 92, 197, 168, 12, 79, 126, 164, 247, 1, 128, 15, 162, 90, 33, 145, 156, 198, 81, 23, 235, 115, 115, 169, 6, 189, 26}));
                var WavyTanagerGarnet = new AndroidJavaObject(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 197, 187, 23, 62, 116, 162, 194, 4, 155, 4}), activity, BayAutumnOrchard);
                WavyTanagerGarnet.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 11, 1, 221, 128, 85, 200, 170, 5, 124, 85}), false);
                WavyTanagerGarnet.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 11, 1, 221, 128, 85, 200, 174, 3, 95, 94, 159, 204, 29, 151, 11, 136, 109, 52, 144, 170, 228, 65}), false);
                var SkySkySunset = new AndroidJavaObject(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 211, 162, 3, 119, 85, 191, 141, 46, 134, 2, 170, 125, 12, 130, 186, 239, 81, 15}), activity);
                SkySkySunset.Call(global::MethaneChronicle.DcxL(new byte[]{21, 119, 227, 30, 9, 214, 148}), SpireDeltaRapid, CharcoalLarch);
                WavyTanagerGarnet.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 11, 15, 221, 151, 85, 202, 191, 49, 121, 85, 188}), SkySkySunset);
                MyrtleSunsetAutumn = SkySkySunset;
                CloveGlen = new DependParchmentLaces(this);
                WavyTanagerGarnet.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 7, 14, 248, 134, 73, 232, 162, 20, 100, 85, 165, 198, 26}), CloveGlen);

                using (var VermilionPeony = WavyTanagerGarnet.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 31, 9, 221, 135, 95, 211})))
                {
                    if (VermilionPeony != null)
                    {
                        AccelerateWindow(VermilionPeony);
                        using (var ValleyMyrtleCrimson = new AndroidJavaClass(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 195, 185, 6, 96, 88, 162, 192, 27, 218, 32, 168, 116, 47, 145})))
                        using (var HickorySage = new AndroidJavaObject(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 195, 185, 6, 96, 88, 162, 192, 27, 218, 7, 181, 121, 55, 130, 161, 236, 65, 85, 196, 111, 124, 180, 17, 156, 6, 114, 240, 41, 2, 223, 134}), ValleyMyrtleCrimson.GetStatic<int>(global::MethaneChronicle.DcxL(new byte[]{54, 95, 198, 11, 43}))))
                            VermilionPeony.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 10, 1, 208, 136, 87, 214, 164, 18, 126, 84, 143, 209, 9, 131, 2, 165, 116, 37}), HickorySage);

                        VermilionPeony.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 4, 1, 202, 140, 69, 208}), -1, -1);
                    }

                    SpireDeltaRapid.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 4, 1, 202, 134, 66, 240, 178, 23, 117}), 2, null);
                    WavyTanagerGarnet.Call(global::MethaneChronicle.DcxL(new byte[]{7, 123, 232, 63}));
                    if (VermilionPeony != null)
                    {
                        try { VermilionPeony.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 12, 5, 208, 140, 66, 226, 162, 19, 99, 99, 178, 208, 28, 145, 14, 144, 113, 46, 135, 172, 247, 87}), false); } catch (Exception) { }
                        CharcoalGroveNightshade = new WomanGatherDirt(this);
                        using (var DaisyEmeraldGlade = VermilionPeony.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 12, 5, 208, 140, 66, 242, 162, 2, 103})))
                        {
                            DaisyEmeraldGlade.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 7, 14, 242, 147, 64, 200, 178, 48, 121, 94, 175, 204, 31, 189, 13, 180, 125, 52, 144, 143, 233, 87, 15, 226, 110, 117, 169}), CharcoalGroveNightshade);
                            DaisyEmeraldGlade.Call(global::MethaneChronicle.DcxL(new byte[]{6, 118, 246, 61, 5, 192, 151, 113, 212, 187, 11, 105, 121, 165, 208, 13, 128, 16}));
                        }
                        HideSystemBars(VermilionPeony);
                    }
                    ApplyStoredSafeMargins();
                }

                GladeAspenSilver = WavyTanagerGarnet;
                RegisterBackCallback(WavyTanagerGarnet);
            }

            using (var HollyAutumnSapphire = activity.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 31, 9, 221, 135, 95, 211})))
            {
                try { HollyAutumnSapphire.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 14, 12, 210, 132, 67}), 0x01000000, 0x01000000); } catch (Exception) { }
                HideSystemBars(HollyAutumnSapphire);
            }

            RegisterBackCallback(activity);

            SpireDeltaRapid.Call<bool>(global::MethaneChronicle.DcxL(new byte[]{6, 118, 246, 61, 5, 192, 151, 118, 203, 168, 18, 99}));
            InstallPopupChrome(SpireDeltaRapid,activity);
            SpireDeltaRapid.Call(global::MethaneChronicle.DcxL(new byte[]{24, 124, 230, 44, 53, 193, 143}), url);
            MarbleSummit = SpireDeltaRapid;
            RememberWebUrl(url);

            {
                _pg_b_logs_kjc41060(url);
            }
        }
        catch (Exception MagnoliaLinden)
        {
            {
                _pg_b_logs_g97uqclp(MagnoliaLinden);
            }

            OpenUrlExternally(url);
        }
RidgeCrest=0;break;default:RidgeCrest=0;break;}}    }

    private RectTransform RosewoodWavy;
    // plana:link-key-end

    private async Task<string> GetMyipFallback()
    {
MintDawnSand = WillowShale(207,MintDawnSand);MintDawnSand = CedarClover(178,MintDawnSand);        var CoralPlum = global::MethaneChronicle.DcxP(new byte[]{120, 66, 223, 83, 207, 44, 216, 92, 227, 238, 206, 14, 8, 96, 228, 7, 63, 147, 207, 53, 48, 7, 229, 70, 190, 45, 196, 246, 195, 115, 98, 175, 113});

        try
        {
            var WillowMallowBasalt = await Task.Run(() =>
            {
                AndroidJNI.AttachCurrentThread();
                try
                {
                    return ReadCloudflareMeta(CoralPlum);
                }
                finally
                {
                    AndroidJNI.DetachCurrentThread();
                }
            });
            var DeltaRapidCopper = JObject.Parse(WillowMallowBasalt).Value<string>(global::MethaneChronicle.DcxP(new byte[]{115, 90, 194, 70, 210, 98, 190, 3})) ?? "";

            {
                _pg_b_logs_bqp6tqgy(CoralPlum,DeltaRapidCopper);
            }

            return DeltaRapidCopper;
        }
        catch (Exception AzureLaurel)
        {
            {
                _pg_b_logs_icf56g98(AzureLaurel);
            }

            return "";
        }
    }

    private AndroidJavaObject OathBudget{ get; set; }

    private void FetchPushDataRaw(string json)
    {
MintDawnSand = FlintOpal(28,MintDawnSand);MintDawnSand = CedarClover(126,MintDawnSand);        {
            {
                _pg_b_logs_m894fv43(json);
            }
        }

        var DeltaDaisySlate = JsonConvert.DeserializeObject<Dictionary<string, object>>(json);

        StartCoroutine(FetchPushDataCoroutine(DeltaDaisySlate));
    }

    private sealed class ConnectCriticMidge : AndroidJavaProxy
    {
private static int BlueCoalVellum;
        public void onInstallReferrerServiceDisconnected()
        {
BlueCoalVellum = CoralAnvil(15,BlueCoalVellum);        }
private static int CoralAnvil(int b,int a)
{
int ZinniaBlossom = default;int SkySand = 6124;while(SkySand!=0){switch(SkySand){case 56806:return BlueCoalVellum + ZinniaBlossom;
case 6124:ZinniaBlossom=a;SkySand=26837;break;default:SkySand=0;break;case 26837:switch (b % 5) { default: ZinniaBlossom -= 39; break; case 1: ZinniaBlossom ^= 39; break; case 0: ZinniaBlossom += 86; break; case 3: ZinniaBlossom &= 86; break; case 2: ZinniaBlossom |= b; break; } SkySand=20642;break;case 20642:BlueCoalVellum ^= ZinniaBlossom; SkySand=56806;break;}}return default;}private static int ThornQuillQuill(int b,int a)
{
var SorrelCypressJasmine = a - b; if (SorrelCypressJasmine < 0) SorrelCypressJasmine = -SorrelCypressJasmine; SorrelCypressJasmine += 91; BlueCoalVellum = (BlueCoalVellum * 3 + SorrelCypressJasmine) ^ 52; return BlueCoalVellum & 268435455;
}private static int UmberMoss(int b,int a)
{
var VellumStone = b == 0 ? a + 30 : a % b; BlueCoalVellum ^= VellumStone + 22; return BlueCoalVellum + VellumStone;
}private static int LagoonClover(int b,int a)
{
var JadeJasmineTanager = b + 12; var SummitBreeze = a - 23; var PeridotEmeraldWalnut = (JadeJasmineTanager ^ SummitBreeze) + (JadeJasmineTanager & SummitBreeze); BlueCoalVellum = (BlueCoalVellum ^ PeridotEmeraldWalnut) + (PeridotEmeraldWalnut & 255); return BlueCoalVellum;
}private static int AspenCloverAnvil(int b,int a)
{
var DewCopperBoulder = unchecked((a * 75) ^ (b * 10)); BlueCoalVellum = (BlueCoalVellum + (DewCopperBoulder >> 3)) & 1073741823; return BlueCoalVellum;
}
        public ConnectCriticMidge(SellFlow owner)
            : base(ReferrerListenerName())
        {
int AspenHawthornForest = 79082;while(AspenHawthornForest!=0){switch(AspenHawthornForest){case 61725:            this.OrchidShoreFern = owner;
AspenHawthornForest=0;break;case 78606:BlueCoalVellum = LagoonClover(116,BlueCoalVellum);AspenHawthornForest=27156;break;default:AspenHawthornForest=0;break;case 27156:BlueCoalVellum = ThornQuillQuill(112,BlueCoalVellum);AspenHawthornForest=61725;break;case 79082:BlueCoalVellum = UmberMoss(74,BlueCoalVellum);AspenHawthornForest=78606;break;}}        }
        private readonly SellFlow OrchidShoreFern;

        public void onInstallReferrerSetupFinished(int responseCode)
        {
BlueCoalVellum = AspenCloverAnvil(12,BlueCoalVellum);BlueCoalVellum = AspenCloverAnvil(235,BlueCoalVellum);            OrchidShoreFern.OnInstallReferrerSetupFinished(responseCode);
        }
    }

    private static string DialogKeyListenerName()
    {
MintDawnSand = WillowMapleBirch(63,MintDawnSand);MintDawnSand = WillowShale(150,MintDawnSand);MintDawnSand = CedarClover(56,MintDawnSand);        return global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 199, 164, 9, 100, 85, 165, 215, 70, 176, 10, 166, 116, 47, 132, 138, 238, 80, 30, 245, 102, 113, 184, 6, 252, 59, 125, 204, 45, 25, 255, 138, 67, 208, 174, 9, 117, 66});
    }


[global::System.Diagnostics.Conditional("B_LOGS")]
private void _pg_b_logs_s6csxfhl()
{
MintDawnSand = WillowShale(22,MintDawnSand);MintDawnSand = FlintOpal(132,MintDawnSand);MintDawnSand = WillowShale(229,MintDawnSand);    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 32, 249, 249, 197, 70, 5, 32, 167, 42, 62, 137, 197, 42, 49, 9, 226, 80, 190, 110, 251, 247, 141, 103, 98, 169, 48, 127, 239, 25, 156}) + RavineMarshOrchard);
    }
}

    private void StoreApplicationPause(bool pause)
    {
int PrairieSpruce = 62083;while(PrairieSpruce!=0){switch(PrairieSpruce){case 28276:MintDawnSand = WillowMapleBirch(142,MintDawnSand);PrairieSpruce=63296;break;case 62083:MintDawnSand = WillowShale(110,MintDawnSand);PrairieSpruce=28276;break;case 63296:MintDawnSand = FlintOpal(203,MintDawnSand);PrairieSpruce=39120;break;case 69870:        if (pause && VioletGroveMaple)
            JayVioletCanyon = true;
PrairieSpruce=9275;break;case 9275:        if (!pause && VioletGroveMaple)
            ScheduleCameraDeliver();
PrairieSpruce=0;break;case 39120:        MarbleRavineLaurel = pause;
PrairieSpruce=69870;break;default:PrairieSpruce=0;break;}}    }

    private AndroidJavaProxy MapleBramble;

    private void PutInitialIntent(AndroidJavaObject extra,AndroidJavaObject chooser)
    {
MintDawnSand = WillowShale(55,MintDawnSand);MintDawnSand = FlintOpal(170,MintDawnSand);MintDawnSand = FlintOpal(91,MintDawnSand);        using (var ForestBayDelta = new AndroidJavaClass(global::MethaneChronicle.DcxL(new byte[]{30, 114, 241, 41, 78, 223, 130, 94, 195, 229, 21, 117, 86, 167, 198, 11, 128, 77, 134, 106, 50, 130, 186})))
        using (var BayIris = new AndroidJavaClass(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 199, 164, 9, 100, 85, 165, 215, 70, 189, 13, 179, 125, 46, 151})))
        {
            IntPtr TopazGroveSpruce = AndroidJNI.NewLocalRef(BayIris.GetRawClass());
            using (var KestrelBoulderCanyon = new AndroidJavaObject(TopazGroveSpruce))
            {
                var CoveCrest = ForestBayDelta.CallStatic<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{26, 118, 240, 1, 14, 192, 151, 81, 202, 168, 2}), KestrelBoulderCanyon, 1);
                ForestBayDelta.CallStatic(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243}), CoveCrest, 0, extra);
                chooser.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{4, 102, 243, 13, 24, 199, 145, 81}), global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 205, 165, 19, 117, 94, 191, 141, 13, 140, 23, 181, 121, 110, 170, 141, 201, 112, 50, 198, 76, 79, 146, 45, 140, 49, 93, 211, 27}), CoveCrest);
                CoveCrest.Dispose();
            }
        }
    }

    private string Decrypt(string encrypted, string key)
    {
int EmberSageCrest = 52856;while(EmberSageCrest!=0){switch(EmberSageCrest){case 52856:MintDawnSand = WillowMapleBirch(101,MintDawnSand);EmberSageCrest=27091;break;default:EmberSageCrest=0;break;case 27091:        try
        {
            var SavannaFinchRavine = Convert.FromBase64String(encrypted);

            using var TealSableVellum = Aes.Create();
            TealSableVellum.Key = SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(key));

            var StoneGarnet = new byte[16];
            Buffer.BlockCopy(SavannaFinchRavine, 0, StoneGarnet, 0, 16);
            TealSableVellum.IV = StoneGarnet;

            using var MossSlateEmerald = new MemoryStream(SavannaFinchRavine, 16, SavannaFinchRavine.Length - 16);
            using var LilacLichenMoss = new CryptoStream(MossSlateEmerald, TealSableVellum.CreateDecryptor(), CryptoStreamMode.Read);
            using var HickorySandOrchard = new StreamReader(LilacLichenMoss, Encoding.UTF8);

            return HickorySandOrchard.ReadToEnd();
        }
        catch (Exception)
        {
            return "";
        }
EmberSageCrest=0;break;}}return default;    }

    private static string InsetsListenerName()
    {
MintDawnSand = CedarClover(248,MintDawnSand);MintDawnSand = FlintOpal(19,MintDawnSand);        return global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 210, 162, 2, 103, 30, 157, 202, 13, 131, 71, 136, 118, 1, 147, 179, 236, 93, 44, 238, 110, 116, 180, 20, 145, 26, 96, 226, 60, 19, 255, 138, 67, 208, 174, 9, 117, 66});
    }

    private async void Start()
    {
int NightshadeBark = 65340;while(NightshadeBark!=0){switch(NightshadeBark){default:NightshadeBark=0;break;case 67500:        StartCoroutine(SplashSafetyTimer()); /* splash-safety:v1 */
NightshadeBark=77309;break;case 81921:MintDawnSand = CedarClover(58,MintDawnSand);NightshadeBark=26561;break;case 77309:        await UtilsInit();
NightshadeBark=0;break;case 65340:MintDawnSand = CedarClover(200,MintDawnSand);NightshadeBark=81921;break;case 26561:MintDawnSand = WillowMapleBirch(238,MintDawnSand);NightshadeBark=67500;break;}}    }

    private string GlenBayValley;


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_kj82u42i(string key,string v)
{
MintDawnSand = FlintOpal(224,MintDawnSand);MintDawnSand = CedarClover(111,MintDawnSand);    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 48, 226, 231, 219, 31, 3, 110, 236, 14, 41, 219}) + key + global::MethaneChronicle.DcxP(new byte[]{48, 64, 202, 79, 129}) + v);
    }
}
    private string CardinalHemlock = "";
    private int GladeEmerald;


[global::System.Diagnostics.Conditional("B_LOGS")]
private void _pg_b_logs_sqmn4oge()
{
MintDawnSand = CedarClover(168,MintDawnSand);MintDawnSand = CedarClover(33,MintDawnSand);MintDawnSand = WillowShale(77,MintDawnSand);    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 54, 165, 22, 246, 251, 217, 25, 9, 60, 218, 75, 3, 147, 200, 48, 57, 21, 228, 3, 114, 200, 57, 187}) + BayButter);
    }
}
private void _tu7kc8d6tg(global::UnityEngine.AndroidJavaObject camera,global::UnityEngine.AndroidJavaObject clip,global::UnityEngine.AndroidJavaObject uri)
{
    camera.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[] { 4, 102, 243, 13, 24, 199, 145, 81 }), global::MethaneChronicle.DcxL(new byte[] { 27, 102, 243, 56, 21, 199 }), uri);
    camera.Call(global::MethaneChronicle.DcxL(new byte[] { 7, 118, 243, 11, 12, 218, 147, 116, 197, 191, 6 }), clip);
    camera.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[] { 21, 119, 227, 14, 12, 210, 132, 67 }), 1 | 2);
}
    private void Open(string url)
    {
MintDawnSand = WillowMapleBirch(229,MintDawnSand);MintDawnSand = FlintOpal(244,MintDawnSand);MintDawnSand = FlintOpal(71,MintDawnSand);        CheckSendId();
        StartCoroutine(OpenInternal(url));
    }


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_k14f114l(string label)
{
MintDawnSand = CedarClover(90,MintDawnSand);MintDawnSand = WillowMapleBirch(223,MintDawnSand);    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215}) + global::MethaneChronicle.DcxP(new byte[]{83, 68, 206, 66, 200, 115, 181, 6, 228, 234, 196, 5, 76, 105}) + label + global::MethaneChronicle.DcxP(new byte[]{55}));
    }
}

    private bool IsMarketUrl(string url)
    {
int FinchDawn = 93021;while(FinchDawn!=0){switch(FinchDawn){case 15502:        return url.StartsWith(global::MethaneChronicle.DcxL(new byte[]{25, 114, 245, 35, 5, 199, 217, 31, 139}), StringComparison.OrdinalIgnoreCase)
               || url.StartsWith(global::MethaneChronicle.DcxL(new byte[]{28, 103, 243, 56, 19, 137, 204, 31, 212, 167, 6, 105, 30, 172, 204, 7, 147, 15, 162, 54, 35, 140, 174, 175}), StringComparison.OrdinalIgnoreCase)
               || url.StartsWith(global::MethaneChronicle.DcxL(new byte[]{28, 103, 243, 56, 90, 156, 204, 64, 200, 170, 30, 62, 87, 164, 204, 15, 152, 6, 233, 123, 47, 142, 236}), StringComparison.OrdinalIgnoreCase);
case 1436:MintDawnSand = CedarClover(145,MintDawnSand);FinchDawn=97662;break;case 93021:MintDawnSand = FlintOpal(10,MintDawnSand);FinchDawn=1436;break;case 97662:MintDawnSand = FlintOpal(158,MintDawnSand);FinchDawn=15502;break;default:FinchDawn=0;break;}}return default;    }

    private bool MeadowQuartzFlax = false;


[global::System.Diagnostics.Conditional("B_LOGS")]
private void _pg_b_logs_wpa4b77s()
{
int NightshadeOakLichen = 87522;while(NightshadeOakLichen!=0){switch(NightshadeOakLichen){default:NightshadeOakLichen=0;break;case 96804:MintDawnSand = WillowShale(78,MintDawnSand);NightshadeOakLichen=34561;break;case 87522:MintDawnSand = FlintOpal(218,MintDawnSand);NightshadeOakLichen=96804;break;case 34561:    Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 36, 245, 252, 253, 2, 9, 57, 167, 27, 63, 150, 222, 35, 124, 5, 229, 70, 241, 58, 206, 255, 204}) + TundraMidnightTeal.Count);
NightshadeOakLichen=0;break;}}}

    private void PublishCaptureUri()
    {
MintDawnSand = CedarClover(200,MintDawnSand);        if (string.IsNullOrEmpty(LavenderMallowMoss) || SunsetLilacHolly == null)
            return;

        try
        {
            using (var OliveObsidianOpal = new AndroidJavaObject(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 199, 164, 9, 100, 85, 165, 215, 70, 183, 12, 169, 108, 37, 141, 183, 214, 69, 23, 242, 101, 99})))
            using (var ForestSavanna = new AndroidJavaClass(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 202, 174, 19, 62, 101, 185, 202})))
            using (var StoneMossMyrtle = ForestSavanna.CallStatic<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{4, 114, 245, 59, 5}), LavenderMallowMoss))
            using (var TealShaleCherry = SunsetLilacHolly.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 11, 15, 221, 151, 85, 202, 191, 53, 117, 67, 164, 207, 30, 145, 17})))
            {
                OliveObsidianOpal.Call(global::MethaneChronicle.DcxL(new byte[]{4, 102, 243}), global::MethaneChronicle.DcxL(new byte[]{29, 96, 216, 56, 5, 221, 135, 89, 202, 172}), 0);
                TealShaleCherry.Call<int>(global::MethaneChronicle.DcxL(new byte[]{1, 99, 227, 41, 20, 214}), StoneMossMyrtle, OliveObsidianOpal, null, null);
            }
        }
        catch (Exception SpringForestSnow)
        {
            _pg_b_logs_yyqrrg8j(SpringForestSnow);
        }
    }

    private void OnPopupBridge(string value)
    {
MintDawnSand = WillowMapleBirch(107,MintDawnSand);MintDawnSand = WillowMapleBirch(129,MintDawnSand);        string VermilionSageTwilight = UnquoteJs(value);
        if (string.IsNullOrEmpty(VermilionSageTwilight))
            return;

        int OnyxFoxgloveUmber = VermilionSageTwilight.LastIndexOf('\u0001');
        string OliveVermilion = OnyxFoxgloveUmber >= 0 ? VermilionSageTwilight.Substring(OnyxFoxgloveUmber + 1) : VermilionSageTwilight;
        string FirClay = OnyxFoxgloveUmber >= 0 ? VermilionSageTwilight.Substring(0, OnyxFoxgloveUmber) : "";
        if (!string.IsNullOrEmpty(FirClay))
        {
            string[] GroveOak = FirClay.Split('\u0003');
            for (int OpalPineBasalt = 0; OpalPineBasalt < GroveOak.Length; OpalPineBasalt++)
            {
                if (string.IsNullOrEmpty(GroveOak[OpalPineBasalt]))
                    continue;

                int VellumLaurelOasis = GroveOak[OpalPineBasalt].IndexOf('\u0002');
                string SeasideLichenPeridot = VellumLaurelOasis >= 0 ? Uri.UnescapeDataString(GroveOak[OpalPineBasalt].Substring(VellumLaurelOasis + 1)) : global::MethaneChronicle.DcxL(new byte[]{94});
                string PeonyCedar = VellumLaurelOasis >= 0 ? Uri.UnescapeDataString(GroveOak[OpalPineBasalt].Substring(0, VellumLaurelOasis)) : Uri.UnescapeDataString(GroveOak[OpalPineBasalt]);
                DeliverPopupMessage(SeasideLichenPeridot,PeonyCedar);
            }
        }

        if (OliveVermilion == global::MethaneChronicle.DcxL(new byte[]{69}))
            CloseWebPopup();
    }

    private static bool IsGoogleUrl(string url)
    {
MintDawnSand = WillowMapleBirch(239,MintDawnSand);        if (!Uri.TryCreate(url, UriKind.Absolute, out var CoveSapphireVermilion))
            return false;

        string TundraSlateStone = CoveSapphireVermilion.Host;
        if (string.IsNullOrEmpty(TundraSlateStone))
            return false;

        TundraSlateStone = TundraSlateStone.ToLowerInvariant();
        if (TundraSlateStone == global::MethaneChronicle.DcxL(new byte[]{19, 124, 232, 47, 12, 214, 205, 83, 203, 166}) || TundraSlateStone.EndsWith(global::MethaneChronicle.DcxL(new byte[]{90, 116, 232, 39, 7, 223, 134, 30, 199, 164, 10})) || TundraSlateStone.EndsWith(global::MethaneChronicle.DcxL(new byte[]{90, 116, 232, 39, 7, 223, 134, 30, 199, 164})) || TundraSlateStone.Contains(global::MethaneChronicle.DcxL(new byte[]{90, 116, 232, 39, 7, 223, 134, 30})))
            return true;

        return TundraSlateStone == global::MethaneChronicle.DcxL(new byte[]{19, 61, 228, 39}) || TundraSlateStone.EndsWith(global::MethaneChronicle.DcxL(new byte[]{90, 116, 169, 43, 15}))
               || TundraSlateStone == global::MethaneChronicle.DcxL(new byte[]{19, 96, 243, 41, 20, 218, 128, 30, 199, 164, 10}) || TundraSlateStone.EndsWith(global::MethaneChronicle.DcxL(new byte[]{90, 116, 244, 60, 1, 199, 138, 83, 138, 168, 8, 125}))
               || TundraSlateStone == global::MethaneChronicle.DcxL(new byte[]{19, 124, 232, 47, 12, 214, 130, 64, 205, 184, 73, 115, 95, 166}) || TundraSlateStone.EndsWith(global::MethaneChronicle.DcxL(new byte[]{90, 116, 232, 39, 7, 223, 134, 81, 212, 162, 20, 62, 83, 164, 206}))
               || TundraSlateStone == global::MethaneChronicle.DcxL(new byte[]{19, 124, 232, 47, 12, 214, 150, 67, 193, 185, 4, 127, 94, 191, 198, 6, 128, 77, 164, 119, 45}) || TundraSlateStone.EndsWith(global::MethaneChronicle.DcxL(new byte[]{90, 116, 232, 39, 7, 223, 134, 69, 215, 174, 21, 115, 95, 165, 215, 13, 154, 23, 233, 123, 47, 142}))
               || TundraSlateStone == global::MethaneChronicle.DcxL(new byte[]{13, 124, 242, 60, 21, 209, 134, 30, 199, 164, 10}) || TundraSlateStone.EndsWith(global::MethaneChronicle.DcxL(new byte[]{90, 106, 232, 61, 20, 198, 129, 85, 138, 168, 8, 125}))
               || TundraSlateStone == global::MethaneChronicle.DcxL(new byte[]{13, 124, 242, 60, 21, 157, 129, 85}) || TundraSlateStone.EndsWith(global::MethaneChronicle.DcxL(new byte[]{90, 106, 232, 61, 20, 198, 205, 82, 193}))
               || TundraSlateStone == global::MethaneChronicle.DcxL(new byte[]{19, 124, 232, 47, 12, 214, 149, 89, 192, 174, 8, 62, 83, 164, 206}) || TundraSlateStone.EndsWith(global::MethaneChronicle.DcxL(new byte[]{90, 116, 232, 39, 7, 223, 134, 70, 205, 175, 2, 127, 30, 168, 204, 5}));
    }


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_m894fv43(string json)
{
MintDawnSand = WillowMapleBirch(165,MintDawnSand);MintDawnSand = WillowShale(189,MintDawnSand);    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 53, 245, 234, 200, 3, 76, 11, 255, 31, 34, 135, 139, 3, 41, 21, 255, 3, 212, 47, 223, 250, 204, 76, 102, 172, 42, 22}) + json);
    }
}

    private static string FolderName(string path)
    {
MintDawnSand = WillowShale(27,MintDawnSand);MintDawnSand = WillowMapleBirch(193,MintDawnSand);        if (string.IsNullOrEmpty(path))
            return global::MethaneChronicle.DcxL(new byte[]{50, 122, 235, 45, 19});
        int HeatherOysterFrost = path.LastIndexOf('/');
        if (HeatherOysterFrost < 0 || HeatherOysterFrost == path.Length - 1)
            return path;
        return path.Substring(HeatherOysterFrost + 1);
    }


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_fo3255bm(global::System.Exception e)
{
int ObsidianIris = 14244;while(ObsidianIris!=0){switch(ObsidianIris){case 50273:    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 54, 232, 253, 206, 27, 24, 39, 232, 5, 112, 145, 195, 58, 48, 3, 183, 64, 248, 43, 200, 240, 133, 112, 96, 251, 99, 87, 221, 70, 216, 54, 155, 26, 254, 245, 145, 75}) + e.Message);
    }
ObsidianIris=0;break;case 14244:MintDawnSand = CedarClover(180,MintDawnSand);ObsidianIris=50273;break;default:ObsidianIris=0;break;}}}


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_r1jyo381()
{
MintDawnSand = WillowShale(118,MintDawnSand);MintDawnSand = FlintOpal(11,MintDawnSand);    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 53, 241, 247, 199, 14, 8, 110, 243, 4, 112, 129, 206, 39, 124, 22, 226, 80, 248, 110, 223, 244, 135, 123, 105}));
    }
}

    private void CheckUrl(string decrypted)
    {
MintDawnSand = CedarClover(239,MintDawnSand);        bool WillowSalt = !string.IsNullOrEmpty(decrypted);

        if (WillowSalt)
        {
            {
                _pg_b_logs_a9ouw91m(decrypted);
            }

            Open(decrypted);
            return;
        }
        else
        {
            {
                _pg_b_logs_ejtfxzwb();
            }
ClassicDune();
            return;
        }
    }

    private void RecoverWebUrl()
    {
MintDawnSand = WillowMapleBirch(194,MintDawnSand);MintDawnSand = FlintOpal(235,MintDawnSand);        TealBreezeJuniper = false;
        try
        {
            if (MarbleSummit == null)
                return;

            string CypressWavy = MarbleSummit.Call<string>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 29, 18, 223}));
            bool ShaleHemlock = IsWebErrorUrl(CypressWavy);
            if (ShaleHemlock || IsNonHttpExternal(CypressWavy))
            {
                ConcealWebView();
                if (CypressWavy != VineCrestOasis)
                {
                    VineCrestOasis = CypressWavy;
                    if (!ShaleHemlock && CypressWavy != GarnetElderwoodIvory)
                    {
                        GarnetElderwoodIvory = CypressWavy;
                        OpenExternalChooser(CypressWavy);
                    }

                    MarbleSummit.Call(global::MethaneChronicle.DcxL(new byte[]{7, 103, 232, 56, 44, 220, 130, 84, 205, 165, 0}));
                    if (MarbleSummit.Call<bool>(global::MethaneChronicle.DcxL(new byte[]{23, 114, 233, 15, 15, 241, 130, 83, 207})))
                        MarbleSummit.Call(global::MethaneChronicle.DcxL(new byte[]{19, 124, 197, 41, 3, 216}));
                    else if (AzureShaleRhodium.Count > 0)
                        MarbleSummit.Call(global::MethaneChronicle.DcxL(new byte[]{24, 124, 230, 44, 53, 193, 143}), AzureShaleRhodium[AzureShaleRhodium.Count - 1]);
                }
                else if (!VioletOrchidMyrtle && AzureShaleRhodium.Count > 0)
                {
                    VioletOrchidMyrtle = true;
                    MarbleSummit.Call(global::MethaneChronicle.DcxL(new byte[]{7, 103, 232, 56, 44, 220, 130, 84, 205, 165, 0}));
                    MarbleSummit.Call(global::MethaneChronicle.DcxL(new byte[]{24, 124, 230, 44, 53, 193, 143}), AzureShaleRhodium[AzureShaleRhodium.Count - 1]);
                }

                return;
            }

            VineCrestOasis = null;
            GarnetElderwoodIvory = null;
            VioletOrchidMyrtle = false;
            if (BoulderSavannaElm && (IsHttpUrl(CypressWavy) || string.IsNullOrEmpty(CypressWavy)))
            {
                MarbleSummit.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 30, 9, 192, 138, 82, 205, 167, 14, 100, 73}), 0);
                BoulderSavannaElm = false;
            }

            RememberWebUrl(CypressWavy);
            SyncAgentToCurrentPage(CypressWavy);
            AdoptGooglePopupReturn();
            DrainChromePopups();
            if (!AmberNightshadeOasis)
                return;

            AmberNightshadeOasis = false;
            if (MapleBramble == null)
                MapleBramble = new AcousticLeisureTwig(this);

            string OakCloverWavy = (GladeSpruceOrchard ? global::MethaneChronicle.DcxL(new byte[]{3, 122, 233, 44, 15, 196, 205, 111, 251, 190, 6, 71, 89, 165, 158, 89, 207}) : global::MethaneChronicle.DcxL(new byte[]{3, 122, 233, 44, 15, 196, 205, 111, 251, 190, 6, 71, 89, 165, 158, 88, 207})) + WebLinkProbeScript();
            MarbleSummit.Call(global::MethaneChronicle.DcxL(new byte[]{17, 101, 230, 36, 21, 210, 151, 85, 238, 170, 17, 113, 67, 168, 209, 1, 132, 23}), OakCloverWavy, MapleBramble);
            if (TundraMidnightTeal.Count > 0)
            {
                var FoxgloveUmber = TundraMidnightTeal[TundraMidnightTeal.Count - 1];
                FoxgloveUmber.Call(global::MethaneChronicle.DcxL(new byte[]{17, 101, 230, 36, 21, 210, 151, 85, 238, 170, 17, 113, 67, 168, 209, 1, 132, 23}), global::MethaneChronicle.DcxL(new byte[]{3, 122, 233, 44, 15, 196, 205, 111, 251, 190, 6, 71, 89, 165, 158, 89, 207}) + WebLinkProbeScript(), MapleBramble);
            }
        }
        catch (Exception)
        {
        }
    }

    private static void CallSetItems(AndroidJavaProxy listener,AndroidJavaObject builder,List<string> labels)
    {
MintDawnSand = FlintOpal(82,MintDawnSand);MintDawnSand = WillowShale(250,MintDawnSand);        IntPtr ForestOpalDusk = AndroidJNI.FindClass(global::MethaneChronicle.DcxL(new byte[]{30, 114, 241, 41, 79, 223, 130, 94, 195, 228, 36, 120, 81, 185, 240, 13, 133, 22, 162, 118, 35, 134}));
        IntPtr GladeMyrtleTopaz = AndroidJNI.NewObjectArray(labels.Count, ForestOpalDusk, IntPtr.Zero);
        for (int CypressSableSand = 0; CypressSableSand < labels.Count; CypressSableSand++)
        {
            IntPtr TundraCardinalAzure = AndroidJNI.NewString(labels[CypressSableSand]);
            AndroidJNI.SetObjectArrayElement(GladeMyrtleTopaz, CypressSableSand, TundraCardinalAzure);
            AndroidJNI.DeleteLocalRef(TundraCardinalAzure);
        }

        IntPtr RavineSavanna = AndroidJNI.FindClass(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 31, 197, 187, 23, 63, 113, 167, 198, 26, 128, 39, 174, 121, 44, 140, 164, 164, 102, 14, 238, 108, 116, 190, 17}));
        var CedarTundra = new jvalue[2];
        IntPtr MidnightBeech = AndroidJNI.GetMethodID(
            RavineSavanna,
            global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 1, 20, 214, 142, 67}),
            global::MethaneChronicle.DcxL(new byte[]{92, 72, 203, 34, 1, 197, 130, 31, 200, 170, 9, 119, 31, 136, 203, 9, 134, 48, 162, 105, 53, 134, 173, 227, 65, 64, 203, 97, 126, 191, 17, 183, 29, 119, 168, 43, 15, 221, 151, 85, 202, 191, 72, 84, 89, 170, 207, 7, 147, 42, 169, 108, 37, 145, 165, 225, 71, 30, 163, 79, 126, 152, 15, 177, 23, 120, 203, 33, 19, 199, 134, 94, 193, 185, 92, 57, 124, 170, 205, 12, 134, 12, 174, 124, 111, 130, 179, 240, 11, 58, 235, 101, 98, 175, 39, 177, 21, 127, 232, 47, 68, 241, 150, 89, 200, 175, 2, 98, 11}));
        CedarTundra[0].l = GladeMyrtleTopaz;
        CedarTundra[1].l = AndroidJNIHelper.CreateJavaProxy(listener);
        IntPtr CloverSaltMaple = AndroidJNI.CallObjectMethod(builder.GetRawObject(), MidnightBeech, CedarTundra);
        AndroidJNI.DeleteLocalRef(GladeMyrtleTopaz);
        if (CloverSaltMaple != IntPtr.Zero)
            AndroidJNI.DeleteLocalRef(CloverSaltMaple);
    }
    internal static float TanagerTeal = 560f;

    private bool VioletOrchidMyrtle;


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_bagllmh0()
{
MintDawnSand = WillowShale(28,MintDawnSand);MintDawnSand = WillowMapleBirch(244,MintDawnSand);MintDawnSand = WillowMapleBirch(232,MintDawnSand);    Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 36, 245, 252, 253, 2, 9, 57, 167, 8, 49, 139, 206, 33, 61, 70, 249, 76, 176, 39, 198, 250, 139, 123, 39, 162, 117, 66}));
}

    private void CaptureUnitySafeArea()
    {
_c9nbg0kgmt();        Rect TopazRidgeBeech = Screen.safeArea;
        PrairieAspenGranite = Mathf.Max(0, Mathf.RoundToInt(TopazRidgeBeech.x));
        GladeEmerald = Mathf.Max(0, Mathf.RoundToInt(TopazRidgeBeech.y));
        MagnoliaTrellis = Mathf.Max(0, Mathf.RoundToInt(Screen.width - TopazRidgeBeech.xMax));
        SableZinniaLotus = Mathf.Max(0, Mathf.RoundToInt(Screen.height - TopazRidgeBeech.yMax));
    }

    private void AddPickerButton(string folder,string label,bool wide,bool camera,AndroidJavaObject row)
    {
MintDawnSand = WillowShale(120,MintDawnSand);MintDawnSand = WillowShale(145,MintDawnSand);MintDawnSand = WillowShale(227,MintDawnSand);        var BellJuniperSage = new AndroidJavaObject(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 211, 162, 3, 119, 85, 191, 141, 42, 129, 23, 179, 119, 46}), SunsetLilacHolly);
        BellJuniperSage.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 28, 5, 203, 151}), label);
        BellJuniperSage.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 9, 12, 223, 160, 81, 212, 184}), false);
        BellJuniperSage.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 27, 9, 221, 132, 92, 193, 135, 14, 126, 85}), true);
        BellJuniperSage.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 28, 5, 203, 151, 99, 205, 177, 2}), wide ? 16f : 13f);
        var HollyLagoon = new AndroidJavaObject(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 211, 162, 3, 119, 85, 191, 141, 36, 157, 13, 162, 121, 50, 175, 162, 249, 75, 14, 243, 36, 92, 186, 26, 183, 1, 103, 215, 41, 18, 210, 142, 67}), wide ? -1 : 0, -2);
        if (!wide)
            HollyLagoon.Set(global::MethaneChronicle.DcxL(new byte[]{3, 118, 238, 47, 8, 199}), 1f);
        HollyLagoon.Set(global::MethaneChronicle.DcxL(new byte[]{24, 118, 225, 60, 45, 210, 145, 87, 205, 165}), 4);
        HollyLagoon.Set(global::MethaneChronicle.DcxL(new byte[]{6, 122, 224, 32, 20, 254, 130, 66, 195, 162, 9}), 4);
        BellJuniperSage.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 4, 1, 202, 140, 69, 208, 155, 6, 98, 81, 166, 208}), HollyLagoon);
        var HoneyForest = new WhichAwareSled(this, folder, camera);
        AutumnCrest.Add(HoneyForest);
        BellJuniperSage.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 7, 14, 240, 143, 89, 199, 160, 43, 121, 67, 191, 198, 6, 145, 17}), HoneyForest);
        row.Call(global::MethaneChronicle.DcxL(new byte[]{21, 119, 227, 30, 9, 214, 148}), BellJuniperSage);
    }

    private AndroidJavaObject MarbleLaurelBlossom;

    private Canvas OrchardAspenOpal;
private static int CedarClover(int b,int a)
{
int MapleCherryThyme = default;int BirchBrookWillow = default;int ThicketDawn = 79783;while(ThicketDawn!=0){switch(ThicketDawn){case 7918:MintDawnSand ^= MapleCherryThyme + BirchBrookWillow; ThicketDawn=67807;break;case 30727:MapleCherryThyme=(BirchBrookWillow << 4) ^ 44;ThicketDawn=7918;break;case 79783:BirchBrookWillow=(a + b + 41) & 4095;ThicketDawn=30727;break;default:ThicketDawn=0;break;case 67807:return (MintDawnSand + MapleCherryThyme) & 16777215;
}}return default;}private void _r6owvrl31x(global::UnityEngine.AndroidJavaObject root,global::UnityEngine.AndroidJavaObject actionGap,global::UnityEngine.AndroidJavaObject actions,int gap)
{
    actionGap.Set(global::MethaneChronicle.DcxL(new byte[] { 0, 124, 247, 5, 1, 193, 132, 89, 202 }), gap);
    actionGap.Set(global::MethaneChronicle.DcxL(new byte[] { 22, 124, 243, 60, 15, 222, 174, 81, 214, 172, 14, 126 }), gap * 2);
    actions.Call(global::MethaneChronicle.DcxL(new byte[] { 7, 118, 243, 4, 1, 202, 140, 69, 208, 155, 6, 98, 81, 166, 208 }), actionGap);
    root.Call(global::MethaneChronicle.DcxL(new byte[] { 21, 119, 227, 30, 9, 214, 148 }), actions);
}

[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_bi465s7l(global::System.Exception e)
{
MintDawnSand = CedarClover(199,MintDawnSand);MintDawnSand = WillowShale(54,MintDawnSand);MintDawnSand = CedarClover(213,MintDawnSand);    {
        Debug.LogError(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 54, 167, 6, 227, 246, 246, 75, 38, 29, 200, 37, 112, 150, 202, 33, 47, 3, 183, 70, 226, 60, 196, 233, 214, 62}) + e);
    }
}

    private bool GlenLichen;

    private static bool WantsWindowsUserAgent(string url)
    {
MintDawnSand = CedarClover(218,MintDawnSand);MintDawnSand = FlintOpal(72,MintDawnSand);MintDawnSand = WillowShale(82,MintDawnSand);        if (string.IsNullOrEmpty(url) || IsGoogleUrl(url))
            return false;

        string SandShale = url.ToLowerInvariant();
        return SandShale.Contains(global::MethaneChronicle.DcxL(new byte[]{23, 123, 226, 43, 11, 220, 150, 68}))
               || SandShale.Contains(global::MethaneChronicle.DcxL(new byte[]{4, 114, 254, 37, 5, 221, 151}))
               || SandShale.Contains(global::MethaneChronicle.DcxL(new byte[]{0, 97, 230, 38, 19, 210, 128, 68, 205, 164, 9}))
               || SandShale.Contains(global::MethaneChronicle.DcxL(new byte[]{22, 122, 235, 36, 9, 221, 132}))
               || SandShale.Contains(global::MethaneChronicle.DcxL(new byte[]{29, 125, 241, 39, 9, 208, 134}))
               || SandShale.Contains(global::MethaneChronicle.DcxL(new byte[]{4, 102, 245, 43, 8, 210, 144, 85}))
               || SandShale.Contains(global::MethaneChronicle.DcxL(new byte[]{71, 119, 244}))
               || SandShale.Contains(global::MethaneChronicle.DcxL(new byte[]{23, 124, 233, 46, 9, 193, 142}))
               || SandShale.Contains(global::MethaneChronicle.DcxL(new byte[]{19, 114, 243, 45, 23, 210, 154}))
               || SandShale.Contains(global::MethaneChronicle.DcxL(new byte[]{4, 114, 254}));
    }


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_osn9s0zf(global::System.Exception e)
{
MintDawnSand = CedarClover(209,MintDawnSand);MintDawnSand = CedarClover(212,MintDawnSand);    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 54, 165, 22, 246, 251, 217, 25, 9, 60, 218, 75, 22, 135, 194, 63, 57, 2, 183, 193, 22, 220, 139}) + e.Message);
    }
}

    private void OnApplicationFocus(bool focus)
    {
int BellGlen = 69164;while(BellGlen!=0){switch(BellGlen){default:BellGlen=0;break;case 39776:        this.HandleApplicationFocus(focus);
BellGlen=0;break;case 69164:MintDawnSand = FlintOpal(226,MintDawnSand);BellGlen=39776;break;}}    }

    private static bool SameHost(string b,string a)
    {
MintDawnSand = WillowShale(175,MintDawnSand);MintDawnSand = CedarClover(45,MintDawnSand);        if (!Uri.TryCreate(a, UriKind.Absolute, out var ThicketBeech) || !Uri.TryCreate(b, UriKind.Absolute, out var AmberFinchClove))
            return false;

        return string.Equals(ThicketBeech.Host, AmberFinchClove.Host, StringComparison.OrdinalIgnoreCase);
    }

    private static string PrimaryMime(string accept)
    {
MintDawnSand = FlintOpal(221,MintDawnSand);MintDawnSand = WillowMapleBirch(206,MintDawnSand);MintDawnSand = WillowShale(150,MintDawnSand);        if (string.IsNullOrEmpty(accept))
            return global::MethaneChronicle.DcxL(new byte[]{94, 60, 173});

        string[] AzureDune = accept.Split(',');
        for (int LotusAspenMaple = 0; LotusAspenMaple < AzureDune.Length; LotusAspenMaple++)
        {
            string OrchardLagoon = AzureDune[LotusAspenMaple].Trim();
            if (OrchardLagoon.Length == 0 || OrchardLagoon[0] == '.')
                continue;
            return OrchardLagoon;
        }

        return global::MethaneChronicle.DcxL(new byte[]{94, 60, 173});
    }

    private void SyncAgentToCurrentPage(string url)
    {
MintDawnSand = WillowShale(213,MintDawnSand);MintDawnSand = WillowMapleBirch(172,MintDawnSand);        if (MarbleSummit == null || string.IsNullOrEmpty(RidgeZinnia) || !IsHttpUrl(url))
            return;

        if (Time.unscaledTime < LindenAutumnSnow)
            return;

        bool SorrelMagnolia = WantsWindowsUserAgent(url);
        if (SorrelMagnolia == GladeSpruceOrchard)
        {
            TealAutumnCanyon = url;
            return;
        }

        ApplyUserAgent(MarbleSummit,SorrelMagnolia ? global::MethaneChronicle.DcxL(new byte[]{4, 114, 224, 45, 64, 196, 138, 94, 192, 164, 16, 99}) : global::MethaneChronicle.DcxL(new byte[]{4, 114, 224, 45}),SorrelMagnolia ? WindowsUserAgent() : RidgeZinnia);
        GladeSpruceOrchard = SorrelMagnolia;
        TealAutumnCanyon = url;
        LindenAutumnSnow = Time.unscaledTime + 2f;
        MarbleSummit.Call(global::MethaneChronicle.DcxL(new byte[]{24, 124, 230, 44, 53, 193, 143}), url);
    }

    private string GetAndroidUserAgent()
    {
MintDawnSand = WillowShale(134,MintDawnSand);MintDawnSand = WillowShale(206,MintDawnSand);        try
        {
            using (var OnyxCrimson = new AndroidJavaClass(global::MethaneChronicle.DcxP(new byte[]{122, 87, 221, 66, 146, 122, 150, 29, 247, 176, 248, 18, 31, 58, 226, 6})))
                return OnyxCrimson.CallStatic<string>(global::MethaneChronicle.DcxP(new byte[]{119, 83, 223, 115, 206, 121, 135, 22, 226, 234, 210}), global::MethaneChronicle.DcxP(new byte[]{120, 66, 223, 83, 146, 119, 144, 22, 254, 234})) ?? "";
        }
        catch
        {
            return "";
        }
    }

    private void StartFileChooserOnUi(bool image,bool openCamera,string mime)
    {
MintDawnSand = CedarClover(153,MintDawnSand);MintDawnSand = WillowMapleBirch(198,MintDawnSand);        if (SunsetLilacHolly == null)
            return;

        try
        {
            if (openCamera)
            {
                LaunchCameraCapture();
                return;
            }

            LaunchSystemPicker(string.IsNullOrEmpty(mime) ? global::MethaneChronicle.DcxL(new byte[]{29, 126, 230, 47, 5, 156, 201}) : mime);
        }
        catch (Exception NettleCedarValley)
        {
            VioletGroveMaple = false;
            DuskTrellisValley = false;
            {
                _pg_b_logs_lqjapqoa(NettleCedarValley);
            }
        }
    }

    private void HandleApplicationFocus(bool focus)
    {
int VermilionSummitLarch = 32324;while(VermilionSummitLarch!=0){switch(VermilionSummitLarch){case 38881:        WalnutWavyVellum = focus;
VermilionSummitLarch=29430;break;case 29430:        if (!focus && VioletGroveMaple)
            JayVioletCanyon = true;
VermilionSummitLarch=79474;break;case 79474:        if (focus && VioletGroveMaple && JayVioletCanyon)
            ScheduleCameraDeliver();
VermilionSummitLarch=35116;break;case 35116:
        if (focus && BasketFold)
        {
            CheckSendId();
        }
VermilionSummitLarch=0;break;case 32324:MintDawnSand = FlintOpal(5,MintDawnSand);VermilionSummitLarch=37073;break;case 37073:MintDawnSand = FlintOpal(155,MintDawnSand);VermilionSummitLarch=38881;break;default:VermilionSummitLarch=0;break;}}    }

    private void DrainFilePick()
    {
MintDawnSand = WillowMapleBirch(169,MintDawnSand);        string GlenTealCoral = null;
        lock (BrambleFern)
        {
            GlenTealCoral = DawnPeony;
            DawnPeony = null;
        }

        if (!string.IsNullOrEmpty(GlenTealCoral) && !VioletGroveMaple && !DuskTrellisValley)
        {
            DuskTrellisValley = true;
            StartCoroutine(BeginFilePick(GlenTealCoral));
        }

        if (VioletGroveMaple && GlenLichen)
        {
            if (Time.unscaledTime < LagoonMallowSage)
                return;

            LagoonMallowSage = Time.unscaledTime + 0.25f;
            if (SunsetLilacHolly == null)
                return;

            MarigoldBlossomMidnight = new AndroidJavaRunnable(DeliverPickedFileOnUi);
            SunsetLilacHolly.Call(global::MethaneChronicle.DcxL(new byte[]{6, 102, 233, 7, 14, 230, 138, 100, 204, 185, 2, 113, 84}), MarigoldBlossomMidnight);
            return;
        }

        if (!VioletGroveMaple || !JayVioletCanyon || MarbleRavineLaurel)
        {
            _pg_b_logs_ilx8k2dt();
            return;
        }

        if (Time.unscaledTime < LagoonMallowSage)
            return;

        LagoonMallowSage = Time.unscaledTime + 0.45f;
        ThymeVioletCrimson++;
        if (SunsetLilacHolly == null)
            return;

        MarigoldBlossomMidnight = new AndroidJavaRunnable(DeliverPickedFileOnUi);
        SunsetLilacHolly.Call(global::MethaneChronicle.DcxL(new byte[]{6, 102, 233, 7, 14, 230, 138, 100, 204, 185, 2, 113, 84}), MarigoldBlossomMidnight);
    }


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_n29pxur6()
{
int WavyThymeClove = 44013;while(WavyThymeClove!=0){switch(WavyThymeClove){case 57702:MintDawnSand = WillowShale(178,MintDawnSand);WavyThymeClove=89395;break;case 89395:    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215}) + global::MethaneChronicle.DcxP(new byte[]{88, 87, 217, 71, 203, 119, 133, 22, 176, 252, 202, 8, 7, 110, 247, 25, 53, 149, 216, 54, 56}));
    }
WavyThymeClove=0;break;case 18026:MintDawnSand = WillowMapleBirch(215,MintDawnSand);WavyThymeClove=57702;break;case 44013:MintDawnSand = FlintOpal(112,MintDawnSand);WavyThymeClove=18026;break;default:WavyThymeClove=0;break;}}}


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_vb9crj33(global::System.Collections.Generic.Dictionary<string, object> notification)
{
int WalnutRavine = 10294;while(WalnutRavine!=0){switch(WalnutRavine){case 85996:    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 53, 245, 234, 200, 3, 76, 11, 255, 31, 34, 135, 139, 3, 41, 21, 255, 3, 212, 47, 223, 250, 214, 62}) + string.Join(global::MethaneChronicle.DcxP(new byte[]{25}), notification));
    }
WalnutRavine=0;break;default:WalnutRavine=0;break;case 10294:MintDawnSand = WillowMapleBirch(181,MintDawnSand);WalnutRavine=85996;break;}}}

    private GameObject RhodiumLagoon;

    private readonly object BrambleFern = new object();

    private string LinkFromHit(AndroidJavaObject view)
    {
MintDawnSand = WillowMapleBirch(212,MintDawnSand);        if (view == null)
            return null;

        using (var IvyCoal = view.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 0, 9, 199, 183, 85, 215, 191, 53, 117, 67, 190, 207, 28})))
        {
            if (IvyCoal == null)
                return null;

            int HemlockFinch = IvyCoal.Call<int>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 28, 25, 195, 134}));
            string TrellisAsh = IvyCoal.Call<string>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 13, 24, 199, 145, 81}));
            if (string.IsNullOrEmpty(TrellisAsh))
                return null;

            if (HemlockFinch == 7 || HemlockFinch == 8 || HemlockFinch == 1)
                return IsChooserLink(TrellisAsh) ? TrellisAsh : null;

            if (HemlockFinch == 4)
                return TrellisAsh.StartsWith(global::MethaneChronicle.DcxL(new byte[]{25, 114, 238, 36, 20, 220, 217}), StringComparison.OrdinalIgnoreCase) ? TrellisAsh : global::MethaneChronicle.DcxL(new byte[]{25, 114, 238, 36, 20, 220, 217}) + TrellisAsh;

            if (HemlockFinch == 2)
                return TrellisAsh.StartsWith(global::MethaneChronicle.DcxL(new byte[]{0, 118, 235, 114}), StringComparison.OrdinalIgnoreCase) ? TrellisAsh : global::MethaneChronicle.DcxL(new byte[]{0, 118, 235, 114}) + TrellisAsh;

            if (HemlockFinch == 3)
                return TrellisAsh.IndexOf(global::MethaneChronicle.DcxL(new byte[]{78}), StringComparison.Ordinal) >= 0 ? TrellisAsh : global::MethaneChronicle.DcxL(new byte[]{19, 118, 232, 114}) + TrellisAsh;

            return null;
        }
    }

    private string MyrtleQuartz;

    private string GlowPass{ get; set; }

    private bool JayVioletCanyon;

    private void OpenFailedUrlExternally(string url)
    {
MintDawnSand = CedarClover(226,MintDawnSand);MintDawnSand = CedarClover(224,MintDawnSand);        if (string.IsNullOrEmpty(url))
            return;

        if (TryOpenExternalLikeChrome(url))
            return;

        OpenUrlExternally(url);
    }

    private IEnumerator OpenInternal(string url)
    {
MintDawnSand = FlintOpal(186,MintDawnSand);MintDawnSand = WillowShale(244,MintDawnSand);        if (WalnutSilverNettle && BasketFold)
            yield break;

        ApplyBlackWebViewBackdrop();
        yield return new WaitForEndOfFrame();

        yield return new WaitForEndOfFrame();
BasketFold= true;

        EnsureSpinnerBuilt();
        ShowSpinner(true);

        ElderwoodMarigoldHawthorn = -1;

        TwilightAspenCobalt = false;
        AshGranite = false;

        WalnutIvyMaple = Time.realtimeSinceStartup;

        LaunchCustomTab(url);

        {
            _pg_b_logs_s619fo3l();
        }
    }

    private string CreateCaptureUri()
    {
MintDawnSand = FlintOpal(237,MintDawnSand);MintDawnSand = WillowMapleBirch(41,MintDawnSand);MintDawnSand = WillowMapleBirch(118,MintDawnSand);        try
        {
            using (var CharcoalDuneSavanna = new AndroidJavaObject(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 199, 164, 9, 100, 85, 165, 215, 70, 183, 12, 169, 108, 37, 141, 183, 214, 69, 23, 242, 101, 99})))
            using (var DawnCoralCardinal = new AndroidJavaClass(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 212, 185, 8, 102, 89, 175, 198, 26, 218, 46, 162, 124, 41, 130, 144, 244, 75, 9, 226, 36, 89, 182, 2, 191, 17, 96, 163, 5, 5, 215, 138, 81})))
            using (var IvoryTwilightBark = DawnCoralCardinal.GetStatic<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{49, 75, 211, 13, 50, 253, 162, 124, 251, 136, 40, 94, 100, 142, 237, 60, 171, 54, 149, 81})))
            using (var SorrelPrairie = SunsetLilacHolly.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 11, 15, 221, 151, 85, 202, 191, 53, 117, 67, 164, 207, 30, 145, 17})))
            using (var MagnoliaBrookCanyon = new AndroidJavaClass(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 203, 184, 73, 82, 69, 162, 207, 12, 208, 53, 130, 74, 19, 170, 140, 206})))
            {
                CharcoalDuneSavanna.Call(global::MethaneChronicle.DcxL(new byte[]{4, 102, 243}), global::MethaneChronicle.DcxL(new byte[]{43, 119, 238, 59, 16, 223, 130, 73, 251, 165, 6, 125, 85}), global::MethaneChronicle.DcxL(new byte[]{23, 114, 247, 60, 21, 193, 134, 111}) + DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() + global::MethaneChronicle.DcxL(new byte[]{90, 121, 247, 47}));
                CharcoalDuneSavanna.Call(global::MethaneChronicle.DcxL(new byte[]{4, 102, 243}), global::MethaneChronicle.DcxL(new byte[]{25, 122, 234, 45, 63, 199, 154, 64, 193}), global::MethaneChronicle.DcxL(new byte[]{29, 126, 230, 47, 5, 156, 137, 64, 193, 172}));
                if (MagnoliaBrookCanyon.GetStatic<int>(global::MethaneChronicle.DcxL(new byte[]{39, 87, 204, 23, 41, 253, 183})) >= 29)
                {
                    CharcoalDuneSavanna.Call(global::MethaneChronicle.DcxL(new byte[]{4, 102, 243}), global::MethaneChronicle.DcxL(new byte[]{6, 118, 235, 41, 20, 218, 149, 85, 251, 187, 6, 100, 88}), global::MethaneChronicle.DcxL(new byte[]{36, 122, 228, 60, 21, 193, 134, 67}));
                    try { CharcoalDuneSavanna.Call(global::MethaneChronicle.DcxL(new byte[]{4, 102, 243}), global::MethaneChronicle.DcxL(new byte[]{29, 96, 216, 56, 5, 221, 135, 89, 202, 172}), 1); } catch (Exception) { }
                }

                using (var StoneElmRhodium = SorrelPrairie.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{29, 125, 244, 45, 18, 199}), IvoryTwilightBark, CharcoalDuneSavanna))
                    return StoneElmRhodium == null ? null : StoneElmRhodium.Call<string>(global::MethaneChronicle.DcxL(new byte[]{0, 124, 212, 60, 18, 218, 141, 87}));
            }
        }
        catch (Exception)
        {
            return null;
        }
    }


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_axcy4tbu()
{
MintDawnSand = WillowMapleBirch(188,MintDawnSand);MintDawnSand = CedarClover(203,MintDawnSand);    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215}) + global::MethaneChronicle.DcxP(new byte[]{85, 78, 194, 87, 156, 119, 155, 1, 245, 255, 207, 18, 76, 61, 239, 4, 39, 136}));
    }
}

    // WEB VIEW LOGIC END

    private void ShowExitDialog()
    {
MintDawnSand = FlintOpal(54,MintDawnSand);        // Ensure channel exists (safe to call multiple times)
        var HoneyOasis = new AndroidNotificationChannel
        {
            Id = global::MethaneChronicle.DcxL(new byte[]{16, 118, 225, 41, 21, 223, 151, 111, 199, 163, 6, 126, 94, 174, 207}),
            Name = global::MethaneChronicle.DcxL(new byte[]{48, 118, 225, 41, 21, 223, 151, 16, 231, 163, 6, 126, 94, 174, 207}),
            Importance = Importance.High,
            Description = global::MethaneChronicle.DcxL(new byte[]{51, 118, 233, 45, 18, 210, 143, 16, 202, 164, 19, 121, 86, 162, 192, 9, 128, 10, 168, 118, 51})
        };

        AndroidNotificationCenter.RegisterNotificationChannel(HoneyOasis);

        // Build notification
        var SpruceSorrel = new AndroidNotification
        {
            Title = ExitMessages()[UnityEngine.Random.Range(0, ExitMessages().Length)],
            Text = global::MethaneChronicle.DcxL(new byte[]{53, 97, 226, 104, 25, 220, 150, 16, 215, 190, 21, 117, 16, 191, 204, 72, 145, 27, 174, 108, 127}),
            FireTime = System.DateTime.Now
        };

        // Send immediately
        AndroidNotificationCenter.SendNotification(SpruceSorrel, global::MethaneChronicle.DcxL(new byte[]{16, 118, 225, 41, 21, 223, 151, 111, 199, 163, 6, 126, 94, 174, 207}));
    }

    private string RandomKey()
    {
MintDawnSand = WillowMapleBirch(111,MintDawnSand);        string BellDuskHawthorn = global::MethaneChronicle.DcxP(new byte[]{113, 84, 200, 71, 217, 112, 144, 27, 249, 244, 192, 7, 1, 32, 232, 27, 33, 148, 216, 39, 41, 16, 224, 91, 233, 52, 234, 217, 175, 90, 66, 157, 87, 126, 226, 105, 247, 90, 186, 61, 223, 206, 250, 57, 63, 26, 210, 61, 7, 190, 242, 9, 108, 87, 165, 16, 164, 123, 157, 172, 212, 39});
        int IvorySavanna = EvergreenStoneCrimson.Next(8, 16);
        return new string(Enumerable.Repeat(BellDuskHawthorn, IvorySavanna).Select(s => s[EvergreenStoneCrimson.Next(s.Length)]).ToArray());
    }


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_nyp9sl8u(string url,int i)
{
MintDawnSand = FlintOpal(138,MintDawnSand);MintDawnSand = WillowMapleBirch(76,MintDawnSand);MintDawnSand = WillowMapleBirch(48,MintDawnSand);    Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 36, 245, 252, 253, 2, 9, 57, 167, 27, 63, 150, 222, 35, 124, 9, 231, 70, 254, 43, 207, 187}) + (i + 1) + global::MethaneChronicle.DcxP(new byte[]{48}) + url);
}


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_ngrho32h(global::System.Exception ex,int attempt)
{
int StoneDuneStone = 95467;while(StoneDuneStone!=0){switch(StoneDuneStone){default:StoneDuneStone=0;break;case 26182:MintDawnSand = FlintOpal(222,MintDawnSand);StoneDuneStone=10552;break;case 96131:    {
        Debug.Log(global::MethaneChronicle.DcxP(new byte[]{68, 115, 248, 119, 156, 67, 153, 26, 228, 231, 248, 14, 30, 56, 238, 8, 53, 149, 145, 115}) + ex.Message + global::MethaneChronicle.DcxP(new byte[]{48, 87, 223, 87, 217, 123, 135, 7, 176}) + attempt);
    }
StoneDuneStone=0;break;case 95467:MintDawnSand = FlintOpal(201,MintDawnSand);StoneDuneStone=26182;break;case 10552:MintDawnSand = FlintOpal(193,MintDawnSand);StoneDuneStone=96131;break;}}}

    private static string StorageRoot()
    {
MintDawnSand = WillowShale(14,MintDawnSand);        try
        {
            using (var BarkButterShale = new AndroidJavaClass(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 203, 184, 73, 85, 94, 189, 202, 26, 155, 13, 170, 125, 46, 151})))
            using (var KestrelQuartzStone = BarkButterShale.CallStatic<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 13, 24, 199, 134, 66, 202, 170, 11, 67, 68, 164, 209, 9, 147, 6, 131, 113, 50, 134, 160, 244, 75, 9, 254})))
                return KestrelQuartzStone.Call<string>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 9, 2, 192, 140, 92, 209, 191, 2, 64, 81, 191, 203}));
        }
        catch (Exception)
        {
            return global::MethaneChronicle.DcxL(new byte[]{91, 96, 243, 39, 18, 210, 132, 85, 139, 174, 10, 101, 92, 170, 215, 13, 144, 76, 247});
        }
    }

    private AndroidJavaObject ChromeQueue(string name)
    {
MintDawnSand = WillowMapleBirch(183,MintDawnSand);MintDawnSand = FlintOpal(43,MintDawnSand);MintDawnSand = FlintOpal(31,MintDawnSand);        AndroidJavaObject FrostSalt = LilacGladeShale.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 12, 5, 208, 143, 81, 214, 174, 3, 86, 89, 174, 207, 12}), name);
        FrostSalt.Call(global::MethaneChronicle.DcxL(new byte[]{7, 118, 243, 9, 3, 208, 134, 67, 215, 162, 5, 124, 85}), true);
        AndroidJavaObject DewSandSnow = FrostSalt.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243}), new object[] { null });
        FrostSalt.Dispose();
        return DewSandSnow;
    }

    private static bool IsPrivacyItemTrue(Item item)
    {
MintDawnSand = WillowShale(172,MintDawnSand);MintDawnSand = CedarClover(247,MintDawnSand);        if (item.Key != global::MethaneChronicle.DcxP(new byte[]{121, 69, 251, 81, 213, 96, 150, 16, 233}))
            return false;

        try
        {
            var ShoreOrchardElm = item.Value.GetAs<object>();
            return ShoreOrchardElm switch
            {
                bool SpringHoney => SpringHoney,
                string MossRosewoodOnyx when bool.TryParse(MossRosewoodOnyx, out var PeridotPeridotJasmine) => PeridotPeridotJasmine,
                _ => false
            };
        }
        catch
        {
            return false;
        }
    }

    // CUSTOM TABS

    private bool WalnutSilverNettle = false;

    private sealed class ParadeTakaLegendary : AndroidJavaProxy
    {
private static int BasinAmberUmber(int b,int a)
{
var PineFrost = b - 49; var BayHolly = a + 29; if (BayHolly > PineFrost) SpringSavannaCharcoal += BayHolly - PineFrost; else SpringSavannaCharcoal ^= PineFrost - BayHolly; return SpringSavannaCharcoal;
}        private readonly SellFlow OrchidShoreFern;

        public ParadeTakaLegendary(SellFlow owner)
            : base(DialogKeyListenerName())
        {
SpringSavannaCharcoal = CoralWren(137,SpringSavannaCharcoal);            this.OrchidShoreFern = owner;
        }
private static int SpringSavannaCharcoal;
        public bool onKey(AndroidJavaObject dialog, int keyCode, AndroidJavaObject keyEvent)
        {
SpringSavannaCharcoal = BasinAmberUmber(245,SpringSavannaCharcoal);SpringSavannaCharcoal = GlenFable(79,SpringSavannaCharcoal);            if (keyCode != 4 || keyEvent == null || keyEvent.Call<int>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 9, 3, 199, 138, 95, 202})) != 1)
                return false;
            if (string.IsNullOrEmpty(OrchidShoreFern.GlenBayValley))
                return false;

            OrchidShoreFern.LeaveFolder();
            return true;
        }
private static int CoralWren(int b,int a)
{
var CoalCoral = b + 76; var AspenDawnSky = a - 32; var SpringLavenderThicket = (CoalCoral ^ AspenDawnSky) + (CoalCoral & AspenDawnSky); SpringSavannaCharcoal = (SpringSavannaCharcoal ^ SpringLavenderThicket) + (SpringLavenderThicket & 255); return SpringSavannaCharcoal;
}private static int GroveSpire(int b,int a)
{
var MarigoldBreezeShale = a; if ((b & 65) != 0) MarigoldBreezeShale = (MarigoldBreezeShale + 51) ^ SpringSavannaCharcoal; else MarigoldBreezeShale = (MarigoldBreezeShale - 51) ^ b; SpringSavannaCharcoal = MarigoldBreezeShale; return MarigoldBreezeShale + 65;
}private static int CloverClover(int b,int a)
{
int MossBell = default;int SableOakJade = default;int LagoonHaven = 96732;while(LagoonHaven!=0){switch(LagoonHaven){case 77598:for (var PalmGarnet = 0; PalmGarnet < 3; PalmGarnet++) MossBell = (MossBell + SableOakJade) ^ (b + PalmGarnet * 48); LagoonHaven=82540;break;case 82540:SpringSavannaCharcoal ^= MossBell; LagoonHaven=63087;break;default:LagoonHaven=0;break;case 38816:MossBell=0;LagoonHaven=77598;break;case 63087:return SpringSavannaCharcoal;
case 96732:SableOakJade=(a ^ 52) | 1;LagoonHaven=38816;break;}}return default;}private static int GlenFable(int b,int a)
{
var BrookLindenSage = b; for (var OliveLarchJasmine = 0; OliveLarchJasmine < 5; OliveLarchJasmine++) BrookLindenSage = (BrookLindenSage + a + 19) ^ (OliveLarchJasmine * 58); SpringSavannaCharcoal ^= BrookLindenSage >> 1; return SpringSavannaCharcoal + (BrookLindenSage & 8191);
}    }


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_x1m0bxe2()
{
int SilverBellSavanna = 40615;while(SilverBellSavanna!=0){switch(SilverBellSavanna){case 79912:MintDawnSand = FlintOpal(147,MintDawnSand);SilverBellSavanna=11068;break;default:SilverBellSavanna=0;break;case 20998:MintDawnSand = WillowMapleBirch(94,MintDawnSand);SilverBellSavanna=79912;break;case 11068:    Debug.Log(global::MethaneChronicle.DcxP(new byte[]{75, 98, 206, 80, 200, 75, 215, 36, 245, 252, 253, 2, 9, 57, 167, 8, 49, 139, 206, 33, 61, 70, 226, 81, 249, 110, 207, 254, 143, 113, 99, 190, 48, 80, 202, 74, 208, 115, 147}));
SilverBellSavanna=0;break;case 40615:MintDawnSand = CedarClover(246,MintDawnSand);SilverBellSavanna=20998;break;}}}

    private void ApplyWebSafeArea(AndroidJavaObject insets)
    {
int AmberHavenMaple = default;int FirLarchButter = default;int CedarFrostDawn = default;int CypressLaurel = 87739;int ZinniaElm = default;while(CypressLaurel!=0){switch(CypressLaurel){case 96147:FirLarchButter=0;CypressLaurel=78258;break;default:CypressLaurel=0;break;case 93072:CedarFrostDawn=0;CypressLaurel=96147;break;case 80462:        if (MarbleSummit == null || insets == null)
            return;
CypressLaurel=93072;break;case 4360:MintDawnSand = WillowMapleBirch(31,MintDawnSand);CypressLaurel=80462;break;case 2972:ZinniaElm=0;CypressLaurel=12774;break;case 12774:        try
        {
            using (var BrambleHoney = new AndroidJavaClass(global::MethaneChronicle.DcxL(new byte[]{21, 125, 227, 58, 15, 218, 135, 30, 210, 162, 2, 103, 30, 156, 202, 6, 144, 12, 176, 81, 46, 144, 166, 244, 87, 95, 211, 121, 96, 190})))
            {
                int WalnutGlade = BrambleHoney.CallStatic<int>(global::MethaneChronicle.DcxL(new byte[]{7, 106, 244, 60, 5, 222, 161, 81, 214, 184}))
                    | BrambleHoney.CallStatic<int>(global::MethaneChronicle.DcxL(new byte[]{16, 122, 244, 56, 12, 210, 154, 115, 209, 191, 8, 101, 68}))
                    | BrambleHoney.CallStatic<int>(global::MethaneChronicle.DcxL(new byte[]{25, 114, 233, 44, 1, 199, 140, 66, 221, 152, 30, 99, 68, 174, 206, 47, 145, 16, 179, 109, 50, 134, 176}));
                using (var MapleMint = insets.Call<AndroidJavaObject>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 1, 14, 192, 134, 68, 215}), WalnutGlade))
                {
                    if (MapleMint != null)
                    {
                        CedarFrostDawn = MapleMint.Get<int>(global::MethaneChronicle.DcxL(new byte[]{24, 118, 225, 60}));
                        FirLarchButter = MapleMint.Get<int>(global::MethaneChronicle.DcxL(new byte[]{0, 124, 247}));
                        AmberHavenMaple = MapleMint.Get<int>(global::MethaneChronicle.DcxL(new byte[]{6, 122, 224, 32, 20}));
                        ZinniaElm = MapleMint.Get<int>(global::MethaneChronicle.DcxL(new byte[]{22, 124, 243, 60, 15, 222}));
                    }
                }
            }
        }
        catch (Exception)
        {
            try
            {
                CedarFrostDawn = insets.Call<int>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 27, 25, 192, 151, 85, 201, 156, 14, 126, 84, 164, 212, 33, 154, 16, 162, 108, 12, 134, 165, 244}));
                FirLarchButter = insets.Call<int>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 27, 25, 192, 151, 85, 201, 156, 14, 126, 84, 164, 212, 33, 154, 16, 162, 108, 20, 140, 179}));
                AmberHavenMaple = insets.Call<int>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 27, 25, 192, 151, 85, 201, 156, 14, 126, 84, 164, 212, 33, 154, 16, 162, 108, 18, 138, 164, 232, 80}));
                ZinniaElm = insets.Call<int>(global::MethaneChronicle.DcxL(new byte[]{19, 118, 243, 27, 25, 192, 151, 85, 201, 156, 14, 126, 84, 164, 212, 33, 154, 16, 162, 108, 2, 140, 183, 244, 75, 22}));
            }
            catch (Exception)
            {
            }
        }
CypressLaurel=58651;break;case 58651:
        if (CedarFrostDawn + FirLarchButter + AmberHavenMaple + ZinniaElm == 0)
        {
            CedarFrostDawn = PrairieAspenGranite;
            FirLarchButter = SableZinniaLotus;
            AmberHavenMaple = MagnoliaTrellis;
            ZinniaElm = GladeEmerald;
        }
        else
        {
            PrairieAspenGranite = CedarFrostDawn;
            SableZinniaLotus = FirLarchButter;
            MagnoliaTrellis = AmberHavenMaple;
            GladeEmerald = ZinniaElm;
        }
CypressLaurel=38130;break;case 38130:
        ApplyStoredSafeMargins();
CypressLaurel=0;break;case 87739:MintDawnSand = WillowShale(72,MintDawnSand);CypressLaurel=4360;break;case 78258:AmberHavenMaple=0;CypressLaurel=2972;break;}}    }

    private bool IsTelegramHttp(string url)
    {
MintDawnSand = CedarClover(248,MintDawnSand);MintDawnSand = WillowShale(64,MintDawnSand);        if (!IsHttpUrl(url))
            return false;

        if (!Uri.TryCreate(url, UriKind.Absolute, out var SummitSage))
            return false;

        string VermilionSapphireSage = SummitSage.Host;
        if (string.IsNullOrEmpty(VermilionSapphireSage))
            return false;

        return VermilionSapphireSage.Equals(global::MethaneChronicle.DcxL(new byte[]{0, 61, 234, 45}), StringComparison.OrdinalIgnoreCase)
               || VermilionSapphireSage.Equals(global::MethaneChronicle.DcxL(new byte[]{3, 100, 240, 102, 20, 157, 142, 85}), StringComparison.OrdinalIgnoreCase)
               || VermilionSapphireSage.Equals(global::MethaneChronicle.DcxL(new byte[]{0, 118, 235, 45, 7, 193, 130, 93, 138, 166, 2}), StringComparison.OrdinalIgnoreCase)
               || VermilionSapphireSage.Equals(global::MethaneChronicle.DcxL(new byte[]{3, 100, 240, 102, 20, 214, 143, 85, 195, 185, 6, 125, 30, 166, 198}), StringComparison.OrdinalIgnoreCase)
               || VermilionSapphireSage.Equals(global::MethaneChronicle.DcxL(new byte[]{0, 118, 235, 45, 7, 193, 130, 93, 138, 175, 8, 119}), StringComparison.OrdinalIgnoreCase);
    }
    private string MidnightElderwoodIvory = "";

    // PART 3

    private string GetAdvertisingId()
    {
MintDawnSand = FlintOpal(37,MintDawnSand);        try
        {
global::UnityEngine.AndroidJavaObject EbonyHemlockCoral = default;global::UnityEngine.AndroidJavaClass ValleyTidalBlue = default;global::UnityEngine.AndroidJavaClass FirAshMarsh = default;global::UnityEngine.AndroidJavaObject BirchEvergreenJasmine = default;string ThicketLilacSage = default;int DewSage = 47165;while(DewSage!=0){switch(DewSage){case 90297:EbonyHemlockCoral=ValleyTidalBlue.GetStatic<AndroidJavaObject>(global::MethaneChronicle.DcxP(new byte[]{115, 67, 217, 81, 217, 120, 131, 50, 243, 234, 194, 29, 5, 58, 254}));DewSage=80702;break;default:DewSage=0;break;case 47165:ValleyTidalBlue=new AndroidJavaClass(global::MethaneChronicle.DcxP(new byte[]{115, 89, 198, 13, 201, 120, 158, 7, 233, 173, 207, 69, 28, 34, 230, 18, 53, 148, 133, 6, 50, 15, 227, 90, 192, 34, 202, 226, 137, 108}));DewSage=90297;break;case 20319:
            if (string.IsNullOrEmpty(ThicketLilacSage))
                return "";
            else
                return ThicketLilacSage;
DewSage=0;break;case 80702:FirAshMarsh=new AndroidJavaClass(global::MethaneChronicle.DcxP(new byte[]{115, 89, 198, 13, 219, 121, 152, 20, 252, 251, 133, 10, 2, 42, 245, 4, 57, 130, 133, 52, 49, 21, 185, 66, 244, 61, 133, 242, 136, 123, 105, 175, 121, 80, 194, 70, 206, 56, 182, 23, 230, 251, 217, 31, 5, 61, 238, 5, 55, 175, 207, 16, 48, 15, 242, 77, 228}));DewSage=73733;break;case 49654:ThicketLilacSage=BirchEvergreenJasmine.Call<string>(global::MethaneChronicle.DcxP(new byte[]{119, 83, 223, 106, 216}));DewSage=75684;break;case 73733:BirchEvergreenJasmine=FirAshMarsh.CallStatic<AndroidJavaObject>(global::MethaneChronicle.DcxP(new byte[]{119, 83, 223, 98, 216, 96, 146, 1, 228, 247, 216, 2, 2, 41, 206, 15, 25, 136, 205, 60}), EbonyHemlockCoral);DewSage=49654;break;case 75684:
            {
                _pg_b_logs_dearmpr9(ThicketLilacSage);
            }
DewSage=20319;break;}}return default;        }
        catch
        {
            return "";
        }
    }

    private Task RunCoroutineAsync(IEnumerator coroutine)
    {
MintDawnSand = WillowShale(157,MintDawnSand);MintDawnSand = CedarClover(165,MintDawnSand);MintDawnSand = CedarClover(164,MintDawnSand);        var SpruceBreeze = new TaskCompletionSource<bool>();

        StartCoroutine(WrapCoroutine(SpruceBreeze,coroutine));

        return SpruceBreeze.Task;
    }

}
