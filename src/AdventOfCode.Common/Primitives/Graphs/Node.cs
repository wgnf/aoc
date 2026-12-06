namespace AdventOfCode.Common.Primitives.Graphs;

public readonly record struct Node<TElement>(TElement Value)
    where TElement : notnull;
