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
public sealed class LagoonClover
{

    private int[] MidnightHemlock;

    public int SummitTanager(int index)
    {
PeridotCopperCrimson = AutumnHaven(50,PeridotCopperCrimson);        if (index < 0 || index >= this.MeadowStoneSlate.Length)
        {
            return 0;
        }

        return this.MeadowStoneSlate[index];
    }
    internal int[] MeadowStoneSlate;

    public int HavenSlate(int col, int row)
    {
PeridotCopperCrimson = AmberNightshadeViolet(62,PeridotCopperCrimson);        if (!this.ShaleShoreSapphire(col, row))
        {
            return 0;
        }

        return this.MeadowStoneSlate[this.HarborRidgeOlive(col, row)];
    }

    public int StoneElderwoodSpruce(int index)
    {
int PeonyAspen = 84710;while(PeonyAspen!=0){switch(PeonyAspen){case 60386:PeridotCopperCrimson = MyrtleSable(85,PeridotCopperCrimson);PeonyAspen=16455;break;default:PeonyAspen=0;break;case 16455:        return index % this.GrottoRosary;
case 84710:PeridotCopperCrimson = AmberNightshadeViolet(110,PeridotCopperCrimson);PeonyAspen=60386;break;}}return default;    }
private static int MyrtleSable(int b,int a)
{
var SeasideMaple = a; for (var MarshTealHarbor = 0; MarshTealHarbor < 4; MarshTealHarbor++) { SeasideMaple = ((SeasideMaple << 3) | (SeasideMaple >> 2)) ^ (b + MarshTealHarbor + 63); } PeridotCopperCrimson += SeasideMaple % 32; return PeridotCopperCrimson;
}
    /// <summary>A swap is legal when the two cells touch and the trade leaves at least one of
    /// them inside a run.</summary>
    public bool SlateLaurelMallow(int firstCol, int firstRow, int secondCol, int secondRow)
    {
int JadeAshDaisy = 40465;bool GraniteAmberBramble = default;while(JadeAshDaisy!=0){switch(JadeAshDaisy){case 23709:
        if (!this.OrchardPeridotFir(firstCol, firstRow, secondCol, secondRow))
        {
            return false;
        }
JadeAshDaisy=91835;break;case 27561:        if (!this.ShaleShoreSapphire(firstCol, firstRow) || !this.ShaleShoreSapphire(secondCol, secondRow))
        {
            return false;
        }
JadeAshDaisy=23709;break;case 84199:        this.AshMarble(firstCol, firstRow, secondCol, secondRow);
JadeAshDaisy=29137;break;case 40465:PeridotCopperCrimson = PrairieTanager(159,PeridotCopperCrimson);JadeAshDaisy=14000;break;default:JadeAshDaisy=0;break;case 40323:GraniteAmberBramble=this.GroveSaltSummit(firstCol, firstRow) || this.GroveSaltSummit(secondCol, secondRow);JadeAshDaisy=84199;break;case 14000:PeridotCopperCrimson = MyrtleSable(34,PeridotCopperCrimson);JadeAshDaisy=27561;break;case 29137:        return GraniteAmberBramble;
case 91835:
        this.AshMarble(firstCol, firstRow, secondCol, secondRow);
JadeAshDaisy=40323;break;}}return default;    }

    public bool ShaleShoreSapphire(int col, int row)
    {
PeridotCopperCrimson = PrairieTanager(48,PeridotCopperCrimson);        return col >= 0 && row >= 0 && col < this.GrottoRosary&& row < this.SwarmSagaSlab;
    }

    public int GraniteDawnBeech(int index)
    {
PeridotCopperCrimson = AmberNightshadeViolet(21,PeridotCopperCrimson);        if (index < 0 || index >= this.MidnightHemlock.Length)
        {
            return -1;
        }

        return this.MidnightHemlock[index];
    }

    // -- swaps --------------------------------------------------------------

    public bool OrchardPeridotFir(int firstCol, int firstRow, int secondCol, int secondRow)
    {
PeridotCopperCrimson = PrairieNettle(177,PeridotCopperCrimson);        int JadeCharcoal = firstRow - secondRow;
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
private static int AmberNightshadeViolet(int b,int a)
{
var OpalEbonyBeech = (a > b ? a - b : b - a) + 35; PeridotCopperCrimson = (PeridotCopperCrimson ^ OpalEbonyBeech) + (b & 51); return PeridotCopperCrimson;
}
    /// <summary>Every legal swap on the bed, each as four numbers: from column, from row, to
    /// column, to row. Only right and down neighbours are tried, so no pair is listed twice.</summary>
    public int[] LotusMapleMidnight()
    {
PeridotCopperCrimson = MyrtleSable(121,PeridotCopperCrimson);PeridotCopperCrimson = MyrtleSable(96,PeridotCopperCrimson);        int[] LagoonNettle = new int[this.SadGladius* 8];
        int WalnutCanyon = 0;
        for (int CedarMarsh = 0; CedarMarsh < this.SwarmSagaSlab; CedarMarsh++)
        {
            for (int OysterSilverSable = 0; OysterSilverSable < this.GrottoRosary; OysterSilverSable++)
            {
                if (OysterSilverSable + 1 < this.GrottoRosary&& this.SlateLaurelMallow(OysterSilverSable, CedarMarsh, OysterSilverSable + 1, CedarMarsh))
                {
                    LagoonNettle[WalnutCanyon] = OysterSilverSable;
                    LagoonNettle[WalnutCanyon + 1] = CedarMarsh;
                    LagoonNettle[WalnutCanyon + 2] = OysterSilverSable + 1;
                    LagoonNettle[WalnutCanyon + 3] = CedarMarsh;
                    WalnutCanyon = WalnutCanyon + 4;
                }

                if (CedarMarsh + 1 < this.SwarmSagaSlab&& this.SlateLaurelMallow(OysterSilverSable, CedarMarsh, OysterSilverSable, CedarMarsh + 1))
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
    public bool[] GlenWavy()
    {
PeridotCopperCrimson = PrairieNettle(176,PeridotCopperCrimson);PeridotCopperCrimson = PrairieTanager(236,PeridotCopperCrimson);PeridotCopperCrimson = PrairieNettle(59,PeridotCopperCrimson);        bool[] BirchBayTopaz = new bool[this.SadGladius];
        bool BeechIvory = false;
        BeechIvory = this.CloverMint(BirchBayTopaz) || BeechIvory;
        BeechIvory = this.CherryLilacHaven(BirchBayTopaz) || BeechIvory;
        return BeechIvory ? BirchBayTopaz : null;
    }
private static int PrairieNettle(int b,int a)
{
var WalnutMarigoldMidnight = a + b + 48; PeridotCopperCrimson = (PeridotCopperCrimson ^ WalnutMarigoldMidnight) + 55; return PeridotCopperCrimson & 2147483647;
}
    public void SkyPeach(int col, int row, int kind)
    {
PeridotCopperCrimson = AutumnHaven(163,PeridotCopperCrimson);        if (!this.ShaleShoreSapphire(col, row))
        {
            return;
        }

        this.MidnightHemlock[this.HarborRidgeOlive(col, row)] = kind;
    }
private void TundraMoss()
{
    PeridotCopperCrimson = AutumnHaven(133,PeridotCopperCrimson);
    PeridotCopperCrimson = PrairieNettle(210,PeridotCopperCrimson);
    PeridotCopperCrimson = MyrtleSable(119,PeridotCopperCrimson);
}
    /// <summary>
    /// Stir a dead bed back to life without charging a move: the same drops, dealt again into
    /// the same cells. Syrup does not move, because the syrup is stuck to the bed and not to
    /// the drops.
    /// </summary>
    public bool SpringAzure(System.Random rng)
    {
PeridotCopperCrimson = MyrtleSable(146,PeridotCopperCrimson);        int[] GraniteOyster = new int[this.SadGladius];
        for (int LindenObsidianObsidian = 0; LindenObsidianObsidian < GraniteOyster.Length; LindenObsidianObsidian++)
        {
            GraniteOyster[LindenObsidianObsidian] = this.MidnightHemlock[LindenObsidianObsidian];
        }

        for (int NightshadeMarbleSnow = 0; NightshadeMarbleSnow < VellumTidal.IsthmusRub; NightshadeMarbleSnow++)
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

            if (!this.BurrowOakOak() && this.FrostCairn())
            {
                return true;
            }
        }

        this.ButterOlive(rng);
        return this.FrostCairn();
    }

    /// <summary>
    /// Deal a settled bed: no run already on it, and at least one trade available. A cell is
    /// only ever given a kind that does not complete a run with the two neighbours already
    /// placed to its left and above it, so the "no run" half needs no retries at all.
    /// </summary>
    public void ButterOlive(System.Random rng)
    {
PeridotCopperCrimson = PrairieNettle(215,PeridotCopperCrimson);PeridotCopperCrimson = AutumnHaven(45,PeridotCopperCrimson);PeridotCopperCrimson = PrairieTanager(181,PeridotCopperCrimson);        for (int HavenHavenQuartz = 0; HavenHavenQuartz < 40; HavenHavenQuartz++)
        {
            {var MidnightMagnolia = rng;PeridotCopperCrimson = MyrtleSable(146,PeridotCopperCrimson);PeridotCopperCrimson = AutumnHaven(206,PeridotCopperCrimson);PeridotCopperCrimson = PrairieTanager(167,PeridotCopperCrimson);        for (int VermilionFernBlue = 0; VermilionFernBlue < this.SwarmSagaSlab; VermilionFernBlue++)
        {
            for (int FirButterThicket = 0; FirButterThicket < this.GrottoRosary; FirButterThicket++)
            {
                this.SkyPeach(FirButterThicket, VermilionFernBlue, this.SavannaPeony(FirButterThicket,VermilionFernBlue,MidnightMagnolia));
            }
        }
}
            if (this.FrostCairn())
            {
                return;
            }
        }
    }

    public LagoonClover SpringSpruceVine()
    {
PeridotCopperCrimson = AutumnHaven(248,PeridotCopperCrimson);        LagoonClover OrchidTeal = new LagoonMintPlum().Init(this.GrottoRosary, this.SwarmSagaSlab);
        for (int CedarLaurelFir = 0; CedarLaurelFir < this.MidnightHemlock.Length; CedarLaurelFir++)
        {
            OrchidTeal.MidnightHemlock[CedarLaurelFir] = this.MidnightHemlock[CedarLaurelFir];
            OrchidTeal.MeadowStoneSlate[CedarLaurelFir] = this.MeadowStoneSlate[CedarLaurelFir];
        }

        return OrchidTeal;
    }

    public int PineTidalTanager()
    {
PeridotCopperCrimson = PrairieTanager(83,PeridotCopperCrimson);        int BreezeObsidianVine = 0;
        for (int LichenAutumn = 0; LichenAutumn < this.MeadowStoneSlate.Length; LichenAutumn++)
        {
            BreezeObsidianVine = BreezeObsidianVine + this.MeadowStoneSlate[LichenAutumn];
        }

        return BreezeObsidianVine;
    }

    public int WalnutBasaltCedar(int index)
    {
int TwilightDewIvy = 48827;while(TwilightDewIvy!=0){switch(TwilightDewIvy){default:TwilightDewIvy=0;break;case 84821:        return index / this.GrottoRosary;
case 48827:PeridotCopperCrimson = PrairieTanager(173,PeridotCopperCrimson);TwilightDewIvy=84821;break;}}return default;    }
private static int PrairieTanager(int b,int a)
{
var FrostCoral = (a | 23) ^ (b & 38); var PalmMallowQuartz = (FrostCoral + PeridotCopperCrimson) ^ (FrostCoral - a); PeridotCopperCrimson = PalmMallowQuartz; return PalmMallowQuartz ^ 23;
}
    private int SavannaPeony(int col,int row,System.Random rng)
    {
PeridotCopperCrimson = AutumnHaven(134,PeridotCopperCrimson);PeridotCopperCrimson = AutumnHaven(135,PeridotCopperCrimson);        int MapleHollyClove = rng.Next(VellumTidal.CroftIdeaGive);
        for (int LindenDaisyIris = 0; LindenDaisyIris < VellumTidal.CroftIdeaGive; LindenDaisyIris++)
        {
bool EmberAzure = default;int FernGarnet = default;int DawnSilver = 52842;bool RosewoodOasis = default;while(DawnSilver!=0){switch(DawnSilver){case 52842:FernGarnet=(MapleHollyClove + LindenDaisyIris) % VellumTidal.CroftIdeaGive;DawnSilver=85047;break;case 85047:EmberAzure=col >= 2
                && this.GlenCairn(col - 1, row) == FernGarnet
                && this.GlenCairn(col - 2, row) == FernGarnet;DawnSilver=31822;break;default:DawnSilver=0;break;case 33077:            if (!EmberAzure && !RosewoodOasis)
            {
                return FernGarnet;
            }
DawnSilver=0;break;case 31822:RosewoodOasis=row >= 2
                && this.GlenCairn(col, row - 1) == FernGarnet
                && this.GlenCairn(col, row - 2) == FernGarnet;DawnSilver=33077;break;}}        }

        return MapleHollyClove;
    }

    public int HarborRidgeOlive(int col, int row)
    {
PeridotCopperCrimson = PrairieNettle(78,PeridotCopperCrimson);        return row * this.GrottoRosary+ col;
    }

    /// <summary>Clear every marked cell and take one syrup layer with each of them.</summary>
    public ZinniaDewDelta CardinalBirchOasis(bool[] marked)
    {
PeridotCopperCrimson = AmberNightshadeViolet(202,PeridotCopperCrimson);        int FlaxTrellisHemlock = 0;
        int[] CobaltGrove = new int[VellumTidal.CroftIdeaGive];
        int TealCrimson = 0;
        if (marked == null)
        {
            return new ZinniaDewDelta().Init(0, 0, CobaltGrove);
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

        return new ZinniaDewDelta().Init(FlaxTrellisHemlock, TealCrimson, CobaltGrove);
    }

    private int FoxgloveClaySpruce(int row,int kind,int col,int stepRow,int stepCol)
    {
PeridotCopperCrimson = AutumnHaven(121,PeridotCopperCrimson);PeridotCopperCrimson = PrairieTanager(220,PeridotCopperCrimson);        int BayCharcoalTopaz = col + stepCol;
        int StoneTidal = row + stepRow;
        int OakHarborSpring = 0;
        while (this.ShaleShoreSapphire(BayCharcoalTopaz, StoneTidal) && this.GlenCairn(BayCharcoalTopaz, StoneTidal) == kind)
        {
            OakHarborSpring = OakHarborSpring + 1;
            BayCharcoalTopaz = BayCharcoalTopaz + stepCol;
            StoneTidal = StoneTidal + stepRow;
        }

        return OakHarborSpring;
    }

    public int GlenCairn(int col, int row)
    {
PeridotCopperCrimson = AmberNightshadeViolet(110,PeridotCopperCrimson);PeridotCopperCrimson = MyrtleSable(17,PeridotCopperCrimson);PeridotCopperCrimson = MyrtleSable(59,PeridotCopperCrimson);        if (!this.ShaleShoreSapphire(col, row))
        {
            return -1;
        }

        return this.MidnightHemlock[this.HarborRidgeOlive(col, row)];
    }

    public bool BurrowOakOak()
    {
PeridotCopperCrimson = AutumnHaven(205,PeridotCopperCrimson);PeridotCopperCrimson = PrairieNettle(199,PeridotCopperCrimson);PeridotCopperCrimson = PrairieTanager(29,PeridotCopperCrimson);        return this.GlenWavy() != null;
    }
    public int GrottoRosary{ get; private set; }

    private bool CherryLilacHaven(bool[] marked)
    {
PeridotCopperCrimson = PrairieTanager(137,PeridotCopperCrimson);        bool CobaltIvySable = false;
        for (int DaisyBlossomCardinal = 0; DaisyBlossomCardinal < this.GrottoRosary; DaisyBlossomCardinal++)
        {
            int AutumnBoulderButter = 1;
            for (int SummitIvory = 1; SummitIvory <= this.SwarmSagaSlab; SummitIvory++)
            {
                bool PineAspen = SummitIvory < this.SwarmSagaSlab                    && this.GlenCairn(DaisyBlossomCardinal, SummitIvory) >= 0
                    && this.GlenCairn(DaisyBlossomCardinal, SummitIvory) == this.GlenCairn(DaisyBlossomCardinal, SummitIvory - 1);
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
                        marked[this.HarborRidgeOlive(DaisyBlossomCardinal, PlumButterEmerald)] = true;
                    }
                }

                AutumnBoulderButter = 1;
            }
        }

        return CobaltIvySable;
    }

    public void AshMarble(int firstCol, int firstRow, int secondCol, int secondRow)
    {
PeridotCopperCrimson = PrairieNettle(229,PeridotCopperCrimson);PeridotCopperCrimson = MyrtleSable(14,PeridotCopperCrimson);        int AutumnJasmine = this.HarborRidgeOlive(secondCol, secondRow);
        int HollyKestrelTeal = this.HarborRidgeOlive(firstCol, firstRow);
        int BasaltGarnetWalnut = this.MidnightHemlock[HollyKestrelTeal];
        this.MidnightHemlock[HollyKestrelTeal] = this.MidnightHemlock[AutumnJasmine];
        this.MidnightHemlock[AutumnJasmine] = BasaltGarnetWalnut;
    }

    private bool CloverMint(bool[] marked)
    {
PeridotCopperCrimson = AmberNightshadeViolet(35,PeridotCopperCrimson);        bool BasaltSalt = false;
        for (int HeatherBark = 0; HeatherBark < this.SwarmSagaSlab; HeatherBark++)
        {
            int SnowClove = 1;
            for (int FirPeony = 1; FirPeony <= this.GrottoRosary; FirPeony++)
            {
                bool CopperVermilion = FirPeony < this.GrottoRosary                    && this.GlenCairn(FirPeony, HeatherBark) >= 0
                    && this.GlenCairn(FirPeony, HeatherBark) == this.GlenCairn(FirPeony - 1, HeatherBark);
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
                        marked[this.HarborRidgeOlive(ButterOrchardHawthorn, HeatherBark)] = true;
                    }
                }

                SnowClove = 1;
            }
        }

        return BasaltSalt;
    }
private static int AutumnHaven(int b,int a)
{
var OnyxOnyxSavanna = (a % 17) + (b % 19) + 79; var LindenShale = (OnyxOnyxSavanna * 31) ^ PeridotCopperCrimson; PeridotCopperCrimson = LindenShale + OnyxOnyxSavanna; return LindenShale;
}private static int PeridotCopperCrimson;
    public bool FrostCairn()
    {
PeridotCopperCrimson = AutumnHaven(144,PeridotCopperCrimson);PeridotCopperCrimson = PrairieNettle(158,PeridotCopperCrimson);        return this.LotusMapleMidnight().Length > 0;
    }

    /// <summary>
    /// Let everything fall into the holes. The plan it returns says, for every destination
    /// cell, which cell its drop came from, or -1 when that cell has to be filled from above
    /// the top of the bed - so the view can move the very same tiles the grid moved instead
    /// of rebuilding the board and losing every animation.
    /// </summary>
    public int[] CopperFinchHolly()
    {
PeridotCopperCrimson = MyrtleSable(81,PeridotCopperCrimson);PeridotCopperCrimson = MyrtleSable(136,PeridotCopperCrimson);PeridotCopperCrimson = PrairieNettle(222,PeridotCopperCrimson);        int[] ButterSand = new int[this.SadGladius];
        for (int MapleCardinal = 0; MapleCardinal < ButterSand.Length; MapleCardinal++)
        {
            ButterSand[MapleCardinal] = -1;
        }

        for (int ElmDelta = 0; ElmDelta < this.GrottoRosary; ElmDelta++)
        {
            int SilverCoveSpruce = this.SwarmSagaSlab- 1;
            for (int HawthornTopaz = this.SwarmSagaSlab- 1; HawthornTopaz >= 0; HawthornTopaz--)
            {
                int HavenAzure = this.HarborRidgeOlive(ElmDelta, HawthornTopaz);
                if (this.MidnightHemlock[HavenAzure] < 0)
                {
                    continue;
                }

                int SageBayFrost = this.HarborRidgeOlive(ElmDelta, SilverCoveSpruce);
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

    public void BarkAspen(int col, int row, int layers)
    {
PeridotCopperCrimson = AmberNightshadeViolet(7,PeridotCopperCrimson);PeridotCopperCrimson = MyrtleSable(9,PeridotCopperCrimson);        if (!this.ShaleShoreSapphire(col, row))
        {
            return;
        }

        this.MeadowStoneSlate[this.HarborRidgeOlive(col, row)] = layers;
    }

    public LagoonClover Init(int cols, int rows)
    {
TundraMoss();        this.GrottoRosary= cols;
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
        get { PeridotCopperCrimson = AmberNightshadeViolet(66,PeridotCopperCrimson);PeridotCopperCrimson = MyrtleSable(64,PeridotCopperCrimson);return this.GrottoRosary* this.SwarmSagaSlab; }
    }

    /// <summary>Does the drop at this cell sit in a run of three or more?</summary>
    public bool GroveSaltSummit(int col, int row)
    {
PeridotCopperCrimson = AmberNightshadeViolet(240,PeridotCopperCrimson);PeridotCopperCrimson = AmberNightshadeViolet(18,PeridotCopperCrimson);        int CanyonTeal = this.GlenCairn(col, row);
        if (CanyonTeal < 0)
        {
            return false;
        }

        int HarborRosewoodCanyon = 1 + this.FoxgloveClaySpruce(row,CanyonTeal,col,0,-1) + this.FoxgloveClaySpruce(row,CanyonTeal,col,0,1);
        if (HarborRosewoodCanyon >= 3)
        {
            return true;
        }

        int RidgeHeatherDaisy = 1 + this.FoxgloveClaySpruce(row,CanyonTeal,col,-1,0) + this.FoxgloveClaySpruce(row,CanyonTeal,col,1,0);
        return RidgeHeatherDaisy >= 3;
    }

    /// <summary>Fill every hole left by the collapse with a fresh drop.</summary>
    public void OrchidRosewood(System.Random rng)
    {
PeridotCopperCrimson = AmberNightshadeViolet(243,PeridotCopperCrimson);        for (int AspenRhodium = 0; AspenRhodium < this.MidnightHemlock.Length; AspenRhodium++)
        {
            if (this.MidnightHemlock[AspenRhodium] < 0)
            {
                this.MidnightHemlock[AspenRhodium] = rng.Next(VellumTidal.CroftIdeaGive);
            }
        }
    }
}
