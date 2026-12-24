using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Trace = [];

    static string Join(int level, string name, params int[] values) => $"{name} {level} {string.Join('+', values)}";

    static void Main()
    {
        Check(Join(1, "a", 2, 3), "a 1 2+3");
        Check(Join(4, "b"), "b 4 ");
        Check(Join(5, "c", [6, 7]), "c 5 6+7");
        Check(Join(name: Log("name", "d"), level: Log("level", 8), values: new[] { Log("value", 9) }), "d 8 9");
        Check(Join(name: Log("name", "e"), level: Log("level", 0)), "e 0 ");
        CheckTrace("name,level,value,name,level");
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
