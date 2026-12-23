using System;

class Program
{
    static string Run(int points, bool isShown)
    {
        var result = "";
        /*|*/if (points == 0)
            if (isShown)
                result += "A";
        if (points == 1)
            result += "B";

        return result;
    }

    static void Main()
    {
        Check(Run(0, true) + Run(1, true) + Run(1, false), "ABB");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
