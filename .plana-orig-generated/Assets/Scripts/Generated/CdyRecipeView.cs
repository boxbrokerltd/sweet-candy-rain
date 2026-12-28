using TMPro;
using UnityEngine;

/// <summary>
/// The recipe book: twelve cards, one per patch, and a sheet under them that fills in when
/// a discovered card is tapped.
///
/// A card the player has not earned shows a silhouette and says so, rather than leaving a
/// gap - an unexplained blank reads as a screen that failed to draw. The detail sheet has a
/// line of its own for that case too, so the screen is never half empty.
/// </summary>
public sealed class CdyRecipeView : MonoBehaviour
{
    private const float FirstRowY = 400f;
    private const float RowPitch = 230f;
    private const float CardWidth = 300f;
    private const float CardHeight = 190f;
    private const float DetailY = 1560f;
    private const float DetailHeight = 420f;

    private bool _built;
    private int _open = -1;
    private RectTransform _frame;
    private RectTransform _detail;
    private readonly RectTransform[] _cards = new RectTransform[CdyConfig.StageCount];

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
        this.BuildBook();
    }

    private void BuildBook()
    {
        RectTransform root = this.transform as RectTransform;
        if (root == null)
        {
            return;
        }

        this._frame = CdyWidgets.Sheet(root, CdyConfig.RecipeBook, () => this.HandleMenu());

        float[] columns = new float[] { 210f, CdyConfig.CanvasHalf, 870f };
        for (int stage = 1; stage <= CdyConfig.StageCount; stage++)
        {
            int index = stage - 1;
            float x = columns[index % 3];
            float y = FirstRowY + RowPitch * (index / 3);
            RectTransform card = CdyUi.At(this._frame, "Recipe" + stage.ToString(), x, y, CardWidth, CardHeight);
            this._cards[index] = card;
            CdyWidgets.HitArea(card, 0, () => this.HandleCard(stage));
        }

        RectTransform detail = CdyUi.At(this._frame, "RecipeDetail", CdyConfig.CanvasHalf,
            DetailY, CdyConfig.StripWidth, DetailHeight);
        this._detail = CdyWidgets.Card(detail, CdyPalette.Surface);
    }

    // -- state --------------------------------------------------------------

    private void Refresh()
    {
        CdyArt art = CdyArt.Instance;
        for (int stage = 1; stage <= CdyConfig.StageCount; stage++)
        {
            this.PaintCard(art, stage);
        }

        if (this._open < 0)
        {
            this._open = this.FirstKnown();
        }

        this.PaintDetail(art);
    }

    private int FirstKnown()
    {
        for (int stage = 1; stage <= CdyConfig.StageCount; stage++)
        {
            if (CdyStore.RecipeKnown(stage))
            {
                return stage;
            }
        }

        return -1;
    }

    private void PaintCard(CdyArt art, int stage)
    {
        RectTransform card = this._cards[stage - 1];
        if (card == null)
        {
            return;
        }

        CdyUi.Clear(card);
        bool known = CdyStore.RecipeKnown(stage);
        bool chosen = stage == this._open;
        Color hue = CdyPalette.Drop(CdyConfig.LocationOf(stage));
        RectTransform body = CdyWidgets.Card(card,
            known ? CdyPalette.Surface : CdyPalette.SurfaceAlt);
        if (chosen && known)
        {
            CdyUi.Plate(CdyUi.Stretch(body, "Chosen", 0f, 0f, 0f, 4f), CdyWidgets.PlateSprite(),
                CdyPalette.WithAlpha(hue, 0.22f), CdyWidgets.CardRadius);
        }

        RectTransform number = CdyUi.Local(body, "Number", 0f, -40f, CardWidth - 40f, 58f);
        CdyUi.Label(number, art == null ? null : art.Font, CdyConfig.PatchLabel(stage),
            CdyConfig.BodySize + 2f, known ? CdyPalette.DropWords(CdyConfig.LocationOf(stage)) : CdyPalette.Spent);

        if (!known)
        {
            RectTransform lockMark = CdyUi.Local(body, "Lock", 0f, 16f, 56f, 56f);
            CdyWidgets.DrawLock(lockMark, 56f, CdyPalette.Spent);
            return;
        }

        RectTransform pips = CdyUi.Local(body, "Pips", 0f, 22f, CardWidth - 60f, 40f);
        RectTransform[] stars = CdyWidgets.Stars(pips, 3, 36f, 12f);
        CdyWidgets.PaintStars(stars, CdyStore.StarsOn(stage));
    }

    private void PaintDetail(CdyArt art)
    {
        if (this._detail == null)
        {
            return;
        }

        CdyUi.Clear(this._detail);
        TMP_FontAsset font = art == null ? null : art.Font;
        if (this._open < 0)
        {
            CdyWidgets.EmptyNote(this._detail, CdyConfig.RecipeEmpty);
            return;
        }

        int stage = this._open;
        RectTransform title = CdyUi.Local(this._detail, "DetailTitle", 0f, -140f, 900f, 66f);
        CdyUi.Label(title, font, CdyConfig.RecipeOf(stage), CdyConfig.TitleSize,
            CdyPalette.DropWords(CdyConfig.LocationOf(stage)));

        RectTransform where = CdyUi.Local(this._detail, "DetailWhere", 0f, -74f, 900f, 50f);
        CdyUi.Label(where, font,
            CdyConfig.PatchLabel(stage) + " - " + CdyConfig.LocationOfLabel(stage),
            CdyConfig.BodySize, CdyPalette.Muted);

        this.BuildIngredients(font, stage);

        RectTransform best = CdyUi.Local(this._detail, "DetailBest", 0f, 140f, 900f, 50f);
        CdyUi.Label(best, font,
            "BEST " + CdyConfig.OutOf(CdyStore.StarsOn(stage), 3) + " STARS", CdyConfig.BodySize, CdyPalette.Ink);
    }

    /// <summary>The recipe's own lines, read back out of the forge so the book cannot drift
    /// from what the patch really asks for.</summary>
    private void BuildIngredients(TMP_FontAsset font, int stage)
    {
        int slots = CdyConfig.GoalCount(stage);
        float pitch = 230f;
        float first = -(slots - 1) * pitch * 0.5f;
        System.Random layout = new System.Random(CdyConfig.Seed(stage, 1));
        int[] kinds = this.Kinds(layout, slots);
        for (int i = 0; i < slots; i++)
        {
            RectTransform seat = CdyUi.Local(this._detail, "Ing" + i.ToString(),
                first + pitch * i, 30f, 200f, 110f);
            CdyUi.Plate(seat, CdyWidgets.PlateSprite(),
                CdyPalette.WithAlpha(CdyPalette.Drop(kinds[i]), 0.2f), CdyWidgets.ChipRadius);
            RectTransform badge = CdyUi.Local(seat, "Badge", 0f, -22f, 54f, 54f);
            CdyWidgets.DrawShape(badge, kinds[i], 54f, CdyPalette.Drop(kinds[i]));
            RectTransform count = CdyUi.Local(seat, "Count", 0f, 26f, 180f, 44f);
            CdyUi.Label(count, font, "x" + CdyConfig.GoalTarget(stage, i).ToString(),
                CdyConfig.BodySize, CdyPalette.DropWords(kinds[i]));
        }
    }

    /// <summary>The same draw the forge makes, so the book names the same ingredients the
    /// patch will.</summary>
    private int[] Kinds(System.Random layout, int slots)
    {
        int[] bag = new int[CdyConfig.Kinds];
        for (int i = 0; i < bag.Length; i++)
        {
            bag[i] = i;
        }

        for (int i = bag.Length - 1; i > 0; i--)
        {
            int pick = layout.Next(i + 1);
            int keep = bag[i];
            bag[i] = bag[pick];
            bag[pick] = keep;
        }

        int[] kinds = new int[slots];
        for (int i = 0; i < slots; i++)
        {
            kinds[i] = bag[i];
        }

        return kinds;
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

    private void HandleCard(int stage)
    {
        if (!CdyStore.RecipeKnown(stage))
        {
            RectTransform card = this._cards[stage - 1];
            if (card != null)
            {
                this.StartCoroutine(CdyUi.Shake(card, 14f, CdyStore.Motion(CdyConfig.ShakeSeconds)));
            }

            return;
        }

        this._open = stage;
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
