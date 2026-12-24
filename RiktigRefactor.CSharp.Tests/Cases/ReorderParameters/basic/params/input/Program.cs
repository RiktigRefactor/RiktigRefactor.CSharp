using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Trace = [];

    static string /*|*/Join(string name, int level, params int[] values) => $"{name} {level} {string.Join('+', values)}";

    static void Main()
    {
        Check(Join("a", 1, 2, 3), "a 1 2+3");
        Check(Join("b", 4), "b 4 ");
        Check(Join("c", 5, [6, 7]), "c 5 6+7");
        Check(Join(Log("name", "d"), Log("level", 8), new[] { Log("value", 9) }), "d 8 9");
        Check(Join(Log("name", "e"), Log("level", 0)), "e 0 ");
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
