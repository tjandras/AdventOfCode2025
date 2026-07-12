using AdventOfCode2025.Solutions;
using NUnit.Framework;

namespace AdventOfCode2025.Tests;

[TestFixture]
public class Day03Tests
{
    private readonly Day03 _solver = new();

    private static string[] Sample => InputLoader.Load(3, sample: true);

    [Test]
    public void PartOne_SumsSampleValues()
    {
        Assert.That(_solver.PartOne(Sample), Is.EqualTo(357));
    }

    [Test]
    public void PartTwo_ReturnsRangeOfSampleValues()
    {
        Assert.That(_solver.PartTwo(Sample), Is.EqualTo(3121910778619));
    }
}
