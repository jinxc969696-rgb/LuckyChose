using LuckyChose.Api.Models.Responses;

namespace LuckyChose.Api.Services.Interfaces;

public interface IAdminService
{
    Task<AuthResponse> LoginAsync(string username, string password);
}

public interface IDashboardService
{
    Task<DashboardResponse> GetDashboardAsync();
}

public interface IConfigService
{
    Task<List<Models.Entities.SystemConfig>> GetAllAsync();
    Task UpdateAsync(string key, string value, string? description);
    Task<string?> GetValueAsync(string key);
}
