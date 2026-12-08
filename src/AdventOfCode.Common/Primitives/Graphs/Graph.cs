namespace AdventOfCode.Common.Primitives.Graphs;

public sealed class Graph<T>
    where T : notnull
{
    private readonly HashSet<Edge<T>> _edges = [];
    private readonly HashSet<Node<T>> _nodes = [];
    
    private readonly Dictionary<T, HashSet<T>> _neighbors = new();

    public static Graph<T> Create(params IEnumerable<Edge<T>> edges)
    {
        var graph = new Graph<T>();
        graph.AddEdges(edges);
        return graph;
    }
    
    public IReadOnlySet<Node<T>> Nodes => _nodes;
    
    public IReadOnlySet<Edge<T>> Edges => _edges;

    public void AddEdge(Edge<T> edge)
    {
        var fromNode = new Node<T>(edge.From);
        var toNode = new Node<T>(edge.To);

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

    public void AddEdges(params IEnumerable<Edge<T>> edges)
    {
        foreach (var edge in edges)
        {
            AddEdge(edge);
        }
    }

    public bool RemoveNode(Node<T> node)
    {
        var value = node.Value;

        var wasRemoved = _nodes.Remove(node);
        if (!wasRemoved)
        {
            return false;
        }

        _neighbors.Remove(value);

        foreach (var neighborSet in _neighbors.Values)
        {
            neighborSet.Remove(value);
        }

        _edges.RemoveWhere(edge =>
            EqualityComparer<T>.Default.Equals(edge.From, value) ||
            EqualityComparer<T>.Default.Equals(edge.To, value));
        return wasRemoved;
    }

    public Node<T> GetGeometricCenter()
    {
        var centerElement = _neighbors
            .Keys
            .OrderBy(GetEccentricity)
            .First();

        return new Node<T>(centerElement);
    }

    public IEnumerable<Node<T>> GetNeighborsOf(Node<T> node)
    {
        if (!_neighbors.TryGetValue(node.Value, out var neighbors))
        {
            throw new ArgumentException($"Node '{node.Value}' is unknown!", nameof(node));
        }
        
        var neighborNodes =  neighbors
            .Select(value => new Node<T>(value))
            .ToList();
        return neighborNodes;
    }

    public IEnumerable<Node<T>> GetSinkNodesInDirectedGraph()
    {
        var nodesWithoutOutgoingEdges = _nodes
            .Where(node => !GetOutgoingEdgesOf(node).Any())
            .ToList();
        return nodesWithoutOutgoingEdges;
    }
    
    public IEnumerable<Edge<T>> GetOutgoingEdgesOf(Node<T> node)
    {
        // assuming directed graph
        var outgoingEdges = _edges
            .Where(edge => EqualityComparer<T>.Default.Equals(edge.From, node.Value))
            .ToList();
        return outgoingEdges;
    }

    public IEnumerable<Edge<T>> GetIncomingEdgesOf(Node<T> node)
    {
        // assuming directed graph
        var incomingEdges = _edges
            .Where(edge => EqualityComparer<T>.Default.Equals(edge.To, node.Value))
            .ToList();
        return incomingEdges;
    }

    private void AddDirectedEdge(Edge<T> edge)
    {
        _edges.Add(edge);
        
        AddNeighbor(edge.From, edge.To);
    }

    private void AddUndirectedEdge(Edge<T> edge)
    {
        _edges.Add(edge);
        
        AddNeighbor(edge.From, edge.To);
        AddNeighbor(edge.To, edge.From);
    }

    private void AddNeighbor(T source, T target)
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
    private int GetEccentricity(T startElement)
    {
        var distances = new Dictionary<T, int>
        {
            [startElement] = 0,
        };
        var queue = new Queue<T>();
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
