/// <summary>
/// Deals a patch, and refuses to hand one over until it has watched the solver finish it.
///
/// Nothing about a round is written out as coordinates. The kinds the recipe asks for, where
/// the syrup is stuck and how the bed is dealt all come from one seed built out of the patch
/// number and the attempt number, so two visits to the same patch are two different gardens
/// rather than the same picture twice.
///
/// The budget is MEASURED, not guessed: the solver walks the bed a dozen times from different
/// refill streams, and the swap budget is the middle of those lines with half again on top.
/// A bed that half the lines cannot finish inside that budget is thrown away and another is
/// dealt. After the last try the written fallback bed ships instead - a guarantee, never the
/// game, and the run says so, so a sweep can count how often it happens.
///
/// Nothing here names an engine type.
/// </summary>
public static class CdyForge
{
    /// <summary>
    /// The written fallback bed: six columns by seven rows, no run already on it. It is the
    /// one layout in this project that is not dealt, and it exists so that a patch can never
    /// come back empty.
    /// </summary>
    public static int[] FallbackBed { get; } = new int[]
    {
        1, 0, 2, 3, 3, 2,
        1, 4, 0, 3, 0, 1,
        2, 4, 3, 4, 1, 3,
        3, 3, 4, 0, 0, 1,
        3, 0, 3, 1, 4, 4,
        2, 3, 3, 0, 4, 4,
        4, 0, 2, 2, 1, 0,
    };

    /// <summary>The stream the holes of a round are filled from, derived once so the
    /// simulations and the round the player gets share it.</summary>
    public static int RefillSeed(int stage, int attempt)
    {
        return CdyConfig.Seed(stage, attempt) ^ 0x5f3a91;
    }

    /// <summary>
    /// A ready round for a garden patch: a bed, a recipe, a measured budget and the refill
    /// stream the budget was measured against.
    /// </summary>
    public static CdyRun Build(int stage, int attempt)
    {
        int index = CdyConfig.ClampInt(stage, 1, CdyConfig.StageCount);
        int seed = CdyConfig.Seed(index, attempt);
        int refill = RefillSeed(index, attempt);
        System.Random layout = new System.Random(seed);

        int[] kinds = PickKinds(index, layout);
        int[] targets = PickTargets(index, kinds.Length);
        int syrupGoal = CdyConfig.SyrupTiles(index) + CdyConfig.SyrupDoubles(index);

        for (int attemptAt = 0; attemptAt < CdyConfig.ForgeTries; attemptAt++)
        {
            CdyBoard bed = Deal(index, layout);
            CdyStage probe = new CdyStage().Init(index, kinds, targets, syrupGoal,
                CdyConfig.BudgetCeiling, false);
            int[] lines = Walk(bed, probe, refill);
            int budget = Budget(lines);
            if (budget <= 0)
            {
                continue;
            }

            if (!Accepts(lines, budget))
            {
                continue;
            }

            CdyStage ready = new CdyStage().Init(index, kinds, targets, syrupGoal, budget, false);
            return Open(ready, bed, refill, false);
        }

        return Fallback(index, kinds, refill);
    }

    /// <summary>
    /// The daily round: one ingredient, a clock instead of a budget, and a bed dealt from the
    /// day itself so every player on a given day plays the same garden. It needs no solver -
    /// a timed round cannot run out of moves, and the clock is the whole of its difficulty.
    /// </summary>
    public static CdyRun Daily(int dayIndex)
    {
        int seed = (dayIndex * 2749) ^ 0x1d7b3;
        System.Random layout = new System.Random(seed);
        int kind = DailyKind(dayIndex);
        int[] kinds = new int[] { kind };
        int[] targets = new int[] { CdyConfig.DailyTarget };
        CdyStage stage = new CdyStage().Init(1, kinds, targets, 0, 0, false);
        CdyBoard bed = new CdyBoard().Init(CdyConfig.Cols, CdyConfig.Rows);
        bed.Deal(layout);
        return Open(stage, bed, seed ^ 0x5f3a91, true);
    }

    /// <summary>The ingredient the day asks for, and the one every shelf credits twice.</summary>
    public static int DailyKind(int dayIndex)
    {
        int at = dayIndex % CdyConfig.Kinds;
        if (at < 0)
        {
            at = at + CdyConfig.Kinds;
        }

        return at;
    }

    private static CdyRun Open(CdyStage stage, CdyBoard bed, int refill, bool timed)
    {
        CdyRun run = new CdyRun().Init(stage, refill, timed);
        run.Adopt(bed);
        run.EnsurePlayable();
        return run;
    }

    /// <summary>Which drops this patch's recipe names. They are drawn without repeats, so a
    /// three line recipe is never two lines of the same thing.</summary>
    private static int[] PickKinds(int stage, System.Random layout)
    {
        int wanted = CdyConfig.GoalCount(stage);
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

        int[] kinds = new int[wanted];
        for (int i = 0; i < wanted; i++)
        {
            kinds[i] = bag[i];
        }

        return kinds;
    }

    private static int[] PickTargets(int stage, int slots)
    {
        int[] targets = new int[slots];
        for (int i = 0; i < slots; i++)
        {
            targets[i] = CdyConfig.GoalTarget(stage, i);
        }

        return targets;
    }

    /// <summary>A fresh bed with this patch's syrup stuck to it.</summary>
    private static CdyBoard Deal(int stage, System.Random layout)
    {
        CdyBoard bed = new CdyBoard().Init(CdyConfig.Cols, CdyConfig.Rows);
        bed.Deal(layout);
        Stick(bed, stage, layout);
        return bed;
    }

    /// <summary>
    /// Syrup lands on cells the layout stream picks, never on written coordinates, and the
    /// thickest layers come first so a patch's hardest corner moves with its seed.
    /// </summary>
    private static void Stick(CdyBoard bed, int stage, System.Random layout)
    {
        int count = CdyConfig.SyrupTiles(stage);
        if (count <= 0)
        {
            return;
        }

        int doubles = CdyConfig.SyrupDoubles(stage);
        int[] order = new int[bed.Cells];
        for (int i = 0; i < order.Length; i++)
        {
            order[i] = i;
        }

        for (int i = order.Length - 1; i > 0; i--)
        {
            int pick = layout.Next(i + 1);
            int keep = order[i];
            order[i] = order[pick];
            order[pick] = keep;
        }

        for (int i = 0; i < count && i < order.Length; i++)
        {
            int cell = order[i];
            int layers = i < doubles ? 2 : 1;
            bed.SetSyrup(bed.ColOf(cell), bed.RowOf(cell), layers);
        }
    }

    /// <summary>Every simulated line, the first of them on the very stream the player will
    /// get.</summary>
    private static int[] Walk(CdyBoard bed, CdyStage probe, int refill)
    {
        int[] lines = new int[CdyConfig.ForgeSims];
        for (int i = 0; i < lines.Length; i++)
        {
            int stream = i == 0 ? refill : refill + i * 7919;
            lines[i] = CdySolver.Line(bed, probe, stream, CdyConfig.BudgetCeiling);
        }

        return lines;
    }

    /// <summary>
    /// The budget: the middle finished line with half again on top, held inside the band. A
    /// bed fewer than half the lines could finish even at the ceiling is refused outright -
    /// it has no budget worth computing.
    /// </summary>
    private static int Budget(int[] lines)
    {
        int finished = 0;
        for (int i = 0; i < lines.Length; i++)
        {
            if (lines[i] <= CdyConfig.BudgetCeiling)
            {
                finished = finished + 1;
            }
        }

        if (finished * 2 < lines.Length)
        {
            return 0;
        }

        int[] done = new int[finished];
        int at = 0;
        for (int i = 0; i < lines.Length; i++)
        {
            if (lines[i] <= CdyConfig.BudgetCeiling)
            {
                done[at] = lines[i];
                at = at + 1;
            }
        }

        int middle = CdySolver.Median(done);
        int grown = (middle * 16 + 9) / 10;

        // The stream the player actually gets is never the one left short. If that line runs
        // longer than the middle of the set, the budget is taken from IT plus a swap of
        // slack, so a bed is only thrown away when even the ceiling could not hold it.
        int own = lines[0];
        if (own <= CdyConfig.BudgetCeiling && own + 2 > grown)
        {
            grown = own + 2;
        }

        return CdyConfig.ClampInt(grown, CdyConfig.BudgetFloor, CdyConfig.BudgetCeiling);
    }

    /// <summary>
    /// Two conditions, and the second is the one that matters. Half the simulated lines must
    /// land inside the budget, AND the line walked on the stream the PLAYER will actually get
    /// must land inside it too. Judging a patch only on the average of streams nobody plays
    /// is how a quarter of all rounds come to be unwinnable by the yardstick that sized them.
    /// </summary>
    private static bool Accepts(int[] lines, int budget)
    {
        if (lines.Length == 0 || lines[0] > budget)
        {
            return false;
        }

        int within = 0;
        for (int i = 0; i < lines.Length; i++)
        {
            if (lines[i] <= budget)
            {
                within = within + 1;
            }
        }

        return within >= (int)(lines.Length * CdyConfig.ForgeAcceptShare);
    }

    /// <summary>
    /// The guarantee. The written bed, no syrup, the recipe cut back to something the ceiling
    /// budget clears comfortably, and a flag on the stage so this is countable rather than
    /// invisible.
    /// </summary>
    private static CdyRun Fallback(int stage, int[] kinds, int refill)
    {
        CdyBoard bed = new CdyBoard().Init(CdyConfig.Cols, CdyConfig.Rows);
        for (int row = 0; row < CdyConfig.Rows; row++)
        {
            for (int col = 0; col < CdyConfig.Cols; col++)
            {
                bed.SetKind(col, row, FallbackBed[row * CdyConfig.Cols + col]);
            }
        }

        int[] targets = new int[kinds.Length];
        for (int i = 0; i < targets.Length; i++)
        {
            targets[i] = CdyConfig.SmallerInt(CdyConfig.GoalTarget(stage, i), 8);
        }

        CdyStage spec = new CdyStage().Init(stage, kinds, targets, 0, CdyConfig.BudgetCeiling, true);
        return Open(spec, bed, refill, false);
    }
}
