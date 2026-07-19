using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode2025.Solutions;

public class Day06 : ISolver
{
    public int Day => 6;

    public object PartOne(string[] input)
    {
        long sum = 0;
        var data = new Dictionary<int, Stack<string>>();

        for (int i = 0; i < input.Length - 1; i++)
        {
            var p = Regex.Replace(input[i].Trim(), @"[^0-9]+", ",");
            var parts = p.Split(",");
            for (int j = 0; j < parts.Length; j++)
            {
                if (string.IsNullOrWhiteSpace(parts[j]))
                {
                    continue;
                }

                if (i == 0)
                {
                    data[j] = new Stack<string>();
                }

                data[j].Push(parts[j]);
            }
        }
        var operations = Regex.Replace(input[^1].Trim(), @"[^\+\*]+", ",").Split(",");
        for (int i = 0; i < operations.Length; i++)
        {
            data[i].Push(operations[i]);
        }

        foreach (var puzzle in data.Values)
        {
            var operation = puzzle.Pop();
            switch (operation)
            {
                case "+":
                    sum += Add(puzzle);
                    break;
                case "*":
                    sum += Multiply(puzzle);
                    break;
            }
        }

        return sum;
    }

    public object PartTwo(string[] input)
    {
        long sum = 0;
        var rows = input.Length;
        var rowLength = input[0].Length;
        var counter = 0;
        var data = new Dictionary<int, Stack<string>>();
        data[counter] = new Stack<string>();
        var builder = new StringBuilder();

        for (var i = rowLength - 1; i >= 0; i--)
        {
            for (var j = 0; j < rows - 1; j++)
            {
                builder.Append(input[j][i]);
            }

            var number = builder.ToString().Trim();

            if (string.IsNullOrWhiteSpace(number))
            {
                data[counter].Push(input[rows - 1][i + 1].ToString());
                data[++counter] = new Stack<string>();
            }
            else
            {
                data[counter].Push(number);
            }

            builder.Clear();
        }

        data[counter].Push(input[rows - 1][0].ToString());

        foreach (var puzzle in data.Values)
        {
            var operation = puzzle.Pop();
            switch (operation)
            {
                case "+":
                    sum += Add(puzzle);
                    break;
                case "*":
                    sum += Multiply(puzzle);
                    break;
            }
        }

        return sum;
    }

    private long Add(Stack<string> data)
    {
        if (!data.TryPop(out var temp))
        {
            return 0;
        }

        var result = long.Parse(temp);
        while (data.TryPop(out temp))
        {
            result += long.Parse(temp);
        }

        return result;
    }

    private long Multiply(Stack<string> data)
    {
        if (!data.TryPop(out var temp))
        {
            return 0;
        }

        var result = long.Parse(temp);
        while (data.TryPop(out temp))
        {
            result *= long.Parse(temp);
        }

        return result;
    }
}