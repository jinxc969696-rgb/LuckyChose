namespace LuckyChose.Api.Algorithms.Annealing;

/// <summary>
/// 共现分析器 + 关联规则挖掘
///
/// 统计历史数据中各号码组合的共现频率，找出高概率组合模式
/// 核心思想：如果号码 A 和 B 历史上经常一起出现，那它们同时出现的概率更高
/// </summary>
public class CoOccurrenceAnalyzer
{
    private readonly int _frontZoneMax;

    public CoOccurrenceAnalyzer(int frontZoneMax = 33)
    {
        _frontZoneMax = frontZoneMax;
    }

    /// <summary>
    /// 号码共现矩阵 — counts[i,j] = 号码 i 和 j 同时出现的次数
    /// </summary>
    public int[,] BuildCoOccurrenceMatrix(int[][] historicalRedBalls)
    {
        int n = _frontZoneMax + 1; // 1-based index
        var matrix = new int[n, n];

        foreach (var combo in historicalRedBalls)
        {
            for (int i = 0; i < combo.Length; i++)
            {
                for (int j = i + 1; j < combo.Length; j++)
                {
                    int a = combo[i], b = combo[j];
                    if (a >= 1 && a < n && b >= 1 && b < n)
                    {
                        matrix[a, b]++;
                        matrix[b, a]++;
                    }
                }
            }
        }

        return matrix;
    }

    /// <summary>
    /// 计算每个号码的"共现得分" — 与它高频共现的号码越多/越强，得分越高
    /// 用 Jaccard 相似度归一化
    /// </summary>
    public double[] ComputeCoOccurrenceScores(int[][] historicalRedBalls)
    {
        var matrix = BuildCoOccurrenceMatrix(historicalRedBalls);
        int n = _frontZoneMax + 1;

        // 每个号码出现的总次数
        var appearCounts = new int[n];
        foreach (var combo in historicalRedBalls)
        {
            foreach (var ball in combo)
            {
                if (ball >= 1 && ball < n)
                    appearCounts[ball]++;
            }
        }

        var scores = new double[n];
        for (int i = 1; i < n; i++)
        {
            if (appearCounts[i] == 0) continue;

            double totalJaccard = 0;
            int count = 0;
            for (int j = 1; j < n; j++)
            {
                if (i == j || appearCounts[j] == 0) continue;
                // Jaccard = 共现数 / 出现数之和 - 共现数
                double intersection = matrix[i, j];
                double union = appearCounts[i] + appearCounts[j] - intersection;
                if (union > 0)
                {
                    totalJaccard += intersection / union;
                    count++;
                }
            }
            scores[i] = count > 0 ? totalJaccard / count : 0;
        }

        return scores;
    }

    /// <summary>
    /// 获取与目标号码最常一起出现的 Top-N 号码
    /// </summary>
    public int[] GetTopCoOccurrences(int targetNumber, int[,] coMatrix, int topN = 5)
    {
        var pairs = new List<(int num, int count)>();
        for (int i = 1; i <= _frontZoneMax; i++)
        {
            if (i != targetNumber && coMatrix[targetNumber, i] > 0)
                pairs.Add((i, coMatrix[targetNumber, i]));
        }
        return pairs.OrderByDescending(p => p.count)
                    .Take(topN)
                    .Select(p => p.num)
                    .ToArray();
    }
}
