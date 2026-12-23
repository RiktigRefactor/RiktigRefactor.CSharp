using System;

class Program
{
    static string Run(int points, bool isBonus)
    {
        var result = "none";
        if (points == 0)
        {
            result = "zero";
        }
        else /*|*/if (points > 3)
        {
            if (isBonus)
            {
                result = "bonus";
            }
        }

        return result;
    }

    static void Main()
    {
        Check(Run(0, true) + Run(4, true) + Run(4, false), "zerobonusnone");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
