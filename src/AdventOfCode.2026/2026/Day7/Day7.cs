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
    private const string QuantumUncertaintyId = "X";
    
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
        var startInstruction = _instructions.SingleOrDefault(x => x.Id == QuantumUncertaintyId);
        if (startInstruction == null)
        {
            return "???";
        }
        
        var dependencyGraph = GenerateDependencyGraphFrom(startInstruction);
        var positions = SolveDependencyGraph(dependencyGraph);

        return positions.TryGetValue(QuantumUncertaintyId, out var shovelPosition)
            ? shovelPosition.ToString()
            : "???";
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
        var coordinateString = rest.SplitTrimRemoveEmpty(" ")[^1];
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

    private Graph<string> GenerateDependencyGraphFrom(IShovelPositionInstruction startInstruction)
    {
        var graph = new Graph<string>();

        var queue = new Queue<IShovelPositionInstruction>();
        queue.Enqueue(startInstruction);

        while (queue.Count > 0)
        {
            var currentInstruction = queue.Dequeue();
            var currentInstructionId = currentInstruction.Id;
            
            var dependencies = currentInstruction.Dependencies;
            foreach (var dependency in dependencies)
            {
                // always add edge, but don't always queue for next round
                if (!graph.Nodes.Contains(new Node<string>(dependency)))
                {
                    queue.Enqueue(_instructions.Single(x => x.Id == dependency));
                }

                var edge = Edge<string>.CreateDirected(currentInstructionId, dependency);
                graph.AddEdge(edge);
            }
        }

        return graph;
    }

    private Dictionary<string, Coordinate> SolveDependencyGraph(Graph<string> dependencyGraph)
    {
        var knownPositions = new Dictionary<string, Coordinate>();

        while (true)
        {
            var sinkNodes = dependencyGraph.GetSinkNodesInDirectedGraph().ToList();
            if (sinkNodes.Count == 0)
            {
                break;
            }

            foreach (var node in sinkNodes)
            {
                var instruction = _instructions.Single(x => x.Id == node.Value);
                var coordinate = instruction.CalculatePosition(knownPositions);
                knownPositions[instruction.Id] = coordinate;
                
                dependencyGraph.RemoveNode(node);
            }
        }
        
        return knownPositions;
    }
}
