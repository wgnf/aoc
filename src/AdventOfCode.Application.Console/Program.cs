using AdventOfCode.Common;
using Microsoft.Extensions.Logging.Abstractions;

namespace AdventOfCode.Application.Console;

// TODO: make beautiful?!

public static class Program
{
    public static void Main()
    {
        var puzzleProvider = new PuzzleSolverProvider(NullLogger<PuzzleSolverProvider>.Instance);
        var allYears = puzzleProvider
            .GetAllYears()
            .OrderBy(x => x.Year)
            .ToList();
        
        System.Console.WriteLine($"Following years are available: {string.Join(", ", allYears.Select(x => x.Year))}");
        System.Console.Write("Select year:");
        var yearInput = System.Console.ReadLine();
        if (!int.TryParse(yearInput, out var year))
        {
            System.Console.WriteLine("Please enter a valid year.");
            Environment.Exit(1);
        }
        
        var selectedYear = allYears.First(x => x.Year == year);
        var puzzlesOfSelectedYear = selectedYear
            .Puzzles
            .OrderBy(x => x.Day)
            .ToList();

        System.Console.WriteLine($"Following days are available: {string.Join(", ", puzzlesOfSelectedYear.Select(x => x.Day))}");
        System.Console.Write("Select day:");
        var dayInput = System.Console.ReadLine();
        if (!int.TryParse(dayInput, out var day))
        {
            System.Console.WriteLine("Please enter a valid day.");
            Environment.Exit(1);
        }
        
        var selectedPuzzle = puzzlesOfSelectedYear.First(x => x.Day == day);
        
        System.Console.WriteLine("======");
        System.Console.WriteLine($"Puzzle: {selectedYear.Year} #{selectedPuzzle.Day} - {selectedPuzzle.Title}");
        
        selectedPuzzle.Solve();

        System.Console.WriteLine("\n~~ PART 1 ~~");
        System.Console.WriteLine($"Sample:  {selectedPuzzle.SampleResultPart1} ({selectedPuzzle.SampleResultPart1Took}ms)");
        System.Console.WriteLine($"Input:   {selectedPuzzle.InputResultPart1} ({selectedPuzzle.InputResultPart1Took}ms)");
        
        System.Console.WriteLine("\n~~ PART 2 ~~");
        System.Console.WriteLine($"Sample:  {selectedPuzzle.SampleResultPart2} ({selectedPuzzle.SampleResultPart2Took}ms)");
        System.Console.WriteLine($"Input:   {selectedPuzzle.InputResultPart2} ({selectedPuzzle.InputResultPart2Took}ms)");
        
        System.Console.WriteLine("Press any key to exit...");
        System.Console.ReadKey();
    }
}
