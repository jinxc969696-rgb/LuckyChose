using LuckyChose.Api.Models.Responses;

namespace LuckyChose.Api.Algorithms.Interfaces;

public interface IBlueBallPredictor
{
    List<int> Predict(int[] historicalSequence, int lastN, int stateSize = 16);
    double[] GetProbabilities(int[] historicalSequence, int lastN, int stateSize = 16);
}
