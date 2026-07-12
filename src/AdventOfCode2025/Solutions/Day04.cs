namespace AdventOfCode2025.Solutions;

public class Day04 : ISolver
{
    public int Day => 4;
    private const char Paper = '@';

    public object PartOne(string[] input)
    {
        long sum = 0;

        for (int i = 0; i < input.Length; i++)
        {
            for (int j = 0; j < input[i].Length; j++)
            {
                if (!input[i][j].Equals(Paper))
                {
                    continue;
                }

                var neighbouringPapers = 0;

                if (i - 1 >= 0)
                {
                    if (j - 1 >= 0)
                    {
                        if (input[i-1][j-1].Equals(Paper)) neighbouringPapers++;
                    }

                    if (input[i-1][j].Equals(Paper)) neighbouringPapers++;

                    if (j + 1 < input[i].Length)
                    {
                        if (input[i-1][j+1].Equals(Paper)) neighbouringPapers++;
                    }
                }

                if (j - 1 >= 0)
                {
                    if (input[i][j-1].Equals(Paper)) neighbouringPapers++;
                }

                if (j + 1 < input[i].Length)
                {
                    if (input[i][j+1].Equals(Paper)) neighbouringPapers++;
                }

                if (i + 1 < input.Length)
                {
                    if (j - 1 >= 0)
                    {
                        if (input[i+1][j-1].Equals(Paper)) neighbouringPapers++;
                    }

                    if (input[i+1][j].Equals(Paper)) neighbouringPapers++;

                    if (j + 1 < input[i].Length)
                    {
                        if (input[i+1][j+1].Equals(Paper)) neighbouringPapers++;
                    }
                }

                if (neighbouringPapers < 4)
                {
                    sum++;
                }
            }
        }

        return sum;
    }

    public object PartTwo(string[] input)
    {
        long sum = 0;
        int partialSum;
        var removableRolls = new List<(int i, int j)>();
        var map = new char[input.Length, input[0].Length];
        for (var i = 0; i < input.Length; i++)
        {
            for (var j = 0; j < input[0].Length; j++)
            {
                map[i, j] = input[i][j];
            }
        }

        do
        {
            partialSum = 0;
            for (int i = 0; i < map.GetLength(0); i++)
            {
                for (int j = 0; j < map.GetLength(1); j++)
                {
                    if (!map[i, j].Equals(Paper))
                    {
                        continue;
                    }

                    var neighbouringPapers = 0;

                    if (i - 1 >= 0)
                    {
                        if (j - 1 >= 0)
                        {
                            if (map[i - 1, j - 1].Equals(Paper)) neighbouringPapers++;
                        }

                        if (map[i - 1, j].Equals(Paper)) neighbouringPapers++;

                        if (j + 1 < map.GetLength(1))
                        {
                            if (map[i - 1, j + 1].Equals(Paper)) neighbouringPapers++;
                        }
                    }

                    if (j - 1 >= 0)
                    {
                        if (map[i, j - 1].Equals(Paper)) neighbouringPapers++;
                    }

                    if (j + 1 < map.GetLength(1))
                    {
                        if (map[i, j + 1].Equals(Paper)) neighbouringPapers++;
                    }

                    if (i + 1 < map.GetLength(0))
                    {
                        if (j - 1 >= 0)
                        {
                            if (map[i + 1, j - 1].Equals(Paper)) neighbouringPapers++;
                        }

                        if (map[i + 1, j].Equals(Paper)) neighbouringPapers++;

                        if (j + 1 < map.GetLength(1))
                        {
                            if (map[i + 1, j + 1].Equals(Paper)) neighbouringPapers++;
                        }
                    }

                    if (neighbouringPapers < 4)
                    {
                        removableRolls.Add((i, j));
                        partialSum++;
                    }
                }
            }

            foreach (var roll in removableRolls)
            {
                map[roll.i, roll.j] = '.';
            }

            removableRolls.Clear();
            sum += partialSum;

        } while (partialSum > 0);

        return sum;
    }
}