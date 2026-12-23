using System;

class Program
{
    static string Describe(object value)
    {
        var result = "";
        if (value is string text)
        {
            if (text.Length > 1)
            {
                result = text;
            }
        }

        text = "after";
        return result + text;
    }

    static void Main()
    {
        Check(Describe("long") + Describe("s") + Describe(1), "longafterafterafter");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
