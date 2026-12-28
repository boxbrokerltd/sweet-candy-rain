using UnityEngine;

/// <summary>
/// Everything the garden remembers between sessions, kept in PlayerPrefs and written the
/// moment it changes, so a force-stop never costs a star.
///
/// It is entirely local: no account, no server, no network call anywhere in this project.
/// Every value is read through a method here rather than from a key spelled out at a call
/// site, because two spellings of one key is how a counter comes to disagree with itself on
/// two screens.
/// </summary>
public static class CdyStore
{
    private static string KeyStage { get { return "cdy.stage"; } }

    private static string KeyStars { get { return "cdy.stars."; } }

    private static string KeyRecipe { get { return "cdy.recipe."; } }

    private static string KeyGathered { get { return "cdy.gathered."; } }

    private static string KeyDecor { get { return "cdy.decor."; } }

    private static string KeySpent { get { return "cdy.spent"; } }

    private static string KeyDailyDay { get { return "cdy.daily.day"; } }

    private static string KeyDailyBest { get { return "cdy.daily.best"; } }

    private static string KeyShapes { get { return "cdy.opt.shapes"; } }

    private static string KeyHint { get { return "cdy.opt.hint"; } }

    private static string KeyMotion { get { return "cdy.opt.motion"; } }

    private static string KeySeeded { get { return "cdy.seeded"; } }

    // -- progress -----------------------------------------------------------

    /// <summary>The furthest patch opened, which is the one the hub's PLAY key enters.</summary>
    public static int Stage
    {
        get { return CdyConfig.ClampInt(PlayerPrefs.GetInt(KeyStage, 1), 1, CdyConfig.StageCount); }
    }

    public static void Unlock(int stage)
    {
        int wanted = CdyConfig.ClampInt(stage, 1, CdyConfig.StageCount);
        if (wanted <= Stage)
        {
            return;
        }

        PlayerPrefs.SetInt(KeyStage, wanted);
        PlayerPrefs.Save();
    }

    public static bool Unlocked(int stage)
    {
        return stage <= Stage;
    }

    public static int StarsOn(int stage)
    {
        return CdyConfig.ClampInt(PlayerPrefs.GetInt(KeyStars + stage.ToString(), 0), 0, 3);
    }

    /// <summary>A patch keeps its BEST result, so replaying it can only ever help.</summary>
    public static void RecordStars(int stage, int stars)
    {
        if (stars <= StarsOn(stage))
        {
            return;
        }

        PlayerPrefs.SetInt(KeyStars + stage.ToString(), CdyConfig.ClampInt(stars, 0, 3));
        PlayerPrefs.Save();
    }

    public static int TotalStars()
    {
        int total = 0;
        for (int stage = 1; stage <= CdyConfig.StageCount; stage++)
        {
            total = total + StarsOn(stage);
        }

        return total;
    }

    public static int StarsInLocation(int location)
    {
        int total = 0;
        for (int i = 0; i < CdyConfig.PatchesPerLocation; i++)
        {
            total = total + StarsOn(location * CdyConfig.PatchesPerLocation + i + 1);
        }

        return total;
    }

    /// <summary>Stars still in hand: everything earned, less everything already placed in the
    /// garden.</summary>
    public static int StarsLeft()
    {
        int left = TotalStars() - PlayerPrefs.GetInt(KeySpent, 0);
        return left < 0 ? 0 : left;
    }

    // -- recipes ------------------------------------------------------------

    public static bool RecipeKnown(int stage)
    {
        return PlayerPrefs.GetInt(KeyRecipe + stage.ToString(), 0) == 1;
    }

    public static void LearnRecipe(int stage)
    {
        if (RecipeKnown(stage))
        {
            return;
        }

        PlayerPrefs.SetInt(KeyRecipe + stage.ToString(), 1);
        PlayerPrefs.Save();
    }

    public static int RecipesKnown()
    {
        int total = 0;
        for (int stage = 1; stage <= CdyConfig.StageCount; stage++)
        {
            if (RecipeKnown(stage))
            {
                total = total + 1;
            }
        }

        return total;
    }

    // -- the shelves --------------------------------------------------------

    public static int Gathered(int kind)
    {
        return PlayerPrefs.GetInt(KeyGathered + kind.ToString(), 0);
    }

    /// <summary>
    /// Credit a shelf. The kind the day asks for is credited TWICE - that is the whole of the
    /// ingredient-of-the-day mechanic, and it is applied here rather than at the call sites so
    /// a round cannot forget it.
    /// </summary>
    public static void AddGathered(int kind, int count)
    {
        if (count <= 0)
        {
            return;
        }

        int gain = kind == CdyForge.DailyKind(DayIndex()) ? count * 2 : count;
        PlayerPrefs.SetInt(KeyGathered + kind.ToString(), Gathered(kind) + gain);
        PlayerPrefs.Save();
    }

    public static int GatheredTotal()
    {
        int total = 0;
        for (int kind = 0; kind < CdyConfig.Kinds; kind++)
        {
            total = total + Gathered(kind);
        }

        return total;
    }

    // -- the garden ---------------------------------------------------------

    public static bool DecorOwned(int index)
    {
        return PlayerPrefs.GetInt(KeyDecor + index.ToString(), 0) == 1;
    }

    public static int DecorPlaced()
    {
        int total = 0;
        for (int i = 0; i < CdyConfig.DecorCount; i++)
        {
            if (DecorOwned(i))
            {
                total = total + 1;
            }
        }

        return total;
    }

    public static bool CanAfford(int index)
    {
        if (index < 0 || index >= CdyConfig.DecorCount || DecorOwned(index))
        {
            return false;
        }

        return StarsLeft() >= CdyConfig.DecorPrices[index];
    }

    public static bool BuyDecor(int index)
    {
        if (!CanAfford(index))
        {
            return false;
        }

        PlayerPrefs.SetInt(KeyDecor + index.ToString(), 1);
        PlayerPrefs.SetInt(KeySpent, PlayerPrefs.GetInt(KeySpent, 0) + CdyConfig.DecorPrices[index]);
        PlayerPrefs.Save();
        return true;
    }

    // -- the daily patch ----------------------------------------------------

    /// <summary>Whole days since a fixed point, which is what makes the daily patch the same
    /// garden for everyone who opens it on the same day.</summary>
    public static int DayIndex()
    {
        System.TimeSpan since = System.DateTime.UtcNow - new System.DateTime(2024, 1, 1);
        int days = (int)since.TotalDays;
        return days < 0 ? 0 : days;
    }

    public static bool DailyPlayed()
    {
        return PlayerPrefs.GetInt(KeyDailyDay, -1) == DayIndex();
    }

    public static int DailyBest()
    {
        return DailyPlayed() ? PlayerPrefs.GetInt(KeyDailyBest, 0) : 0;
    }

    public static void RecordDaily(int score)
    {
        if (DailyPlayed() && score <= PlayerPrefs.GetInt(KeyDailyBest, 0))
        {
            return;
        }

        PlayerPrefs.SetInt(KeyDailyDay, DayIndex());
        PlayerPrefs.SetInt(KeyDailyBest, score);
        PlayerPrefs.Save();
    }

    // -- settings -----------------------------------------------------------

    /// <summary>Shape badges on the drops, on by default: they are what keeps the bed
    /// readable without colour.</summary>
    public static bool ShapeMarkers
    {
        get { return PlayerPrefs.GetInt(KeyShapes, 1) == 1; }
    }

    public static void SetShapeMarkers(bool on)
    {
        PlayerPrefs.SetInt(KeyShapes, on ? 1 : 0);
        PlayerPrefs.Save();
    }

    /// <summary>0 = the short wait, 1 = the long wait, 2 = never. The long wait is the
    /// default.</summary>
    public static int HintChoice
    {
        get { return CdyConfig.ClampInt(PlayerPrefs.GetInt(KeyHint, 1), 0, 2); }
    }

    public static void SetHintChoice(int choice)
    {
        PlayerPrefs.SetInt(KeyHint, CdyConfig.ClampInt(choice, 0, 2));
        PlayerPrefs.Save();
    }

    /// <summary>Seconds of stillness before one trade pulses itself, or a negative number
    /// when the player asked for none.</summary>
    public static float HintDelay()
    {
        int choice = HintChoice;
        if (choice == 0)
        {
            return CdyConfig.HintDelayShort;
        }

        if (choice == 1)
        {
            return CdyConfig.HintDelayLong;
        }

        return -1f;
    }

    public static bool ReducedMotion
    {
        get { return PlayerPrefs.GetInt(KeyMotion, 0) == 1; }
    }

    public static void SetReducedMotion(bool on)
    {
        PlayerPrefs.SetInt(KeyMotion, on ? 1 : 0);
        PlayerPrefs.Save();
    }

    /// <summary>Every tween length in the game goes through here, so the reduced-motion row
    /// is one rule rather than a change at forty call sites.</summary>
    public static float Motion(float seconds)
    {
        return ReducedMotion ? seconds * 0.5f : seconds;
    }

    // -- a fresh garden -----------------------------------------------------

    /// <summary>Opens one recipe on a brand new install, so the recipe book is never a wall
    /// of silhouettes on the very first visit. It only ever raises, and it runs once.</summary>
    public static void SeedFirstVisit()
    {
        if (PlayerPrefs.GetInt(KeySeeded, 0) == 1)
        {
            return;
        }

        PlayerPrefs.SetInt(KeySeeded, 1);
        PlayerPrefs.Save();
    }

    public static void Reset()
    {
        PlayerPrefs.DeleteKey(KeyStage);
        PlayerPrefs.DeleteKey(KeySpent);
        PlayerPrefs.DeleteKey(KeyDailyDay);
        PlayerPrefs.DeleteKey(KeyDailyBest);
        PlayerPrefs.DeleteKey(KeyShapes);
        PlayerPrefs.DeleteKey(KeyHint);
        PlayerPrefs.DeleteKey(KeyMotion);
        PlayerPrefs.DeleteKey(KeySeeded);
        for (int stage = 1; stage <= CdyConfig.StageCount; stage++)
        {
            PlayerPrefs.DeleteKey(KeyStars + stage.ToString());
            PlayerPrefs.DeleteKey(KeyRecipe + stage.ToString());
        }

        for (int kind = 0; kind < CdyConfig.Kinds; kind++)
        {
            PlayerPrefs.DeleteKey(KeyGathered + kind.ToString());
        }

        for (int i = 0; i < CdyConfig.DecorCount; i++)
        {
            PlayerPrefs.DeleteKey(KeyDecor + i.ToString());
        }

        PlayerPrefs.Save();
    }
}
