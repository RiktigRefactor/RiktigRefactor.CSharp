using System;

class Program
{
    static string Run()
    {
        var result = "";
        var points = 0;
        var other = 5;
        while (points < 3)
        {
            /*|*/if (points == 0)
            {
                result += "A" + points.ToString();
            }
            if (points == 1)
            {
                result += "B";
                points += 0;
            }

            (points, other) = (points + 1, points);
        }

        return result + other;
    }

    static void Main()
    {
        Check(Run(), "A0B2");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
