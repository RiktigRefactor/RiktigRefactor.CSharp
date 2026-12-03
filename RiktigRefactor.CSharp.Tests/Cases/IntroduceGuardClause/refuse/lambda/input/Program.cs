using System;
using System.Collections.Generic;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        var log = new List<string>();
        Action<bool> run = go =>
        {
            /*|*/if (go)
            {
                log.Add("went");
            }
        };
        run(true);
        run(false);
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
