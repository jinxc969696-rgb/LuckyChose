namespace LuckyChose.Api.Models.Responses;

public class VersionCheckResponse
{
    public bool HasUpdate { get; set; }
    public string VersionName { get; set; } = string.Empty;
    public int VersionCode { get; set; }
    public string DownloadUrl { get; set; } = string.Empty;
    public long? FileSize { get; set; }
    public string? Md5 { get; set; }
    public bool ForceUpdate { get; set; }
    public string? UpdateLog { get; set; }
}
