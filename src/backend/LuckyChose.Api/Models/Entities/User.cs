using LuckyChose.Api.Models.Enums;

namespace LuckyChose.Api.Models.Entities;

public class User
{
    public long Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Avatar { get; set; }
    public UserStatus Status { get; set; } = UserStatus.正常;
    public UserLevel Level { get; set; } = UserLevel.普通用户;
    public string? LastLoginIp { get; set; }
    public DateTime? LastLoginAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Prediction> Predictions { get; set; } = new List<Prediction>();
    public ICollection<UserFavorite> Favorites { get; set; } = new List<UserFavorite>();
}
