using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static IEnumerable<int> Numbers()
    {
        /*|*/if (false)
        {
            yield return 1;
        }

        yield return 2;
    }

    static void Main()
    {
        Check(Numbers().Single(), 2);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
