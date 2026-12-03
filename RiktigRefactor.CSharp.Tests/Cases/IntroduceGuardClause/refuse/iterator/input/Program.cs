using System;
using System.Collections.Generic;
using System.Threading.Tasks;

class Program
{
    static IEnumerable<int> Numbers(bool more)
    {
        yield return 1;
        /*|*/if (more)
        {
            yield return 2;
        }
    }

    static void Main()
    {
        Check(string.Join(",", Numbers(true)) + ";" + string.Join(",", Numbers(false)), "1,2;1");
    }

    static void Check(string actual, string expected)
    {
        if (actual.Replace("\r\n", "\n") != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
