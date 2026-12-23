using System;

class Program
{
    enum Color
    {
        Red,
        Green,
    }

    static string Run(Color color)
    {
        var result = "";
        /*|*/if (color == Color.Red)
        {
            result += "A";
        }
        if (color == Color.Green)
        {
            result += "B";
        }

        return result;
    }

    static void Main()
    {
        Check(Run(Color.Red) + Run(Color.Green) + Run((Color)7), "AB");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
