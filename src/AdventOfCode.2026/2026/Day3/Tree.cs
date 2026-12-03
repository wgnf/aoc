namespace AdventOfCode._2026._2026.Day3;

internal readonly record struct Tree() : IMapElement
{
    public string Id { get; } = Guid.NewGuid().ToString();
}
