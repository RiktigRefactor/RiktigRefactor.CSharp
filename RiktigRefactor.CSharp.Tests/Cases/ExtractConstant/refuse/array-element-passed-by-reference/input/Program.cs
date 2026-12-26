using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static int Keep(in int value)
    {
        System.Runtime.CompilerServices.Unsafe.AsRef(in value)++;
        return value;
    }

    static int Next() => Keep(/*[*/new[] { 1, 2 }/*]*/[0]);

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
