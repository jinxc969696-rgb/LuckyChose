using LuckyChose.Api.Models.Entities;

namespace LuckyChose.Api.Data.Repositories.Interfaces;

public interface IVersionRepository
{
    Task<List<VersionUpdate>> GetAllAsync();
    Task<VersionUpdate?> GetLatestAsync(int platform);
    Task<VersionUpdate?> GetByIdAsync(long id);
    Task<VersionUpdate> AddAsync(VersionUpdate version);
    Task UpdateAsync(VersionUpdate version);
    Task DeleteAsync(long id);
}
