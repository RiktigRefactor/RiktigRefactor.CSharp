using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static int Rate(string name) => /*[*/new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase) { ["a"] = 1 }/*]*/[name];

    static void Main() => Check(Rate("A"), 1);

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
