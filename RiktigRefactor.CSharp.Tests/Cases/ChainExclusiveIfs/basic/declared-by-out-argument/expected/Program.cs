using System;

class Program
{
    static string Run(string text)
    {
        var result = "";
        _ = int.TryParse(text, out var points);
        if (points == 0)
        {
            result += "A";
        }
        else if (points == 1)
        {
            result += "B";
        }

        return result;
    }

    static void Main()
    {
        Check(Run("0") + Run("1") + Run("x"), "ABA");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
