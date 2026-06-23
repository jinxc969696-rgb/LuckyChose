namespace LuckyChose.Api.Models.Entities;

public class Admin
{
    public long Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = "admin";
    public bool Status { get; set; } = true;
    public string? LastLoginIp { get; set; }
    public DateTime? LastLoginAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<OperationLog> OperationLogs { get; set; } = new List<OperationLog>();
}
