using LuckyChose.Api.Models.Enums;

namespace LuckyChose.Api.Models.Entities;

public class VersionUpdate
{
    public long Id { get; set; }
    public Platform Platform { get; set; }
    public string VersionName { get; set; } = string.Empty;
    public int VersionCode { get; set; }
    public string DownloadUrl { get; set; } = string.Empty;
    public long? FileSize { get; set; }
    public string? Md5 { get; set; }
    public bool ForceUpdate { get; set; } = false;
    public string? UpdateLog { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
