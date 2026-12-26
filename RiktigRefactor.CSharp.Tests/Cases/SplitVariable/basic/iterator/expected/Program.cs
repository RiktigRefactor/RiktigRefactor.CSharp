using System;
using System.Collections.Generic;

class Program
{
    static IEnumerable<int> Numbers()
    {
        var number = 1;
        yield return number;
        var second = 2;
        yield return second;
        yield return second;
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
