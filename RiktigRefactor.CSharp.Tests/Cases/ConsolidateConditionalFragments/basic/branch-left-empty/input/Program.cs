using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Log = [];

    static void Run(int points)
    {
        /*|*/if (points == 0)
        {
            Log.Add("end");
        }
        else if (Note("tested", points == 1))
        {
            Log.Add("one");
            Log.Add("end");
        }
        else
        {
            Log.Add("end");
        }
    }

    static bool Note(string name, bool value)
    {
        Log.Add(name);
        return value;
    }

    static void Main()
    {
        Run(0);
        Run(1);
        Run(2);
        Check(string.Join(",", Log), "end,tested,one,end,tested,end");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
