using System;

class Program
{
    static string Run(string first, string second)
    {
        var result = "";
        int points;
        _ = int.TryParse(first, out points);
        if (points == 0)
        {
            result += "A";
        }
        else if (points == 1)
        {
            result += "B";
            _ = int.TryParse(second, out points);
            result += points;
        }

        points++;
        return result;
    }

    static void Main()
    {
        Check(Run("0", "5") + Run("1", "5") + Run("x", "5"), "AB5A");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
