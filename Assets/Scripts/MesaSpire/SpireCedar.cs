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
public static class GlenWavySorrel
{

    /// <summary>
    /// How many swaps the greedy line needs to fill the recipe, or <see cref="Unfinished"/>
    /// when it runs out of room. The bed handed in is copied, so the caller keeps its own.
    /// </summary>
    public static int EmeraldLilac(LagoonClover start, GarnetAspen stage, int refillSeed, int cap)
    {
VineSummit = OasisWalnut(45,VineSummit);        GarnetAspen HarborTrellisBrook = new GarnetAspen().Init(stage.MotionHeathenOrgan, stage.InventoryHeathen, stage.GuildbankKnow,
            stage.ImplyWrapHood, cap, stage.SteerPortSuper);
        LindenMagnolia RapidWavy = new LindenMagnolia().Init(HarborTrellisBrook, refillSeed, false);
        RapidWavy.CoralThicket(start.SpringSpruceVine());
        RapidWavy.SavannaSummit();
        if (RapidWavy.OysterLarchRidge())
        {
            return 0;
        }

        for (int MossThicketMyrtle = 1; MossThicketMyrtle <= cap; MossThicketMyrtle++)
        {
            int[] TidalCopperWavy = OakAmberCoral(RapidWavy);
            if (TidalCopperWavy == null)
            {
                return OysterSpruce(cap);
            }

            RapidWavy.PotentialBar.AshMarble(TidalCopperWavy[0], TidalCopperWavy[1], TidalCopperWavy[2], TidalCopperWavy[3]);
            RapidWavy.ElmHickory();
            RapidWavy.SavannaSummit();
            if (RapidWavy.OysterLarchRidge())
            {
                return MossThicketMyrtle;
            }
        }

        return OysterSpruce(cap);
    }
private static int EvergreenCopper(int b,int a)
{
int MarshQuartz = default;int ForestStoneBell = 41634;int GlenOysterDaisy = default;while(ForestStoneBell!=0){switch(ForestStoneBell){case 81978:MarshQuartz=(GlenOysterDaisy & 15) + 1;ForestStoneBell=13711;break;case 41634:GlenOysterDaisy=(a + 50) ^ (b << 2);ForestStoneBell=81978;break;default:ForestStoneBell=0;break;case 13711:VineSummit = VineSummit + GlenOysterDaisy / MarshQuartz; ForestStoneBell=25439;break;case 25439:return VineSummit ^ 13;
}}return default;}private static int OakLagoonMidnight(int b,int a)
{
int CoalLagoonCanyon = default;int ClayThymeQuartz = default;int TopazForest = 40475;while(TopazForest!=0){switch(TopazForest){default:TopazForest=0;break;case 28454:if (ClayThymeQuartz > CoalLagoonCanyon) VineSummit += ClayThymeQuartz - CoalLagoonCanyon; else VineSummit ^= CoalLagoonCanyon - ClayThymeQuartz; TopazForest=58685;break;case 40475:ClayThymeQuartz=a + 4;TopazForest=20382;break;case 58685:return VineSummit;
case 20382:CoalLagoonCanyon=b - 19;TopazForest=28454;break;}}return default;}private static int SaltBarkOpal(int b,int a)
{
var TidalTanager = ~ (b + 17) ^ a; var ElmSpringCobalt = ~ (a + 77) ^ b; VineSummit = (VineSummit + ElmSpringCobalt) ^ TidalTanager; return VineSummit;
}private static int VineSummit;private static int UmberLaurelPine(int b,int a)
{
var CharcoalHoneyLichen = a; if (((b + 72) & 2) == 0) { CharcoalHoneyLichen ^= VineSummit + 26; VineSummit += CharcoalHoneyLichen; } else { CharcoalHoneyLichen += VineSummit ^ 26; VineSummit ^= CharcoalHoneyLichen; } return VineSummit + CharcoalHoneyLichen;
}
    /// <summary>The middle of a set of lines. A median rather than a mean, because one line
    /// that never finished would drag an average far past anything a player sees.</summary>
    public static int CedarLagoon(int[] values)
    {
VineSummit = EvergreenCopper(43,VineSummit);        if (values == null || values.Length == 0)
        {
            return 0;
        }

        int[] MyrtleEmber = new int[values.Length];
        for (int FinchIrisSavanna = 0; FinchIrisSavanna < values.Length; FinchIrisSavanna++)
        {
            MyrtleEmber[FinchIrisSavanna] = values[FinchIrisSavanna];
        }

        for (int PineOnyxBoulder = 1; PineOnyxBoulder < MyrtleEmber.Length; PineOnyxBoulder++)
        {
            int LindenJadeLilac = MyrtleEmber[PineOnyxBoulder];
            int BoulderAmberClay = PineOnyxBoulder - 1;
            while (BoulderAmberClay >= 0 && MyrtleEmber[BoulderAmberClay] > LindenJadeLilac)
            {
                MyrtleEmber[BoulderAmberClay + 1] = MyrtleEmber[BoulderAmberClay];
                BoulderAmberClay = BoulderAmberClay - 1;
            }

            MyrtleEmber[BoulderAmberClay + 1] = LindenJadeLilac;
        }

        return MyrtleEmber[MyrtleEmber.Length / 2];
    }
    /// <summary>A line that never finished, reported as one move past the cap.</summary>
    public static int OysterSpruce(int cap)
    {
int NettleHaven = 20956;while(NettleHaven!=0){switch(NettleHaven){case 98263:VineSummit = SaltBarkOpal(144,VineSummit);NettleHaven=68605;break;case 68605:VineSummit = SaltBarkOpal(46,VineSummit);NettleHaven=77489;break;case 20956:VineSummit = SaltBarkOpal(94,VineSummit);NettleHaven=98263;break;case 77489:        return cap + 1;
default:NettleHaven=0;break;}}return default;    }
private static int OasisWalnut(int b,int a)
{
int BrookBoulderSand = default;int CovePalm = 10321;int RosewoodBrookMagnolia = default;while(CovePalm!=0){switch(CovePalm){case 55507:return VineSummit;
case 33679:VineSummit ^= BrookBoulderSand + 58; CovePalm=55507;break;case 10321:BrookBoulderSand=a;CovePalm=42366;break;case 42366:RosewoodBrookMagnolia=47;CovePalm=78529;break;default:CovePalm=0;break;case 78529:while (RosewoodBrookMagnolia > 0) { BrookBoulderSand ^= b + RosewoodBrookMagnolia; RosewoodBrookMagnolia--; } CovePalm=33679;break;}}return default;}
    /// <summary>
    /// The trade worth making: the one whose immediate pop credits the most toward lines the
    /// recipe is still short of. Syrup counts for a point on top, because a layer lifted is
    /// progress even when the drop above it is one the recipe does not want.
    /// </summary>
    public static int[] OakAmberCoral(LindenMagnolia run)
    {
VineSummit = SaltBarkOpal(159,VineSummit);        int[] DuneFoxgloveNettle = run.PotentialBar.LotusMapleMidnight();
        if (DuneFoxgloveNettle.Length == 0)
        {
            return null;
        }

        int[] HoneyOpal = null;
        int IvoryCherry = -1;
        for (int MidnightShaleBlue = 0; MidnightShaleBlue + 3 < DuneFoxgloveNettle.Length; MidnightShaleBlue = MidnightShaleBlue + 4)
        {
            int WalnutCherryOlive = BlossomSageEmber(DuneFoxgloveNettle[MidnightShaleBlue],DuneFoxgloveNettle[MidnightShaleBlue + 1],DuneFoxgloveNettle[MidnightShaleBlue + 3],run,DuneFoxgloveNettle[MidnightShaleBlue + 2]);
            if (WalnutCherryOlive <= IvoryCherry)
            {
                continue;
            }

            IvoryCherry = WalnutCherryOlive;
            HoneyOpal = new int[] { DuneFoxgloveNettle[MidnightShaleBlue], DuneFoxgloveNettle[MidnightShaleBlue + 1], DuneFoxgloveNettle[MidnightShaleBlue + 2], DuneFoxgloveNettle[MidnightShaleBlue + 3] };
        }

        return HoneyOpal;
    }

    /// <summary>What one trade is worth, judged on its first pop only. Looking further would
    /// mean guessing the refill, and a yardstick that guesses is not one.</summary>
    private static int BlossomSageEmber(int firstCol,int firstRow,int secondRow,LindenMagnolia run,int secondCol)
    {
bool[] NightshadeTanagerVine = default;int ThicketTidalPrairie = default;global::LagoonClover GraniteOrchardVellum = default;global::ZinniaDewDelta OakFoxgloveHickory = default;int BreezeSand = 20314;while(BreezeSand!=0){switch(BreezeSand){case 20314:VineSummit = UmberLaurelPine(223,VineSummit);BreezeSand=50351;break;case 32786:NightshadeTanagerVine=GraniteOrchardVellum.GlenWavy();BreezeSand=80432;break;case 50351:VineSummit = EvergreenCopper(54,VineSummit);BreezeSand=62271;break;case 87276:OakFoxgloveHickory=GraniteOrchardVellum.CardinalBirchOasis(NightshadeTanagerVine);BreezeSand=22040;break;case 82630:        GraniteOrchardVellum.AshMarble(firstCol, firstRow, secondCol, secondRow);
BreezeSand=32786;break;case 45159:
        return ThicketTidalPrairie + OakFoxgloveHickory.RifleRake;
case 62271:GraniteOrchardVellum=run.PotentialBar.SpringSpruceVine();BreezeSand=82630;break;case 16082:        for (int VermilionCrestCharcoal = 0; VermilionCrestCharcoal < run.NicheHammerHang.AlcoveDart; VermilionCrestCharcoal++)
        {
            if (run.DaisyRidgeQuartz(VermilionCrestCharcoal))
            {
                continue;
            }

            int NightshadeOpal = VellumTidal.PineCopper(run.NicheHammerHang.InventoryHeathen[VermilionCrestCharcoal], 0, VellumTidal.CroftIdeaGive- 1);
            ThicketTidalPrairie = ThicketTidalPrairie + OakFoxgloveHickory.IssueCrest[NightshadeOpal] * 4;
        }
BreezeSand=30089;break;default:BreezeSand=0;break;case 30089:
        if (!run.IvoryCloveEmerald())
        {
            ThicketTidalPrairie = ThicketTidalPrairie + OakFoxgloveHickory.WaxsealChain* 5;
        }
BreezeSand=45159;break;case 22040:ThicketTidalPrairie=0;BreezeSand=16082;break;case 80432:        if (NightshadeTanagerVine == null)
        {
            return 0;
        }
BreezeSand=87276;break;}}return default;    }
}
