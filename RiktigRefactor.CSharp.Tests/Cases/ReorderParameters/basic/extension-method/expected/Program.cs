using System;
using System.Collections.Generic;

static class Text
{
    public static string Wrap(this string text, string suffix, string prefix) => prefix + text + suffix;
}

class Program
{
    static readonly List<string> Trace = [];

    static void Main()
    {
        Check("a".Wrap(")", "("), "(a)");
        Check(Text.Wrap("b", "]", "["), "[b]");
        Check(Text.Wrap(prefix: "<", suffix: ">", text: "c"), "<c>");
        Check("d".Wrap(prefix: Log("prefix", "{"), suffix: Log("suffix", "}")), "{d}");
        CheckTrace("prefix,suffix");
    }

    static T Log<T>(string name, T value)
    {
        Trace.Add(name);
        return value;
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }

    static void CheckTrace(string expected)
    {
        var actual = string.Join(",", Trace);
        Trace.Clear();
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
