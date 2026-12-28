using TMPro;
using UnityEngine;

/// <summary>
/// The garden map: four locations, three patches each, every one of them on screen at once.
///
/// No list on this screen scrolls, and that is deliberate on this template - a review
/// capture taps coordinates, and a coordinate on a scrolled list means nothing. Twelve
/// patches in four bands is what fits the column without one.
///
/// A patch that is not open yet says so rather than doing nothing: it shakes and names the
/// patch that opens it.
/// </summary>
public sealed class CdyMapView : MonoBehaviour
{
    private const float FirstLabelY = 360f;
    private const float FirstNodeY = 470f;
    private const float BandPitch = 410f;
    private const float NodeSize = 150f;
    private const float SummaryY = 1870f;

    private bool _built;
    private RectTransform _frame;
    private CdyModal _card;
    private TextMeshProUGUI _summary;
    private readonly RectTransform[] _nodes = new RectTransform[CdyConfig.LocationCount * CdyConfig.PatchesPerLocation];
    private readonly TextMeshProUGUI[] _bandStars = new TextMeshProUGUI[CdyConfig.LocationCount];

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
        this.BuildMap();
    }

    private void BuildMap()
    {
        RectTransform root = this.transform as RectTransform;
        CdyArt art = CdyArt.Instance;
        if (root == null || art == null)
        {
            return;
        }

        this._frame = CdyWidgets.Sheet(root, "GARDEN MAP", () => this.HandleMenu());
        TMP_FontAsset font = art.Font;

        for (int band = 0; band < CdyConfig.LocationCount; band++)
        {
            this.BuildBand(this._frame, font, band);
        }

        RectTransform summary = CdyUi.At(this._frame, "MapSummary", CdyConfig.CanvasHalf, SummaryY, 980f, 56f);
        this._summary = CdyUi.Label(summary, font, "", CdyConfig.BodySize, CdyPalette.Muted);
        this._card = new CdyModal().Init(root);
    }

    private void BuildBand(RectTransform frame, TMP_FontAsset font, int band)
    {
        float labelY = FirstLabelY + BandPitch * band;
        float nodeY = FirstNodeY + BandPitch * band;

        RectTransform name = CdyUi.At(frame, "Band" + band.ToString(), 330f, labelY, 540f, 50f);
        TextMeshProUGUI label = CdyUi.Label(name, font, CdyConfig.Locations[band],
            CdyConfig.BodySize + 4f, CdyPalette.DropWords(band));
        CdyText.Align(label, TextAlignmentOptions.Left);

        RectTransform stars = CdyUi.At(frame, "BandStars" + band.ToString(), 810f, labelY, 360f, 50f);
        TextMeshProUGUI starLabel = CdyUi.Label(stars, font, "", CdyConfig.BodySize, CdyPalette.Muted);
        CdyText.Align(starLabel, TextAlignmentOptions.Right);
        this._bandStars[band] = starLabel;

        // The vine first, so the nodes are drawn on top of it rather than under it.
        RectTransform vine = CdyUi.At(frame, "Vine" + band.ToString(), CdyConfig.CanvasHalf, nodeY, 560f, 10f);
        CdyUi.Plate(vine, CdyWidgets.PlateSprite(), CdyPalette.WithAlpha(CdyPalette.Orchid, 0.4f), 5f);

        float[] columns = new float[] { 270f, 540f, 810f };
        for (int i = 0; i < CdyConfig.PatchesPerLocation; i++)
        {
            int stage = band * CdyConfig.PatchesPerLocation + i + 1;
            RectTransform node = CdyUi.At(frame, "Node" + stage.ToString(), columns[i], nodeY, NodeSize, NodeSize);
            this._nodes[stage - 1] = node;
            CdyWidgets.HitArea(node, 0, () => this.HandleNode(stage));
        }
    }

    // -- state --------------------------------------------------------------

    private void Refresh()
    {
        CdyArt art = CdyArt.Instance;
        for (int stage = 1; stage <= CdyConfig.StageCount; stage++)
        {
            this.PaintNode(art, stage);
        }

        for (int band = 0; band < CdyConfig.LocationCount; band++)
        {
            CdyText.SetText(this._bandStars[band],
                CdyConfig.OutOf(CdyStore.StarsInLocation(band), CdyConfig.PatchesPerLocation * 3));
        }

        this.RefreshSummary();
    }

    private void PaintNode(CdyArt art, int stage)
    {
        RectTransform node = this._nodes[stage - 1];
        if (node == null)
        {
            return;
        }

        CdyUi.Clear(node);
        bool open = CdyStore.Unlocked(stage);
        int band = CdyConfig.LocationOf(stage);
        Color hue = open ? CdyPalette.Drop(band) : CdyPalette.SpentFill;
        CdyUi.Plate(node, CdyWidgets.PlateSprite(), hue, NodeSize * 0.5f);
        RectTransform inner = CdyUi.Stretch(node, "Inner", 8f, 8f, 8f, 8f);
        CdyUi.Plate(inner, CdyWidgets.PlateSprite(),
            open ? CdyPalette.Surface : CdyPalette.SurfaceAlt, NodeSize * 0.5f - 4f);

        if (!open)
        {
            RectTransform lockMark = CdyUi.Local(inner, "Lock", 0f, 0f, 64f, 64f);
            CdyWidgets.DrawLock(lockMark, 64f, CdyPalette.Spent);
            return;
        }

        RectTransform number = CdyUi.Local(inner, "Number", 0f, -10f, NodeSize - 40f, 62f);
        CdyUi.Label(number, art == null ? null : art.Font, stage.ToString(),
            CdyConfig.ValueSize, CdyPalette.DropWords(band));

        int stars = CdyStore.StarsOn(stage);
        RectTransform row = CdyUi.Local(inner, "Pips", 0f, 36f, NodeSize - 30f, 26f);
        RectTransform[] pips = CdyWidgets.Stars(row, 3, 24f, 8f);
        CdyWidgets.PaintStars(pips, stars);
    }

    private void RefreshSummary()
    {
        int open = CdyStore.Stage;
        if (open <= 1 && CdyStore.TotalStars() == 0)
        {
            CdyText.SetText(this._summary, CdyConfig.MapEmpty);
            return;
        }

        CdyText.SetText(this._summary,
            "OPEN " + CdyConfig.OutOf(open, CdyConfig.StageCount)
            + "   STARS " + CdyConfig.OutOf(CdyStore.TotalStars(), CdyConfig.StageCount * 3));
    }

    private void PlayIntro()
    {
        // A card the player walked away from must not still be up when the screen returns.
        this.CloseCard();
        this.StartCoroutine(CdyUi.FadeIn(CdyUi.Group(this.gameObject), CdyStore.Motion(CdyConfig.FadeSeconds)));
        CdyApp app = CdyApp.Instance;
        if (app != null)
        {
            app.BackHook = () => this.HandleBack();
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

    // -- handlers -----------------------------------------------------------

    private void HandleNode(int stage)
    {
        if (this._card != null && this._card.Open)
        {
            return;
        }

        if (CdyStore.Unlocked(stage))
        {
            this.EnterStage(stage);
            return;
        }

        this.RefuseStage(stage);
    }

    private void EnterStage(int stage)
    {
        CdyApp app = CdyApp.Instance;
        if (app != null)
        {
            app.OpenStage(stage);
        }
    }

    private void RefuseStage(int stage)
    {
        RectTransform node = this._nodes[stage - 1];
        if (node != null)
        {
            this.StartCoroutine(CdyUi.Shake(node, 18f, CdyStore.Motion(CdyConfig.ShakeSeconds)));
        }

        if (this._card == null)
        {
            return;
        }

        this._card.Show(CdyConfig.LockedHeader, CdyConfig.LockLine(stage),
            new string[] { CdyConfig.Close }, choice => this.CloseCard());
    }

    private void CloseCard()
    {
        if (this._card != null)
        {
            this._card.Hide();
        }
    }

    private void HandleBack()
    {
        if (this._card != null && this._card.Open)
        {
            this.CloseCard();
            return;
        }

        this.HandleMenu();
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
