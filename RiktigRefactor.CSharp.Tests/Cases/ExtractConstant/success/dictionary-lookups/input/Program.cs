using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static int Rate(string name)
        => /*[*/new Dictionary<string, int> { { "a", 1 }, { "b", 2 } }/*]*/.TryGetValue(name, out var rate) ? rate : /*additionalOccurrences:[*/new Dictionary<string, int> { { "a", 1 }, { "b", 2 } }/*additionalOccurrences:]*/.GetValueOrDefault("a", 9);

    static void Main() => Check(Rate("b") + Rate("c"), 3);

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
