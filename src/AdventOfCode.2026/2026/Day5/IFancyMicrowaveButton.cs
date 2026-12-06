namespace AdventOfCode._2026._2026.Day5;

internal interface IFancyMicrowaveButton
{
    public bool WouldProvideNonZeroValueOnZeroInput();
    
    public int CalculateNewValue(int currentValue);
}
