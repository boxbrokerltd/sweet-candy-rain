using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The shelves: one row per drop kind, with its lifetime count and a bar toward the next
/// hundred, and the ingredient the day is doubling called out above them.
///
/// Every number here is read from the store rather than from the round that just ended, so
/// the shelves are the same whether the player arrives from the hub or from a result card.
/// </summary>
public sealed class CdyCollectionView : MonoBehaviour
{
    private const float BannerY = 350f;
    private const float BannerHeight = 150f;
    private const float FirstShelfY = 600f;
    private const float ShelfPitch = 210f;
    private const float ShelfHeight = 150f;
    private const int Step = 100;

    private bool _built;
    private RectTransform _frame;
    private TextMeshProUGUI _bannerName;
    private TextMeshProUGUI _bannerNote;
    private TextMeshProUGUI _total;
    private readonly TextMeshProUGUI[] _counts = new TextMeshProUGUI[CdyConfig.Kinds];
    private readonly Image[] _bars = new Image[CdyConfig.Kinds];
    private readonly RectTransform[] _rows = new RectTransform[CdyConfig.Kinds];

    private void OnEnable()
    {
        this.EnsureBuilt();
        this.Refresh();
        this.PlayIntro();
    }

    private void OnDisable()
    {
        this.ClearHook();
    }

    private void EnsureBuilt()
    {
        if (this._built)
        {
            return;
        }

        this._built = true;
        this.BuildShelves();
    }

    private void BuildShelves()
    {
        RectTransform root = this.transform as RectTransform;
        CdyArt art = CdyArt.Instance;
        if (root == null || art == null)
        {
            return;
        }

        this._frame = CdyWidgets.Sheet(root, CdyConfig.Collection, () => this.HandleMenu());
        TMP_FontAsset font = art.Font;

        RectTransform banner = CdyUi.At(this._frame, "DayBanner", CdyConfig.CanvasHalf, BannerY,
            CdyConfig.StripWidth, BannerHeight);
        RectTransform bannerBody = CdyWidgets.Card(banner, CdyPalette.SurfaceAlt);
        RectTransform name = CdyUi.Local(bannerBody, "DayName", 0f, -22f, 900f, 50f);
        this._bannerName = CdyUi.Label(name, font, "", CdyConfig.BodySize + 4f, CdyPalette.Ink);
        RectTransform note = CdyUi.Local(bannerBody, "DayNote", 0f, 28f, 900f, 44f);
        this._bannerNote = CdyUi.Label(note, font, "", CdyConfig.CaptionSize, CdyPalette.Muted);

        for (int kind = 0; kind < CdyConfig.Kinds; kind++)
        {
            this.BuildShelf(font, art, kind);
        }

        RectTransform total = CdyUi.At(this._frame, "ShelfTotal", CdyConfig.CanvasHalf,
            FirstShelfY + ShelfPitch * CdyConfig.Kinds + 20f, 980f, 56f);
        this._total = CdyUi.Label(total, font, "", CdyConfig.BodySize, CdyPalette.Muted);
    }

    private void BuildShelf(TMP_FontAsset font, CdyArt art, int kind)
    {
        float y = FirstShelfY + ShelfPitch * kind;
        RectTransform row = CdyUi.At(this._frame, "Shelf" + kind.ToString(), CdyConfig.CanvasHalf, y,
            CdyConfig.StripWidth, ShelfHeight);
        this._rows[kind] = row;
        RectTransform body = CdyWidgets.Card(row, CdyPalette.Surface);

        float badge = 96f;
        RectTransform icon = CdyUi.Node(body, "Badge");
        icon.anchorMin = new Vector2(0f, 0.5f);
        icon.anchorMax = new Vector2(0f, 0.5f);
        icon.pivot = new Vector2(0f, 0.5f);
        icon.sizeDelta = new Vector2(badge, badge);
        icon.anchoredPosition = new Vector2(24f, 0f);
        Sprite face = art.Drop(kind);
        Image picture = CdyUi.Picture(icon, face, Color.white);
        if (face == null)
        {
            picture.enabled = false;
            CdyWidgets.DrawShape(icon, kind, badge * 0.8f, CdyPalette.Drop(kind));
        }

        float textLeft = 24f + badge + 24f;
        RectTransform name = CdyUi.Node(body, "Name");
        name.anchorMin = new Vector2(0f, 0.5f);
        name.anchorMax = new Vector2(0f, 0.5f);
        name.pivot = new Vector2(0f, 0.5f);
        name.sizeDelta = new Vector2(420f, 48f);
        name.anchoredPosition = new Vector2(textLeft, -26f);
        TextMeshProUGUI label = CdyUi.Label(name, font,
            CdyConfig.DropNames[kind] + " " + CdyConfig.DropShapes[kind],
            CdyConfig.CaptionSize + 4f, CdyPalette.DropWords(kind));
        CdyText.Align(label, TextAlignmentOptions.Left);

        RectTransform count = CdyUi.Node(body, "Count");
        count.anchorMin = new Vector2(1f, 0.5f);
        count.anchorMax = new Vector2(1f, 0.5f);
        count.pivot = new Vector2(1f, 0.5f);
        count.sizeDelta = new Vector2(260f, 56f);
        count.anchoredPosition = new Vector2(-28f, -24f);
        TextMeshProUGUI value = CdyUi.Label(count, font, "0", CdyConfig.ValueSize - 6f, CdyPalette.Ink);
        CdyText.Align(value, TextAlignmentOptions.Right);
        this._counts[kind] = value;

        RectTransform bar = CdyUi.Node(body, "Bar");
        bar.anchorMin = new Vector2(0f, 0.5f);
        bar.anchorMax = new Vector2(0f, 0.5f);
        bar.pivot = new Vector2(0f, 0.5f);
        bar.sizeDelta = new Vector2(CdyConfig.StripWidth - textLeft - 60f, 26f);
        bar.anchoredPosition = new Vector2(textLeft, 32f);
        this._bars[kind] = CdyWidgets.Bar(bar, CdyPalette.Drop(kind));
    }

    // -- state --------------------------------------------------------------

    private void Refresh()
    {
        int day = CdyForge.DailyKind(CdyStore.DayIndex());
        CdyText.SetText(this._bannerName, CdyConfig.DropNames[day] + " " + CdyConfig.Doubled);
        CdyText.SetColour(this._bannerName, CdyPalette.DropWords(day));
        CdyText.SetText(this._bannerNote, "EVERY ONE YOU POP TODAY COUNTS TWICE");

        for (int kind = 0; kind < CdyConfig.Kinds; kind++)
        {
            int held = CdyStore.Gathered(kind);
            CdyText.SetText(this._counts[kind], CdyConfig.Grouped(held));
            CdyWidgets.SetBar(this._bars[kind], (held % Step) / (float)Step);
        }

        this.RefreshTotal();
    }

    private void RefreshTotal()
    {
        int total = CdyStore.GatheredTotal();
        if (total <= 0)
        {
            CdyText.SetText(this._total, CdyConfig.CollectionEmpty);
            return;
        }

        CdyText.SetText(this._total, "GATHERED IN ALL - " + CdyConfig.Grouped(total) + " DROPS");
    }

    private void PlayIntro()
    {
        this.StartCoroutine(CdyUi.FadeIn(CdyUi.Group(this.gameObject), CdyStore.Motion(CdyConfig.FadeSeconds)));
        CdyApp app = CdyApp.Instance;
        if (app != null)
        {
            app.BackHook = () => this.HandleMenu();
        }
    }

    private void ClearHook()
    {
        CdyApp app = CdyApp.Instance;
        if (app != null)
        {
            app.BackHook = null;
        }
    }

    private void HandleMenu()
    {
        CdyApp app = CdyApp.Instance;
        if (app != null)
        {
            app.OpenMenu();
        }
    }
}
