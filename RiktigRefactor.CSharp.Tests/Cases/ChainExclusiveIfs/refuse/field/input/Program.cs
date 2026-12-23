using System;

class Program
{
    static int points;

    static void Set() => points = 1;

    static string Run()
    {
        var result = "";
        /*|*/if (points == 0)
        {
            result += "A";
            Set();
        }
        if (points == 1)
        {
            result += "B";
        }

        return result;
    }

    static void Main()
    {
        Check(Run(), "AB");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
