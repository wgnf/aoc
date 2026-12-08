namespace AdventOfCode.Common.Primitives.Grids;

public readonly record struct GridVector(int RowDelta, int ColumnDelta)
{
    public GridVector Rotate90Clockwise()
    {
        return new GridVector(RowDelta: ColumnDelta, ColumnDelta: -RowDelta);
    }

    public GridVector Rotate90CounterClockwise()
    {
        return new GridVector(RowDelta: -ColumnDelta, ColumnDelta: RowDelta);
    }

    // a vector is axis-aligned it runs strictly horizontally or vertically
    public bool IsAxisAligned => RowDelta == 0 || ColumnDelta == 0;
    
    public int ManhattanLength => Math.Abs(RowDelta) + Math.Abs(ColumnDelta);
    
    public double Length => Math.Sqrt((double)RowDelta * RowDelta + (double)ColumnDelta * ColumnDelta);

    public static GridVector operator +(GridVector a, GridVector b)
    {
        return new GridVector(a.RowDelta + b.RowDelta, a.ColumnDelta + b.ColumnDelta);
    }

    public static GridVector operator -(GridVector a, GridVector b)
    {
        return new GridVector(a.RowDelta - b.RowDelta, a.ColumnDelta - b.ColumnDelta);
    }
}
