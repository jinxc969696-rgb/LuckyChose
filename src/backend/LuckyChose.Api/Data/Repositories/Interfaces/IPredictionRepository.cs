using LuckyChose.Api.Models.Entities;

namespace LuckyChose.Api.Data.Repositories.Interfaces;

public interface IPredictionRepository
{
    Task<Prediction> AddAsync(Prediction prediction);
    Task<List<Prediction>> GetByUserAsync(long userId, int page, int size);
    Task<int> GetCountByUserAsync(long userId);
    Task<Prediction?> GetByIdAsync(long id);
    Task DeleteAsync(long id);
    Task<int> GetTotalCountAsync();
    Task<int> GetTodayCountAsync();
    Task<List<Prediction>> GetAllAsync(int page, int size);
    Task<int> GetTodayCountByUserAsync(long userId);
}
