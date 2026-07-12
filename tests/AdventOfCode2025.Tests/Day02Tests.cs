using AdventOfCode2025.Solutions;
using NUnit.Framework;

namespace AdventOfCode2025.Tests;

[TestFixture]
public class Day02Tests
{
    private readonly Day02 _solver = new();

    private static string[] Sample => InputLoader.Load(2, sample: true);

    [Test]
    public void PartOne_SumsSampleValues()
    {
        Assert.That(_solver.PartOne(Sample), Is.EqualTo(1227775554));
    }

    [Test]
    public void PartTwo_ReturnsRangeOfSampleValues()
    {
        Assert.That(_solver.PartTwo(Sample), Is.EqualTo(4174379265));
    }
}
