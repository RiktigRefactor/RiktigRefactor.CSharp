using System;
using System.Collections.Generic;
using System.Threading.Tasks;

class Program
{
    static bool Ready() => true;

    static void Run(List<string> log)
    {
        /*|*/if (Ready())
        {
            bool Ready() => false;
            log.Add("ran " + Ready());
        }
    }

    static void Main()
    {
        var log = new List<string>();
        Run(log);
        Check(string.Join(",", log), "ran False");
    }

    static void Check(string actual, string expected)
    {
        if (actual.Replace("\r\n", "\n") != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
