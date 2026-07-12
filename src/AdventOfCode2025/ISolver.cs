namespace AdventOfCode2025;

/// <summary>
/// Contract for a single day's puzzle solution. Implementations are discovered
/// automatically by <see cref="SolverRegistry"/>, so a new day only needs a
/// class that implements this interface.
/// </summary>
public interface ISolver
{
    /// <summary>The puzzle day (1-25) this solver answers.</summary>
    int Day { get; }

    object PartOne(string[] input);

    object PartTwo(string[] input);
}
