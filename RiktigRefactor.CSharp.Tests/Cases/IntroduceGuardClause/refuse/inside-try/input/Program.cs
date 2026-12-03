using System;
using System.Collections.Generic;
using System.Threading.Tasks;

class Program
{
    static void Run(List<string> log, bool go)
    {
        try
        {
            log.Add("try");
            /*|*/if (go)
            {
                log.Add("went");
            }
        }
        finally
        {
            log.Add("finally");
        }
    }

    static void Main()
    {
        var log = new List<string>();
        Run(log, true);
        Check(string.Join(",", log), "try,went,finally");
    }

    static void Check(string actual, string expected)
    {
        if (actual.Replace("\r\n", "\n") != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
