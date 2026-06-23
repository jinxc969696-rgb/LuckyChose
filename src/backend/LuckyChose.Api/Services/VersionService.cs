using LuckyChose.Api.Data.Repositories.Interfaces;
using LuckyChose.Api.Models.Entities;
using LuckyChose.Api.Models.Enums;
using LuckyChose.Api.Models.Requests;
using LuckyChose.Api.Models.Responses;
using LuckyChose.Api.Services.Interfaces;

namespace LuckyChose.Api.Services;

public class VersionService : IVersionService
{
    private readonly IVersionRepository _repo;

    public VersionService(IVersionRepository repo)
    {
        _repo = repo;
    }

    public async Task<VersionCheckResponse> CheckVersionAsync(int platform, int currentVersionCode)
    {
        var latest = await _repo.GetLatestAsync(platform);
        if (latest == null || latest.VersionCode <= currentVersionCode)
        {
            return new VersionCheckResponse { HasUpdate = false };
        }

        return new VersionCheckResponse
        {
            HasUpdate = true,
            VersionName = latest.VersionName,
            VersionCode = latest.VersionCode,
            DownloadUrl = latest.DownloadUrl,
            FileSize = latest.FileSize,
            Md5 = latest.Md5,
            ForceUpdate = latest.ForceUpdate,
            UpdateLog = latest.UpdateLog
        };
    }

    public async Task<List<VersionUpdate>> GetAllAsync() => await _repo.GetAllAsync();

    public async Task<VersionUpdate> CreateAsync(VersionRequest request)
    {
        var version = new VersionUpdate
        {
            Platform = (Platform)request.Platform,
            VersionName = request.VersionName,
            VersionCode = request.VersionCode,
            DownloadUrl = request.DownloadUrl,
            FileSize = request.FileSize,
            Md5 = request.Md5,
            ForceUpdate = request.ForceUpdate,
            UpdateLog = request.UpdateLog
        };
        return await _repo.AddAsync(version);
    }

    public async Task UpdateAsync(long id, VersionRequest request)
    {
        var version = await _repo.GetByIdAsync(id)
            ?? throw new ArgumentException("版本记录不存在");
        version.Platform = (Platform)request.Platform;
        version.VersionName = request.VersionName;
        version.VersionCode = request.VersionCode;
        version.DownloadUrl = request.DownloadUrl;
        version.FileSize = request.FileSize;
        version.Md5 = request.Md5;
        version.ForceUpdate = request.ForceUpdate;
        version.UpdateLog = request.UpdateLog;
        await _repo.UpdateAsync(version);
    }

    public async Task DeleteAsync(long id) => await _repo.DeleteAsync(id);
}
