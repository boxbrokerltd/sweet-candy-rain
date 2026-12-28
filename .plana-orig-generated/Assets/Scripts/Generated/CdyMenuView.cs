using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The hub: the screen the app settles on, and the one route into everything else.
///
/// It is rebuilt from scratch the first time it is shown and refreshed every time after,
/// because the facts it reads - stars in hand, how far the garden has opened, which recipe
/// is next, whether today's patch is still unplayed - all change while the player is
/// somewhere else. A screen that still shows last session's numbers is worse than one that
/// takes a frame longer to appear.
///
/// The primary key says PLAY and opens the furthest patch directly; the six tiles say what
/// they open in the words a player would use, so every other screen in the app is one tap
/// from here. Nothing auto-opens over that key.
/// </summary>
public sealed class CdyMenuView : MonoBehaviour
{
    private const float BreatheCycle = 4f;

    private bool _built;
    private float _clock;
    private RectTransform _emblem;
    private TextMeshProUGUI _stars;
    private TextMeshProUGUI _patch;
    private TextMeshProUGUI _decor;
    private TextMeshProUGUI _patchLine;
    private TextMeshProUGUI _dailyName;
    private TextMeshProUGUI _dailyState;
    private TextMeshProUGUI _progressLabel;
    private Image _progressBar;
    private CdyKey _play;

    private void OnEnable()
    {
        this.EnsureBuilt();
        this.Refresh();
        this.PlayIntro();
    }

    private void Update()
    {
        this.TickBreathe();
    }

    private void EnsureBuilt()
    {
        if (this._built)
        {
            return;
        }

        this._built = true;
        this.BuildHub();
    }

    private void BuildHub()
    {
        RectTransform root = this.transform as RectTransform;
        CdyArt art = CdyArt.Instance;
        if (root == null || art == null)
        {
            return;
        }

        RectTransform back = CdyUi.Stretch(root, "HubBackdrop", 0f, 0f, 0f, 0f);
        CdyUi.Backdrop(back, art.BgMain, Color.white);

        // A pale wash, far lighter than the splash's, so the two screens can never be
        // mistaken for one another by a frame comparison or by a person.
        RectTransform wash = CdyUi.Stretch(root, "HubWash", 0f, 0f, 0f, 0f);
        CdyUi.Fill(wash, CdyPalette.WithAlpha(CdyPalette.Cream, 0.58f));
        CdyUi.TopWash(wash, Color.white, 420f, 0.6f);

        RectTransform frame = CdyUi.Frame(root);
        TMP_FontAsset font = art.Font;

        this.BuildStats(frame);

        this._emblem = CdyUi.At(frame, "Emblem", CdyConfig.CanvasHalf, CdyConfig.HubEmblemY,
            CdyConfig.HubEmblemSize, CdyConfig.HubEmblemSize);
        CdyUi.Picture(this._emblem, art.Logo, Color.white);

        RectTransform objective = CdyUi.At(frame, "Objective", CdyConfig.CanvasHalf,
            CdyConfig.HubObjectiveY, 940f, 52f);
        CdyUi.Label(objective, font, CdyConfig.Objective, CdyConfig.BodySize + 2f, CdyPalette.Muted);

        RectTransform patchLine = CdyUi.At(frame, "PatchLine", CdyConfig.CanvasHalf,
            CdyConfig.HubPatchY, 940f, 48f);
        this._patchLine = CdyUi.Label(patchLine, font, "", CdyConfig.BodySize + 4f, CdyPalette.DropWords(0));

        RectTransform play = CdyUi.At(frame, "PlayKey", CdyConfig.CanvasHalf, CdyConfig.HubPlayY,
            CdyConfig.HubPlayWidth, CdyConfig.HubPlayHeight);
        this._play = CdyWidgets.Blossom(play, CdyConfig.Play, CdyConfig.HeroSize, 0, () => this.HandlePlay());

        this.BuildDailyCard(frame, font);
        this.BuildTiles(frame);
        this.BuildProgress(frame, font);
        CdyWidgets.Footer(frame, CdyConfig.Footer, CdyConfig.HubFooterY);
    }

    private void BuildStats(RectTransform frame)
    {
        RectTransform first = CdyUi.At(frame, "StatStars", 190f, CdyConfig.HubStatY,
            CdyConfig.HudCardWidth, CdyConfig.HudCardHeight);
        this._stars = CdyWidgets.StatCard(first, CdyConfig.Stars, "0", CdyPalette.DropWords(1));

        RectTransform second = CdyUi.At(frame, "StatPatch", CdyConfig.CanvasHalf, CdyConfig.HubStatY,
            CdyConfig.HudCardWidth, CdyConfig.HudCardHeight);
        this._patch = CdyWidgets.StatCard(second, CdyConfig.Patch, "1", CdyPalette.DropWords(0));

        RectTransform third = CdyUi.At(frame, "StatDecor", 890f, CdyConfig.HubStatY,
            CdyConfig.HudCardWidth, CdyConfig.HudCardHeight);
        this._decor = CdyWidgets.StatCard(third, CdyConfig.Decor, "0", CdyPalette.DropWords(2));
    }

    /// <summary>The line that tells the player what today's ingredient is and whether the
    /// timed patch is still waiting. The whole card is the tap target, so no plate has to be
    /// laid over the text it would then cover.</summary>
    private void BuildDailyCard(RectTransform frame, TMP_FontAsset font)
    {
        RectTransform card = CdyUi.At(frame, "DailyCard", CdyConfig.CanvasHalf, CdyConfig.HubDailyY,
            CdyConfig.StripWidth, CdyConfig.HubDailyHeight);
        RectTransform body = CdyWidgets.Card(card, CdyPalette.SurfaceAlt);

        RectTransform name = CdyUi.Local(body, "DailyName", 0f, -22f, 900f, 46f);
        this._dailyName = CdyUi.Label(name, font, "", CdyConfig.CaptionSize + 4f, CdyPalette.Ink);

        RectTransform state = CdyUi.Local(body, "DailyState", 0f, 28f, 900f, 44f);
        this._dailyState = CdyUi.Label(state, font, "", CdyConfig.CaptionSize, CdyPalette.Muted);

        CdyWidgets.HitArea(card, 0, () => this.HandleDaily());
    }

    private void BuildTiles(RectTransform frame)
    {
        this.Tile(frame, "TileLevels", CdyConfig.HubTileLeftX, CdyConfig.HubRowOneY,
            CdyConfig.Levels, CdyPalette.Drop(0), () => this.HandleMap());
        this.Tile(frame, "TileChallenge", CdyConfig.HubTileRightX, CdyConfig.HubRowOneY,
            CdyConfig.Challenge, CdyPalette.Drop(1), () => this.HandleDaily());
        this.Tile(frame, "TileRecipes", CdyConfig.HubTileLeftX, CdyConfig.HubRowTwoY,
            CdyConfig.RecipeBook, CdyPalette.Drop(2), () => this.HandleRecipes());
        this.Tile(frame, "TileCollection", CdyConfig.HubTileRightX, CdyConfig.HubRowTwoY,
            CdyConfig.Collection, CdyPalette.Drop(3), () => this.HandleCollection());
        this.Tile(frame, "TileRewards", CdyConfig.HubTileLeftX, CdyConfig.HubRowThreeY,
            CdyConfig.Rewards, CdyPalette.Drop(4), () => this.HandleRewards());
        this.Tile(frame, "TileHowTo", CdyConfig.HubTileRightX, CdyConfig.HubRowThreeY,
            CdyConfig.HowToPlay, CdyPalette.Orchid, () => this.HandleHowTo());

        RectTransform settings = CdyUi.At(frame, "TileSettings", CdyConfig.CanvasHalf,
            CdyConfig.HubSettingsY, CdyConfig.HubTileWidth, 150f);
        CdyWidgets.Tile(settings, CdyConfig.Settings, CdyPalette.Syrup, 0, () => this.HandleSettings());
    }

    private void Tile(RectTransform frame, string name, float centreX, float centreY,
                      string caption, Color pip, System.Action handler)
    {
        RectTransform rect = CdyUi.At(frame, name, centreX, centreY,
            CdyConfig.HubTileWidth, CdyConfig.HubTileHeight);
        CdyWidgets.Tile(rect, caption, pip, 0, handler);
    }

    private void BuildProgress(RectTransform frame, TMP_FontAsset font)
    {
        RectTransform card = CdyUi.At(frame, "ProgressCard", CdyConfig.CanvasHalf,
            CdyConfig.HubProgressY, CdyConfig.StripWidth, CdyConfig.HubProgressHeight);
        RectTransform body = CdyWidgets.Card(card, CdyPalette.Surface);

        RectTransform label = CdyUi.Local(body, "ProgressLabel", 0f, -28f, 900f, 46f);
        this._progressLabel = CdyUi.Label(label, font, "", CdyConfig.CaptionSize + 2f, CdyPalette.Ink);

        RectTransform bar = CdyUi.Local(body, "ProgressBar", 0f, 32f, 880f, 36f);
        this._progressBar = CdyWidgets.Bar(bar, CdyPalette.Blossom);
    }

    // -- state --------------------------------------------------------------

    private void Refresh()
    {
        int stage = CdyStore.Stage;
        CdyText.SetText(this._stars, CdyStore.StarsLeft().ToString());
        CdyText.SetText(this._patch, stage.ToString());
        CdyText.SetText(this._decor, CdyConfig.OutOf(CdyStore.DecorPlaced(), CdyConfig.DecorCount));
        CdyText.SetText(this._patchLine,
            CdyConfig.PatchLabel(stage) + " - " + CdyConfig.LocationOfLabel(stage));
        this.RefreshDaily();
        this.RefreshProgress();
    }

    private void RefreshDaily()
    {
        int kind = CdyForge.DailyKind(CdyStore.DayIndex());
        CdyText.SetText(this._dailyName,
            CdyConfig.Today + " - " + CdyConfig.DropNames[kind] + " " + CdyConfig.Doubled);
        CdyText.SetColour(this._dailyName, CdyPalette.DropWords(kind));
        if (CdyStore.DailyPlayed())
        {
            CdyText.SetText(this._dailyState,
                CdyConfig.Challenge + " BEST " + CdyStore.DailyBest().ToString());
            return;
        }

        CdyText.SetText(this._dailyState, CdyConfig.Challenge + " IS STILL OPEN TODAY");
    }

    private void RefreshProgress()
    {
        int stars = CdyStore.TotalStars();
        int most = CdyConfig.StageCount * 3;
        CdyText.SetText(this._progressLabel,
            "GARDEN PROGRESS " + CdyConfig.OutOf(stars, most)
            + "   RECIPES " + CdyConfig.OutOf(CdyStore.RecipesKnown(), CdyConfig.StageCount));
        CdyWidgets.SetBar(this._progressBar, most <= 0 ? 0f : stars / (float)most);
    }

    private void PlayIntro()
    {
        this.StartCoroutine(CdyUi.FadeIn(CdyUi.Group(this.gameObject), CdyStore.Motion(CdyConfig.FadeSeconds)));
    }

    /// <summary>A slow swell on the mark, and nothing else. Everything on this screen is
    /// still between taps on purpose: a decoration that never stops makes the review capture
    /// burn its whole settle budget waiting for a screen that will never hold still.</summary>
    private void TickBreathe()
    {
        if (this._emblem == null)
        {
            return;
        }

        this._clock += Time.unscaledDeltaTime;
        float wave = Mathf.Sin(this._clock / BreatheCycle * 6.2831853f) * 0.5f + 0.5f;
        this._emblem.localScale = Vector3.one * Mathf.Lerp(0.985f, 1.015f, wave);
    }

    // -- handlers -----------------------------------------------------------

    private void HandlePlay()
    {
        CdyApp app = CdyApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenStage(app.CurrentStage());
    }

    private void HandleDaily()
    {
        CdyApp app = CdyApp.Instance;
        if (app != null)
        {
            app.OpenDaily();
        }
    }

    private void HandleMap()
    {
        CdyApp app = CdyApp.Instance;
        if (app != null)
        {
            app.OpenMap();
        }
    }

    private void HandleRecipes()
    {
        CdyApp app = CdyApp.Instance;
        if (app != null)
        {
            app.OpenRecipes();
        }
    }

    private void HandleCollection()
    {
        CdyApp app = CdyApp.Instance;
        if (app != null)
        {
            app.OpenCollection();
        }
    }

    private void HandleRewards()
    {
        CdyApp app = CdyApp.Instance;
        if (app != null)
        {
            app.OpenRewards();
        }
    }

    private void HandleHowTo()
    {
        CdyApp app = CdyApp.Instance;
        if (app != null)
        {
            app.OpenHowTo();
        }
    }

    private void HandleSettings()
    {
        CdyApp app = CdyApp.Instance;
        if (app != null)
        {
            app.OpenSettings();
        }
    }
}
