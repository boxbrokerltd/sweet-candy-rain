using TMPro;
using UnityEngine;

/// <summary>
/// Four rows, each of which changes something the player can see and each of which is
/// remembered.
///
/// There is no sound row, and that is not an oversight: this game ships without audio, so a
/// speaker toggle would be a control that cannot confirm its own action. The four rows here
/// all can - the badges repaint the bed, the hint wait changes when a trade pulses itself,
/// reduced motion halves every tween, and the last one asks a question before it erases
/// anything.
/// </summary>
public sealed class CdySettingsView : MonoBehaviour
{
    private const float FirstRowY = 400f;
    private const float RowPitch = 220f;
    private const float RowHeight = 180f;
    private const float NoteY = 1360f;

    private bool _built;
    private RectTransform _frame;
    private CdyModal _card;
    private CdyKey[] _shapeKeys;
    private CdyKey[] _hintKeys;
    private CdyKey[] _motionKeys;
    private TextMeshProUGUI _shapeState;
    private TextMeshProUGUI _hintState;
    private TextMeshProUGUI _motionState;
    private TextMeshProUGUI _note;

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
        this.BuildRows();
    }

    private void BuildRows()
    {
        RectTransform root = this.transform as RectTransform;
        CdyArt art = CdyArt.Instance;
        if (root == null || art == null)
        {
            return;
        }

        this._frame = CdyWidgets.Sheet(root, CdyConfig.Settings, () => this.HandleMenu());
        TMP_FontAsset font = art.Font;

        RectTransform shapes = this.Row(font, 0, "SHAPE BADGES", "A SHAPE ON EVERY DROP, NOT ONLY A COLOUR");
        this._shapeState = this.StateLabel(shapes, font);
        this._shapeKeys = CdyWidgets.Segments(this.Chooser(shapes), new string[] { "ON", "OFF" },
            300f, 84f, 0, choice => this.HandleShapes(choice));

        RectTransform hint = this.Row(font, 1, "HINT WAIT", "HOW LONG A STILL BED WAITS BEFORE IT POINTS");
        this._hintState = this.StateLabel(hint, font);
        this._hintKeys = CdyWidgets.Segments(this.Chooser(hint),
            new string[] { "12 S", "26 S", "OFF" }, 420f, 84f, 0, choice => this.HandleHint(choice));

        RectTransform motion = this.Row(font, 2, "REDUCED MOTION", "HALVES EVERY POP, FALL AND FADE");
        this._motionState = this.StateLabel(motion, font);
        this._motionKeys = CdyWidgets.Segments(this.Chooser(motion), new string[] { "OFF", "ON" },
            300f, 84f, 0, choice => this.HandleMotion(choice));

        RectTransform reset = this.Row(font, 3, "ERASE PROGRESS", "STARS, RECIPES, DECOR AND SHELVES");
        RectTransform key = CdyUi.Node(reset, "ResetKey");
        key.anchorMin = new Vector2(1f, 0.5f);
        key.anchorMax = new Vector2(1f, 0.5f);
        key.pivot = new Vector2(1f, 0.5f);
        key.sizeDelta = new Vector2(300f, 104f);
        key.anchoredPosition = new Vector2(-30f, 0f);
        CdyWidgets.Sugar(key, CdyConfig.ResetYes, CdyConfig.CtaSize - 14f, 0, () => this.HandleReset());

        RectTransform note = CdyUi.At(this._frame, "SettingsNote", CdyConfig.CanvasHalf, NoteY, 980f, 120f);
        this._note = CdyUi.Label(note, font, "", CdyConfig.BodySize, CdyPalette.Muted);
        this._card = new CdyModal().Init(root);
    }

    /// <summary>One settings row: a title and an explanation on the left, room for a chooser
    /// on the right. Returns the row BODY so nothing is laid over its rim.</summary>
    private RectTransform Row(TMP_FontAsset font, int index, string title, string blurb)
    {
        RectTransform rect = CdyUi.At(this._frame, "Row" + index.ToString(), CdyConfig.CanvasHalf,
            FirstRowY + RowPitch * index, CdyConfig.StripWidth, RowHeight);
        RectTransform body = CdyWidgets.Card(rect, CdyPalette.Surface);

        RectTransform name = CdyUi.Node(body, "Title");
        name.anchorMin = new Vector2(0f, 0.5f);
        name.anchorMax = new Vector2(0f, 0.5f);
        name.pivot = new Vector2(0f, 0.5f);
        name.sizeDelta = new Vector2(600f, 50f);
        name.anchoredPosition = new Vector2(30f, 36f);
        TextMeshProUGUI label = CdyUi.Label(name, font, title, CdyConfig.BodySize + 4f, CdyPalette.Ink);
        CdyText.Align(label, TextAlignmentOptions.Left);

        RectTransform hint = CdyUi.Node(body, "Blurb");
        hint.anchorMin = new Vector2(0f, 0.5f);
        hint.anchorMax = new Vector2(0f, 0.5f);
        hint.pivot = new Vector2(0f, 0.5f);
        hint.sizeDelta = new Vector2(600f, 42f);
        hint.anchoredPosition = new Vector2(30f, -14f);
        TextMeshProUGUI blurbLabel = CdyUi.Label(hint, font, blurb, CdyConfig.CaptionSize, CdyPalette.Muted);
        CdyText.Align(blurbLabel, TextAlignmentOptions.Left);
        return body;
    }

    private RectTransform Chooser(RectTransform rowBody)
    {
        RectTransform host = CdyUi.Node(rowBody, "Chooser");
        host.anchorMin = new Vector2(1f, 0.5f);
        host.anchorMax = new Vector2(1f, 0.5f);
        host.pivot = new Vector2(1f, 0.5f);
        host.sizeDelta = new Vector2(440f, 92f);
        host.anchoredPosition = new Vector2(-30f, 18f);
        return host;
    }

    private TextMeshProUGUI StateLabel(RectTransform rowBody, TMP_FontAsset font)
    {
        RectTransform rect = CdyUi.Node(rowBody, "State");
        rect.anchorMin = new Vector2(1f, 0.5f);
        rect.anchorMax = new Vector2(1f, 0.5f);
        rect.pivot = new Vector2(1f, 0.5f);
        rect.sizeDelta = new Vector2(440f, 38f);
        rect.anchoredPosition = new Vector2(-30f, -48f);
        TextMeshProUGUI label = CdyUi.Label(rect, font, "", CdyConfig.CaptionSize, CdyPalette.Muted);
        CdyText.Align(label, TextAlignmentOptions.Right);
        return label;
    }

    // -- state --------------------------------------------------------------

    private void Refresh()
    {
        CdyWidgets.PaintSegments(this._shapeKeys, CdyStore.ShapeMarkers ? 0 : 1);
        CdyWidgets.PaintSegments(this._hintKeys, CdyStore.HintChoice);
        CdyWidgets.PaintSegments(this._motionKeys, CdyStore.ReducedMotion ? 1 : 0);
        CdyText.SetText(this._shapeState, CdyStore.ShapeMarkers ? "BADGES ARE DRAWN" : "COLOUR ONLY");
        CdyText.SetText(this._hintState, this.HintState());
        CdyText.SetText(this._motionState, CdyStore.ReducedMotion ? "HALF SPEED" : "FULL SPEED");
        CdyText.SetText(this._note,
            "EVERYTHING HERE IS KEPT ON THIS DEVICE" + CdyConfig.Br
            + "NO ACCOUNT, NO SERVER, NOTHING TO BUY");
    }

    private string HintState()
    {
        int choice = CdyStore.HintChoice;
        if (choice == 2)
        {
            return "THE BED NEVER POINTS";
        }

        return "AFTER " + Mathf.RoundToInt(CdyStore.HintDelay()).ToString() + " SECONDS OF STILLNESS";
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

    private void HandleShapes(int choice)
    {
        CdyStore.SetShapeMarkers(choice == 0);
        this.Refresh();
    }

    private void HandleHint(int choice)
    {
        CdyStore.SetHintChoice(choice);
        this.Refresh();
    }

    private void HandleMotion(int choice)
    {
        CdyStore.SetReducedMotion(choice == 1);
        this.Refresh();
    }

    private void HandleReset()
    {
        if (this._card == null || this._card.Open)
        {
            return;
        }

        this._card.Show(CdyConfig.ResetHeader, CdyConfig.ResetBody,
            new string[] { CdyConfig.ResetNo, CdyConfig.ResetYes }, choice => this.AnswerReset(choice));
    }

    private void AnswerReset(int choice)
    {
        this.CloseCard();
        if (choice == 0)
        {
            return;
        }

        CdyStore.Reset();
        this.Refresh();
        CdyApp app = CdyApp.Instance;
        if (app != null)
        {
            app.OpenMenu();
        }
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
