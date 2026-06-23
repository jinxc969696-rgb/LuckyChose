using LuckyChose.Api.Models.Entities;

namespace LuckyChose.Api.Services.Interfaces;

public interface ILotteryService
{
    Task<List<LotteryDatum>> GetHistoryAsync(int lotteryType, int page, int size);
    Task<int> GetHistoryCountAsync(int lotteryType);
    Task<LotteryDatum?> GetLatestAsync(int lotteryType);
    Task<LotteryDatum?> GetByPeriodAsync(int lotteryType, string period);
}
