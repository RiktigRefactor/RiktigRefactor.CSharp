using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Trace = [];

    static string Join(int c, int a, int b) => $"{a}{b}{c}";

    static void Main()
    {
        Check(Join(a: Log("a", 1), b: Log("b", 2), c: Log("c", 3)), "123");
        Check(Join(a: Log("a", 1), b: 2, c: Log("c", 3)), "123");
        Check(Join(3, 1, Log("b", 2)), "123");
        CheckTrace("a,b,c,a,c,b");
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
