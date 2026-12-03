using System;
using System.Collections.Generic;
using System.Threading.Tasks;

class Program
{
    static void Run(List<string> log, double value)
    {
        /*|*/if (value < 1.0)
        {
            log.Add("small");
        }
    }

    static void Main()
    {
        var log = new List<string>();
        Run(log, 0.5);
        Run(log, 2.0);
        Run(log, double.NaN);
        Check(string.Join(",", log), "small");
    }

    static void Check(string actual, string expected)
    {
        if (actual.Replace("\r\n", "\n") != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
