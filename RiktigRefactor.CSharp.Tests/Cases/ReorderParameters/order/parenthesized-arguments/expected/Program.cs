using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Trace = [];

    static string Pair(int right, int left) => $"{left} {right}";

    static void Main()
    {
        var two = 2;
        Check(Pair(((two)), (Log("left", 1))), "1 2");
        Check(Pair(left: (Log("left", 3)), right: unchecked(Log("right", 4))), "3 4");
        CheckTrace("left,left,right");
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
