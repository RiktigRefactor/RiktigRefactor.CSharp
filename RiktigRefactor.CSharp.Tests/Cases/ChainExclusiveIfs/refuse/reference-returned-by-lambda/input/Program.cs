using System;

delegate ref int Reference();

class Program
{
    static unsafe string Run(int points)
    {
        var result = "";
        Reference reference = () => ref points;
        /*|*/if (points == 0)
        {
            result += "A";
            reference() = 1;
        }
        if (points == 1)
        {
            result += "B";
        }

        return result;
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
