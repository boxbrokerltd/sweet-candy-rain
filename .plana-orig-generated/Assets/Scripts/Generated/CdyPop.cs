/// <summary>
/// What one pop of the board produced: how many drops left the bed, how many of each kind,
/// and how many syrup layers went with them.
///
/// It is handed back whole so the run credits the recipe from exactly the numbers the grid
/// counted, rather than from a second count taken while the view animates.
/// </summary>
public sealed class CdyPop
{
    public int Cleared { get; private set; }

    public int SyrupStripped { get; private set; }

    /// <summary>Drops cleared, by kind. Length is always CdyConfig.Kinds.</summary>
    public int[] ByKind { get; private set; }

    public CdyPop Init(int cleared, int syrupStripped, int[] byKind)
    {
        this.Cleared = cleared;
        this.SyrupStripped = syrupStripped;
        this.ByKind = byKind;
        return this;
    }

    public bool Empty
    {
        get { return this.Cleared == 0 && this.SyrupStripped == 0; }
    }

    /// <summary>The kind this pop was mostly made of, which is the one a chain credits its
    /// bonus to. Minus one when nothing was cleared at all.</summary>
    public int DominantKind()
    {
        if (this.ByKind == null)
        {
            return -1;
        }

        int best = -1;
        int bestCount = 0;
        for (int i = 0; i < this.ByKind.Length; i++)
        {
            if (this.ByKind[i] > bestCount)
            {
                bestCount = this.ByKind[i];
                best = i;
            }
        }

        return best;
    }
}
