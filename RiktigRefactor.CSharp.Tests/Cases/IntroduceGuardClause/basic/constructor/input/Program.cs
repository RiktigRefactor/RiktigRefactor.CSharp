using System;
using System.Collections.Generic;
using System.Threading.Tasks;

class Program
{
    class Counter
    {
        public Counter(List<string> log, bool enabled)
        {
            log.Add("constructed");
            /*|*/if (enabled)
            {
                log.Add("enabled");
            }
        }
    }

    static void Main()
    {
        var log = new List<string>();
        _ = new Counter(log, true);
        _ = new Counter(log, false);
        Check(string.Join(",", log), "constructed,enabled,constructed");
    }

    static void Check(string actual, string expected)
    {
        if (actual.Replace("\r\n", "\n") != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
