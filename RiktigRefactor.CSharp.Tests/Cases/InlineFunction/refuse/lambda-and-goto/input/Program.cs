using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static IEnumerable<int> Above(int limit)
    {
        var numbers = new[] { 1, 2, 3 };
        return numbers.Where(number => number > limit);
    }

    static void Main()
    {
        var results = new List<IEnumerable<int>>();
        var round = 0;
    again:
        var above = /*|*/Above(round);
        results.Add(above);
        round++;
        if (round < 3)
        {
            goto again;
        }

        Check(results[0].Count(), 3);
        Check(results[2].Count(), 1);
    }

    static void Check(int actual, int expected)
    {
        if (actual != expected)
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
