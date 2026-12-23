using System;

class Program
{
    static string text = "field";

    static string Run(bool isShown, object value)
    {
        var result = "none";
        /*|*/if (isShown && value is string text)
        {
            result = text;
        }

    #if TRACE_VALUES
        text = "after";
    #endif
        return result;
    }

    static void Main()
    {
        Check(Run(true, "x") + Run(false, "x") + text, "xnonefield");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
