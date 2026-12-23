using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Log = [];

    static void Run(bool first, bool second)
    {
        /*|*/if (Note("first", first))
        {
            if (Note("second", second))
            {
                Log.Add("body");
            }
        }
    }

    static bool Note(string name, bool value)
    {
        Log.Add(name);
        return value;
    }

    static void Main()
    {
        Run(true, true);
        Run(true, false);
        Run(false, true);
        Check(string.Join(",", Log), "first,second,body,first,second,first");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
