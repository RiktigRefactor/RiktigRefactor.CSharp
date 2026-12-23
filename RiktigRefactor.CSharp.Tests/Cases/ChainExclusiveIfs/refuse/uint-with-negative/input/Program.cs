using System;

class Program
{
    static string Run(uint points)
    {
        var result = "";
        /*|*/if (points == -1)
        {
            result += "A";
        }
        if (points == 1)
        {
            result += "B";
        }

        return result;
    }

    static void Main()
    {
        Check(Run(1) + Run(uint.MaxValue), "B");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
