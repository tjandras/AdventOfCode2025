# Advent of Code 2025

Solutions for [Advent of Code 2025](https://adventofcode.com/2025) in C# on .NET 10.



## Layout

```
AdventOfCode2025.sln
src/AdventOfCode2025/          # console app
  Program.cs                  # CLI runner (day selection + per-part timing)
  ISolver.cs                  # per-day solver contract
  SolverRegistry.cs           # reflection-based discovery of solvers
  InputLoader.cs              # loads inputs/dayNN(.sample).txt
  Solutions/DayNN.cs          # one class per day
  inputs/                     # dayNN.txt (real) + dayNN.sample.txt (examples)
tests/AdventOfCode2025.Tests/ # NUnit test project (Moq available)
```

### _**Disclaimer**: Layout was generated with AI, but the solutions are my own._

## Running a day

```bash
# real input (inputs/dayNN.txt)
dotnet run --project src/AdventOfCode2025 -- 1

# sample input (inputs/dayNN.sample.txt)
dotnet run --project src/AdventOfCode2025 -- 1 --sample
```

Each part prints its answer and the elapsed time, for example:

```
Day 01 (sample)
  Part 1: 325   (0.412 ms)
  Part 2: 250   (0.008 ms)
```

## Adding a new day

1. Create `src/AdventOfCode2025/Solutions/DayNN.cs` implementing `ISolver`
   (set `Day => NN`). It is picked up automatically, no registration needed.
2. Add your puzzle input at `src/AdventOfCode2025/inputs/dayNN.txt`.
3. Optionally add `dayNN.sample.txt` and a test in
   `tests/AdventOfCode2025.Tests/`.

Real puzzle inputs (`inputs/*.txt`) are gitignored; the `*.sample.txt` files are tracked.

## Testing

```bash
dotnet test
```
