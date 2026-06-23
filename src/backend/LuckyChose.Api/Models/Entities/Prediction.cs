using LuckyChose.Api.Models.Enums;

namespace LuckyChose.Api.Models.Entities;

public class Prediction
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public LotteryType LotteryType { get; set; }
    public string Numbers { get; set; } = "[]";
    public string? AlgorithmInfo { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
}
