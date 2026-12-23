using System;

class Program
{
    enum Color
    {
        Red = 1,
    #if ONE_RED
        Crimson = 1,
    #else
        Crimson = 2,
    #endif
    }

    static string Run(Color color)
    {
        var result = "";
        /*|*/if (color == Color.Red)
        {
            result += "A";
        }
        if (color == Color.Crimson)
        {
            result += "B";
        }

        return result;
    }

    static void Main()
    {
        Check(Run(Color.Red) + Run(Color.Crimson), "AB");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
