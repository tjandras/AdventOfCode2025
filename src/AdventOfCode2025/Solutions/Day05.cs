namespace AdventOfCode2025.Solutions;

public class Day05 : ISolver
{
    public int Day => 5;

    public object PartOne(string[] input)
    {
        long sum = 0;
        var i = 0;
        var intervals = new List<(long start, long end)>();

        while (!string.IsNullOrWhiteSpace(input[i]))
        {
            var parts =  input[i].Split('-');
            intervals.Add((long.Parse(parts[0]), long.Parse(parts[1])));
            i++;
        }

        i++;
        intervals.Sort((a, b) => a.start.CompareTo(b.start));

        var ids = new List<long>();
        for (; i < input.Length; i++)
        {
            ids.Add(long.Parse(input[i]));
        }

        ids.Sort((a, b) => a.CompareTo(b));

        var currentPosition = 0;
        foreach (var id in ids)
        {
            while (id > intervals[currentPosition].end)
            {
                currentPosition++;
                if (currentPosition >= intervals.Count) break;
            }

            if (currentPosition >= intervals.Count) break;
            if (id >= intervals[currentPosition].start && id <= intervals[currentPosition].end) sum++;
        }

        return sum;
    }

    public object PartTwo(string[] input)
    {
        long sum = 0;
        var i = 0;
        var intervals = new List<(long start, long end)>();
        var result = new List<(long start, long end)>();

        while (!string.IsNullOrWhiteSpace(input[i]))
        {
            var parts =  input[i].Split('-');
            intervals.Add((long.Parse(parts[0]), long.Parse(parts[1])));
            i++;
        }

        intervals.Sort((a, b) => a.start.CompareTo(b.start));
        result.Add((intervals[0].start, intervals[0].end));

        for (int j = 1; j < intervals.Count; j++)
        {
            var currentInterval = intervals[j];
            var previousInterval = result.Last();

            if (currentInterval.start > previousInterval.end)
            {
                result.Add(currentInterval);
            }
            else
            {
                if (currentInterval.end <= previousInterval.end)
                {
                    continue;
                }

                previousInterval.end = currentInterval.end;
                var newInterval = (previousInterval.start, currentInterval.end);
                result.RemoveAt(result.Count - 1);
                result.Add(newInterval);
            }
        }

        foreach (var range in result)
        {
            sum += range.end - range.start + 1;
        }

        return sum;
    }
}