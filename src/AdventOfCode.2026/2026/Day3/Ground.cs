using AdventOfCode.Common.Primitives;

namespace AdventOfCode._2026._2026.Day3;

internal readonly record struct Ground() : IMapElement
{
    public string Id { get; } = Guid.NewGuid().ToString();
}
