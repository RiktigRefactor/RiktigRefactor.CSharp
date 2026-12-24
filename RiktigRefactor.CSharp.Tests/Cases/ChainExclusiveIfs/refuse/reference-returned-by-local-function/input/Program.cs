using System;

class Program
{
    static unsafe string Run(int points)
    {
        var result = "";
        /*|*/if (points == 0)
        {
            result += "A";
            Points() = 1;
        }
        if (points == 1)
        {
            result += "B";
        }

        return result;

        ref int Points() => ref points;
    }

    static void Main() => Check(Run(0) + Run(1), "ABB");

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
