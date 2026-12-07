namespace AdventOfCode.Common.Primitives.Graphs;

public readonly record struct Edge<T>(T From, T To, EdgeType Type)
    where T : notnull
{
    public static Edge<T> CreateDirected(T from, T to)
    {
        return new Edge<T>(from, to, EdgeType.Directed);
    }

    public static Edge<T> CreateUndirected(T from, T to)
    {
        return new Edge<T>(from, to, EdgeType.Undirected);
    }
}
