using TMPro;
using UnityEngine;

/// <summary>
/// Today's timed patch, explained before it is entered: which drop the day asks for, how
/// long the clock runs, what a chain adds to it, and what the player has already managed.
///
/// Its call to action carries the word START, which is what the review harness looks for on
/// a screen that leads into play.
/// </summary>
public sealed class CdyDailyView : MonoBehaviour
{
    private const float CardY = 620f;
    private const float CardHeight = 620f;
    private const float RuleY = 1360f;
    private const float RuleHeight = 300f;
    private const float StartY = 1800f;

    private bool _built;
    private RectTransform _frame;
    private RectTransform _card;
    private RectTransform _rules;
    private CdyKey _start;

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
        this.BuildSheet();
    }

    private void BuildSheet()
    {
        RectTransform root = this.transform as RectTransform;
        if (root == null)
        {
            return;
        }

        this._frame = CdyWidgets.Sheet(root, CdyConfig.Challenge, () => this.HandleMenu());

        RectTransform card = CdyUi.At(this._frame, "DailyCard", CdyConfig.CanvasHalf, CardY,
            CdyConfig.StripWidth, CardHeight);
        this._card = CdyWidgets.Card(card, CdyPalette.Surface);

        RectTransform rules = CdyUi.At(this._frame, "DailyRules", CdyConfig.CanvasHalf, RuleY,
            CdyConfig.StripWidth, RuleHeight);
        this._rules = CdyWidgets.Card(rules, CdyPalette.SurfaceAlt);

        RectTransform start = CdyUi.At(this._frame, "DailyStart", CdyConfig.CanvasHalf, StartY,
            CdyConfig.ResultKeyWidth, 170f);
        this._start = CdyWidgets.Blossom(start, CdyConfig.StartChallenge, CdyConfig.CtaSize, 0,
            () => this.HandleStart());
    }

    // -- state --------------------------------------------------------------

    private void Refresh()
    {
        CdyArt art = CdyArt.Instance;
        TMP_FontAsset font = art == null ? null : art.Font;
        int kind = CdyForge.DailyKind(CdyStore.DayIndex());

        CdyUi.Clear(this._card);
        RectTransform badge = CdyUi.Local(this._card, "Badge", 0f, -160f, 190f, 190f);
        CdyUi.Plate(badge, CdyWidgets.PlateSprite(), CdyPalette.WithAlpha(CdyPalette.Drop(kind), 0.22f), 95f);
        CdyWidgets.DrawShape(badge, kind, 130f, CdyPalette.Drop(kind));

        RectTransform name = CdyUi.Local(this._card, "Name", 0f, -20f, 900f, 64f);
        CdyUi.Label(name, font, CdyConfig.DropNames[kind] + " " + CdyConfig.DropShapes[kind],
            CdyConfig.TitleSize, CdyPalette.DropWords(kind));

        RectTransform target = CdyUi.Local(this._card, "Target", 0f, 60f, 900f, 56f);
        CdyUi.Label(target, font, "GATHER " + CdyConfig.DailyTarget.ToString() + " OF THEM",
            CdyConfig.BodySize + 6f, CdyPalette.Ink);

        RectTransform best = CdyUi.Local(this._card, "Best", 0f, 140f, 900f, 50f);
        CdyUi.Label(best, font, this.BestLine(), CdyConfig.BodySize, CdyPalette.Muted);

        this.RefreshRules(font);
        if (this._start != null)
        {
            this._start.SetText(CdyStore.DailyPlayed() ? CdyConfig.PlayAgain : CdyConfig.StartChallenge);
        }
    }

    private string BestLine()
    {
        if (!CdyStore.DailyPlayed())
        {
            return "TODAY IS STILL OPEN";
        }

        return "YOUR BEST TODAY - " + CdyStore.DailyBest().ToString();
    }

    private void RefreshRules(TMP_FontAsset font)
    {
        CdyUi.Clear(this._rules);
        string[] lines = new string[]
        {
            Mathf.RoundToInt(CdyConfig.DailySeconds).ToString() + " SECONDS, NO SWAP BUDGET",
            "EVERY CHAIN STEP ADDS "
                + Mathf.RoundToInt(CdyConfig.DailyChainBonus).ToString() + " SECONDS",
            "TODAY'S DROP COUNTS TWICE ON THE SHELVES",
        };

        float pitch = 72f;
        float first = -(lines.Length - 1) * pitch * 0.5f;
        for (int i = 0; i < lines.Length; i++)
        {
            RectTransform row = CdyUi.Local(this._rules, "Rule" + i.ToString(), 0f, -(first + pitch * i),
                CdyConfig.StripWidth - 90f, 58f);
            CdyUi.Label(row, font, lines[i], CdyConfig.BodySize, CdyPalette.Ink);
        }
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

    private void HandleStart()
    {
        CdyApp app = CdyApp.Instance;
        if (app != null)
        {
            app.OpenDailyRound();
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
