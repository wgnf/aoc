using AdventOfCode.Common;
using AdventOfCode.Common.Primitives.Cartesian;
using AdventOfCode.Common.Primitives.Graphs;
using AdventOfCode.Common.Utils;
using JetBrains.Annotations;

namespace AdventOfCode._2026._2026.Day7;

[UsedImplicitly]
[Puzzle(
    Day = 7,
    Title = "Lava Flows",
    ExpectedSampleResultPart1 = "10185,13797",
    ExpectedSampleResultPart2 = "???")]
internal sealed class Day7 : IPuzzleSolver
{
    private List<IShovelPositionInstruction> _instructions = [];

    private const string ShovelId = "SHOVEL";
    
    public void Init(IEnumerable<string> inputLines)
    {
        _instructions = GenerateInstructions([.. inputLines]);
    }

    public string SolvePart1()
    {
        var startInstruction = _instructions.Single(x => x.Id == ShovelId);
        var dependencyGraph = GenerateDependencyGraphFrom(startInstruction);
        var positions = SolveDependencyGraph(dependencyGraph);

        return positions.TryGetValue(ShovelId, out var shovelPosition) 
            ? shovelPosition.ToString() 
            : throw new InvalidOperationException("Could not find shovel");
    }

    public string SolvePart2()
    {
        return "!!!";
    }

    private static List<IShovelPositionInstruction> GenerateInstructions(List<string> inputLines)
    {
        return [.. inputLines.Select(GenerateInstruction)];
    }

    private static IShovelPositionInstruction GenerateInstruction(string line)
    {
        var split = line.SplitTrimRemoveEmpty(" ", 2);
        var id = split[0];
        var rest = split[1];

        if (rest.Contains("is at"))
        {
            return CreateFixedPositionInstruction(id, rest);
        }

        if (rest.Contains("from"))
        {
            return CreateFromPositionInstruction(id, rest);
        }

        if (rest.Contains("between"))
        {
            return CreateBetweenPositionInstruction(id, rest);
        }
        
        throw new InvalidOperationException($"Unknown instruction '{line}'");
    }

    private static FixedPositionInstruction CreateFixedPositionInstruction(string id, string rest)
    {
        var coordinateString = rest.SplitTrimRemoveEmpty(" ").Last();
        var coordinate = Coordinate.FromString(coordinateString);
        var instruction = new FixedPositionInstruction(id, coordinate);
        return instruction;
    }

    private static FromPositionInstruction CreateFromPositionInstruction(string id, string rest)
    {
        var split = rest.Split(" ");
        var vector = CartesianVector.FromString(split[1]);
        var toId = split[3];
        return new FromPositionInstruction(id, vector, toId);
    }

    private static BetweenPositionsInstruction CreateBetweenPositionInstruction(string id, string rest)
    {
        var split = rest.Split(" ");
        var fromId = split[2];
        var toId = split[4];
        return new BetweenPositionsInstruction(id, fromId, toId);
    }

    private Graph<ShovelPositionClue> GenerateDependencyGraphFrom(IShovelPositionInstruction startInstruction)
    {
        var graph = new Graph<ShovelPositionClue>();

        var queue = new Queue<IShovelPositionInstruction>();
        queue.Enqueue(startInstruction);

        while (queue.Count > 0)
        {
            var currentInstruction = queue.Dequeue();
            var currentClue = new ShovelPositionClue
            {
                Id = currentInstruction.Id,
            };
            
            var dependencies = currentInstruction.Dependencies;
            foreach (var dependency in dependencies)
            {
                var clueDependency = new ShovelPositionClue
                {
                    Id = dependency,
                };
                
                // always add edge, but don't always queue for next round
                if (!graph.Nodes.Contains(new Node<ShovelPositionClue>(clueDependency)))
                {
                    queue.Enqueue(_instructions.Single(x => x.Id == dependency));
                }

                var edge = Edge<ShovelPositionClue>.CreateDirected(currentClue, clueDependency);
                graph.AddEdge(edge);
            }
        }

        return graph;
    }

    private Dictionary<string, Coordinate> SolveDependencyGraph(Graph<ShovelPositionClue> dependencyGraph)
    {
        var knownPositions = new Dictionary<string, Coordinate>();

        while (true)
        {
            var leafNodes = dependencyGraph.GetLeafNodes().ToList();
            if (leafNodes.Count == 0)
            {
                break;
            }

            foreach (var node in leafNodes)
            {
                var instruction = _instructions.Single(x => x.Id == node.Value.Id);
                var coordinate = instruction.CalculatePosition(knownPositions);
                knownPositions[instruction.Id] = coordinate;
                
                dependencyGraph.RemoveNode(node);
            }
        }
        
        return knownPositions;
    }
    
    private class ShovelPositionClue : IEquatable<ShovelPositionClue>
    {
        public required string Id { get; init; }
        public Coordinate? CalculatedCoordinate { get; set; }
        
        public bool Equals(ShovelPositionClue? other)
        {
            if (other is null)
            {
                return false;
            }

            if (ReferenceEquals(this, other))
            {
                return true;
            }

            return Id == other.Id;
        }

        public override bool Equals(object? obj)
        {
            if (obj is null)
            {
                return false;
            }

            if (ReferenceEquals(this, obj))
            {
                return true;
            }

            if (obj.GetType() != GetType())
            {
                return false;
            }

            return Equals((ShovelPositionClue)obj);
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }

        public static bool operator ==(ShovelPositionClue? left, ShovelPositionClue? right)
        {
            return Equals(left, right);
        }

        public static bool operator !=(ShovelPositionClue? left, ShovelPositionClue? right)
        {
            return !Equals(left, right);
        }
    }
}
