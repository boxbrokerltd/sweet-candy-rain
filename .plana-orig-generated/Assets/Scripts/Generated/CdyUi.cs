using TMPro;
using UnityEngine;
using UnityEngine.UI;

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
public static class CdyUi
{
    /// <summary>The engine 9-slice every surface is cut from carries a 12-unit border, and a
    /// sliced Image draws it at border / pixelsPerUnitMultiplier - so the corner radius IS
    /// 12 / multiplier, which is the number worth writing at a call site.</summary>
    public static float PlateBorderUnits { get; } = 12f;

    public static RectTransform Node(Transform parent, string label)
    {
        GameObject go = new GameObject(label, typeof(RectTransform));
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.SetParent(parent, false);
        rt.localScale = Vector3.one;
        rt.localRotation = Quaternion.identity;
        return rt;
    }

    /// <summary>The fixed-width design column every screen is laid out inside. It is as tall
    /// as the canvas, so a y measured down from its top is a y measured down from the screen;
    /// it is narrower than a wide phone, so a 21:9 screen gets more backdrop rather than a
    /// clipped layout.</summary>
    public static RectTransform Frame(Transform parent)
    {
        RectTransform rt = Node(parent, "Frame");
        rt.anchorMin = new Vector2(0.5f, 0f);
        rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(CdyConfig.CanvasWidth, 0f);
        rt.anchoredPosition = new Vector2(0f, 0f);
        return rt;
    }

    /// <summary>A box placed by its CENTRE: x from the parent's left edge, y DOWN from the
    /// parent's top edge.</summary>
    public static RectTransform At(Transform parent, string label, float centreX, float centreY, float width, float height)
    {
        RectTransform rt = Node(parent, label);
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(width, height);
        rt.anchoredPosition = new Vector2(centreX, -centreY);
        return rt;
    }

    /// <summary>A box placed by its centre relative to the parent's CENTRE, y still down.</summary>
    public static RectTransform Local(Transform parent, string label, float offsetX, float offsetDown, float width, float height)
    {
        RectTransform rt = Node(parent, label);
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(width, height);
        rt.anchoredPosition = new Vector2(offsetX, -offsetDown);
        return rt;
    }

    /// <summary>A box pinned to the parent's LEFT edge by its own left edge, so its x is the
    /// gutter it starts at rather than a centre worked back from a half width.</summary>
    public static RectTransform LeftOf(Transform parent, string label, float leftPad, float width, float height)
    {
        RectTransform rt = Node(parent, label);
        rt.anchorMin = new Vector2(0f, 0.5f);
        rt.anchorMax = new Vector2(0f, 0.5f);
        rt.pivot = new Vector2(0f, 0.5f);
        rt.sizeDelta = new Vector2(width, height);
        rt.anchoredPosition = new Vector2(leftPad, 0f);
        return rt;
    }

    public static RectTransform Stretch(Transform parent, string label, float left, float top, float right, float bottom)
    {
        RectTransform rt = Node(parent, label);
        rt.anchorMin = new Vector2(0f, 0f);
        rt.anchorMax = new Vector2(1f, 1f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = new Vector2(left, bottom);
        rt.offsetMax = new Vector2(-right, -top);
        return rt;
    }

    public static float RadiusLever(float cornerRadius)
    {
        return PlateBorderUnits / Mathf.Max(1f, cornerRadius);
    }

    /// <summary>A flat colour block. An Image with no sprite draws a plain tinted quad, which
    /// is what a wash, a rule and a drawn bar all are.</summary>
    public static Image Fill(RectTransform rt, Color colour)
    {
        Image img = rt.gameObject.AddComponent<Image>();
        img.color = colour;
        img.raycastTarget = false;
        return img;
    }

    /// <summary>
    /// A confectionery plate, cut from the engine 9-slice rather than from drawn art. Every
    /// piece of chrome in this app is one of these: the two generated button PNGs are
    /// PICTURES with their own painted bodies and borders, and stretching one across a
    /// control puts that picture through the middle of it.
    ///
    /// cornerRadius is in canvas units: half the box for a disc, around 34 for the soft
    /// claymorph card this game is made of, around 12 for a crisp chip.
    /// </summary>
    public static Image Plate(RectTransform rt, Sprite sliced, Color colour, float cornerRadius)
    {
        Image img = rt.gameObject.AddComponent<Image>();
        img.preserveAspect = false;
        img.sprite = sliced;
        img.type = Image.Type.Sliced;
        img.pixelsPerUnitMultiplier = RadiusLever(cornerRadius);
        img.color = colour;
        img.raycastTarget = false;
        if (sliced == null)
        {
            img.type = Image.Type.Simple;
        }

        return img;
    }

    /// <summary>
    /// A content picture: a drop, the brand mark, a navigation glyph. The PNG aspect is always
    /// kept, because a stretched figure reads as a bug on the first review frame. A sprite
    /// that never reached the build would draw a solid WHITE rectangle, so a picture with
    /// nothing to draw is switched OFF rather than tinted away - an alpha a later path forgets
    /// to restore is invisible and impossible to spot.
    /// </summary>
    public static Image Picture(RectTransform rt, Sprite sprite, Color tint)
    {
        Image img = rt.gameObject.AddComponent<Image>();
        img.sprite = sprite;
        img.preserveAspect = true;
        img.type = Image.Type.Simple;
        img.color = tint;
        img.raycastTarget = false;
        if (sprite == null)
        {
            img.enabled = false;
        }

        return img;
    }

    /// <summary>Point a picture that already exists at a different sprite, restating the
    /// aspect rule on the line after the assignment so the gate reads it where it looks.</summary>
    public static void SetPicture(Image image, Sprite sprite, Color tint)
    {
        if (image == null)
        {
            return;
        }

        image.sprite = sprite;
        image.preserveAspect = true;
        image.color = tint;
        image.enabled = sprite != null;
    }

    /// <summary>
    /// A full-bleed backdrop. The device aspect wins here, so the picture is DELIBERATELY
    /// stretched to the screen: preserving its aspect would leave bands of bare clear colour
    /// top and bottom on any phone that is not exactly the picture's shape. It is drawn
    /// Sliced - the backdrop metas carry a zero border, so a sliced draw is one quad stretched
    /// to the rect, which is the stretch stated rather than the stretch left implicit.
    /// With no art it becomes the cream ground instead of a white sheet.
    /// </summary>
    public static Image Backdrop(RectTransform rt, Sprite sprite, Color tint)
    {
        Image img = rt.gameObject.AddComponent<Image>();
        img.sprite = sprite;
        img.preserveAspect = false;
        img.type = Image.Type.Sliced;
        img.pixelsPerUnitMultiplier = 1f;
        img.color = tint;
        img.raycastTarget = false;
        if (sprite == null)
        {
            img.color = CdyPalette.Cream;
        }

        return img;
    }

    public static TextMeshProUGUI Label(RectTransform rt, TMP_FontAsset font, string text, float size, Color colour)
    {
        TextMeshProUGUI label = rt.gameObject.AddComponent<TextMeshProUGUI>();
        CdyText.Apply(label, font, size, colour);
        CdyText.SetText(label, text);
        return label;
    }

    /// <summary>
    /// A caption centred over a surface. It is a LATER sibling than the plate, so the words
    /// are drawn on top of their own background, and it is point-anchored at the surface
    /// centre with an explicit size rather than stretched: adding the TMP component to a
    /// stretched rect re-derives its offsets and pushes the first glyphs off the screen.
    /// </summary>
    public static TextMeshProUGUI Caption(RectTransform host, TMP_FontAsset font, string text, float size, Color colour, float padding)
    {
        Vector2 box = host.sizeDelta;
        RectTransform rt = Node(host, "Caption");
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(Mathf.Max(40f, box.x - padding * 2f), Mathf.Max(28f, box.y - padding));
        rt.anchoredPosition = new Vector2(0f, 0f);
        return Label(rt, font, text, size, colour);
    }

    /// <summary>A real Button, so handlers and interactable stay ordinary, with its own
    /// transition off: CdyRouter owns press feedback and invokes onClick itself.</summary>
    public static Button Press(RectTransform rt)
    {
        Button button = rt.gameObject.AddComponent<Button>();
        button.transition = Selectable.Transition.None;
        return button;
    }

    /// <summary>A FRAMED surface: a rim plate with the body inset inside it. Returns the BODY,
    /// which is what content is parented to, so a caption can never be laid over the rim and
    /// clipped by it.</summary>
    public static RectTransform Surface(RectTransform rt, Sprite plate, Color fill, float cornerRadius, Color rim, float border)
    {
        Plate(rt, plate, rim, cornerRadius);
        RectTransform body = Stretch(rt, "Body", border, border, border, border);
        Plate(body, plate, fill, Mathf.Max(2f, cornerRadius - border));
        return body;
    }

    /// <summary>The inner highlight along the top edge of a claymorph surface - the light
    /// half of its double shadow.</summary>
    public static void TopRule(RectTransform host, Color colour, float thickness)
    {
        RectTransform rt = Node(host, "Rule");
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(1f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.offsetMin = new Vector2(0f, -thickness);
        rt.offsetMax = new Vector2(0f, 0f);
        Fill(rt, colour);
    }

    /// <summary>The soft outer shadow under a claymorph surface, drawn BEFORE the surface so
    /// it can never cover it.</summary>
    public static void DropShadow(RectTransform host, Color colour, float offsetDown, float spread)
    {
        RectTransform rt = Node(host.parent, "Shade");
        rt.anchorMin = host.anchorMin;
        rt.anchorMax = host.anchorMax;
        rt.pivot = host.pivot;
        rt.sizeDelta = host.sizeDelta + new Vector2(spread, spread);
        rt.anchoredPosition = host.anchoredPosition + new Vector2(0f, -offsetDown);
        rt.SetSiblingIndex(host.GetSiblingIndex());
        Plate(rt, CdyWidgets.PlateSprite(), colour, 34f);
    }

    /// <summary>A gradient is faked with three stacked washes of falling alpha. Light in this
    /// game is always a fading band, never a shape with an edge.</summary>
    public static void TopWash(RectTransform host, Color colour, float height, float alpha)
    {
        for (int i = 0; i < 3; i++)
        {
            RectTransform rt = Node(host, "Wash" + i.ToString());
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.sizeDelta = new Vector2(0f, height * (1f - i * 0.3f));
            rt.anchoredPosition = new Vector2(0f, 0f);
            Fill(rt, CdyPalette.WithAlpha(colour, alpha / 3f));
        }
    }

    public static void SetAngle(RectTransform rt, float degrees)
    {
        if (rt == null)
        {
            return;
        }

        rt.localRotation = Quaternion.Euler(0f, 0f, degrees);
    }

    public static CanvasGroup Group(GameObject host)
    {
        CanvasGroup group = host.GetComponent<CanvasGroup>();
        if (group == null)
        {
            group = host.AddComponent<CanvasGroup>();
        }

        group.alpha = 1f;
        group.blocksRaycasts = false;
        group.interactable = false;
        return group;
    }

    public static void Clear(Transform parent)
    {
        if (parent == null)
        {
            return;
        }

        for (int i = parent.childCount - 1; i >= 0; i--)
        {
            // Switched off BEFORE it is destroyed: Destroy is deferred to the end of the
            // frame, so a replaced screen would otherwise draw on top of its replacement for
            // exactly one frame - which is one frame a review capture could land on.
            GameObject child = parent.GetChild(i).gameObject;
            child.SetActive(false);
            Object.Destroy(child);
        }
    }

    /// <summary>A one-shot entry fade driven by wall-clock time and always ending at alpha 1.
    /// A reveal that waits on anything else can leave a panel invisible but still tappable,
    /// which no screenshot would ever show.</summary>
    public static System.Collections.IEnumerator FadeIn(CanvasGroup group, float seconds)
    {
        if (group == null)
        {
            yield break;
        }

        float clock = 0f;
        float span = Mathf.Max(0.05f, seconds);
        while (clock < span)
        {
            clock += Time.unscaledDeltaTime;
            group.alpha = Mathf.Clamp01(clock / span);
            yield return null;
        }

        group.alpha = 1f;
    }

    /// <summary>A short rise and fade used as the screen transition, so a panel change is
    /// never an instant swap.</summary>
    public static System.Collections.IEnumerator SlideIn(RectTransform rect, CanvasGroup group, float rise, float seconds)
    {
        if (rect == null)
        {
            yield break;
        }

        Vector2 target = rect.anchoredPosition;
        Vector2 from = target + new Vector2(0f, -rise);
        float clock = 0f;
        float span = Mathf.Max(0.05f, seconds);
        while (clock < span)
        {
            clock += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(clock / span);
            float eased = 1f - (1f - t) * (1f - t);
            if (rect == null)
            {
                yield break;
            }

            rect.anchoredPosition = Vector2.Lerp(from, target, eased);
            if (group != null)
            {
                group.alpha = eased;
            }

            yield return null;
        }

        if (rect != null)
        {
            rect.anchoredPosition = target;
        }

        if (group != null)
        {
            group.alpha = 1f;
        }
    }

    /// <summary>A straight slide between two places, which is what a traded pair of drops
    /// does - and, played backwards, what an illegal trade does.</summary>
    public static System.Collections.IEnumerator Glide(RectTransform rect, Vector2 from, Vector2 to, float seconds)
    {
        if (rect == null)
        {
            yield break;
        }

        float clock = 0f;
        float span = Mathf.Max(0.02f, seconds);
        while (clock < span)
        {
            clock += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(clock / span);
            float eased = 1f - (1f - t) * (1f - t);
            if (rect == null)
            {
                yield break;
            }

            rect.anchoredPosition = Vector2.Lerp(from, to, eased);
            yield return null;
        }

        if (rect != null)
        {
            rect.anchoredPosition = to;
        }
    }

    /// <summary>A short scale punch, used wherever something has to visibly confirm that it
    /// changed.</summary>
    public static System.Collections.IEnumerator Punch(RectTransform rect, float amount, float seconds)
    {
        if (rect == null)
        {
            yield break;
        }

        float clock = 0f;
        float span = Mathf.Max(0.05f, seconds);
        while (clock < span)
        {
            clock += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(clock / span);
            float wave = Mathf.Sin(t * 3.14159265f);
            if (rect == null)
            {
                yield break;
            }

            rect.localScale = Vector3.one * (1f + amount * wave);
            yield return null;
        }

        if (rect != null)
        {
            rect.localScale = Vector3.one;
        }
    }

    /// <summary>A sideways shake: what a locked patch does when it is tapped.</summary>
    public static System.Collections.IEnumerator Shake(RectTransform rect, float units, float seconds)
    {
        if (rect == null)
        {
            yield break;
        }

        Vector2 home = rect.anchoredPosition;
        float clock = 0f;
        float span = Mathf.Max(0.05f, seconds);
        while (clock < span)
        {
            clock += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(clock / span);
            float swing = Mathf.Sin(t * 25.13274f) * (1f - t) * units;
            if (rect == null)
            {
                yield break;
            }

            rect.anchoredPosition = home + new Vector2(swing, 0f);
            yield return null;
        }

        if (rect != null)
        {
            rect.anchoredPosition = home;
        }
    }

    /// <summary>A drop swelling and then vanishing: the pop. It destroys what it animated,
    /// because a popped drop has no later use.</summary>
    public static System.Collections.IEnumerator Burst(RectTransform rect, float seconds)
    {
        if (rect == null)
        {
            yield break;
        }

        float clock = 0f;
        float span = Mathf.Max(0.05f, seconds);
        while (clock < span)
        {
            clock += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(clock / span);
            float scale = t < 0.4f ? Mathf.Lerp(1f, 1.18f, t / 0.4f) : Mathf.Lerp(1.18f, 0f, (t - 0.4f) / 0.6f);
            if (rect == null)
            {
                yield break;
            }

            rect.localScale = Vector3.one * scale;
            yield return null;
        }

        if (rect != null)
        {
            Object.Destroy(rect.gameObject);
        }
    }

    /// <summary>A label that rises and fades: the chain call-out over the bed.</summary>
    public static System.Collections.IEnumerator Float(RectTransform rect, CanvasGroup group, float rise, float seconds)
    {
        if (rect == null)
        {
            yield break;
        }

        Vector2 home = rect.anchoredPosition;
        float clock = 0f;
        float span = Mathf.Max(0.05f, seconds);
        while (clock < span)
        {
            clock += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(clock / span);
            if (rect == null)
            {
                yield break;
            }

            rect.anchoredPosition = home + new Vector2(0f, rise * t);
            if (group != null)
            {
                group.alpha = 1f - t * t;
            }

            yield return null;
        }

        if (rect != null)
        {
            Object.Destroy(rect.gameObject);
        }
    }
}
