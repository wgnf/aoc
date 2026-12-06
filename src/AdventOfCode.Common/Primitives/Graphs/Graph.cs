namespace AdventOfCode.Common.Primitives.Graphs;

public sealed class Graph<TElement>
    where TElement : notnull
{
    // maybe useful later...
    // ReSharper disable CollectionNeverQueried.Local
    private readonly HashSet<Edge<TElement>> _edges = [];
    private readonly HashSet<Node<TElement>> _nodes = [];
    // ReSharper restore CollectionNeverQueried.Local
    
    private readonly Dictionary<TElement, HashSet<TElement>> _neighbors = new();

    public static Graph<TElement> Create(params IEnumerable<Edge<TElement>> edges)
    {
        var graph = new Graph<TElement>();
        graph.AddEdges(edges);
        return graph;
    }

    public void AddEdge(Edge<TElement> edge)
    {
        var fromNode = new Node<TElement>(edge.From);
        var toNode = new Node<TElement>(edge.To);

        _nodes.Add(fromNode);
        _nodes.Add(toNode);

        switch (edge.Type)
        {
            case EdgeType.Directed:
            {
                AddDirectedEdge(edge);
                break;
            }
            case EdgeType.Undirected:
            {
                AddUndirectedEdge(edge);
                break;
            }
            default:
            {
                throw new ArgumentException($"Unknown edge type '{edge.Type}'!", nameof(edge));
            }
        }
    }

    public void AddEdges(params IEnumerable<Edge<TElement>> edges)
    {
        foreach (var edge in edges)
        {
            AddEdge(edge);
        }
    }

    public Node<TElement> GetGeometricCenter()
    {
        var centerElement = _neighbors
            .Keys
            .OrderBy(GetEccentricity)
            .First();

        return new Node<TElement>(centerElement);
    }

    private void AddDirectedEdge(Edge<TElement> edge)
    {
        _edges.Add(edge);
        
        AddNeighbor(edge.From, edge.To);
    }

    private void AddUndirectedEdge(Edge<TElement> edge)
    {
        _edges.Add(edge);
        
        AddNeighbor(edge.From, edge.To);
        AddNeighbor(edge.To, edge.From);
    }

    private void AddNeighbor(TElement source, TElement target)
    {
        if (!_neighbors.TryGetValue(source, out var sourceNeighbors))
        {
            sourceNeighbors = [];
            _neighbors[source] = sourceNeighbors;
        }

        sourceNeighbors.Add(target);
    }

    /// <summary>
    ///     Calculates the eccentricity of the specified node in a connected graph.
    /// </summary>
    /// <remarks>
    ///     The eccentricity of a vertex is the greatest shortest-path distance from that vertex
    ///     to any other vertex in the graph (i.e., the "worst-case" distance to reach the farthest node).
    ///     Nodes with the minimum eccentricity form the graph's center (radius).
    ///     Returns <see cref="int.MaxValue"/> if the graph is disconnected.
    ///     <para>
    ///         See: <see href="https://en.wikipedia.org/wiki/Distance_(graph_theory)">Wikipedia – Distance (graph theory)</see>
    ///         and <see href="https://mathworld.wolfram.com/GraphEccentricity.html">Wolfram MathWorld – Graph Eccentricity</see>.
    ///     </para>
    /// </remarks>
    private int GetEccentricity(TElement startElement)
    {
        var distances = new Dictionary<TElement, int>
        {
            [startElement] = 0,
        };
        var queue = new Queue<TElement>();
        queue.Enqueue(startElement);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            var nextDistance = distances[current] + 1;

            var neighborsOfCurrent = _neighbors[current];
            foreach (var neighbor in neighborsOfCurrent)
            {
                if (distances.TryAdd(neighbor, nextDistance))
                {
                    queue.Enqueue(neighbor);
                }
            }
        }
        
        // if the graph is not connected, the distance is infinite
        return distances.Count == _neighbors.Count
            ? distances.Values.Max()
            : int.MaxValue;
    }
}
