using LuckyChose.Api.Algorithms.Interfaces;

namespace LuckyChose.Api.Algorithms.MarkovChain;

public class WeightedMarkovPredictor : IBlueBallPredictor
{
    private static readonly double[] Weights = { 0.1, 0.2, 0.3, 0.4 };

    public List<int> Predict(int[] historicalSequence, int lastN, int stateSize = 16)
    {
        var probs = GetProbabilities(historicalSequence, lastN, stateSize);
        return probs.Select((p, i) => (prob: p, index: i))
                    .OrderByDescending(x => x.prob)
                    .Take(5)
                    .Select(x => x.index + 1)
                    .ToList();
    }

    public double[] GetProbabilities(int[] historicalSequence, int lastN, int stateSize = 16)
    {
        if (historicalSequence.Length < 2)
            return Enumerable.Repeat(1.0 / stateSize, stateSize).ToArray();

        int size = Math.Max(historicalSequence.Max() + 1, stateSize);
        if (size <= 0) size = stateSize;

        // Build transition count matrix
        var counts = new int[size, size];
        for (int i = 0; i < historicalSequence.Length - 1; i++)
        {
            int prev = historicalSequence[i] - 1;
            int curr = historicalSequence[i + 1] - 1;
            if (prev >= 0 && prev < size && curr >= 0 && curr < size)
                counts[prev, curr]++;
        }

        // Build probability matrix
        var probs = new double[size, size];
        for (int i = 0; i < size; i++)
        {
            int rowSum = 0;
            for (int j = 0; j < size; j++)
                rowSum += counts[i, j];

            if (rowSum == 0)
            {
                for (int j = 0; j < size; j++)
                    probs[i, j] = 1.0 / size;
            }
            else
            {
                for (int j = 0; j < size; j++)
                    probs[i, j] = (double)counts[i, j] / rowSum;
            }
        }

        // Get recent balls and calculate weighted probabilities
        var recent = historicalSequence.TakeLast(Math.Min(lastN, historicalSequence.Length)).ToArray();
        var finalProb = new double[size];

        for (int i = 0; i < recent.Length; i++)
        {
            int state = recent[i] - 1;
            double weight = i < Weights.Length ? Weights[i] : Weights[^1];
            if (state >= 0 && state < size)
            {
                for (int j = 0; j < size; j++)
                    finalProb[j] += weight * probs[state, j];
            }
        }

        return finalProb;
    }
}
