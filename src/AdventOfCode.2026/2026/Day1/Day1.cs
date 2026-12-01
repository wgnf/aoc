using AdventOfCode.Common;
using JetBrains.Annotations;

namespace AdventOfCode._2026._2026.Day1;

[UsedImplicitly]
[Puzzle(Day = 1, Title = "Dusty Shed", ExpectedSampleResultPart1 = "186276", ExpectedSampleResultPart2 = "193050")]
public sealed class Day1 : IPuzzleSolver
{
    private List<int> _ids = [];
    
    public void Init(IEnumerable<string> inputLines)
    {
        _ids.Clear();
        
        _ids = [.. inputLines.Select(int.Parse)];
    }

    public string SolvePart1()
    {
        var result = _ids
            .GroupBy(x => x)
            .OrderByDescending(group => group.Count())
            .Take(3)
            .Aggregate(1, (current, group) => current * group.Key);
        return result.ToString();
    }

    public string SolvePart2()
    {
        var result = _ids
            .GroupBy(x => x)
            .OrderBy(group => group.Count())
            .Take(3)
            .Aggregate(1, (current, group) => current * group.Key);
        return result.ToString();
    }
}
