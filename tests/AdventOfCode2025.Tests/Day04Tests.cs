using AdventOfCode2025.Solutions;
using NUnit.Framework;

namespace AdventOfCode2025.Tests;

[TestFixture]
public class Day04Tests
{
    private readonly Day04 _solver = new();

    private static string[] Sample => InputLoader.Load(4, sample: true);

    [Test]
    public void PartOne_SumsSampleValues()
    {
        Assert.That(_solver.PartOne(Sample), Is.EqualTo(13));
    }

    [Test]
    public void PartTwo_ReturnsRangeOfSampleValues()
    {
        Assert.That(_solver.PartTwo(Sample), Is.EqualTo(43));
    }
}
