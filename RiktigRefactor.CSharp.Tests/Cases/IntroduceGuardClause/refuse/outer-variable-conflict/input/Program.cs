using System;
using System.Collections.Generic;
using System.Threading.Tasks;

class Program
{
    static void Run(List<string> log, int[] numbers, bool go)
    {
        foreach (var number in numbers)
        {
            log.Add("saw " + number);
        }

        /*|*/if (go)
        {
            var number = 42;
            log.Add("made " + number);
        }
    }

    static void Main()
    {
        var log = new List<string>();
        Run(log, [1], true);
        Check(string.Join(",", log), "saw 1,made 42");
    }

    static void Check(string actual, string expected)
    {
        if (actual.Replace("\r\n", "\n") != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
