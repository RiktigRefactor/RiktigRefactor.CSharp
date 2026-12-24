using System;
using System.Collections.Generic;

class Route(string name)
{
    public string /*|*/Between(int from, int to) => $"{name}: {from} -> {to}";
}

class Program
{
    static readonly List<string> Trace = [];

    static Route Next(string name) => Log(name, new Route(name));

    static void Main()
    {
        Check(Next("a").Between(1, 2), "a: 1 -> 2");
        Check(new Route("b")?.Between(3, 4)!, "b: 3 -> 4");
        CheckTrace("a");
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
