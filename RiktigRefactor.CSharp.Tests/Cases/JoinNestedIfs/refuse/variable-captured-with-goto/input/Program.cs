using System;
using System.Collections.Generic;

class Program
{
    static bool Next(int value, out int next)
    {
        next = value + 1;
        return true;
    }

    static string Run()
    {
        var readers = new List<Func<int>>();
        var round = 0;
    again:
        round++;
        /*|*/if (round < 9)
        {
            if (Next(round, out var next))
            {
                readers.Add(() => next);
            }
        }

        if (round < 3)
        {
            goto again;
        }

        return string.Join(",", readers.ConvertAll(read => read()));
    }

    static void Main()
    {
        Check(Run(), "2,3,4");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
