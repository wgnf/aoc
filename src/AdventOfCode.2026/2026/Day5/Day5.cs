using AdventOfCode.Common;
using AdventOfCode.Common.Utils;
using JetBrains.Annotations;

namespace AdventOfCode._2026._2026.Day5;

[UsedImplicitly]
[Puzzle(
    Day = 5,
    Title = "Rhythmic Factory",
    ExpectedSampleResultPart1 = "4268",
    ExpectedSampleResultPart2 = "35332647")]
internal sealed class Day5 : IPuzzleSolver
{
    private List<IFancyMicrowaveButton> _buttons = [];
    
    public void Init(IEnumerable<string> inputLines)
    {
        var firstAndOnlyLine = inputLines.First();
        
        _buttons =
        [
            .. firstAndOnlyLine
                .SplitTrimRemoveEmpty(' ')
                .Select(GetFancyMicrowaveButtonFromString),
        ];
    }

    public string SolvePart1()
    {
        // max 3 buttons => maxSteps = 3
        var sum = Solve(3, int.MaxValue);
        return sum.ToString();
    }

    public string SolvePart2()
    {
        // max 4 digits => maxValue = 9999
        var sum = Solve(int.MaxValue, 9999);
        return sum.ToString();
    }

    private static IFancyMicrowaveButton GetFancyMicrowaveButtonFromString(string button)
    {
        var buttonWithoutBrackets = button.Replace("[", "").Replace("]", "");
        if (buttonWithoutBrackets.Contains('*'))
        {
            var multiplyValue = int.Parse(buttonWithoutBrackets.Replace("*", ""));
            return new MultiplyByButton(multiplyValue);
        }

        if (buttonWithoutBrackets.Contains('/'))
        {
            var divideByValue = int.Parse(buttonWithoutBrackets.Replace("/", ""));
            return new DivideByButton(divideByValue);
        }

        if (buttonWithoutBrackets.Contains("->"))
        {
            var splitValues = buttonWithoutBrackets.SplitTrimRemoveEmpty("->");
            var fromValue = splitValues[0];
            var toValue = splitValues[1];
            return new ReplaceButton(fromValue, toValue);
        }

        if (buttonWithoutBrackets == "oct")
        {
            return new ConvertToOctalButton();
        }

        if (buttonWithoutBrackets == "bksp")
        {
            return new BackspaceButton();
        }

        var appendValue = int.Parse(buttonWithoutBrackets);
        return new AppendToButton(appendValue);
    }

    private long Solve(int maxSteps, int maxValue)
    {
        var visited = new HashSet<int> { 0 };
        var queue = new Queue<(int Value, int Steps)>();
        queue.Enqueue((0, 0));

        while (queue.Count > 0)
        {
            var (currentValue, currentSteps) = queue.Dequeue();
            if (currentSteps >= maxSteps)
            {
                continue;
            }

            foreach (var button in _buttons)
            {
                var nextValue = button.CalculateNewValue(currentValue);

                if (nextValue < 0 || nextValue > maxValue)
                {
                    continue;
                }

                if (visited.Add(nextValue))
                {
                    queue.Enqueue((nextValue, currentSteps + 1));
                }
            }
        }

        var sum = visited.Sum(x => (long) x);
        return sum;
    }
}
