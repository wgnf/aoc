using AdventOfCode.Common;
using JetBrains.Annotations;

namespace AdventOfCode._2026._2026.Day2;

[UsedImplicitly]
[Puzzle(Day = 2, Title = "Fulminating Farmland", ExpectedSampleResultPart1 = "16", ExpectedSampleResultPart2 = "32")]
internal sealed class Day2 : IPuzzleSolver
{
    private string _program = "";

    private const string Waypoints = "roygbv";

    public void Init(IEnumerable<string> inputLines)
    {
        _program = inputLines.First();
    }

    public string SolvePart1()
    {
        var distanceTraveled = 0;
        
        var currentWaypoints = RestockWaypoints(string.Empty, Waypoints);
        foreach (var programStep in _program)
        {
            var distance = CalculateDistance(programStep, currentWaypoints);
            distanceTraveled += distance;
            currentWaypoints = currentWaypoints[distance..];
            
            currentWaypoints = RestockWaypoints(currentWaypoints, Waypoints);
        }
        
        return distanceTraveled.ToString();
    }

    public string SolvePart2()
    {
        var distanceTraveled = 0;
        
        var currentWaypoints = RestockWaypoints(string.Empty, Waypoints);
        var localProgramSteps = _program;
        while (localProgramSteps.Length != 0)
        {
            var maxDistanceThing = localProgramSteps
                .GroupBy(programStep => programStep)
                .Select(grouping => 
                    new
                    {
                        ProgramStep = grouping.Key, 
                        Distance = CalculateDistance(grouping.Key, currentWaypoints),
                    })
                .MaxBy(x => x.Distance);
            if (maxDistanceThing == null)
            {
                break;
            }
            
            distanceTraveled += maxDistanceThing.Distance;
            var firstStepToRemove = localProgramSteps.IndexOf(maxDistanceThing.ProgramStep);
            localProgramSteps = localProgramSteps.Remove(firstStepToRemove, 1);
            
            currentWaypoints = currentWaypoints[maxDistanceThing.Distance..];
            currentWaypoints = RestockWaypoints(currentWaypoints, Waypoints);
        }
        
        return distanceTraveled.ToString();
    }

    private static int CalculateDistance(char programStep, string currentWaypoints)
    {
        // skip first, to not consider itself
        var nextWaypointIndex = currentWaypoints[1..].IndexOf(programStep);
        var distance = nextWaypointIndex + 1;
        return distance;
    }

    private static string RestockWaypoints(string currentWaypoints, string waypointsToRestock)
    {
        if (currentWaypoints.Length <= waypointsToRestock.Length)
        {
            currentWaypoints += waypointsToRestock + waypointsToRestock;
        }
        
        return currentWaypoints;
    }
    
    
}
