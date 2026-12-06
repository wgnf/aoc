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
                .Select(GetFancyMicrowaveButtonFromString)
                .Append(new NoButton()),
        ];
    }

    public string SolvePart1()
    {
        var startButtons = _buttons
            .Where(b => b.WouldProvideNonZeroValueOnZeroInput())
            .ToList();

        var possibleCombinationsWithoutStartButtons = GenerateList.CombinationsWithRepetition(_buttons, 2);
        
        var possibleCombinations = new List<List<IFancyMicrowaveButton>>();
        foreach (var startButton in startButtons)
        {
            foreach (var combination in possibleCombinationsWithoutStartButtons)
            {
                var combinationWithStartButton = combination.Prepend(startButton);
                possibleCombinations.Add(combinationWithStartButton.ToList());
            }
        }

        var sum = possibleCombinations
            .Select(GetValueFromButtonCombination)
            .Distinct()
            .Sum();
            
        return sum.ToString();
    }

    public string SolvePart2()
    {
        return "!!!";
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

    private static int GetValueFromButtonCombination(List<IFancyMicrowaveButton> buttons)
    {
        return buttons.Aggregate(0, (current, button) => button.CalculateNewValue(current));
    }
}
