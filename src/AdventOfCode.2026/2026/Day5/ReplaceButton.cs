namespace AdventOfCode._2026._2026.Day5;

internal sealed record ReplaceButton(string From, string To) : IFancyMicrowaveButton
{
    public bool WouldProvideNonZeroValueOnZeroInput()
    {
        return From == "0" && To != "0";
    }

    public int CalculateNewValue(int currentValue)
    {
        var currentValueText = currentValue.ToString();
        var newValueText = currentValueText.Replace(From, To);
        var newValue = int.Parse(newValueText);
        return newValue;
    }
}
