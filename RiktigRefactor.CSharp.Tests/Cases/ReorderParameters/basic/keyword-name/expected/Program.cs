using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Trace = [];

    static string Describe(string name, string @class) => @class + " " + name;

    static void Main()
    {
        Check(Describe(@class: Log("class", "a"), name: Log("name", "b")), "a b");
        CheckTrace("class,name");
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
