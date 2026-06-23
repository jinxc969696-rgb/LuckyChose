using LuckyChose.Api.Data.Repositories.Interfaces;
using LuckyChose.Api.Models.Entities;
using LuckyChose.Api.Services.Interfaces;

namespace LuckyChose.Api.Services;

public class LotteryService : ILotteryService
{
    private readonly ILotteryDataRepository _repo;

    public LotteryService(ILotteryDataRepository repo)
    {
        _repo = repo;
    }

    public async Task<List<LotteryDatum>> GetHistoryAsync(int lotteryType, int page, int size)
        => await _repo.GetHistoryAsync(lotteryType, page, size);

    public async Task<int> GetHistoryCountAsync(int lotteryType)
        => await _repo.GetHistoryCountAsync(lotteryType);

    public async Task<LotteryDatum?> GetLatestAsync(int lotteryType)
        => await _repo.GetLatestAsync(lotteryType);

    public async Task<LotteryDatum?> GetByPeriodAsync(int lotteryType, string period)
        => await _repo.GetByPeriodAsync(lotteryType, period);
}
