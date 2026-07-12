namespace AdventOfCode2025.Solutions;

public class Day03 : ISolver
{
    public int Day => 3;

    public object PartOne(string[] input)
    {
        long sum = 0;
        foreach (var numbers in input)
        {
            int max1 = -1;
            int max1Pos = -1;
            int max2 = -1;

            for (var i = 0; i < numbers.Length - 1; i++)
            {
                var n = numbers[i] - '0';
                if (n > max1)
                {
                    max1 = n;
                    max1Pos = i;
                }
            }

            for (int i = max1Pos + 1; i < numbers.Length; i++)
            {
                var n = numbers[i] - '0';
                if (n > max2)
                {
                    max2 = n;
                }
            }

            var result = max1*10 + max2;
            sum += result;
        }


        return sum;
    }

    public object PartTwo(string[] input)
    {
        long sum = 0;

        foreach (var numbers in input)
        {
            var slots = new int[12];
            var position = 0;
            var start = 0;
            var end = numbers.Length - 12;
            while (position < 12)
            {
                var searchResult = Search(numbers, start, end);
                slots[position] = searchResult.max;
                start = searchResult.maxPos + 1;
                end++;
                position++;
            }

            var joltage = long.Parse(string.Join("", slots));
            sum += joltage;
        }

        return sum;
    }

    private (int max, int maxPos) Search(string pile, int startPos, int endPos)
    {
        var max = -1;
        var maxPos = -1;

        for (int i = startPos; i <= endPos; i++)
        {
            var n = pile[i] - '0';
            if (n > max)
            {
                max = n;
                maxPos = i;
            }
        }

        return (max, maxPos);
    }
}