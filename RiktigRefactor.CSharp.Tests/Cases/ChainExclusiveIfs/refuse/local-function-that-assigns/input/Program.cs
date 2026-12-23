using System;

class Program
{
    static string Run(int points)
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

        void Set() => points = 1;
        return result;
    }

    static void Main()
    {
        Check(Run(0) + Run(1), "ABB");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
