using AdventOfCode.Common;
using AdventOfCode.Common.Utils;
using JetBrains.Annotations;

namespace AdventOfCode._2026._2026.Day4;

[UsedImplicitly]
[Puzzle(
    Day = 4,
    Title = "Perilous Pier",
    ExpectedSampleResultPart1 = "16",
    ExpectedSampleResultPart2 = "16")]
internal sealed class Day4 : IPuzzleSolver
{
    private List<string> _barcodes = [];
    private readonly List<char> _possibleColors = ['r', 'o', 'y', 'g', 'b', 'v'];

    public void Init(IEnumerable<string> inputLines)
    {
        _barcodes = [.. inputLines];
    }

    public string SolvePart1()
    {
        var totalPrintingCost = _barcodes
            .Select(barcode => barcode.FindShortestSequence(['?'], 'r'))
            .Select(shortestSequence => shortestSequence.Length)
            .Sum();

        return totalPrintingCost.ToString();
    }

    public string SolvePart2()
    {
        var longBarcode = _barcodes.Aggregate(string.Empty, (current, barcode) => current + barcode);
        var shortestSequence = longBarcode.FindShortestSequence(['?'], 'r');
        var printingCost = shortestSequence.Length;
        return printingCost.ToString();
    }
}
