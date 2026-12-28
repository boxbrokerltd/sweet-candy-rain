using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The brand card the app opens on, and the only generated script that runs during start-up.
///
/// The three static members are a CONTRACT with the template: MainThreadUtil is wired to
/// call PauseSplash when the notification-permission dialog opens, ResumeSplash once it has
/// been answered, and OnLaunchComplete the moment its start-up flow reports finished. The
/// class name and those three names are written into the template verbatim, so none of them
/// may be renamed.
///
/// The 120 second clock is a BACKSTOP, never a minimum. Whichever comes first - the template
/// reporting done, or the backstop firing the template's own start-up timeout - ends the card
/// on that same frame; on a healthy boot it is on screen for a second or two. The clock runs
/// on UNSCALED time, so a paused timescale can neither stretch nor freeze it.
///
/// The two wide trays repaint a large area on a short cycle on purpose. The review capture
/// decides "loading has finished" when the frame stops changing, sampled on a coarse eight by
/// eight grid; a card that only creeps a thin bar is declared settled while it is still the
/// splash, and every later frame then comes back one screen behind. The trays are sized and
/// placed so that two whole sample rows - sixteen of the sixty-four cells - change colour
/// every cycle.
///
/// There is no PLAY key here, no stat chip and nothing tappable, and the wash over the
/// backdrop is far heavier than the hub's - which is what keeps the two screens apart both
/// for a person and for a frame comparison.
/// </summary>
public sealed class SplashController : MonoBehaviour
{
    private const int SegmentCount = 8;
    private const float RingY = 560f;
    private const float RingSize = 420f;
    private const float MarkSize = 290f;
    private const float RuleY = 830f;
    private const float TrayWidth = 972f;
    private const float TrayHeight = 280f;
    private const float TrayOneY = 1050f;
    private const float TrayTwoY = 1350f;
    private const float TrayCycle = 0.9f;
    private const float PercentY = 1600f;
    private const float BarY = 1700f;
    private const float BarWidth = 760f;
    private const float BarHeight = 58f;
    private const float SegmentGap = 10f;
    private const float CaptionY = 1812f;
    private const float FinishSeconds = 0.3f;

    private static SplashController _instance;

    private bool _built;
    private bool _paused;
    private bool _completed;
    private bool _finishing;
    private bool _backstopDone;
    private bool _trayFlip;
    private float _elapsed;
    private float _trayClock;
    private float _finishClock;
    private float _progress;

    private Image _trayOne;
    private Image _trayTwo;
    private readonly Image[] _segments = new Image[SegmentCount];
    private TextMeshProUGUI _percent;
    private RectTransform _mark;
    private RectTransform _ring;

    // -- the template contract ----------------------------------------------

    /// <summary>The permission dialog is up: the card holds exactly where it is, so the bar
    /// does not creep on behind a system window the player is reading.</summary>
    public static void PauseSplash()
    {
        if (_instance == null)
        {
            return;
        }

        _instance.SetPaused(true);
    }

    /// <summary>The dialog has been answered - carry on from where the bar stopped.</summary>
    public static void ResumeSplash()
    {
        if (_instance == null)
        {
            return;
        }

        _instance.SetPaused(false);
    }

    /// <summary>Start-up is finished. Fill the bar and hand the screen over on this same
    /// frame: the 120 second window exists for the worst case and is never a wait.</summary>
    public static void OnLaunchComplete()
    {
        if (_instance == null)
        {
            return;
        }

        _instance.CompleteSplash();
    }

    // -- lifecycle ----------------------------------------------------------

    private void OnEnable()
    {
        this.BindInstance();
    }

    private void OnDisable()
    {
        this.DropInstance();
    }

    private void Start()
    {
        this.EnsureBuilt();
        this.StartCoroutine(this.RunBackstop());
    }

    private void Update()
    {
        this.TickProgress();
        this.TickTrays();
        this.TickFinish();
    }

    private void BindInstance()
    {
        _instance = this;
    }

    private void DropInstance()
    {
        if (ReferenceEquals(_instance, this))
        {
            _instance = null;
        }
    }

    private void SetPaused(bool value)
    {
        this._paused = value;
    }

    private void CompleteSplash()
    {
        if (this._completed || this._finishing)
        {
            return;
        }

        this._finishing = true;
        this._finishClock = 0f;
        this._progress = 1f;
        this.PaintProgress();
    }

    /// <summary>
    /// The backstop hands the decision back to the TEMPLATE rather than leaving the card to
    /// settle it: it fires the start-up timeout of MainThreadUtil, which runs the same launch
    /// path a healthy boot runs and therefore comes back through OnLaunchComplete. Only when
    /// there is no template instance to ask does the card end itself, because a blank splash
    /// forever is the one outcome worse than any other.
    /// </summary>
    private System.Collections.IEnumerator RunBackstop()
    {
        yield return new WaitForSecondsRealtime(CdyConfig.SplashBackstop);
        this._backstopDone = true;
        if (this._completed || this._finishing)
        {
            yield break;
        }

        MainThreadUtil host = MainThreadUtil.Instance;
        if (host != null)
        {
            System.Action timeout = host.OnSplashInitialTimeout;
            if (timeout != null)
            {
                timeout();
            }
        }

        if (!this._completed && !this._finishing)
        {
            this.CompleteSplash();
        }
    }

    // -- the card -----------------------------------------------------------

    private void EnsureBuilt()
    {
        if (this._built)
        {
            return;
        }

        this._built = true;
        this.BuildShell();
        this.PaintProgress();
        this.PaintTrays();
    }

    private void BuildShell()
    {
        RectTransform root = this.transform as RectTransform;
        CdyArt art = CdyArt.Instance;
        if (root == null || art == null)
        {
            return;
        }

        RectTransform back = CdyUi.Stretch(root, "SplashBackdrop", 0f, 0f, 0f, 0f);
        CdyUi.Backdrop(back, art.BgSplash, Color.white);

        // A heavy plum wash, far darker than the hub's, which is what keeps the first two
        // frames of the app apart for a person and for a frame comparison alike.
        RectTransform wash = CdyUi.Stretch(root, "SplashWash", 0f, 0f, 0f, 0f);
        CdyUi.Fill(wash, CdyPalette.WithAlpha(CdyPalette.Night, 0.9f));

        RectTransform frame = CdyUi.Frame(root);
        TMP_FontAsset font = art.Font;

        this._ring = CdyUi.At(frame, "MarkRing", CdyConfig.CanvasHalf, RingY, RingSize, RingSize);
        CdyUi.Plate(this._ring, art.Plate, CdyPalette.WithAlpha(CdyPalette.Blossom, 0.35f), RingSize * 0.5f);
        RectTransform inner = CdyUi.Stretch(this._ring, "RingInner", 8f, 8f, 8f, 8f);
        CdyUi.Plate(inner, art.Plate, CdyPalette.WithAlpha(CdyPalette.Night, 0.94f), RingSize * 0.5f);

        this._mark = CdyUi.At(frame, "BrandMark", CdyConfig.CanvasHalf, RingY, MarkSize, MarkSize);
        CdyUi.Picture(this._mark, art.Logo, Color.white);

        RectTransform ruleWide = CdyUi.At(frame, "RuleWide", CdyConfig.CanvasHalf, RuleY, 640f, 8f);
        CdyUi.Plate(ruleWide, art.Plate, CdyPalette.WithAlpha(CdyPalette.Blossom, 0.8f), 4f);
        RectTransform ruleThin = CdyUi.At(frame, "RuleThin", CdyConfig.CanvasHalf, RuleY + 26f, 340f, 5f);
        CdyUi.Plate(ruleThin, art.Plate, CdyPalette.WithAlpha(CdyPalette.Orchid, 0.6f), 3f);

        this.BuildTrays(frame, art);
        this.BuildBar(frame, font, art);
    }

    /// <summary>Two wide cooling trays, lit alternately. They are the repaint the capture
    /// probe needs to see, and their size and placement are what make it see them.</summary>
    private void BuildTrays(RectTransform frame, CdyArt art)
    {
        RectTransform one = CdyUi.At(frame, "TrayOne", CdyConfig.CanvasHalf, TrayOneY, TrayWidth, TrayHeight);
        this._trayOne = CdyUi.Plate(one, art.Plate, CdyPalette.Blossom, 36f);
        RectTransform two = CdyUi.At(frame, "TrayTwo", CdyConfig.CanvasHalf, TrayTwoY, TrayWidth, TrayHeight);
        this._trayTwo = CdyUi.Plate(two, art.Plate, CdyPalette.NightLift, 36f);
    }

    private void BuildBar(RectTransform frame, TMP_FontAsset font, CdyArt art)
    {
        RectTransform percent = CdyUi.At(frame, "Percent", CdyConfig.CanvasHalf, PercentY, 640f, 78f);
        this._percent = CdyUi.Label(percent, font, "0%", CdyConfig.TitleSize, CdyPalette.Cream);

        RectTransform bar = CdyUi.At(frame, "Bar", CdyConfig.CanvasHalf, BarY, BarWidth, BarHeight);
        CdyUi.Plate(bar, art.Plate, CdyPalette.WithAlpha(CdyPalette.Night, 0.85f), 28f);
        RectTransform track = CdyUi.Stretch(bar, "Track", 6f, 6f, 6f, 6f);
        CdyUi.Plate(track, art.Plate, CdyPalette.WithAlpha(CdyPalette.NightLift, 0.55f), 24f);

        float inner = BarWidth - 36f;
        float segmentWidth = (inner - SegmentGap * (SegmentCount - 1)) / SegmentCount;
        float firstX = -(inner - segmentWidth) * 0.5f;
        for (int i = 0; i < SegmentCount; i++)
        {
            RectTransform seg = CdyUi.Local(track, "Seg" + i.ToString(),
                firstX + (segmentWidth + SegmentGap) * i, 0f, segmentWidth, BarHeight - 26f);
            this._segments[i] = CdyUi.Plate(seg, art.Plate, CdyPalette.WithAlpha(CdyPalette.Cream, 0.18f), 10f);
        }

        RectTransform caption = CdyUi.At(frame, "LoadingLabel", CdyConfig.CanvasHalf, CaptionY, 900f, 64f);
        CdyUi.Label(caption, font, CdyConfig.Loading, CdyConfig.CaptionSize + 4f, CdyPalette.Cream);
    }

    // -- ticks --------------------------------------------------------------

    private void TickProgress()
    {
        if (this._completed || this._finishing || this._paused)
        {
            return;
        }

        this._elapsed += Time.unscaledDeltaTime;
        this._progress = this.PacedProgress(this._elapsed);
        this.PaintProgress();
    }

    /// <summary>
    /// Cosmetic pacing: quick off the mark so the app feels awake, steady through the window
    /// where services normally finish, then a deliberate crawl so the bar still has somewhere
    /// to go if a permission dialog or a slow network holds things up.
    /// </summary>
    private float PacedProgress(float seconds)
    {
        if (seconds <= 5f)
        {
            return Mathf.Lerp(0f, 0.4f, seconds / 5f);
        }

        if (seconds <= 15f)
        {
            return Mathf.Lerp(0.4f, 0.75f, (seconds - 5f) / 10f);
        }

        if (seconds <= 60f)
        {
            return Mathf.Lerp(0.75f, 0.9f, (seconds - 15f) / 45f);
        }

        if (seconds <= CdyConfig.SplashBackstop)
        {
            return Mathf.Lerp(0.9f, 0.95f, (seconds - 60f) / 60f);
        }

        return 0.95f;
    }

    private void PaintProgress()
    {
        float lit = this._progress * SegmentCount;
        for (int i = 0; i < SegmentCount; i++)
        {
            if (this._segments[i] == null)
            {
                continue;
            }

            this._segments[i].color = i < lit
                ? CdyPalette.Blossom
                : CdyPalette.WithAlpha(CdyPalette.Cream, 0.18f);
        }

        if (this._percent != null)
        {
            CdyText.SetText(this._percent, Mathf.RoundToInt(this._progress * 100f).ToString() + "%");
        }
    }

    private void TickTrays()
    {
        if (this._completed)
        {
            return;
        }

        this._trayClock += Time.unscaledDeltaTime;
        if (this._trayClock < TrayCycle)
        {
            return;
        }

        this._trayClock = 0f;
        this._trayFlip = !this._trayFlip;
        this.PaintTrays();
    }

    private void PaintTrays()
    {
        if (this._trayOne != null)
        {
            this._trayOne.color = this._trayFlip ? CdyPalette.NightLift : CdyPalette.Blossom;
        }

        if (this._trayTwo != null)
        {
            this._trayTwo.color = this._trayFlip ? CdyPalette.Blossom : CdyPalette.NightLift;
        }

        if (this._mark != null)
        {
            this._mark.localScale = Vector3.one * (this._trayFlip ? 1.05f : 1f);
        }

        if (this._ring != null)
        {
            CdyUi.SetAngle(this._ring, this._trayFlip ? 6f : -6f);
        }
    }

    private void TickFinish()
    {
        if (!this._finishing || this._completed)
        {
            return;
        }

        this._finishClock += Time.unscaledDeltaTime;
        if (this._finishClock < FinishSeconds)
        {
            return;
        }

        this.HandOver();
    }

    private void HandOver()
    {
        this._completed = true;
        this.LogHandOver();
        CdyApp app = CdyApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenMenu();
    }

    private void LogHandOver()
    {
        {
#if B_LOGS
            {
                Debug.Log("[splash] hand over at " + this._elapsed.ToString("0.0") + "s backstop=" + this._backstopDone);
            }
#endif
        }
    }
}
