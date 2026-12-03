using System;
using System.Collections.Generic;
using System.Threading.Tasks;

class Program
{
    static void Greet(List<string> log, bool quiet)
    {
        /*|*/if (!quiet)
        {
            log.Add("hello");
        }
    }

    static void Main()
    {
        var log = new List<string>();
        Greet(log, false);
        Greet(log, true);
        Check(string.Join(",", log), "hello");
    }

    static void Check(string actual, string expected)
    {
        if (actual.Replace("\r\n", "\n") != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
