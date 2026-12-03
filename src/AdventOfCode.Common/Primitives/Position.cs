namespace AdventOfCode.Common.Primitives;

public readonly record struct Position(int Row, int Column)
{
    public Position AdjustBasedOnDirection(Direction direction)
    {
        return direction switch
        {
            Direction.West => this with
            {
                Column = Column - 1,
            },
            Direction.NorthWest => new Position(Row: Row - 1, Column: Column - 1),
            Direction.North => this with
            {
                Row = Row - 1,
            },
            Direction.NorthEast => new Position(Row: Row - 1, Column: Column + 1),
            Direction.East => this with
            {
                Column = Column + 1,
            },
            Direction.SouthEast => new Position(Row: Row + 1, Column: Column + 1),
            Direction.South => this with
            {
                Row = Row + 1,
            },
            Direction.SouthWest => new Position(Row: Row + 1, Column: Column - 1),
            _ => throw new ArgumentOutOfRangeException(nameof(direction), direction, null),
        };
    }

    /// <summary>
    ///     Computes the distance from the current position to <paramref name="other" />.
    /// </summary>
    public double DistanceTo(Position other)
    {
        var deltaColumn = other.Column - Column;
        var deltaRow = other.Row - Row;
        var distance = Math.Sqrt(Math.Pow(deltaColumn, 2) + Math.Pow(deltaRow, 2));
        return distance;
    }
    
    public GridVector VectorTo(Position other)
    {
        return new GridVector(other.Row - Row, other.Column - Column);
    }

    /// <summary>
    ///     Computes the signed row and column offset from this position to <paramref name="other" />.
    /// </summary>
    public (int RowDelta, int ColumnDelta) DeltaTo(Position other)
    {
        var rowDelta = other.Row - Row;
        var columnDelta = other.Column - Column;
        return (rowDelta, columnDelta);
    }

    /// <summary>
    ///     Returns a new position shifted by the given row and column deltas.
    /// </summary>
    public Position Offset(int rowDelta, int columnDelta)
    {
        return new Position(Row: Row + rowDelta, Column: Column + columnDelta);
    }
    
    public static GridVector operator -(Position target, Position origin)
    {
        return origin.VectorTo(target);
    }

    public static Position operator +(Position pos, GridVector delta)
    {
        return new Position(pos.Row + delta.RowDelta, pos.Column + delta.ColumnDelta);
    }

    public static Position operator -(Position pos, GridVector delta)
    {
        return new Position(pos.Row - delta.RowDelta, pos.Column - delta.ColumnDelta);
    }
}
