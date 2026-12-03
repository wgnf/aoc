namespace AdventOfCode.Common.Utils;

public static class FloatingNumberExtensions
{
    public static bool ApproxEquals(
        this float @this,
        float that,
        double tolerance = 0.0001)
    {
        // accounts for values like NaN, PositiveInfinity, NegativeInfinity
        if (@this.Equals(that))
        {
            return true;
        }

        return Math.Abs(@this - that) < tolerance;
    }
    
    public static bool ApproxEquals(
        this double @this,
        double that,
        double tolerance = 0.0001)
    {
        // accounts for values like NaN, PositiveInfinity, NegativeInfinity
        if (@this.Equals(that))
        {
            return true;
        }

        return Math.Abs(@this - that) < tolerance;
    }
}
