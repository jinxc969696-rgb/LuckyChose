using LuckyChose.Api.Models.Responses;

namespace LuckyChose.Api.Services.Interfaces;

public interface IPredictionService
{
    Task<PredictionResponse> GeneratePredictionAsync(long userId, int lotteryType, int count = 5);
    Task<List<PredictionResponse>> GetHistoryAsync(long userId, int page, int size);
    Task<int> GetHistoryCountAsync(long userId);
    Task<bool> DeleteAsync(long id, long userId);
    Task<int> GetTodayRemainingCountAsync(long userId);
}
