namespace AdventOfCode.Common.Primitives.Graphs;

public readonly record struct Node<T>(T Value)
    where T : notnull;
