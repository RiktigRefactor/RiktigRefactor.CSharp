using System;

class Program
{
    static string Run(int points)
    {
        var result = "";
        /*|*/if (points == 0)
        {
            result += "A";
        }
        else if (points == 0x10)
        {
            result += "B";
        }
        if (points == 1)
        {
            result += "C";
        }
        else if (points == 16)
        {
            result += "D";
        }

        return result;
    }

    static void Main()
    {
        Check(Run(0) + Run(16) + Run(1), "ABDC");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
