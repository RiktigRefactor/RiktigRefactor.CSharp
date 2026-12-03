using System;
using System.Collections.Generic;
using System.Threading.Tasks;

class Program
{
    static void Run(List<string> log, bool first, bool second)
    {
        /*|*/if (first || second)
        {
            log.Add("ran");
        }
    }

    static void Main()
    {
        var log = new List<string>();
        Run(log, false, false);
        Run(log, true, false);
        Run(log, false, true);
        Check(string.Join(",", log), "ran,ran");
    }

    static void Check(string actual, string expected)
    {
        if (actual.Replace("\r\n", "\n") != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
