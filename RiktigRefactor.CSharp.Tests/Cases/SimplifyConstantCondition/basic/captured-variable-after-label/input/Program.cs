using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var counters = new List<Func<int>>();
        var round = 0;
        again:
        /*|*/if (true)
        {
            var count = 0;
            counters.Add(() => ++count);
        }

        if (++round < 2)
        {
            goto again;
        }

        Check(counters[0]() + counters[1](), 2);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
