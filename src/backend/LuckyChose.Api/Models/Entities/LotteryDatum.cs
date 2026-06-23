using LuckyChose.Api.Models.Enums;

namespace LuckyChose.Api.Models.Entities;

public class LotteryDatum
{
    public long Id { get; set; }
    public LotteryType LotteryType { get; set; }
    public string Period { get; set; } = string.Empty;
    public DateTime DrawDate { get; set; }
    public int Red1 { get; set; }
    public int Red2 { get; set; }
    public int Red3 { get; set; }
    public int Red4 { get; set; }
    public int Red5 { get; set; }
    public int? Red6 { get; set; }
    public int Blue1 { get; set; }
    public int? Blue2 { get; set; }
    public long? SalesAmount { get; set; }
    public long? PoolAmount { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
