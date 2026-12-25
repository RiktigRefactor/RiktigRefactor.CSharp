using System;
using System.Collections.Generic;

class Program
{
    static IEnumerable<int> Numbers()
    {
        var number = 1;
        yield return number;
        /*|*/number = 2;
        yield return number;
        yield return number;
    }

    static void Main()
    {
        Check(string.Join(",", Numbers()), "1,2,2");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
