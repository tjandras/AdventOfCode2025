using System.Text.RegularExpressions;

namespace AdventOfCode2025.Solutions;

public class Day02 : ISolver
{
    public int Day => 2;

    public object PartOne(string[] input)
    {
        var ranges = input[0].Split(",");
        long sum = 0;

        foreach (var range in ranges)
        {
            var rangeEnds = range.Split('-');
            var start = long.Parse(rangeEnds[0]);
            var end = long.Parse(rangeEnds[1]);

            for (var i = start; i <= end; i++)
            {
                var id = i.ToString();
                var length = id.Length;
                if (length % 2 == 1)
                {
                    continue;
                }

                var halfLength = id.Length / 2;
                if (id[..halfLength] == id[halfLength..])
                {
                    sum += i;
                }
            }
        }

        return sum;
    }

    public object PartTwo(string[] input)
    {
        var ranges = input[0].Split(",");
        long sum = 0;

        foreach (var range in ranges)
        {
            var rangeEnds = range.Split('-');
            var start = long.Parse(rangeEnds[0]);
            var end = long.Parse(rangeEnds[1]);

            for (var i = start; i <= end; i++)
            {
                var id = i.ToString();
                var length = id.Length;

                for (int j = 1; j <= length / 2; j++)
                {
                    var s = id[..j];
                    var partToCheck = id[j..];
                    var pattern = $"^({Regex.Escape(s)})+$";
                    var match = Regex.Match(partToCheck, pattern);
                    if (match.Success)
                    {
                        sum += i;
                        break;
                    }
                }
            }
        }

        return sum;
    }
}