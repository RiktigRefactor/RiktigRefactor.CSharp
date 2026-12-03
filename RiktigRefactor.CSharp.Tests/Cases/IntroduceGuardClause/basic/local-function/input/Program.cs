using System;
using System.Collections.Generic;
using System.Threading.Tasks;

class Program
{
    static string Run(bool go)
    {
        var log = "";
        void Step()
        {
            log += "step;";
            /*|*/if (go)
            {
                log += "went;";
            }
        }

        Step();
        return log;
    }

    static void Main()
    {
        Check(Run(true), "step;went;");
        Check(Run(false), "step;");
    }

    static void Check(string actual, string expected)
    {
        if (actual.Replace("\r\n", "\n") != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
