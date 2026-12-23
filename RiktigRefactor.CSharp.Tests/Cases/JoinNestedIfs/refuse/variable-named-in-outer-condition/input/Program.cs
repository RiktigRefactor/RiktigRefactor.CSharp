using System;

class Program
{
    static string text = "field";

    static string Run(object value)
    {
        /*|*/if (text.Length > 1)
        {
            if (value is string text)
            {
                return text;
            }
        }

        return "none";
    }

    static void Main()
    {
        Check(Run("x") + Run(1), "xnone");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
