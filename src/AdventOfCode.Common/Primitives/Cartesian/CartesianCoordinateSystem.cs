using AdventOfCode.Common.Primitives.Graphs;

namespace AdventOfCode.Common.Primitives.Cartesian;

public sealed class CartesianCoordinateSystem<T>
    where T : notnull
{
    private readonly List<Point<T>> _points = [];
    
    public static CartesianCoordinateSystem<T> Empty { get; } = new();

    public static CartesianCoordinateSystem<T> FromPoints(IEnumerable<Point<T>> points)
    {
        var coordinateSystem = new CartesianCoordinateSystem<T>();
        coordinateSystem.InsertRange(points);
        return coordinateSystem;
    }

    public static CartesianCoordinateSystem<T> FromGraphAssumingEqualDistancesAndGridStructure(Graph<T> graph)
    {
        // start at a random first node
        var start = graph.Nodes.FirstOrDefault();
        if (start == default)
        {
            throw new ArgumentException("Graph seems empty", nameof(graph));
        }

        var points = GeneratePointsStartingAtAssumingEqualDistancesAndGridStructure(start, graph);
        var coordinateSystem = FromPoints(points);
        return coordinateSystem;
    }

    public void Insert(Point<T> point)
    {
        _points.Add(point);
    }

    public void InsertRange(IEnumerable<Point<T>> points)
    {
        _points.AddRange(points);
    }

    public Coordinate GetPositionOf(T element)
    {
        var point = _points.FirstOrDefault(p => p.Value.Equals(element));
        return point == default 
            ? throw new ArgumentException("Point was not found", nameof(element)) 
            : point.Position;
    }

    public IEnumerable<T> GetElementsAt(Coordinate position)
    {
        var elementsAtPosition = _points
            .Where(point => point.Position == position)
            .Select(point => point.Value)
            .ToList();
        return elementsAtPosition;
    }

    public void ShiftAllPointsBy(CartesianVector vector)
    {
        ReplacePoints(original 
            => original with { Position = original.Position + vector });
    }

    public void RotateAllPointsBy90DegreesClockwise()
    {
        ReplacePoints(original
            => original with {Position = original.Position.Rotate90Clockwise()});
    }

    public void FlipAllPointsHorizontally()
    {
        ReplacePoints(original =>
            original with {Position = original.Position.FlipHorizontally()});
    }

    private void ReplacePoints(Func<Point<T>, Point<T>> transformation)
    {
        var newPoints = new List<Point<T>>(_points.Count);
        foreach (var currentPoint in _points)
        {
            var newPoint = transformation.Invoke(currentPoint);
            newPoints.Add(newPoint);
        }
        
        _points.Clear();
        _points.AddRange(newPoints);
    }
    
    private static ICollection<Point<T>> GeneratePointsStartingAtAssumingEqualDistancesAndGridStructure(Node<T> start, Graph<T> graph)
    {
        var startingPosition = Coordinate.FromXY(0, 0);
        var points = new Dictionary<T, Point<T>>
        {
            [start.Value] = new(startingPosition, start.Value),
        };
        var occupiedPositions = new HashSet<Coordinate> { startingPosition };

        var directions = new List<CartesianVector>
        {
            CartesianVector.Right,
            CartesianVector.Down,
            CartesianVector.Left,
            CartesianVector.Up,
        };
        
        var queue = new Queue<(Coordinate, Node<T>)>();
        queue.Enqueue((startingPosition, start));

        while (queue.Count > 0)
        {
            var (currentPosition, currentNode) = queue.Dequeue();
            
            var neighbors = graph.GetNeighborsOf(currentNode);
            
            foreach (var neighbor in neighbors)
            {
                if (points.ContainsKey(neighbor.Value))
                {
                    continue;
                }
                
                var alreadyPlacedNeighborPositions = graph
                    .GetNeighborsOf(neighbor)
                    .Where(n => points.ContainsKey(n.Value))
                    .Select(n => points[n.Value].Position)
                    .ToList();
                var freeCandidates = directions
                    .Select(direction => currentPosition + direction)
                    .Where(position => !occupiedPositions.Contains(position));
                
                // candidate must be orthogonal to ALL already placed neighbors of neighbor (orthogonal: Manhattan-Length == 1)
                var nextPosition = freeCandidates
                    .FirstOrDefault(candidate =>
                        alreadyPlacedNeighborPositions.All(placedPosition =>
                            candidate.VectorTo(placedPosition).ManhattanLength == 1));
                
                if (nextPosition == default)
                {
                    nextPosition = directions
                        .Select(dir => currentPosition + dir)
                        .FirstOrDefault(pos => !occupiedPositions.Contains(pos));
                }
                
                if (nextPosition == default)
                {
                    throw new InvalidOperationException($"No free position found for node {neighbor.Value}");
                }
                
                var newPoint = new Point<T>(nextPosition, neighbor.Value);
                points.Add(neighbor.Value, newPoint);
                occupiedPositions.Add(nextPosition);
                queue.Enqueue((nextPosition, neighbor));
            }
        }

        return points.Values.Count == graph.Nodes.Count
            ? points.Values
            : throw new InvalidOperationException($"Input was {graph.Nodes.Count} nodes, but we generated {points.Values.Count} points");
    }
}
