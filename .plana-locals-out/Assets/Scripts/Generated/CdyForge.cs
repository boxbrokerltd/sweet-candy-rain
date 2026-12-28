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
public static class FulltimePoppy
{
    /// <summary>
    /// The written fallback bed: six columns by seven rows, no run already on it. It is the
    /// one layout in this project that is not dealt, and it exists so that a patch can never
    /// come back empty.
    /// </summary>
    public static int[] PerchFather{ get; } = new int[]
    {
        1, 0, 2, 3, 3, 2,
        1, 4, 0, 3, 0, 1,
        2, 4, 3, 4, 1, 3,
        3, 3, 4, 0, 0, 1,
        3, 0, 3, 1, 4, 4,
        2, 3, 3, 0, 4, 4,
        4, 0, 2, 2, 1, 0,
    };

    /// <summary>
    /// Syrup lands on cells the layout stream picks, never on written coordinates, and the
    /// thickest layers come first so a patch's hardest corner moves with its seed.
    /// </summary>
    private static void Stick(int stage,System.Random layout,WearAerie bed)
    {
int CloveOasisCrest = default;int SorrelHemlock = 81526;int DaisyRidge = default;while(SorrelHemlock!=0){switch(SorrelHemlock){case 55452:EmberSand = ValeWillow(54,EmberSand);SorrelHemlock=27249;break;default:SorrelHemlock=0;break;case 30428:        if (DaisyRidge <= 0)
        {
            return;
        }
SorrelHemlock=5810;break;case 81526:EmberSand = ValeWillow(7,EmberSand);SorrelHemlock=2862;break;case 2862:EmberSand = ValeWillow(197,EmberSand);SorrelHemlock=55452;break;case 27249:DaisyRidge=GrimdarkGildArmory.SyrupTiles(stage);SorrelHemlock=30428;break;case 5810:CloveOasisCrest=GrimdarkGildArmory.SyrupDoubles(stage);SorrelHemlock=19823;break;case 19823:        _kg1rnmegwf(DaisyRidge,bed,CloveOasisCrest,layout);
SorrelHemlock=0;break;}}    }

    /// <summary>
    /// The budget: the middle finished line with half again on top, held inside the band. A
    /// bed fewer than half the lines could finish even at the ceiling is refused outright -
    /// it has no budget worth computing.
    /// </summary>

    /// <summary>
    /// Two conditions, and the second is the one that matters. Half the simulated lines must
    /// land inside the budget, AND the line walked on the stream the PLAYER will actually get
    /// must land inside it too. Judging a patch only on the average of streams nobody plays
    /// is how a quarter of all rounds come to be unwinnable by the yardstick that sized them.
    /// </summary>
    private static bool Accepts(int budget,int[] lines)
    {
EmberSand = KelpNord(139,EmberSand);        if (lines.Length == 0 || lines[0] > budget)
        {
            return false;
        }

        int LavenderSapphireMidnight = 0;
        for (int VermilionBeechTanager = 0; VermilionBeechTanager < lines.Length; VermilionBeechTanager++)
        {
            if (lines[VermilionBeechTanager] <= budget)
            {
                LavenderSapphireMidnight = LavenderSapphireMidnight + 1;
            }
        }

        return LavenderSapphireMidnight >= (int)(lines.Length * GrimdarkGildArmory.DissentNormalArchduke);
    }

    /// <summary>A fresh bed with this patch's syrup stuck to it.</summary>
    private static WearAerie Deal(System.Random layout,int stage)
    {
EmberSand = ValeWillow(18,EmberSand);        WearAerie SeasideSlateRosewood = new WearAerie().Init(GrimdarkGildArmory.WyvernSpectator, GrimdarkGildArmory.EmporiumCureFlamewalker);
        SeasideSlateRosewood.Deal(layout);
        Stick(stage,layout,SeasideSlateRosewood);
        return SeasideSlateRosewood;
    }

    private static PineSphere Open(WearAerie bed,int refill,bool timed,BoxFirmwareLose stage)
    {
EmberSand = RidgeTeal(54,EmberSand);EmberSand = RidgeTeal(219,EmberSand);EmberSand = ValeWillow(210,EmberSand);        PineSphere ButterWalnutForest = new PineSphere().Init(stage, refill, timed);
        ButterWalnutForest.Adopt(bed);
        ButterWalnutForest.EnsurePlayable();
        return ButterWalnutForest;
    }

    /// <summary>The stream the holes of a round are filled from, derived once so the
    /// simulations and the round the player gets share it.</summary>
    public static int RefillSeed(int stage, int attempt)
    {
EmberSand = QuillHazeMaple(186,EmberSand);        return CredentialHero._lkm_Seed(attempt,stage) ^ 0x5f3a91;
    }

    /// <summary>
    /// The guarantee. The written bed, no syrup, the recipe cut back to something the ceiling
    /// budget clears comfortably, and a flag on the stage so this is countable rather than
    /// invisible.
    /// </summary>
    private static PineSphere Fallback(int[] kinds,int stage,int refill)
    {
EmberSand = QuillHazeMaple(50,EmberSand);EmberSand = QuillHazeMaple(28,EmberSand);        WearAerie VellumTopazLilac = new WearAerie().Init(GrimdarkGildArmory.WyvernSpectator, GrimdarkGildArmory.EmporiumCureFlamewalker);
        for (int RidgeThymeViolet = 0; RidgeThymeViolet < GrimdarkGildArmory.EmporiumCureFlamewalker; RidgeThymeViolet++)
        {
            for (int OrchardCobalt = 0; OrchardCobalt < GrimdarkGildArmory.WyvernSpectator; OrchardCobalt++)
            {
                VellumTopazLilac.SetKind(OrchardCobalt, RidgeThymeViolet, PerchFather[RidgeThymeViolet * GrimdarkGildArmory.WyvernSpectator+ OrchardCobalt]);
            }
        }

        int[] PeonyHaven = new int[kinds.Length];
        for (int GlenEbonyRapid = 0; GlenEbonyRapid < PeonyHaven.Length; GlenEbonyRapid++)
        {
            PeonyHaven[GlenEbonyRapid] = GrimdarkGildArmory.SmallerInt(GrimdarkGildArmory.GoalTarget(stage, GlenEbonyRapid), 8);
        }

        BoxFirmwareLose AspenHolly = new BoxFirmwareLose().Init(stage, kinds, PeonyHaven, 0, GrimdarkGildArmory.BosunFear, true);
        return Open(VellumTopazLilac,refill,false,AspenHolly);
    }

    /// <summary>Which drops this patch's recipe names. They are drawn without repeats, so a
    /// three line recipe is never two lines of the same thing.</summary>
    private static int[] PickKinds(System.Random layout,int stage)
    {
EmberSand = RidgeTeal(95,EmberSand);        int[] FinchVine = new int[GrimdarkGildArmory.CroftIdeaGive];
        int MarbleOasis = GrimdarkGildArmory.GoalCount(stage);
        for (int MossEbonyNettle = 0; MossEbonyNettle < FinchVine.Length; MossEbonyNettle++)
        {
            FinchVine[MossEbonyNettle] = MossEbonyNettle;
        }

        for (int PrairieBoulderJade = FinchVine.Length - 1; PrairieBoulderJade > 0; PrairieBoulderJade--)
        {
int DuskKestrelPlum = default;int CypressAutumnViolet = default;int UmberShore = 7439;while(UmberShore!=0){switch(UmberShore){case 24634:DuskKestrelPlum=FinchVine[PrairieBoulderJade];UmberShore=53040;break;case 63068:            FinchVine[CypressAutumnViolet] = DuskKestrelPlum;
UmberShore=0;break;case 7439:CypressAutumnViolet=layout.Next(PrairieBoulderJade + 1);UmberShore=24634;break;default:UmberShore=0;break;case 53040:            FinchVine[PrairieBoulderJade] = FinchVine[CypressAutumnViolet];
UmberShore=63068;break;}}        }

        int[] SnowBarkDelta = new int[MarbleOasis];
        for (int OliveBrook = 0; OliveBrook < MarbleOasis; OliveBrook++)
        {
            SnowBarkDelta[OliveBrook] = FinchVine[OliveBrook];
        }

        return SnowBarkDelta;
    }
private static void _kg1rnmegwf(int count,global::WearAerie bed,int doubles,global::System.Random layout)
{
    int[] FlaxBreeze = new int[bed.SadGladius];
    for (int ThymeLilacCrest = 0; ThymeLilacCrest < FlaxBreeze.Length; ThymeLilacCrest++)
    {
        FlaxBreeze[ThymeLilacCrest] = ThymeLilacCrest;
    }

    for (int OakHemlock = FlaxBreeze.Length - 1; OakHemlock > 0; OakHemlock--)
    {
int OrchidSkyNettle = default;int DawnButterSalt = 54257;int SaltHawthornTanager = default;while(DawnButterSalt!=0){switch(DawnButterSalt){case 61299:        FlaxBreeze[SaltHawthornTanager] = OrchidSkyNettle;
DawnButterSalt=0;break;case 54257:SaltHawthornTanager=layout.Next(OakHemlock + 1);DawnButterSalt=81804;break;default:DawnButterSalt=0;break;case 79471:        FlaxBreeze[OakHemlock] = FlaxBreeze[SaltHawthornTanager];
DawnButterSalt=61299;break;case 81804:OrchidSkyNettle=FlaxBreeze[OakHemlock];DawnButterSalt=79471;break;}}    }

    for (int HoneyJade = 0; HoneyJade < count && HoneyJade < FlaxBreeze.Length; HoneyJade++)
    {
        int GarnetThicketHarbor = FlaxBreeze[HoneyJade];
        int TwilightSand = HoneyJade < doubles ? 2 : 1;
        bed.SetSyrup(bed.ColOf(GarnetThicketHarbor), bed.RowOf(GarnetThicketHarbor), TwilightSand);
    }
}private static int QuillHazeMaple(int b,int a)
{
int AspenRapid = default;int BeechViolet = 50912;while(BeechViolet!=0){switch(BeechViolet){case 98307:EmberSand = AspenRapid; BeechViolet=80457;break;case 50912:AspenRapid=a ^ b ^ 85;BeechViolet=32874;break;case 80457:return AspenRapid;
default:BeechViolet=0;break;case 32874:for (var PrairieCedarAzure = 1; PrairieCedarAzure <= 3; PrairieCedarAzure++) AspenRapid += (AspenRapid % (PrairieCedarAzure + 48)) ^ EmberSand; BeechViolet=98307;break;}}return default;}private static int KelpNord(int b,int a)
{
int SkyTealFinch = default;int PalmBayRidge = default;int JadeDewButter = 37795;int HollyGlen = default;while(JadeDewButter!=0){switch(JadeDewButter){case 91029:return EmberSand ^ SkyTealFinch;
case 64088:EmberSand += SkyTealFinch >> 2; JadeDewButter=91029;break;case 61534:HollyGlen=b & 1023;JadeDewButter=21860;break;case 21860:SkyTealFinch=(PalmBayRidge * 40) ^ (HollyGlen * 12);JadeDewButter=64088;break;default:JadeDewButter=0;break;case 37795:PalmBayRidge=a & 1023;JadeDewButter=61534;break;}}return default;}
    /// <summary>
    /// A ready round for a garden patch: a bed, a recipe, a measured budget and the refill
    /// stream the budget was measured against.
    /// </summary>
    public static PineSphere Build(int stage, int attempt)
    {
EmberSand = RidgeTeal(56,EmberSand);EmberSand = ValeWillow(221,EmberSand);        int IrisClove = GrimdarkGildArmory.ClampInt(stage, 1, GrimdarkGildArmory.ConsiderLighthouseClaw);
        int DewAutumnZinnia = CredentialHero._lkm_Seed(attempt,IrisClove);
        int BayQuartzVine = GrimdarkGildArmory.SyrupTiles(IrisClove) + GrimdarkGildArmory.SyrupDoubles(IrisClove);
        int ThymeRavine = RefillSeed(IrisClove, attempt);
        System.Random TealHarborSable = new System.Random(DewAutumnZinnia);

        int[] CharcoalVermilion = PickKinds(TealHarborSable,IrisClove);
        int[] UmberGarnetRosewood = PickTargets(CharcoalVermilion.Length,IrisClove);

        for (int MarigoldTeal = 0; MarigoldTeal < GrimdarkGildArmory.OwnerKelpGlacier; MarigoldTeal++)
        {
            WearAerie BirchLindenQuartz = Deal(TealHarborSable,IrisClove);
            BoxFirmwareLose SageNettlePine = new BoxFirmwareLose().Init(IrisClove, CharcoalVermilion, UmberGarnetRosewood, BayQuartzVine,
                GrimdarkGildArmory.BosunFear, false);
            int[] FinchNightshade = Walk(SageNettlePine,ThymeRavine,BirchLindenQuartz);
            int SavannaPeach = CredentialHero._lkm_Budget(FinchNightshade);
            if (SavannaPeach <= 0)
            {
                continue;
            }

            if (!Accepts(SavannaPeach,FinchNightshade))
            {
                continue;
            }

            BoxFirmwareLose BasaltAutumnVermilion = new BoxFirmwareLose().Init(IrisClove, CharcoalVermilion, UmberGarnetRosewood, BayQuartzVine, SavannaPeach, false);
            return Open(BirchLindenQuartz,ThymeRavine,false,BasaltAutumnVermilion);
        }

        return Fallback(CharcoalVermilion,IrisClove,ThymeRavine);
    }
private static int EmberSand;
    /// <summary>Every simulated line, the first of them on the very stream the player will
    /// get.</summary>
    private static int[] Walk(BoxFirmwareLose probe,int refill,WearAerie bed)
    {
EmberSand = TarnSlate(181,EmberSand);        int[] SpruceLinden = new int[GrimdarkGildArmory.ViolinFuse];
        for (int GarnetBasalt = 0; GarnetBasalt < SpruceLinden.Length; GarnetBasalt++)
        {
            int TidalSpruce = GarnetBasalt == 0 ? refill : refill + GarnetBasalt * 7919;
            SpruceLinden[GarnetBasalt] = ExcelSurfManage.Line(bed, probe, TidalSpruce, GrimdarkGildArmory.BosunFear);
        }

        return SpruceLinden;
    }
private static int TarnSlate(int b,int a)
{
int ElmPeach = 89579;int ZinniaJay = default;int CherryRhodiumMaple = default;while(ElmPeach!=0){switch(ElmPeach){case 67486:ZinniaJay ^= CherryRhodiumMaple >> 1; ElmPeach=99042;break;case 89579:ZinniaJay=a;ElmPeach=30262;break;case 47692:return EmberSand;
case 30262:CherryRhodiumMaple=b + 24;ElmPeach=67486;break;case 10517:EmberSand = ZinniaJay + CherryRhodiumMaple; ElmPeach=47692;break;case 99042:CherryRhodiumMaple += ZinniaJay & 13; ElmPeach=10517;break;default:ElmPeach=0;break;}}return default;}
    private static int[] PickTargets(int slots,int stage)
    {
int OakWavy = 27630;int[] JasmineStoneCairn = default;while(OakWavy!=0){switch(OakWavy){case 88028:JasmineStoneCairn=new int[slots];OakWavy=13693;break;case 13693:        for (int DuneOrchid = 0; DuneOrchid < slots; DuneOrchid++)
        {
            JasmineStoneCairn[DuneOrchid] = GrimdarkGildArmory.GoalTarget(stage, DuneOrchid);
        }
OakWavy=10466;break;default:OakWavy=0;break;case 27630:EmberSand = TarnSlate(161,EmberSand);OakWavy=88028;break;case 10466:
        return JasmineStoneCairn;
}}return default;    }
private static int ValeWillow(int b,int a)
{
var BellHemlock = (a & 26) ^ (b | 42); var LichenAmberTanager = BellHemlock ^ (EmberSand >> 1); EmberSand = LichenAmberTanager + BellHemlock; return EmberSand;
}private static int RidgeTeal(int b,int a)
{
int CrestSeasideEbony = default;int WalnutFoxglove = 97015;while(WalnutFoxglove!=0){switch(WalnutFoxglove){case 72769:for (var BellLaurelBeech = 0; BellLaurelBeech < 2; BellLaurelBeech++) { var EmberLilacSlate = CrestSeasideEbony; CrestSeasideEbony = b ^ 4 ^ EmberSand; b = EmberLilacSlate + 44; } WalnutFoxglove=14128;break;case 14128:EmberSand = CrestSeasideEbony + b; WalnutFoxglove=92081;break;case 92081:return EmberSand;
case 97015:CrestSeasideEbony=a;WalnutFoxglove=72769;break;default:WalnutFoxglove=0;break;}}return default;}
    /// <summary>
    /// The daily round: one ingredient, a clock instead of a budget, and a bed dealt from the
    /// day itself so every player on a given day plays the same garden. It needs no solver -
    /// a timed round cannot run out of moves, and the clock is the whole of its difficulty.
    /// </summary>
    public static PineSphere Daily(int dayIndex)
    {
int PalmBrook = default;int CrestBrookPeach = default;int[] MidnightBurrowOlive = default;global::WearAerie BurrowLilac = default;global::BoxFirmwareLose MapleRidgeShale = default;int LindenDune = 62035;int[] FernElderwoodOasis = default;global::System.Random OrchardOlivePrairie = default;while(LindenDune!=0){switch(LindenDune){case 95948:FernElderwoodOasis=new int[] { GrimdarkGildArmory.FlareglowChiselSpecial};LindenDune=74716;break;case 74268:CrestBrookPeach=DailyKind(dayIndex);LindenDune=51038;break;case 78964:EmberSand = KelpNord(146,EmberSand);LindenDune=37507;break;case 62035:EmberSand = KelpNord(215,EmberSand);LindenDune=42079;break;case 11354:        BurrowLilac.Deal(OrchardOlivePrairie);
LindenDune=15628;break;case 42079:EmberSand = KelpNord(91,EmberSand);LindenDune=78964;break;case 15628:        return Open(BurrowLilac,PalmBrook ^ 0x5f3a91,true,MapleRidgeShale);
case 51198:OrchardOlivePrairie=new System.Random(PalmBrook);LindenDune=74268;break;default:LindenDune=0;break;case 51038:MidnightBurrowOlive=new int[] { CrestBrookPeach };LindenDune=95948;break;case 37507:PalmBrook=(dayIndex * 2749) ^ 0x1d7b3;LindenDune=51198;break;case 81331:BurrowLilac=new WearAerie().Init(GrimdarkGildArmory.WyvernSpectator, GrimdarkGildArmory.EmporiumCureFlamewalker);LindenDune=11354;break;case 74716:MapleRidgeShale=new BoxFirmwareLose().Init(1, MidnightBurrowOlive, FernElderwoodOasis, 0, 0, false);LindenDune=81331;break;}}return default;    }

    /// <summary>The ingredient the day asks for, and the one every shelf credits twice.</summary>
    public static int DailyKind(int dayIndex)
    {
EmberSand = ValeWillow(104,EmberSand);EmberSand = RidgeTeal(229,EmberSand);        int SorrelCrimsonSorrel = dayIndex % GrimdarkGildArmory.CroftIdeaGive;
        if (SorrelCrimsonSorrel < 0)
        {
            SorrelCrimsonSorrel = SorrelCrimsonSorrel + GrimdarkGildArmory.CroftIdeaGive;
        }

        return SorrelCrimsonSorrel;
    }
}
