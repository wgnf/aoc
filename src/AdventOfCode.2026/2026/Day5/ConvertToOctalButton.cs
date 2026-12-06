namespace AdventOfCode._2026._2026.Day5;

internal sealed record ConvertToOctalButton : IFancyMicrowaveButton
{
    public bool WouldProvideNonZeroValueOnZeroInput()
    {
        return false;
    }

    public int CalculateNewValue(int currentValue)
    {
        var octalNumberText = Convert.ToString(currentValue, 8);
        var newNumber = int.Parse(octalNumberText);
        return newNumber;
    }
}
