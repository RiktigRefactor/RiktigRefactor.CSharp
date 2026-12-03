using System;
using System.Collections.Generic;
using System.Threading.Tasks;

class Program
{
    static bool Note(List<string> trace, string name, bool value)
    {
        trace.Add(name);
        return value;
    }

    static void Run(List<string> trace, bool first, bool second)
    {
        /*|*/if (Note(trace, "first", first) && Note(trace, "second", second))
        {
            trace.Add("body");
        }
    }

    static void Main()
    {
        var trace = new List<string>();
        Run(trace, true, true);
        Run(trace, true, false);
        Run(trace, false, true);
        Check(string.Join(",", trace), "first,second,body,first,second,first");
    }

    static void Check(string actual, string expected)
    {
        if (actual.Replace("\r\n", "\n") != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
