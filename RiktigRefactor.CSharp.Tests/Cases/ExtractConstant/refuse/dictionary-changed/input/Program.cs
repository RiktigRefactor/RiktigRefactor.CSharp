using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static bool Add(string name) => /*[*/new Dictionary<string, int> { ["a"] = 1 }/*]*/.TryAdd(name, 2);

    static void Main()
    {
        Add("b");
        Check(Add("b"), true);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
