using System;

class Program
{
    static string Run(int points)
    {
        var result = "";
        if (points == 0)
        {
            result += "A";
        }
        else /*|*/if (points == 1)
        {
            result += "B";
        }
        if (points == 2)
        {
            result += "C";
        }

        return result;
    }

    static void Main()
    {
        Check(Run(0) + Run(1) + Run(2), "ABC");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
