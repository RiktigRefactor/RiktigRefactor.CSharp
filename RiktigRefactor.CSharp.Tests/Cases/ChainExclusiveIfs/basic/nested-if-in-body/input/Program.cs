using System;

class Program
{
    static string Run(int points, bool isShown)
    {
        var result = "";
        /*|*/if (points == 0)
        {
            if (isShown)
            {
                result += "shown";
            }
        }
        if (points == 1)
        {
            result += "one";
        }

        return result;
    }

    static void Main()
    {
        Check(Run(0, true) + Run(0, false) + Run(1, true), "shownone");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
