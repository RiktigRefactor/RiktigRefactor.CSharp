using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Log = [];

    static void Run(bool a, bool b, bool c)
    {
        if ((Note("a", a) && Note("b", b)))
        {
            if (Note("c", c))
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
        Run(true, true, true);
        Run(true, false, true);
        Run(true, true, false);
        Check(string.Join(",", Log), "a,b,c,body,a,b,a,b,c");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
