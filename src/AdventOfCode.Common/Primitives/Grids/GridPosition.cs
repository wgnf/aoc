namespace AdventOfCode.Common.Primitives.Grids;

/// <summary>
///     The position in a grid-based thing like matrices.
///     Column grows towards the right.
///     Row grows downwards.
/// </summary>
public readonly record struct GridPosition
{
    public static GridPosition New()
    {
        return new GridPosition(0, 0);
    }

    public static GridPosition FromRowColumn(int row, int column)
    {
        return new GridPosition(row, column);
    }

    private GridPosition(int row, int column)
    {
        Row = row;
        Column = column;
    }
    
    public int Row { get; }
    
    public int Column { get; }
    
    public GridPosition AdjustBasedOnDirection(Direction direction)
    {
        return direction switch
        {
            Direction.West => OffsetRowColumn(0, -1),
            Direction.NorthWest => OffsetRowColumn(-1, -1),
            Direction.North => OffsetRowColumn(-1, 0),
            Direction.NorthEast => OffsetRowColumn(-1, +1),
            Direction.East => OffsetRowColumn(0, 1),
            Direction.SouthEast => OffsetRowColumn(1, 1),
            Direction.South => OffsetRowColumn(1, 0),
            Direction.SouthWest => OffsetRowColumn(1, -1),
            _ => throw new ArgumentOutOfRangeException(nameof(direction), direction, null),
        };
    }

    /// <summary>
    ///     Computes the distance from the current position to <paramref name="other" />.
    /// </summary>
    public double DistanceTo(GridPosition other)
    {
        var deltaColumn = other.Column - Column;
        var deltaRow = other.Row - Row;
        var distance = Math.Sqrt(Math.Pow(deltaColumn, 2) + Math.Pow(deltaRow, 2));
        return distance;
    }
    
    public GridVector VectorTo(GridPosition other)
    {
        return new GridVector(other.Row - Row, other.Column - Column);
    }
    
    /// <summary>
    ///     Returns a new position shifted by the given row and column deltas.
    /// </summary>
    public GridPosition OffsetRowColumn(int rowDelta, int columnDelta)
    {
        return FromRowColumn(Row + rowDelta, Column + columnDelta);
    }
    
    public static GridVector operator -(GridPosition target, GridPosition origin)
    {
        return origin.VectorTo(target);
    }

    public static GridPosition operator +(GridPosition pos, GridVector delta)
    {
        return FromRowColumn(pos.Row + delta.RowDelta, pos.Column + delta.ColumnDelta);
    }

    public static GridPosition operator -(GridPosition pos, GridVector delta)
    {
        return FromRowColumn(pos.Row - delta.RowDelta, pos.Column - delta.ColumnDelta);
    }
}
