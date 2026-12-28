/// <summary>
/// Every number and every sentence the game is built from.
///
/// The CanvasScaler matches on HEIGHT at 1080 x 2400, so the canvas is exactly 2400 units
/// tall on every device and exactly 1080 x 2400 on the capture phone. One canvas unit is
/// therefore one screenshot pixel, and the review scenario's taps are solved out of the
/// figures below instead of being estimated from a picture: tapFracY is yFromTop / 2400 and
/// tapFracX is 0.5 + offsetFromCentre / 1200, which is the midpoint of the two canvas widths
/// a phone can present.
///
/// The board geometry lives here too, because the layout and the capture scenario have to
/// agree exactly - two copies of a pitch is how a tap starts landing between tiles.
///
/// Nothing in this file names an engine type, and that is deliberate: this file together with
/// the stage table, the grid, the forge, the solver and the run state form a rules layer a
/// plain compiler can replay outside Unity. That is how "every generated patch is finishable"
/// becomes a fact about the code that ships rather than about a second copy written for a test.
///
/// No word of the store name reaches any string here. The pieces are DROPS, the meter is the
/// SUGAR BURST, and the places are patches in a garden.
/// </summary>
public static class CdyConfig
{
    // -- arithmetic, written out so the rules layer stays engine-free -------

    public static float Clamp(float value, float low, float high)
    {
        if (value < low)
        {
            return low;
        }

        if (value > high)
        {
            return high;
        }

        return value;
    }

    public static int ClampInt(int value, int low, int high)
    {
        if (value < low)
        {
            return low;
        }

        if (value > high)
        {
            return high;
        }

        return value;
    }

    public static int SmallerInt(int first, int second)
    {
        return first < second ? first : second;
    }

    public static int LargerInt(int first, int second)
    {
        return first > second ? first : second;
    }

    // -- canvas -------------------------------------------------------------

    public static float CanvasWidth { get; } = 1080f;

    public static float CanvasHeight { get; } = 2400f;

    public static float CanvasHalf { get; } = 540f;

    /// <summary>Content stays off the outer band so a 21:9 phone cannot clip it.</summary>
    public static float SideGuard { get; } = 40f;

    public static float ContentWidth
    {
        get { return CanvasWidth - SideGuard * 2f; }
    }

    /// <summary>Nothing is drawn below this line: the system navigation bar lives there.</summary>
    public static float BottomGuard { get; } = 2200f;

    // -- type ---------------------------------------------------------------

    /// <summary>The size that actually ships on a long line, because autosize shrinks a line
    /// that does not fit down to exactly this. It sits above the 24 unit readability floor
    /// rather than at it.</summary>
    public static float FontMin { get; } = 30f;

    public static float HeroSize { get; } = 76f;

    public static float TitleSize { get; } = 50f;

    public static float CtaSize { get; } = 58f;

    public static float ValueSize { get; } = 54f;

    public static float BodySize { get; } = 34f;

    public static float CaptionSize { get; } = 30f;

    /// <summary>The only line break in the app. Word wrapping is off everywhere, so every
    /// break is placed by hand with this.</summary>
    public static string Br { get; } = "\n";

    // -- motion -------------------------------------------------------------

    public static float FadeSeconds { get; } = 0.28f;

    public static float SwapSeconds { get; } = 0.16f;

    public static float PopSeconds { get; } = 0.22f;

    public static float FallSeconds { get; } = 0.07f;

    public static float PunchSeconds { get; } = 0.24f;

    public static float ShakeSeconds { get; } = 0.3f;

    public static float ResultBeat { get; } = 0.45f;

    /// <summary>The splash backstop. It is the worst case, never a wait: the template
    /// reporting start-up finished ends the card on that same frame.</summary>
    public static float SplashBackstop { get; } = 120f;

    /// <summary>A backdrop below this many pixels across was never drawn as a backdrop, so
    /// stretching it over 2400 units would be a blurry smear.</summary>
    public static int BackdropFloorPx { get; } = 400;

    // -- the board ----------------------------------------------------------

    public static int Cols { get; } = 6;

    public static int Rows { get; } = 7;

    public static int Kinds { get; } = 5;

    public static float BoardLeft { get; } = 60f;

    public static float BoardWidth { get; } = 960f;

    public static float BoardTop { get; } = 628f;

    public static float Pitch
    {
        get { return BoardWidth / Cols; }
    }

    public static float BoardHeight
    {
        get { return Pitch * Rows; }
    }

    public static float BoardBottom
    {
        get { return BoardTop + BoardHeight; }
    }

    /// <summary>The drawn tile inside its cell, leaving a visible gutter between neighbours.</summary>
    public static float TileArt
    {
        get { return Pitch - 16f; }
    }

    /// <summary>Centre x of a column, measured from the left edge of the design column.</summary>
    public static float CellX(int col)
    {
        return BoardLeft + Pitch * (col + 0.5f);
    }

    /// <summary>Centre y of a row, measured DOWN from the top of the canvas.</summary>
    public static float CellY(int row)
    {
        return BoardTop + Pitch * (row + 0.5f);
    }

    // -- the game screen ----------------------------------------------------

    public static float TopBarY { get; } = 212f;

    public static float TopKeySize { get; } = 150f;

    public static float HomeKeyX { get; } = 130f;

    public static float PauseKeyX { get; } = 950f;

    public static float HudY { get; } = 372f;

    public static float HudCardWidth { get; } = 300f;

    public static float HudCardHeight { get; } = 140f;

    public static float StripY { get; } = 540f;

    public static float StripWidth { get; } = 1000f;

    public static float StripHeight { get; } = 144f;

    public static float HintY { get; } = 1842f;

    public static float MeterCaptionY { get; } = 1902f;

    public static float MeterBarY { get; } = 1954f;

    public static float MeterBarWidth { get; } = 880f;

    public static float MeterBarHeight { get; } = 56f;

    public static float ActionY { get; } = 2078f;

    public static float ActionHeight { get; } = 140f;

    public static float HintKeyX { get; } = 250f;

    public static float HintKeyWidth { get; } = 400f;

    public static float BurstKeyX { get; } = 770f;

    public static float BurstKeyWidth { get; } = 520f;

    // -- the hub ------------------------------------------------------------

    public static float HubStatY { get; } = 210f;

    public static float HubEmblemY { get; } = 460f;

    public static float HubEmblemSize { get; } = 290f;

    public static float HubObjectiveY { get; } = 640f;

    /// <summary>The line naming the patch the PLAY key opens. It sits ABOVE the key, never
    /// below it: a sub-caption under a call to action is the half of the text a big plate
    /// and its shadow cover up.</summary>
    public static float HubPatchY { get; } = 700f;

    public static float HubPlayY { get; } = 820f;

    public static float HubPlayWidth { get; } = 760f;

    public static float HubPlayHeight { get; } = 180f;

    public static float HubDailyY { get; } = 1010f;

    public static float HubDailyHeight { get; } = 150f;

    public static float HubTileWidth { get; } = 480f;

    public static float HubTileHeight { get; } = 170f;

    public static float HubTileLeftX { get; } = 285f;

    public static float HubTileRightX { get; } = 795f;

    public static float HubRowOneY { get; } = 1210f;

    public static float HubRowTwoY { get; } = 1400f;

    public static float HubRowThreeY { get; } = 1590f;

    public static float HubSettingsY { get; } = 1780f;

    public static float HubProgressY { get; } = 1960f;

    public static float HubProgressHeight { get; } = 160f;

    public static float HubFooterY { get; } = 2110f;

    // -- secondary screens --------------------------------------------------

    public static float SheetHeadingY { get; } = 180f;

    public static float SheetBackY { get; } = 2090f;

    public static float SheetBackWidth { get; } = 520f;

    public static float SheetBackHeight { get; } = 140f;

    // -- the result card ----------------------------------------------------

    public static float ResultHeaderY { get; } = 320f;

    public static float ResultSubY { get; } = 450f;

    public static float ResultStarY { get; } = 600f;

    public static float ResultStarSize { get; } = 110f;

    public static float ResultStatY { get; } = 800f;

    public static float ResultDetailY { get; } = 1080f;

    public static float ResultDetailHeight { get; } = 300f;

    public static float ResultKeyOneY { get; } = 1420f;

    public static float ResultKeyTwoY { get; } = 1620f;

    public static float ResultKeyThreeY { get; } = 1800f;

    public static float ResultKeyWidth { get; } = 760f;

    // -- balance ------------------------------------------------------------

    public static int LocationCount { get; } = 4;

    public static int PatchesPerLocation { get; } = 3;

    public static int StageCount
    {
        get { return LocationCount * PatchesPerLocation; }
    }

    /// <summary>Hint charges a run opens with.</summary>
    public static int HintCharges { get; } = 3;

    public static int MeterFull { get; } = 100;

    /// <summary>Every popped drop feeds the meter this much.</summary>
    public static int MeterPerDrop { get; } = 2;

    /// <summary>Each cascade step past the first adds this on top.</summary>
    public static int MeterPerCascade { get; } = 10;

    /// <summary>Tiles the burst reaches when it is spent.</summary>
    public static int BurstReach { get; } = 6;

    public static int ChainCap { get; } = 4;

    /// <summary>Budget floor and ceiling. The forge solves for the middle of this band.</summary>
    public static int BudgetFloor { get; } = 16;

    public static int BudgetCeiling { get; } = 30;

    /// <summary>How much slack a budget gives over the median solved line.</summary>
    public static float BudgetSlack { get; } = 1.6f;

    /// <summary>Simulations the forge runs against a candidate patch.</summary>
    public static int ForgeSims { get; } = 14;

    /// <summary>Candidate patches the forge is allowed to try before it ships the written
    /// fallback.</summary>
    public static int ForgeTries { get; } = 14;

    /// <summary>Share of the simulations that must finish inside the budget.</summary>
    public static float ForgeAcceptShare { get; } = 0.5f;

    /// <summary>Reshuffles a settled board with no legal swap is allowed before the forge's
    /// own repair takes over.</summary>
    public static int ReshuffleTries { get; } = 12;

    /// <summary>Seconds of silence before one legal swap pulses, once. It outlasts the review
    /// walk's own pauses on purpose: a repaint that fires between two capture steps makes the
    /// probe wait for a screen that is already settled.</summary>
    public static float HintDelayLong { get; } = 26f;

    public static float HintDelayShort { get; } = 12f;

    /// <summary>The timed round of the daily patch, and the ceiling a long chain run can push
    /// it to. A player who does nothing still watches a full two minutes of board.</summary>
    public static float DailySeconds { get; } = 120f;

    public static float DailyCeiling { get; } = 180f;

    public static float DailyChainBonus { get; } = 3f;

    public static int DailyTarget { get; } = 25;

    /// <summary>Decor pieces the garden can hold, and what each one costs in stars.</summary>
    public static int[] DecorPrices { get; } = new int[] { 3, 6, 10, 15, 21, 28 };

    public static int DecorCount
    {
        get { return DecorPrices.Length; }
    }

    /// <summary>Stars a patch pays: three for a comfortable finish, one for a narrow one.</summary>
    public static int StarsFor(int budget, int movesLeft)
    {
        if (movesLeft * 100 >= budget * 35)
        {
            return 3;
        }

        if (movesLeft * 100 >= budget * 12)
        {
            return 2;
        }

        return 1;
    }

    /// <summary>Drop kinds a patch asks for, and how many of each.</summary>
    public static int GoalCount(int stage)
    {
        if (stage <= 2)
        {
            return 1;
        }

        if (stage <= 6)
        {
            return 2;
        }

        return 3;
    }

    /// <summary>
    /// How many of a kind one line of the recipe asks for. The band grows by three every four
    /// patches rather than by one every patch: at a swap budget that tops out at thirty, a
    /// steeper curve puts the last patches past what the solver can walk, and the forge then
    /// spends its tries and ships the written bed.
    /// </summary>
    public static int GoalTarget(int stage, int slot)
    {
        int band = 9 + ((stage - 1) * 3) / 4;
        int shaped = band - slot * 2;
        return ClampInt(shaped, 6, 26);
    }

    /// <summary>Syrup appears from the third patch and thickens with the garden.</summary>
    public static int SyrupTiles(int stage)
    {
        if (stage < 3)
        {
            return 0;
        }

        return ClampInt(2 + stage, 4, 14);
    }

    public static int SyrupDoubles(int stage)
    {
        return SyrupTiles(stage) / 3;
    }

    /// <summary>One seed per attempt, so a bug is reproducible from two integers and two
    /// visits to one patch are two different gardens.</summary>
    public static int Seed(int stage, int attempt)
    {
        return (stage * 7919) ^ (attempt * 104729);
    }

    public static int LocationOf(int stage)
    {
        int at = (stage - 1) / PatchesPerLocation;
        return ClampInt(at, 0, LocationCount - 1);
    }

    public static int PatchInLocation(int stage)
    {
        return (stage - 1) % PatchesPerLocation;
    }

    // -- words --------------------------------------------------------------

    public static string[] DropNames { get; } = new string[]
    {
        "STRAWBERRY", "LEMON", "GRAPE", "GREEN APPLE", "BLUEBERRY",
    };

    public static string[] DropShapes { get; } = new string[]
    {
        "DROP", "STAR", "SPHERE", "HEART", "BEAN",
    };

    public static string[] Locations { get; } = new string[]
    {
        "SYRUP HOLLOW", "MINT TERRACE", "COCOA ORCHARD", "FROSTED RIDGE",
    };

    public static string[] RecipeNames { get; } = new string[]
    {
        "BERRY FIZZ TART",
        "LEMON CURD SWIRL",
        "GRAPE RIBBON ROLL",
        "ORCHARD CRUMBLE",
        "MINT GLASS BONBON",
        "COCOA DRIFT CAKE",
        "FROSTED PEAR PIE",
        "HONEY LATTICE BAR",
        "PLUM SUGAR CLOUD",
        "APPLE SPIRAL PUFF",
        "BLUE CREAM TORTE",
        "GARDEN FEAST BOX",
    };

    public static string[] DecorNames { get; } = new string[]
    {
        "SUGAR LANTERN",
        "LOLLIPOP ARCH",
        "SYRUP FOUNTAIN",
        "MINT GAZEBO",
        "COCOA BRIDGE",
        "FROSTED GLASSHOUSE",
    };

    public static string Loading { get; } = "WARMING THE KITCHEN";

    public static string Objective { get; } = "MATCH THE DROPS - FILL THE RECIPE CARD";

    public static string Play { get; } = "PLAY";

    public static string PlayAgain { get; } = "PLAY AGAIN";

    public static string Menu { get; } = "MENU";

    public static string Levels { get; } = "LEVELS";

    public static string Challenge { get; } = "CHALLENGE";

    public static string RecipeBook { get; } = "RECIPE BOOK";

    public static string Collection { get; } = "COLLECTION";

    public static string Rewards { get; } = "REWARDS";

    public static string HowToPlay { get; } = "HOW TO PLAY";

    public static string Settings { get; } = "SETTINGS";

    public static string NextPatch { get; } = "NEXT PATCH";

    public static string Resume { get; } = "RESUME";

    public static string Hint { get; } = "HINT";

    public static string NoHints { get; } = "NO HINTS";

    public static string Burst { get; } = "SUGAR BURST";

    public static string StartChallenge { get; } = "START CHALLENGE";

    public static string Moves { get; } = "MOVES";

    public static string Chain { get; } = "CHAIN";

    public static string Stars { get; } = "STARS";

    public static string Decor { get; } = "DECOR";

    public static string Patch { get; } = "PATCH";

    public static string Time { get; } = "TIME";

    /// <summary>The control hint. It names the gesture and what it does, it is on screen from
    /// the first frame of a round, and it offers the tap route as well as the drag one -
    /// every control in this game can be worked with single taps.</summary>
    public static string ControlHint { get; } = "TAP A DROP THEN TAP A NEIGHBOUR TO SWAP - OR DRAG IT ACROSS";

    public static string PickedHint { get; } = "NOW TAP A NEIGHBOUR TO TRADE PLACES";

    public static string WinHeader { get; } = "RECIPE COMPLETE";

    public static string LoseHeader { get; } = "OUT OF MOVES";

    public static string TimeUpHeader { get; } = "THE TIMER RAN OUT";

    public static string PauseHeader { get; } = "KITCHEN PAUSED";

    public static string PauseBody { get; } = "THE DROPS ARE WAITING" + Br + "NOTHING MOVES WHILE YOU ARE AWAY";

    public static string LeaveHeader { get; } = "LEAVE THIS PATCH?";

    public static string LeaveBody { get; } = "THE RECIPE IS NOT FINISHED" + Br + "PROGRESS ON THIS PATCH IS LOST";

    public static string Leave { get; } = "LEAVE";

    public static string Stay { get; } = "STAY";

    public static string ResetHeader { get; } = "ERASE EVERYTHING?";

    public static string ResetBody { get; } = "STARS, RECIPES, DECOR AND" + Br + "EVERY COUNTER GO BACK TO ZERO";

    public static string ResetYes { get; } = "ERASE";

    public static string ResetNo { get; } = "KEEP";

    public static string LockedHeader { get; } = "PATCH LOCKED";

    public static string PlacedHeader { get; } = "PLACED IN THE GARDEN";

    public static string Close { get; } = "CLOSE";

    public static string Got { get; } = "GOT IT";

    public static string Next { get; } = "NEXT";

    public static string Prev { get; } = "BACK";

    public static string DecorEmpty { get; } = "NO DECOR YET - PLAY TO EARN";

    public static string CollectionEmpty { get; } = "NOTHING GATHERED YET" + Br + "FINISH A PATCH TO FILL A SHELF";

    public static string RecipeEmpty { get; } = "NO RECIPES DISCOVERED YET" + Br + "CLEAR A PATCH TO LEARN ONE";

    public static string RewardsEmpty { get; } = "EARN STARS TO UNLOCK DECOR";

    public static string MapEmpty { get; } = "NO PATCHES OPENED YET";

    public static string NotDiscovered { get; } = "NOT DISCOVERED YET";

    public static string Placed { get; } = "PLACED";

    public static string Locked { get; } = "LOCKED";

    public static string Today { get; } = "TODAY";

    public static string Doubled { get; } = "x2 TODAY";

    public static string Footer { get; } = "A QUIET GARDEN PUZZLE - NO WAGERS, NO REAL MONEY";

    public static string LockLine(int stage)
    {
        return "CLEAR " + PatchLabel(stage - 1) + " FIRST";
    }

    public static string PatchLabel(int stage)
    {
        return Patch + " " + stage.ToString();
    }

    public static string LocationOfLabel(int stage)
    {
        return Locations[LocationOf(stage)];
    }

    public static string RecipeOf(int stage)
    {
        int at = ClampInt(stage - 1, 0, RecipeNames.Length - 1);
        return RecipeNames[at];
    }

    public static string OutOf(int value, int total)
    {
        return value.ToString() + " / " + total.ToString();
    }

    /// <summary>A chain multiplier the way the board says it: two decimals, built from
    /// integers. A numeric format would take its decimal separator from the device locale and
    /// the board would read x1,50 on half the phones in the world.</summary>
    public static string Multiplier(int hundredths)
    {
        int whole = hundredths / 100;
        int rest = hundredths % 100;
        string tail = rest < 10 ? "0" + rest.ToString() : rest.ToString();
        return "x" + whole.ToString() + "." + tail;
    }

    /// <summary>Seconds as a clock, so the daily round reads at a glance.</summary>
    public static string Clock(int seconds)
    {
        int safe = seconds < 0 ? 0 : seconds;
        int minutes = safe / 60;
        int rest = safe % 60;
        string tail = rest < 10 ? "0" + rest.ToString() : rest.ToString();
        return minutes.ToString() + ":" + tail;
    }

    /// <summary>Whole numbers with thousands grouped, the only way a lifetime counter stays
    /// readable once it passes four digits.</summary>
    public static string Grouped(int value)
    {
        int size = value < 0 ? -value : value;
        string digits = size.ToString();
        string result = "";
        int taken = 0;
        for (int i = digits.Length - 1; i >= 0; i--)
        {
            result = digits[i] + result;
            taken = taken + 1;
            if (taken % 3 == 0 && i > 0)
            {
                result = "," + result;
            }
        }

        if (value < 0)
        {
            return "-" + result;
        }

        return result;
    }
}
