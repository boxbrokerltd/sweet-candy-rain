using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The controls and read-outs every screen is assembled from, so a key on the hub and a key
/// in the recipe book are the same object with the same height, the same inner highlight and
/// the same press feedback.
///
/// The grammar is claymorphic: a pale body inside a slightly deeper rim, generously rounded,
/// with a light inner edge along the top and a soft shade laid under it BEFORE it is drawn.
/// The corner radius is the one lever the engine 9-slice gives, and the four values below are
/// the whole vocabulary - card 34, key 30, chip 22, track 28.
///
/// Every key registers itself with CdyRouter as it is built. Registration is not something a
/// view can forget: a key that was never registered would look perfect in a screenshot and do
/// nothing at all.
///
/// Captions are DARK everywhere. One font material means one shared outline, and this
/// project's outline is cream, so a pale caption would merge into it. Bright blossom and the
/// five drop hues are spent on plates, rims, pips and bars; the words on them are plum.
/// </summary>
public static class CdyWidgets
{
    /// <summary>The smallest any control is allowed to be: a fingertip is about this wide on
    /// a 1080 unit presentation.</summary>
    public static float KeyFloor { get; } = 132f;

    public static float CardRadius { get; } = 34f;

    public static float KeyRadius { get; } = 30f;

    public static float ChipRadius { get; } = 22f;

    public static float TrackRadius { get; } = 28f;

    public static Sprite PlateSprite()
    {
        CdyArt art = CdyArt.Instance;
        return art == null ? null : art.Plate;
    }

    private static TMP_FontAsset Font()
    {
        CdyArt art = CdyArt.Instance;
        return art == null ? null : art.Font;
    }

    // -- surfaces -----------------------------------------------------------

    /// <summary>
    /// A claymorph card: a pale body inside a deeper rim, a light inner edge along the top
    /// and a soft shade underneath. Returns the BODY, so nothing a caller adds can be laid
    /// over the rim and clipped by it.
    /// </summary>
    public static RectTransform Card(RectTransform rect, Color fill)
    {
        CdyUi.DropShadow(rect, CdyPalette.WithAlpha(CdyPalette.Orchid, 0.16f), 10f, 8f);
        RectTransform body = CdyUi.Surface(rect, PlateSprite(), fill, CardRadius,
            CdyPalette.Deepened(fill, 0.1f), 4f);
        CdyUi.TopRule(body, CdyPalette.WithAlpha(Color.white, 0.6f), 5f);
        return body;
    }

    public static RectTransform Card(RectTransform rect)
    {
        return Card(rect, CdyPalette.Surface);
    }

    /// <summary>A recessed well: a bar track, a strip bed, the inside of a chip.</summary>
    public static RectTransform Well(RectTransform rect, float radius)
    {
        return CdyUi.Surface(rect, PlateSprite(), CdyPalette.SurfaceDeep, radius,
            CdyPalette.WithAlpha(CdyPalette.Orchid, 0.22f), 3f);
    }

    // -- keys ---------------------------------------------------------------

    /// <summary>
    /// The primary call to action: a blossom body inside a deeper blossom rim, with the drawn
    /// rectangular plate laid over it at a low alpha so the surface has a sugar texture rather
    /// than a flat fill. That art is a PICTURE, not a 9-slice, so it only ever tints a
    /// control - it is never stretched across one as a border.
    /// </summary>
    public static CdyKey Blossom(RectTransform rect, string text, float textSize, int layer, System.Action handler)
    {
        CdyArt art = CdyArt.Instance;
        CdyUi.DropShadow(rect, CdyPalette.WithAlpha(CdyPalette.BlossomDeep, 0.3f), 12f, 10f);
        CdyUi.Plate(rect, PlateSprite(), CdyPalette.BlossomDeep, KeyRadius);
        RectTransform body = CdyUi.Stretch(rect, "Body", 5f, 5f, 5f, 7f);
        Image fill = CdyUi.Plate(body, PlateSprite(), CdyPalette.BlossomLight, KeyRadius - 3f);
        RectTransform texture = CdyUi.Stretch(body, "Sugar", 0f, 0f, 0f, 0f);
        Image grain = CdyUi.Backdrop(texture, art == null ? null : art.ButtonRect,
            CdyPalette.WithAlpha(Color.white, 0.18f));
        grain.enabled = art != null && art.ButtonRect != null;
        CdyUi.TopRule(body, CdyPalette.WithAlpha(Color.white, 0.75f), 6f);
        TextMeshProUGUI caption = CdyUi.Caption(rect, Font(), text, textSize, CdyPalette.Ink, 36f);
        Button button = CdyUi.Press(rect);
        Bind(button, handler);
        Listen(rect, button, layer);
        return new CdyKey().Init(rect, button, fill, caption,
            CdyPalette.BlossomLight, CdyPalette.Ink, CdyPalette.SpentFill, CdyPalette.Spent);
    }

    /// <summary>A secondary key: a cream body inside a blossom hairline, with a plum caption.</summary>
    public static CdyKey Sugar(RectTransform rect, string text, float textSize, int layer, System.Action handler)
    {
        CdyUi.DropShadow(rect, CdyPalette.WithAlpha(CdyPalette.Orchid, 0.16f), 9f, 8f);
        CdyUi.Plate(rect, PlateSprite(), CdyPalette.WithAlpha(CdyPalette.Blossom, 0.55f), KeyRadius);
        RectTransform body = CdyUi.Stretch(rect, "Body", 4f, 4f, 4f, 6f);
        Image fill = CdyUi.Plate(body, PlateSprite(), CdyPalette.Surface, KeyRadius - 2f);
        CdyUi.TopRule(body, CdyPalette.WithAlpha(Color.white, 0.6f), 4f);
        TextMeshProUGUI caption = CdyUi.Caption(rect, Font(), text, textSize, CdyPalette.Ink, 26f);
        Button button = CdyUi.Press(rect);
        Bind(button, handler);
        Listen(rect, button, layer);
        return new CdyKey().Init(rect, button, fill, caption,
            CdyPalette.Surface, CdyPalette.Ink, CdyPalette.SpentFill, CdyPalette.Spent);
    }

    /// <summary>
    /// A hub tile: a secondary key with a coloured pip in its own gutter on the left and the
    /// caption in a column that never shares x-space with that gutter.
    /// </summary>
    public static CdyKey Tile(RectTransform rect, string text, Color pip, int layer, System.Action handler)
    {
        CdyUi.DropShadow(rect, CdyPalette.WithAlpha(CdyPalette.Orchid, 0.16f), 9f, 8f);
        CdyUi.Plate(rect, PlateSprite(), CdyPalette.WithAlpha(pip, 0.5f), KeyRadius);
        RectTransform body = CdyUi.Stretch(rect, "Body", 4f, 4f, 4f, 6f);
        Image fill = CdyUi.Plate(body, PlateSprite(), CdyPalette.Surface, KeyRadius - 2f);
        CdyUi.TopRule(body, CdyPalette.WithAlpha(Color.white, 0.6f), 4f);

        float gutterLeft = 26f;
        float gutterWidth = 56f;
        RectTransform dot = CdyUi.Node(body, "Pip");
        dot.anchorMin = new Vector2(0f, 0.5f);
        dot.anchorMax = new Vector2(0f, 0.5f);
        dot.pivot = new Vector2(0f, 0.5f);
        dot.sizeDelta = new Vector2(gutterWidth, gutterWidth);
        dot.anchoredPosition = new Vector2(gutterLeft, 0f);
        CdyUi.Plate(dot, PlateSprite(), pip, gutterWidth * 0.5f);

        float textLeft = gutterLeft + gutterWidth + 24f;
        float textWidth = Mathf.Max(80f, rect.sizeDelta.x - textLeft - 30f);
        RectTransform caption = CdyUi.Node(body, "Caption");
        caption.anchorMin = new Vector2(0f, 0.5f);
        caption.anchorMax = new Vector2(0f, 0.5f);
        caption.pivot = new Vector2(0f, 0.5f);
        caption.sizeDelta = new Vector2(textWidth, rect.sizeDelta.y - 44f);
        caption.anchoredPosition = new Vector2(textLeft, 0f);
        TextMeshProUGUI label = CdyUi.Label(caption, Font(), text, CdyConfig.BodySize + 6f, CdyPalette.Ink);
        CdyText.Align(label, TextAlignmentOptions.Left);

        Button button = CdyUi.Press(rect);
        Bind(button, handler);
        Listen(rect, button, layer);
        return new CdyKey().Init(rect, button, fill, label,
            CdyPalette.Surface, CdyPalette.Ink, CdyPalette.SpentFill, CdyPalette.Spent);
    }

    /// <summary>An icon-only key: the two top-bar glyphs. It carries no caption at all rather
    /// than a glyph character, because the font atlas this app ships is ASCII and every
    /// decorative character outside it draws as an empty box.</summary>
    public static CdyKey IconKey(RectTransform rect, Sprite icon, int layer, System.Action handler)
    {
        CdyUi.DropShadow(rect, CdyPalette.WithAlpha(CdyPalette.Orchid, 0.18f), 8f, 8f);
        CdyUi.Plate(rect, PlateSprite(), CdyPalette.WithAlpha(CdyPalette.Blossom, 0.6f), KeyRadius);
        RectTransform body = CdyUi.Stretch(rect, "Body", 4f, 4f, 4f, 6f);
        Image fill = CdyUi.Plate(body, PlateSprite(), CdyPalette.Surface, KeyRadius - 2f);
        RectTransform glyph = CdyUi.Stretch(rect, "Glyph", 30f, 30f, 30f, 32f);
        CdyUi.Picture(glyph, icon, Color.white);
        Button button = CdyUi.Press(rect);
        Bind(button, handler);
        Listen(rect, button, layer);
        return new CdyKey().Init(rect, button, fill, null,
            CdyPalette.Surface, CdyPalette.Ink, CdyPalette.SpentFill, CdyPalette.Spent);
    }

    // -- read-outs ----------------------------------------------------------

    /// <summary>A labelled number: the value is the big element and the caption the small
    /// one, so the thing worth reading is the thing that reads first.</summary>
    public static TextMeshProUGUI Readout(RectTransform host, string caption, string value, Color valueColour)
    {
        float width = Mathf.Max(80f, host.sizeDelta.x - 24f);
        float height = host.sizeDelta.y;

        RectTransform valueRect = CdyUi.Node(host, "Value");
        valueRect.anchorMin = new Vector2(0.5f, 0.5f);
        valueRect.anchorMax = new Vector2(0.5f, 0.5f);
        valueRect.pivot = new Vector2(0.5f, 0.5f);
        valueRect.sizeDelta = new Vector2(width, height * 0.48f);
        valueRect.anchoredPosition = new Vector2(0f, height * 0.16f);
        TextMeshProUGUI valueLabel = CdyUi.Label(valueRect, Font(), value, CdyConfig.ValueSize, valueColour);

        RectTransform captionRect = CdyUi.Node(host, "Caption");
        captionRect.anchorMin = new Vector2(0.5f, 0.5f);
        captionRect.anchorMax = new Vector2(0.5f, 0.5f);
        captionRect.pivot = new Vector2(0.5f, 0.5f);
        captionRect.sizeDelta = new Vector2(width, height * 0.3f);
        captionRect.anchoredPosition = new Vector2(0f, -height * 0.27f);
        CdyUi.Label(captionRect, Font(), caption, CdyConfig.CaptionSize, CdyPalette.Muted);
        return valueLabel;
    }

    /// <summary>A stat plate: a card with a coloured bar across its top, a big number in that
    /// same colour and a small uppercase caption. Colour carries the meaning, which is why no
    /// raster icon is involved - four PNGs with four different object bounds read as four
    /// different sizes.</summary>
    public static TextMeshProUGUI StatCard(RectTransform rect, string caption, string value, Color accent)
    {
        RectTransform body = Card(rect, CdyPalette.Surface);
        RectTransform bar = CdyUi.Node(body, "Accent");
        bar.anchorMin = new Vector2(0.5f, 1f);
        bar.anchorMax = new Vector2(0.5f, 1f);
        bar.pivot = new Vector2(0.5f, 1f);
        bar.sizeDelta = new Vector2(68f, 9f);
        bar.anchoredPosition = new Vector2(0f, -14f);
        CdyUi.Plate(bar, PlateSprite(), accent, 5f);
        return Readout(body, caption, value, accent);
    }

    /// <summary>A progress bar: a recessed track with an anchor-driven fill, so the fill is a
    /// SHARE of the track rather than a measured width that drifts when the track resizes.</summary>
    public static Image Bar(RectTransform rect, Color fillColour)
    {
        RectTransform track = Well(rect, TrackRadius);
        RectTransform fillRect = CdyUi.Node(track, "Fill");
        fillRect.anchorMin = new Vector2(0f, 0.18f);
        fillRect.anchorMax = new Vector2(1f, 0.82f);
        fillRect.pivot = new Vector2(0f, 0.5f);
        fillRect.offsetMin = new Vector2(4f, 0f);
        fillRect.offsetMax = new Vector2(-4f, 0f);
        Image fill = CdyUi.Plate(fillRect, PlateSprite(), fillColour, TrackRadius);
        return fill;
    }

    /// <summary>Set a bar's fill by SHARE, through its anchors. A width written in units
    /// would be wrong the moment the bar is laid out at a different size.</summary>
    public static void SetBar(Image fill, float share)
    {
        if (fill == null)
        {
            return;
        }

        RectTransform rt = fill.rectTransform;
        float held = Mathf.Clamp01(share);
        rt.anchorMin = new Vector2(0f, 0.18f);
        rt.anchorMax = new Vector2(Mathf.Max(0.015f, held), 0.82f);
        fill.enabled = held > 0.001f;
    }

    /// <summary>
    /// A row of stars, drawn from plates rather than from a glyph: the atlas this app ships
    /// is ASCII, and a star character would be an empty box on every card that used one. An
    /// earned star is amber, an unearned one is drained to the cream ground.
    /// </summary>
    public static RectTransform[] Stars(RectTransform host, int count, float diameter, float gap)
    {
        RectTransform[] pips = new RectTransform[count];
        float pitch = diameter + gap;
        float first = -(count - 1) * pitch * 0.5f;
        for (int i = 0; i < count; i++)
        {
            RectTransform pip = CdyUi.Local(host, "Star" + i.ToString(), first + pitch * i, 0f, diameter, diameter);
            DrawStar(pip, diameter, CdyPalette.SpentFill);
            pips[i] = pip;
        }

        return pips;
    }

    public static void PaintStars(RectTransform[] pips, int lit)
    {
        if (pips == null)
        {
            return;
        }

        for (int i = 0; i < pips.Length; i++)
        {
            if (pips[i] == null)
            {
                continue;
            }

            CdyUi.Clear(pips[i]);
            DrawStar(pips[i], pips[i].sizeDelta.x, i < lit ? CdyPalette.Syrup : CdyPalette.SpentFill);
        }
    }

    /// <summary>A five-point star built from a disc and five leaning bars. Drawn rather than
    /// typed, for the ASCII reason above.</summary>
    public static void DrawStar(RectTransform host, float size, Color colour)
    {
        float arm = size * 0.46f;
        float thick = size * 0.3f;
        for (int i = 0; i < 5; i++)
        {
            RectTransform ray = CdyUi.Local(host, "Ray" + i.ToString(), 0f, 0f, thick, arm * 2f);
            CdyUi.Plate(ray, PlateSprite(), colour, thick * 0.45f);
            CdyUi.SetAngle(ray, i * 72f);
        }

        RectTransform core = CdyUi.Local(host, "Core", 0f, 0f, size * 0.5f, size * 0.5f);
        CdyUi.Plate(core, PlateSprite(), colour, size * 0.25f);
    }

    /// <summary>A tick, for a recipe line that is done. Two leaning bars, again because the
    /// atlas has no check mark.</summary>
    public static void DrawTick(RectTransform host, float size, Color colour)
    {
        RectTransform shortArm = CdyUi.Local(host, "TickShort", -size * 0.2f, size * 0.1f, size * 0.12f, size * 0.42f);
        CdyUi.Plate(shortArm, PlateSprite(), colour, size * 0.06f);
        CdyUi.SetAngle(shortArm, 45f);
        RectTransform longArm = CdyUi.Local(host, "TickLong", size * 0.1f, -size * 0.02f, size * 0.12f, size * 0.74f);
        CdyUi.Plate(longArm, PlateSprite(), colour, size * 0.06f);
        CdyUi.SetAngle(longArm, -35f);
    }

    /// <summary>A padlock on a patch that is not open yet: a body plate under a drawn shackle.</summary>
    public static void DrawLock(RectTransform host, float size, Color colour)
    {
        RectTransform body = CdyUi.Local(host, "LockBody", 0f, size * 0.16f, size * 0.6f, size * 0.44f);
        CdyUi.Plate(body, PlateSprite(), colour, 8f);
        RectTransform left = CdyUi.Local(host, "LockLeft", -size * 0.17f, -size * 0.1f, size * 0.1f, size * 0.32f);
        CdyUi.Plate(left, PlateSprite(), colour, 4f);
        RectTransform right = CdyUi.Local(host, "LockRight", size * 0.17f, -size * 0.1f, size * 0.1f, size * 0.32f);
        CdyUi.Plate(right, PlateSprite(), colour, 4f);
        RectTransform top = CdyUi.Local(host, "LockTop", 0f, -size * 0.25f, size * 0.34f, size * 0.1f);
        CdyUi.Plate(top, PlateSprite(), colour, 4f);
    }

    /// <summary>The shape badge on a drop: five silhouettes built from plates, so two drops
    /// of similar lightness are still told apart in a greyscale screenshot.</summary>
    public static void DrawShape(RectTransform host, int kind, float size, Color colour)
    {
        if (kind == 1)
        {
            RectTransform star = CdyUi.Local(host, "BadgeStar", 0f, 0f, size, size);
            DrawStar(star, size, colour);
            return;
        }

        if (kind == 2)
        {
            RectTransform disc = CdyUi.Local(host, "BadgeDisc", 0f, 0f, size, size);
            CdyUi.Plate(disc, PlateSprite(), colour, size * 0.5f);
            return;
        }

        if (kind == 3)
        {
            RectTransform left = CdyUi.Local(host, "BadgeHeartL", -size * 0.19f, -size * 0.14f, size * 0.52f, size * 0.52f);
            CdyUi.Plate(left, PlateSprite(), colour, size * 0.26f);
            RectTransform right = CdyUi.Local(host, "BadgeHeartR", size * 0.19f, -size * 0.14f, size * 0.52f, size * 0.52f);
            CdyUi.Plate(right, PlateSprite(), colour, size * 0.26f);
            RectTransform point = CdyUi.Local(host, "BadgeHeartP", 0f, size * 0.12f, size * 0.56f, size * 0.56f);
            CdyUi.Plate(point, PlateSprite(), colour, size * 0.1f);
            CdyUi.SetAngle(point, 45f);
            return;
        }

        if (kind == 4)
        {
            RectTransform bean = CdyUi.Local(host, "BadgeBean", 0f, 0f, size * 0.62f, size);
            CdyUi.Plate(bean, PlateSprite(), colour, size * 0.31f);
            CdyUi.SetAngle(bean, 20f);
            return;
        }

        RectTransform ball = CdyUi.Local(host, "BadgeDropBall", 0f, size * 0.12f, size * 0.78f, size * 0.78f);
        CdyUi.Plate(ball, PlateSprite(), colour, size * 0.39f);
        RectTransform tip = CdyUi.Local(host, "BadgeDropTip", 0f, -size * 0.26f, size * 0.42f, size * 0.42f);
        CdyUi.Plate(tip, PlateSprite(), colour, size * 0.08f);
        CdyUi.SetAngle(tip, 45f);
    }

    // -- headings and notes -------------------------------------------------

    /// <summary>The heading every secondary screen opens with, over a blossom rule.</summary>
    public static void Heading(RectTransform parent, string text, float centreY)
    {
        RectTransform rt = CdyUi.At(parent, "Heading", CdyConfig.CanvasHalf, centreY, 940f, 96f);
        CdyUi.Label(rt, Font(), text, CdyConfig.TitleSize, CdyPalette.Ink);
        RectTransform rule = CdyUi.At(parent, "HeadingRule", CdyConfig.CanvasHalf, centreY + 64f, 420f, 8f);
        CdyUi.Plate(rule, PlateSprite(), CdyPalette.Blossom, 4f);
    }

    /// <summary>A themed line for a container with nothing in it yet. An empty area with no
    /// explanation reads as a broken screen.</summary>
    public static void EmptyNote(RectTransform host, string message)
    {
        RectTransform rt = CdyUi.Local(host, "Empty", 0f, 0f,
            Mathf.Max(200f, host.sizeDelta.x - 60f), Mathf.Max(70f, host.sizeDelta.y - 40f));
        CdyUi.Label(rt, Font(), message, CdyConfig.BodySize, CdyPalette.Muted);
    }

    /// <summary>The footer line, in the words the brief asks for and nowhere near a control.</summary>
    public static void Footer(RectTransform parent, string text, float centreY)
    {
        RectTransform rt = CdyUi.At(parent, "Footer", CdyConfig.CanvasHalf, centreY, 980f, 54f);
        CdyUi.Label(rt, Font(), text, CdyConfig.CaptionSize, CdyPalette.Muted);
    }

    /// <summary>
    /// The shell every secondary screen opens with: the terrace backdrop under a pale wash,
    /// the design column, a heading over its rule and one key back to the hub. Returns the
    /// COLUMN, which is what the screen lays its own content into.
    /// </summary>
    public static RectTransform Sheet(RectTransform root, string heading, System.Action back)
    {
        CdyArt art = CdyArt.Instance;
        RectTransform backdrop = CdyUi.Stretch(root, "SheetBackdrop", 0f, 0f, 0f, 0f);
        CdyUi.Backdrop(backdrop, art == null ? null : art.BgMain, Color.white);
        RectTransform wash = CdyUi.Stretch(root, "SheetWash", 0f, 0f, 0f, 0f);
        CdyUi.Fill(wash, CdyPalette.WithAlpha(CdyPalette.Cream, 0.82f));

        RectTransform frame = CdyUi.Frame(root);
        Heading(frame, heading, CdyConfig.SheetHeadingY);

        RectTransform key = CdyUi.At(frame, "SheetBack", CdyConfig.CanvasHalf, CdyConfig.SheetBackY,
            CdyConfig.SheetBackWidth, CdyConfig.SheetBackHeight);
        Sugar(key, CdyConfig.Menu, CdyConfig.CtaSize - 8f, 0, back);
        return frame;
    }

    // -- choosers -----------------------------------------------------------

    /// <summary>A segmented selector: one lit segment, the rest pale. The choice itself is
    /// the feedback, so a tap always changes the picture.</summary>
    public static CdyKey[] Segments(RectTransform host, string[] choices, float width, float height, int layer, System.Action<int> handler)
    {
        CdyKey[] keys = new CdyKey[choices.Length];
        float gap = 12f;
        float cell = (width - gap * (choices.Length - 1)) / choices.Length;
        float first = -(choices.Length - 1) * (cell + gap) * 0.5f;
        for (int i = 0; i < choices.Length; i++)
        {
            int captured = i;
            RectTransform seat = CdyUi.Local(host, "Seg" + i.ToString(), first + (cell + gap) * i, 0f, cell, height);
            CdyUi.Plate(seat, PlateSprite(), CdyPalette.WithAlpha(CdyPalette.Blossom, 0.45f), ChipRadius);
            RectTransform body = CdyUi.Stretch(seat, "Body", 3f, 3f, 3f, 3f);
            Image fill = CdyUi.Plate(body, PlateSprite(), CdyPalette.Surface, ChipRadius - 1f);
            TextMeshProUGUI caption = CdyUi.Caption(seat, Font(), choices[i], CdyConfig.CaptionSize + 2f, CdyPalette.Muted, 14f);
            Button button = CdyUi.Press(seat);
            button.onClick.AddListener(() => handler(captured));
            Listen(seat, button, layer);
            keys[i] = new CdyKey().Init(seat, button, fill, caption,
                CdyPalette.Surface, CdyPalette.Muted, CdyPalette.Surface, CdyPalette.Muted);
        }

        return keys;
    }

    public static void PaintSegments(CdyKey[] keys, int selected)
    {
        if (keys == null)
        {
            return;
        }

        for (int i = 0; i < keys.Length; i++)
        {
            if (keys[i] == null)
            {
                continue;
            }

            bool on = i == selected;
            if (keys[i].Fill != null)
            {
                keys[i].Fill.color = on ? CdyPalette.BlossomLight : CdyPalette.Surface;
            }

            if (keys[i].Caption != null)
            {
                keys[i].Caption.color = on ? CdyPalette.Ink : CdyPalette.Muted;
            }
        }
    }

    // -- plumbing -----------------------------------------------------------

    /// <summary>
    /// Make a rect that is ALREADY drawn answer a tap, without laying anything new over it. A
    /// card with content on it needs this: a plate added on top to catch the touch would be a
    /// later sibling and would cover the very thing the card is for.
    /// </summary>
    public static Button HitArea(RectTransform rect, int layer, System.Action handler)
    {
        Button button = CdyUi.Press(rect);
        Bind(button, handler);
        Listen(rect, button, layer);
        return button;
    }

    private static void Bind(Button button, System.Action handler)
    {
        if (button == null || handler == null)
        {
            return;
        }

        button.onClick.AddListener(() => handler());
    }

    private static void Listen(RectTransform rect, Button button, int layer)
    {
        CdyRouter router = CdyRouter.Instance;
        if (router == null)
        {
            return;
        }

        router.Register(rect, button, layer);
    }
}
