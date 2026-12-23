using System;

struct Score
{
    public static implicit operator Score(int points) => default;

    public static int operator +(int points, Score score) => points;
}

static class Extensions
{
    public static void Deconstruct(this int points, out int tens, out int ones) => (tens, ones) = (points / 10, points % 10);

    public static CharEnumerator GetEnumerator(this int points) => points.ToString().GetEnumerator();
}

class Program
{
    static string Run(int points)
    {
        var result = "";
        if (points == 0)
        {
            Score score = points;
            result += points + score;
            result += points is (0, 0);
            foreach (var digit in points)
            {
                result += digit;
            }
        }
        else if (points == 1)
        {
            result += "B";
        }

        return result;
    }

    static void Main()
    {
        if (Run(0) + Run(1) != "0True0B")
        {
            throw new Exception(Run(0) + Run(1));
        }
    }
}
