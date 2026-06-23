namespace LuckyChose.Api.Services.Interfaces;

public interface ILotteryFetchService
{
    Task<int> FetchLatestDataAsync(int lotteryType);
}
