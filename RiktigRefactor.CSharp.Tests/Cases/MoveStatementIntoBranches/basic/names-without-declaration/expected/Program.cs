using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Log = [];

    static void Run(bool isLong, dynamic value)
    {
        if (isLong)
        {
            Log.Add("long");
            _ = Note(nameof(value) + value.ToString() + int.TryParse("5", out _), true);
        }
        else
        {
            Log.Add("short");
            _ = Note(nameof(value) + value.ToString() + int.TryParse("5", out _), true);
        }
    }

    static bool Note(string name, bool value)
    {
        Log.Add(name);
        return value;
    }

    static void Main()
    {
        Run(true, 1);
        Run(false, 2);
        Check(string.Join(",", Log), "long,value1True,short,value2True");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
