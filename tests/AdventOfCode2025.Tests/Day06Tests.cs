using AdventOfCode2025.Solutions;
using NUnit.Framework;

namespace AdventOfCode2025.Tests;

[TestFixture]
public class Day06Tests
{
    private readonly Day06 _solver = new();

    private static string[] Sample => InputLoader.Load(6, sample: true);

    [Test]
    public void PartOne_SumsSampleValues()
    {
        Assert.That(_solver.PartOne(Sample), Is.EqualTo(4277556));
    }

    [Test]
    public void PartTwo_ReturnsRangeOfSampleValues()
    {
        Assert.That(_solver.PartTwo(Sample), Is.EqualTo(3263827));
    }
}
