using System;

class Program
{
    static string Run(int points)
    {
        var result = "";
        /*|*/if (points == 16777216f)
        {
            result += "A";
        }
        if (points == 16777217f)
        {
            result += "B";
        }

        return result;
    }

    static void Main()
    {
        Check(Run(16777216), "AB");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
