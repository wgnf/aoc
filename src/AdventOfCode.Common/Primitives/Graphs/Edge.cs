namespace AdventOfCode.Common.Primitives.Graphs;

public readonly record struct Edge<TElement>(TElement From, TElement To, EdgeType Type)
    where TElement : notnull
{
    public static Edge<TElement> CreateDirected(TElement from, TElement to)
    {
        return new Edge<TElement>(from, to, EdgeType.Directed);
    }

    public static Edge<TElement> CreateUndirected(TElement from, TElement to)
    {
        return new Edge<TElement>(from, to, EdgeType.Undirected);
    }
}
