using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace AdventOfCode.Common.Primitives.Grids;

public sealed class Matrix<TElement>
{
    private readonly TElement?[][] _matrix;

    public static Matrix<TElement> Empty { get; } = new(0, 0);
    
    public static Matrix<TElement> FromInputLines(IEnumerable<string> inputLines, Func<char, TElement> createElementDelegate)
    {
        var inputLinesList = inputLines.ToList();

        var matrix = new Matrix<TElement>(inputLinesList.Count, inputLinesList.FirstOrDefault()?.Length ?? 1);

        for (var row = 0; row < inputLinesList.Count; row++)
        {
            var inputLine = inputLinesList[row];

            for (var column = 0; column < inputLine.Length; column++)
            {
                var c = inputLine[column];
                var position = GridPosition.FromRowColumn(row, column);
                var element = createElementDelegate(c);
                var matrixElement = new MatrixElement<TElement>(position, element);
                
                matrix.Insert(matrixElement);
            }
        }

        return matrix;
    }

    public Matrix(int rows, int columns)
    {
        Rows = rows;
        Columns = columns;

        _matrix = new TElement?[rows][];

        for (var row = 0; row < rows; row++)
        {
            var columnArray = new TElement?[columns];

            for (var column = 0; column < columns; column++)
            {
                columnArray[column] = default;
            }

            _matrix[row] = columnArray;
        }
    }
    
    public int Rows { get; }
    
    public int Columns { get; }

    public TElement[][] AsRaw()
    {
        return _matrix!;
    }

    public Matrix<TElement> Copy(Func<TElement?, TElement> copyElementValueFunc)
    {
        var copiedMatrix = new Matrix<TElement>(Rows, Columns);

        for (var row = 0; row < Rows; row++)
        {
            for (var column = 0; column < Columns; column++)
            {
                var position = GridPosition.FromRowColumn(row, column);
                var value = _matrix[row][column];
                var copiedValue = copyElementValueFunc(value);

                var matrixElement = new MatrixElement<TElement>(position, copiedValue);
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

    public void Insert(MatrixElement<TElement> element)
    {
        if (!IsPositionValid(element.GridPosition))
        {
            throw new ArgumentOutOfRangeException(nameof(element), element, $"Position of provided element is not valid: {element.GridPosition}");
        }

        _matrix[element.GridPosition.Row][element.GridPosition.Column] = element.Value;
    }

    public GridPosition GetPositionOf(TElement element)
    {
        var foundMatrixElement = AsEnumerable().First(matrixElement => matrixElement.Value!.Equals(element));
        return foundMatrixElement.GridPosition;
    }

    public TElement GetElementAt(GridPosition gridPosition)
    {
        return _matrix[gridPosition.Row][gridPosition.Column]!;
    }

    public bool TryGetElementAt(GridPosition gridPosition, [NotNullWhen(true)] out TElement? element)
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
        where TOfType : TElement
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

    public IEnumerable<MatrixElement<TElement>> GetNeighboringElements(GridPosition gridPosition)
    {
        var neighbors = new List<MatrixElement<TElement>>();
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

    public bool TryGetElementAtDirectionFromPosition(GridPosition gridPosition, Direction direction, [NotNullWhen(true)] out MatrixElement<TElement>? element)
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
        
        element = new MatrixElement<TElement>(adjustedPosition, foundElement);
        return true;
    }

    public IEnumerable<MatrixElement<TElement>> AsEnumerable()
    {
        return AsEnumerable<TElement>();
    }

    public IEnumerable<MatrixElement<TOfType>> AsEnumerable<TOfType>() 
        where TOfType : TElement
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

    public IEnumerable<MatrixElement<TElement>> CollectInDirection(
        GridPosition startingGridPosition,
        Direction direction,
        Func<int, MatrixElement<TElement>, bool>? predicate = null)
    {
        return CollectInDirection<TElement>(startingGridPosition, direction, predicate);
    }

    public IEnumerable<MatrixElement<TOfType>> CollectInDirection<TOfType>(
        GridPosition startingGridPosition,
        Direction direction,
        Func<int, MatrixElement<TOfType>, bool>? predicate = null) 
        where TOfType : TElement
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
