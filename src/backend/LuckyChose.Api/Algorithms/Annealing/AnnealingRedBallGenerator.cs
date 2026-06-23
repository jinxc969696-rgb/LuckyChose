using LuckyChose.Api.Algorithms.Interfaces;
using LuckyChose.Api.Algorithms.Frequency;

namespace LuckyChose.Api.Algorithms.Annealing;

/// <summary>
/// 模拟退火红球生成器
///
/// 将红球组合问题建模为组合优化问题：
/// - 状态：一组满足数量要求的红球号码
/// - 邻域操作：替换一个号码
/// - 目标函数（能量）：综合了共现概率、热温冷得分、历史模式匹配等
/// - 退火策略：Metropolis 准则，逐步降温
///
/// 相比原来的随机采样+硬约束过滤，模拟退火能找到全局更优的解
/// </summary>
public class AnnealingRedBallGenerator : IRedBallGenerator
{
    private readonly Random _rng = new();
    private readonly CoOccurrenceAnalyzer _coAnalyzer = new();

    // 退火参数
    private const double INITIAL_TEMP = 100.0;
    private const double MIN_TEMP = 0.1;
    private const double COOLING_RATE = 0.92;
    private const int ITERATIONS_PER_TEMP = 80;

    public List<int[]> Generate(int[][] historicalRedBalls, int targetCount, ILotteryParameterProvider param)
    {
        // 预计算频率和共现矩阵
        var freqAnalyzer = new Frequency.FrequencyAnalyzer();
        var (hot, warm, cold) = freqAnalyzer.Analyze(historicalRedBalls, param);
        var coMatrix = _coAnalyzer.BuildCoOccurrenceMatrix(historicalRedBalls);
        var coScores = _coAnalyzer.ComputeCoOccurrenceScores(historicalRedBalls);

        // 构建号码池（所有候选号码）
        var allNumbers = Enumerable.Range(param.FrontZoneMin, param.FrontZoneMax - param.FrontZoneMin + 1).ToArray();

        // 预计算每个号码的频率排名得分（热号高权重）
        var freq = new Dictionary<int, int>();
        foreach (var n in allNumbers) freq[n] = 0;
        foreach (var combo in historicalRedBalls)
            foreach (var ball in combo)
                if (freq.ContainsKey(ball)) freq[ball]++;

        var maxFreq = freq.Values.Max();
        var freqScore = freq.ToDictionary(kv => kv.Key, kv => (double)kv.Value / maxFreq);

        var result = new List<int[]>();
        int totalAttempts = targetCount * 10;
        int attempts = 0;

        while (result.Count < targetCount && attempts < totalAttempts)
        {
            attempts++;

            // 用模拟退火生成一组最优组合
            var bestCombo = SimulateAnnealing(
                allNumbers, param, coMatrix, freqScore, hot, warm, cold, coScores);

            if (bestCombo != null && !CombinationExists(result, bestCombo))
            {
                // 对最佳组合做小幅变异，生成更多分集
                result.Add(bestCombo);

                // 如果需要多组，对最佳组合做变异衍生
                int variantsNeeded = Math.Min(2, targetCount - result.Count);
                for (int v = 0; v < variantsNeeded; v++)
                {
                    var variant = Mutate(bestCombo, allNumbers, param, _rng);
                    if (variant != null && !CombinationExists(result, variant))
                    {
                        result.Add(variant);
                    }
                }
            }
        }

        // 保底：如果不够 targetCount，用原算法补充
        if (result.Count < targetCount)
        {
            var fallback = new RedBallGenerator();
            var extra = fallback.Generate(historicalRedBalls, targetCount - result.Count, param);
            foreach (var combo in extra)
            {
                if (!CombinationExists(result, combo))
                    result.Add(combo);
            }
        }

        return result.Take(targetCount).ToList();
    }

    private int[]? SimulateAnnealing(
        int[] allNumbers,
        ILotteryParameterProvider param,
        int[,] coMatrix,
        Dictionary<int, double> freqScore,
        int[] hot, int[] warm, int[] cold,
        double[] coScores)
    {
        int count = param.FrontZoneCount;

        // 初始解：基于热温冷比例采样
        var current = GenerateInitialSolution(allNumbers, count, param, hot, warm, cold);
        if (current == null) return null;

        double currentEnergy = Energy(current, coMatrix, freqScore, param, coScores);
        double bestEnergy = currentEnergy;
        var bestSolution = current.ToArray();

        double temp = INITIAL_TEMP;

        while (temp > MIN_TEMP)
        {
            for (int iter = 0; iter < ITERATIONS_PER_TEMP; iter++)
            {
                // 生成邻域解：替换一个号码
                var neighbor = GenerateNeighbor(current, allNumbers, param, _rng);
                if (neighbor == null) continue;

                double neighborEnergy = Energy(neighbor, coMatrix, freqScore, param, coScores);

                // Metropolis 准则
                if (neighborEnergy < currentEnergy ||
                    _rng.NextDouble() < Math.Exp((currentEnergy - neighborEnergy) / temp))
                {
                    current = neighbor;
                    currentEnergy = neighborEnergy;

                    if (currentEnergy < bestEnergy)
                    {
                        bestEnergy = currentEnergy;
                        bestSolution = current.ToArray();
                    }
                }
            }

            temp *= COOLING_RATE;
        }

        return bestSolution;
    }

    /// <summary>
    /// 初始解：基于热温冷比例选取初始号码，然后微调保证有效性
    /// </summary>
    private static int[]? GenerateInitialSolution(
        int[] allNumbers, int count, ILotteryParameterProvider param,
        int[] hot, int[] warm, int[] cold)
    {
        var (fromHot, fromWarm, fromCold) = param.SelectionCounts;
        var result = new List<int>();

        // 从热号中选
        var shuffled = hot.OrderBy(_ => Random.Shared.Next()).Take(fromHot);
        result.AddRange(shuffled);

        // 从温号中选
        shuffled = warm.OrderBy(_ => Random.Shared.Next()).Take(fromWarm);
        result.AddRange(shuffled);

        // 从冷号中选
        shuffled = cold.OrderBy(_ => Random.Shared.Next()).Take(fromCold);
        result.AddRange(shuffled);

        // 如果不够数，从剩余号码中补
        if (result.Count < count)
        {
            var used = new HashSet<int>(result);
            var remaining = allNumbers.Where(n => !used.Contains(n))
                                      .OrderBy(_ => Random.Shared.Next());
            result.AddRange(remaining.Take(count - result.Count));
        }

        result.Sort();

        // 验证基础约束
        if (IsValidCombo(result.ToArray(), param))
            return result.ToArray();

        return null;
    }

    /// <summary>
    /// 生成邻域解：替换一个号码
    /// 优先替换为共现频率高的号码
    /// </summary>
    private static int[]? GenerateNeighbor(
        int[] current, int[] allNumbers, ILotteryParameterProvider param, Random rng)
    {
        int count = param.FrontZoneCount;
        var used = new HashSet<int>(current);
        var available = allNumbers.Where(n => !used.Contains(n)).ToArray();

        if (available.Length == 0) return null;

        for (int attempt = 0; attempt < 20; attempt++)
        {
            // 随机选一个位置替换
            int pos = rng.Next(count);

            // 从候选号码中选一个
            int newNum = available[rng.Next(available.Length)];

            var newCombo = current.ToArray();
            newCombo[pos] = newNum;
            Array.Sort(newCombo);

            // 去重
            if (newCombo.Distinct().Count() != count) continue;

            if (IsValidCombo(newCombo, param))
                return newCombo;
        }

        return null;
    }

    /// <summary>
    /// 变异操作：小幅改变一个解，用于生成多组不同结果
    /// </summary>
    private static int[]? Mutate(int[] source, int[] allNumbers, ILotteryParameterProvider param, Random rng)
    {
        var used = new HashSet<int>(source);
        var available = allNumbers.Where(n => !used.Contains(n)).ToArray();
        if (available.Length == 0) return null;

        for (int attempt = 0; attempt < 30; attempt++)
        {
            int replaceCount = rng.Next(1, 3); // 替换1-2个号码
            var newCombo = source.ToList();

            for (int r = 0; r < replaceCount; r++)
            {
                if (available.Length == 0) break;
                int pos = rng.Next(newCombo.Count);
                int newNum = available[rng.Next(available.Length)];

                // 加回去再选
                var removed = newCombo[pos];
                newCombo[pos] = newNum;
                available = available.Append(removed)
                    .Except(new[] { newNum })
                    .Where(n => n >= param.FrontZoneMin && n <= param.FrontZoneMax)
                    .ToArray();
            }

            newCombo.Sort();
            var arr = newCombo.ToArray();
            if (arr.Distinct().Count() != param.FrontZoneCount) continue;

            if (IsValidCombo(arr, param))
                return arr;
        }

        return null;
    }

    /// <summary>
    /// 能量函数（越小越好）
    /// 综合：共现能量 + 频率能量 + 约束违反惩罚 + 分集鼓励
    /// </summary>
    private double Energy(
        int[] combo,
        int[,] coMatrix,
        Dictionary<int, double> freqScore,
        ILotteryParameterProvider param,
        double[] coScores)
    {
        double energy = 0;

        // 1. 共现能量：号码之间的成对共现越高，能量越低
        double pairCoOccurrence = 0;
        int pairCount = 0;
        for (int i = 0; i < combo.Length; i++)
        {
            for (int j = i + 1; j < combo.Length; j++)
            {
                int a = combo[i], b = combo[j];
                if (a >= 1 && a < coMatrix.GetLength(0) && b >= 1 && b < coMatrix.GetLength(1))
                {
                    pairCoOccurrence += coMatrix[a, b];
                    pairCount++;
                }
            }
        }
        if (pairCount > 0)
        {
            double avgCo = pairCoOccurrence / pairCount;
            double maxPossibleCo = combo.Sum(n => n >= 1 && n < coScores.Length ? coScores[n] : 0);
            // 共现越高，能量越低
            energy -= avgCo * 2.0;
            // 高频共现评分也降低能量
            if (maxPossibleCo > 0)
                energy -= pairCoOccurrence / maxPossibleCo * 3.0;
        }

        // 2. 频率能量：热号>温号>冷号，频率越高能量越低
        double sumScore = combo.Sum(n => freqScore.ContainsKey(n) ? freqScore[n] : 0);
        double maxScore = combo.Length * 1.0;
        energy -= (sumScore / maxScore) * 5.0;

        // 3. 约束检查（硬约束，违反则高能量）
        // 和值
        int sum = combo.Sum();
        if (sum < param.MinSum || sum > param.MaxSum)
            energy += 15.0;
        else if (sum >= param.MinSum && sum <= param.MaxSum)
            energy -= 3.0; // 在范围内的奖励

        // 奇偶比
        int odd = combo.Count(n => n % 2 == 1);
        int even = combo.Length - odd;
        bool goodOddEven = combo.Length == 6
            ? (odd == 3 && even == 3) || (odd == 4 && even == 2) || (odd == 2 && even == 4)
            : (odd == 3 && even == 2) || (odd == 2 && even == 3);

        if (!goodOddEven)
            energy += 8.0;
        else
            energy -= 2.0;

        // 区间分布
        var (z1End, z2End) = param.ZoneBoundaries;
        int z1 = combo.Count(n => n <= z1End);
        int z2 = combo.Count(n => n > z1End && n <= z2End);
        int z3 = combo.Count(n => n > z2End);

        bool goodZones = combo.Length == 6
            ? z1 >= 1 && z1 <= 3 && z2 >= 1 && z2 <= 3 && z3 >= 1 && z3 <= 3
            : z1 <= 3 && z2 <= 3 && z3 <= 3;

        if (!goodZones)
            energy += 8.0;
        else
            energy -= 2.0;

        // 连号检查（最多1组连号）
        int consecutive = 0;
        for (int i = 0; i < combo.Length - 1; i++)
        {
            if (combo[i + 1] - combo[i] == 1)
                consecutive++;
        }
        if (consecutive > 1)
            energy += 5.0;
        else if (consecutive == 1)
            energy -= 0.5; // 一组连号稍微鼓励

        // 4. 分集鼓励：避免所有号码集中在同一区域
        double zoneBalancePenalty = Math.Pow(Math.Abs(z1 - z2), 1.5) + Math.Pow(Math.Abs(z1 - z3), 1.5);
        energy += zoneBalancePenalty * 0.5;

        return energy;
    }

    private static bool IsValidCombo(int[] combo, ILotteryParameterProvider param)
    {
        int sum = combo.Sum();
        if (sum < param.MinSum || sum > param.MaxSum) return false;

        int odd = combo.Count(n => n % 2 == 1);
        int even = combo.Length - odd;
        bool goodOddEven = combo.Length == 6
            ? (odd == 3 && even == 3) || (odd == 4 && even == 2) || (odd == 2 && even == 4)
            : (odd == 3 && even == 2) || (odd == 2 && even == 3);
        if (!goodOddEven) return false;

        var (z1End, z2End) = param.ZoneBoundaries;
        int z1 = combo.Count(n => n <= z1End);
        int z2 = combo.Count(n => n > z1End && n <= z2End);
        int z3 = combo.Count(n => n > z2End);
        bool goodZones = combo.Length == 6
            ? z1 >= 1 && z1 <= 3 && z2 >= 1 && z2 <= 3 && z3 >= 1 && z3 <= 3
            : z1 <= 3 && z2 <= 3 && z3 <= 3;
        if (!goodZones) return false;

        int consecutive = 0;
        for (int i = 0; i < combo.Length - 1; i++)
            if (combo[i + 1] - combo[i] == 1) consecutive++;
        if (consecutive > 1) return false;

        return true;
    }

    private static bool CombinationExists(List<int[]> existing, int[] candidate)
    {
        var key = string.Join(",", candidate);
        return existing.Any(c => string.Join(",", c) == key);
    }
}
