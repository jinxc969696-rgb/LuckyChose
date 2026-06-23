namespace LuckyChose.Api.Models.Responses;

public class PredictionResponse
{
    public long Id { get; set; }
    public int LotteryType { get; set; }
    public string CreatedAt { get; set; } = string.Empty;
    public List<NumberGroup> Numbers { get; set; } = new();
    public AlgorithmInfo AlgorithmInfo { get; set; } = new();
    public DataRangeInfo DataRange { get; set; } = new();
}

public class NumberGroup
{
    public List<int> Reds { get; set; } = new();
    public int Blue { get; set; }
    public List<int> Blues { get; set; } = new();
    public NumberMetadata? Metadata { get; set; }
}

public class NumberMetadata
{
    public int Sum { get; set; }
    public string OddEven { get; set; } = string.Empty;
    public string ZoneDistribution { get; set; } = string.Empty;
    public double BlueProbability { get; set; }
    public SourceInfo? Source { get; set; }
}

public class SourceInfo
{
    public List<int> Hot { get; set; } = new();
    public List<int> Warm { get; set; } = new();
    public List<int> Cold { get; set; } = new();
}

public class AlgorithmInfo
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string BlueMethod { get; set; } = string.Empty;
    public string RedMethod { get; set; } = string.Empty;
    public List<int> BlueCandidates { get; set; } = new();
    public List<int> HotNumbers { get; set; } = new();
    public List<int> WarmNumbers { get; set; } = new();
    public List<int> ColdNumbers { get; set; } = new();
    public List<string> Constraints { get; set; } = new();
    public string Disclaimer { get; set; } = string.Empty;
}

public class DataRangeInfo
{
    public string StartDate { get; set; } = string.Empty;
    public string EndDate { get; set; } = string.Empty;
    public int TotalCount { get; set; }
}
