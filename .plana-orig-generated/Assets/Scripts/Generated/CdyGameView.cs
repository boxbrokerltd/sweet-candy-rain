using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The round: the bed, the recipe strip, the swap budget, the burst meter and the two keys
/// under them.
///
/// It owns the only input lock in the game, and that lock is cleared in ONE funnel -
/// GoIdle - which every path back to play goes through. A flag cleared only inside the
/// handler that set it is how a board comes to look alive and answer nothing.
///
/// A round can be played entirely with single taps (pick a drop, then tap a neighbour) as
/// well as by dragging one across. Both routes land in the same TryTrade, and the tap route
/// is the one a review scenario can drive - which is why the hint names both.
///
/// Nothing on this screen moves between taps. The capture decides a screen has settled when
/// it stops changing, so an idle animation that never stops would make every later frame
/// come back one screen behind; the only idle motion here is the hint, and it fires once
/// after a silence far longer than any gap in the review walk.
/// </summary>
public sealed class CdyGameView : MonoBehaviour
{
    private const float ChipGap = 14f;

    public static CdyGameView Instance { get; private set; }

    private bool _built;
    private bool _busy;
    private int _pick = -1;
    private float _idle;
    private int _shownSecond = -1;

    private CdyRun _run;
    private CdyBoardView _board;
    private CdyModal _card;
    private int _stage;

    private TextMeshProUGUI _movesValue;
    private TextMeshProUGUI _movesCaption;
    private TextMeshProUGUI _patchValue;
    private TextMeshProUGUI _chainValue;
    private TextMeshProUGUI _hintLine;
    private TextMeshProUGUI _meterLine;
    private Image _meterBar;
    private CdyKey _hintKey;
    private CdyKey _burstKey;
    private RectTransform _stripBody;
    private RectTransform _bedFrame;
    private TextMeshProUGUI[] _chipCount;
    private RectTransform[] _chipSeat;
    private bool[] _chipTicked;

    private void OnEnable()
    {
        this.BindInstance();
        this.EnsureBuilt();
        this.StartRound();
    }

    private void OnDisable()
    {
        this.DropInstance();
        this.ReleaseDrag();
    }

    private void Update()
    {
        this.TickClock();
        this.TickIdle();
    }

    private void BindInstance()
    {
        Instance = this;
    }

    private void DropInstance()
    {
        if (ReferenceEquals(Instance, this))
        {
            Instance = null;
        }
    }

    private void ReleaseDrag()
    {
        CdyRouter router = CdyRouter.Instance;
        if (router != null)
        {
            router.Dragged = null;
        }

        CdyApp app = CdyApp.Instance;
        if (app != null)
        {
            app.BackHook = null;
        }
    }

    // -- the shell ----------------------------------------------------------

    private void EnsureBuilt()
    {
        if (this._built)
        {
            return;
        }

        this._built = true;
        this.BuildShell();
    }

    private void BuildShell()
    {
        RectTransform root = this.transform as RectTransform;
        CdyArt art = CdyArt.Instance;
        if (root == null || art == null)
        {
            return;
        }

        RectTransform back = CdyUi.Stretch(root, "GameBackdrop", 0f, 0f, 0f, 0f);
        CdyUi.Backdrop(back, art.BgGame, Color.white);
        RectTransform wash = CdyUi.Stretch(root, "GameWash", 0f, 0f, 0f, 0f);
        CdyUi.Fill(wash, CdyPalette.WithAlpha(CdyPalette.Cream, 0.62f));

        RectTransform frame = CdyUi.Frame(root);
        TMP_FontAsset font = art.Font;

        this.BuildTopBar(frame, art, font);
        this.BuildHud(frame);
        this.BuildStrip(frame);
        this.BuildHint(frame, font);
        this.BuildMeter(frame, font);
        this.BuildActions(frame);
        this._card = new CdyModal().Init(root as RectTransform);
    }

    private void BuildTopBar(RectTransform frame, CdyArt art, TMP_FontAsset font)
    {
        RectTransform home = CdyUi.At(frame, "HomeKey", CdyConfig.HomeKeyX, CdyConfig.TopBarY,
            CdyConfig.TopKeySize, CdyConfig.TopKeySize);
        CdyWidgets.IconKey(home, art.IconHome, 0, () => this.HandleHome());

        RectTransform pause = CdyUi.At(frame, "PauseKey", CdyConfig.PauseKeyX, CdyConfig.TopBarY,
            CdyConfig.TopKeySize, CdyConfig.TopKeySize);
        CdyWidgets.IconKey(pause, art.IconPause, 0, () => this.HandlePause());

        RectTransform title = CdyUi.At(frame, "RoundTitle", CdyConfig.CanvasHalf, CdyConfig.TopBarY,
            540f, 70f);
        this._patchValue = CdyUi.Label(title, font, "", CdyConfig.BodySize + 4f, CdyPalette.Ink);
    }

    private void BuildHud(RectTransform frame)
    {
        RectTransform first = CdyUi.At(frame, "HudMoves", 190f, CdyConfig.HudY,
            CdyConfig.HudCardWidth, CdyConfig.HudCardHeight);
        this._movesValue = CdyWidgets.StatCard(first, CdyConfig.Moves, "0", CdyPalette.DropWords(0));
        this._movesCaption = this.CaptionOf(first);

        RectTransform second = CdyUi.At(frame, "HudChain", CdyConfig.CanvasHalf, CdyConfig.HudY,
            CdyConfig.HudCardWidth, CdyConfig.HudCardHeight);
        this._chainValue = CdyWidgets.StatCard(second, CdyConfig.Chain, "x1.00", CdyPalette.DropWords(2));

        RectTransform third = CdyUi.At(frame, "HudStars", 890f, CdyConfig.HudY,
            CdyConfig.HudCardWidth, CdyConfig.HudCardHeight);
        CdyWidgets.StatCard(third, CdyConfig.Stars, CdyStore.StarsLeft().ToString(), CdyPalette.DropWords(1));
    }

    /// <summary>The stat plate writes its own caption; this finds it so the MOVES plate can
    /// re-caption itself TIME in the daily round rather than lie.</summary>
    private TextMeshProUGUI CaptionOf(RectTransform card)
    {
        TextMeshProUGUI[] labels = card.GetComponentsInChildren<TextMeshProUGUI>(true);
        if (labels.Length < 2)
        {
            return null;
        }

        return labels[labels.Length - 1];
    }

    private void BuildStrip(RectTransform frame)
    {
        RectTransform strip = CdyUi.At(frame, "RecipeStrip", CdyConfig.CanvasHalf, CdyConfig.StripY,
            CdyConfig.StripWidth, CdyConfig.StripHeight);
        this._stripBody = CdyWidgets.Card(strip, CdyPalette.Surface);
    }

    private void BuildHint(RectTransform frame, TMP_FontAsset font)
    {
        RectTransform pill = CdyUi.At(frame, "HintPill", CdyConfig.CanvasHalf, CdyConfig.HintY, 1000f, 64f);
        CdyUi.Plate(pill, CdyWidgets.PlateSprite(), CdyPalette.WithAlpha(CdyPalette.SurfaceDeep, 0.92f), 30f);
        this._hintLine = CdyUi.Caption(pill, font, CdyConfig.ControlHint, CdyConfig.CaptionSize, CdyPalette.Ink, 20f);
    }

    private void BuildMeter(RectTransform frame, TMP_FontAsset font)
    {
        RectTransform line = CdyUi.At(frame, "MeterLine", CdyConfig.CanvasHalf,
            CdyConfig.MeterCaptionY, 900f, 42f);
        this._meterLine = CdyUi.Label(line, font, "", CdyConfig.CaptionSize, CdyPalette.Muted);

        RectTransform bar = CdyUi.At(frame, "MeterBar", CdyConfig.CanvasHalf, CdyConfig.MeterBarY,
            CdyConfig.MeterBarWidth, CdyConfig.MeterBarHeight);
        this._meterBar = CdyWidgets.Bar(bar, CdyPalette.Blossom);
    }

    private void BuildActions(RectTransform frame)
    {
        RectTransform hint = CdyUi.At(frame, "HintKey", CdyConfig.HintKeyX, CdyConfig.ActionY,
            CdyConfig.HintKeyWidth, CdyConfig.ActionHeight);
        this._hintKey = CdyWidgets.Sugar(hint, CdyConfig.Hint, CdyConfig.CtaSize - 10f, 0, () => this.HandleHint());

        RectTransform burst = CdyUi.At(frame, "BurstKey", CdyConfig.BurstKeyX, CdyConfig.ActionY,
            CdyConfig.BurstKeyWidth, CdyConfig.ActionHeight);
        this._burstKey = CdyWidgets.Blossom(burst, CdyConfig.Burst, CdyConfig.CtaSize - 12f, 0, () => this.HandleBurst());
    }

    // -- a round ------------------------------------------------------------

    private void StartRound()
    {
        CdyApp app = CdyApp.Instance;
        if (app == null)
        {
            return;
        }

        this.CloseCard();
        this._stage = app.PendingStage;
        this._run = app.PendingDaily
            ? CdyForge.Daily(CdyStore.DayIndex())
            : CdyForge.Build(this._stage, app.Attempt);
        this.LogRound();
        this.MountBoard();
        this.BuildChips();
        this.GoIdle();
        this.StartCoroutine(CdyUi.FadeIn(CdyUi.Group(this.gameObject), CdyStore.Motion(CdyConfig.FadeSeconds)));
    }

    private void LogRound()
    {
        {
#if B_LOGS
            {
                Debug.Log("[round] patch=" + this._stage + " seed=" + this._run.Seed
                    + " budget=" + this._run.Stage.Budget + " fallback=" + this._run.Stage.Fallback);
            }
#endif
        }
    }

    private void MountBoard()
    {
        RectTransform frame = this.FindFrame();
        if (frame == null)
        {
            return;
        }

        this._board = new CdyBoardView().Init(frame, this._run, index => this.HandleTap(index));
        CdyRouter router = CdyRouter.Instance;
        if (router != null)
        {
            router.Dragged = (from, to) => this.HandleDrag(from, to);
        }

        CdyApp app = CdyApp.Instance;
        if (app != null)
        {
            app.BackHook = () => this.HandleBack();
        }
    }

    /// <summary>
    /// The bed is mounted into the design column, and a fresh column is opened for it on
    /// every round so the previous round's tiles cannot survive into this one. Building UI
    /// under a parent that is not there is never acceptable, so the frame is rebuilt rather
    /// than assumed.
    /// </summary>
    private RectTransform FindFrame()
    {
        RectTransform root = this.transform as RectTransform;
        if (root == null)
        {
            return null;
        }

        // The previous round's column is held in a field rather than looked up by name:
        // obfuscation renames scene objects, and a lookup by name would come back empty in
        // the shipped build and quietly stack one bed on top of another.
        if (this._bedFrame != null)
        {
            CdyRouter router = CdyRouter.Instance;
            if (router != null)
            {
                router.UnregisterUnder(this._bedFrame);
            }

            this._bedFrame.gameObject.SetActive(false);
            Object.Destroy(this._bedFrame.gameObject);
        }

        this._bedFrame = CdyUi.Frame(root);
        this._bedFrame.SetSiblingIndex(2);
        return this._bedFrame;
    }

    // -- the recipe strip ---------------------------------------------------

    private void BuildChips()
    {
        if (this._stripBody == null)
        {
            return;
        }

        CdyUi.Clear(this._stripBody);
        int goals = this._run.Stage.GoalSlots;
        bool syrup = this._run.Stage.SyrupGoal > 0;
        int slots = goals + (syrup ? 1 : 0);
        this._chipCount = new TextMeshProUGUI[slots];
        this._chipSeat = new RectTransform[slots];
        this._chipTicked = new bool[slots];

        if (slots <= 1)
        {
            this.BuildWideChip();
            return;
        }

        float usable = CdyConfig.StripWidth - 40f;
        float chip = (usable - ChipGap * (slots - 1)) / slots;
        float first = -(slots - 1) * (chip + ChipGap) * 0.5f;
        for (int i = 0; i < goals; i++)
        {
            RectTransform seat = CdyUi.Local(this._stripBody, "Chip" + i.ToString(),
                first + (chip + ChipGap) * i, 0f, chip, CdyConfig.StripHeight - 34f);
            this.DressChip(i, seat, this._run.Stage.GoalKinds[i], false, chip);
        }

        if (syrup)
        {
            RectTransform seat = CdyUi.Local(this._stripBody, "ChipSyrup",
                first + (chip + ChipGap) * (slots - 1), 0f, chip, CdyConfig.StripHeight - 34f);
            this.DressChip(slots - 1, seat, -1, true, chip);
        }

        this.PaintChips();
    }

    /// <summary>One line of recipe gets one WIDE chip rather than a lone narrow one beside
    /// empty space, which reads as a row that failed to draw.</summary>
    private void BuildWideChip()
    {
        float width = CdyConfig.StripWidth - 60f;
        RectTransform seat = CdyUi.Local(this._stripBody, "Chip0", 0f, 0f, width, CdyConfig.StripHeight - 34f);
        this.DressChip(0, seat, this._run.Stage.GoalKinds[0], false, width);
        this.PaintChips();
    }

    /// <summary>
    /// One recipe chip. Its seat and its count label are kept in arrays indexed by slot:
    /// obfuscation renames every scene object, so a chip found again by name would be found
    /// again by nothing at all in the shipped build, and the strip would stop counting.
    /// </summary>
    private void DressChip(int slot, RectTransform seat, int kind, bool syrup, float width)
    {
        CdyArt art = CdyArt.Instance;
        float height = seat.sizeDelta.y;
        Color hue = syrup ? CdyPalette.Syrup : CdyPalette.Drop(kind);
        Color words = syrup ? CdyPalette.Deepened(CdyPalette.Syrup, 0.55f) : CdyPalette.DropWords(kind);
        CdyUi.Plate(seat, CdyWidgets.PlateSprite(), CdyPalette.WithAlpha(hue, 0.2f), CdyWidgets.ChipRadius);

        float badge = height - 26f;
        RectTransform icon = CdyUi.Node(seat, "Badge");
        icon.anchorMin = new Vector2(0f, 0.5f);
        icon.anchorMax = new Vector2(0f, 0.5f);
        icon.pivot = new Vector2(0f, 0.5f);
        icon.sizeDelta = new Vector2(badge, badge);
        icon.anchoredPosition = new Vector2(14f, 0f);
        if (syrup)
        {
            CdyUi.Plate(icon, CdyWidgets.PlateSprite(), CdyPalette.Syrup, badge * 0.35f);
        }
        else
        {
            Sprite face = art == null ? null : art.Drop(kind);
            Image picture = CdyUi.Picture(icon, face, Color.white);
            if (face == null)
            {
                picture.enabled = false;
                CdyWidgets.DrawShape(icon, kind, badge * 0.8f, hue);
            }
        }

        float textLeft = 14f + badge + 16f;
        RectTransform count = CdyUi.Node(seat, "Count");
        count.anchorMin = new Vector2(0f, 0.5f);
        count.anchorMax = new Vector2(0f, 0.5f);
        count.pivot = new Vector2(0f, 0.5f);
        count.sizeDelta = new Vector2(Mathf.Max(70f, width - textLeft - 16f), height - 20f);
        count.anchoredPosition = new Vector2(textLeft, 0f);
        TextMeshProUGUI label = CdyUi.Label(count, art == null ? null : art.Font, "", CdyConfig.ValueSize - 8f, words);
        CdyText.Align(label, TextAlignmentOptions.Left);
        this._chipSeat[slot] = seat;
        this._chipCount[slot] = label;
    }

    private void PaintChips()
    {
        if (this._chipCount == null)
        {
            return;
        }

        int goals = this._run.Stage.GoalSlots;
        for (int i = 0; i < goals && i < this._chipCount.Length; i++)
        {
            this.PaintChip(i, this._run.GoalDone(i), this._run.Stage.GoalTargets[i], this._run.GoalMet(i));
        }

        if (this._run.Stage.SyrupGoal > 0 && goals < this._chipCount.Length)
        {
            this.PaintChip(goals, this._run.SyrupDone(), this._run.Stage.SyrupGoal, this._run.SyrupMet());
        }
    }

    private void PaintChip(int slot, int done, int want, bool complete)
    {
        TextMeshProUGUI label = this._chipCount[slot];
        if (label == null)
        {
            return;
        }

        CdyText.SetText(label, CdyConfig.OutOf(done, want));
        if (!complete || this._chipTicked[slot])
        {
            return;
        }

        this._chipTicked[slot] = true;
        CdyText.SetText(label, want.ToString() + " / " + want.ToString());
        RectTransform seat = this._chipSeat[slot];
        if (seat == null)
        {
            return;
        }

        RectTransform mark = CdyUi.Node(seat, "Tick");
        mark.anchorMin = new Vector2(1f, 0.5f);
        mark.anchorMax = new Vector2(1f, 0.5f);
        mark.pivot = new Vector2(1f, 0.5f);
        mark.sizeDelta = new Vector2(52f, 52f);
        mark.anchoredPosition = new Vector2(-14f, 0f);
        CdyWidgets.DrawTick(mark, 52f, CdyPalette.DropWords(3));
    }

    // -- input --------------------------------------------------------------

    private void HandleTap(int cell)
    {
        if (!this.Accepting())
        {
            return;
        }

        this._idle = 0f;
        if (this._pick < 0)
        {
            this.Pick(cell);
            return;
        }

        if (this._pick == cell)
        {
            this.Drop();
            return;
        }

        if (!this.Neighbours(this._pick, cell))
        {
            this.Pick(cell);
            return;
        }

        this.TryTrade(this._pick, cell);
    }

    private void HandleDrag(RectTransform from, RectTransform to)
    {
        if (!this.Accepting() || this._board == null)
        {
            return;
        }

        int first = this._board.CellOf(from);
        int second = this._board.CellOf(to);
        if (first < 0 || second < 0 || !this.Neighbours(first, second))
        {
            return;
        }

        this._idle = 0f;
        this.TryTrade(first, second);
    }

    private bool Accepting()
    {
        if (this._busy || this._run == null || !this._run.Live)
        {
            return false;
        }

        return this._card == null || !this._card.Open;
    }

    private bool Neighbours(int first, int second)
    {
        CdyBoard bed = this._run.Board;
        return bed.Adjacent(bed.ColOf(first), bed.RowOf(first), bed.ColOf(second), bed.RowOf(second));
    }

    private void Pick(int cell)
    {
        this._pick = cell;
        this._board.ShowPick(cell);
        CdyText.SetText(this._hintLine, CdyConfig.PickedHint);
    }

    private void Drop()
    {
        this._pick = -1;
        this._board.ShowPick(-1);
        CdyText.SetText(this._hintLine, CdyConfig.ControlHint);
    }

    private void TryTrade(int first, int second)
    {
        this._busy = true;
        this._pick = -1;
        this._board.ShowPick(-1);
        this.StartCoroutine(this.RunTrade(first, second));
    }

    // -- the round loop -----------------------------------------------------

    private System.Collections.IEnumerator RunTrade(int first, int second)
    {
        CdyBoard bed = this._run.Board;
        bool legal = bed.LegalSwap(bed.ColOf(first), bed.RowOf(first), bed.ColOf(second), bed.RowOf(second));
        float swap = CdyStore.Motion(CdyConfig.SwapSeconds);
        yield return this._board.Trade(first, second, swap);

        if (!legal)
        {
            CdyText.SetText(this._hintLine, "THAT TRADE MAKES NO LINE - TRY ANOTHER");
            yield return this._board.Trade(first, second, swap);
            this.GoIdle();
            yield break;
        }

        bed.Swap(bed.ColOf(first), bed.RowOf(first), bed.ColOf(second), bed.RowOf(second));
        this._run.SpendMove();
        this.Refresh();
        yield return this.RunCascades();
        this.FinishTurn();
    }

    /// <summary>
    /// The cascade, driven one grid operation at a time so each one can be watched. It is the
    /// SAME four calls in the same order that the solver drives with the animation taken out,
    /// so a patch the forge measured is a patch this loop can finish.
    /// </summary>
    private System.Collections.IEnumerator RunCascades()
    {
        CdyBoard bed = this._run.Board;
        float pop = CdyStore.Motion(CdyConfig.PopSeconds);
        float fall = CdyStore.Motion(CdyConfig.FallSeconds * 6f);
        int step = 0;
        for (int guard = 0; guard < 64; guard++)
        {
            bool[] marked = bed.Matches();
            if (marked == null)
            {
                break;
            }

            step = step + 1;
            CdyPop result = bed.ApplyPop(marked);
            this._run.Credit(result, step);
            if (step >= 2)
            {
                this.CallChain(step, result);
            }

            yield return this._board.Pop(marked, pop);
            int[] plan = bed.Collapse();
            bed.Refill(this._run.Rng);
            yield return this._board.Fall(plan, fall);
            this.Refresh();
            this.PaintChips();
        }

        int stirred = this._run.Reshuffles;
        this._run.EnsurePlayable();
        if (this._run.Reshuffles != stirred)
        {
            this._board.Rebuild();
            CdyText.SetText(this._hintLine, "NO TRADES LEFT - THE BED WAS STIRRED");
        }
    }

    private void CallChain(int step, CdyPop result)
    {
        int kind = result.DominantKind();
        Color colour = kind < 0 ? CdyPalette.DropWords(0) : CdyPalette.DropWords(kind);
        this._board.CallOut(CdyConfig.Chain + " " + CdyConfig.Multiplier(this._run.ChainHundredths(step)), colour);
    }

    private void FinishTurn()
    {
        this._run.Settle();
        this.Refresh();
        this.PaintChips();
        if (this._run.Live)
        {
            this.GoIdle();
            return;
        }

        this.StartCoroutine(this.RunEnding());
    }

    private System.Collections.IEnumerator RunEnding()
    {
        yield return new WaitForSecondsRealtime(CdyStore.Motion(CdyConfig.ResultBeat));
        this.EndRound();
    }

    private void EndRound()
    {
        CdyApp app = CdyApp.Instance;
        if (app == null)
        {
            return;
        }

        app.RecordRun(this._run, this._stage);
        this.GoIdle();
        app.OpenResult();
    }

    /// <summary>
    /// The one funnel back to play. Every path that finishes something - a trade, a refused
    /// trade, a burst, a card closing, a round ending - ends here, so the input lock cannot
    /// be left on by a path that forgot about it.
    /// </summary>
    private void GoIdle()
    {
        this._busy = false;
        this._pick = -1;
        this._idle = 0f;
        if (this._board != null)
        {
            this._board.ShowPick(-1);
        }

        this.Refresh();
    }

    // -- read-outs ----------------------------------------------------------

    private void Refresh()
    {
        if (this._run == null)
        {
            return;
        }

        this.RefreshMoves();
        CdyText.SetText(this._patchValue, this.RoundTitle());
        CdyText.SetText(this._chainValue, CdyConfig.Multiplier(this._run.ChainHundredths(this._run.BestChain)));
        CdyText.SetText(this._meterLine,
            CdyConfig.Burst + "   " + CdyConfig.OutOf(this._run.Meter, CdyConfig.MeterFull));
        CdyWidgets.SetBar(this._meterBar, this._run.MeterShare);
        if (this._burstKey != null)
        {
            this._burstKey.SetUsable(this._run.BurstReady && this._run.Live);
        }

        if (this._hintKey != null)
        {
            this._hintKey.SetUsable(this._run.Hints > 0 && this._run.Live);
            this._hintKey.SetText(this._run.Hints > 0
                ? CdyConfig.Hint + " " + this._run.Hints.ToString()
                : CdyConfig.NoHints);
        }
    }

    private void RefreshMoves()
    {
        if (this._run.Timed)
        {
            CdyText.SetText(this._movesCaption, CdyConfig.Time);
            CdyText.SetText(this._movesValue, CdyConfig.Clock(Mathf.CeilToInt(this._run.Clock)));
            CdyText.SetColour(this._movesValue, this._run.Clock <= 15f
                ? CdyPalette.DropWords(0) : CdyPalette.DropWords(4));
            return;
        }

        CdyText.SetText(this._movesCaption, CdyConfig.Moves);
        CdyText.SetText(this._movesValue, this._run.MovesLeft.ToString());
        CdyText.SetColour(this._movesValue, this._run.MovesLeft <= 5
            ? CdyPalette.DropWords(0) : CdyPalette.Ink);
    }

    private string RoundTitle()
    {
        if (this._run.Timed)
        {
            return CdyConfig.Challenge;
        }

        return CdyConfig.PatchLabel(this._stage) + " - " + this._run.Stage.RecipeName();
    }

    // -- ticks --------------------------------------------------------------

    /// <summary>The daily clock, repainted only when the whole second changes: a read-out
    /// that rewrites itself every frame is a screen that never settles.</summary>
    private void TickClock()
    {
        if (this._run == null || !this._run.Timed || !this._run.Live || this._busy)
        {
            return;
        }

        if (this._card != null && this._card.Open)
        {
            return;
        }

        this._run.TickClock(Time.unscaledDeltaTime);
        int second = Mathf.CeilToInt(this._run.Clock);
        if (second != this._shownSecond)
        {
            this._shownSecond = second;
            this.RefreshMoves();
        }

        if (this._run.Clock > 0f)
        {
            return;
        }

        this._run.Settle();
        this.FinishTurn();
    }

    /// <summary>
    /// After a long silence one legal trade pulses, ONCE, and then the screen is still again.
    /// The wait is deliberately longer than any gap in the review walk: a repaint that fires
    /// between two capture steps makes the probe wait for a screen that has already settled.
    /// </summary>
    private void TickIdle()
    {
        if (!this.Accepting() || this._board == null)
        {
            return;
        }

        float wait = CdyStore.HintDelay();
        if (wait <= 0f)
        {
            return;
        }

        this._idle += Time.unscaledDeltaTime;
        if (this._idle < wait)
        {
            return;
        }

        this._idle = 0f;
        this.PulseLegal();
    }

    private void PulseLegal()
    {
        int[] swaps = this._run.Board.LegalSwaps();
        if (swaps.Length < 4)
        {
            return;
        }

        CdyBoard bed = this._run.Board;
        int at = (this._board.Flair(swaps.Length / 4)) * 4;
        int first = bed.At(swaps[at], swaps[at + 1]);
        int second = bed.At(swaps[at + 2], swaps[at + 3]);
        this.StartCoroutine(this._board.Flash(first, second, CdyStore.Motion(1.1f)));
    }

    // -- keys ---------------------------------------------------------------

    private void HandleHint()
    {
        if (!this.Accepting() || !this._run.SpendHint())
        {
            return;
        }

        this._idle = 0f;
        this.Refresh();
        this.PulseLegal();
    }

    private void HandleBurst()
    {
        if (!this.Accepting() || !this._run.BurstReady)
        {
            return;
        }

        this._busy = true;
        this._idle = 0f;
        this.StartCoroutine(this.RunBurst());
    }

    private System.Collections.IEnumerator RunBurst()
    {
        int[] targets = this._run.BurstTargets();
        this._board.Splash(targets);
        CdyPop pop = this._run.ApplyBurst(targets);
        bool[] marked = new bool[this._run.Board.Cells];
        for (int i = 0; i < targets.Length; i++)
        {
            if (targets[i] >= 0)
            {
                marked[targets[i]] = true;
            }
        }

        CdyText.SetText(this._hintLine,
            CdyConfig.Burst + " LIFTED " + pop.SyrupStripped.ToString() + " SYRUP LAYERS");
        yield return this._board.Pop(marked, CdyStore.Motion(CdyConfig.PopSeconds));
        int[] plan = this._run.Board.Collapse();
        this._run.Board.Refill(this._run.Rng);
        yield return this._board.Fall(plan, CdyStore.Motion(CdyConfig.FallSeconds * 6f));
        yield return this.RunCascades();
        this.FinishTurn();
    }

    private void HandleHome()
    {
        this.HandleBack();
    }

    private void HandleBack()
    {
        if (this._card == null)
        {
            return;
        }

        if (this._card.Open)
        {
            this.CloseCard();
            return;
        }

        this._card.Show(CdyConfig.LeaveHeader, CdyConfig.LeaveBody,
            new string[] { CdyConfig.Stay, CdyConfig.Leave }, choice => this.AnswerLeave(choice));
    }

    private void AnswerLeave(int choice)
    {
        this.CloseCard();
        if (choice == 0)
        {
            return;
        }

        CdyApp app = CdyApp.Instance;
        if (app != null)
        {
            app.OpenMenu();
        }
    }

    private void HandlePause()
    {
        if (this._card == null || this._card.Open)
        {
            return;
        }

        this._card.Show(CdyConfig.PauseHeader, CdyConfig.PauseBody,
            new string[] { CdyConfig.Resume, CdyConfig.HowToPlay, CdyConfig.Menu },
            choice => this.AnswerPause(choice));
    }

    private void AnswerPause(int choice)
    {
        this.CloseCard();
        CdyApp app = CdyApp.Instance;
        if (app == null)
        {
            return;
        }

        if (choice == 1)
        {
            app.OpenHowTo();
            return;
        }

        if (choice == 2)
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

        this.GoIdle();
    }
}
