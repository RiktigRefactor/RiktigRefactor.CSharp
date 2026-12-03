using System;
using System.Collections.Generic;
using System.Threading.Tasks;

class Program
{
    static string Run(bool flag)
    {
        var log = "";
        Step(flag, ref log);
        return log;
    }

    static void Step(bool flag, ref string log)
    {
        /*|*/if (flag)
        {
            log += "a";
        }

        log += "b";
    }

    static void Main()
    {
        Check(Run(true) + Run(false), "abb");
    }

    static void Check(string actual, string expected)
    {
        if (actual.Replace("\r\n", "\n") != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
