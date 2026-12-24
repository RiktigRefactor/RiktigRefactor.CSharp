using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Trace = [];

    static string Read(out int value, string parsed) => (value = parsed.Length) + parsed;

    static void Main()
    {
        Check(Read(out var length, Log("text", "abc")) + length, "3abc3");
        CheckTrace("text");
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
