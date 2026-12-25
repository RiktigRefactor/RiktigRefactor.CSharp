using System;
using System.Collections.Generic;

class Program
{
    static IEnumerable<int> Numbers()
    {
        /*|*/if (false)
        {
            yield return 1;
        }

        throw new InvalidOperationException();
    }

    static void Main()
    {
        Check(Numbers() is null, false);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
