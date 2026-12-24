using System;

static class Text
{
    extension(string text)
    {
        public string /*|*/Wrap(string prefix, string suffix) => prefix + text + suffix;
    }
}

class Program
{
    static void Main()
    {
        Check("a".Wrap("(", ")"), "(a)");
        Check(Text.Wrap("b", "[", "]"), "[b]");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
