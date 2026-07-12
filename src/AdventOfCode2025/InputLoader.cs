namespace AdventOfCode2025;

/// <summary>
/// Loads puzzle input from the <c>inputs</c> folder that is copied next to the
/// built assembly. Real input lives in <c>dayNN.txt</c>; the sample used by
/// tests/quick runs lives in <c>dayNN.sample.txt</c>.
/// </summary>
public static class InputLoader
{
    public static string InputsDirectory { get; } =
        Path.Combine(AppContext.BaseDirectory, "inputs");

    public static string FileNameFor(int day, bool sample) =>
        sample ? $"day{day:D2}.sample.txt" : $"day{day:D2}.txt";

    public static string PathFor(int day, bool sample = false) =>
        Path.Combine(InputsDirectory, FileNameFor(day, sample));

    public static string[] Load(int day, bool sample = false)
    {
        var path = PathFor(day, sample);
        if (!File.Exists(path))
        {
            throw new FileNotFoundException(
                $"Input file not found: {path}. Create it under the project's 'inputs' folder.",
                path);
        }

        return File.ReadAllLines(path);
    }
}
