using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// How a round ended, in this game's own words: a finished recipe, an empty budget or a
/// clock that ran out.
///
/// It only READS what the app banked when the round closed. The round is recorded once, by
/// the app, so a card that is rebuilt - and this one is rebuilt every time it is shown -
/// can never pay its stars or open its next patch twice.
///
/// It always offers a replay, and that key always carries the word AGAIN.
/// </summary>
public sealed class CdyResultView : MonoBehaviour
{
    private bool _built;
    private RectTransform _frame;
    private TextMeshProUGUI _header;
    private TextMeshProUGUI _sub;
    private RectTransform[] _stars;
    private TextMeshProUGUI _leftover;
    private TextMeshProUGUI _chain;
    private TextMeshProUGUI _gathered;
    private RectTransform _detail;
    private CdyKey _primary;
    private CdyKey _secondary;

    private void OnEnable()
    {
        this.EnsureBuilt();
        this.Refresh();
        this.PlayIntro();
    }

    private void EnsureBuilt()
    {
        if (this._built)
        {
            return;
        }

        this._built = true;
        this.BuildCard();
    }

    private void BuildCard()
    {
        RectTransform root = this.transform as RectTransform;
        CdyArt art = CdyArt.Instance;
        if (root == null || art == null)
        {
            return;
        }

        RectTransform back = CdyUi.Stretch(root, "ResultBackdrop", 0f, 0f, 0f, 0f);
        CdyUi.Backdrop(back, art.BgGame, Color.white);
        RectTransform wash = CdyUi.Stretch(root, "ResultWash", 0f, 0f, 0f, 0f);
        CdyUi.Fill(wash, CdyPalette.WithAlpha(CdyPalette.SurfaceDeep, 0.78f));

        this._frame = CdyUi.Frame(root);
        TMP_FontAsset font = art.Font;

        RectTransform header = CdyUi.At(this._frame, "ResultHeader", CdyConfig.CanvasHalf,
            CdyConfig.ResultHeaderY, 960f, 110f);
        this._header = CdyUi.Label(header, font, "", CdyConfig.HeroSize, CdyPalette.Ink);

        RectTransform sub = CdyUi.At(this._frame, "ResultSub", CdyConfig.CanvasHalf,
            CdyConfig.ResultSubY, 960f, 64f);
        this._sub = CdyUi.Label(sub, font, "", CdyConfig.BodySize + 6f, CdyPalette.Muted);

        RectTransform starRow = CdyUi.At(this._frame, "StarRow", CdyConfig.CanvasHalf,
            CdyConfig.ResultStarY, 520f, CdyConfig.ResultStarSize);
        this._stars = CdyWidgets.Stars(starRow, 3, CdyConfig.ResultStarSize, 40f);

        this.BuildStats(this._frame);

        RectTransform detail = CdyUi.At(this._frame, "ResultDetail", CdyConfig.CanvasHalf,
            CdyConfig.ResultDetailY, CdyConfig.StripWidth, CdyConfig.ResultDetailHeight);
        this._detail = CdyWidgets.Card(detail, CdyPalette.Surface);

        RectTransform primary = CdyUi.At(this._frame, "ResultPrimary", CdyConfig.CanvasHalf,
            CdyConfig.ResultKeyOneY, CdyConfig.ResultKeyWidth, 170f);
        this._primary = CdyWidgets.Blossom(primary, CdyConfig.PlayAgain, CdyConfig.CtaSize, 0,
            () => this.HandlePrimary());

        RectTransform secondary = CdyUi.At(this._frame, "ResultSecondary", CdyConfig.CanvasHalf,
            CdyConfig.ResultKeyTwoY, CdyConfig.ResultKeyWidth, 150f);
        this._secondary = CdyWidgets.Sugar(secondary, CdyConfig.PlayAgain, CdyConfig.CtaSize - 8f, 0,
            () => this.HandleSecondary());

        RectTransform menu = CdyUi.At(this._frame, "ResultMenu", CdyConfig.CanvasHalf,
            CdyConfig.ResultKeyThreeY, CdyConfig.ResultKeyWidth, 150f);
        CdyWidgets.Sugar(menu, CdyConfig.Menu, CdyConfig.CtaSize - 8f, 0, () => this.HandleMenu());
    }

    private void BuildStats(RectTransform frame)
    {
        RectTransform first = CdyUi.At(frame, "ResultLeftover", 190f, CdyConfig.ResultStatY, 300f, 160f);
        this._leftover = CdyWidgets.StatCard(first, "LEFTOVER", "0", CdyPalette.DropWords(1));

        RectTransform second = CdyUi.At(frame, "ResultChain", CdyConfig.CanvasHalf,
            CdyConfig.ResultStatY, 300f, 160f);
        this._chain = CdyWidgets.StatCard(second, CdyConfig.Chain, "x1.00", CdyPalette.DropWords(2));

        RectTransform third = CdyUi.At(frame, "ResultGathered", 890f, CdyConfig.ResultStatY, 300f, 160f);
        this._gathered = CdyWidgets.StatCard(third, "DROPS", "0", CdyPalette.DropWords(4));
    }

    // -- state --------------------------------------------------------------

    private void Refresh()
    {
        CdyApp app = CdyApp.Instance;
        if (app == null)
        {
            return;
        }

        CdyText.SetText(this._header, this.Headline(app));
        CdyText.SetColour(this._header, app.LastWon ? CdyPalette.DropWords(3) : CdyPalette.DropWords(0));
        CdyText.SetText(this._sub, this.Subline(app));
        CdyWidgets.PaintStars(this._stars, app.LastStars);
        CdyText.SetText(this._leftover, app.LastLeftover.ToString());
        CdyText.SetText(this._chain, CdyConfig.Multiplier(100 + (app.LastChain < 1 ? 0 : app.LastChain - 1) * 50));
        CdyText.SetText(this._gathered, CdyConfig.Grouped(app.LastGatheredTotal));
        this.BuildDetail(app);
        this.PaintKeys(app);
    }

    private string Headline(CdyApp app)
    {
        if (app.LastWon)
        {
            return CdyConfig.WinHeader;
        }

        return app.LastDaily ? CdyConfig.TimeUpHeader : CdyConfig.LoseHeader;
    }

    private string Subline(CdyApp app)
    {
        if (app.LastWon)
        {
            return app.LastRecipe + " BAKED";
        }

        if (app.LastShortfall.Length > 0)
        {
            return "THE SYRUP HELD ON - " + app.LastShortfall;
        }

        return "THE SYRUP HELD ON";
    }

    private void BuildDetail(CdyApp app)
    {
        CdyArt art = CdyArt.Instance;
        CdyUi.Clear(this._detail);
        TMP_FontAsset font = art == null ? null : art.Font;
        string[] lines = this.DetailLines(app);
        float pitch = 66f;
        float first = -(lines.Length - 1) * pitch * 0.5f;
        for (int i = 0; i < lines.Length; i++)
        {
            RectTransform row = CdyUi.Local(this._detail, "Line" + i.ToString(), 0f, -(first + pitch * i),
                CdyConfig.StripWidth - 90f, 56f);
            CdyUi.Label(row, font, lines[i], CdyConfig.BodySize, CdyPalette.Ink);
        }
    }

    private string[] DetailLines(CdyApp app)
    {
        if (app.LastDaily)
        {
            return new string[]
            {
                CdyConfig.Challenge + " BEST " + CdyStore.DailyBest().ToString(),
                "SUGAR BURSTS SPENT " + app.LastBursts.ToString(),
                "SYRUP LAYERS LIFTED " + app.LastSyrup.ToString(),
            };
        }

        if (app.LastWon)
        {
            return new string[]
            {
                "LEFTOVER FIZZ - " + app.LastLeftover.ToString() + " SWAPS TURNED INTO STARS",
                "SYRUP LAYERS LIFTED " + app.LastSyrup.ToString(),
                CdyConfig.LocationOfLabel(app.LastStage) + " - "
                    + CdyConfig.OutOf(CdyStore.StarsInLocation(CdyConfig.LocationOf(app.LastStage)),
                        CdyConfig.PatchesPerLocation * 3),
            };
        }

        return new string[]
        {
            "STILL SHORT - " + app.LastShortfall,
            "SYRUP LAYERS LIFTED " + app.LastSyrup.ToString(),
            "A NEW BED IS DEALT EVERY TRY",
        };
    }

    /// <summary>
    /// The primary key moves the player ON after a clear and gives them another go after a
    /// loss; the second key is always the replay, so the word AGAIN is on this screen no
    /// matter how the round ended.
    /// </summary>
    private void PaintKeys(CdyApp app)
    {
        bool forward = app.LastWon && !app.LastDaily && app.LastStage < CdyConfig.StageCount;
        if (this._primary != null)
        {
            this._primary.SetText(forward ? CdyConfig.NextPatch : CdyConfig.PlayAgain);
        }

        if (this._secondary != null)
        {
            this._secondary.SetText(CdyConfig.PlayAgain);
            this._secondary.SetActive(forward);
        }
    }

    private void PlayIntro()
    {
        this.StartCoroutine(CdyUi.FadeIn(CdyUi.Group(this.gameObject), CdyStore.Motion(CdyConfig.FadeSeconds)));
        this.StartCoroutine(CdyUi.Punch(this._frame, 0.03f, CdyStore.Motion(CdyConfig.PunchSeconds)));
    }

    // -- handlers -----------------------------------------------------------

    private void HandlePrimary()
    {
        CdyApp app = CdyApp.Instance;
        if (app == null)
        {
            return;
        }

        if (app.LastDaily)
        {
            app.OpenDailyRound();
            return;
        }

        app.OpenStage(app.NextStage);
    }

    private void HandleSecondary()
    {
        CdyApp app = CdyApp.Instance;
        if (app == null)
        {
            return;
        }

        if (app.LastDaily)
        {
            app.OpenDailyRound();
            return;
        }

        app.OpenStage(app.LastStage);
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
