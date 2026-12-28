/// <summary>
/// Plays a patch out without a player, so the forge can say how long the recipe really takes
/// before anyone is handed it.
///
/// The line it walks is a plain greedy one: of every trade available, take the one whose
/// first pop gives the most toward the lines of the recipe that are still short, break ties
/// by the syrup it lifts, then let the cascade run and look again. A real player will do
/// better than this on a good board and worse on a bad one, which is exactly what makes it a
/// usable yardstick for a budget.
///
/// It drives the SHIPPED grid and the SHIPPED crediting - CdyBoard and CdyRun, the same two
/// files the view drives - so a patch the forge accepted is a patch the game can finish.
/// Nothing here names an engine type.
/// </summary>
public static class CdySolver
{
    /// <summary>A line that never finished, reported as one move past the cap.</summary>
    public static int Unfinished(int cap)
    {
        return cap + 1;
    }

    /// <summary>
    /// How many swaps the greedy line needs to fill the recipe, or <see cref="Unfinished"/>
    /// when it runs out of room. The bed handed in is copied, so the caller keeps its own.
    /// </summary>
    public static int Line(CdyBoard start, CdyStage stage, int refillSeed, int cap)
    {
        CdyStage capped = new CdyStage().Init(stage.Index, stage.GoalKinds, stage.GoalTargets,
            stage.SyrupGoal, cap, stage.Fallback);
        CdyRun run = new CdyRun().Init(capped, refillSeed, false);
        run.Adopt(start.Copy());
        run.ResolveAll();
        if (run.RecipeFull())
        {
            return 0;
        }

        for (int move = 1; move <= cap; move++)
        {
            int[] swap = Best(run);
            if (swap == null)
            {
                return Unfinished(cap);
            }

            run.Board.Swap(swap[0], swap[1], swap[2], swap[3]);
            run.SpendMove();
            run.ResolveAll();
            if (run.RecipeFull())
            {
                return move;
            }
        }

        return Unfinished(cap);
    }

    /// <summary>
    /// The trade worth making: the one whose immediate pop credits the most toward lines the
    /// recipe is still short of. Syrup counts for a point on top, because a layer lifted is
    /// progress even when the drop above it is one the recipe does not want.
    /// </summary>
    public static int[] Best(CdyRun run)
    {
        int[] swaps = run.Board.LegalSwaps();
        if (swaps.Length == 0)
        {
            return null;
        }

        int[] best = null;
        int bestScore = -1;
        for (int i = 0; i + 3 < swaps.Length; i = i + 4)
        {
            int score = Score(run, swaps[i], swaps[i + 1], swaps[i + 2], swaps[i + 3]);
            if (score <= bestScore)
            {
                continue;
            }

            bestScore = score;
            best = new int[] { swaps[i], swaps[i + 1], swaps[i + 2], swaps[i + 3] };
        }

        return best;
    }

    /// <summary>What one trade is worth, judged on its first pop only. Looking further would
    /// mean guessing the refill, and a yardstick that guesses is not one.</summary>
    private static int Score(CdyRun run, int firstCol, int firstRow, int secondCol, int secondRow)
    {
        CdyBoard probe = run.Board.Copy();
        probe.Swap(firstCol, firstRow, secondCol, secondRow);
        bool[] marked = probe.Matches();
        if (marked == null)
        {
            return 0;
        }

        CdyPop pop = probe.ApplyPop(marked);
        int score = 0;
        for (int slot = 0; slot < run.Stage.GoalSlots; slot++)
        {
            if (run.GoalMet(slot))
            {
                continue;
            }

            int kind = CdyConfig.ClampInt(run.Stage.GoalKinds[slot], 0, CdyConfig.Kinds - 1);
            score = score + pop.ByKind[kind] * 4;
        }

        if (!run.SyrupMet())
        {
            score = score + pop.SyrupStripped * 5;
        }

        return score + pop.Cleared;
    }

    /// <summary>The middle of a set of lines. A median rather than a mean, because one line
    /// that never finished would drag an average far past anything a player sees.</summary>
    public static int Median(int[] values)
    {
        if (values == null || values.Length == 0)
        {
            return 0;
        }

        int[] sorted = new int[values.Length];
        for (int i = 0; i < values.Length; i++)
        {
            sorted[i] = values[i];
        }

        for (int i = 1; i < sorted.Length; i++)
        {
            int keep = sorted[i];
            int at = i - 1;
            while (at >= 0 && sorted[at] > keep)
            {
                sorted[at + 1] = sorted[at];
                at = at - 1;
            }

            sorted[at + 1] = keep;
        }

        return sorted[sorted.Length / 2];
    }
}
