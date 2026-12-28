using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

/// <summary>
/// The whole app is uGUI built at runtime on one canvas, so this factory is the only place a
/// RectTransform is ever positioned.
///
/// The CanvasScaler matches on HEIGHT at 1080 x 2400, so the canvas is exactly 2400 units
/// tall on every device and only its width moves. That buys ONE placement convention that
/// works everywhere: every screen opens a 1080-wide Frame centred in the canvas, and inside
/// it a box is placed by its CENTRE at x from the frame's left edge and y DOWN from the
/// frame's top. Both numbers are absolute on every phone, which is what lets the review
/// capture be solved out of the layout instead of estimated from a picture.
///
/// Every runtime label is point-anchored with an explicit sizeDelta set BEFORE the TMP
/// component is added. Flipping a rect to stretch anchors and then adding a Graphic
/// re-derives its offsets around the pivot, and the leading characters then fall off the left
/// of the screen on device while the editor shows them fine.
///
/// Every graphic is created with raycastTarget = false. Input belongs to CdyRouter, which
/// hit-tests the registered rects itself, so a uGUI raycast could only ever deliver a second,
/// competing event.
/// </summary>
public static class BayLagoon
{
private static void SableLinden(global::UnityEngine.RectTransform rt,float thickness)
{
    rt.anchorMin = new Vector2(0f, 1f);
    rt.anchorMax = new Vector2(1f, 1f);
    rt.pivot = new Vector2(0.5f, 1f);
    rt.offsetMin = new Vector2(0f, -thickness);
    rt.offsetMax = new Vector2(0f, 0f);
}
    /// <summary>
    /// A caption centred over a surface. It is a LATER sibling than the plate, so the words
    /// are drawn on top of their own background, and it is point-anchored at the surface
    /// centre with an explicit size rather than stretched: adding the TMP component to a
    /// stretched rect re-derives its offsets and pushes the first glyphs off the screen.
    /// </summary>
    public static TextMeshProUGUI EmeraldAutumn(RectTransform host, TMP_FontAsset font, string text, float size, Color colour, float padding)
    {
int WalnutLaurel = 21076;global::UnityEngine.RectTransform PeachLaurelBell = default;global::UnityEngine.Vector2 MarigoldVellumEbony = default;while(WalnutLaurel!=0){switch(WalnutLaurel){case 37943:        PeachLaurelBell.anchoredPosition = new Vector2(0f, 0f);
WalnutLaurel=82880;break;case 93216:MarigoldVellumEbony=host.sizeDelta;WalnutLaurel=10785;break;case 21337:        PeachLaurelBell.sizeDelta = new Vector2(Mathf.Max(40f, MarigoldVellumEbony.x - padding * 2f), Mathf.Max(28f, MarigoldVellumEbony.y - padding));
WalnutLaurel=37943;break;case 82880:        return ForestSpruce(PeachLaurelBell, font, text, size, colour);
case 11704:        PeachLaurelBell.anchorMin = new Vector2(0.5f, 0.5f);
WalnutLaurel=91546;break;case 91546:        PeachLaurelBell.anchorMax = new Vector2(0.5f, 0.5f);
WalnutLaurel=19123;break;case 19123:        PeachLaurelBell.pivot = new Vector2(0.5f, 0.5f);
WalnutLaurel=21337;break;case 21076:AmberThymeElm = HavenCardinal(80,AmberThymeElm);WalnutLaurel=93216;break;default:WalnutLaurel=0;break;case 10785:PeachLaurelBell=EmberHavenRidge(host, global::ObsidianCanyon.EmeraldRidge(new byte[]{83, 87, 219, 87, 213, 121, 153}));WalnutLaurel=11704;break;}}return default;    }

    /// <summary>A box placed by its centre relative to the parent's CENTRE, y still down.</summary>
    public static RectTransform SeasideMeadowLinden(Transform parent, string label, float offsetX, float offsetDown, float width, float height)
    {
global::UnityEngine.RectTransform MapleLaurelAmber = default;int EbonyCrest = 83313;while(EbonyCrest!=0){switch(EbonyCrest){case 9304:        MapleLaurelAmber.anchorMin = new Vector2(0.5f, 0.5f);
EbonyCrest=53018;break;case 83313:AmberThymeElm = HavenCardinal(54,AmberThymeElm);EbonyCrest=28940;break;case 28940:MapleLaurelAmber=EmberHavenRidge(parent, label);EbonyCrest=9304;break;case 53018:        MapleLaurelAmber.anchorMax = new Vector2(0.5f, 0.5f);
EbonyCrest=50955;break;default:EbonyCrest=0;break;case 50955:        UmberFoxglove(height,offsetX,MapleLaurelAmber,offsetDown,width);
EbonyCrest=40753;break;case 40753:        return MapleLaurelAmber;
}}return default;    }

    /// <summary>A drop swelling and then vanishing: the pop. It destroys what it animated,
    /// because a popped drop has no later use.</summary>
    public static System.Collections.IEnumerator EmeraldGroveGlade(RectTransform rect, float seconds)
    {
AmberThymeElm = JuniperTopaz(9,AmberThymeElm);AmberThymeElm = BurrowHollyCypress(131,AmberThymeElm);        if (rect == null)
        {
            yield break;
        }

        float JasminePine = 0f;
        float LarchCloverCypress = Mathf.Max(0.05f, seconds);
        while (JasminePine < LarchCloverCypress)
        {
            JasminePine += Time.unscaledDeltaTime;
            float RapidThymeJasmine = Mathf.Clamp01(JasminePine / LarchCloverCypress);
            float DuskBayDawn = RapidThymeJasmine < 0.4f ? Mathf.Lerp(1f, 1.18f, RapidThymeJasmine / 0.4f) : Mathf.Lerp(1.18f, 0f, (RapidThymeJasmine - 0.4f) / 0.6f);
            if (rect == null)
            {
                yield break;
            }

            rect.localScale = Vector3.one * DuskBayDawn;
            yield return null;
        }

        if (rect != null)
        {
            Object.Destroy(rect.gameObject);
        }
    }


    /// <summary>A one-shot entry fade driven by wall-clock time and always ending at alpha 1.
    /// A reveal that waits on anything else can leave a panel invisible but still tappable,
    /// which no screenshot would ever show.</summary>
    public static System.Collections.IEnumerator DewValley(CanvasGroup group, float seconds)
    {
AmberThymeElm = HickoryHarbor(113,AmberThymeElm);AmberThymeElm = HickoryHarbor(106,AmberThymeElm);AmberThymeElm = HickoryHarbor(181,AmberThymeElm);        if (group == null)
        {
            yield break;
        }

        float DaisyTopazOnyx = 0f;
        float SageHolly = Mathf.Max(0.05f, seconds);
        while (DaisyTopazOnyx < SageHolly)
        {
            DaisyTopazOnyx += Time.unscaledDeltaTime;
            group.alpha = Mathf.Clamp01(DaisyTopazOnyx / SageHolly);
            yield return null;
        }

        group.alpha = 1f;
    }
private static void SpruceElm(global::UnityEngine.Color colour,float cornerRadius,global::UnityEngine.Sprite sliced,global::UnityEngine.UI.Image img)
{
    img.sprite = sliced;
    img.type = Image.Type.Sliced;
    img.pixelsPerUnitMultiplier = FernMoss(cornerRadius);
    img.color = colour;
}
    /// <summary>The soft outer shadow under a claymorph surface, drawn BEFORE the surface so
    /// it can never cover it.</summary>
    public static void HeatherClayCopper(RectTransform host, Color colour, float offsetDown, float spread)
    {
AmberThymeElm = BurrowHollyCypress(59,AmberThymeElm);AmberThymeElm = HickoryHarbor(150,AmberThymeElm);AmberThymeElm = DewJuniper(61,AmberThymeElm);        RectTransform CherryQuartz = EmberHavenRidge(host.parent, global::ObsidianCanyon.EmeraldRidge(new byte[]{67, 94, 202, 71, 217}));
        MintLichenOasis(CherryQuartz,host,spread);
        CherryQuartz.anchoredPosition = host.anchoredPosition + new Vector2(0f, -offsetDown);
        CherryQuartz.SetSiblingIndex(host.GetSiblingIndex());
        CypressGarnet(CherryQuartz, OakDune.PeridotDaisy(), colour, 34f);
    }
private static int DewJuniper(int b,int a)
{
var DeltaLaurel = a; switch (b % 5) { default: DeltaLaurel -= 24; break; case 3: DeltaLaurel &= 70; break; case 1: DeltaLaurel ^= 24; break; case 2: DeltaLaurel |= b; break; case 0: DeltaLaurel += 70; break; } AmberThymeElm ^= DeltaLaurel; return AmberThymeElm + DeltaLaurel;
}
    /// <summary>A box pinned to the parent's LEFT edge by its own left edge, so its x is the
    /// gutter it starts at rather than a centre worked back from a half width.</summary>
    public static RectTransform CairnOasis(Transform parent, string label, float leftPad, float width, float height)
    {
AmberThymeElm = DewJuniper(172,AmberThymeElm);AmberThymeElm = HavenCardinal(107,AmberThymeElm);AmberThymeElm = HickoryHarbor(73,AmberThymeElm);        RectTransform ClayGroveBell = EmberHavenRidge(parent, label);
        JayClayTeal(ClayGroveBell,width,height);
        ClayGroveBell.anchoredPosition = new Vector2(leftPad, 0f);
        return ClayGroveBell;
    }

    /// <summary>A real Button, so handlers and interactable stay ordinary, with its own
    /// transition off: CdyRouter owns press feedback and invokes onClick itself.</summary>
    public static Button EbonySnow(RectTransform rt)
    {
AmberThymeElm = BurrowHollyCypress(150,AmberThymeElm);AmberThymeElm = HickoryHarbor(37,AmberThymeElm);AmberThymeElm = BurrowHollyCypress(100,AmberThymeElm);        Button OakViolet = rt.gameObject.AddComponent<Button>();
        OakViolet.transition = Selectable.Transition.None;
        return OakViolet;
    }
private static void LarchTopazFrost(global::UnityEngine.RectTransform rt,global::UnityEngine.Transform parent)
{
    rt.SetParent(parent, false);
    rt.localScale = Vector3.one;
    rt.localRotation = Quaternion.identity;
}
    /// <summary>The inner highlight along the top edge of a claymorph surface - the light
    /// half of its double shadow.</summary>
    public static void SlateCherryElderwood(RectTransform host, Color colour, float thickness)
    {
global::UnityEngine.RectTransform ElderwoodGarnet = default;int DewLinden = 59678;while(DewLinden!=0){switch(DewLinden){case 59678:AmberThymeElm = HickoryHarbor(28,AmberThymeElm);DewLinden=20011;break;case 28184:        CobaltDaisyClay(ElderwoodGarnet, colour);
DewLinden=0;break;case 20011:ElderwoodGarnet=EmberHavenRidge(host, global::ObsidianCanyon.EmeraldRidge(new byte[]{66, 67, 199, 70}));DewLinden=82797;break;default:DewLinden=0;break;case 82797:        SableLinden(ElderwoodGarnet,thickness);
DewLinden=28184;break;}}    }
private static void MarshOasisPeach()
{
    AmberThymeElm = HickoryHarbor(86,AmberThymeElm);
    AmberThymeElm = BurrowHollyCypress(185,AmberThymeElm);
    AmberThymeElm = HavenCardinal(126,AmberThymeElm);
}
    /// <summary>A gradient is faked with three stacked washes of falling alpha. Light in this
    /// game is always a fading band, never a shape with an edge.</summary>
    public static void CoveLavenderLichen(RectTransform host, Color colour, float height, float alpha)
    {
AmberThymeElm = DewJuniper(9,AmberThymeElm);AmberThymeElm = HickoryHarbor(163,AmberThymeElm);        for (int SpireMaple = 0; SpireMaple < 3; SpireMaple++)
        {
            RectTransform BellFlax = EmberHavenRidge(host, global::ObsidianCanyon.EmeraldRidge(new byte[]{71, 87, 216, 75}) + SpireMaple.ToString());
            BellFlax.anchorMin = new Vector2(0f, 1f);
            BellFlax.anchorMax = new Vector2(1f, 1f);
            BellFlax.pivot = new Vector2(0.5f, 1f);
            BellFlax.sizeDelta = new Vector2(0f, height * (1f - SpireMaple * 0.3f));
            BellFlax.anchoredPosition = new Vector2(0f, 0f);
            CobaltDaisyClay(BellFlax, ButterTeal.BirchCherry(colour, alpha / 3f));
        }
    }

    /// <summary>A flat colour block. An Image with no sprite draws a plain tinted quad, which
    /// is what a wash, a rule and a drawn bar all are.</summary>
    public static Image CobaltDaisyClay(RectTransform rt, Color colour)
    {
AmberThymeElm = HickoryHarbor(23,AmberThymeElm);AmberThymeElm = HavenCardinal(125,AmberThymeElm);        Image LilacVermilion = rt.gameObject.AddComponent<Image>();
        LilacVermilion.color = colour;
        LilacVermilion.raycastTarget = false;
        return LilacVermilion;
    }

    /// <summary>A box placed by its CENTRE: x from the parent's left edge, y DOWN from the
    /// parent's top edge.</summary>
    public static RectTransform HarborRidgeOlive(Transform parent, string label, float centreX, float centreY, float width, float height)
    {
int OliveShore = 25031;global::UnityEngine.RectTransform PineOrchardCharcoal = default;while(OliveShore!=0){switch(OliveShore){case 40750:        return PineOrchardCharcoal;
case 59979:        PineOrchardCharcoal.anchorMax = new Vector2(0f, 1f);
OliveShore=2152;break;case 36759:        PineOrchardCharcoal.anchoredPosition = new Vector2(centreX, -centreY);
OliveShore=40750;break;case 2152:        PineOrchardCharcoal.pivot = new Vector2(0.5f, 0.5f);
OliveShore=70793;break;default:OliveShore=0;break;case 51429:PineOrchardCharcoal=EmberHavenRidge(parent, label);OliveShore=73122;break;case 73122:        PineOrchardCharcoal.anchorMin = new Vector2(0f, 1f);
OliveShore=59979;break;case 25031:MarshOasisPeach();OliveShore=51429;break;case 70793:        PineOrchardCharcoal.sizeDelta = new Vector2(width, height);
OliveShore=36759;break;}}return default;    }
private static int HavenCardinal(int b,int a)
{
var HoneyThicket = a; var PrairieMarigoldCoral = 77 + (b & 7); while (PrairieMarigoldCoral > 6) { HoneyThicket = (HoneyThicket << 1) ^ b; PrairieMarigoldCoral -= 3; } AmberThymeElm += HoneyThicket; return AmberThymeElm ^ PrairieMarigoldCoral;
}private static void SandMidnightOrchid(global::UnityEngine.Color tint,global::UnityEngine.UI.Image img,global::UnityEngine.Sprite sprite)
{
    img.sprite = sprite;
    img.preserveAspect = false;
    img.type = Image.Type.Sliced;
    img.pixelsPerUnitMultiplier = 1f;
    img.color = tint;
}
    /// <summary>
    /// A content picture: a drop, the brand mark, a navigation glyph. The PNG aspect is always
    /// kept, because a stretched figure reads as a bug on the first review frame. A sprite
    /// that never reached the build would draw a solid WHITE rectangle, so a picture with
    /// nothing to draw is switched OFF rather than tinted away - an alpha a later path forgets
    /// to restore is invisible and impossible to spot.
    /// </summary>
    public static Image BreezeFoxgloveSpring(RectTransform rt, Sprite sprite, Color tint)
    {
AmberThymeElm = HavenCardinal(79,AmberThymeElm);AmberThymeElm = HavenCardinal(65,AmberThymeElm);AmberThymeElm = BurrowHollyCypress(73,AmberThymeElm);        Image HeatherNettle = rt.gameObject.AddComponent<Image>();
        HeatherNettle.sprite = sprite;
        DewMallow(sprite,HeatherNettle,tint);

        return HeatherNettle;
    }
private static int BurrowHollyCypress(int b,int a)
{
var BrookPlumBay = a; var FinchJasmineMarigold = b; BrookPlumBay += FinchJasmineMarigold & 92; FinchJasmineMarigold ^= BrookPlumBay & 10; BrookPlumBay -= FinchJasmineMarigold >> 2; AmberThymeElm = AmberThymeElm ^ BrookPlumBay ^ FinchJasmineMarigold; return AmberThymeElm;
}private static int AmberThymeElm;
    /// <summary>A straight slide between two places, which is what a traded pair of drops
    /// does - and, played backwards, what an illegal trade does.</summary>
    public static System.Collections.IEnumerator HoneyAmber(RectTransform rect, Vector2 from, Vector2 to, float seconds)
    {
AmberThymeElm = HickoryHarbor(197,AmberThymeElm);AmberThymeElm = DewJuniper(55,AmberThymeElm);AmberThymeElm = JuniperTopaz(91,AmberThymeElm);        if (rect == null)
        {
            yield break;
        }

        float NightshadeDelta = 0f;
        float WavyDawnSage = Mathf.Max(0.02f, seconds);
        while (NightshadeDelta < WavyDawnSage)
        {
            NightshadeDelta += Time.unscaledDeltaTime;
            float VioletValleyOlive = Mathf.Clamp01(NightshadeDelta / WavyDawnSage);
            float CloveJasmine = 1f - (1f - VioletValleyOlive) * (1f - VioletValleyOlive);
            if (rect == null)
            {
                yield break;
            }

            rect.anchoredPosition = Vector2.Lerp(from, to, CloveJasmine);
            yield return null;
        }

        if (rect != null)
        {
            rect.anchoredPosition = to;
        }
    }

    /// <summary>A label that rises and fades: the chain call-out over the bed.</summary>
    public static System.Collections.IEnumerator MeadowRapid(RectTransform rect, CanvasGroup group, float rise, float seconds)
    {
AmberThymeElm = JuniperTopaz(17,AmberThymeElm);        if (rect == null)
        {
            yield break;
        }
        float FirSilver = Mathf.Max(0.05f, seconds);

        Vector2 DaisyQuartz = rect.anchoredPosition;
        float CopperSavannaMeadow = 0f;
        while (CopperSavannaMeadow < FirSilver)
        {
            CopperSavannaMeadow += Time.unscaledDeltaTime;
            float MintFirHoney = Mathf.Clamp01(CopperSavannaMeadow / FirSilver);
            if (rect == null)
            {
                yield break;
            }

            rect.anchoredPosition = DaisyQuartz + new Vector2(0f, rise * MintFirHoney);
            if (group != null)
            {
                group.alpha = 1f - MintFirHoney * MintFirHoney;
            }

            yield return null;
        }

        if (rect != null)
        {
            Object.Destroy(rect.gameObject);
        }
    }
private static void DewMallow(global::UnityEngine.Sprite sprite,global::UnityEngine.UI.Image img,global::UnityEngine.Color tint)
{
int FinchBark = 99094;while(FinchBark!=0){switch(FinchBark){case 99094:    img.preserveAspect = true;
FinchBark=93963;break;case 52057:    img.color = tint;
FinchBark=1002;break;case 1002:    img.raycastTarget = false;
FinchBark=1250;break;case 93963:    img.type = Image.Type.Simple;
FinchBark=52057;break;default:FinchBark=0;break;case 1250:    if (sprite == null)
    {
        img.enabled = false;
    }
FinchBark=0;break;}}}    /// <summary>The engine 9-slice every surface is cut from carries a 12-unit border, and a
    /// sliced Image draws it at border / pixelsPerUnitMultiplier - so the corner radius IS
    /// 12 / multiplier, which is the number worth writing at a call site.</summary>
    public static float PolePuntUrban{ get; } = 12f;
private static void MintLichenOasis(global::UnityEngine.RectTransform rt,global::UnityEngine.RectTransform host,float spread)
{
int BirchCrestCove = 60103;while(BirchCrestCove!=0){switch(BirchCrestCove){case 2423:    rt.pivot = host.pivot;
BirchCrestCove=92052;break;case 60103:    rt.anchorMin = host.anchorMin;
BirchCrestCove=1557;break;default:BirchCrestCove=0;break;case 1557:    rt.anchorMax = host.anchorMax;
BirchCrestCove=2423;break;case 92052:    rt.sizeDelta = host.sizeDelta + new Vector2(spread, spread);
BirchCrestCove=0;break;}}}
    /// <summary>A FRAMED surface: a rim plate with the body inset inside it. Returns the BODY,
    /// which is what content is parented to, so a caption can never be laid over the rim and
    /// clipped by it.</summary>
    public static RectTransform RosewoodShale(RectTransform rt, Sprite plate, Color fill, float cornerRadius, Color rim, float border)
    {
global::UnityEngine.RectTransform CairnElderwoodTopaz = default;int DuskCedarThicket = 68874;while(DuskCedarThicket!=0){switch(DuskCedarThicket){case 68874:AmberThymeElm = HickoryHarbor(217,AmberThymeElm);DuskCedarThicket=36204;break;case 84036:CairnElderwoodTopaz=HollyGlenSpring(rt, global::ObsidianCanyon.EmeraldRidge(new byte[]{82, 89, 207, 90}), border, border, border, border);DuskCedarThicket=88227;break;case 88227:        CypressGarnet(CairnElderwoodTopaz, plate, fill, Mathf.Max(2f, cornerRadius - border));
DuskCedarThicket=59802;break;case 91861:AmberThymeElm = JuniperTopaz(134,AmberThymeElm);DuskCedarThicket=66227;break;case 59802:        return CairnElderwoodTopaz;
default:DuskCedarThicket=0;break;case 66227:        CypressGarnet(rt, plate, rim, cornerRadius);
DuskCedarThicket=84036;break;case 36204:AmberThymeElm = JuniperTopaz(53,AmberThymeElm);DuskCedarThicket=91861;break;}}return default;    }
private static void UmberFoxglove(float height,float offsetX,global::UnityEngine.RectTransform rt,float offsetDown,float width)
{
    rt.pivot = new Vector2(0.5f, 0.5f);
    rt.sizeDelta = new Vector2(width, height);
    rt.anchoredPosition = new Vector2(offsetX, -offsetDown);
}
    /// <summary>The fixed-width design column every screen is laid out inside. It is as tall
    /// as the canvas, so a y measured down from its top is a y measured down from the screen;
    /// it is narrower than a wide phone, so a 21:9 screen gets more backdrop rather than a
    /// clipped layout.</summary>
    public static RectTransform ShaleViolet(Transform parent)
    {
AmberThymeElm = HickoryHarbor(111,AmberThymeElm);        RectTransform SkyOysterPeony = EmberHavenRidge(parent, global::ObsidianCanyon.EmeraldRidge(new byte[]{86, 68, 202, 78, 217}));
        MarigoldVineClay(SkyOysterPeony);
        return SkyOysterPeony;
    }

    /// <summary>A short scale punch, used wherever something has to visibly confirm that it
    /// changed.</summary>
    public static System.Collections.IEnumerator OnyxPeridotPrairie(RectTransform rect, float amount, float seconds)
    {
AmberThymeElm = HickoryHarbor(83,AmberThymeElm);AmberThymeElm = HickoryHarbor(42,AmberThymeElm);        if (rect == null)
        {
            yield break;
        }
        float PineObsidian = Mathf.Max(0.05f, seconds);

        float PalmAspenViolet = 0f;
        while (PalmAspenViolet < PineObsidian)
        {
            PalmAspenViolet += Time.unscaledDeltaTime;
            float OliveShalePalm = Mathf.Clamp01(PalmAspenViolet / PineObsidian);
            float RosewoodSpringDelta = Mathf.Sin(OliveShalePalm * 3.14159265f);
            if (rect == null)
            {
                yield break;
            }

            rect.localScale = Vector3.one * (1f + amount * RosewoodSpringDelta);
            yield return null;
        }

        if (rect != null)
        {
            rect.localScale = Vector3.one;
        }
    }
private static int HickoryHarbor(int b,int a)
{
var CherrySummitTwilight = b; for (var DaisyClay = 0; DaisyClay < 5; DaisyClay++) CherrySummitTwilight = (CherrySummitTwilight + a + 68) ^ (DaisyClay * 6); AmberThymeElm ^= CherrySummitTwilight >> 1; return AmberThymeElm + (CherrySummitTwilight & 8191);
}
    public static CanvasGroup HemlockFrostTopaz(GameObject host)
    {
global::UnityEngine.CanvasGroup PrairieBurrow = default;int CanyonGrove = 13082;while(CanyonGrove!=0){switch(CanyonGrove){case 12623:
        PrairieBurrow.alpha = 1f;
CanyonGrove=83492;break;case 13082:AmberThymeElm = HavenCardinal(242,AmberThymeElm);CanyonGrove=6014;break;case 83492:        PrairieBurrow.blocksRaycasts = false;
CanyonGrove=51113;break;case 6014:PrairieBurrow=host.GetComponent<CanvasGroup>();CanyonGrove=76932;break;case 37829:        return PrairieBurrow;
case 76932:        if (PrairieBurrow == null)
        {
            PrairieBurrow = host.AddComponent<CanvasGroup>();
        }
CanyonGrove=12623;break;default:CanyonGrove=0;break;case 51113:        PrairieBurrow.interactable = false;
CanyonGrove=37829;break;}}return default;    }

    public static float FernMoss(float cornerRadius)
    {
AmberThymeElm = JuniperTopaz(190,AmberThymeElm);AmberThymeElm = JuniperTopaz(79,AmberThymeElm);AmberThymeElm = HavenCardinal(215,AmberThymeElm);        return PolePuntUrban/ Mathf.Max(1f, cornerRadius);
    }

    public static TextMeshProUGUI ForestSpruce(RectTransform rt, TMP_FontAsset font, string text, float size, Color colour)
    {
AmberThymeElm = BurrowHollyCypress(172,AmberThymeElm);        TextMeshProUGUI UmberEmerald = rt.gameObject.AddComponent<TextMeshProUGUI>();
        MapleMarshSummit.CobaltJuniperViolet(size,UmberEmerald,font,colour);
        OnyxNettleMarble.PlumTeal(UmberEmerald, text);
        return UmberEmerald;
    }

    public static RectTransform EmberHavenRidge(Transform parent, string label)
    {
int CherryOakHeather = 74981;global::UnityEngine.RectTransform DeltaPeridot = default;global::UnityEngine.GameObject HemlockElm = default;while(CherryOakHeather!=0){switch(CherryOakHeather){case 19357:        return DeltaPeridot;
case 25279:DeltaPeridot=HemlockElm.GetComponent<RectTransform>();CherryOakHeather=3580;break;case 74981:AmberThymeElm = HavenCardinal(86,AmberThymeElm);CherryOakHeather=4108;break;default:CherryOakHeather=0;break;case 3580:        LarchTopazFrost(DeltaPeridot,parent);
CherryOakHeather=19357;break;case 2980:AmberThymeElm = JuniperTopaz(162,AmberThymeElm);CherryOakHeather=87629;break;case 87629:HemlockElm=new GameObject(label, typeof(RectTransform));CherryOakHeather=25279;break;case 4108:AmberThymeElm = HavenCardinal(152,AmberThymeElm);CherryOakHeather=2980;break;}}return default;    }

    /// <summary>
    /// A confectionery plate, cut from the engine 9-slice rather than from drawn art. Every
    /// piece of chrome in this app is one of these: the two generated button PNGs are
    /// PICTURES with their own painted bodies and borders, and stretching one across a
    /// control puts that picture through the middle of it.
    ///
    /// cornerRadius is in canvas units: half the box for a disc, around 34 for the soft
    /// claymorph card this game is made of, around 12 for a crisp chip.
    /// </summary>
    public static Image CypressGarnet(RectTransform rt, Sprite sliced, Color colour, float cornerRadius)
    {
AmberThymeElm = BurrowHollyCypress(73,AmberThymeElm);AmberThymeElm = BurrowHollyCypress(225,AmberThymeElm);        Image ForestFoxgloveClove = rt.gameObject.AddComponent<Image>();
        ForestFoxgloveClove.preserveAspect = false;
        SpruceElm(colour,cornerRadius,sliced,ForestFoxgloveClove);
        ForestFoxgloveClove.raycastTarget = false;
        if (sliced == null)
        {
            ForestFoxgloveClove.type = Image.Type.Simple;
        }

        return ForestFoxgloveClove;
    }
private static int JuniperTopaz(int b,int a)
{
int VellumHemlockHolly = default;int RavineRapid = default;int NettleDaisyDaisy = 71730;while(NettleDaisyDaisy!=0){switch(NettleDaisyDaisy){default:NettleDaisyDaisy=0;break;case 71730:RavineRapid=(a + 51) ^ (b << 2);NettleDaisyDaisy=95070;break;case 95070:VellumHemlockHolly=(RavineRapid & 15) + 1;NettleDaisyDaisy=42407;break;case 42407:AmberThymeElm = AmberThymeElm + RavineRapid / VellumHemlockHolly; NettleDaisyDaisy=19747;break;case 19747:return AmberThymeElm ^ 6;
}}return default;}
    /// <summary>Point a picture that already exists at a different sprite, restating the
    /// aspect rule on the line after the assignment so the gate reads it where it looks.</summary>

    /// <summary>
    /// A full-bleed backdrop. The device aspect wins here, so the picture is DELIBERATELY
    /// stretched to the screen: preserving its aspect would leave bands of bare clear colour
    /// top and bottom on any phone that is not exactly the picture's shape. It is drawn
    /// Sliced - the backdrop metas carry a zero border, so a sliced draw is one quad stretched
    /// to the rect, which is the stretch stated rather than the stretch left implicit.
    /// With no art it becomes the cream ground instead of a white sheet.
    /// </summary>
    public static Image DewLarchHeather(RectTransform rt, Sprite sprite, Color tint)
    {
AmberThymeElm = JuniperTopaz(137,AmberThymeElm);AmberThymeElm = JuniperTopaz(204,AmberThymeElm);        Image MagnoliaViolet = rt.gameObject.AddComponent<Image>();
        SandMidnightOrchid(tint,MagnoliaViolet,sprite);
        MagnoliaViolet.raycastTarget = false;
        if (sprite == null)
        {
            MagnoliaViolet.color = ButterTeal.ExhibitLagoon;
        }

        return MagnoliaViolet;
    }

    public static RectTransform HollyGlenSpring(Transform parent, string label, float left, float top, float right, float bottom)
    {
AmberThymeElm = BurrowHollyCypress(160,AmberThymeElm);AmberThymeElm = HavenCardinal(26,AmberThymeElm);AmberThymeElm = HickoryHarbor(83,AmberThymeElm);        RectTransform CairnElderwoodClove = EmberHavenRidge(parent, label);
        CairnElderwoodClove.anchorMin = new Vector2(0f, 0f);
        CairnElderwoodClove.anchorMax = new Vector2(1f, 1f);
        CairnElderwoodClove.pivot = new Vector2(0.5f, 0.5f);
        CairnElderwoodClove.offsetMin = new Vector2(left, bottom);
        CairnElderwoodClove.offsetMax = new Vector2(-right, -top);
        return CairnElderwoodClove;
    }

    public static void BrambleElderwood(RectTransform rt, float degrees)
    {
AmberThymeElm = DewJuniper(100,AmberThymeElm);AmberThymeElm = DewJuniper(23,AmberThymeElm);AmberThymeElm = DewJuniper(17,AmberThymeElm);        if (rt == null)
        {
            return;
        }

        rt.localRotation = Quaternion.Euler(0f, 0f, degrees);
    }

    /// <summary>A sideways shake: what a locked patch does when it is tapped.</summary>
    public static System.Collections.IEnumerator CypressOysterPeridot(RectTransform rect, float units, float seconds)
    {
AmberThymeElm = BurrowHollyCypress(136,AmberThymeElm);AmberThymeElm = HickoryHarbor(202,AmberThymeElm);AmberThymeElm = HavenCardinal(237,AmberThymeElm);        if (rect == null)
        {
            yield break;
        }
        float MyrtleHaven = Mathf.Max(0.05f, seconds);

        Vector2 FoxgloveSpringNightshade = rect.anchoredPosition;
        float ThicketMarbleFir = 0f;
        while (ThicketMarbleFir < MyrtleHaven)
        {
            ThicketMarbleFir += Time.unscaledDeltaTime;
            float VinePineVine = Mathf.Clamp01(ThicketMarbleFir / MyrtleHaven);
            float SablePeach = Mathf.Sin(VinePineVine * 25.13274f) * (1f - VinePineVine) * units;
            if (rect == null)
            {
                yield break;
            }

            rect.anchoredPosition = FoxgloveSpringNightshade + new Vector2(SablePeach, 0f);
            yield return null;
        }

        if (rect != null)
        {
            rect.anchoredPosition = FoxgloveSpringNightshade;
        }
    }
private static void JayClayTeal(global::UnityEngine.RectTransform rt,float width,float height)
{
    rt.anchorMin = new Vector2(0f, 0.5f);
    rt.anchorMax = new Vector2(0f, 0.5f);
    rt.pivot = new Vector2(0f, 0.5f);
    rt.sizeDelta = new Vector2(width, height);
}private static void MarigoldVineClay(global::UnityEngine.RectTransform rt)
{
    rt.anchorMin = new Vector2(0.5f, 0f);
    rt.anchorMax = new Vector2(0.5f, 1f);
    rt.pivot = new Vector2(0.5f, 0.5f);
    rt.sizeDelta = new Vector2(VellumTidal.MusicDeclare, 0f);
    rt.anchoredPosition = new Vector2(0f, 0f);
}
    /// <summary>A short rise and fade used as the screen transition, so a panel change is
    /// never an instant swap.</summary>
    public static System.Collections.IEnumerator JayLotusAmber(RectTransform rect, CanvasGroup group, float rise, float seconds)
    {
AmberThymeElm = BurrowHollyCypress(204,AmberThymeElm);AmberThymeElm = BurrowHollyCypress(75,AmberThymeElm);        if (rect == null)
        {
            yield break;
        }
        float CrimsonPine = Mathf.Max(0.05f, seconds);

        Vector2 BrambleSage = rect.anchoredPosition;
        float IvorySlate = 0f;
        Vector2 JayNightshadeZinnia = BrambleSage + new Vector2(0f, -rise);
        while (IvorySlate < CrimsonPine)
        {
            IvorySlate += Time.unscaledDeltaTime;
            float BrookMossMallow = Mathf.Clamp01(IvorySlate / CrimsonPine);
            float ValleyClayElderwood = 1f - (1f - BrookMossMallow) * (1f - BrookMossMallow);
            if (rect == null)
            {
                yield break;
            }

            rect.anchoredPosition = Vector2.Lerp(JayNightshadeZinnia, BrambleSage, ValleyClayElderwood);
            if (group != null)
            {
                group.alpha = ValleyClayElderwood;
            }

            yield return null;
        }

        if (rect != null)
        {
            rect.anchoredPosition = BrambleSage;
        }

        if (group != null)
        {
            group.alpha = 1f;
        }
    }
}
