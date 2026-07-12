using System.Reflection;

namespace AdventOfCode2025;

/// <summary>
/// Discovers all <see cref="ISolver"/> implementations in the assembly and
/// exposes them keyed by day. Adding a new DayNN class requires no wiring here.
/// </summary>
public static class SolverRegistry
{
    private static readonly Lazy<IReadOnlyDictionary<int, ISolver>> Solvers = new(Discover);

    public static bool TryGet(int day, out ISolver solver) =>
        Solvers.Value.TryGetValue(day, out solver!);

    public static IEnumerable<int> AvailableDays => Solvers.Value.Keys.OrderBy(d => d);

    private static IReadOnlyDictionary<int, ISolver> Discover()
    {
        var solverType = typeof(ISolver);

        return Assembly.GetExecutingAssembly()
            .GetTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false } && solverType.IsAssignableFrom(t))
            .Select(t => (ISolver)Activator.CreateInstance(t)!)
            .ToDictionary(s => s.Day, s => s);
    }
}
