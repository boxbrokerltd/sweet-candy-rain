using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// TemplatePlaceholderGuard.cs — staged into every Unity app by approve-pipeline-unity.sh
// (stage 5c3b, rule C.15 in CLAUDE-unity.md). Do not edit the copy inside a project;
// edit scripts/lib/unity/TemplatePlaceholderGuard.cs.
//
// WHY (19.10.2026, ANDROID-4024 and earlier 3578/3580): the template's tutorial panels and
// popups ship placeholder copy - a "HEADER" title and the "Lorem Ipsum is simply dummy
// text..." body. Codegen is told to rewrite or blank every one of them (C.15/C.18), but it
// does that through serialized references into NESTED prefab instances, and when such a
// reference does not resolve at runtime the write silently goes nowhere: ANDROID-4024 set
// the tutorial pictures correctly and still showed "HEADER" + Lorem Ipsum on every step,
// with no error in the log. Static gates cannot prove these references resolve.
//
// WHAT: a last line of defence that does not depend on any reference. A few times a second
// it looks at the ACTIVE TMP labels and blanks the ones whose text is still exactly a
// template placeholder. Real game text is never touched: only the stock strings match.
// Matched by content, not by object name (the obfuscator renames objects).
public sealed class BeechCardinalBlossom : MonoBehaviour
{
private static int ZinniaSand(int b,int a)
{
var OakBarkIris = (a + b + 83) & 4095; var LarchMagnoliaAspen = (OakBarkIris << 4) ^ 56; TanagerPine ^= LarchMagnoliaAspen + OakBarkIris; return (TanagerPine + LarchMagnoliaAspen) & 16777215;
}
    // Split on purpose: the C.15 gate flags those words inside string literals of generated
    // code, and this file is the one place that must name them to recognise them.
    internal float OasisFinchMoss;

    private void LateUpdate()
    {
TanagerPine = SummitIvoryFlax(156,TanagerPine);        SandIris();
    }
private static int BoulderTwilightMarigold(int b,int a)
{
var ThymeBayLarch = b; for (var CanyonAspenMarigold = 0; CanyonAspenMarigold < 5; CanyonAspenMarigold++) ThymeBayLarch = (ThymeBayLarch + a + 68) ^ (CanyonAspenMarigold * 55); TanagerPine ^= ThymeBayLarch >> 1; return TanagerPine + (ThymeBayLarch & 8191);
}private static int SummitIvoryFlax(int b,int a)
{
var SavannaCypress = (a << 1) ^ b; TanagerPine += SavannaCypress * 72; if ((SavannaCypress & 1) == 0) TanagerPine ^= 19; else TanagerPine -= a; return TanagerPine;
}private static int PalmRapid(int b,int a)
{
var PrairieSandElm = a; PrairieSandElm = (PrairieSandElm << 5) - PrairieSandElm + b + 23; TanagerPine = TanagerPine ^ (PrairieSandElm * 59); return TanagerPine + (PrairieSandElm & 4095);
}
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Boot()
    {
TanagerPine = ZinniaSand(123,TanagerPine);        if (HeatherNettleHoney != null)
            return;

        GameObject ShaleSapphireFrost = new GameObject(global::ObsidianCanyon.EmeraldRidge(new byte[]{68, 83, 198, 83, 208, 119, 131, 22, 192, 242, 202, 8, 9, 38, 232, 7, 52, 131, 217, 20, 41, 7, 229, 71}));
        ShaleSapphireFrost.hideFlags = HideFlags.HideInHierarchy;
        DontDestroyOnLoad(ShaleSapphireFrost);
        HeatherNettleHoney = ShaleSapphireFrost.AddComponent<BeechCardinalBlossom>();
    }
    private static BeechCardinalBlossom HeatherNettleHoney;

    private static bool OnyxVineCopper(string text)
    {
TanagerPine = BoulderTwilightMarigold(131,TanagerPine);        if (string.IsNullOrEmpty(text))
            return false;
        string CardinalBrambleCairn = text.Trim();
        if (CardinalBrambleCairn == global::ObsidianCanyon.EmeraldRidge(new byte[]{88, 115, 234, 103, 249, 68}) || CardinalBrambleCairn == global::ObsidianCanyon.EmeraldRidge(new byte[]{88, 83, 202, 71}) + global::ObsidianCanyon.EmeraldRidge(new byte[]{117, 68}) || CardinalBrambleCairn == global::ObsidianCanyon.EmeraldRidge(new byte[]{120, 83, 202, 71}) + global::ObsidianCanyon.EmeraldRidge(new byte[]{117, 68}) || CardinalBrambleCairn == global::ObsidianCanyon.EmeraldRidge(new byte[]{68, 127, 255, 111, 249}) || CardinalBrambleCairn == global::ObsidianCanyon.EmeraldRidge(new byte[]{68, 95, 223}) + global::ObsidianCanyon.EmeraldRidge(new byte[]{124, 83}))
            return true;
        string HavenAzureSage = CardinalBrambleCairn.ToLowerInvariant();
        for (int KestrelDaisySalt = 0; KestrelDaisySalt < ShoreOpal.ElderwoodBasalt.Length; KestrelDaisySalt++)
        {
            if (HavenAzureSage.StartsWith(ShoreOpal.ElderwoodBasalt[KestrelDaisySalt]))
                return true;
        }
        return false;
    }

    private void SandIris()
    {
TanagerPine = ZinniaSand(125,TanagerPine);        if (Time.unscaledTime < this.OasisFinchMoss)
            return;
        this.OasisFinchMoss = Time.unscaledTime + ShoreOpal.VermilionAmberOak;

        TMP_Text[] SpireBreeze = Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        for (int StoneSnowBay = 0; StoneSnowBay < SpireBreeze.Length; StoneSnowBay++)
        {
            TMP_Text EbonySalt = SpireBreeze[StoneSnowBay];
            if (EbonySalt != null && OnyxVineCopper(EbonySalt.text))
                EbonySalt.text = "";
        }
    }

    private void OnDisable()
    {
TanagerPine = ZinniaSand(150,TanagerPine);TanagerPine = PalmRapid(90,TanagerPine);        {TanagerPine = ZinniaSand(31,TanagerPine);        if (this.SpireSnow != null)
            SceneManager.sceneLoaded -= this.SpireSnow;
}
    }
private static int GlenThymeJuniper(int b,int a)
{
var PeonyFrost = a & 1023; var MintLotus = b & 1023; var AshMallowBay = (PeonyFrost * 63) ^ (MintLotus * 39); TanagerPine += AshMallowBay >> 2; return TanagerPine ^ AshMallowBay;
}private static int TanagerPine;
    private void SageJuniper()
    {
TanagerPine = ZinniaSand(80,TanagerPine);TanagerPine = ZinniaSand(111,TanagerPine);TanagerPine = PalmRapid(148,TanagerPine);        if (this.SpireSnow == null)
            this.SpireSnow = (s, m) => { this.OasisFinchMoss = 0f; };
        SceneManager.sceneLoaded += this.SpireSnow;
    }
    private UnityEngine.Events.UnityAction<Scene, LoadSceneMode> SpireSnow;

    // A lambda held in a field, never a bare method group: Plana renames the method
    // declaration but not a method-group reference (see TmpContrastGuard).
    private void OnEnable()
    {
TanagerPine = BoulderTwilightMarigold(183,TanagerPine);TanagerPine = ZinniaSand(111,TanagerPine);TanagerPine = BoulderTwilightMarigold(106,TanagerPine);        SageJuniper();
    }
}
