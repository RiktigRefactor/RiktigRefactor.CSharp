using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static int Rate(string name) => /*[*/new Dictionary<string, int> { { "a", 1 }, { "a", 2 } }/*]*/[name];

    static void Main()
    {
        try
        {
            Rate("a");
        }
        catch (ArgumentException)
        {
            return;
        }

        throw new Exception("No exception.");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
