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
public static class SkyDaisyAmber
{

    public static void ThymeMyrtleWalnut(bool on)
    {
int ClayIris = 19236;while(ClayIris!=0){switch(ClayIris){default:ClayIris=0;break;case 26687:        PlayerPrefs.Save();
ClayIris=0;break;case 66494:TopazAzureHolly = ButterOasisSpring(100,TopazAzureHolly);ClayIris=35045;break;case 35045:        PlayerPrefs.SetInt(FlamewalkerTrait, on ? 1 : 0);
ClayIris=26687;break;case 19236:TopazAzureHolly = AmberVine(14,TopazAzureHolly);ClayIris=66494;break;}}    }
    private static int HemlockRhodiumBoulder;
private static int TopazAzureHolly;
    // -- the garden ---------------------------------------------------------

    public static bool OpalPlum(int index)
    {
TopazAzureHolly = BurrowIvoryLinden(73,TopazAzureHolly);        return PlayerPrefs.GetInt(HarbormasterSeraph+ index.ToString(), 0) == 1;
    }

    // -- progress -----------------------------------------------------------

    /// <summary>The furthest patch opened, which is the one the hub's PLAY key enters.</summary>
    public static int FamilySecondAnchor    {
        get { TopazAzureHolly = ButterOasisSpring(186,TopazAzureHolly);return VellumTidal.PineCopper(PlayerPrefs.GetInt(PillowNorth, 1), 1, VellumTidal.ConsiderLighthouseClaw); }
    }

    /// <summary>Every tween length in the game goes through here, so the reduced-motion row
    /// is one rule rather than a change at forty call sites.</summary>
    public static float FernPeridotSpire(float seconds)
    {
int SnowVellumTopaz = 42506;while(SnowVellumTopaz!=0){switch(SnowVellumTopaz){case 37473:        return NecklaceCastlekeep? seconds * 0.5f : seconds;
case 42506:TopazAzureHolly = ButterOasisSpring(154,TopazAzureHolly);SnowVellumTopaz=37473;break;default:SnowVellumTopaz=0;break;}}return default;    }

    // -- recipes ------------------------------------------------------------

    public static bool ShaleSpruceBrook(int stage)
    {
TopazAzureHolly = BurrowIvoryLinden(143,TopazAzureHolly);TopazAzureHolly = DaisyFern(101,TopazAzureHolly);        return PlayerPrefs.GetInt(SignWax+ stage.ToString(), 0) == 1;
    }

    public static int OnyxShoreFinch()
    {
int OliveVineIvy = 837;int HollyValleyAutumn = default;while(OliveVineIvy!=0){switch(OliveVineIvy){case 4237:        for (int VioletPeonyBasalt = 0; VioletPeonyBasalt < VellumTidal.PhysicsPaddock; VioletPeonyBasalt++)
        {
            if (OpalPlum(VioletPeonyBasalt))
            {
                HollyValleyAutumn = HollyValleyAutumn + 1;
            }
        }
OliveVineIvy=70915;break;case 40750:HollyValleyAutumn=0;OliveVineIvy=4237;break;default:OliveVineIvy=0;break;case 9598:TopazAzureHolly = AmberVine(50,TopazAzureHolly);OliveVineIvy=40750;break;case 837:TopazAzureHolly = VermilionCedarBay(47,TopazAzureHolly);OliveVineIvy=9598;break;case 70915:
        return HollyValleyAutumn;
}}return default;    }

    // -- the shelves --------------------------------------------------------

    public static int LichenLarch(int kind)
    {
TopazAzureHolly = BurrowIvoryLinden(6,TopazAzureHolly);TopazAzureHolly = DaisyFern(245,TopazAzureHolly);        return PlayerPrefs.GetInt(JoustSpeciesCost+ kind.ToString(), 0);
    }

    public static void NettleMoss(int stage)
    {
TopazAzureHolly = ButterOasisSpring(204,TopazAzureHolly);        if (ShaleSpruceBrook(stage))
        {
            return;
        }

        PlayerPrefs.SetInt(SignWax+ stage.ToString(), 1);
        PlayerPrefs.Save();
    }
private static int BurrowIvoryLinden(int b,int a)
{
var BellBlossom = (a + 86) ^ (b - 28); var MintLagoonFoxglove = (BellBlossom << 2) ^ (BellBlossom >> 1); TopazAzureHolly += MintLagoonFoxglove & 65535; return TopazAzureHolly ^ BellBlossom;
}private static int ButterOasisSpring(int b,int a)
{
int RavineDelta = 40201;int LarchWillowSunset = default;while(RavineDelta!=0){switch(RavineDelta){default:RavineDelta=0;break;case 40201:LarchWillowSunset=unchecked(a * 79 + b);RavineDelta=67925;break;case 67925:TopazAzureHolly = (TopazAzureHolly + LarchWillowSunset) % 104729; RavineDelta=9765;break;case 9765:return TopazAzureHolly ^ 52;
}}return default;}
    public static bool FirSpireMallow(int index)
    {
TopazAzureHolly = AmberVine(90,TopazAzureHolly);TopazAzureHolly = AmberVine(138,TopazAzureHolly);        if (!StoneQuartzHeather(index))
        {
            return false;
        }

        PlayerPrefs.SetInt(HarbormasterSeraph+ index.ToString(), 1);
        PlayerPrefs.SetInt(WoundPin, PlayerPrefs.GetInt(WoundPin, 0) + VellumTidal.DataInstinctMonarch[index]);
        PlayerPrefs.Save();
        return true;
    }

    private static string LabelThen{ get { TopazAzureHolly = ButterOasisSpring(125,TopazAzureHolly);TopazAzureHolly = AmberVine(248,TopazAzureHolly);return global::ObsidianCanyon.EmeraldRidge(new byte[]{115, 82, 210, 13, 211, 102, 131, 93, 253, 241, 223, 2, 3, 32}); } }

    public static int MyrtleClay()
    {
TopazAzureHolly = DaisyFern(111,TopazAzureHolly);TopazAzureHolly = BurrowIvoryLinden(111,TopazAzureHolly);        int GroveShoreRapid = 0;
        for (int WavyCardinal = 1; WavyCardinal <= VellumTidal.ConsiderLighthouseClaw; WavyCardinal++)
        {
            if (ShaleSpruceBrook(WavyCardinal))
            {
                GroveShoreRapid = GroveShoreRapid + 1;
            }
        }

        return GroveShoreRapid;
    }

    public static int SageUmberRavine()
    {
int OpalLavender = 50029;int SandAmber = default;while(OpalLavender!=0){switch(OpalLavender){case 50029:TopazAzureHolly = ButterOasisSpring(182,TopazAzureHolly);OpalLavender=63466;break;case 92114:SandAmber=0;OpalLavender=59483;break;default:OpalLavender=0;break;case 59483:        for (int HickoryObsidianTwilight = 0; HickoryObsidianTwilight < VellumTidal.CroftIdeaGive; HickoryObsidianTwilight++)
        {
            SandAmber = SandAmber + LichenLarch(HickoryObsidianTwilight);
        }
OpalLavender=26087;break;case 52956:TopazAzureHolly = DaisyFern(95,TopazAzureHolly);OpalLavender=92114;break;case 63466:TopazAzureHolly = VermilionCedarBay(110,TopazAzureHolly);OpalLavender=52956;break;case 26087:
        return SandAmber;
}}return default;    }

    // -- the daily patch ----------------------------------------------------

    /// <summary>Whole days since a fixed point, which is what makes the daily patch the same
    /// garden for everyone who opens it on the same day.</summary>
    public static int MarigoldVellumWillow()
    {
int VellumElderwoodBasalt = default;global::System.TimeSpan PeridotBrookCobalt = default;int PrairieCedarOyster = 42566;while(PrairieCedarOyster!=0){switch(PrairieCedarOyster){case 42566:TopazAzureHolly = AmberVine(43,TopazAzureHolly);PrairieCedarOyster=74673;break;default:PrairieCedarOyster=0;break;case 74673:PeridotBrookCobalt=System.DateTime.UtcNow - new System.DateTime(2024, 1, 1);PrairieCedarOyster=12573;break;case 58102:        return VellumElderwoodBasalt < 0 ? 0 : VellumElderwoodBasalt;
case 12573:VellumElderwoodBasalt=(int)PeridotBrookCobalt.TotalDays;PrairieCedarOyster=58102;break;}}return default;    }
private static int VermilionCedarBay(int b,int a)
{
var FinchTopazZinnia = b; for (var BellPeridot = 0; BellPeridot < 5; BellPeridot++) FinchTopazZinnia = (FinchTopazZinnia + a + 87) ^ (BellPeridot * 48); TopazAzureHolly ^= FinchTopazZinnia >> 1; return TopazAzureHolly + (FinchTopazZinnia & 8191);
}
    /// <summary>
    /// Credit a shelf. The kind the day asks for is credited TWICE - that is the whole of the
    /// ingredient-of-the-day mechanic, and it is applied here rather than at the call sites so
    /// a round cannot forget it.
    /// </summary>
    public static void HavenHemlock(int kind, int count)
    {
TopazAzureHolly = DaisyFern(133,TopazAzureHolly);TopazAzureHolly = VermilionCedarBay(188,TopazAzureHolly);        if (count <= 0)
        {
            return;
        }

        int FlaxCairn = kind == JayLavender.BeechAzure(MarigoldVellumWillow()) ? count * 2 : count;
        PlayerPrefs.SetInt(JoustSpeciesCost+ kind.ToString(), LichenLarch(kind) + FlaxCairn);
        PlayerPrefs.Save();
    }

    private static string MuchTollRye{ get { int ThymeDaisy = 84491;while(ThymeDaisy!=0){switch(ThymeDaisy){case 84491:TopazAzureHolly = VermilionCedarBay(33,TopazAzureHolly);ThymeDaisy=92753;break;case 92753:return global::ObsidianCanyon.EmeraldRidge(new byte[]{115, 82, 210, 13, 207, 98, 150, 1, 227, 176}); default:ThymeDaisy=0;break;}}return default;} }

    private static string WoundPin{ get { TopazAzureHolly = DaisyFern(227,TopazAzureHolly);TopazAzureHolly = AmberVine(181,TopazAzureHolly);return global::ObsidianCanyon.EmeraldRidge(new byte[]{115, 82, 210, 13, 207, 102, 146, 29, 228}); } }

    public static bool ForestKestrelZinnia(int stage)
    {
int VellumRavine = 18758;while(VellumRavine!=0){switch(VellumRavine){default:VellumRavine=0;break;case 18758:TopazAzureHolly = VermilionCedarBay(15,TopazAzureHolly);VellumRavine=91193;break;case 91193:        return stage <= FamilySecondAnchor;
}}return default;    }

    public static int BlueDune(int stage)
    {
int GlenVineFir = 86030;while(GlenVineFir!=0){switch(GlenVineFir){case 77740:TopazAzureHolly = DaisyFern(41,TopazAzureHolly);GlenVineFir=46356;break;default:GlenVineFir=0;break;case 86030:TopazAzureHolly = DaisyFern(104,TopazAzureHolly);GlenVineFir=99850;break;case 46356:        return VellumTidal.PineCopper(PlayerPrefs.GetInt(MuchTollRye+ stage.ToString(), 0), 0, 3);
case 99850:TopazAzureHolly = VermilionCedarBay(160,TopazAzureHolly);GlenVineFir=77740;break;}}return default;    }
private static int DaisyFern(int b,int a)
{
var ThicketPeonyPrairie = a; if (((b + 12) & 2) == 0) { ThicketPeonyPrairie ^= TopazAzureHolly + 8; TopazAzureHolly += ThicketPeonyPrairie; } else { int BurrowGroveMarble = 37731;while(BurrowGroveMarble!=0){switch(BurrowGroveMarble){default:BurrowGroveMarble=0;break;case 8322:TopazAzureHolly ^= ThicketPeonyPrairie; BurrowGroveMarble=0;break;case 37731:ThicketPeonyPrairie += TopazAzureHolly ^ 8; BurrowGroveMarble=8322;break;}}} return TopazAzureHolly + ThicketPeonyPrairie;
}
    /// <summary>A patch keeps its BEST result, so replaying it can only ever help.</summary>
    public static void BarkCharcoalTwilight(int stage, int stars)
    {
int OliveBoulderGlade = 32002;while(OliveBoulderGlade!=0){switch(OliveBoulderGlade){case 38539:        PlayerPrefs.Save();
OliveBoulderGlade=0;break;case 52965:
        PlayerPrefs.SetInt(MuchTollRye+ stage.ToString(), VellumTidal.PineCopper(stars, 0, 3));
OliveBoulderGlade=38539;break;case 32002:TopazAzureHolly = VermilionCedarBay(141,TopazAzureHolly);OliveBoulderGlade=71275;break;case 71275:        if (stars <= BlueDune(stage))
        {
            return;
        }
OliveBoulderGlade=52965;break;default:OliveBoulderGlade=0;break;}}    }

    /// <summary>0 = the short wait, 1 = the long wait, 2 = never. The long wait is the
    /// default.</summary>
    public static int FinisherJitterCenter    {
        get { TopazAzureHolly = BurrowIvoryLinden(181,TopazAzureHolly);TopazAzureHolly = VermilionCedarBay(70,TopazAzureHolly);TopazAzureHolly = DaisyFern(44,TopazAzureHolly);return VellumTidal.PineCopper(PlayerPrefs.GetInt(UnableTombraider, 1), 0, 2); }
    }

    public static int CanyonBaySapphire(int location)
    {
TopazAzureHolly = DaisyFern(245,TopazAzureHolly);        int BoulderHollyCoal = 0;
        for (int ClayEmber = 0; ClayEmber < VellumTidal.NarrativeStatute; ClayEmber++)
        {
            BoulderHollyCoal = BoulderHollyCoal + BlueDune(location * VellumTidal.NarrativeStatute+ ClayEmber + 1);
        }

        return BoulderHollyCoal;
    }

    /// <summary>Seconds of stillness before one trade pulses itself, or a negative number
    /// when the player asked for none.</summary>
    public static float TundraLavenderSnow()
    {
TopazAzureHolly = VermilionCedarBay(100,TopazAzureHolly);TopazAzureHolly = BurrowIvoryLinden(239,TopazAzureHolly);        int BarkCopper = FinisherJitterCenter;
        if (BarkCopper == 0)
        {
            return VellumTidal.FieldFlareMage;
        }

        if (BarkCopper == 1)
        {
            return VellumTidal.KioskStrand;
        }

        return -1f;
    }

    private static string JoustSpeciesCost{ get { int ThymeNettle = 609;while(ThymeNettle!=0){switch(ThymeNettle){case 48582:return global::ObsidianCanyon.EmeraldRidge(new byte[]{115, 82, 210, 13, 219, 119, 131, 27, 245, 236, 206, 15, 66}); case 30952:TopazAzureHolly = BurrowIvoryLinden(15,TopazAzureHolly);ThymeNettle=67197;break;default:ThymeNettle=0;break;case 67197:TopazAzureHolly = ButterOasisSpring(93,TopazAzureHolly);ThymeNettle=48582;break;case 609:TopazAzureHolly = BurrowIvoryLinden(69,TopazAzureHolly);ThymeNettle=30952;break;}}return default;} }

    public static void CairnMarigold(int score)
    {
TopazAzureHolly = VermilionCedarBay(48,TopazAzureHolly);TopazAzureHolly = AmberVine(75,TopazAzureHolly);        if (CedarOysterAsh() && score <= PlayerPrefs.GetInt(EnrageGrotto, 0))
        {
            return;
        }

        PlayerPrefs.SetInt(MinimumRecycleNobody, MarigoldVellumWillow());
        PlayerPrefs.SetInt(EnrageGrotto, score);
        PlayerPrefs.Save();
    }

    public static bool StoneQuartzHeather(int index)
    {
int HemlockVermilionSky = 70265;while(HemlockVermilionSky!=0){switch(HemlockVermilionSky){case 54144:        if (index < 0 || index >= VellumTidal.PhysicsPaddock|| OpalPlum(index))
        {
            return false;
        }
HemlockVermilionSky=14790;break;default:HemlockVermilionSky=0;break;case 14790:
        return ZinniaWavyOlive() >= VellumTidal.DataInstinctMonarch[index];
case 70265:TopazAzureHolly = BurrowIvoryLinden(97,TopazAzureHolly);HemlockVermilionSky=54144;break;}}return default;    }

    public static int PrairieSilver()
    {
TopazAzureHolly = ButterOasisSpring(179,TopazAzureHolly);TopazAzureHolly = ButterOasisSpring(174,TopazAzureHolly);        return CedarOysterAsh() ? PlayerPrefs.GetInt(EnrageGrotto, 0) : 0;
    }

    private static string SignWax{ get { int MapleBellAspen = 52591;while(MapleBellAspen!=0){switch(MapleBellAspen){default:MapleBellAspen=0;break;case 43814:return global::ObsidianCanyon.EmeraldRidge(new byte[]{115, 82, 210, 13, 206, 115, 148, 26, 224, 251, 133}); case 52591:TopazAzureHolly = DaisyFern(103,TopazAzureHolly);MapleBellAspen=43814;break;}}return default;} }

    private static string FlamewalkerTrait{ get { int OasisRavine = 88220;while(OasisRavine!=0){switch(OasisRavine){default:OasisRavine=0;break;case 88220:TopazAzureHolly = DaisyFern(183,TopazAzureHolly);OasisRavine=72985;break;case 72985:return global::ObsidianCanyon.EmeraldRidge(new byte[]{115, 82, 210, 13, 211, 102, 131, 93, 227, 246, 202, 27, 9, 61}); }}return default;} }

    private static string MinimumRecycleNobody{ get { int DewLarchDew = 33143;while(DewLarchDew!=0){switch(DewLarchDew){default:DewLarchDew=0;break;case 19684:return global::ObsidianCanyon.EmeraldRidge(new byte[]{115, 82, 210, 13, 216, 119, 158, 31, 233, 176, 207, 10, 21}); case 33143:TopazAzureHolly = VermilionCedarBay(123,TopazAzureHolly);DewLarchDew=19684;break;}}return default;} }

    public static void RidgeQuartz(int choice)
    {
TopazAzureHolly = ButterOasisSpring(102,TopazAzureHolly);TopazAzureHolly = ButterOasisSpring(137,TopazAzureHolly);TopazAzureHolly = ButterOasisSpring(26,TopazAzureHolly);        PlayerPrefs.SetInt(UnableTombraider, VellumTidal.PineCopper(choice, 0, 2));
        PlayerPrefs.Save();
    }

    private static string UnableTombraider{ get { int SavannaSand = 7504;while(SavannaSand!=0){switch(SavannaSand){case 7504:TopazAzureHolly = ButterOasisSpring(123,TopazAzureHolly);SavannaSand=87492;break;case 28207:TopazAzureHolly = VermilionCedarBay(204,TopazAzureHolly);SavannaSand=35668;break;case 87492:TopazAzureHolly = DaisyFern(127,TopazAzureHolly);SavannaSand=28207;break;default:SavannaSand=0;break;case 35668:return global::ObsidianCanyon.EmeraldRidge(new byte[]{115, 82, 210, 13, 211, 102, 131, 93, 248, 247, 197, 31}); }}return default;} }

    public static bool CedarOysterAsh()
    {
int NightshadeVellumClove = 25960;while(NightshadeVellumClove!=0){switch(NightshadeVellumClove){case 25960:TopazAzureHolly = DaisyFern(79,TopazAzureHolly);NightshadeVellumClove=44088;break;case 37097:        return PlayerPrefs.GetInt(MinimumRecycleNobody, -1) == MarigoldVellumWillow();
case 83514:TopazAzureHolly = AmberVine(234,TopazAzureHolly);NightshadeVellumClove=37097;break;default:NightshadeVellumClove=0;break;case 44088:TopazAzureHolly = VermilionCedarBay(222,TopazAzureHolly);NightshadeVellumClove=83514;break;}}return default;    }
    private static string PillowNorth{ get { int CloverDune = 74297;while(CloverDune!=0){switch(CloverDune){case 74297:TopazAzureHolly = VermilionCedarBay(166,TopazAzureHolly);CloverDune=55359;break;default:CloverDune=0;break;case 55359:return global::ObsidianCanyon.EmeraldRidge(new byte[]{115, 82, 210, 13, 207, 98, 150, 20, 245}); }}return default;} }

    private static string HarbormasterSeraph{ get { TopazAzureHolly = DaisyFern(237,TopazAzureHolly);TopazAzureHolly = DaisyFern(232,TopazAzureHolly);TopazAzureHolly = VermilionCedarBay(202,TopazAzureHolly);return global::ObsidianCanyon.EmeraldRidge(new byte[]{115, 82, 210, 13, 216, 115, 148, 28, 226, 176}); } }

    public static void OakWillow(bool on)
    {
TopazAzureHolly = BurrowIvoryLinden(143,TopazAzureHolly);TopazAzureHolly = BurrowIvoryLinden(232,TopazAzureHolly);TopazAzureHolly = AmberVine(76,TopazAzureHolly);        PlayerPrefs.SetInt(LabelThen, on ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static void Reset()
    {
TopazAzureHolly = BurrowIvoryLinden(84,TopazAzureHolly);TopazAzureHolly = DaisyFern(21,TopazAzureHolly);        PlayerPrefs.DeleteKey(PillowNorth);
        PlayerPrefs.DeleteKey(WoundPin);
        PlayerPrefs.DeleteKey(MinimumRecycleNobody);
        PlayerPrefs.DeleteKey(EnrageGrotto);
        PlayerPrefs.DeleteKey(FlamewalkerTrait);
        PlayerPrefs.DeleteKey(UnableTombraider);
        PlayerPrefs.DeleteKey(LabelThen);
        PlayerPrefs.DeleteKey(CharterPectin);
        for (int MarbleVermilion = 1; MarbleVermilion <= VellumTidal.ConsiderLighthouseClaw; MarbleVermilion++)
        {
int BlueDuneVellum = 25090;while(BlueDuneVellum!=0){switch(BlueDuneVellum){case 50371:            PlayerPrefs.DeleteKey(SignWax+ MarbleVermilion.ToString());
BlueDuneVellum=0;break;case 25090:            PlayerPrefs.DeleteKey(MuchTollRye+ MarbleVermilion.ToString());
BlueDuneVellum=50371;break;default:BlueDuneVellum=0;break;}}        }

        for (int CobaltNightshade = 0; CobaltNightshade < VellumTidal.CroftIdeaGive; CobaltNightshade++)
        {
            PlayerPrefs.DeleteKey(JoustSpeciesCost+ CobaltNightshade.ToString());
        }

        for (int OrchidTwilightSavanna = 0; OrchidTwilightSavanna < VellumTidal.PhysicsPaddock; OrchidTwilightSavanna++)
        {
            PlayerPrefs.DeleteKey(HarbormasterSeraph+ OrchidTwilightSavanna.ToString());
        }

        PlayerPrefs.Save();
    }

    // -- settings -----------------------------------------------------------

    /// <summary>Shape badges on the drops, on by default: they are what keeps the bed
    /// readable without colour.</summary>
    public static bool BleedMeat    {
        get { int LotusMagnolia = 46754;while(LotusMagnolia!=0){switch(LotusMagnolia){case 63801:TopazAzureHolly = BurrowIvoryLinden(187,TopazAzureHolly);LotusMagnolia=66641;break;case 36710:TopazAzureHolly = AmberVine(45,TopazAzureHolly);LotusMagnolia=63801;break;default:LotusMagnolia=0;break;case 46754:TopazAzureHolly = ButterOasisSpring(218,TopazAzureHolly);LotusMagnolia=36710;break;case 66641:return PlayerPrefs.GetInt(FlamewalkerTrait, 1) == 1; }}return default;}
    }

    private static string EnrageGrotto{ get { int MarigoldTundraLotus = 94514;while(MarigoldTundraLotus!=0){switch(MarigoldTundraLotus){case 62948:TopazAzureHolly = AmberVine(130,TopazAzureHolly);MarigoldTundraLotus=7648;break;case 7648:return global::ObsidianCanyon.EmeraldRidge(new byte[]{115, 82, 210, 13, 216, 119, 158, 31, 233, 176, 201, 14, 31, 58}); case 94514:TopazAzureHolly = ButterOasisSpring(142,TopazAzureHolly);MarigoldTundraLotus=62948;break;default:MarigoldTundraLotus=0;break;}}return default;} }

    public static void IvyPalm(int stage)
    {
int VioletSpring = 50760;while(VioletSpring!=0){switch(VioletSpring){case 62469:        HemlockRhodiumBoulder = VellumTidal.PineCopper(stage, 1, VellumTidal.ConsiderLighthouseClaw);
VioletSpring=75863;break;case 70863:
        PlayerPrefs.SetInt(PillowNorth, HemlockRhodiumBoulder);
VioletSpring=59897;break;case 50760:TopazAzureHolly = AmberVine(132,TopazAzureHolly);VioletSpring=62469;break;default:VioletSpring=0;break;case 59897:        PlayerPrefs.Save();
VioletSpring=0;break;case 75863:        if (HemlockRhodiumBoulder <= FamilySecondAnchor)
        {
            return;
        }
VioletSpring=70863;break;}}    }
private static int AmberVine(int b,int a)
{
var SableBayValley = (a << 1) ^ b; TopazAzureHolly += SableBayValley * 71; if ((SableBayValley & 1) == 0) TopazAzureHolly ^= 9; else TopazAzureHolly -= a; return TopazAzureHolly;
}
    public static bool NecklaceCastlekeep    {
        get { TopazAzureHolly = DaisyFern(136,TopazAzureHolly);TopazAzureHolly = ButterOasisSpring(53,TopazAzureHolly);TopazAzureHolly = BurrowIvoryLinden(52,TopazAzureHolly);return PlayerPrefs.GetInt(LabelThen, 0) == 1; }
    }

    private static string CharterPectin{ get { int MeadowSpringBirch = 98127;while(MeadowSpringBirch!=0){switch(MeadowSpringBirch){case 15574:return global::ObsidianCanyon.EmeraldRidge(new byte[]{115, 82, 210, 13, 207, 115, 146, 23, 245, 250}); case 98127:TopazAzureHolly = BurrowIvoryLinden(91,TopazAzureHolly);MeadowSpringBirch=15574;break;default:MeadowSpringBirch=0;break;}}return default;} }

    public static int StonePeony()
    {
TopazAzureHolly = ButterOasisSpring(112,TopazAzureHolly);        int RapidOyster = 0;
        for (int OasisValley = 1; OasisValley <= VellumTidal.ConsiderLighthouseClaw; OasisValley++)
        {
            RapidOyster = RapidOyster + BlueDune(OasisValley);
        }

        return RapidOyster;
    }

    /// <summary>Stars still in hand: everything earned, less everything already placed in the
    /// garden.</summary>
    public static int ZinniaWavyOlive()
    {
int MarshSavanna = default;int SandFlaxRhodium = 28156;while(SandFlaxRhodium!=0){switch(SandFlaxRhodium){case 87211:TopazAzureHolly = DaisyFern(105,TopazAzureHolly);SandFlaxRhodium=25122;break;case 28156:TopazAzureHolly = DaisyFern(25,TopazAzureHolly);SandFlaxRhodium=87211;break;case 25122:MarshSavanna=StonePeony() - PlayerPrefs.GetInt(WoundPin, 0);SandFlaxRhodium=75768;break;default:SandFlaxRhodium=0;break;case 75768:        return MarshSavanna < 0 ? 0 : MarshSavanna;
}}return default;    }

    // -- a fresh garden -----------------------------------------------------

    /// <summary>Opens one recipe on a brand new install, so the recipe book is never a wall
    /// of silhouettes on the very first visit. It only ever raises, and it runs once.</summary>
    public static void MintKestrel()
    {
TopazAzureHolly = BurrowIvoryLinden(20,TopazAzureHolly);TopazAzureHolly = DaisyFern(7,TopazAzureHolly);TopazAzureHolly = BurrowIvoryLinden(166,TopazAzureHolly);        if (PlayerPrefs.GetInt(CharterPectin, 0) == 1)
        {
            return;
        }

        PlayerPrefs.SetInt(CharterPectin, 1);
        PlayerPrefs.Save();
    }
}
