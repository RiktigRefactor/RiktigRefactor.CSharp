using System;

class Program
{
    static string Run(string? name)
    {
        var result = "";
        /*|*/if (name == null)
        {
            result += "A";
        }
        if (name == "a")
        {
            result += "B";
        }

        return result;
    }

    static void Main()
    {
        Check(Run(null) + Run("a") + Run(new string('a', 1)) + Run("b"), "ABB");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
