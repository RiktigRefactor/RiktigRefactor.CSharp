using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static IEnumerable<int> Doubled() => /*[*/new[] { 1, 2 }/*]*/.Select(number => number * 2);

    static void Main() => Check(Doubled().Sum(), 6);

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
