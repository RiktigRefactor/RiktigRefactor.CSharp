using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Log = [];

    static void Run(bool isLong)
    {
        if (isLong)
        {
            Log.Add("long");
        }
        else
        {
            Log.Add("short");
        }

        /*|*/_ = Note("end", true) is var isEnd;
    }

    static bool Note(string name, bool value)
    {
        Log.Add(name);
        return value;
    }

    static void Main()
    {
        Run(true);
        Run(false);
        Check(string.Join(",", Log), "long,end,short,end");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
