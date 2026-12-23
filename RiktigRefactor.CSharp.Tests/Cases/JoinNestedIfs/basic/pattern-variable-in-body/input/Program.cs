using System;

class Program
{
    static string Describe(bool isShown, object value)
    {
        /*|*/if (isShown)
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
        Check(Describe(true, "x") + Describe(true, 1) + Describe(false, "x"), "xnonenone");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
