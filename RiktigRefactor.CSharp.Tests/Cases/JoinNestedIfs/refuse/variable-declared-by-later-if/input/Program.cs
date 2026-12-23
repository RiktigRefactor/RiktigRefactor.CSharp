using System;

class Program
{
    static string Describe(bool isShown, object first, object second)
    {
        /*|*/if (isShown)
        {
            if (first is string text)
            {
                return text;
            }
        }

        if (second != null)
        {
            if (second is string text)
            {
                return text;
            }
        }

        return "none";
    }

    static void Main()
    {
        Check(Describe(true, "a", "b") + Describe(true, 1, "b") + Describe(true, 1, 2), "abnone");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
