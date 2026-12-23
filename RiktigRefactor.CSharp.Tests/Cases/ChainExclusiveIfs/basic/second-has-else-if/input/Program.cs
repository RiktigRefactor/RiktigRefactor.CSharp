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
        if (points == 1)
        {
            result += "Fifteen";
        }
        else if (points == 2)
        {
            result += "Thirty";
        }

        return result;
    }

    static void Main()
    {
        Check(Run(0) + Run(1) + Run(2) + Run(3), "LoveFifteenThirty");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
