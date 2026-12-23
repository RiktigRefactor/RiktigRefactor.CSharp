using System;

class Program
{
    static string Run(object? value)
    {
        var result = "";
        /*|*/if (value == null)
        {
            result += "A";
        }
        if (value == (object)"a")
        {
            result += "B";
        }

        return result;
    }

    static void Main()
    {
        Check(Run(null) + Run("a"), "AB");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
