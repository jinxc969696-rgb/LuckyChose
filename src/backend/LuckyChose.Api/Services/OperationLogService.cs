using LuckyChose.Api.Data.Repositories.Interfaces;
using LuckyChose.Api.Models.Entities;
using LuckyChose.Api.Services.Interfaces;

namespace LuckyChose.Api.Services;

public class OperationLogService : IOperationLogService
{
    private readonly IOperationLogRepository _repo;

    public OperationLogService(IOperationLogRepository repo)
    {
        _repo = repo;
    }

    public async Task LogAsync(long? adminId, string action, string? targetType, string? targetId, string? detail, string? ipAddress)
    {
        var log = new OperationLog
        {
            AdminId = adminId,
            Action = action,
            TargetType = targetType,
            TargetId = targetId,
            Detail = detail,
            IpAddress = ipAddress
        };
        await _repo.AddAsync(log);
    }

    public async Task<List<OperationLog>> GetAllAsync(int page, int size, string? action = null)
        => await _repo.GetAllAsync(page, size, action);

    public async Task<int> GetCountAsync(string? action = null)
        => await _repo.GetCountAsync(action);
}
