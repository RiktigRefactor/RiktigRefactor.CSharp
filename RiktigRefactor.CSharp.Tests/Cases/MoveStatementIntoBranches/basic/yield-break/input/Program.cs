using System;
using System.Collections.Generic;

class Program
{
    static IEnumerable<string> Run(bool isLong)
    {
        if (isLong)
        {
            yield return "long";
            yield break;
        }
        else
        {
            yield return "short";
        }

        /*|*/yield return "end";
    }

    static void Main()
    {
        Check(string.Join(",", Run(true)) + "," + string.Join(",", Run(false)), "long,short,end");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
