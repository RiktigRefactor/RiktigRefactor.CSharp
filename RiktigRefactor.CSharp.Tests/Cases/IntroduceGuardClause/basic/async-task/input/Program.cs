using System;
using System.Collections.Generic;
using System.Threading.Tasks;

class Program
{
    static async Task Work(List<string> log, bool go)
    {
        log.Add("start");
        await Task.Yield();
        /*|*/if (go)
        {
            log.Add("went");
        }
    }

    static void Main()
    {
        var log = new List<string>();
        Work(log, true).GetAwaiter().GetResult();
        Work(log, false).GetAwaiter().GetResult();
        Check(string.Join(",", log), "start,went,start");
    }

    static void Check(string actual, string expected)
    {
        if (actual.Replace("\r\n", "\n") != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
