using System;

class Program
{
    static string Run(int? points)
    {
        var result = "";
        /*|*/if (points == null)
        {
            result += "A";
        }
        if (points == 0)
        {
            result += "B";
        }

        return result;
    }

    static void Main()
    {
        Check(Run(null) + Run(0) + Run(1), "AB");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
