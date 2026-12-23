using System;

class Program
{
    static string Describe(object value)
    {
        /*|*/if (value is string text)
        {
            if (text.Length > 1)
            {
                return text;
            }
        }

        return "none";
    }

    static void Main()
    {
        Check(Describe("long") + Describe("s") + Describe(1), "longnonenone");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
