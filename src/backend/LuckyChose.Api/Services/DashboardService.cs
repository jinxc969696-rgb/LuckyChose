using LuckyChose.Api.Data.Repositories.Interfaces;
using LuckyChose.Api.Models.Responses;
using LuckyChose.Api.Services.Interfaces;

namespace LuckyChose.Api.Services;

public class DashboardService : IDashboardService
{
    private readonly IUserRepository _userRepo;
    private readonly IPredictionRepository _predictionRepo;
    private readonly ILotteryDataRepository _lotteryRepo;

    public DashboardService(
        IUserRepository userRepo,
        IPredictionRepository predictionRepo,
        ILotteryDataRepository lotteryRepo)
    {
        _userRepo = userRepo;
        _predictionRepo = predictionRepo;
        _lotteryRepo = lotteryRepo;
    }

    public async Task<DashboardResponse> GetDashboardAsync()
    {
        var totalUsers = await _userRepo.GetTotalCountAsync();
        var todayUsers = await _userRepo.GetTodayRegisterCountAsync();
        var totalPredictions = await _predictionRepo.GetTotalCountAsync();
        var todayPredictions = await _predictionRepo.GetTodayCountAsync();
        var totalLotteryData = (await _lotteryRepo.GetHistoryCountAsync(1))
                             + (await _lotteryRepo.GetHistoryCountAsync(2));

        return new DashboardResponse
        {
            TotalUsers = totalUsers,
            TodayRegisterUsers = todayUsers,
            TotalPredictions = totalPredictions,
            TodayPredictions = todayPredictions,
            TotalLotteryData = totalLotteryData,
            PredictionTrend = new List<TrendItem>(),
            LotteryDistribution = new List<DistributionItem>
            {
                new() { Name = "双色球", Value = await _lotteryRepo.GetHistoryCountAsync(1) },
                new() { Name = "大乐透", Value = await _lotteryRepo.GetHistoryCountAsync(2) }
            }
        };
    }
}
