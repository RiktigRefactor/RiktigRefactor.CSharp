using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static int Pick(int number, int index) => /*[*/new[] { number, 2 }/*]*/[index];

    static void Main() => Check(Pick(5, 0) + Pick(6, 0), 11);

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
