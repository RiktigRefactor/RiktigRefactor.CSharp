using System;

class Program
{
    static string Run(double value)
    {
        var result = "";
        /*|*/if (value == 9007199254740992)
        {
            result += "A";
        }
        if (value == 9007199254740993)
        {
            result += "B";
        }

        return result;
    }

    static void Main()
    {
        Check(Run(9007199254740992), "AB");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
