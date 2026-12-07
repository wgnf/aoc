namespace AdventOfCode.Common.Primitives.Grids;

public readonly record struct MatrixElement<T>(GridPosition GridPosition, T Value)
{
    public static MatrixElement<T> Empty { get; } = new();
}
