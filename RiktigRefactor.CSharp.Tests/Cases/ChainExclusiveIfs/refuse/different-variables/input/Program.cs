using System;

class Program
{
    static string Run(int points, int games)
    {
        var result = "";
        /*|*/if (points == 0)
        {
            result += "A";
        }
        if (games == 1)
        {
            result += "B";
        }

        return result;
    }

    static void Main()
    {
        Check(Run(0, 1), "AB");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
