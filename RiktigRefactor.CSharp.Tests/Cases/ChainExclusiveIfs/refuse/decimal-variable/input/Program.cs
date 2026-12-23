using System;

class Program
{
    static string Run(decimal value)
    {
        var result = "";
        /*|*/if (value == 1)
        {
            result += "A";
        }
        if (value == 2)
        {
            result += "B";
        }

        return result;
    }

    static void Main()
    {
        Check(Run(1) + Run(2), "AB");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
