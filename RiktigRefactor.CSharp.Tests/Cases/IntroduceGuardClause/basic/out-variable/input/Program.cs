using System;
using System.Collections.Generic;
using System.Threading.Tasks;

class Program
{
    static void Run(List<string> log, string input)
    {
        /*|*/if (int.TryParse(input, out var number))
        {
            log.Add("parsed " + number);
        }
    }

    static void Main()
    {
        var log = new List<string>();
        Run(log, "42");
        Run(log, "x");
        Check(string.Join(",", log), "parsed 42");
    }

    static void Check(string actual, string expected)
    {
        if (actual.Replace("\r\n", "\n") != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
