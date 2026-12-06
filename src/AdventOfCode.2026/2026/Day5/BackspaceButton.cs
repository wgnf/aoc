namespace AdventOfCode._2026._2026.Day5;

internal sealed class BackspaceButton : IFancyMicrowaveButton
{
    public bool WouldProvideNonZeroValueOnZeroInput()
    {
        return false;
    }

    public int CalculateNewValue(int currentValue)
    {
        var currentValueText = currentValue.ToString();
        var newValueText = currentValueText[..^1];
        return string.IsNullOrEmpty(newValueText) 
            ? 0 
            : int.Parse(newValueText);
    }
}
