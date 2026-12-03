using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace AdventOfCode.Common.Primitives;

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
                var position = new Position(row, column);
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
                var position = new Position(row, column);
                var value = _matrix[row][column];
                var copiedValue = copyElementValueFunc(value);

                var matrixElement = new MatrixElement<TElement>(position, copiedValue);
                copiedMatrix.Insert(matrixElement);
            }
        }

        return copiedMatrix;
    }

    public bool IsPositionValid(Position position)
    {
        var isRowValid = IsRowValid(position.Row);
        var isColumnValid = IsColumnValid(position.Column);
        var isValid = isRowValid && isColumnValid;
        return isValid;
    }

    public void Insert(MatrixElement<TElement> element)
    {
        if (!IsPositionValid(element.Position))
        {
            throw new ArgumentOutOfRangeException(nameof(element), element, $"Position of provided element is not valid: {element.Position}");
        }

        _matrix[element.Position.Row][element.Position.Column] = element.Value;
    }

    public Position GetPositionOf(TElement element)
    {
        var foundMatrixElement = AsEnumerable().First(matrixElement => matrixElement.Value!.Equals(element));
        return foundMatrixElement.Position;
    }

    public TElement GetElementAt(Position position)
    {
        return _matrix[position.Row][position.Column]!;
    }

    public bool TryGetElementAt(Position position, [NotNullWhen(true)] out TElement? element)
    {
        if (!IsPositionValid(position))
        {
            element = default;
            return false;
        }

        element = GetElementAt(position);
        return element is not null;
    }

    public bool TryGetElementAt<TOfType>(Position position, [NotNullWhen(true)] out TOfType? element)
        where TOfType : TElement
    {
        element = default;
        if (!TryGetElementAt(position, out var potentialElement))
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

    public IEnumerable<MatrixElement<TElement>> GetNeighboringElements(Position position)
    {
        var neighbors = new List<MatrixElement<TElement>>();
        var directions = Enum.GetValues<Direction>();
        foreach (var direction in directions)
        {
            if (TryGetElementAtDirectionFromPosition(position, direction, out var element))
            {
                neighbors.Add(element.Value);
            }
        }
        
        return neighbors;
    }

    public bool TryGetElementAtDirectionFromPosition(Position position, Direction direction, [NotNullWhen(true)] out MatrixElement<TElement>? element)
    {
        var adjustedPosition = position.AdjustBasedOnDirection(direction);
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

                var position = new Position(row, column);
                var element = new MatrixElement<TOfType>(position, currentValueOfType);
                yield return element;
            }
        }
    }

    public IEnumerable<MatrixElement<TElement>> CollectInDirection(
        Position startingPosition,
        Direction direction,
        Func<int, MatrixElement<TElement>, bool>? predicate = null)
    {
        return CollectInDirection<TElement>(startingPosition, direction, predicate);
    }

    public IEnumerable<MatrixElement<TOfType>> CollectInDirection<TOfType>(
        Position startingPosition,
        Direction direction,
        Func<int, MatrixElement<TOfType>, bool>? predicate = null) 
        where TOfType : TElement
    {
        predicate ??= (_, _) => true;

        var currentPosition = startingPosition;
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
