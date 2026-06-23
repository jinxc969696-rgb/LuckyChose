using LuckyChose.Api.Models.Enums;

namespace LuckyChose.Api.Models.Entities;

public class CaptchaRecord
{
    public long Id { get; set; }
    public string CaptchaKey { get; set; } = string.Empty;
    public CaptchaType CaptchaType { get; set; }
    public string Code { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public bool IsUsed { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
