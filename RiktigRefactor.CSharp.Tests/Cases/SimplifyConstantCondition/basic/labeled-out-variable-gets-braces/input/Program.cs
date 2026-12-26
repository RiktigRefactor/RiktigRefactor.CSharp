using System;
using System.Collections.Generic;

class Program
{
    static bool Zero(out int number)
    {
        number = 0;
        return true;
    }

    static void Main()
    {
        var counters = new List<Func<int>>();
        var round = 0;
        again:
        /*|*/if (true)
            counters.Add(Zero(out var count) ? () => ++count : null);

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
