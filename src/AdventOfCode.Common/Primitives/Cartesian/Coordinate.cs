using AdventOfCode.Common.Utils;

namespace AdventOfCode.Common.Primitives.Cartesian;

/// <summary>
///     The position in a cartesian coordinate-system.
///     X grows towards the right.
///     Y grows upwards.
/// </summary>
public readonly record struct Coordinate
{
    public static Coordinate New()
    {
        return new Coordinate(0, 0);
    }

    public static Coordinate FromXY(int x, int y)
    {
        return new Coordinate(x, y);
    }

    public static Coordinate FromString(string coordinate)
    {
        var split = coordinate.SplitTrimRemoveEmpty(",");
        var x = int.Parse(split[0]);
        var y = int.Parse(split[1]);
        return new Coordinate(x, y);
    }
    
    private Coordinate(int x, int y)
    {
        X = x;
        Y = y;
    }
    
    public int X { get; }
    public int Y { get; }

    public CartesianVector VectorTo(Coordinate other)
    {
        return new CartesianVector(other.X - X, other.Y - Y);
    }

    public Coordinate Rotate90Clockwise()
    {
        return Rotate90Clockwise(New());
    }

    public Coordinate Rotate90Clockwise(Coordinate pivot)
    {
        return pivot + (this - pivot).Rotate90Clockwise();
    }

    public Coordinate Rotate90CounterClockwise()
    {
        return Rotate90CounterClockwise(New());
    }

    public Coordinate Rotate90CounterClockwise(Coordinate pivot)
    {
        return pivot + (this - pivot).Rotate90CounterClockwise();
    }

    public Coordinate FlipHorizontally(int axisX = 0)
    {
        var pivot = FromXY(axisX, Y);
        return pivot + (this - pivot).FlipHorizontally();
    }

    public Coordinate FlipVertically(int axisY = 0)
    {
        var pivot = FromXY(X, axisY);
        return pivot + (this - pivot).FlipVertically();
    }
    
    public static CartesianVector operator -(Coordinate target, Coordinate origin)
    {
        return origin.VectorTo(target);
    }

    public static Coordinate operator +(Coordinate pos, CartesianVector delta)
    {
        return FromXY(pos.X + delta.XDelta, pos.Y + delta.YDelta);
    }

    public static Coordinate operator -(Coordinate pos, CartesianVector delta)
    {
        return FromXY(pos.X - delta.XDelta, pos.Y - delta.YDelta);
    }

    public override string ToString()
    {
        return $"{X},{Y}";
    }
}
