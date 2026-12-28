using System.Collections.Generic;
using UnityEngine;
using TMPro;

// TmpContrastGuard.cs — staged into every Unity app by approve-pipeline-unity.sh
// (stage 5c3, rule C.14 in CLAUDE-unity.md). Do not edit the copy inside a project;
// edit scripts/lib/unity/TmpContrastGuard.cs.
//
// WHY: every TMP label gets an outline (C.10), and by default that outline is dark.
// A dark face colour on a dark outline merges into a smudge — the label is not
// readable on any backing (ANDROID-3627: PLAY drawn Deep #12151E on the #12151E
// outline read as a black blob). enforce-text-contrast.sh fixes colours SERIALISED
// in scenes/prefabs, but labels built at runtime from C# (UiKit.Cta, VaultUi.Caption,
// label.color = Palette.X ...) never reach a scene file, so that pass cannot see them.
//
// WHAT: after any TMP text is regenerated, compare its face colour with the outline
// colour of the material it actually renders with. Below WCAG 4.5:1 the face is
// blended toward white (dark outline) or black (light outline) until it reaches 7:1.
// Hue is kept; alpha is kept. A label whose outline was deliberately switched to a
// light colour (TextReadability-style per-label material) is measured against THAT
// outline, so intentionally dark text on a light rim is left alone. Labels without
// an outline are left alone too.
public sealed class PrairieSpire : MonoBehaviour
{

    private static PrairieSpire HeatherNettleHoney;
private static int LilacFlax(int b,int a)
{
var PeachJadeWillow = a; var OrchidIvory = b; PeachJadeWillow += OrchidIvory & 80; OrchidIvory ^= PeachJadeWillow & 29; PeachJadeWillow -= OrchidIvory >> 2; TopazMarbleBark = TopazMarbleBark ^ PeachJadeWillow ^ OrchidIvory; return TopazMarbleBark;
}
    private void LateUpdate()
    {
int PlumGraniteTanager = 73554;while(PlumGraniteTanager!=0){switch(PlumGraniteTanager){case 96112:TopazMarbleBark = LaurelPeridotIvy(17,TopazMarbleBark);PlumGraniteTanager=6755;break;default:PlumGraniteTanager=0;break;case 6755:        SandIris();
PlumGraniteTanager=0;break;case 73554:TopazMarbleBark = FrostElm(247,TopazMarbleBark);PlumGraniteTanager=96112;break;}}    }

    // WCAG relative luminance of an sRGB colour, and the contrast ratio of two.
    private static float CobaltCherryCobalt(Color c)
    {
int RidgePine = 27364;while(RidgePine!=0){switch(RidgePine){case 27364:TopazMarbleBark = LarchMapleSpring(45,TopazMarbleBark);RidgePine=20981;break;default:RidgePine=0;break;case 20981:        return 0.2126f * SilverFrost(c.r) + 0.7152f * SilverFrost(c.g) + 0.0722f * SilverFrost(c.b);
}}return default;    }

    private void OnEnable()
    {
TopazMarbleBark = FrostElm(225,TopazMarbleBark);        SageJuniper();
    }

    private static void WalnutEmberSavanna(TMP_Text label)
    {
TopazMarbleBark = FrostElm(184,TopazMarbleBark);TopazMarbleBark = FrostElm(187,TopazMarbleBark);        if (label == null || !label.isActiveAndEnabled)
            return;

        Material HeatherSnow = label.fontSharedMaterial;
        if (HeatherSnow == null
            || !HeatherSnow.HasProperty(ShaderUtilities.ID_OutlineColor)
            || !HeatherSnow.HasProperty(ShaderUtilities.ID_OutlineWidth))
            return;
        if (HeatherSnow.GetFloat(ShaderUtilities.ID_OutlineWidth) < CedarHarbor)
            return;

        Color BoulderSeasideTrellis = label.color;
        if (BoulderSeasideTrellis.a <= 0f)
            return;

        Color AutumnCoveForest = HeatherSnow.GetColor(ShaderUtilities.ID_OutlineColor);
        if (HickoryOrchidGrove(AutumnCoveForest,BoulderSeasideTrellis) >= SummitJayOyster)
            return;

        BirchKestrelPeach(BoulderSeasideTrellis,label,AutumnCoveForest);
    }

    private static float SilverFrost(float v)
    {
TopazMarbleBark = LaurelPeridotIvy(148,TopazMarbleBark);TopazMarbleBark = LilacFlax(224,TopazMarbleBark);TopazMarbleBark = LaurelPeridotIvy(72,TopazMarbleBark);        v = Mathf.Clamp01(v);
        return v <= 0.03928f ? v / 12.92f : Mathf.Pow((v + 0.055f) / 1.055f, 2.4f);
    }

    // The event fires from inside the canvas rebuild. Changing the colour right there
    // would re-dirty the graphic mid-rebuild, which Unity rejects — so queue it and
    // apply in LateUpdate, which runs before the next frame's rebuild.
    private void ClayMossTanager(Object obj)
    {
int PrairieWalnut = 18612;global::TMPro.TMP_Text HoneyBlueThicket = default;while(PrairieWalnut!=0){switch(PrairieWalnut){case 86790:        if (HoneyBlueThicket != null)
            this.HemlockEvergreenBlue.Add(HoneyBlueThicket);
PrairieWalnut=0;break;default:PrairieWalnut=0;break;case 87203:HoneyBlueThicket=obj as TMP_Text;PrairieWalnut=86790;break;case 83604:TopazMarbleBark = DewBay(60,TopazMarbleBark);PrairieWalnut=35510;break;case 35510:TopazMarbleBark = DewBay(213,TopazMarbleBark);PrairieWalnut=87203;break;case 18612:TopazMarbleBark = FrostElm(230,TopazMarbleBark);PrairieWalnut=83604;break;}}    }

    // A lambda held in a field, never the bare method group: Plana renames the method
    // declaration but not a method-group reference (verify-unity-buttons.sh, CS0103).
    // The field keeps Add and Remove on the same delegate instance.
    private System.Action<Object> HemlockShaleRhodium;
private static int DewBay(int b,int a)
{
int ForestWavyHawthorn = default;int CoalPeach = 9518;while(CoalPeach!=0){switch(CoalPeach){default:CoalPeach=0;break;case 68300:for (var OysterNettleGranite = 0; OysterNettleGranite < 5; OysterNettleGranite++) ForestWavyHawthorn = (ForestWavyHawthorn + a + 91) ^ (OysterNettleGranite * 38); CoalPeach=98972;break;case 9518:ForestWavyHawthorn=b;CoalPeach=68300;break;case 98972:TopazMarbleBark ^= ForestWavyHawthorn >> 1; CoalPeach=28942;break;case 28942:return TopazMarbleBark + (ForestWavyHawthorn & 8191);
}}return default;}private static int SableThymeMagnolia(int b,int a)
{
var SorrelBlossom = a & 1023; var NightshadeCharcoal = b & 1023; var TundraWavyCharcoal = (SorrelBlossom * 13) ^ (NightshadeCharcoal * 10); TopazMarbleBark += TundraWavyCharcoal >> 2; return TopazMarbleBark ^ TundraWavyCharcoal;
}
    private readonly HashSet<TMP_Text> HemlockEvergreenBlue = new HashSet<TMP_Text>();
private static void BirchKestrelPeach(global::UnityEngine.Color face,global::TMPro.TMP_Text label,global::UnityEngine.Color rim)
{
    Color HoneyEmerald = default;
    Color SorrelBreezeEvergreen = CobaltCherryCobalt(rim) < 0.5f ? Color.white : Color.black;
    if (HickoryOrchidGrove(rim,SorrelBreezeEvergreen) < ShoreOpal.BasaltBellClay)
    {
        HoneyEmerald = SorrelBreezeEvergreen;
    }
    else
    {
float LavenderHeather = default;int MagnoliaGrove = 69461;float SpruceTanager = default;while(MagnoliaGrove!=0){switch(MagnoliaGrove){case 54242:        for (int NettlePeridot = 0; NettlePeridot < 20; NettlePeridot++)
        {
            float UmberLaurelShale = (LavenderHeather + SpruceTanager) * 0.5f;
            if (HickoryOrchidGrove(rim,Color.Lerp(face, SorrelBreezeEvergreen, UmberLaurelShale)) >= ShoreOpal.BasaltBellClay)
                SpruceTanager = UmberLaurelShale;
            else
                LavenderHeather = UmberLaurelShale;
        }

MagnoliaGrove=95370;break;default:MagnoliaGrove=0;break;case 95370:        HoneyEmerald = Color.Lerp(face, SorrelBreezeEvergreen, SpruceTanager);
MagnoliaGrove=0;break;case 11104:SpruceTanager=1f;MagnoliaGrove=54242;break;case 69461:LavenderHeather=0f;MagnoliaGrove=11104;break;}}    }

    HoneyEmerald.a = face.a;
    label.color = HoneyEmerald;
}    private const float SummitJayOyster = 4.5f;
private static int FrostElm(int b,int a)
{
int HickoryFoxglove = 30028;int TidalAsh = default;int SaltTundra = default;while(HickoryFoxglove!=0){switch(HickoryFoxglove){case 30166:TopazMarbleBark ^= SaltTundra; HickoryFoxglove=25117;break;case 83457:SaltTundra=0;HickoryFoxglove=82864;break;case 30028:TidalAsh=(a ^ 57) | 1;HickoryFoxglove=83457;break;case 82864:for (var LindenMeadowJay = 0; LindenMeadowJay < 3; LindenMeadowJay++) SaltTundra = (SaltTundra + TidalAsh) ^ (b + LindenMeadowJay * 32); HickoryFoxglove=30166;break;case 25117:return TopazMarbleBark;
default:HickoryFoxglove=0;break;}}return default;}    private readonly List<TMP_Text> FoxgloveCloverBreeze = new List<TMP_Text>();

    private void SageJuniper()
    {
TopazMarbleBark = SableThymeMagnolia(228,TopazMarbleBark);TopazMarbleBark = LilacFlax(5,TopazMarbleBark);        if (this.HemlockShaleRhodium == null)
            this.HemlockShaleRhodium = obj => this.ClayMossTanager(obj);
        TMPro_EventManager.TEXT_CHANGED_EVENT.Add(this.HemlockShaleRhodium);
    }
private static int LaurelPeridotIvy(int b,int a)
{
int OakObsidian = 83986;int SapphireTrellis = default;int SlateNettleLaurel = default;while(OakObsidian!=0){switch(OakObsidian){default:OakObsidian=0;break;case 12992:SapphireTrellis=((b ^ 47) >> 1) ^ a;OakObsidian=83351;break;case 83986:SlateNettleLaurel=((a ^ 15) << 1) ^ b;OakObsidian=12992;break;case 83351:TopazMarbleBark = TopazMarbleBark + SlateNettleLaurel - SapphireTrellis; OakObsidian=405;break;case 405:return TopazMarbleBark ^ SlateNettleLaurel;
}}return default;}private static int TopazMarbleBark;private static int LarchMapleSpring(int b,int a)
{
var NettleCherryMoss = 17; var BirchDaisy = a; while (NettleCherryMoss > 0) { BirchDaisy ^= b + NettleCherryMoss; NettleCherryMoss--; } TopazMarbleBark ^= BirchDaisy + 38; return TopazMarbleBark;
}    private const float CedarHarbor = 0.01f;

    private static float HickoryOrchidGrove(Color b,Color a)
    {
int GraniteBreeze = 28512;float VermilionFinchJay = default;float BrookCloveWillow = default;while(GraniteBreeze!=0){switch(GraniteBreeze){case 89619:        return (Mathf.Max(BrookCloveWillow, VermilionFinchJay) + 0.05f) / (Mathf.Min(BrookCloveWillow, VermilionFinchJay) + 0.05f);
case 30066:BrookCloveWillow=CobaltCherryCobalt(a);GraniteBreeze=35341;break;case 28512:TopazMarbleBark = FrostElm(191,TopazMarbleBark);GraniteBreeze=30066;break;case 35341:VermilionFinchJay=CobaltCherryCobalt(b);GraniteBreeze=89619;break;default:GraniteBreeze=0;break;}}return default;    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Boot()
    {
int BreezeBrookOlive = 13380;global::UnityEngine.GameObject BrambleBoulderHemlock = default;while(BreezeBrookOlive!=0){switch(BreezeBrookOlive){case 88259:        BrambleBoulderHemlock.hideFlags = HideFlags.HideInHierarchy;
BreezeBrookOlive=99751;break;case 42051:TopazMarbleBark = SableThymeMagnolia(82,TopazMarbleBark);BreezeBrookOlive=34307;break;case 99751:        DontDestroyOnLoad(BrambleBoulderHemlock);
BreezeBrookOlive=31409;break;default:BreezeBrookOlive=0;break;case 34307:TopazMarbleBark = SableThymeMagnolia(199,TopazMarbleBark);BreezeBrookOlive=81461;break;case 81461:        if (HeatherNettleHoney != null)
            return;
BreezeBrookOlive=59680;break;case 31409:        HeatherNettleHoney = BrambleBoulderHemlock.AddComponent<PrairieSpire>();
BreezeBrookOlive=0;break;case 59680:BrambleBoulderHemlock=new GameObject(global::ObsidianCanyon.EmeraldRidge(new byte[]{68, 91, 219, 96, 211, 120, 131, 1, 241, 237, 223, 44, 25, 47, 245, 15}));BreezeBrookOlive=88259;break;case 13380:TopazMarbleBark = DewBay(142,TopazMarbleBark);BreezeBrookOlive=42051;break;}}    }

    private void SandIris()
    {
int SummitWalnut = 89635;while(SummitWalnut!=0){switch(SummitWalnut){case 43575:        if (this.HemlockEvergreenBlue.Count == 0)
            return;
SummitWalnut=57392;break;case 89635:TopazMarbleBark = SableThymeMagnolia(242,TopazMarbleBark);SummitWalnut=43575;break;case 57392:
        this.FoxgloveCloverBreeze.Clear();
SummitWalnut=4438;break;case 66047:        for (int TopazLagoonBeech = 0; TopazLagoonBeech < this.FoxgloveCloverBreeze.Count; TopazLagoonBeech++)
            WalnutEmberSavanna(this.FoxgloveCloverBreeze[TopazLagoonBeech]);
SummitWalnut=0;break;case 45042:        this.HemlockEvergreenBlue.Clear();
SummitWalnut=66047;break;case 4438:        this.FoxgloveCloverBreeze.AddRange(this.HemlockEvergreenBlue);
SummitWalnut=45042;break;default:SummitWalnut=0;break;}}    }

    private void OnDisable()
    {
int WillowTopazButter = 80292;while(WillowTopazButter!=0){switch(WillowTopazButter){case 80292:TopazMarbleBark = LilacFlax(126,TopazMarbleBark);WillowTopazButter=65798;break;case 65798:        {TopazMarbleBark = SableThymeMagnolia(19,TopazMarbleBark);TopazMarbleBark = SableThymeMagnolia(166,TopazMarbleBark);        if (this.HemlockShaleRhodium != null)
            TMPro_EventManager.TEXT_CHANGED_EVENT.Remove(this.HemlockShaleRhodium);
}
WillowTopazButter=0;break;default:WillowTopazButter=0;break;}}    }
}
