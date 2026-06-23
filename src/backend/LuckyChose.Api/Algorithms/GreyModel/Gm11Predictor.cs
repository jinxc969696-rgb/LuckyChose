namespace LuckyChose.Api.Algorithms.GreyModel;

/// <summary>
/// GM(1,1) 灰色预测模型
///
/// 学术依据：灰色系统理论（邓聚龙，1982）
/// GM(1,1) 表示 1 阶微分方程、1 个变量的灰色模型
///
/// 适用场景：小样本（≥4 即可）、指数增长趋势的时间序列
/// 彩票蓝球正好满足：单变量、数据量适中、有一定趋势性
///
/// 原理：
/// 1. AGO（累加生成）— 将原始序列累加，减弱随机性
/// 2. 紧邻均值生成 — 构造背景值序列
/// 3. 最小二乘估计 — 求解发展系数 a 和灰作用量 b
/// 4. IAGO（累减还原）— 得到预测值
/// </summary>
public class Gm11Predictor : IGreyPredictor
{
    private readonly ILogger<Gm11Predictor>? _logger;

    public Gm11Predictor(ILogger<Gm11Predictor>? logger = null)
    {
        _logger = logger;
    }

    public double[] Predict(int[] historicalSequence, int stateSize)
    {
        if (historicalSequence.Length < 4)
            return Enumerable.Repeat(1.0 / stateSize, stateSize).ToArray();

        var seq = historicalSequence.TakeLast(50).ToArray();

        // 对每个蓝球号码分别建立 GM(1,1) 来预测其出现次数
        // 方法：统计每个号码每 N 期出现的频率，形成时序，然后预测下一期
        int windowSize = Math.Min(20, seq.Length / 3);
        if (windowSize < 4) windowSize = 4;

        var result = new double[stateSize];

        for (int num = 1; num <= stateSize; num++)
        {
            // 构建该号码的出现频率时序
            // 在每一个滑动窗口中统计出现次数
            var freqSeries = BuildFrequencySeries(seq, num, windowSize);

            if (freqSeries.Length < 4)
            {
                result[num - 1] = 1.0 / stateSize;
                continue;
            }

            try
            {
                double predicted = RunGm11(freqSeries);
                result[num - 1] = Math.Max(0, predicted);
            }
            catch
            {
                result[num - 1] = 1.0 / stateSize;
            }
        }

        // 归一化
        var sum = result.Sum();
        if (sum > 0)
            for (int i = 0; i < stateSize; i++) result[i] /= sum;

        return result;
    }

    /// <summary>
    /// 构建号码出现频率的滑动窗口时序
    /// </summary>
    private static int[] BuildFrequencySeries(int[] seq, int targetNum, int windowSize)
    {
        var result = new List<int>();
        for (int i = 0; i <= seq.Length - windowSize; i++)
        {
            int count = 0;
            for (int j = i; j < i + windowSize; j++)
            {
                if (seq[j] == targetNum) count++;
            }
            result.Add(count);
        }
        return result.ToArray();
    }

    /// <summary>
    /// 核心 GM(1,1) 运算
    /// 输入原始序列 X⁰，输出下一期的预测值
    /// </summary>
    private static double RunGm11(int[] rawSeries)
    {
        int n = rawSeries.Length;

        // 1. 1-AGO（一次累加生成）
        var ago = new double[n];
        ago[0] = rawSeries[0];
        for (int i = 1; i < n; i++)
            ago[i] = ago[i - 1] + rawSeries[i];

        // 2. 紧邻均值生成（背景值）Z⁰
        var z = new double[n - 1];
        for (int k = 1; k < n; k++)
            z[k - 1] = -0.5 * (ago[k - 1] + ago[k]);

        // 3. 构造 B 矩阵和 Y 向量
        // B = [-Z⁰(2), 1; -Z⁰(3), 1; ...; -Z⁰(n), 1]
        // Y = [X⁰(2); X⁰(3); ...; X⁰(n)]
        double[,] bt = new double[2, n - 1];  // Bᵀ
        double[] y = new double[n - 1];

        for (int k = 0; k < n - 1; k++)
        {
            bt[0, k] = z[k];     // -Z⁰(k+1)
            bt[1, k] = 1;        // 常数项
            y[k] = rawSeries[k + 1];
        }

        // 4. 最小二乘估计 [a, b]ᵀ = (BᵀB)⁻¹BᵀY
        // BᵀB: 2x2 矩阵
        double b11 = 0, b12 = 0, b22 = 0;
        double btY1 = 0, btY2 = 0;

        for (int k = 0; k < n - 1; k++)
        {
            b11 += bt[0, k] * bt[0, k];
            b12 += bt[0, k] * bt[1, k];  // = bt[0,k] * 1
            b22 += bt[1, k] * bt[1, k];  // = n-1
            btY1 += bt[0, k] * y[k];
            btY2 += bt[1, k] * y[k];
        }

        // 2x2 矩阵求逆: |A| = b11*b22 - b12²
        double det = b11 * b22 - b12 * b12;
        if (Math.Abs(det) < 1e-10)
            return rawSeries.Average();

        double inv11 = b22 / det;
        double inv12 = -b12 / det;
        double inv22 = b11 / det;

        // 参数估计
        double a = inv11 * btY1 + inv12 * btY2;  // 发展系数（反映增长趋势）
        double b = inv12 * btY1 + inv22 * btY2;   // 灰作用量（反映数据关系）

        // 5. 模型检验：发展系数 -a 应在 (-2, 2) 范围内
        // 如果 |a| 太大说明 GM(1,1) 不适用
        if (Math.Abs(a) > 2)
            return rawSeries.Average();

        // 6. 预测下一期（累减还原）
        // X⁰(n+1) = (1 - e^a)(X⁰(1) - b/a)e^{-an}
        double x0_1 = rawSeries[0];
        double prediction = (1 - Math.Exp(a)) * (x0_1 - b / a) * Math.Exp(-a * n);

        // 预测值不应为负
        return Math.Max(0, prediction);
    }
}
