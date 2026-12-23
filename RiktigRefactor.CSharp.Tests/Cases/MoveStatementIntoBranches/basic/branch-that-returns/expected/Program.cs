using System;

class Program
{
    static string Run(int points)
    {
        var result = "";
        if (points == 0)
        {
            result = "zero";
            result += "end";
        }
        else if (points == 1)
        {
            return "one";
        }
        else if (points == 2)
            throw new InvalidOperationException();
        else
        {
            result += "end";
        }

        return result;
    }

    static void Main()
    {
        Check(Run(0) + Run(1) + Run(3), "zeroendoneend");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
