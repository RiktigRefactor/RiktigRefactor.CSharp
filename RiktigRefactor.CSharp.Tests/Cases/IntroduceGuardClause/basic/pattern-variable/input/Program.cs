using System;
using System.Collections.Generic;
using System.Threading.Tasks;

class Program
{
    static void Run(List<string> log, object value)
    {
        /*|*/if (value is string text)
        {
            log.Add(text);
        }
    }

    static void Main()
    {
        var log = new List<string>();
        Run(log, "hi");
        Run(log, 3);
        Check(string.Join(",", log), "hi");
    }

    static void Check(string actual, string expected)
    {
        if (actual.Replace("\r\n", "\n") != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
