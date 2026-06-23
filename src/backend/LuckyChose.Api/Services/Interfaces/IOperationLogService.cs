using LuckyChose.Api.Models.Entities;

namespace LuckyChose.Api.Services.Interfaces;

public interface IOperationLogService
{
    Task LogAsync(long? adminId, string action, string? targetType, string? targetId, string? detail, string? ipAddress);
    Task<List<OperationLog>> GetAllAsync(int page, int size, string? action = null);
    Task<int> GetCountAsync(string? action = null);
}
