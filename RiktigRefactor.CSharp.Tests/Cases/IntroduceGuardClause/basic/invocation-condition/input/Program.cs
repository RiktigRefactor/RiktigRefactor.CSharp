using System;
using System.Collections.Generic;
using System.Threading.Tasks;

class Program
{
    static bool IsReady(int count) => count > 1;

    static void Run(List<string> log, int count)
    {
        /*|*/if (IsReady(count))
        {
            log.Add("ran " + count);
        }
    }

    static void Main()
    {
        var log = new List<string>();
        Run(log, 1);
        Run(log, 2);
        Check(string.Join(",", log), "ran 2");
    }

    static void Check(string actual, string expected)
    {
        if (actual.Replace("\r\n", "\n") != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
