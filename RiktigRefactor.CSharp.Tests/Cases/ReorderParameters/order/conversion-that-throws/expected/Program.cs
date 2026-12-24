using System;
using System.Collections.Generic;

record struct Percent(int Value)
{
    public static implicit operator Percent(int value) => value <= 100 ? new Percent(value) : throw new ArgumentException("Too much.");
}

class Program
{
    static readonly List<string> Trace = [];

    static string Pair(Percent right, int left) => $"{left} {right.Value}";

    static void Main()
    {
        var tooMuch = 200;
        try
        {
            Pair(left: Log("left", 1), right: tooMuch);
        }
        catch (ArgumentException)
        {
            Trace.Add("caught");
        }

        CheckTrace("left,caught");
    }

    static T Log<T>(string name, T value)
    {
        Trace.Add(name);
        return value;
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
