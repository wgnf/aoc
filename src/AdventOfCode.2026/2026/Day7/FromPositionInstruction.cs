using AdventOfCode.Common.Primitives.Cartesian;

namespace AdventOfCode._2026._2026.Day7;

internal sealed class FromPositionInstruction : IShovelPositionInstruction
{
    private readonly CartesianVector _vector;
    private readonly string _fromId;

    public FromPositionInstruction(string id, CartesianVector vector, string fromId)
    {
        _vector = vector;
        _fromId = fromId;
        Id = id;
        Dependencies = [fromId];
    }
    
    public string Id { get; }
    public string[] Dependencies { get; }
    
    public Coordinate CalculatePosition(Dictionary<string, Coordinate> knownPositions)
    {
        if (!knownPositions.TryGetValue(_fromId, out var fromPosition))
        {
            throw new InvalidOperationException($"'{_fromId}' doesn't exist");
        }

        var position = fromPosition + _vector;
        return position;
    }
}
