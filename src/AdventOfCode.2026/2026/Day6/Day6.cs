using AdventOfCode.Common;
using AdventOfCode.Common.Primitives.Graphs;
using AdventOfCode.Common.Utils;
using JetBrains.Annotations;

namespace AdventOfCode._2026._2026.Day6;

[UsedImplicitly]
[Puzzle(
    Day = 6,
    Title = "Obscured Airfield",
    ExpectedSampleResultPart1 = "6",
    ExpectedSampleResultPart2 = "???")]
internal sealed class Day6 : IPuzzleSolver
{
    private Graph<string> _lightingMap = Graph<string>.Create();
    
    public void Init(IEnumerable<string> inputLines)
    {
        var allEdges = new List<Edge<string>>();
        foreach (var line in inputLines)
        {
            var edges = GetEdgesFromLine(line);
            allEdges.AddRange(edges);
        }
        
        _lightingMap = Graph<string>.Create(allEdges);
    }

    public string SolvePart1()
    {
        var geometricCenterNode = _lightingMap.GetGeometricCenter();
        return geometricCenterNode.Value;
    }

    public string SolvePart2()
    {
        return "!!!";
    }

    private static IEnumerable<Edge<string>> GetEdgesFromLine(string line)
    {
        var splitLine = line.SplitTrimRemoveEmpty("-");
        var source = splitLine[0];
        var targets = splitLine[1].SplitTrimRemoveEmpty(",");

        foreach (var target in targets)
        {
            yield return Edge<string>.CreateUndirected(source, target);
        }
    }
}
