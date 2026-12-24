using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Trace = [];

    static int /*|*/Minus(int left, int right) => Log($"{left}-{right}", left - right);

    static void Main()
    {
        Check(Minus(Minus(9, 2), 1), 6);
        Check(Minus(10, Minus(Minus(8, 3), 4)), 9);
        Check(Minus(Minus(7, 1), Minus(5, 3)), 4);
        CheckTrace("9-2,7-1,8-3,5-4,10-1,7-1,5-3,6-2");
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
