using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    private static readonly Dictionary<string, int> Names = new Dictionary<string, int> { { "a", 1 }, { "b", 2 } };
    static int Rate(string name)
        => Names.TryGetValue(name, out var rate) ? rate : Names.GetValueOrDefault("a", 9);

    static void Main() => Check(Rate("b") + Rate("c"), 3);

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
