using AdventOfCode2025.Solutions;
using NUnit.Framework;

namespace AdventOfCode2025.Tests;

[TestFixture]
public class Day05Tests
{
    private readonly Day05 _solver = new();

    private static string[] Sample => InputLoader.Load(5, sample: true);

    [Test]
    public void PartOne_SumsSampleValues()
    {
        Assert.That(_solver.PartOne(Sample), Is.EqualTo(3));
    }

    [Test]
    public void PartTwo_ReturnsRangeOfSampleValues()
    {
        Assert.That(_solver.PartTwo(Sample), Is.EqualTo(14));
    }
}
