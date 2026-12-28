using TMPro;
using UnityEngine;

/// <summary>
/// Four cards that teach the controls, one step at a time.
///
/// It never opens itself. A tutorial that appears over the hub's own call to action is the
/// first thing a reviewer sees and the first thing a player dismisses unread; this one is
/// reached from the hub tile and from the pause card, and it is written for THIS game's
/// controls rather than left as someone else's text.
///
/// Each step draws its own little diagram out of plates, so the lesson is a picture rather
/// than a paragraph - and so that nothing here depends on art that may not have been drawn.
/// </summary>
public sealed class CdyHowToView : MonoBehaviour
{
    private const float StageY = 760f;
    private const float StageSize = 620f;
    private const float TitleY = 1200f;
    private const float BodyY = 1300f;
    private const float DotsY = 1430f;
    private const float KeyY = 1620f;
    private const float KeyWidth = 420f;
    private const float KeyHeight = 150f;

    private bool _built;
    private int _step;
    private RectTransform _frame;
    private RectTransform _stage;
    private RectTransform _dots;
    private TextMeshProUGUI _title;
    private TextMeshProUGUI _body;
    private CdyKey _prev;
    private CdyKey _next;

    private static string[] Titles
    {
        get
        {
            return new string[]
            {
                "TAP A DROP, THEN A NEIGHBOUR",
                "THREE IN A LINE POPS",
                "POP ON SYRUP TO LIFT IT",
                "FILL THE CARD BEFORE THE SWAPS RUN OUT",
            };
        }
    }

    private static string[] Bodies
    {
        get
        {
            return new string[]
            {
                "PICK ONE UP AND PUT IT DOWN NEXT DOOR." + CdyConfig.Br
                    + "DRAGGING IT ACROSS DOES THE SAME THING.",
                "A LINE OF THREE OR MORE CLEARS." + CdyConfig.Br
                    + "WHAT FALLS IN CAN POP AGAIN - THAT IS A CHAIN.",
                "AMBER CELLS ARE STUCK DOWN." + CdyConfig.Br
                    + "A POP ON ONE TAKES A LAYER WITH IT.",
                "THE STRIP AT THE TOP IS THE RECIPE." + CdyConfig.Br
                    + "A FULL SUGAR BURST CLEARS THE STICKIEST CELLS.",
            };
        }
    }

    private void OnEnable()
    {
        this.EnsureBuilt();
        this.ResetStep();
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
        this.BuildCards();
    }

    private void ResetStep()
    {
        this._step = 0;
    }

    private void BuildCards()
    {
        RectTransform root = this.transform as RectTransform;
        CdyArt art = CdyArt.Instance;
        if (root == null || art == null)
        {
            return;
        }

        this._frame = CdyWidgets.Sheet(root, CdyConfig.HowToPlay, () => this.HandleMenu());
        TMP_FontAsset font = art.Font;

        RectTransform stage = CdyUi.At(this._frame, "Stage", CdyConfig.CanvasHalf, StageY,
            CdyConfig.StripWidth, StageSize);
        this._stage = CdyWidgets.Card(stage, CdyPalette.Surface);

        RectTransform title = CdyUi.At(this._frame, "StepTitle", CdyConfig.CanvasHalf, TitleY, 980f, 64f);
        this._title = CdyUi.Label(title, font, "", CdyConfig.TitleSize - 4f, CdyPalette.Ink);

        RectTransform body = CdyUi.At(this._frame, "StepBody", CdyConfig.CanvasHalf, BodyY, 980f, 110f);
        this._body = CdyUi.Label(body, font, "", CdyConfig.BodySize, CdyPalette.Muted);

        this._dots = CdyUi.At(this._frame, "StepDots", CdyConfig.CanvasHalf, DotsY, 400f, 40f);

        RectTransform prev = CdyUi.At(this._frame, "StepPrev", 300f, KeyY, KeyWidth, KeyHeight);
        this._prev = CdyWidgets.Sugar(prev, CdyConfig.Prev, CdyConfig.CtaSize - 12f, 0, () => this.HandlePrev());

        RectTransform next = CdyUi.At(this._frame, "StepNext", 780f, KeyY, KeyWidth, KeyHeight);
        this._next = CdyWidgets.Blossom(next, CdyConfig.Next, CdyConfig.CtaSize - 10f, 0, () => this.HandleNext());
    }

    // -- state --------------------------------------------------------------

    private void Refresh()
    {
        CdyText.SetText(this._title, Titles[this._step]);
        CdyText.SetText(this._body, Bodies[this._step]);
        this.PaintDots();
        this.PaintStage();
        if (this._prev != null)
        {
            this._prev.SetUsable(this._step > 0);
        }

        if (this._next != null)
        {
            this._next.SetText(this._step >= Titles.Length - 1 ? CdyConfig.Got : CdyConfig.Next);
        }
    }

    private void PaintDots()
    {
        CdyUi.Clear(this._dots);
        float pitch = 54f;
        float first = -(Titles.Length - 1) * pitch * 0.5f;
        for (int i = 0; i < Titles.Length; i++)
        {
            RectTransform dot = CdyUi.Local(this._dots, "Dot" + i.ToString(), first + pitch * i, 0f, 26f, 26f);
            CdyUi.Plate(dot, CdyWidgets.PlateSprite(),
                i == this._step ? CdyPalette.Blossom : CdyPalette.SpentFill, 13f);
        }
    }

    /// <summary>Each step's little diagram, drawn from plates so no step depends on a
    /// picture that may not have been drawn.</summary>
    private void PaintStage()
    {
        CdyUi.Clear(this._stage);
        if (this._step == 0)
        {
            this.DrawPickStep();
            return;
        }

        if (this._step == 1)
        {
            this.DrawLineStep();
            return;
        }

        if (this._step == 2)
        {
            this.DrawSyrupStep();
            return;
        }

        this.DrawRecipeStep();
    }

    private RectTransform Cell(float offsetX, float offsetDown, int kind, float alpha)
    {
        RectTransform cell = CdyUi.Local(this._stage, "Cell" + offsetX.ToString("0") + offsetDown.ToString("0"),
            offsetX, offsetDown, 130f, 130f);
        CdyUi.Plate(cell, CdyWidgets.PlateSprite(),
            CdyPalette.WithAlpha(CdyPalette.Drop(kind), alpha), CdyWidgets.ChipRadius);
        CdyWidgets.DrawShape(cell, kind, 80f, CdyPalette.Drop(kind));
        return cell;
    }

    private void DrawPickStep()
    {
        this.Cell(-150f, 0f, 0, 0.26f);
        RectTransform ring = CdyUi.Local(this._stage, "Ring", -150f, 0f, 160f, 160f);
        CdyUi.Plate(ring, CdyWidgets.PlateSprite(), CdyPalette.Blossom, CdyWidgets.ChipRadius);
        RectTransform hole = CdyUi.Stretch(ring, "Hole", 10f, 10f, 10f, 10f);
        CdyUi.Plate(hole, CdyWidgets.PlateSprite(), CdyPalette.Surface, CdyWidgets.ChipRadius);
        this.Cell(-150f, 0f, 0, 0.26f);
        this.Cell(10f, 0f, 2, 0.26f);
        RectTransform arrow = CdyUi.Local(this._stage, "Swap", -70f, -130f, 220f, 16f);
        CdyUi.Plate(arrow, CdyWidgets.PlateSprite(), CdyPalette.Orchid, 8f);
        RectTransform caption = CdyUi.Local(this._stage, "StageNote", 0f, 190f, 880f, 60f);
        CdyArt art = CdyArt.Instance;
        CdyUi.Label(caption, art == null ? null : art.Font, "ONE TAP PICKS, THE NEXT TAP TRADES",
            CdyConfig.BodySize, CdyPalette.Muted);
    }

    private void DrawLineStep()
    {
        for (int i = 0; i < 3; i++)
        {
            this.Cell(-150f + 150f * i, -60f, 1, 0.4f);
        }

        RectTransform glow = CdyUi.Local(this._stage, "Glow", 0f, -60f, 470f, 150f);
        CdyUi.Plate(glow, CdyWidgets.PlateSprite(), CdyPalette.WithAlpha(CdyPalette.Blossom, 0.3f), 28f);
        for (int i = 0; i < 3; i++)
        {
            this.Cell(-150f + 150f * i, 110f, 3 + (i % 2), 0.22f);
        }

        RectTransform caption = CdyUi.Local(this._stage, "StageNote", 0f, 230f, 880f, 60f);
        CdyArt art = CdyArt.Instance;
        CdyUi.Label(caption, art == null ? null : art.Font, "WHAT FALLS IN CAN POP AGAIN",
            CdyConfig.BodySize, CdyPalette.Muted);
    }

    private void DrawSyrupStep()
    {
        this.Cell(-150f, -40f, 4, 0.26f);
        this.Cell(10f, -40f, 4, 0.26f);
        this.Cell(170f, -40f, 4, 0.26f);
        RectTransform sticky = CdyUi.Local(this._stage, "Sticky", 10f, -40f, 150f, 150f);
        CdyUi.Plate(sticky, CdyWidgets.PlateSprite(),
            CdyPalette.WithAlpha(CdyPalette.Syrup, 0.82f), CdyWidgets.ChipRadius);
        RectTransform after = CdyUi.Local(this._stage, "After", 10f, 150f, 150f, 150f);
        CdyUi.Plate(after, CdyWidgets.PlateSprite(),
            CdyPalette.WithAlpha(CdyPalette.Syrup, 0.4f), CdyWidgets.ChipRadius);
        RectTransform caption = CdyUi.Local(this._stage, "StageNote", 0f, 250f, 880f, 60f);
        CdyArt art = CdyArt.Instance;
        CdyUi.Label(caption, art == null ? null : art.Font, "TWO LAYERS TAKE TWO POPS",
            CdyConfig.BodySize, CdyPalette.Muted);
    }

    private void DrawRecipeStep()
    {
        CdyArt art = CdyArt.Instance;
        for (int i = 0; i < 3; i++)
        {
            RectTransform chip = CdyUi.Local(this._stage, "Chip" + i.ToString(), -250f + 250f * i, -130f, 220f, 110f);
            CdyUi.Plate(chip, CdyWidgets.PlateSprite(),
                CdyPalette.WithAlpha(CdyPalette.Drop(i), 0.22f), CdyWidgets.ChipRadius);
            RectTransform badge = CdyUi.Local(chip, "Badge", -60f, 0f, 70f, 70f);
            CdyWidgets.DrawShape(badge, i, 70f, CdyPalette.Drop(i));
            RectTransform count = CdyUi.Local(chip, "Count", 36f, 0f, 120f, 56f);
            CdyUi.Label(count, art == null ? null : art.Font, i == 2 ? "9 / 9" : "4 / 9",
                CdyConfig.BodySize, CdyPalette.DropWords(i));
        }

        RectTransform bar = CdyUi.Local(this._stage, "Meter", 0f, 40f, 760f, 52f);
        CdyWidgets.SetBar(CdyWidgets.Bar(bar, CdyPalette.Blossom), 1f);
        RectTransform caption = CdyUi.Local(this._stage, "StageNote", 0f, 150f, 880f, 60f);
        CdyUi.Label(caption, art == null ? null : art.Font, "A FULL METER SPENDS AS A SUGAR BURST",
            CdyConfig.BodySize, CdyPalette.Muted);
        RectTransform moves = CdyUi.Local(this._stage, "Moves", 0f, 230f, 880f, 60f);
        CdyUi.Label(moves, art == null ? null : art.Font, "EVERY ACCEPTED TRADE COSTS ONE SWAP",
            CdyConfig.BodySize, CdyPalette.Muted);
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

    // -- handlers -----------------------------------------------------------

    private void HandleNext()
    {
        if (this._step >= Titles.Length - 1)
        {
            this.HandleMenu();
            return;
        }

        this._step = this._step + 1;
        this.Refresh();
    }

    private void HandlePrev()
    {
        if (this._step <= 0)
        {
            return;
        }

        this._step = this._step - 1;
        this.Refresh();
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
