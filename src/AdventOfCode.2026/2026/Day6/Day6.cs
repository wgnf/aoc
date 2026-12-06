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
    /*
     * search metadata for part 2:
     *
       example:
       ---
       a:1=11,20
       a:2=10,22
       a:3=12,20
       s:7
       
       input:
       ---
       a:1=47,30
       a:2=29,59
       a:3=56,35
       s:2026
     */
    
    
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
        return "!!!";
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

    private class SearchMetadata
    {
        public Dictionary<string, Coordinate> AnchorCoordinates { get; } = [];
        
        public string SearchId { get; set; } = string.Empty;
    }
}
