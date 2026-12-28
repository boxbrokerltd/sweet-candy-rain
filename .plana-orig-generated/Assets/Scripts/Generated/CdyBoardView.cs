using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The drawn garden bed: one tile object per cell, a syrup layer that belongs to the BED
/// rather than to the drops standing on it, a selection ring and a place for the chain
/// call-out to float.
///
/// It is a plain class rather than a MonoBehaviour on purpose. The game view owns it and
/// runs its coroutines, so there is no scene reference from one generated script to another
/// to be orphaned by a renaming pass.
///
/// It never draws from the run's refill stream. That stream is what the forge measured the
/// patch against, and one cosmetic call into it would make the round the player gets differ
/// from the round the solver walked - and from the one the review scenario was solved on.
/// Everything decorative here uses its own.
/// </summary>
public sealed class CdyBoardView
{
    private const float WellInset = 6f;
    private const float ArtShare = 0.82f;
    private const float BadgeShare = 0.3f;
    private const float BadgeOffset = 0.26f;

    private RectTransform _bed;
    private RectTransform _wells;
    private RectTransform _ringLayer;
    private RectTransform _tiles;
    private RectTransform _syrupLayer;
    private RectTransform _fx;
    private RectTransform _ring;

    private RectTransform[] _tile;
    private Image[] _syrup;
    private int[] _kindOf;

    private CdyRun _run;
    private System.Random _flair;
    private System.Action<int> _tapped;

    public CdyBoardView Init(RectTransform frame, CdyRun run, System.Action<int> tapped)
    {
        this._run = run;
        this._tapped = tapped;
        this._flair = new System.Random(9173);
        this._tile = new RectTransform[run.Board.Cells];
        this._syrup = new Image[run.Board.Cells];
        this._kindOf = new int[run.Board.Cells];
        this.BuildLayers(frame);
        this.BuildWells();
        this.BuildRing();
        this.BuildTiles();
        this.BuildSyrup();
        return this;
    }

    /// <summary>The cell a registered tile rect belongs to, or -1. The drag route asks this
    /// about the rect the finger went down on and the rect it came up on.</summary>
    public int CellOf(RectTransform rect)
    {
        if (rect == null)
        {
            return -1;
        }

        for (int i = 0; i < this._tile.Length; i++)
        {
            if (ReferenceEquals(this._tile[i], rect))
            {
                return i;
            }
        }

        return -1;
    }

    // -- construction -------------------------------------------------------

    private void BuildLayers(RectTransform frame)
    {
        // Sibling order IS draw order: the bed plate first so it sits under everything, the
        // syrup after the drops because it is stuck on TOP of them, the call-out last.
        this._bed = CdyUi.Stretch(frame, "Bed", 0f, 0f, 0f, 0f);

        RectTransform plateRect = CdyUi.At(this._bed, "BedPlate", CdyConfig.CanvasHalf,
            (CdyConfig.BoardTop + CdyConfig.BoardBottom) * 0.5f,
            CdyConfig.BoardWidth + 24f, CdyConfig.BoardHeight + 24f);
        CdyWidgets.Card(plateRect, CdyPalette.SurfaceAlt);

        this._wells = CdyUi.Stretch(this._bed, "Wells", 0f, 0f, 0f, 0f);
        this._ringLayer = CdyUi.Stretch(this._bed, "Ring", 0f, 0f, 0f, 0f);
        this._tiles = CdyUi.Stretch(this._bed, "Tiles", 0f, 0f, 0f, 0f);
        this._syrupLayer = CdyUi.Stretch(this._bed, "Syrup", 0f, 0f, 0f, 0f);
        this._fx = CdyUi.Stretch(this._bed, "Fx", 0f, 0f, 0f, 0f);
    }

    private void BuildWells()
    {
        float size = CdyConfig.Pitch - WellInset;
        for (int row = 0; row < CdyConfig.Rows; row++)
        {
            for (int col = 0; col < CdyConfig.Cols; col++)
            {
                RectTransform well = CdyUi.At(this._wells, "Well" + col.ToString() + "x" + row.ToString(),
                    CdyConfig.CellX(col), CdyConfig.CellY(row), size, size);
                CdyUi.Plate(well, CdyWidgets.PlateSprite(),
                    CdyPalette.WithAlpha(CdyPalette.Surface, 0.55f), CdyWidgets.ChipRadius);
            }
        }
    }

    private void BuildRing()
    {
        this._ring = CdyUi.At(this._ringLayer, "Pick", CdyConfig.CellX(0), CdyConfig.CellY(0),
            CdyConfig.Pitch, CdyConfig.Pitch);
        CdyUi.Plate(this._ring, CdyWidgets.PlateSprite(), CdyPalette.Blossom, CdyWidgets.ChipRadius);
        RectTransform hole = CdyUi.Stretch(this._ring, "Hole", 8f, 8f, 8f, 8f);
        CdyUi.Plate(hole, CdyWidgets.PlateSprite(), CdyPalette.Surface, CdyWidgets.ChipRadius - 4f);
        this._ring.gameObject.SetActive(false);
    }

    private void BuildTiles()
    {
        for (int i = 0; i < this._tile.Length; i++)
        {
            int col = this._run.Board.ColOf(i);
            int row = this._run.Board.RowOf(i);
            this._tile[i] = this.MakeTile(this._run.Board.KindAt(i), col, row);
            this._kindOf[i] = this._run.Board.KindAt(i);
            this.Listen(this._tile[i], i);
        }
    }

    private void BuildSyrup()
    {
        for (int i = 0; i < this._syrup.Length; i++)
        {
            int col = this._run.Board.ColOf(i);
            int row = this._run.Board.RowOf(i);
            RectTransform rect = CdyUi.At(this._syrupLayer, "Sticky" + i.ToString(),
                CdyConfig.CellX(col), CdyConfig.CellY(row),
                CdyConfig.Pitch - WellInset, CdyConfig.Pitch - WellInset);
            this._syrup[i] = CdyUi.Plate(rect, CdyWidgets.PlateSprite(), CdyPalette.Syrup, CdyWidgets.ChipRadius);
        }

        this.PaintSyrup();
    }

    private RectTransform MakeTile(int kind, int col, int row)
    {
        float art = CdyConfig.TileArt;
        RectTransform tile = CdyUi.At(this._tiles, "Drop" + col.ToString() + "x" + row.ToString(),
            CdyConfig.CellX(col), CdyConfig.CellY(row), art, art);
        this.DressTile(tile, kind);
        return tile;
    }

    private void DressTile(RectTransform tile, int kind)
    {
        CdyArt art = CdyArt.Instance;
        float size = tile.sizeDelta.x;
        Color hue = CdyPalette.Drop(kind);

        RectTransform card = CdyUi.Stretch(tile, "Card", 0f, 0f, 0f, 0f);
        CdyUi.Plate(card, CdyWidgets.PlateSprite(), CdyPalette.WithAlpha(hue, 0.26f), CdyWidgets.ChipRadius);
        CdyUi.TopRule(card, CdyPalette.WithAlpha(Color.white, 0.5f), 4f);

        Sprite face = art == null ? null : art.Drop(kind);
        RectTransform picture = CdyUi.Local(tile, "Art", 0f, 0f, size * ArtShare, size * ArtShare);
        Image image = CdyUi.Picture(picture, face, Color.white);
        if (face == null)
        {
            // No drawn art yet: the drop is still a readable object, built from its own hue
            // and its own shape, rather than an empty square or a white rectangle.
            image.enabled = false;
            RectTransform solid = CdyUi.Local(tile, "Solid", 0f, 0f, size * 0.62f, size * 0.62f);
            CdyWidgets.DrawShape(solid, kind, size * 0.62f, hue);
        }

        if (!CdyStore.ShapeMarkers)
        {
            return;
        }

        RectTransform badge = CdyUi.Local(tile, "Badge", size * BadgeOffset, -size * BadgeOffset,
            size * BadgeShare, size * BadgeShare);
        CdyUi.Plate(badge, CdyWidgets.PlateSprite(), CdyPalette.WithAlpha(Color.white, 0.92f), size * BadgeShare * 0.5f);
        CdyWidgets.DrawShape(badge, kind, size * BadgeShare * 0.66f, CdyPalette.DropWords(kind));
    }

    private void Listen(RectTransform tile, int cell)
    {
        int captured = cell;
        CdyWidgets.HitArea(tile, 0, () => this.Report(captured));
    }

    private void Report(int cell)
    {
        if (this._tapped == null)
        {
            return;
        }

        this._tapped(cell);
    }

    // -- painting -----------------------------------------------------------

    public void PaintSyrup()
    {
        for (int i = 0; i < this._syrup.Length; i++)
        {
            if (this._syrup[i] == null)
            {
                continue;
            }

            int layers = this._run.Board.SyrupAt(i);
            this._syrup[i].enabled = layers > 0;
            this._syrup[i].color = CdyPalette.WithAlpha(CdyPalette.Syrup, layers >= 2 ? 0.82f : 0.45f);
        }
    }

    public void ShowPick(int cell)
    {
        if (this._ring == null)
        {
            return;
        }

        if (cell < 0)
        {
            this._ring.gameObject.SetActive(false);
            return;
        }

        int col = this._run.Board.ColOf(cell);
        int row = this._run.Board.RowOf(cell);
        this._ring.anchoredPosition = new Vector2(CdyConfig.CellX(col), -CdyConfig.CellY(row));
        this._ring.gameObject.SetActive(true);
    }

    /// <summary>Move the ring over a cell for a moment and then take it away - what the hint
    /// does, and what a refused trade does.</summary>
    public System.Collections.IEnumerator Flash(int firstCell, int secondCell, float seconds)
    {
        this.ShowPick(firstCell);
        yield return new WaitForSecondsRealtime(seconds * 0.5f);
        this.ShowPick(secondCell);
        yield return new WaitForSecondsRealtime(seconds * 0.5f);
        this.ShowPick(-1);
    }

    // -- animation ----------------------------------------------------------

    /// <summary>Two drops trading places. The tile objects swap seats in the array as well,
    /// so the view and the grid never disagree about which object is which cell.</summary>
    public System.Collections.IEnumerator Trade(int first, int second, float seconds)
    {
        RectTransform a = this._tile[first];
        RectTransform b = this._tile[second];
        if (a == null || b == null)
        {
            yield break;
        }

        Vector2 homeA = a.anchoredPosition;
        Vector2 homeB = b.anchoredPosition;
        a.SetAsLastSibling();
        float clock = 0f;
        float span = Mathf.Max(0.02f, seconds);
        while (clock < span)
        {
            clock += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(clock / span);
            float eased = 1f - (1f - t) * (1f - t);
            if (a == null || b == null)
            {
                yield break;
            }

            a.anchoredPosition = Vector2.Lerp(homeA, homeB, eased);
            b.anchoredPosition = Vector2.Lerp(homeB, homeA, eased);
            yield return null;
        }

        a.anchoredPosition = homeB;
        b.anchoredPosition = homeA;
        this._tile[first] = b;
        this._tile[second] = a;
        int keep = this._kindOf[first];
        this._kindOf[first] = this._kindOf[second];
        this._kindOf[second] = keep;
    }

    /// <summary>Pop every marked tile at once.</summary>
    public System.Collections.IEnumerator Pop(bool[] marked, float seconds)
    {
        if (marked == null)
        {
            yield break;
        }

        for (int i = 0; i < marked.Length; i++)
        {
            if (!marked[i] || this._tile[i] == null)
            {
                continue;
            }

            this.Run(CdyUi.Burst(this._tile[i], seconds));
            this._tile[i] = null;
            this._kindOf[i] = -1;
        }

        yield return new WaitForSecondsRealtime(seconds);
        this.PaintSyrup();
    }

    /// <summary>
    /// Apply the grid's own collapse plan to the drawn tiles: survivors move down to the
    /// seats the grid gave them, and holes the plan could not fill get a brand new drop
    /// dealt in from above the bed.
    /// </summary>
    public System.Collections.IEnumerator Fall(int[] plan, float seconds)
    {
        RectTransform[] moved = new RectTransform[this._tile.Length];
        int[] kinds = new int[this._tile.Length];
        for (int i = 0; i < moved.Length; i++)
        {
            kinds[i] = -1;
        }

        for (int dest = 0; dest < plan.Length; dest++)
        {
            if (plan[dest] < 0)
            {
                continue;
            }

            moved[dest] = this._tile[plan[dest]];
            kinds[dest] = this._kindOf[plan[dest]];
        }

        for (int dest = 0; dest < moved.Length; dest++)
        {
            if (moved[dest] != null)
            {
                continue;
            }

            int col = this._run.Board.ColOf(dest);
            int row = this._run.Board.RowOf(dest);
            int kind = this._run.Board.KindAt(dest);
            RectTransform fresh = this.MakeTile(kind, col, row);
            fresh.anchoredPosition = new Vector2(CdyConfig.CellX(col),
                -(CdyConfig.BoardTop - CdyConfig.Pitch * (row + 1f)));
            this.Listen(fresh, dest);
            moved[dest] = fresh;
            kinds[dest] = kind;
        }

        this._tile = moved;
        this._kindOf = kinds;

        float span = Mathf.Max(0.02f, seconds);
        Vector2[] from = new Vector2[this._tile.Length];
        Vector2[] to = new Vector2[this._tile.Length];
        for (int i = 0; i < this._tile.Length; i++)
        {
            if (this._tile[i] == null)
            {
                continue;
            }

            from[i] = this._tile[i].anchoredPosition;
            to[i] = new Vector2(CdyConfig.CellX(this._run.Board.ColOf(i)),
                -CdyConfig.CellY(this._run.Board.RowOf(i)));
        }

        float clock = 0f;
        while (clock < span)
        {
            clock += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(clock / span);
            float eased = t * t;
            for (int i = 0; i < this._tile.Length; i++)
            {
                if (this._tile[i] == null)
                {
                    continue;
                }

                this._tile[i].anchoredPosition = Vector2.Lerp(from[i], to[i], eased);
            }

            yield return null;
        }

        for (int i = 0; i < this._tile.Length; i++)
        {
            if (this._tile[i] != null)
            {
                this._tile[i].anchoredPosition = to[i];
            }
        }
    }

    /// <summary>Rebuild every tile from the grid, used after a stir and after the shape
    /// badges are switched on or off.</summary>
    public void Rebuild()
    {
        CdyRouter router = CdyRouter.Instance;
        if (router != null)
        {
            router.UnregisterUnder(this._tiles);
        }

        CdyUi.Clear(this._tiles);
        for (int i = 0; i < this._tile.Length; i++)
        {
            int col = this._run.Board.ColOf(i);
            int row = this._run.Board.RowOf(i);
            this._tile[i] = this.MakeTile(this._run.Board.KindAt(i), col, row);
            this._kindOf[i] = this._run.Board.KindAt(i);
            this.Listen(this._tile[i], i);
        }

        this.PaintSyrup();
        this.ShowPick(-1);
    }

    /// <summary>The chain call-out, floating up out of the bed so a cascade is something the
    /// player watches rather than something they have to infer from a counter.</summary>
    public void CallOut(string text, Color colour)
    {
        CdyArt art = CdyArt.Instance;
        RectTransform rect = CdyUi.At(this._fx, "CallOut", CdyConfig.CanvasHalf,
            (CdyConfig.BoardTop + CdyConfig.BoardBottom) * 0.5f, 740f, 110f);
        TextMeshProUGUI label = CdyUi.Label(rect, art == null ? null : art.Font, text,
            CdyConfig.HeroSize, colour);
        CdyText.SetText(label, text);
        CanvasGroup group = CdyUi.Group(rect.gameObject);
        this.Run(CdyUi.Float(rect, group, 150f, CdyStore.Motion(0.75f)));
    }

    /// <summary>A short flash over the cells a burst reached, so the meter being spent is
    /// visible in the frame rather than only in the numbers.</summary>
    public void Splash(int[] cells)
    {
        if (cells == null)
        {
            return;
        }

        for (int i = 0; i < cells.Length; i++)
        {
            if (cells[i] < 0)
            {
                continue;
            }

            int col = this._run.Board.ColOf(cells[i]);
            int row = this._run.Board.RowOf(cells[i]);
            RectTransform flash = CdyUi.At(this._fx, "Splash" + i.ToString(),
                CdyConfig.CellX(col), CdyConfig.CellY(row), CdyConfig.Pitch, CdyConfig.Pitch);
            CdyUi.Plate(flash, CdyWidgets.PlateSprite(),
                CdyPalette.WithAlpha(Color.white, 0.85f), CdyWidgets.ChipRadius);
            CanvasGroup group = CdyUi.Group(flash.gameObject);
            this.Run(CdyUi.Float(flash, group, 40f, CdyStore.Motion(0.5f)));
        }
    }

    /// <summary>A pinch of visual variety that must never touch the run's own stream.</summary>
    public int Flair(int bound)
    {
        return this._flair.Next(bound);
    }

    /// <summary>
    /// Decorative coroutines run on the game view, because this class is not a MonoBehaviour.
    /// If that view has gone the effect is simply skipped: a flourish is never worth an
    /// exception on the way out of a panel.
    /// </summary>
    private void Run(System.Collections.IEnumerator routine)
    {
        CdyGameView owner = CdyGameView.Instance;
        if (owner == null || !owner.isActiveAndEnabled)
        {
            return;
        }

        owner.StartCoroutine(routine);
    }
}
