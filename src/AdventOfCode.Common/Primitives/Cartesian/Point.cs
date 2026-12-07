namespace AdventOfCode.Common.Primitives.Cartesian;

public readonly record struct Point<T>(Coordinate Position, T Value)
    where T : notnull;
