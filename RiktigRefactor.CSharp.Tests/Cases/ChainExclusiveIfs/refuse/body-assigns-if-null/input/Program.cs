using System;

class Program
{
    static string Run(int? points)
    {
        var result = "";
        /*|*/if (points == null)
        {
            result += "A";
            points ??= 1;
        }
        if (points == 1)
        {
            result += "B";
        }

        return result;
    }

    static void Main()
    {
        Check(Run(null) + Run(1), "ABB");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
