using AdventOfCode.Common;
using AdventOfCode.Common.Primitives.Cartesian;
using AdventOfCode.Common.Primitives.Graphs;
using AdventOfCode.Common.Utils;
using JetBrains.Annotations;

namespace AdventOfCode._2026._2026.Day6;

[UsedImplicitly]
[Puzzle(
    Day = 6,
    Title = "Obscured Airfield",
    ExpectedSampleResultPart1 = "6",
    ExpectedSampleResultPart2 = "12,22")]
internal sealed class Day6 : IPuzzleSolver
{
    private Graph<string> _lightingMap = Graph<string>.Create();
    private SearchMetadata _searchMetadata = new();
    
    public void Init(IEnumerable<string> inputLines)
    {
        var inputLinesList = inputLines.ToList();
        
        GenerateGraph(inputLinesList);
        GenerateSearchMetadata(inputLinesList);
    }

    public string SolvePart1()
    {
        var geometricCenterNode = _lightingMap.GetGeometricCenter();
        return geometricCenterNode.Value;
    }

    public string SolvePart2()
    {
        var coordinateSystem = CartesianCoordinateSystem<string>.FromGraphAssumingEqualDistancesAndGridStructure(_lightingMap);
        var firstAnchor = _searchMetadata.AnchorCoordinates.First();
        
        var adjustmentsToMake = new Queue<Action>();
        
        // we start off in a way that we don't need to adjust
        adjustmentsToMake.Enqueue(() => { });
        adjustmentsToMake.Enqueue(coordinateSystem.RotateAllPointsBy90DegreesClockwise);
        adjustmentsToMake.Enqueue(coordinateSystem.RotateAllPointsBy90DegreesClockwise);
        adjustmentsToMake.Enqueue(coordinateSystem.RotateAllPointsBy90DegreesClockwise);
        
        adjustmentsToMake.Enqueue(coordinateSystem.FlipAllPointsHorizontally);
        adjustmentsToMake.Enqueue(coordinateSystem.RotateAllPointsBy90DegreesClockwise);
        adjustmentsToMake.Enqueue(coordinateSystem.RotateAllPointsBy90DegreesClockwise);
        adjustmentsToMake.Enqueue(coordinateSystem.RotateAllPointsBy90DegreesClockwise);
        
        while (adjustmentsToMake.Count > 0)
        {
            var adjustment = adjustmentsToMake.Dequeue();
            adjustment.Invoke();
            
            var currentPositionOfFirstAnchor = coordinateSystem.GetPositionOf(firstAnchor.Key);
            var diffToActualAnchorPosition = firstAnchor.Value - currentPositionOfFirstAnchor;
            
            coordinateSystem.ShiftAllPointsBy(diffToActualAnchorPosition);

            if (!IsProperlyAligned(coordinateSystem))
            {
                continue;
            }

            // WE FOUND IT!
            var positionOfSearchId = coordinateSystem.GetPositionOf(_searchMetadata.SearchId);
            return positionOfSearchId.ToString();
        }

        throw new InvalidOperationException("DID NOT FIND IT?!");
    }
    
    private void GenerateGraph(List<string> inputLines)
    {
        var edgeDefinitionLines = inputLines
            .TakeWhile(line => line != "---")
            .ToList();
        var allEdges = new List<Edge<string>>();
        foreach (var line in edgeDefinitionLines)
        {
            var edges = GetEdgesFromLine(line);
            allEdges.AddRange(edges);
        }
        
        _lightingMap = Graph<string>.Create(allEdges);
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

    private void GenerateSearchMetadata(List<string> inputLines)
    {
        _searchMetadata = new SearchMetadata();
        
        var searchMetadataLines = inputLines
            .SkipWhile(line => line != "---")
            // do not include division-line
            .Skip(1)
            .ToList();
        
        foreach (var line in searchMetadataLines)
        {
            if (line.StartsWith("a:"))
            {
                GetAnchorPosition(line.Replace("a:", ""));
            }

            if (line.StartsWith("s:"))
            {
                GetSearchId(line.Replace("s:", ""));
            }
        }
    }

    private void GetAnchorPosition(string line)
    {
        var splitLine = line.SplitTrimRemoveEmpty("=");
        var id = splitLine[0];
        var position = Coordinate.FromString(splitLine[1]);
        _searchMetadata.AnchorCoordinates.Add(id, position);
    }

    private void GetSearchId(string line)
    {
        _searchMetadata.SearchId = line;
    }

    private bool IsProperlyAligned(CartesianCoordinateSystem<string> coordinateSystem)
    {
        foreach (var anchor in _searchMetadata.AnchorCoordinates)
        {
            var anchorPosition = coordinateSystem.GetPositionOf(anchor.Key);
            if (anchorPosition != anchor.Value)
            {
                return false;
            }
        }

        return true;
    }

    private class SearchMetadata
    {
        public Dictionary<string, Coordinate> AnchorCoordinates { get; } = [];
        
        public string SearchId { get; set; } = string.Empty;
    }
}
