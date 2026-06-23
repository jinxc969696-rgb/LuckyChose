using System.Text.Json;
using LuckyChose.Api.Algorithms.Annealing;
using LuckyChose.Api.Algorithms.Interfaces;
using LuckyChose.Api.Data.Repositories.Interfaces;
using LuckyChose.Api.Models.Entities;
using LuckyChose.Api.Models.Enums;
using LuckyChose.Api.Models.Responses;

namespace LuckyChose.Api.Algorithms;

public class PredictionOrchestrator
{
    private readonly ILotteryDataRepository _lotteryRepo;
    private readonly IBlueBallPredictor _bluePredictor;
    private readonly IRedBallGenerator _redGenerator;
    private readonly IRedBallGenerator _annealingGenerator;
    private readonly ILotteryParameterProvider _ssqParams;
    private readonly ILotteryParameterProvider _lottoParams;

    public PredictionOrchestrator(
        ILotteryDataRepository lotteryRepo,
        IBlueBallPredictor bluePredictor,
        IRedBallGenerator redGenerator,
        IEnumerable<ILotteryParameterProvider> paramProviders)
    {
        _lotteryRepo = lotteryRepo;
        _bluePredictor = bluePredictor;
        _redGenerator = redGenerator;
        _annealingGenerator = new AnnealingRedBallGenerator();
        var providers = paramProviders.ToList();
        _ssqParams = providers[0];
        _lottoParams = providers.Count > 1 ? providers[1] : providers[0];
    }

    public async Task<PredictionResponse> GeneratePrediction(int lotteryType, int count = 5)
    {
        var param = lotteryType == 1 ? _ssqParams : _lottoParams;

        var historyData = await _lotteryRepo.GetRecentAsync(lotteryType, 500);

        if (historyData.Count < 10)
        {
            return GenerateFallback(param, lotteryType);
        }

        historyData = historyData.OrderBy(d => d.DrawDate).ToList();

        // Blue ball state size (SSQ: 1-16 => 16, Lotto: 1-12 => 12)
        int stateSize = param.BackZoneMax - param.BackZoneMin + 1;

        // Extract blue ball sequence
        var blueSequence = historyData
            .Select(d => d.Blue1)
            .ToArray();

        // Extract red ball sequences - use correct count (SSQ=6, Lotto=5)
        var redHistory = historyData
            .Select(d => new[] { d.Red1, d.Red2, d.Red3, d.Red4, d.Red5 }
                .Concat(d.Red6.HasValue ? new[] { d.Red6.Value } : Array.Empty<int>())
                .Take(param.FrontZoneCount)
                .ToArray())
            .Where(arr => arr.Length == param.FrontZoneCount)
            .ToArray();

        // Blue ball prediction with correct state size
        var blueCandidates = _bluePredictor.Predict(blueSequence, 4, stateSize);
        var blueProbs = _bluePredictor.GetProbabilities(blueSequence, 4, stateSize);

        // Red ball combination generation - 使用模拟退火生成器（历史数据充足时）
        // 历史数据较少时降级到原生成器
        var redCombos = historyData.Count >= 50
            ? _annealingGenerator.Generate(redHistory, count, param)
            : _redGenerator.Generate(redHistory, count, param);

        var numbers = new List<NumberGroup>();
        for (int i = 0; i < redCombos.Count && i < count; i++)
        {
            var combo = redCombos[i];

            int blue;
            List<int> blues = new();
            double blueProb;

            if (lotteryType == 1)
            {
                // 双色球：1个蓝球
                blue = blueCandidates[i % blueCandidates.Count];
                blueProb = blue > 0 && blue <= blueProbs.Length ? blueProbs[blue - 1] : 0;
            }
            else
            {
                // 大乐透：2个后区球
                var b1 = blueCandidates[(i * 2) % blueCandidates.Count];
                var b2 = blueCandidates[(i * 2 + 1) % blueCandidates.Count];
                if (b1 == b2) b2 = (b2 % param.BackZoneMax) + param.BackZoneMin;
                blue = b1;
                blues = new List<int> { b1, b2 }.OrderBy(x => x).ToList();
                var p1 = b1 > 0 && b1 <= blueProbs.Length ? blueProbs[b1 - 1] : 0;
                var p2 = b2 > 0 && b2 <= blueProbs.Length ? blueProbs[b2 - 1] : 0;
                blueProb = (p1 + p2) / 2.0;
            }

            var (z1End, z2End) = param.ZoneBoundaries;

            int z1 = combo.Count(n => n <= z1End);
            int z2 = combo.Count(n => n > z1End && n <= z2End);
            int z3 = combo.Count(n => n > z2End);

            numbers.Add(new NumberGroup
            {
                Reds = combo.ToList(),
                Blue = blue,
                Blues = blues,
                Metadata = new NumberMetadata
                {
                    Sum = combo.Sum(),
                    OddEven = $"{combo.Count(n => n % 2 == 1)}:{combo.Count(n => n % 2 == 0)}",
                    ZoneDistribution = $"{z1}:{z2}:{z3}",
                    BlueProbability = Math.Round(blueProb, 4),
                }
            });
        }

        var (hot, warm, cold) = new Frequency.FrequencyAnalyzer()
            .Analyze(redHistory, param);

        return new PredictionResponse
        {
            Numbers = numbers,
            AlgorithmInfo = new AlgorithmInfo
            {
                Name = "灰色GM(1,1) + 加权马尔可夫链 + 共现模拟退火",
                Description = "五路综合预测：特征分组马尔可夫链 + 叠加转移矩阵 + 余弦相似度模式匹配 + 灰色GM(1,1)趋势预测 + 模拟退火红球优选（共现矩阵+频率+多约束）。",
                BlueMethod = $"五路叠加：特征马尔可夫(30%):叠加转移(20%):余弦相似(15%):灰色GM(1,1)(15%):均匀基准(20%)，权重根据预测偏差自适应调整",
                RedMethod = $"模拟退火优化（共现Jaccard相似度 + 热({param.SelectionCounts.fromHot}):温({param.SelectionCounts.fromWarm}):冷({param.SelectionCounts.fromCold}) + 多目标能量函数）",
                BlueCandidates = blueCandidates,
                HotNumbers = hot.Take(11).ToList(),
                WarmNumbers = warm.Take(11).ToList(),
                ColdNumbers = cold.Take(11).ToList(),
                Constraints = new List<string>
                {
                    $"和值范围：{param.MinSum}-{param.MaxSum}",
                    "奇偶比：3:3 或 4:2 或 2:4",
                    "三区分布：每区1-3个",
                    "连号限制：最多1组"
                },
                Disclaimer = "本算法基于历史数据统计分析，仅供娱乐参考，彩票开奖为独立随机事件，请理性购彩。"
            },
            DataRange = new DataRangeInfo
            {
                StartDate = historyData.FirstOrDefault()?.DrawDate.ToString("yyyy-MM-dd") ?? "",
                EndDate = historyData.LastOrDefault()?.DrawDate.ToString("yyyy-MM-dd") ?? "",
                TotalCount = historyData.Count
            }
        };
    }

    private PredictionResponse GenerateFallback(ILotteryParameterProvider param, int lotteryType)
    {
        var rng = new Random();
        var numbers = new List<NumberGroup>();

        for (int i = 0; i < 5; i++)
        {
            var reds = new List<int>();
            while (reds.Count < param.FrontZoneCount)
            {
                int n = rng.Next(param.FrontZoneMin, param.FrontZoneMax + 1);
                if (!reds.Contains(n)) reds.Add(n);
            }
            reds.Sort();

            var blues = new List<int>();
            while (blues.Count < param.BackZoneCount)
            {
                int n = rng.Next(param.BackZoneMin, param.BackZoneMax + 1);
                if (!blues.Contains(n)) blues.Add(n);
            }

            numbers.Add(new NumberGroup
            {
                Reds = reds,
                Blue = blues[0],
                Metadata = new NumberMetadata
                {
                    Sum = reds.Sum(),
                    OddEven = $"{reds.Count(n => n % 2 == 1)}:{reds.Count(n => n % 2 == 0)}",
                    BlueProbability = 1.0 / (param.BackZoneMax - param.BackZoneMin + 1)
                }
            });
        }

        return new PredictionResponse
        {
            Numbers = numbers,
            AlgorithmInfo = new AlgorithmInfo
            {
                Name = "随机生成（历史数据不足）",
                Description = "历史数据不足10期，暂无法进行算法分析，已改为随机生成。",
                Disclaimer = "彩票开奖为独立随机事件，请理性购彩。"
            },
            DataRange = new DataRangeInfo { TotalCount = 0 }
        };
    }
}
