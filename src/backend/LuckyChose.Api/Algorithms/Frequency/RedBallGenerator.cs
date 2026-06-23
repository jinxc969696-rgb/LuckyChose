using LuckyChose.Api.Algorithms.Interfaces;

namespace LuckyChose.Api.Algorithms.Frequency;

public class FrequencyAnalyzer
{
    public (int[] hot, int[] warm, int[] cold) Analyze(int[][] historicalRedBalls, ILotteryParameterProvider param)
    {
        var freq = new Dictionary<int, int>();
        for (int n = param.FrontZoneMin; n <= param.FrontZoneMax; n++)
            freq[n] = 0;

        foreach (var balls in historicalRedBalls)
        {
            foreach (var ball in balls)
            {
                if (freq.ContainsKey(ball))
                    freq[ball]++;
            }
        }

        var sorted = freq.OrderByDescending(kv => kv.Value).Select(kv => kv.Key).ToArray();
        var (h, w, c) = param.SplitCounts;

        return (
            sorted.Take(h).ToArray(),
            sorted.Skip(h).Take(w).ToArray(),
            sorted.Skip(h + w).Take(c).ToArray()
        );
    }
}

public class RedBallGenerator : IRedBallGenerator
{
    private readonly Random _rng = new();

    public List<int[]> Generate(int[][] historicalRedBalls, int targetCount, ILotteryParameterProvider param)
    {
        var analyzer = new FrequencyAnalyzer();
        var (hot, warm, cold) = analyzer.Analyze(historicalRedBalls, param);
        var (fromHot, fromWarm, fromCold) = param.SelectionCounts;
        var result = new List<int[]>();
        int maxAttempts = targetCount * 1000;
        int attempts = 0;

        while (result.Count < targetCount && attempts < maxAttempts)
        {
            attempts++;
            var combo = new List<int>();

            var pickedHot = PickRandom(hot, fromHot);
            var pickedWarm = PickRandom(warm, fromWarm);
            var pickedCold = PickRandom(cold, fromCold);

            combo.AddRange(pickedHot);
            combo.AddRange(pickedWarm);
            combo.AddRange(pickedCold);
            combo.Sort();

            if (IsValid(combo.ToArray(), param))
            {
                result.Add(combo.ToArray());
            }
        }

        // Fallback: relax sum constraint
        if (result.Count < targetCount)
        {
            attempts = 0;
            while (result.Count < targetCount && attempts < maxAttempts)
            {
                attempts++;
                var combo = new List<int>();
                combo.AddRange(PickRandom(hot, fromHot));
                combo.AddRange(PickRandom(warm, fromWarm));
                combo.AddRange(PickRandom(cold, fromCold));
                combo.Sort();

                if (IsValidFallback(combo.ToArray(), param))
                {
                    result.Add(combo.ToArray());
                }
            }
        }

        return result;
    }

    private List<int> PickRandom(int[] source, int count)
    {
        var picked = new List<int>(source);
        var result = new List<int>();
        for (int i = 0; i < count && picked.Count > 0; i++)
        {
            int idx = _rng.Next(picked.Count);
            result.Add(picked[idx]);
            picked.RemoveAt(idx);
        }
        return result;
    }

    private bool IsValid(int[] combo, ILotteryParameterProvider param)
    {
        return CheckSum(combo, param.MinSum, param.MaxSum)
            && CheckOddEven(combo)
            && CheckZoneDistribution(combo, param)
            && CheckConsecutive(combo);
    }

    private bool IsValidFallback(int[] combo, ILotteryParameterProvider param)
    {
        return CheckSum(combo, param.FallbackMinSum, param.FallbackMaxSum)
            && CheckOddEven(combo)
            && CheckZoneDistribution(combo, param)
            && CheckConsecutive(combo);
    }

    private bool CheckSum(int[] combo, int min, int max)
    {
        int sum = combo.Sum();
        return sum >= min && sum <= max;
    }

    private bool CheckOddEven(int[] combo)
    {
        int odd = combo.Count(n => n % 2 == 1);
        int even = combo.Length - odd;

        if (combo.Length == 6) // 双色球
            return (odd == 3 && even == 3) || (odd == 4 && even == 2) || (odd == 2 && even == 4);
        else // 大乐透等5球
            return (odd == 3 && even == 2) || (odd == 2 && even == 3);
    }

    private bool CheckZoneDistribution(int[] combo, ILotteryParameterProvider param)
    {
        var (z1End, z2End) = param.ZoneBoundaries;
        int z1 = combo.Count(n => n <= z1End);
        int z2 = combo.Count(n => n > z1End && n <= z2End);
        int z3 = combo.Count(n => n > z2End);

        if (combo.Length == 6) // 双色球6球：每区1-3个
            return z1 >= 1 && z1 <= 3 && z2 >= 1 && z2 <= 3 && z3 >= 1 && z3 <= 3;
        else // 大乐透5球：每区0-3个，不能有空区时放宽
            return z1 <= 3 && z2 <= 3 && z3 <= 3;
    }

    private bool CheckConsecutive(int[] combo)
    {
        int pairs = 0;
        for (int i = 0; i < combo.Length - 1; i++)
        {
            if (combo[i + 1] - combo[i] == 1)
                pairs++;
        }
        return pairs <= 1;
    }
}
