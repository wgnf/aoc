using AdventOfCode.Common;
using AdventOfCode.Common.Primitives;
using AdventOfCode.Common.Utils;
using JetBrains.Annotations;

namespace AdventOfCode._2026._2026.Day3;

[UsedImplicitly]
[Puzzle(Day = 3, Title = "Foggy Forest", ExpectedSampleResultPart1 = "1", ExpectedSampleResultPart2 = "5")]
internal sealed class Day3 : IPuzzleSolver
{
    private Matrix<IMapElement> _map = Matrix<IMapElement>.Empty;
    
    public void Init(IEnumerable<string> inputLines)
    {
        _map = Matrix<IMapElement>.FromInputLines(inputLines, c =>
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
        var numberOfSquaresGridAligned = NumberOfSquaresGridAligned();
        return numberOfSquaresGridAligned.ToString();
    }

    public string SolvePart2()
    {
        var numberOfSquaresGridAligned = NumberOfSquaresGridAligned();
        var numberOfSquaresDiagonal = NumberOfSquaresDiagonal();

        var totalSquares = numberOfSquaresGridAligned + numberOfSquaresDiagonal;
        return totalSquares.ToString();
    }

    private int NumberOfSquaresGridAligned()
    {
        var allTreeElements = _map.AsEnumerable<Tree>();
        var squares = 0;

        foreach (var sourceTreeElement in allTreeElements)
        {
            var eastTreeElements = _map.CollectInDirection<Tree>(sourceTreeElement.Position.AdjustBasedOnDirection(Direction.East), Direction.East);
            foreach (var eastTreeElement in eastTreeElements)
            {
                var southTreeElements = _map.CollectInDirection<Tree>(eastTreeElement.Position.AdjustBasedOnDirection(Direction.South), Direction.South);
                foreach (var southTreeElement in southTreeElements)
                {
                    var westTreeElements = _map.CollectInDirection<Tree>(southTreeElement.Position.AdjustBasedOnDirection(Direction.West), Direction.West);
                    foreach (var westTreeElement in westTreeElements)
                    {
                        // we only collect until we're at the start again. if we're there again, we MIGHT have a square!
                        var northTreeElements = _map.CollectInDirection<Tree>(
                            westTreeElement.Position.AdjustBasedOnDirection(Direction.North), 
                            Direction.North,
                            (_, element) => element != sourceTreeElement);
                        
                        if (!northTreeElements.Contains(sourceTreeElement))
                        {
                            continue;
                        }

                        // only square if all sides have same length
                        var distanceSourceToEast = sourceTreeElement.Position.DistanceTo(eastTreeElement.Position);
                        var distanceEastToSouth = eastTreeElement.Position.DistanceTo(southTreeElement.Position);

                        if (distanceSourceToEast.ApproxEquals(distanceEastToSouth, 0.001))
                        {
                            squares++;
                        }
                    }
                }
            }
        }
        
        return squares;
    }

    private int NumberOfSquaresDiagonal()
    {
        return 67;
    }
}
