using System;

class Program
{
    static string Run(byte points)
    {
        var result = "";
        /*|*/if (points == 255)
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
        Check(Run(255) + Run(1) + Run(0), "AB");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
