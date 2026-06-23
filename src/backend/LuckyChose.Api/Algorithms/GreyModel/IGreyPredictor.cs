namespace LuckyChose.Api.Algorithms.GreyModel;

/// <summary>
/// 灰色预测模型接口
/// 适用于小样本、贫信息系统的短期预测
/// </summary>
public interface IGreyPredictor
{
    /// <summary>
    /// 对原始序列进行灰色预测，返回各候选号码的预测值
    /// </summary>
    double[] Predict(int[] historicalSequence, int stateSize);
}
