using System.Diagnostics;
using AdventOfCode2025;

if (args.Length == 0 || !int.TryParse(args[0], out var day))
{
    PrintUsage();
    return args.Length == 0 ? 0 : 1;
}

var sample = args.Skip(1).Any(a => a is "--sample" or "-s");

if (!SolverRegistry.TryGet(day, out var solver))
{
    Console.Error.WriteLine($"No solver registered for day {day}.");
    var available = SolverRegistry.AvailableDays.ToArray();
    Console.Error.WriteLine(available.Length == 0
        ? "No solvers found."
        : $"Available days: {string.Join(", ", available)}");
    return 1;
}

string[] input;
try
{
    input = InputLoader.Load(day, sample);
}
catch (FileNotFoundException ex)
{
    Console.Error.WriteLine(ex.Message);
    return 1;
}

Console.WriteLine($"Day {day:D2}{(sample ? " (sample)" : string.Empty)}");
RunPart("Part 1", () => solver.PartOne(input));
RunPart("Part 2", () => solver.PartTwo(input));
return 0;

static void RunPart(string label, Func<object> part)
{
    var sw = Stopwatch.StartNew();
    object result;
    try
    {
        result = part();
    }
    catch (Exception ex)
    {
        sw.Stop();
        Console.WriteLine($"  {label}: <error: {ex.Message}> ({FormatElapsed(sw)})");
        return;
    }

    sw.Stop();
    Console.WriteLine($"  {label}: {result}   ({FormatElapsed(sw)})");
}

static string FormatElapsed(Stopwatch sw) =>
    $"{sw.Elapsed.TotalMilliseconds:F3} ms";

static void PrintUsage()
{
    Console.WriteLine("Advent of Code 2025 runner");
    Console.WriteLine();
    Console.WriteLine("Usage: dotnet run --project src/AdventOfCode2025 -- <day> [--sample]");
    Console.WriteLine();
    Console.WriteLine("  <day>       Puzzle day to run (1-25).");
    Console.WriteLine("  --sample    Use inputs/dayNN.sample.txt instead of dayNN.txt.");
}
