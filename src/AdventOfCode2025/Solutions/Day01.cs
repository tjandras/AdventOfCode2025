namespace AdventOfCode2025.Solutions;

public sealed class Day01 : ISolver
{
    public int Day => 1;

    public object PartOne(string[] input)
    {
        var result = 0;
        var position = 50;

        foreach (var step in input)
        {
            var direction = step[0];
            var count = int.Parse(step[1..]);
            switch (direction)
            {
                case 'L':
                    position = StepLeft(position, count).Position;
                    break;
                case 'R':
                    position = StepRight(position, count).Position;
                    break;
            }

            if (position == 0)
            {
                result++;
            }
        }

        return result;
    }

    public object PartTwo(string[] input)
    {
        var result = 0;
        var position = 50;

        foreach (var step in input)
        {
            var direction = step[0];
            var count = int.Parse(step[1..]);
            (int Position, int Rotation) output;
            switch (direction)
            {
                case 'L':
                    output = StepLeft(position, count);
                    position = output.Position;
                    result += output.Rotation;
                    break;
                case 'R':
                    output = StepRight(position, count);
                    position = output.Position;
                    result += output.Rotation;
                    break;
            }
        }

        return result;
    }

    private static (int Position, int Rotation) StepLeft(int position, int steps)
    {
        var rotation = 0;
        var newPosition = position - steps;
        if (newPosition <= 0)
        {
            if (position != 0) rotation++;
            rotation += Math.Abs(newPosition / 100);
            var remainingSteps = Math.Abs(newPosition % 100);
            newPosition = remainingSteps == 0 ? 0 : 100 - remainingSteps;
        }

        return (newPosition, rotation);
    }

    private static (int Position, int Rotation) StepRight(int position, int steps)
    {
        int rotation = 0;
        var newPosition = position + steps;
        if (newPosition >= 100)
        {
            rotation += newPosition / 100;
            newPosition %= 100;
        }

        return (newPosition, rotation);
    }
}
