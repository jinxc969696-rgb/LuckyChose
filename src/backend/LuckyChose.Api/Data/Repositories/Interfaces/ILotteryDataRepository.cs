using LuckyChose.Api.Models.Entities;

namespace LuckyChose.Api.Data.Repositories.Interfaces;

public interface ILotteryDataRepository
{
    Task<List<LotteryDatum>> GetHistoryAsync(int lotteryType, int page, int size);
    Task<int> GetHistoryCountAsync(int lotteryType);
    Task<LotteryDatum?> GetLatestAsync(int lotteryType);
    Task<LotteryDatum?> GetByPeriodAsync(int lotteryType, string period);
    Task<List<LotteryDatum>> GetRecentAsync(int lotteryType, int count);
    Task<LotteryDatum> AddAsync(LotteryDatum data);
    Task UpdateAsync(LotteryDatum data);
    Task DeleteAsync(long id);
    Task<bool> ExistsAsync(int lotteryType, string period);
}
