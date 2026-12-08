using AdventOfCode.Common.Primitives.Cartesian;

namespace AdventOfCode._2026._2026.Day7;

internal sealed class BetweenPositionsInstruction : IShovelPositionInstruction
{
    private readonly string _fromId;
    private readonly string _toId;

    public BetweenPositionsInstruction(string id, string fromId, string toId)
    {
        _fromId = fromId;
        _toId = toId;
        Id = id;
        Dependencies = [fromId, toId];
    }
    
    public string Id { get; }
    public string[] Dependencies { get; }
    
    public Coordinate CalculatePosition(Dictionary<string, Coordinate> knownPositions)
    {
        if (!knownPositions.TryGetValue(_fromId, out var fromPosition))
        {
            throw new InvalidOperationException($"'{_fromId}' doesn't exist");
        }
        
        if (!knownPositions.TryGetValue(_toId, out var toPosition))
        {
            throw new InvalidOperationException($"'{_toId}' doesn't exist");
        }
        
        var vector = fromPosition.VectorTo(toPosition);
        var distance = vector.Length;
        var targetDistance = distance / 2;
        var normalizedVector = vector.Normalize();
        var targetVector = (normalizedVector * targetDistance).ToGridVector();
        var targetPosition = fromPosition + targetVector;
        return targetPosition;
    }
}
