/// <summary>
/// What one patch asks for: which drop kinds its recipe wants, how many of each, how much
/// syrup is stuck to the bed, and how many swaps the player gets.
///
/// It is a plain data object with no engine type in sight, built by the forge and handed to
/// the run whole. There is no constructor anywhere in this project, so it is filled by an
/// Init that returns itself.
/// </summary>
public sealed class CdyStage
{
    /// <summary>Patch number, 1 based.</summary>
    public int Index { get; private set; }

    /// <summary>Drop kinds the recipe names, in the order the objective strip shows them.</summary>
    public int[] GoalKinds { get; private set; }

    public int[] GoalTargets { get; private set; }

    /// <summary>Syrup layers the recipe also asks to be stripped, or zero when the patch has
    /// no syrup at all.</summary>
    public int SyrupGoal { get; private set; }

    public int Budget { get; private set; }

    /// <summary>True when the forge shipped the written fallback rather than a solved patch.
    /// It is a guarantee, not the game, and the run records it so a sweep can count it.</summary>
    public bool Fallback { get; private set; }

    public CdyStage Init(int index, int[] kinds, int[] targets, int syrupGoal, int budget, bool fallback)
    {
        this.Index = index;
        this.GoalKinds = kinds;
        this.GoalTargets = targets;
        this.SyrupGoal = syrupGoal;
        this.Budget = budget;
        this.Fallback = fallback;
        return this;
    }

    public int GoalSlots
    {
        get { return this.GoalKinds == null ? 0 : this.GoalKinds.Length; }
    }

    /// <summary>Total work the recipe represents, used to size the solved budget.</summary>
    public int TotalWanted()
    {
        int total = this.SyrupGoal;
        for (int i = 0; i < this.GoalSlots; i++)
        {
            total = total + this.GoalTargets[i];
        }

        return total;
    }

    public string RecipeName()
    {
        return CdyConfig.RecipeOf(this.Index);
    }

    /// <summary>The recipe line as the strip and the result card both say it.</summary>
    public string GoalLabel(int slot)
    {
        if (slot < 0 || slot >= this.GoalSlots)
        {
            return "";
        }

        return CdyConfig.DropNames[CdyConfig.ClampInt(this.GoalKinds[slot], 0, CdyConfig.Kinds - 1)];
    }
}
