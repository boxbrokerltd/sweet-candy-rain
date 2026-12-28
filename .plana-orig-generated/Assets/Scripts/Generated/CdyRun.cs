/// <summary>
/// One attempt at one patch: the bed, what the recipe still wants, how many swaps are left,
/// the burst meter and the chain.
///
/// It owns the RULES of a round and nothing else - no drawing, no timing, no engine type -
/// so the solver can replay a whole round in a loop while the view replays exactly the same
/// calls one animation at a time. Two copies of the crediting rule is how a board that the
/// forge proved finishable turns out not to be.
///
/// The input lock is NOT kept here. A flag that gates the primary action has to be cleared in
/// the one funnel every return-to-idle path goes through, and that funnel lives in the view.
/// </summary>
public sealed class CdyRun
{
    /// <summary>Round still in play.</summary>
    public static int StateLive { get; } = 0;

    public static int StateWon { get; } = 1;

    public static int StateLost { get; } = 2;

    public CdyStage Stage { get; private set; }

    public CdyBoard Board { get; private set; }

    public int Seed { get; private set; }

    /// <summary>The daily patch is a timed round with no swap budget; a garden patch is a
    /// budgeted round with no clock.</summary>
    public bool Timed { get; private set; }

    public int MovesLeft { get; private set; }

    public float Clock { get; private set; }

    public int[] Credited { get; private set; }

    public int SyrupCredited { get; private set; }

    public int Meter { get; private set; }

    public int Hints { get; private set; }

    /// <summary>Longest cascade of the round, which is what the result card reports.</summary>
    public int BestChain { get; private set; }

    /// <summary>Drops cleared over the whole round, by kind - the numbers the collection
    /// shelves are credited from when the round ends.</summary>
    public int[] Gathered { get; private set; }

    public int Bursts { get; private set; }

    public int Reshuffles { get; private set; }

    public int State { get; private set; }

    private System.Random _rng;

    /// <summary>
    /// <paramref name="refillSeed"/> is the stream the holes are filled from, and the caller
    /// derives it - the forge hands the SAME number to the simulations it judges the patch
    /// with and to the round the player gets, so a line the solver walked is a line the
    /// player can walk.
    /// </summary>
    public CdyRun Init(CdyStage stage, int refillSeed, bool timed)
    {
        this.Stage = stage;
        this.Seed = refillSeed;
        this.Timed = timed;
        this._rng = new System.Random(refillSeed);
        this.Board = new CdyBoard().Init(CdyConfig.Cols, CdyConfig.Rows);
        this.Credited = new int[CdyConfig.Kinds];
        this.Gathered = new int[CdyConfig.Kinds];
        this.MovesLeft = timed ? 0 : stage.Budget;
        this.Clock = timed ? CdyConfig.DailySeconds : 0f;
        this.Hints = CdyConfig.HintCharges;
        this.State = StateLive;
        return this;
    }

    /// <summary>The refill stream. One stream per run, so the same seed replays the same
    /// cascades in the solver, in the harness and on the device.</summary>
    public System.Random Rng
    {
        get { return this._rng; }
    }

    /// <summary>Take the bed the forge dealt, syrup and all, instead of an empty one.</summary>
    public void Adopt(CdyBoard board)
    {
        if (board == null)
        {
            return;
        }

        this.Board = board;
    }

    public bool Live
    {
        get { return this.State == StateLive; }
    }

    public bool Won
    {
        get { return this.State == StateWon; }
    }

    // -- the recipe ---------------------------------------------------------

    public int GoalDone(int slot)
    {
        if (slot < 0 || slot >= this.Stage.GoalSlots)
        {
            return 0;
        }

        int kind = this.Stage.GoalKinds[slot];
        int done = this.Credited[CdyConfig.ClampInt(kind, 0, CdyConfig.Kinds - 1)];
        int want = this.Stage.GoalTargets[slot];
        return done > want ? want : done;
    }

    public bool GoalMet(int slot)
    {
        return this.GoalDone(slot) >= this.Stage.GoalTargets[slot];
    }

    public int SyrupDone()
    {
        int want = this.Stage.SyrupGoal;
        return this.SyrupCredited > want ? want : this.SyrupCredited;
    }

    public bool SyrupMet()
    {
        return this.Stage.SyrupGoal <= 0 || this.SyrupCredited >= this.Stage.SyrupGoal;
    }

    public bool RecipeFull()
    {
        for (int i = 0; i < this.Stage.GoalSlots; i++)
        {
            if (!this.GoalMet(i))
            {
                return false;
            }
        }

        return this.SyrupMet();
    }

    /// <summary>How far through the whole recipe the round is, as a share, for the bar on the
    /// strip.</summary>
    public float RecipeShare()
    {
        int want = this.Stage.TotalWanted();
        if (want <= 0)
        {
            return 1f;
        }

        int done = this.SyrupDone();
        for (int i = 0; i < this.Stage.GoalSlots; i++)
        {
            done = done + this.GoalDone(i);
        }

        return CdyConfig.Clamp(done / (float)want, 0f, 1f);
    }

    // -- a pop --------------------------------------------------------------

    /// <summary>
    /// Credit one cascade step. The chain rises with the step and multiplies what the recipe
    /// is given, which is why a long chain is worth setting up rather than only worth
    /// watching.
    /// </summary>
    public void Credit(CdyPop pop, int cascadeStep)
    {
        if (pop == null)
        {
            return;
        }

        int chain = this.ChainHundredths(cascadeStep);
        if (cascadeStep > this.BestChain)
        {
            this.BestChain = cascadeStep;
        }

        for (int kind = 0; kind < CdyConfig.Kinds && kind < pop.ByKind.Length; kind++)
        {
            int raw = pop.ByKind[kind];
            if (raw <= 0)
            {
                continue;
            }

            this.Gathered[kind] = this.Gathered[kind] + raw;
            this.Credited[kind] = this.Credited[kind] + raw * chain / 100;
        }

        this.SyrupCredited = this.SyrupCredited + pop.SyrupStripped;
        this.AddMeter(pop.Cleared * CdyConfig.MeterPerDrop + (cascadeStep - 1) * CdyConfig.MeterPerCascade);
        this.AddChainTime(cascadeStep);
    }

    public int ChainHundredths(int cascadeStep)
    {
        int step = cascadeStep < 1 ? 1 : cascadeStep;
        int value = 100 + (step - 1) * 50;
        int cap = CdyConfig.ChainCap * 100;
        return value > cap ? cap : value;
    }

    private void AddChainTime(int cascadeStep)
    {
        if (!this.Timed || cascadeStep < 2)
        {
            return;
        }

        this.Clock = CdyConfig.Clamp(this.Clock + CdyConfig.DailyChainBonus, 0f, CdyConfig.DailyCeiling);
    }

    public void AddMeter(int amount)
    {
        this.Meter = CdyConfig.ClampInt(this.Meter + amount, 0, CdyConfig.MeterFull);
    }

    public bool BurstReady
    {
        get { return this.Meter >= CdyConfig.MeterFull; }
    }

    public float MeterShare
    {
        get { return CdyConfig.Clamp(this.Meter / (float)CdyConfig.MeterFull, 0f, 1f); }
    }

    public void SpendBurst()
    {
        this.Meter = 0;
        this.Bursts = this.Bursts + 1;
    }

    public bool SpendHint()
    {
        if (this.Hints <= 0)
        {
            return false;
        }

        this.Hints = this.Hints - 1;
        return true;
    }

    public void NoteReshuffle()
    {
        this.Reshuffles = this.Reshuffles + 1;
    }

    // -- the clock and the budget -------------------------------------------

    public void SpendMove()
    {
        if (this.Timed)
        {
            return;
        }

        this.MovesLeft = this.MovesLeft - 1;
        if (this.MovesLeft < 0)
        {
            this.MovesLeft = 0;
        }
    }

    public void TickClock(float seconds)
    {
        if (!this.Timed)
        {
            return;
        }

        this.Clock = CdyConfig.Clamp(this.Clock - seconds, 0f, CdyConfig.DailyCeiling);
    }

    /// <summary>
    /// Settle the round after the bed has stopped moving. A budgeted round can only end on a
    /// finished recipe or an empty budget, so a player who never touches the screen is never
    /// thrown out of it; a timed round ends when its clock does.
    /// </summary>
    public void Settle()
    {
        if (this.State != StateLive)
        {
            return;
        }

        if (this.RecipeFull())
        {
            this.State = StateWon;
            return;
        }

        if (this.Timed)
        {
            if (this.Clock <= 0f)
            {
                this.State = StateLost;
            }

            return;
        }

        if (this.MovesLeft <= 0)
        {
            this.State = StateLost;
        }
    }

    public int Stars()
    {
        if (!this.Won)
        {
            return 0;
        }

        if (this.Timed)
        {
            return 3;
        }

        return CdyConfig.StarsFor(this.Stage.Budget, this.MovesLeft);
    }

    /// <summary>Swaps left over at the finish. They are the leftover fizz the result card
    /// pays out, and they are the reason a comfortable clear is worth more than a narrow one.</summary>
    public int Leftover()
    {
        return this.Won && !this.Timed ? this.MovesLeft : 0;
    }

    // -- the burst ----------------------------------------------------------

    /// <summary>
    /// Where the burst lands: the stickiest cells first, so the meter is the answer to a heavy
    /// syrup patch. With no syrup left on the bed it falls on the drops the recipe is still
    /// shortest of, so the key always does something a screenshot can show.
    /// </summary>
    public int[] BurstTargets()
    {
        int reach = CdyConfig.BurstReach;
        int[] picked = new int[reach];
        for (int i = 0; i < reach; i++)
        {
            picked[i] = -1;
        }

        int found = this.PickBySyrup(picked, reach);
        if (found == 0)
        {
            found = this.PickByNeed(picked, reach);
        }

        int[] result = new int[found];
        for (int i = 0; i < found; i++)
        {
            result[i] = picked[i];
        }

        return result;
    }

    private int PickBySyrup(int[] picked, int reach)
    {
        int found = 0;
        for (int layers = 2; layers >= 1; layers--)
        {
            for (int i = 0; i < this.Board.Cells && found < reach; i++)
            {
                if (this.Board.SyrupAt(i) != layers)
                {
                    continue;
                }

                picked[found] = i;
                found = found + 1;
            }
        }

        return found;
    }

    private int PickByNeed(int[] picked, int reach)
    {
        int kind = this.NeediestKind();
        int found = 0;
        for (int i = 0; i < this.Board.Cells && found < reach; i++)
        {
            if (this.Board.KindAt(i) != kind)
            {
                continue;
            }

            picked[found] = i;
            found = found + 1;
        }

        for (int i = 0; i < this.Board.Cells && found < reach; i++)
        {
            if (this.Board.KindAt(i) < 0)
            {
                continue;
            }

            bool already = false;
            for (int j = 0; j < found; j++)
            {
                if (picked[j] == i)
                {
                    already = true;
                }
            }

            if (already)
            {
                continue;
            }

            picked[found] = i;
            found = found + 1;
        }

        return found;
    }

    /// <summary>The recipe line that is furthest from done.</summary>
    public int NeediestKind()
    {
        int best = this.Stage.GoalSlots > 0 ? this.Stage.GoalKinds[0] : 0;
        int gap = -1;
        for (int i = 0; i < this.Stage.GoalSlots; i++)
        {
            int left = this.Stage.GoalTargets[i] - this.GoalDone(i);
            if (left > gap)
            {
                gap = left;
                best = this.Stage.GoalKinds[i];
            }
        }

        return CdyConfig.ClampInt(best, 0, CdyConfig.Kinds - 1);
    }

    /// <summary>
    /// Spend a full meter on the bed: the marked cells pop at once, outside the move budget.
    /// It credits like a first cascade step, so a burst is worth about what a plain match of
    /// the same size is - the value of the meter is in reaching syrup a swap cannot.
    /// </summary>
    public CdyPop ApplyBurst(int[] targets)
    {
        bool[] marked = new bool[this.Board.Cells];
        if (targets != null)
        {
            for (int i = 0; i < targets.Length; i++)
            {
                if (targets[i] >= 0 && targets[i] < marked.Length)
                {
                    marked[targets[i]] = true;
                }
            }
        }

        CdyPop pop = this.Board.ApplyPop(marked);
        this.Credit(pop, 1);
        this.SpendBurst();
        return pop;
    }

    // -- the whole round, for the forge and the solver -----------------------

    /// <summary>
    /// Run the bed to a standstill, crediting every cascade step on the way, and return how
    /// many steps it took. The view calls the same four grid operations one at a time with an
    /// animation between them; this is that loop with the animation taken out.
    /// </summary>
    public int ResolveAll()
    {
        int step = 0;
        for (int guard = 0; guard < 64; guard++)
        {
            bool[] marked = this.Board.Matches();
            if (marked == null)
            {
                break;
            }

            step = step + 1;
            CdyPop pop = this.Board.ApplyPop(marked);
            this.Credit(pop, step);
            this.Board.Collapse();
            this.Board.Refill(this._rng);
        }

        this.EnsurePlayable();
        return step;
    }

    /// <summary>A settled bed with no trade on it is stirred rather than lost. It costs no
    /// move, which is why it can never be the thing that ends a round.</summary>
    public void EnsurePlayable()
    {
        for (int guard = 0; guard < 4; guard++)
        {
            if (this.Board.AnyLegalSwap())
            {
                return;
            }

            this.Board.Reshuffle(this._rng);
            this.NoteReshuffle();
        }
    }
}
