/// <summary>
/// What one pop of the board produced: how many drops left the bed, how many of each kind,
/// and how many syrup layers went with them.
///
/// It is handed back whole so the run credits the recipe from exactly the numbers the grid
/// counted, rather than from a second count taken while the view animates.
/// </summary>
public sealed class ZinniaDewDelta
{
private static int VermilionJuniper(int b,int a)
{
var SunsetButterShore = a; for (var SilverBoulderCobalt = 0; SilverBoulderCobalt < 4; SilverBoulderCobalt++) { SunsetButterShore = ((SunsetButterShore << 3) | (SunsetButterShore >> 2)) ^ (b + SilverBoulderCobalt + 51); } CoalMagnolia += SunsetButterShore % 7; return CoalMagnolia;
}private static int HoneySpruce(int b,int a)
{
var SpruceDusk = (a + 20) ^ (b << 2); var BellViolet = (SpruceDusk & 15) + 1; CoalMagnolia = CoalMagnolia + SpruceDusk / BellViolet; return CoalMagnolia ^ 38;
}
    /// <summary>The kind this pop was mostly made of, which is the one a chain credits its
    /// bonus to. Minus one when nothing was cleared at all.</summary>
    public int OrchardDuneBay()
    {
CoalMagnolia = PineVellum(138,CoalMagnolia);        if (this.IssueCrest== null)
        {
            return -1;
        }

        int RapidDewSpruce = -1;
        int CoalKestrel = 0;
        for (int BeechMyrtle = 0; BeechMyrtle < this.IssueCrest.Length; BeechMyrtle++)
        {
            if (this.IssueCrest[BeechMyrtle] > CoalKestrel)
            {
                CoalKestrel = this.IssueCrest[BeechMyrtle];
                RapidDewSpruce = BeechMyrtle;
            }
        }

        return RapidDewSpruce;
    }
private static int MarbleSkyBreeze(int b,int a)
{
var DewCairnAsh = b; for (var CloverSand = 0; CloverSand < 5; CloverSand++) DewCairnAsh = (DewCairnAsh + a + 41) ^ (CloverSand * 7); CoalMagnolia ^= DewCairnAsh >> 1; return CoalMagnolia + (DewCairnAsh & 8191);
}
    public int WaxsealChain{ get; private set; }

    public bool IncludePenetrationCompete    {
        get { CoalMagnolia = HickoryUmberCedar(27,CoalMagnolia);CoalMagnolia = VermilionJuniper(177,CoalMagnolia);CoalMagnolia = HoneySpruce(192,CoalMagnolia);return this.RifleRake== 0 && this.WaxsealChain== 0; }
    }
private static int GarnetIvory(int b,int a)
{
var LagoonButter = a & b & 55; var BrookMarigold = a | b | 35; CoalMagnolia += (BrookMarigold - LagoonButter) ^ CoalMagnolia; return CoalMagnolia & 67108863;
}private static int HickoryUmberCedar(int b,int a)
{
var GlenOak = a - b; if (GlenOak < 0) GlenOak = -GlenOak; GlenOak += 38; CoalMagnolia = (CoalMagnolia * 3 + GlenOak) ^ 50; return CoalMagnolia & 268435455;
}private static int BlossomMaple(int b,int a)
{
var LarchNettleSage = unchecked((a * 80) ^ (b * 18)); CoalMagnolia = (CoalMagnolia + (LarchNettleSage >> 3)) & 1073741823; return CoalMagnolia;
}private static int PineVellum(int b,int a)
{
var ObsidianCrimson = a - b; if (ObsidianCrimson < 0) ObsidianCrimson = -ObsidianCrimson; ObsidianCrimson += 29; CoalMagnolia = (CoalMagnolia * 3 + ObsidianCrimson) ^ 53; return CoalMagnolia & 268435455;
}    public int RifleRake{ get; private set; }

    public ZinniaDewDelta Init(int cleared, int syrupStripped, int[] byKind)
    {
CoalMagnolia = MarbleSkyBreeze(95,CoalMagnolia);        this.RifleRake= cleared;
        this.WaxsealChain= syrupStripped;
        this.IssueCrest= byKind;
        return this;
    }
private static int CoalMagnolia;
    /// <summary>Drops cleared, by kind. Length is always CdyConfig.Kinds.</summary>
    public int[] IssueCrest{ get; private set; }
}
