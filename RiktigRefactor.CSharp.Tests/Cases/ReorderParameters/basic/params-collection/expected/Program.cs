using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Trace = [];

    static string Join(int level, string name, params ReadOnlySpan<int> values) => $"{name} {level} {values.Length}";

    static void Main()
    {
        Check(Join(1, "a", 2, 3), "a 1 2");
        Check(Join(4, "b"), "b 4 0");
        Check(Join(name: Log("name", "c"), level: Log("level", 5), values: [6]), "c 5 1");
        CheckTrace("name,level");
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
