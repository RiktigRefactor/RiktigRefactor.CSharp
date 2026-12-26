using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static int[] Primes() => /*[*/new[] { 2, 3, 5 }/*]*/;

    static void Main()
    {
        Primes()[0]++;
        Check(Primes()[0], 2);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
