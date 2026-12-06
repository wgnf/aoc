namespace AdventOfCode.Common.Primitives.Cartesian;

public readonly record struct CartesianVector(int XDelta, int YDelta)
{
    public CartesianVector Rotate90Clockwise()
    {
        return new CartesianVector(XDelta: YDelta, YDelta: -XDelta);
    }

    public CartesianVector Rotate90CounterClockwise()
    {
        return new CartesianVector(XDelta: -YDelta, YDelta: XDelta);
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
