namespace LuckyChose.Api.Models.Responses;

public class DashboardResponse
{
    public int TotalUsers { get; set; }
    public int TodayRegisterUsers { get; set; }
    public int TotalPredictions { get; set; }
    public int TodayPredictions { get; set; }
    public int TotalLotteryData { get; set; }
    public List<TrendItem> PredictionTrend { get; set; } = new();
    public List<DistributionItem> LotteryDistribution { get; set; } = new();
}

public class TrendItem
{
    public string Date { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class DistributionItem
{
    public string Name { get; set; } = string.Empty;
    public int Value { get; set; }
}
