namespace AdventOfCode._2026._2026.Day5;

internal sealed record AppendToButton(int Value) : IFancyMicrowaveButton
{
    public bool WouldProvideNonZeroValueOnZeroInput()
    {
        return Value != 0;
    }

    public int CalculateNewValue(int currentValue)
    {
        var newValue = currentValue == 0
            ? Value
            : int.Parse(currentValue.ToString() + Value);
        return newValue;
    }
}
