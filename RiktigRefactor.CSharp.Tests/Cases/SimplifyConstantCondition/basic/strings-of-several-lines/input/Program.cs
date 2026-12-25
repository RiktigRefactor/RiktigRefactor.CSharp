using System;

class Program
{
    static void Main()
    {
        var text = "";
        /*|*/if (true)
        {
            text += @"a
                b";
            text += $"""
                c
                  d
                """;
        }

        Check(text.Replace("\r", ""), "a\n                b" + "c\n  d");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
