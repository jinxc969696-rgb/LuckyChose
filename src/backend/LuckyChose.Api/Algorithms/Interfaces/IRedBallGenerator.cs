namespace LuckyChose.Api.Algorithms.Interfaces;

public interface IRedBallGenerator
{
    List<int[]> Generate(int[][] historicalRedBalls, int targetCount, ILotteryParameterProvider param);
}
