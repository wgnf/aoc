using System.Text;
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
        var printingCost = GetTotalPrintingCostOfBarcodes(_barcodes);
        return printingCost.ToString();
    }

    public string SolvePart2()
    {
        var longBarcode = _barcodes.Aggregate(string.Empty, (current, barcode) => current + barcode);
        var printingCost = GetTotalPrintingCostOfBarcodes([longBarcode]);
        return printingCost.ToString();
    }

    private int GetTotalPrintingCostOfBarcodes(List<string> barcodes)
    {
        var printingCosts = barcodes.Select(GetPrintingCostOfBarcode);
        return printingCosts.Sum();
    }

    private int GetPrintingCostOfBarcode(string barcode)
    {
        // fast-path: all '?'
        if (barcode.All(color => color == '?'))
        {
            return 1;
        }
        
        // fast-path: only color given 
        if (barcode.Where(color => color != '?').GroupBy(color => color).Count() == 1)
        {
            return 1;
        }

        var possibleBarcodes = GetPossibleBarcodes(barcode);
        var lowestPrintingCost = possibleBarcodes
            .Select(DetermineLowestPossiblePrintingCost)
            .Min();
        return lowestPrintingCost;
    }

    private List<string> GetPossibleBarcodes(string originalBarcode)
    {
        if (!originalBarcode.Contains('?'))
        {
            return [originalBarcode];
        }

        var possibleBarcodes = originalBarcode.ExpandWildcards('?', _possibleColors).ToList();
        return possibleBarcodes;
    }

    private static int DetermineLowestPossiblePrintingCost(string barcode)
    {
        var currentSequence = ""; 
        foreach (var color in barcode)
        {
            currentSequence += color;
            var assembledBarcode = AssembleBarcode(currentSequence, barcode.Length);
            if (assembledBarcode == barcode)
            {
                return currentSequence.Length;
            }
        }

        return 999;
    }

    private static string AssembleBarcode(string sequence, int length)
    {
        var barcodeBuilder = new StringBuilder();
        for (var index = 0; index < length; index++)
        {
            var sequenceIndex = index % sequence.Length;
            barcodeBuilder.Append(sequence[sequenceIndex]);
        }
        
        var assembledBarcode = barcodeBuilder.ToString();
        return assembledBarcode;
    }
}
