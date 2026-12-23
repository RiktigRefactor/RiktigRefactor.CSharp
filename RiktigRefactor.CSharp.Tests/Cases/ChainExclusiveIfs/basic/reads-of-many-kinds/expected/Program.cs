using System;

class Program
{
    static string Text(int value) => "<" + value + ">";

    static string Run(int points)
    {
        var result = "";
        if (points == 0)
        {
            var copy = points;
            var pair = (points, 5);
            var letters = new[] { "x", "y" };
            result += Text(points) + $"{points}" + points.ToString() + letters[points] + pair.points + copy;
            result += points switch
            {
                0 => "zero",
                _ => points > 1 ? "many" : points,
            };
            Func<bool> isZero = () => points is 0;
            switch (points)
            {
                case 0 when isZero():
                    result += nameof(points);
                    break;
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
        Check(Run(0) + Run(1), "<0>00x00zeropointsB");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
