using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Log = [];

    static string Run(bool a, bool b)
    {
        /*|*/if (a)
        {
            if (b)
            {
    #if TRACE_VALUES
                Log.Add("trace");
    #endif
                return "body";
            }
        }

        return "none";
    }

    static void Main()
    {
        Check(Run(true, true) + Run(true, false), "bodynone");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
