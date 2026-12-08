namespace AdventOfCode.Common.Primitives.Cartesian;

public readonly record struct CartesianVectorD(double XDelta, double YDelta)
{
    public static CartesianVectorD Zero { get; } = new(0.0, 0.0);

    public double Length => Math.Sqrt(XDelta * XDelta + YDelta * YDelta);

    public CartesianVectorD Normalize()
    {
        var length = Length;

        if (length == 0)
        {
            throw new InvalidOperationException("Cannot normalize the zero vector.");
        }

        return new CartesianVectorD(XDelta / length, YDelta / length);
    }

    public CartesianVector ToGridVector()
    {
        return new CartesianVector((int)XDelta, (int)YDelta);
    }

    public static CartesianVectorD operator +(CartesianVectorD a, CartesianVectorD b)
    {
        return new CartesianVectorD(a.XDelta + b.XDelta, a.YDelta + b.YDelta);
    }

    public static CartesianVectorD operator -(CartesianVectorD a, CartesianVectorD b)
    {
        return new CartesianVectorD(a.XDelta - b.XDelta, a.YDelta - b.YDelta);
    }

    public static CartesianVectorD operator *(CartesianVectorD vector, double factor)
    {
        return new CartesianVectorD(vector.XDelta * factor, vector.YDelta * factor);
    }

    public static CartesianVectorD operator *(double factor, CartesianVectorD vector)
    {
        return vector * factor;
    }

    public static CartesianVectorD operator /(CartesianVectorD vector, double divisor)
    {
        return new CartesianVectorD(vector.XDelta / divisor, vector.YDelta / divisor);
    }
}
