using System;

class Program
{
    static string Run(int points)
    {
        var result = "";
        Action set = () => points = 1;
        Action run = () =>
        {
            /*|*/if (points == 0)
            {
                result += "A";
                set();
            }
            if (points == 1)
            {
                result += "B";
            }
        };
        run();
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
