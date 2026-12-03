using System;
using System.Collections.Generic;
using System.Threading.Tasks;

class Program
{
    static async Task<int> Work(List<string> log, bool go)
    {
        await Task.Yield();
        /*|*/if (go)
        {
            log.Add("went");
        }
        return 1;
    }

    static void Main()
    {
        var log = new List<string>();
        Work(log, true).GetAwaiter().GetResult();
        Check(string.Join(",", log), "went");
    }

    static void Check(string actual, string expected)
    {
        if (actual.Replace("\r\n", "\n") != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
