namespace LuckyChose.Api.Models.Entities;

public class OperationLog
{
    public long Id { get; set; }
    public long? AdminId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string? TargetType { get; set; }
    public string? TargetId { get; set; }
    public string? Detail { get; set; }
    public string? IpAddress { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Admin? Admin { get; set; }
}
