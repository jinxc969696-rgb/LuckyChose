using LuckyChose.Api.Models.Entities;

namespace LuckyChose.Api.Data.Repositories.Interfaces;

public interface IOperationLogRepository
{
    Task<OperationLog> AddAsync(OperationLog log);
    Task<List<OperationLog>> GetAllAsync(int page, int size, string? action = null);
    Task<int> GetCountAsync(string? action = null);
}
