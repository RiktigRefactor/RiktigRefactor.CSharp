using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Trace = [];

    static string /*|*/Join(string name, int level, params int[] values) => $"{name} {level} {string.Join('+', values)}";

    static void Main()
    {
        Check(Join(Log("name", "a"), Log("level", 1), 2, 3), "a 1 2+3");
        Check(Join("b", 2, 3), "b 2 3");
        Check(Join(Log("name", "c"), Log("level", 4), 5), "c 4 5");
        CheckTrace("name,level,name,level");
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
