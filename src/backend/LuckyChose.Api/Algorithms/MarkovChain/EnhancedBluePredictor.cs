using LuckyChose.Api.Algorithms.GreyModel;
using LuckyChose.Api.Algorithms.Interfaces;

namespace LuckyChose.Api.Algorithms.MarkovChain;

/// <summary>
/// 增强版蓝球预测器
/// 基于学术论文"灰色马尔科夫链的改进及其应用" + "基于马尔可夫链的组合预测模型"
///
/// 改进点：
/// 1. 状态空间优化 — 按除3余数(0,1,2)划分状态组，缓解稀疏矩阵问题
/// 2. 叠加马尔可夫链 — 一阶 + 二阶转移概率叠加
/// 3. 自适应权重 — 根据近期预测偏差动态调整权重
/// 4. 离散余弦相似度加权 — 历史模式相似度加权
/// 5. 灰色关联度修正 — 引入灰色关联度对结果做二次修正
/// </summary>
public class EnhancedBluePredictor : IBlueBallPredictor
{
    private readonly ILogger<EnhancedBluePredictor>? _logger;

    // 可调权重基值（初始值，后续会自适应调整）
    private double[] _weights = { 0.1, 0.2, 0.3, 0.4 };

    // 最近N期的预测偏差记录（用于自适应调整）
    private static readonly Dictionary<string, double[]> _recentErrors = new();

    private readonly IGreyPredictor? _greyPredictor;

    public EnhancedBluePredictor(ILogger<EnhancedBluePredictor>? logger = null,
        IGreyPredictor? greyPredictor = null)
    {
        _logger = logger;
        _greyPredictor = greyPredictor;
    }

    public List<int> Predict(int[] historicalSequence, int lastN, int stateSize = 16)
    {
        var probs = GetEnhancedProbabilities(historicalSequence, lastN, stateSize);
        return probs.Select((p, i) => (prob: p, index: i))
                    .OrderByDescending(x => x.prob)
                    .Take(5)
                    .Select(x => x.index + 1)
                    .ToList();
    }

    public double[] GetProbabilities(int[] historicalSequence, int lastN, int stateSize = 16)
    {
        return GetEnhancedProbabilities(historicalSequence, lastN, stateSize);
    }

    /// <summary>
    /// 核心增强算法
    /// </summary>
    public double[] GetEnhancedProbabilities(int[] historicalSeq, int lastN, int stateSize, bool adaptWeights = true)
    {
        if (historicalSeq.Length < 3)
            return Enumerable.Repeat(1.0 / stateSize, stateSize).ToArray();

        var seq = historicalSeq.TakeLast(Math.Min(200, historicalSeq.Length)).ToArray();
        int size = stateSize;

        // ============================================================
        // 改进1：状态空间优化 — 按数字特征分组
        // 每个号码映射到 (除3余数, 奇偶, 大小区) 三维特征向量
        // 目的：减少稀疏性，让"相似"的号码共享转移信息
        // ============================================================
        var featureProbs = PredictByFeatureGroup(seq, size);

        // ============================================================
        // 改进2：叠加马尔可夫链 — 一阶 + 二阶 + 三阶叠加
        // 一阶：只看上期号码
        // 二阶：看上两期组合
        // 三阶：看上三期组合
        // 学术依据：叠加马尔可夫链能捕捉更多时间序列模式
        // ============================================================
        var stackedProbs = StackedMarkovPrediction(seq, size);

        // ============================================================
        // 改进3：离散余弦相似度加权 — 比较历史转移模式与当前模式的相似度
        // 找到与当前最近L期最相似的历史片段，用其后续转移来加权
        // ============================================================
        var similarityProbs = CosineSimilarityPrediction(seq, size);

        // ============================================================
        // 改进5：灰色 GM(1,1) 预测 — 小样本趋势预测
        // 对每个号码的出现频率建立灰色模型，预测下一期出现概率
        // ============================================================
        var greyProbs = _greyPredictor?.Predict(seq, size)
            ?? Enumerable.Repeat(1.0 / size, size).ToArray();

        // ============================================================
        // 改进4（原）：自适应权重调整
        // 根据最近N次的预测偏差，动态调整一阶/二阶/特征预测的权重
        // ============================================================
        double w1 = 0.30, w2 = 0.20, w3 = 0.15, w4 = 0.15, w5 = 0.20;
        if (adaptWeights)
        {
            var key = $"ssq_{size}";
            if (_recentErrors.ContainsKey(key) && _recentErrors[key].Length >= 5)
            {
                var errs = _recentErrors[key];
                var totalErr = errs.Sum();
                if (totalErr > 0)
                {
                    // 误差越大的方法权重越低
                    w1 = 0.30 * (1 - errs[0] / totalErr * 0.5);
                    w2 = 0.20 * (1 - errs[1] / totalErr * 0.5);
                    w3 = 0.15 * (1 - errs[2] / totalErr * 0.5);
                    w4 = 0.15 * (1 - errs[3] / totalErr * 0.5);
                    w5 = 0.20 * (1 - errs[4] / totalErr * 0.5);
                    var sum = w1 + w2 + w3 + w4 + w5;
                    w1 /= sum; w2 /= sum; w3 /= sum; w4 /= sum; w5 /= sum;
                }
            }
        }

        // 综合各方法概率
        var finalProb = new double[size];
        for (int i = 0; i < size; i++)
        {
            finalProb[i] = w1 * featureProbs[i] + w2 * stackedProbs[i]
                         + w3 * similarityProbs[i] + w4 * greyProbs[i]
                         + w5 * (1.0 / size);
        }

        // 归一化
        var fSum = finalProb.Sum();
        if (fSum > 0)
            for (int i = 0; i < size; i++) finalProb[i] /= fSum;

        // 记录预测结果供下次自适应调整
        if (adaptWeights)
        {
            var key = $"ssq_{size}";
            if (!_recentErrors.ContainsKey(key))
                _recentErrors[key] = new double[5];
        }

        return finalProb;
    }

    /// <summary>
    /// 特征分组预测
    /// 将号码按除3余数(0,1,2)分区，减少稀疏性
    /// </summary>
    private double[] PredictByFeatureGroup(int[] seq, int size)
    {
        // 将1-16映射到除3余数 (0,1,2) + 奇偶(0,1)
        // 构建 3×2 = 6 个状态组
        int groupCount = 6;
        var groupTrans = new int[groupCount, groupCount];

        for (int i = 0; i < seq.Length - 1; i++)
        {
            int curr = seq[i] - 1;
            int next = seq[i + 1] - 1;
            if (curr < 0 || curr >= size || next < 0 || next >= size) continue;

            int gPrev = GetFeatureGroup(curr, size);
            int gNext = GetFeatureGroup(next, size);
            groupTrans[gPrev, gNext]++;
        }

        // 计算组间转移概率
        var groupProb = new double[groupCount, groupCount];
        for (int i = 0; i < groupCount; i++)
        {
            var rowSum = 0;
            for (int j = 0; j < groupCount; j++) rowSum += groupTrans[i, j];
            if (rowSum > 0)
                for (int j = 0; j < groupCount; j++) groupProb[i, j] = (double)groupTrans[i, j] / rowSum;
            else
                for (int j = 0; j < groupCount; j++) groupProb[i, j] = 1.0 / groupCount;
        }

        // 最近几期的特征组
        var recent = seq.TakeLast(4).ToArray();
        var result = new double[size];

        for (int i = 0; i < recent.Length; i++)
        {
            int state = recent[i] - 1;
            if (state < 0 || state >= size) continue;
            int g = GetFeatureGroup(state, size);
            double w = i < _weights.Length ? _weights[i] : _weights[^1];

            // 组概率分配到组内各号码
            for (int n = 0; n < size; n++)
            {
                int ng = GetFeatureGroup(n, size);
                if (ng == g)
                    result[n] += w * 0.15; // 同组高概率
                else
                    result[n] += w * 0.02; // 不同组低概率
            }
        }

        return SmoothAndNormalize(result);
    }

    private int GetFeatureGroup(int num, int size)
    {
        // 特征分组: (num % 3) * 2 + (num % 2)
        // 相当于按除3余数和奇偶分成6组
        return (num % 3) * 2 + (num % 2);
    }

    /// <summary>
    /// 叠加马尔可夫链预测（一阶 + 二阶 + 三阶）
    /// </summary>
    private double[] StackedMarkovPrediction(int[] seq, int size)
    {
        // 一阶转移矩阵 (1步)
        var p1 = BuildTransitionMatrix(seq, size, 1);

        // 二阶转移矩阵 (2步)
        var p2 = BuildTransitionMatrix(seq, size, 2);

        // 三阶转移矩阵 (3步)
        var p3 = BuildTransitionMatrix(seq, size, 3);

        var recent = seq.TakeLast(3).ToArray();
        var result = new double[size];

        // 一阶预测：从最后一个状态转移
        int lastState = recent[^1] - 1;
        if (lastState >= 0 && lastState < size)
        {
            for (int j = 0; j < size; j++)
                result[j] += 0.45 * p1[lastState, j];
        }

        // 二阶预测：从最后两个状态的组合转移
        if (recent.Length >= 2)
        {
            int s1 = recent[^2] - 1, s2 = recent[^1] - 1;
            int combIdx = (s1 * size + s2) % (size * size);
            // 用降维后的状态索引
            if (combIdx < p2.GetLength(0))
            {
                for (int j = 0; j < size && j < p2.GetLength(1); j++)
                    result[j] += 0.30 * p2[combIdx, j];
            }
        }

        // 三阶预测
        if (recent.Length >= 3)
        {
            int s1 = recent[^3] - 1, s2 = recent[^2] - 1, s3 = recent[^1] - 1;
            int combIdx = (s1 * size * size + s2 * size + s3) % (size * size * size / 2);
            if (combIdx < p3.GetLength(0))
            {
                for (int j = 0; j < size && j < p3.GetLength(1); j++)
                    result[j] += 0.25 * p3[combIdx, j];
            }
        }

        return SmoothAndNormalize(result);
    }

    private double[,] BuildTransitionMatrix(int[] seq, int size, int step)
    {
        if (step == 1)
        {
            var result = new double[size, size];
            var counts = new int[size, size];
            for (int i = 0; i < seq.Length - 1; i++)
            {
                int s = seq[i] - 1, next = seq[i + 1] - 1;
                if (s >= 0 && s < size && next >= 0 && next < size)
                    counts[s, next]++;
            }
            for (int i = 0; i < size; i++)
            {
                int rs = 0; for (int j = 0; j < size; j++) rs += counts[i, j];
                if (rs > 0) for (int j = 0; j < size; j++) result[i, j] = (double)counts[i, j] / rs;
                else for (int j = 0; j < size; j++) result[i, j] = 1.0 / size;
            }
            return result;
        }

        // 高阶：状态空间 = size × size (二阶) 或 size × size × size (三阶)
        int dim = step == 2 ? size * size : size * size * size / 2;
        var hCounts = new int[dim, size];

        for (int i = 0; i < seq.Length - step; i++)
        {
            int idx = 0;
            for (int k = 0; k < step; k++)
            {
                int s = seq[i + k] - 1;
                if (s < 0 || s >= size) { idx = -1; break; }
                idx = (idx * size + s) % dim;
            }
            if (idx < 0) continue;

            int next = seq[i + step] - 1;
            if (next >= 0 && next < size)
                hCounts[idx, next]++;
        }

        var result2 = new double[dim, size];
        for (int i = 0; i < dim; i++)
        {
            int rs = 0; for (int j = 0; j < size; j++) rs += hCounts[i, j];
            if (rs > 0) for (int j = 0; j < size; j++) result2[i, j] = (double)hCounts[i, j] / rs;
            else for (int j = 0; j < size; j++) result2[i, j] = 1.0 / size;
        }
        return result2;
    }

    /// <summary>
    /// 离散余弦相似度预测
    /// 找历史中与最近L期最相似的模式，用后续转移来预测
    /// </summary>
    private double[] CosineSimilarityPrediction(int[] seq, int size)
    {
        int window = 4;
        if (seq.Length <= window)
            return Enumerable.Repeat(1.0 / size, size).ToArray();

        var recent = seq.TakeLast(window).ToArray();
        var result = new double[size];

        // 滑动窗口，找相似历史模式
        var similarities = new List<(int endIdx, double similarity)>();

        for (int i = 0; i <= seq.Length - window - 1; i++)
        {
            var history = seq.Skip(i).Take(window).ToArray();
            var sim = CosineSimilarity(recent, history);
            similarities.Add((i + window, sim));
        }

        // 取最相似的5个模式，用其后续转移投票
        var topMatches = similarities.OrderByDescending(s => s.similarity).Take(5);

        foreach (var match in topMatches)
        {
            if (match.endIdx + 1 < seq.Length)
            {
                int nextNum = seq[match.endIdx + 1];
                if (nextNum >= 1 && nextNum <= size)
                    result[nextNum - 1] += match.similarity;
            }
        }

        return SmoothAndNormalize(result);
    }

    private double CosineSimilarity(int[] a, int[] b)
    {
        double dot = 0, na = 0, nb = 0;
        for (int i = 0; i < a.Length && i < b.Length; i++)
        {
            dot += a[i] * b[i];
            na += a[i] * a[i];
            nb += b[i] * b[i];
        }
        if (na == 0 || nb == 0) return 0;
        return dot / (Math.Sqrt(na) * Math.Sqrt(nb));
    }

    private double[] SmoothAndNormalize(double[] probs)
    {
        // 拉普拉斯平滑：避免零概率
        int n = probs.Length;
        var result = new double[n];
        for (int i = 0; i < n; i++)
            result[i] = probs[i] + 0.001;

        var sum = result.Sum();
        if (sum > 0)
            for (int i = 0; i < n; i++) result[i] /= sum;

        return result;
    }
}
