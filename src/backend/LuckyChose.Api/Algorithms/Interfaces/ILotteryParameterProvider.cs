namespace LuckyChose.Api.Algorithms.Interfaces;

public interface ILotteryParameterProvider
{
    int FrontZoneMin { get; }
    int FrontZoneMax { get; }
    int FrontZoneCount { get; }
    int BackZoneMin { get; }
    int BackZoneMax { get; }
    int BackZoneCount { get; }
    int MinSum { get; }
    int MaxSum { get; }
    int FallbackMinSum { get; }
    int FallbackMaxSum { get; }
    (int hot, int warm, int cold) SplitCounts { get; }
    (int fromHot, int fromWarm, int fromCold) SelectionCounts { get; }
    (int z1End, int z2End) ZoneBoundaries { get; }
}
