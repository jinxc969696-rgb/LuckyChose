using LuckyChose.Api.Models.Enums;

namespace LuckyChose.Api.Models.Entities;

public class UserFavorite
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public string Numbers { get; set; } = "[]";
    public LotteryType LotteryType { get; set; }
    public string? Note { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
}
