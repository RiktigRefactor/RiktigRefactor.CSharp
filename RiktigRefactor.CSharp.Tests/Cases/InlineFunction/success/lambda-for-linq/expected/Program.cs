using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static IEnumerable<int> Above(int[] numbers, int limit)
    {
        var next = limit + 1;
        return numbers.Where(number => number >= next);
    }

    static int Count(int[] all, int minimum)
    {
        int[] numbers = all;
        int limit = minimum;
        var next = limit + 1;
        var found = numbers.Where(number => number >= next);
        minimum = 100;
        return found.Count() + minimum;
    }

    static void Main()
    {
        Check(Count(new[] { 1, 5, 9 }, 4), 102);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
