using AdventOfCode.Common;
using AdventOfCode.Common.Primitives;
using AdventOfCode.Common.Primitives.Grids;
using JetBrains.Annotations;

namespace AdventOfCode._2026._2026.Day3;

[UsedImplicitly]
[Puzzle(Day = 3,
    Title = "Foggy Forest",
    ExpectedSampleResultPart1 = "1",
    ExpectedSampleResultPart2 = "5")]
internal sealed class Day3 : IPuzzleSolver
{
    private Matrix<IMapElement> _map = Matrix<IMapElement>.Empty;

    public void Init(IEnumerable<string> inputLines)
    {
        _map = Matrix<IMapElement>.FromInputLines(
            inputLines,
            c =>
            {
                return c switch
                {
                    '.' => new Ground(),
                    '#' => new Tree(),
                    _ => throw new InvalidOperationException($"Unknown map element '{c}'"),
                };
            });
    }

    public string SolvePart1()
    {
        var (_, axisAlignedSquares) = GetNumberOfSquares();
        return axisAlignedSquares.ToString();
    }

    public string SolvePart2()
    {
        var (allSquares, _) = GetNumberOfSquares();
        return allSquares.ToString();
    }

    private (int AllSquares, int AxisAlignedSquares) GetNumberOfSquares()
    {
        var allSquares = 0;
        var axisAlignedSquares = 0;
        var allTreeElements = _map.AsEnumerable<Tree>().ToList();

        foreach (var firstTree in allTreeElements)
        {
            foreach (var secondTree in allTreeElements)
            {
                if (firstTree == secondTree)
                {
                    continue;
                }

                var position1 = firstTree.GridPosition;
                var position2 = secondTree.GridPosition;
                
                var edge = position2 - position1;
                var normal = edge.Rotate90CounterClockwise();
                
                var potentialPosition3 = position2 + normal;
                var potentialPosition4 = position1 + normal;

                var hasPosition3 = _map.TryGetElementAt<Tree>(potentialPosition3, out _);
                var hasPosition4 = _map.TryGetElementAt<Tree>(potentialPosition4, out _);

                if (!hasPosition3 || !hasPosition4)
                {
                    continue;
                }

                allSquares++;
                
                if (edge.IsAxisAligned)
                {
                    axisAlignedSquares++;
                }
            }
        }

        // each square has 4 edges (first -> second), so each valid square is counted 4 times
        return (allSquares / 4, axisAlignedSquares / 4);
    }
}
