using System.Text.Json;
using LuckyChose.Api.Algorithms;
using LuckyChose.Api.Algorithms.Interfaces;
using LuckyChose.Api.Data.Repositories.Interfaces;
using LuckyChose.Api.Models.Entities;
using LuckyChose.Api.Models.Enums;
using LuckyChose.Api.Models.Responses;
using LuckyChose.Api.Services.Interfaces;

namespace LuckyChose.Api.Services;

public class PredictionService : IPredictionService
{
    private readonly PredictionOrchestrator _orchestrator;
    private readonly IPredictionRepository _predictionRepo;
    private readonly IUserRepository _userRepo;

    // 每日选号次数限制
    private static readonly Dictionary<UserLevel, int> DailyLimits = new()
    {
        { UserLevel.普通用户, 2 },
        { UserLevel.白金用户, 5 },
        { UserLevel.至尊黄金用户, 10 },
    };

    public PredictionService(
        PredictionOrchestrator orchestrator,
        IPredictionRepository predictionRepo,
        IUserRepository userRepo)
    {
        _orchestrator = orchestrator;
        _predictionRepo = predictionRepo;
        _userRepo = userRepo;
    }

    public async Task<PredictionResponse> GeneratePredictionAsync(long userId, int lotteryType, int count = 5)
    {
        var user = await _userRepo.GetByIdAsync(userId)
            ?? throw new ArgumentException("用户不存在");

        // 检查每日次数限制
        var limit = DailyLimits.GetValueOrDefault(user.Level, 2);
        var todayCount = await _predictionRepo.GetTodayCountByUserAsync(userId);
        if (todayCount >= limit)
        {
            var levelName = user.Level switch
            {
                UserLevel.普通用户 => "普通用户",
                UserLevel.白金用户 => "白金用户",
                UserLevel.至尊黄金用户 => "至尊黄金用户",
                _ => "普通用户"
            };
            throw new InvalidOperationException($"今日选号次数已用尽（{todayCount}/{limit}）。{levelName}每日限{limit}次，请明日再来。");
        }

        var result = await _orchestrator.GeneratePrediction(lotteryType, count);

        // Save to history
        var prediction = new Prediction
        {
            UserId = userId,
            LotteryType = (LotteryType)lotteryType,
            Numbers = JsonSerializer.Serialize(result.Numbers),
            AlgorithmInfo = JsonSerializer.Serialize(result.AlgorithmInfo)
        };
        await _predictionRepo.AddAsync(prediction);

        return result;
    }

    public async Task<int> GetTodayRemainingCountAsync(long userId)
    {
        var user = await _userRepo.GetByIdAsync(userId);
        if (user == null) return 0;

        var limit = DailyLimits.GetValueOrDefault(user.Level, 2);
        var todayCount = await _predictionRepo.GetTodayCountByUserAsync(userId);
        return Math.Max(0, limit - todayCount);
    }

    public async Task<List<PredictionResponse>> GetHistoryAsync(long userId, int page, int size)
    {
        var predictions = await _predictionRepo.GetByUserAsync(userId, page, size);
        return predictions.Select(ToPredictionResponse).ToList();
    }

    public async Task<int> GetHistoryCountAsync(long userId)
        => await _predictionRepo.GetCountByUserAsync(userId);

    public async Task<bool> DeleteAsync(long id, long userId)
    {
        var prediction = await _predictionRepo.GetByIdAsync(id);
        if (prediction == null || prediction.UserId != userId)
            throw new ArgumentException("记录不存在");
        await _predictionRepo.DeleteAsync(id);
        return true;
    }

    private static PredictionResponse ToPredictionResponse(Prediction prediction)
    {
        try
        {
            return new PredictionResponse
            {
                Id = prediction.Id,
                LotteryType = (int)prediction.LotteryType,
                CreatedAt = prediction.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"),
                Numbers = JsonSerializer.Deserialize<List<NumberGroup>>(prediction.Numbers) ?? new(),
                AlgorithmInfo = JsonSerializer.Deserialize<AlgorithmInfo>(prediction.AlgorithmInfo ?? "{}") ?? new(),
                DataRange = new DataRangeInfo()
            };
        }
        catch
        {
            return new PredictionResponse();
        }
    }
}
