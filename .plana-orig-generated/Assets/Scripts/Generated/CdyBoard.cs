/// <summary>
/// The garden bed: a grid of drop kinds with a syrup layer count under each cell, and the
/// four operations a match round is made of - find the runs, pop them, let the rest fall,
/// refill from the top.
///
/// Nothing here names an engine type. The view drives these four calls one at a time so it
/// can animate between them, and the solver drives exactly the same four in a loop with no
/// animation at all - so "the patch is finishable" is proved against the code that ships
/// rather than against a second copy written for a test.
///
/// Syrup rule: a matched drop is ALWAYS cleared, and if it was sitting on syrup that syrup
/// loses one layer with it. A rule that kept the drop instead would leave the same run on the
/// board after the pop, and the cascade would never end.
/// </summary>
public sealed class CdyBoard
{
    public int Cols { get; private set; }

    public int Rows { get; private set; }

    private int[] _kind;
    private int[] _syrup;

    public CdyBoard Init(int cols, int rows)
    {
        this.Cols = cols;
        this.Rows = rows;
        this._kind = new int[cols * rows];
        this._syrup = new int[cols * rows];
        for (int i = 0; i < this._kind.Length; i++)
        {
            this._kind[i] = -1;
        }

        return this;
    }

    public int Cells
    {
        get { return this.Cols * this.Rows; }
    }

    public int At(int col, int row)
    {
        return row * this.Cols + col;
    }

    public int ColOf(int index)
    {
        return index % this.Cols;
    }

    public int RowOf(int index)
    {
        return index / this.Cols;
    }

    public bool Inside(int col, int row)
    {
        return col >= 0 && row >= 0 && col < this.Cols && row < this.Rows;
    }

    public int Kind(int col, int row)
    {
        if (!this.Inside(col, row))
        {
            return -1;
        }

        return this._kind[this.At(col, row)];
    }

    public int KindAt(int index)
    {
        if (index < 0 || index >= this._kind.Length)
        {
            return -1;
        }

        return this._kind[index];
    }

    public void SetKind(int col, int row, int kind)
    {
        if (!this.Inside(col, row))
        {
            return;
        }

        this._kind[this.At(col, row)] = kind;
    }

    public int Syrup(int col, int row)
    {
        if (!this.Inside(col, row))
        {
            return 0;
        }

        return this._syrup[this.At(col, row)];
    }

    public int SyrupAt(int index)
    {
        if (index < 0 || index >= this._syrup.Length)
        {
            return 0;
        }

        return this._syrup[index];
    }

    public void SetSyrup(int col, int row, int layers)
    {
        if (!this.Inside(col, row))
        {
            return;
        }

        this._syrup[this.At(col, row)] = layers;
    }

    public int SyrupTotal()
    {
        int total = 0;
        for (int i = 0; i < this._syrup.Length; i++)
        {
            total = total + this._syrup[i];
        }

        return total;
    }

    public CdyBoard Copy()
    {
        CdyBoard other = new CdyBoard().Init(this.Cols, this.Rows);
        for (int i = 0; i < this._kind.Length; i++)
        {
            other._kind[i] = this._kind[i];
            other._syrup[i] = this._syrup[i];
        }

        return other;
    }

    // -- matching -----------------------------------------------------------

    /// <summary>Every cell that sits in a run of three or more, or null when the bed is
    /// settled. Null rather than an all-false array so a caller cannot forget to check.</summary>
    public bool[] Matches()
    {
        bool[] marked = new bool[this.Cells];
        bool any = false;
        any = this.MarkRows(marked) || any;
        any = this.MarkCols(marked) || any;
        return any ? marked : null;
    }

    private bool MarkRows(bool[] marked)
    {
        bool any = false;
        for (int row = 0; row < this.Rows; row++)
        {
            int run = 1;
            for (int col = 1; col <= this.Cols; col++)
            {
                bool same = col < this.Cols
                    && this.Kind(col, row) >= 0
                    && this.Kind(col, row) == this.Kind(col - 1, row);
                if (same)
                {
                    run = run + 1;
                    continue;
                }

                if (run >= 3)
                {
                    any = true;
                    for (int back = col - run; back < col; back++)
                    {
                        marked[this.At(back, row)] = true;
                    }
                }

                run = 1;
            }
        }

        return any;
    }

    private bool MarkCols(bool[] marked)
    {
        bool any = false;
        for (int col = 0; col < this.Cols; col++)
        {
            int run = 1;
            for (int row = 1; row <= this.Rows; row++)
            {
                bool same = row < this.Rows
                    && this.Kind(col, row) >= 0
                    && this.Kind(col, row) == this.Kind(col, row - 1);
                if (same)
                {
                    run = run + 1;
                    continue;
                }

                if (run >= 3)
                {
                    any = true;
                    for (int back = row - run; back < row; back++)
                    {
                        marked[this.At(col, back)] = true;
                    }
                }

                run = 1;
            }
        }

        return any;
    }

    /// <summary>Clear every marked cell and take one syrup layer with each of them.</summary>
    public CdyPop ApplyPop(bool[] marked)
    {
        int[] byKind = new int[CdyConfig.Kinds];
        int cleared = 0;
        int stripped = 0;
        if (marked == null)
        {
            return new CdyPop().Init(0, 0, byKind);
        }

        for (int i = 0; i < marked.Length; i++)
        {
            if (!marked[i])
            {
                continue;
            }

            int kind = this._kind[i];
            if (kind < 0)
            {
                continue;
            }

            if (kind < byKind.Length)
            {
                byKind[kind] = byKind[kind] + 1;
            }

            cleared = cleared + 1;
            this._kind[i] = -1;
            if (this._syrup[i] > 0)
            {
                this._syrup[i] = this._syrup[i] - 1;
                stripped = stripped + 1;
            }
        }

        return new CdyPop().Init(cleared, stripped, byKind);
    }

    /// <summary>
    /// Let everything fall into the holes. The plan it returns says, for every destination
    /// cell, which cell its drop came from, or -1 when that cell has to be filled from above
    /// the top of the bed - so the view can move the very same tiles the grid moved instead
    /// of rebuilding the board and losing every animation.
    /// </summary>
    public int[] Collapse()
    {
        int[] from = new int[this.Cells];
        for (int i = 0; i < from.Length; i++)
        {
            from[i] = -1;
        }

        for (int col = 0; col < this.Cols; col++)
        {
            int write = this.Rows - 1;
            for (int row = this.Rows - 1; row >= 0; row--)
            {
                int source = this.At(col, row);
                if (this._kind[source] < 0)
                {
                    continue;
                }

                int target = this.At(col, write);
                from[target] = source;
                write = write - 1;
            }
        }

        int[] moved = new int[this.Cells];
        for (int i = 0; i < moved.Length; i++)
        {
            moved[i] = -1;
        }

        for (int i = 0; i < from.Length; i++)
        {
            if (from[i] >= 0)
            {
                moved[i] = this._kind[from[i]];
            }
        }

        for (int i = 0; i < this._kind.Length; i++)
        {
            this._kind[i] = moved[i];
        }

        return from;
    }

    /// <summary>Fill every hole left by the collapse with a fresh drop.</summary>
    public void Refill(System.Random rng)
    {
        for (int i = 0; i < this._kind.Length; i++)
        {
            if (this._kind[i] < 0)
            {
                this._kind[i] = rng.Next(CdyConfig.Kinds);
            }
        }
    }

    // -- swaps --------------------------------------------------------------

    public bool Adjacent(int firstCol, int firstRow, int secondCol, int secondRow)
    {
        int dx = firstCol - secondCol;
        int dy = firstRow - secondRow;
        if (dx < 0)
        {
            dx = -dx;
        }

        if (dy < 0)
        {
            dy = -dy;
        }

        return dx + dy == 1;
    }

    public void Swap(int firstCol, int firstRow, int secondCol, int secondRow)
    {
        int a = this.At(firstCol, firstRow);
        int b = this.At(secondCol, secondRow);
        int keep = this._kind[a];
        this._kind[a] = this._kind[b];
        this._kind[b] = keep;
    }

    /// <summary>A swap is legal when the two cells touch and the trade leaves at least one of
    /// them inside a run.</summary>
    public bool LegalSwap(int firstCol, int firstRow, int secondCol, int secondRow)
    {
        if (!this.Inside(firstCol, firstRow) || !this.Inside(secondCol, secondRow))
        {
            return false;
        }

        if (!this.Adjacent(firstCol, firstRow, secondCol, secondRow))
        {
            return false;
        }

        this.Swap(firstCol, firstRow, secondCol, secondRow);
        bool made = this.RunThrough(firstCol, firstRow) || this.RunThrough(secondCol, secondRow);
        this.Swap(firstCol, firstRow, secondCol, secondRow);
        return made;
    }

    /// <summary>Does the drop at this cell sit in a run of three or more?</summary>
    public bool RunThrough(int col, int row)
    {
        int kind = this.Kind(col, row);
        if (kind < 0)
        {
            return false;
        }

        int across = 1 + this.Reach(col, row, -1, 0, kind) + this.Reach(col, row, 1, 0, kind);
        if (across >= 3)
        {
            return true;
        }

        int down = 1 + this.Reach(col, row, 0, -1, kind) + this.Reach(col, row, 0, 1, kind);
        return down >= 3;
    }

    private int Reach(int col, int row, int stepCol, int stepRow, int kind)
    {
        int count = 0;
        int c = col + stepCol;
        int r = row + stepRow;
        while (this.Inside(c, r) && this.Kind(c, r) == kind)
        {
            count = count + 1;
            c = c + stepCol;
            r = r + stepRow;
        }

        return count;
    }

    /// <summary>Every legal swap on the bed, each as four numbers: from column, from row, to
    /// column, to row. Only right and down neighbours are tried, so no pair is listed twice.</summary>
    public int[] LegalSwaps()
    {
        int[] buffer = new int[this.Cells * 8];
        int used = 0;
        for (int row = 0; row < this.Rows; row++)
        {
            for (int col = 0; col < this.Cols; col++)
            {
                if (col + 1 < this.Cols && this.LegalSwap(col, row, col + 1, row))
                {
                    buffer[used] = col;
                    buffer[used + 1] = row;
                    buffer[used + 2] = col + 1;
                    buffer[used + 3] = row;
                    used = used + 4;
                }

                if (row + 1 < this.Rows && this.LegalSwap(col, row, col, row + 1))
                {
                    buffer[used] = col;
                    buffer[used + 1] = row;
                    buffer[used + 2] = col;
                    buffer[used + 3] = row + 1;
                    used = used + 4;
                }
            }
        }

        int[] result = new int[used];
        for (int i = 0; i < used; i++)
        {
            result[i] = buffer[i];
        }

        return result;
    }

    public bool AnyLegalSwap()
    {
        return this.LegalSwaps().Length > 0;
    }

    public bool AnyMatch()
    {
        return this.Matches() != null;
    }

    /// <summary>
    /// Deal a settled bed: no run already on it, and at least one trade available. A cell is
    /// only ever given a kind that does not complete a run with the two neighbours already
    /// placed to its left and above it, so the "no run" half needs no retries at all.
    /// </summary>
    public void Deal(System.Random rng)
    {
        for (int attempt = 0; attempt < 40; attempt++)
        {
            this.DealOnce(rng);
            if (this.AnyLegalSwap())
            {
                return;
            }
        }
    }

    private void DealOnce(System.Random rng)
    {
        for (int row = 0; row < this.Rows; row++)
        {
            for (int col = 0; col < this.Cols; col++)
            {
                this.SetKind(col, row, this.SafeKind(rng, col, row));
            }
        }
    }

    private int SafeKind(System.Random rng, int col, int row)
    {
        int first = rng.Next(CdyConfig.Kinds);
        for (int step = 0; step < CdyConfig.Kinds; step++)
        {
            int kind = (first + step) % CdyConfig.Kinds;
            bool acrossRun = col >= 2
                && this.Kind(col - 1, row) == kind
                && this.Kind(col - 2, row) == kind;
            bool downRun = row >= 2
                && this.Kind(col, row - 1) == kind
                && this.Kind(col, row - 2) == kind;
            if (!acrossRun && !downRun)
            {
                return kind;
            }
        }

        return first;
    }

    /// <summary>
    /// Stir a dead bed back to life without charging a move: the same drops, dealt again into
    /// the same cells. Syrup does not move, because the syrup is stuck to the bed and not to
    /// the drops.
    /// </summary>
    public bool Reshuffle(System.Random rng)
    {
        int[] bag = new int[this.Cells];
        for (int i = 0; i < bag.Length; i++)
        {
            bag[i] = this._kind[i];
        }

        for (int attempt = 0; attempt < CdyConfig.ReshuffleTries; attempt++)
        {
            for (int i = bag.Length - 1; i > 0; i--)
            {
                int pick = rng.Next(i + 1);
                int keep = bag[i];
                bag[i] = bag[pick];
                bag[pick] = keep;
            }

            for (int i = 0; i < bag.Length; i++)
            {
                this._kind[i] = bag[i];
            }

            if (!this.AnyMatch() && this.AnyLegalSwap())
            {
                return true;
            }
        }

        this.Deal(rng);
        return this.AnyLegalSwap();
    }
}
