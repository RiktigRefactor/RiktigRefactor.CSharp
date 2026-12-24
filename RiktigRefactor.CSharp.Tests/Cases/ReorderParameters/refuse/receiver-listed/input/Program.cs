using System;

static class Text
{
    public static string /*|*/Wrap(this string text, string prefix) => prefix + text;
}

class Program
{
    static void Main()
    {
        Check("a".Wrap("("), "(a");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
