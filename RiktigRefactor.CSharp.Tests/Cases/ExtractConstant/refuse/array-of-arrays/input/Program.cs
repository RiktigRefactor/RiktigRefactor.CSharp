using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static int Next() => ++/*[*/new[] { new[] { 1 } }/*]*/[0][0];

    static void Main()
    {
        Next();
        Check(Next(), 2);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
