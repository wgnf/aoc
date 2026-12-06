namespace AdventOfCode.Common.Utils;

public static class GenerateList
{
    public static List<List<T>> CombinationsWithRepetition<T>(List<T> inputs, int lengthPerList)
    {
        var distinctInputs = inputs.Distinct().ToList();
        var results = new List<List<T>>();

        Generate(
            distinctInputs,
            lengthPerList,
            [],
            results);
        return results;
    }

    private static void Generate<T>(List<T> inputs, int remainingLength, List<T> current, List<List<T>> results)
    {
        if (remainingLength == 0)
        {
            results.Add([.. current]);
            return;
        }

        foreach (var item in inputs)
        {
            current.Add(item);
            Generate(
                inputs,
                remainingLength - 1,
                current,
                results);
            current.RemoveAt(current.Count - 1);
        }
    }
}
