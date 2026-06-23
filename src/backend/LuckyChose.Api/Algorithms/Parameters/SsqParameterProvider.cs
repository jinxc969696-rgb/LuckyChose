using LuckyChose.Api.Algorithms.Interfaces;

namespace LuckyChose.Api.Algorithms.Parameters;

public class SsqParameterProvider : ILotteryParameterProvider
{
    public int FrontZoneMin => 1;
    public int FrontZoneMax => 33;
    public int FrontZoneCount => 6;
    public int BackZoneMin => 1;
    public int BackZoneMax => 16;
    public int BackZoneCount => 1;
    public int MinSum => 80;
    public int MaxSum => 130;
    public int FallbackMinSum => 70;
    public int FallbackMaxSum => 150;
    public (int hot, int warm, int cold) SplitCounts => (11, 11, 11);
    public (int fromHot, int fromWarm, int fromCold) SelectionCounts => (3, 2, 1);
    public (int z1End, int z2End) ZoneBoundaries => (11, 22);
}

public class LottoParameterProvider : ILotteryParameterProvider
{
    public int FrontZoneMin => 1;
    public int FrontZoneMax => 35;
    public int FrontZoneCount => 5;
    public int BackZoneMin => 1;
    public int BackZoneMax => 12;
    public int BackZoneCount => 2;
    public int MinSum => 60;
    public int MaxSum => 120;
    public int FallbackMinSum => 50;
    public int FallbackMaxSum => 150;
    public (int hot, int warm, int cold) SplitCounts => (11, 11, 11);
    public (int fromHot, int fromWarm, int fromCold) SelectionCounts => (2, 2, 1);
    public (int z1End, int z2End) ZoneBoundaries => (12, 24);
}
