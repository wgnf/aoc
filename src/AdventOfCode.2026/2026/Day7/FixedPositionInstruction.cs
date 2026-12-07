using AdventOfCode.Common.Primitives.Cartesian;

namespace AdventOfCode._2026._2026.Day7;

internal sealed class FixedPositionInstruction : IShovelPositionInstruction
{
    private readonly Coordinate _fixedPosition;

    public FixedPositionInstruction(string id, Coordinate fixedPosition)
    {
        _fixedPosition = fixedPosition;
        Id = id;
    }
    
    public string Id { get; }

    // none
    public string[] Dependencies { get; } = [];
    
    public Coordinate CalculatePosition(Dictionary<string, Coordinate> knownPositions)
    {
        return _fixedPosition;
    }
}
