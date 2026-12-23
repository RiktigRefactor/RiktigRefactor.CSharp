using System;

class Program
{
    static int points;

    static string Run(out int value)
    {
        value = 0;
        var result = "";
        /*|*/if (value == 0)
        {
            result += "A";
            points = 1;
        }
        if (value == 1)
        {
            result += "B";
        }

        return result;
    }

    static void Main()
    {
        Check(Run(out points), "AB");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
