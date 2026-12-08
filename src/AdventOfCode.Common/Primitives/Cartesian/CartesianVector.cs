using AdventOfCode.Common.Utils;

namespace AdventOfCode.Common.Primitives.Cartesian;

public readonly record struct CartesianVector(int XDelta, int YDelta)
{
    public static CartesianVector Zero { get; } =  new(0, 0);
    public static CartesianVector Right { get; } =  new(1, 0);
    public static CartesianVector Left { get; } =  new(-1, 0);
    public static CartesianVector Up { get; } =  new(0, 1);
    public static CartesianVector Down { get; } =  new(0, -1);

    public static CartesianVector FromString(string vector)
    {
        var split = vector.SplitTrimRemoveEmpty(",");
        var xDelta = int.Parse(split[0]);
        var yDelta = int.Parse(split[1]);
        return new CartesianVector(xDelta, yDelta);
    }
    
    // a vector is axis-aligned it runs strictly horizontally or vertically
    public bool IsAxisAligned => XDelta == 0 || YDelta == 0;

    public int ManhattanLength => Math.Abs(XDelta) + Math.Abs(YDelta);
    
    public double Length => Math.Sqrt((double)XDelta * XDelta + (double)YDelta * YDelta);
    
    public CartesianVector Rotate90Clockwise()
    {
        return new CartesianVector(XDelta: YDelta, YDelta: -XDelta);
    }

    public CartesianVector Rotate90CounterClockwise()
    {
        return new CartesianVector(XDelta: -YDelta, YDelta: XDelta);
    }
    
    public CartesianVector FlipHorizontally()
    {
        return new CartesianVector(XDelta: -XDelta, YDelta: YDelta);
    }

    public CartesianVector FlipVertically()
    {
        return new CartesianVector(XDelta: XDelta, YDelta: -YDelta);
    }

    public CartesianVectorD Normalize()
    {
        var length = Length;

        return length == 0 
            ? throw new InvalidOperationException("Cannot normalize the zero vector.") 
            : new CartesianVectorD(XDelta / length, YDelta / length);
    }
    
    /// <summary>
    /// Reduces an integer vector to its smallest integer step.
    /// Useful for grid directions.
    /// Examples:
    /// (6,  4) -> (3, 2)
    /// (10, 0) -> (1, 0)
    /// (0, -8) -> (0, -1)
    /// </summary>
    public CartesianVector NormalizeToGridDirection()
    {
        if (XDelta == 0 && YDelta == 0)
        {
            throw new InvalidOperationException("Cannot normalize the zero vector.");
        }

        var gcd = Math.Abs(XDelta).GreatestCommonDivisor(Math.Abs(YDelta));

        return new CartesianVector(XDelta / gcd, YDelta / gcd);
    }
    
    public static CartesianVector operator +(CartesianVector a, CartesianVector b)
    {
        return new CartesianVector(a.XDelta + b.XDelta, a.YDelta + b.YDelta);
    }

    public static CartesianVector operator -(CartesianVector a, CartesianVector b)
    {
        return new CartesianVector(a.XDelta - b.XDelta, a.YDelta - b.YDelta);
    }
    
    public static CartesianVector operator *(CartesianVector vector, int factor)
    {
        return new CartesianVector(vector.XDelta * factor, vector.YDelta * factor);
    }

    public static CartesianVector operator *(int factor, CartesianVector vector)
    {
        return vector * factor;
    }

    public static CartesianVectorD operator *(CartesianVector vector, double factor)
    {
        return new CartesianVectorD(vector.XDelta * factor, vector.YDelta * factor);
    }

    public static CartesianVectorD operator *(double factor, CartesianVector vector)
    {
        return vector * factor;
    }
}
