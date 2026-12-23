using System;

class Program
{
    enum Color
    {
        Red = 1,
        Crimson = 1,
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
        Check(Run(Color.Red), "AB");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
