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

    public int ManhattanLength => Math.Abs(XDelta) + Math.Abs(YDelta);
    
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
    
    // a vector is axis-aligned it runs strictly horizontally or vertically
    public bool IsAxisAligned => XDelta == 0 || YDelta == 0;
    
    public static CartesianVector operator +(CartesianVector a, CartesianVector b)
    {
        return new CartesianVector(a.XDelta + b.XDelta, a.YDelta + b.YDelta);
    }

    public static CartesianVector operator -(CartesianVector a, CartesianVector b)
    {
        return new CartesianVector(a.XDelta - b.XDelta, a.YDelta - b.YDelta);
    }
}
