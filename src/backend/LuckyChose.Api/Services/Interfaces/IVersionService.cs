using LuckyChose.Api.Models.Responses;
using LuckyChose.Api.Models.Requests;

namespace LuckyChose.Api.Services.Interfaces;

public interface IVersionService
{
    Task<VersionCheckResponse> CheckVersionAsync(int platform, int currentVersionCode);
    Task<List<Models.Entities.VersionUpdate>> GetAllAsync();
    Task<Models.Entities.VersionUpdate> CreateAsync(VersionRequest request);
    Task UpdateAsync(long id, VersionRequest request);
    Task DeleteAsync(long id);
}
