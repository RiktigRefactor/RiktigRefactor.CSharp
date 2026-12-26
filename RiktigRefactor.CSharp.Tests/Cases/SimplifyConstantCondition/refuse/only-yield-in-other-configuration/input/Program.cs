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

    #if !WITHOUT_NUMBERS
        yield return 2;
    #endif
        throw new InvalidOperationException();
    }

    static void Main()
    {
        Check(Numbers().First(), 2);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
