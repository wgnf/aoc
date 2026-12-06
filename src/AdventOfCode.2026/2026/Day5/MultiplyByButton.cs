namespace AdventOfCode._2026._2026.Day5;

internal sealed record MultiplyByButton(int Value) : IFancyMicrowaveButton
{
    public bool WouldProvideNonZeroValueOnZeroInput()
    {
        return false;
    }

    public int CalculateNewValue(int currentValue)
    {
        return currentValue * Value;
    }
}
