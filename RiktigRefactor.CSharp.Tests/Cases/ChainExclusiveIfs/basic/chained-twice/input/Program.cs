using System;

class Program
{
    static string Run(int points)
    {
        var result = "";
        /*|*/if (points == 0)
        {
            result += "Love";
        }
        else if (points == 1)
        {
            result += "Fifteen";
        }
        else if (points == 2)
        {
            result += "Thirty";
        }

        if (points == 3)
        {
            result += "Forty";
        }

        return result;
    }

    static void Main()
    {
        Check(Run(0) + Run(1) + Run(2) + Run(3) + Run(4), "LoveFifteenThirtyForty");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
