using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Trace = [];

    static int Minus(int right, int left) => Log($"{left}-{right}", left - right);

    static void Main()
    {
        Check(Minus(1, Minus(2, 9)), 6);
        Check(Minus(Minus(4, Minus(3, 8)), 10), 9);
        Check(Minus(left: Minus(1, 7), right: Minus(3, 5)), 4);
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
