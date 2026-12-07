using AdventOfCode.Common.Primitives.Cartesian;

namespace AdventOfCode._2026._2026.Day7;

internal interface IShovelPositionInstruction
{
    public string Id { get; }
    
    public string[] Dependencies { get; }

    public Coordinate CalculatePosition(Dictionary<string, Coordinate> knownPositions);
}
