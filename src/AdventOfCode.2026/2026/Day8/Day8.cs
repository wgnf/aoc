using System.Text;
using AdventOfCode.Common;
using AdventOfCode.Common.Utils;
using JetBrains.Annotations;

namespace AdventOfCode._2026._2026.Day8;

[UsedImplicitly]
[Puzzle(
    Day = 8,
    Title = "Word Pass",
    ExpectedSampleResultPart1 = "dceacbed",
    ExpectedSampleResultPart2 = "edebcaac")]
internal sealed class Day8 : IPuzzleSolver
{
    private string _seed = string.Empty;
    private int _passwordStart;
    private int _passwordLength;
    
    public void Init(IEnumerable<string> inputLines)
    {
        var input = inputLines.ToList();
        
        _seed = input[0].SplitTrimRemoveEmpty(" ")[^1];
        _passwordStart = int.Parse(input[1].SplitTrimRemoveEmpty(" ")[^1]);
        _passwordLength = int.Parse(input[2].SplitTrimRemoveEmpty(" ")[^1]);
    }

    public string SolvePart1()
    {
        var password = SolvePassword(_seed, _passwordStart, _passwordLength);
        return password;
    }

    public string SolvePart2()
    {
        var passwordStart = _passwordStart + 100000000000000;
        var password = SolvePassword(_seed, passwordStart, _passwordLength);
        return password;
    }

    private static string SolvePassword(string seed, long passwordStart, int passwordLength)
    {
        var extendedSeedBuilder = new StringBuilder(seed);
        var targetLength = passwordLength + passwordStart;

        var currentStep = 0;
        
        while (extendedSeedBuilder.Length < targetLength)
        {
            var pickIndex = currentStep;
            var pickLength = currentStep + 1;

            var pick = new char[pickLength];
            extendedSeedBuilder.CopyTo(pickIndex, pick, 0, pickLength);

            for (var i = pick.Length - 1; i >= 0; i--)
            {
                extendedSeedBuilder.Append(pick[i]);
            }
            
            currentStep++;
        }
        
        var password = extendedSeedBuilder.ToString().Substring(passwordStart - 1, passwordLength);
        return password;
    }
}
