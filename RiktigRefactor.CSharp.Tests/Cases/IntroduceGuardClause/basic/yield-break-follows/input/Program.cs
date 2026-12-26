using System;
using System.Collections.Generic;

class Program
{
    static IEnumerable<int> Numbers(bool isOpen)
    {
        yield return 1;
        /*|*/if (isOpen)
        {
            yield return 2;
        }

        yield break;
    }

    static void Main()
    {
        Check(string.Join(",", Numbers(true)) + ";" + string.Join(",", Numbers(false)), "1,2;1");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
