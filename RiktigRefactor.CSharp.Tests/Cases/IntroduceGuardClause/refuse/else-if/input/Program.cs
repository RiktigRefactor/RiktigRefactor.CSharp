using System;
using System.Collections.Generic;
using System.Threading.Tasks;

class Program
{
    static void Run(List<string> log, int number)
    {
        if (number == 1)
        {
            log.Add("one");
        }
        else /*|*/if (number == 2)
        {
            log.Add("two");
        }
    }

    static void Main()
    {
        var log = new List<string>();
        Run(log, 1);
        Run(log, 2);
        Check(string.Join(",", log), "one,two");
    }

    static void Check(string actual, string expected)
    {
        if (actual.Replace("\r\n", "\n") != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
