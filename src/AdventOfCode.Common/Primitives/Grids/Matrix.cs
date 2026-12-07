using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace AdventOfCode.Common.Primitives.Grids;

public sealed class Matrix<T>
{
    private readonly T?[][] _matrix;

    public static Matrix<T> Empty { get; } = new(0, 0);
    
    public static Matrix<T> FromInputLines(IEnumerable<string> inputLines, Func<char, T> createElementDelegate)
    {
        var inputLinesList = inputLines.ToList();

        var matrix = new Matrix<T>(inputLinesList.Count, inputLinesList.FirstOrDefault()?.Length ?? 1);

        for (var row = 0; row < inputLinesList.Count; row++)
        {
            var inputLine = inputLinesList[row];

            for (var column = 0; column < inputLine.Length; column++)
            {
                var c = inputLine[column];
                var position = GridPosition.FromRowColumn(row, column);
                var element = createElementDelegate(c);
                var matrixElement = new MatrixElement<T>(position, element);
                
                matrix.Insert(matrixElement);
            }
        }

        return matrix;
    }

    public Matrix(int rows, int columns)
    {
        Rows = rows;
        Columns = columns;

        _matrix = new T?[rows][];

        for (var row = 0; row < rows; row++)
        {
            var columnArray = new T?[columns];

            for (var column = 0; column < columns; column++)
            {
                columnArray[column] = default;
            }

            _matrix[row] = columnArray;
        }
    }
    
    public int Rows { get; }
    
    public int Columns { get; }

    public T[][] AsRaw()
    {
        return _matrix!;
    }

    public Matrix<T> Copy(Func<T?, T> copyElementValueFunc)
    {
        var copiedMatrix = new Matrix<T>(Rows, Columns);

        for (var row = 0; row < Rows; row++)
        {
            for (var column = 0; column < Columns; column++)
            {
                var position = GridPosition.FromRowColumn(row, column);
                var value = _matrix[row][column];
                var copiedValue = copyElementValueFunc(value);

                var matrixElement = new MatrixElement<T>(position, copiedValue);
                copiedMatrix.Insert(matrixElement);
            }
        }

        return copiedMatrix;
    }

    public bool IsPositionValid(GridPosition gridPosition)
    {
        var isRowValid = IsRowValid(gridPosition.Row);
        var isColumnValid = IsColumnValid(gridPosition.Column);
        var isValid = isRowValid && isColumnValid;
        return isValid;
    }

    public void Insert(MatrixElement<T> element)
    {
        if (!IsPositionValid(element.GridPosition))
        {
            throw new ArgumentOutOfRangeException(nameof(element), element, $"Position of provided element is not valid: {element.GridPosition}");
        }

        _matrix[element.GridPosition.Row][element.GridPosition.Column] = element.Value;
    }

    public GridPosition GetPositionOf(T element)
    {
        var foundMatrixElement = AsEnumerable().First(matrixElement => matrixElement.Value!.Equals(element));
        return foundMatrixElement.GridPosition;
    }

    public T GetElementAt(GridPosition gridPosition)
    {
        return _matrix[gridPosition.Row][gridPosition.Column]!;
    }

    public bool TryGetElementAt(GridPosition gridPosition, [NotNullWhen(true)] out T? element)
    {
        if (!IsPositionValid(gridPosition))
        {
            element = default;
            return false;
        }

        element = GetElementAt(gridPosition);
        return element is not null;
    }

    public bool TryGetElementAt<TOfType>(GridPosition gridPosition, [NotNullWhen(true)] out TOfType? element)
        where TOfType : T
    {
        element = default;
        if (!TryGetElementAt(gridPosition, out var potentialElement))
        {
            return false;
        }

        if (potentialElement is not TOfType elementOfType)
        {
            return false;
        }

        element = elementOfType;
        return true;
    }

    public IEnumerable<MatrixElement<T>> GetNeighboringElements(GridPosition gridPosition)
    {
        var neighbors = new List<MatrixElement<T>>();
        var directions = Enum.GetValues<Direction>();
        foreach (var direction in directions)
        {
            if (TryGetElementAtDirectionFromPosition(gridPosition, direction, out var element))
            {
                neighbors.Add(element.Value);
            }
        }
        
        return neighbors;
    }

    public bool TryGetElementAtDirectionFromPosition(GridPosition gridPosition, Direction direction, [NotNullWhen(true)] out MatrixElement<T>? element)
    {
        var adjustedPosition = gridPosition.AdjustBasedOnDirection(direction);
        element = null;
        
        if (!IsPositionValid(adjustedPosition))
        {
            return false;
        }
        
        var foundElement = GetElementAt(adjustedPosition);
        if (foundElement == null)
        {
            return false;
        }
        
        element = new MatrixElement<T>(adjustedPosition, foundElement);
        return true;
    }

    public IEnumerable<MatrixElement<T>> AsEnumerable()
    {
        return AsEnumerable<T>();
    }

    public IEnumerable<MatrixElement<TOfType>> AsEnumerable<TOfType>() 
        where TOfType : T
    {
        for (var row = 0; row < Rows; row++)
        {
            for (var column = 0; column < Columns; column++)
            {
                var currentValue = _matrix[row][column];
                if (currentValue is not TOfType currentValueOfType)
                {
                    continue;
                }

                var position = GridPosition.FromRowColumn(row, column);
                var element = new MatrixElement<TOfType>(position, currentValueOfType);
                yield return element;
            }
        }
    }

    public IEnumerable<MatrixElement<T>> CollectInDirection(
        GridPosition startingGridPosition,
        Direction direction,
        Func<int, MatrixElement<T>, bool>? predicate = null)
    {
        return CollectInDirection<T>(startingGridPosition, direction, predicate);
    }

    public IEnumerable<MatrixElement<TOfType>> CollectInDirection<TOfType>(
        GridPosition startingGridPosition,
        Direction direction,
        Func<int, MatrixElement<TOfType>, bool>? predicate = null) 
        where TOfType : T
    {
        predicate ??= (_, _) => true;

        var currentPosition = startingGridPosition;
        var collected = 0;
        var currentElement = MatrixElement<TOfType>.Empty;

        while (predicate.Invoke(collected, currentElement))
        {
            if (!IsPositionValid(currentPosition))
            {
                break;
            }

            collected++;
            var currentValue = _matrix[currentPosition.Row][currentPosition.Column];
            if (currentValue is TOfType currentValueOfType)
            {
                currentElement = new MatrixElement<TOfType>(currentPosition, currentValueOfType);
                yield return currentElement;
            }

            currentPosition = currentPosition.AdjustBasedOnDirection(direction);
        }
    }

    public override string ToString()
    {
        var stringRepresentation = new StringBuilder();
        for (var row = 0; row < Rows; row++)
        {
            for (var column = 0; column < Columns; column++)
            {
                var currentValue = _matrix[row][column];
                if (currentValue != null)
                {
                    stringRepresentation.Append($"{currentValue} ");
                }
            }
            
            stringRepresentation.AppendLine();
        }
        
        return stringRepresentation.ToString();
    }

    private bool IsRowValid(int row)
    {
        return row >= 0 && row < Rows;
    }

    private bool IsColumnValid(int column)
    {
        return column >= 0 && column < Columns;
    }
}
