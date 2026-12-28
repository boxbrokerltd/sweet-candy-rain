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
public sealed class WearAerie
{

    private int[] MidnightHemlock;

    public int SyrupAt(int index)
    {
PeridotCopperCrimson = EmberCliffNimbus(50,PeridotCopperCrimson);        if (index < 0 || index >= this.MeadowStoneSlate.Length)
        {
            return 0;
        }

        return this.MeadowStoneSlate[index];
    }
    private int[] MeadowStoneSlate;

    public int Syrup(int col, int row)
    {
PeridotCopperCrimson = HazeTamarOak(62,PeridotCopperCrimson);        if (!this.Inside(col, row))
        {
            return 0;
        }

        return this.MeadowStoneSlate[this.At(col, row)];
    }

    public int ColOf(int index)
    {
int PeonyAspen = 84710;while(PeonyAspen!=0){switch(PeonyAspen){case 60386:PeridotCopperCrimson = OakLarchCoral(85,PeridotCopperCrimson);PeonyAspen=16455;break;default:PeonyAspen=0;break;case 16455:        return index % this.GrottoRosary;
case 84710:PeridotCopperCrimson = HazeTamarOak(110,PeridotCopperCrimson);PeonyAspen=60386;break;}}return default;    }
private static int OakLarchCoral(int b,int a)
{
var SeasideMaple = a; for (var MarshTealHarbor = 0; MarshTealHarbor < 4; MarshTealHarbor++) { SeasideMaple = ((SeasideMaple << 3) | (SeasideMaple >> 2)) ^ (b + MarshTealHarbor + 63); } PeridotCopperCrimson += SeasideMaple % 32; return PeridotCopperCrimson;
}
    /// <summary>A swap is legal when the two cells touch and the trade leaves at least one of
    /// them inside a run.</summary>
    public bool LegalSwap(int firstCol, int firstRow, int secondCol, int secondRow)
    {
int JadeAshDaisy = 40465;bool GraniteAmberBramble = default;while(JadeAshDaisy!=0){switch(JadeAshDaisy){case 23709:
        if (!this.Adjacent(firstCol, firstRow, secondCol, secondRow))
        {
            return false;
        }
JadeAshDaisy=91835;break;case 27561:        if (!this.Inside(firstCol, firstRow) || !this.Inside(secondCol, secondRow))
        {
            return false;
        }
JadeAshDaisy=23709;break;case 84199:        this.Swap(firstCol, firstRow, secondCol, secondRow);
JadeAshDaisy=29137;break;case 40465:PeridotCopperCrimson = RowanFern(159,PeridotCopperCrimson);JadeAshDaisy=14000;break;default:JadeAshDaisy=0;break;case 40323:GraniteAmberBramble=this.RunThrough(firstCol, firstRow) || this.RunThrough(secondCol, secondRow);JadeAshDaisy=84199;break;case 14000:PeridotCopperCrimson = OakLarchCoral(34,PeridotCopperCrimson);JadeAshDaisy=27561;break;case 29137:        return GraniteAmberBramble;
case 91835:
        this.Swap(firstCol, firstRow, secondCol, secondRow);
JadeAshDaisy=40323;break;}}return default;    }

    public bool Inside(int col, int row)
    {
PeridotCopperCrimson = RowanFern(48,PeridotCopperCrimson);        return col >= 0 && row >= 0 && col < this.GrottoRosary&& row < this.SwarmSagaSlab;
    }

    public int KindAt(int index)
    {
PeridotCopperCrimson = HazeTamarOak(21,PeridotCopperCrimson);        if (index < 0 || index >= this.MidnightHemlock.Length)
        {
            return -1;
        }

        return this.MidnightHemlock[index];
    }

    // -- swaps --------------------------------------------------------------

    public bool Adjacent(int firstCol, int firstRow, int secondCol, int secondRow)
    {
PeridotCopperCrimson = GableReed(177,PeridotCopperCrimson);        int JadeCharcoal = firstRow - secondRow;
        int IvyEmeraldLavender = firstCol - secondCol;
        if (IvyEmeraldLavender < 0)
        {
            IvyEmeraldLavender = -IvyEmeraldLavender;
        }

        if (JadeCharcoal < 0)
        {
            JadeCharcoal = -JadeCharcoal;
        }

        return IvyEmeraldLavender + JadeCharcoal == 1;
    }
private static int HazeTamarOak(int b,int a)
{
var OpalEbonyBeech = (a > b ? a - b : b - a) + 35; PeridotCopperCrimson = (PeridotCopperCrimson ^ OpalEbonyBeech) + (b & 51); return PeridotCopperCrimson;
}
    /// <summary>Every legal swap on the bed, each as four numbers: from column, from row, to
    /// column, to row. Only right and down neighbours are tried, so no pair is listed twice.</summary>
    public int[] LegalSwaps()
    {
PeridotCopperCrimson = OakLarchCoral(121,PeridotCopperCrimson);PeridotCopperCrimson = OakLarchCoral(96,PeridotCopperCrimson);        int[] LagoonNettle = new int[this.SadGladius* 8];
        int WalnutCanyon = 0;
        for (int CedarMarsh = 0; CedarMarsh < this.SwarmSagaSlab; CedarMarsh++)
        {
            for (int OysterSilverSable = 0; OysterSilverSable < this.GrottoRosary; OysterSilverSable++)
            {
                if (OysterSilverSable + 1 < this.GrottoRosary&& this.LegalSwap(OysterSilverSable, CedarMarsh, OysterSilverSable + 1, CedarMarsh))
                {
                    LagoonNettle[WalnutCanyon] = OysterSilverSable;
                    LagoonNettle[WalnutCanyon + 1] = CedarMarsh;
                    LagoonNettle[WalnutCanyon + 2] = OysterSilverSable + 1;
                    LagoonNettle[WalnutCanyon + 3] = CedarMarsh;
                    WalnutCanyon = WalnutCanyon + 4;
                }

                if (CedarMarsh + 1 < this.SwarmSagaSlab&& this.LegalSwap(OysterSilverSable, CedarMarsh, OysterSilverSable, CedarMarsh + 1))
                {
                    LagoonNettle[WalnutCanyon] = OysterSilverSable;
                    LagoonNettle[WalnutCanyon + 1] = CedarMarsh;
                    LagoonNettle[WalnutCanyon + 2] = OysterSilverSable;
                    LagoonNettle[WalnutCanyon + 3] = CedarMarsh + 1;
                    WalnutCanyon = WalnutCanyon + 4;
                }
            }
        }

        int[] BrambleEvergreen = new int[WalnutCanyon];
        for (int TwilightLilacIvy = 0; TwilightLilacIvy < WalnutCanyon; TwilightLilacIvy++)
        {
            BrambleEvergreen[TwilightLilacIvy] = LagoonNettle[TwilightLilacIvy];
        }

        return BrambleEvergreen;
    }

    // -- matching -----------------------------------------------------------

    /// <summary>Every cell that sits in a run of three or more, or null when the bed is
    /// settled. Null rather than an all-false array so a caller cannot forget to check.</summary>
    public bool[] Matches()
    {
PeridotCopperCrimson = GableReed(176,PeridotCopperCrimson);PeridotCopperCrimson = RowanFern(236,PeridotCopperCrimson);PeridotCopperCrimson = GableReed(59,PeridotCopperCrimson);        bool[] BirchBayTopaz = new bool[this.SadGladius];
        bool BeechIvory = false;
        BeechIvory = this.MarkRows(BirchBayTopaz) || BeechIvory;
        BeechIvory = this.MarkCols(BirchBayTopaz) || BeechIvory;
        return BeechIvory ? BirchBayTopaz : null;
    }
private static int GableReed(int b,int a)
{
var WalnutMarigoldMidnight = a + b + 48; PeridotCopperCrimson = (PeridotCopperCrimson ^ WalnutMarigoldMidnight) + 55; return PeridotCopperCrimson & 2147483647;
}
    public void SetKind(int col, int row, int kind)
    {
PeridotCopperCrimson = EmberCliffNimbus(163,PeridotCopperCrimson);        if (!this.Inside(col, row))
        {
            return;
        }

        this.MidnightHemlock[this.At(col, row)] = kind;
    }
private void _h68kzph1iy()
{
    PeridotCopperCrimson = EmberCliffNimbus(133,PeridotCopperCrimson);
    PeridotCopperCrimson = GableReed(210,PeridotCopperCrimson);
    PeridotCopperCrimson = OakLarchCoral(119,PeridotCopperCrimson);
}
    /// <summary>
    /// Stir a dead bed back to life without charging a move: the same drops, dealt again into
    /// the same cells. Syrup does not move, because the syrup is stuck to the bed and not to
    /// the drops.
    /// </summary>
    public bool Reshuffle(System.Random rng)
    {
PeridotCopperCrimson = OakLarchCoral(146,PeridotCopperCrimson);        int[] GraniteOyster = new int[this.SadGladius];
        for (int LindenObsidianObsidian = 0; LindenObsidianObsidian < GraniteOyster.Length; LindenObsidianObsidian++)
        {
            GraniteOyster[LindenObsidianObsidian] = this.MidnightHemlock[LindenObsidianObsidian];
        }

        for (int NightshadeMarbleSnow = 0; NightshadeMarbleSnow < GrimdarkGildArmory.IsthmusRub; NightshadeMarbleSnow++)
        {
            for (int AutumnCoveRidge = GraniteOyster.Length - 1; AutumnCoveRidge > 0; AutumnCoveRidge--)
            {
                int TanagerBirch = GraniteOyster[AutumnCoveRidge];
                int ClovePlumSorrel = rng.Next(AutumnCoveRidge + 1);
                GraniteOyster[AutumnCoveRidge] = GraniteOyster[ClovePlumSorrel];
                GraniteOyster[ClovePlumSorrel] = TanagerBirch;
            }

            for (int GraniteIrisNightshade = 0; GraniteIrisNightshade < GraniteOyster.Length; GraniteIrisNightshade++)
            {
                this.MidnightHemlock[GraniteIrisNightshade] = GraniteOyster[GraniteIrisNightshade];
            }

            if (!this.AnyMatch() && this.AnyLegalSwap())
            {
                return true;
            }
        }

        this.Deal(rng);
        return this.AnyLegalSwap();
    }

    /// <summary>
    /// Deal a settled bed: no run already on it, and at least one trade available. A cell is
    /// only ever given a kind that does not complete a run with the two neighbours already
    /// placed to its left and above it, so the "no run" half needs no retries at all.
    /// </summary>
    public void Deal(System.Random rng)
    {
PeridotCopperCrimson = GableReed(215,PeridotCopperCrimson);PeridotCopperCrimson = EmberCliffNimbus(45,PeridotCopperCrimson);PeridotCopperCrimson = RowanFern(181,PeridotCopperCrimson);        for (int HavenHavenQuartz = 0; HavenHavenQuartz < 40; HavenHavenQuartz++)
        {
            {var MidnightMagnolia = rng;PeridotCopperCrimson = OakLarchCoral(146,PeridotCopperCrimson);PeridotCopperCrimson = EmberCliffNimbus(206,PeridotCopperCrimson);PeridotCopperCrimson = RowanFern(167,PeridotCopperCrimson);        for (int VermilionFernBlue = 0; VermilionFernBlue < this.SwarmSagaSlab; VermilionFernBlue++)
        {
            for (int FirButterThicket = 0; FirButterThicket < this.GrottoRosary; FirButterThicket++)
            {
                this.SetKind(FirButterThicket, VermilionFernBlue, this.SafeKind(FirButterThicket,VermilionFernBlue,MidnightMagnolia));
            }
        }
}
            if (this.AnyLegalSwap())
            {
                return;
            }
        }
    }

    public WearAerie Copy()
    {
PeridotCopperCrimson = EmberCliffNimbus(248,PeridotCopperCrimson);        WearAerie OrchidTeal = new WearAerie().Init(this.GrottoRosary, this.SwarmSagaSlab);
        for (int CedarLaurelFir = 0; CedarLaurelFir < this.MidnightHemlock.Length; CedarLaurelFir++)
        {
            OrchidTeal.MidnightHemlock[CedarLaurelFir] = this.MidnightHemlock[CedarLaurelFir];
            OrchidTeal.MeadowStoneSlate[CedarLaurelFir] = this.MeadowStoneSlate[CedarLaurelFir];
        }

        return OrchidTeal;
    }

    public int SyrupTotal()
    {
PeridotCopperCrimson = RowanFern(83,PeridotCopperCrimson);        int BreezeObsidianVine = 0;
        for (int LichenAutumn = 0; LichenAutumn < this.MeadowStoneSlate.Length; LichenAutumn++)
        {
            BreezeObsidianVine = BreezeObsidianVine + this.MeadowStoneSlate[LichenAutumn];
        }

        return BreezeObsidianVine;
    }

    public int RowOf(int index)
    {
int TwilightDewIvy = 48827;while(TwilightDewIvy!=0){switch(TwilightDewIvy){default:TwilightDewIvy=0;break;case 84821:        return index / this.GrottoRosary;
case 48827:PeridotCopperCrimson = RowanFern(173,PeridotCopperCrimson);TwilightDewIvy=84821;break;}}return default;    }
private static int RowanFern(int b,int a)
{
var FrostCoral = (a | 23) ^ (b & 38); var PalmMallowQuartz = (FrostCoral + PeridotCopperCrimson) ^ (FrostCoral - a); PeridotCopperCrimson = PalmMallowQuartz; return PalmMallowQuartz ^ 23;
}
    private int SafeKind(int col,int row,System.Random rng)
    {
PeridotCopperCrimson = EmberCliffNimbus(134,PeridotCopperCrimson);PeridotCopperCrimson = EmberCliffNimbus(135,PeridotCopperCrimson);        int MapleHollyClove = rng.Next(GrimdarkGildArmory.CroftIdeaGive);
        for (int LindenDaisyIris = 0; LindenDaisyIris < GrimdarkGildArmory.CroftIdeaGive; LindenDaisyIris++)
        {
bool EmberAzure = default;int FernGarnet = default;int DawnSilver = 52842;bool RosewoodOasis = default;while(DawnSilver!=0){switch(DawnSilver){case 52842:FernGarnet=(MapleHollyClove + LindenDaisyIris) % GrimdarkGildArmory.CroftIdeaGive;DawnSilver=85047;break;case 85047:EmberAzure=col >= 2
                && this.Kind(col - 1, row) == FernGarnet
                && this.Kind(col - 2, row) == FernGarnet;DawnSilver=31822;break;default:DawnSilver=0;break;case 33077:            if (!EmberAzure && !RosewoodOasis)
            {
                return FernGarnet;
            }
DawnSilver=0;break;case 31822:RosewoodOasis=row >= 2
                && this.Kind(col, row - 1) == FernGarnet
                && this.Kind(col, row - 2) == FernGarnet;DawnSilver=33077;break;}}        }

        return MapleHollyClove;
    }

    public int At(int col, int row)
    {
PeridotCopperCrimson = GableReed(78,PeridotCopperCrimson);        return row * this.GrottoRosary+ col;
    }

    /// <summary>Clear every marked cell and take one syrup layer with each of them.</summary>
    public SeriousMaintankBarrow ApplyPop(bool[] marked)
    {
PeridotCopperCrimson = HazeTamarOak(202,PeridotCopperCrimson);        int FlaxTrellisHemlock = 0;
        int[] CobaltGrove = new int[GrimdarkGildArmory.CroftIdeaGive];
        int TealCrimson = 0;
        if (marked == null)
        {
            return new SeriousMaintankBarrow().Init(0, 0, CobaltGrove);
        }

        for (int CrimsonRavineLavender = 0; CrimsonRavineLavender < marked.Length; CrimsonRavineLavender++)
        {
            if (!marked[CrimsonRavineLavender])
            {
                continue;
            }

            int SableBasaltValley = this.MidnightHemlock[CrimsonRavineLavender];
            if (SableBasaltValley < 0)
            {
                continue;
            }

            if (SableBasaltValley < CobaltGrove.Length)
            {
                CobaltGrove[SableBasaltValley] = CobaltGrove[SableBasaltValley] + 1;
            }

            FlaxTrellisHemlock = FlaxTrellisHemlock + 1;
            this.MidnightHemlock[CrimsonRavineLavender] = -1;
            if (this.MeadowStoneSlate[CrimsonRavineLavender] > 0)
            {
                this.MeadowStoneSlate[CrimsonRavineLavender] = this.MeadowStoneSlate[CrimsonRavineLavender] - 1;
                TealCrimson = TealCrimson + 1;
            }
        }

        return new SeriousMaintankBarrow().Init(FlaxTrellisHemlock, TealCrimson, CobaltGrove);
    }

    private int Reach(int row,int kind,int col,int stepRow,int stepCol)
    {
PeridotCopperCrimson = EmberCliffNimbus(121,PeridotCopperCrimson);PeridotCopperCrimson = RowanFern(220,PeridotCopperCrimson);        int BayCharcoalTopaz = col + stepCol;
        int StoneTidal = row + stepRow;
        int OakHarborSpring = 0;
        while (this.Inside(BayCharcoalTopaz, StoneTidal) && this.Kind(BayCharcoalTopaz, StoneTidal) == kind)
        {
            OakHarborSpring = OakHarborSpring + 1;
            BayCharcoalTopaz = BayCharcoalTopaz + stepCol;
            StoneTidal = StoneTidal + stepRow;
        }

        return OakHarborSpring;
    }

    public int Kind(int col, int row)
    {
PeridotCopperCrimson = HazeTamarOak(110,PeridotCopperCrimson);PeridotCopperCrimson = OakLarchCoral(17,PeridotCopperCrimson);PeridotCopperCrimson = OakLarchCoral(59,PeridotCopperCrimson);        if (!this.Inside(col, row))
        {
            return -1;
        }

        return this.MidnightHemlock[this.At(col, row)];
    }

    public bool AnyMatch()
    {
PeridotCopperCrimson = EmberCliffNimbus(205,PeridotCopperCrimson);PeridotCopperCrimson = GableReed(199,PeridotCopperCrimson);PeridotCopperCrimson = RowanFern(29,PeridotCopperCrimson);        return this.Matches() != null;
    }
    public int GrottoRosary{ get; private set; }

    private bool MarkCols(bool[] marked)
    {
PeridotCopperCrimson = RowanFern(137,PeridotCopperCrimson);        bool CobaltIvySable = false;
        for (int DaisyBlossomCardinal = 0; DaisyBlossomCardinal < this.GrottoRosary; DaisyBlossomCardinal++)
        {
            int AutumnBoulderButter = 1;
            for (int SummitIvory = 1; SummitIvory <= this.SwarmSagaSlab; SummitIvory++)
            {
                bool PineAspen = SummitIvory < this.SwarmSagaSlab                    && this.Kind(DaisyBlossomCardinal, SummitIvory) >= 0
                    && this.Kind(DaisyBlossomCardinal, SummitIvory) == this.Kind(DaisyBlossomCardinal, SummitIvory - 1);
                if (PineAspen)
                {
                    AutumnBoulderButter = AutumnBoulderButter + 1;
                    continue;
                }

                if (AutumnBoulderButter >= 3)
                {
                    CobaltIvySable = true;
                    for (int PlumButterEmerald = SummitIvory - AutumnBoulderButter; PlumButterEmerald < SummitIvory; PlumButterEmerald++)
                    {
                        marked[this.At(DaisyBlossomCardinal, PlumButterEmerald)] = true;
                    }
                }

                AutumnBoulderButter = 1;
            }
        }

        return CobaltIvySable;
    }

    public void Swap(int firstCol, int firstRow, int secondCol, int secondRow)
    {
PeridotCopperCrimson = GableReed(229,PeridotCopperCrimson);PeridotCopperCrimson = OakLarchCoral(14,PeridotCopperCrimson);        int AutumnJasmine = this.At(secondCol, secondRow);
        int HollyKestrelTeal = this.At(firstCol, firstRow);
        int BasaltGarnetWalnut = this.MidnightHemlock[HollyKestrelTeal];
        this.MidnightHemlock[HollyKestrelTeal] = this.MidnightHemlock[AutumnJasmine];
        this.MidnightHemlock[AutumnJasmine] = BasaltGarnetWalnut;
    }

    private bool MarkRows(bool[] marked)
    {
PeridotCopperCrimson = HazeTamarOak(35,PeridotCopperCrimson);        bool BasaltSalt = false;
        for (int HeatherBark = 0; HeatherBark < this.SwarmSagaSlab; HeatherBark++)
        {
            int SnowClove = 1;
            for (int FirPeony = 1; FirPeony <= this.GrottoRosary; FirPeony++)
            {
                bool CopperVermilion = FirPeony < this.GrottoRosary                    && this.Kind(FirPeony, HeatherBark) >= 0
                    && this.Kind(FirPeony, HeatherBark) == this.Kind(FirPeony - 1, HeatherBark);
                if (CopperVermilion)
                {
                    SnowClove = SnowClove + 1;
                    continue;
                }

                if (SnowClove >= 3)
                {
                    BasaltSalt = true;
                    for (int ButterOrchardHawthorn = FirPeony - SnowClove; ButterOrchardHawthorn < FirPeony; ButterOrchardHawthorn++)
                    {
                        marked[this.At(ButterOrchardHawthorn, HeatherBark)] = true;
                    }
                }

                SnowClove = 1;
            }
        }

        return BasaltSalt;
    }
private static int EmberCliffNimbus(int b,int a)
{
var OnyxOnyxSavanna = (a % 17) + (b % 19) + 79; var LindenShale = (OnyxOnyxSavanna * 31) ^ PeridotCopperCrimson; PeridotCopperCrimson = LindenShale + OnyxOnyxSavanna; return LindenShale;
}private static int PeridotCopperCrimson;
    public bool AnyLegalSwap()
    {
PeridotCopperCrimson = EmberCliffNimbus(144,PeridotCopperCrimson);PeridotCopperCrimson = GableReed(158,PeridotCopperCrimson);        return this.LegalSwaps().Length > 0;
    }

    /// <summary>
    /// Let everything fall into the holes. The plan it returns says, for every destination
    /// cell, which cell its drop came from, or -1 when that cell has to be filled from above
    /// the top of the bed - so the view can move the very same tiles the grid moved instead
    /// of rebuilding the board and losing every animation.
    /// </summary>
    public int[] Collapse()
    {
PeridotCopperCrimson = OakLarchCoral(81,PeridotCopperCrimson);PeridotCopperCrimson = OakLarchCoral(136,PeridotCopperCrimson);PeridotCopperCrimson = GableReed(222,PeridotCopperCrimson);        int[] ButterSand = new int[this.SadGladius];
        for (int MapleCardinal = 0; MapleCardinal < ButterSand.Length; MapleCardinal++)
        {
            ButterSand[MapleCardinal] = -1;
        }

        for (int ElmDelta = 0; ElmDelta < this.GrottoRosary; ElmDelta++)
        {
            int SilverCoveSpruce = this.SwarmSagaSlab- 1;
            for (int HawthornTopaz = this.SwarmSagaSlab- 1; HawthornTopaz >= 0; HawthornTopaz--)
            {
                int HavenAzure = this.At(ElmDelta, HawthornTopaz);
                if (this.MidnightHemlock[HavenAzure] < 0)
                {
                    continue;
                }

                int SageBayFrost = this.At(ElmDelta, SilverCoveSpruce);
                ButterSand[SageBayFrost] = HavenAzure;
                SilverCoveSpruce = SilverCoveSpruce - 1;
            }
        }

        int[] EvergreenTwilight = new int[this.SadGladius];
        for (int MeadowIvory = 0; MeadowIvory < EvergreenTwilight.Length; MeadowIvory++)
        {
            EvergreenTwilight[MeadowIvory] = -1;
        }

        for (int HickoryMint = 0; HickoryMint < ButterSand.Length; HickoryMint++)
        {
            if (ButterSand[HickoryMint] >= 0)
            {
                EvergreenTwilight[HickoryMint] = this.MidnightHemlock[ButterSand[HickoryMint]];
            }
        }

        for (int AzureCherryPrairie = 0; AzureCherryPrairie < this.MidnightHemlock.Length; AzureCherryPrairie++)
        {
            this.MidnightHemlock[AzureCherryPrairie] = EvergreenTwilight[AzureCherryPrairie];
        }

        return ButterSand;
    }

    public int SwarmSagaSlab{ get; private set; }

    public void SetSyrup(int col, int row, int layers)
    {
PeridotCopperCrimson = HazeTamarOak(7,PeridotCopperCrimson);PeridotCopperCrimson = OakLarchCoral(9,PeridotCopperCrimson);        if (!this.Inside(col, row))
        {
            return;
        }

        this.MeadowStoneSlate[this.At(col, row)] = layers;
    }

    public WearAerie Init(int cols, int rows)
    {
_h68kzph1iy();        this.GrottoRosary= cols;
        this.SwarmSagaSlab= rows;
        this.MidnightHemlock = new int[cols * rows];
        this.MeadowStoneSlate = new int[cols * rows];
        for (int IvoryMint = 0; IvoryMint < this.MidnightHemlock.Length; IvoryMint++)
        {
            this.MidnightHemlock[IvoryMint] = -1;
        }

        return this;
    }

    public int SadGladius    {
        get { PeridotCopperCrimson = HazeTamarOak(66,PeridotCopperCrimson);PeridotCopperCrimson = OakLarchCoral(64,PeridotCopperCrimson);return this.GrottoRosary* this.SwarmSagaSlab; }
    }

    /// <summary>Does the drop at this cell sit in a run of three or more?</summary>
    public bool RunThrough(int col, int row)
    {
PeridotCopperCrimson = HazeTamarOak(240,PeridotCopperCrimson);PeridotCopperCrimson = HazeTamarOak(18,PeridotCopperCrimson);        int CanyonTeal = this.Kind(col, row);
        if (CanyonTeal < 0)
        {
            return false;
        }

        int HarborRosewoodCanyon = 1 + this.Reach(row,CanyonTeal,col,0,-1) + this.Reach(row,CanyonTeal,col,0,1);
        if (HarborRosewoodCanyon >= 3)
        {
            return true;
        }

        int RidgeHeatherDaisy = 1 + this.Reach(row,CanyonTeal,col,-1,0) + this.Reach(row,CanyonTeal,col,1,0);
        return RidgeHeatherDaisy >= 3;
    }

    /// <summary>Fill every hole left by the collapse with a fresh drop.</summary>
    public void Refill(System.Random rng)
    {
PeridotCopperCrimson = HazeTamarOak(243,PeridotCopperCrimson);        for (int AspenRhodium = 0; AspenRhodium < this.MidnightHemlock.Length; AspenRhodium++)
        {
            if (this.MidnightHemlock[AspenRhodium] < 0)
            {
                this.MidnightHemlock[AspenRhodium] = rng.Next(GrimdarkGildArmory.CroftIdeaGive);
            }
        }
    }
}
