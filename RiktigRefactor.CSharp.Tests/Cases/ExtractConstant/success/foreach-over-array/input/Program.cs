using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static int Sum()
    {
        var sum = 0;
        foreach (var number in /*[*/new[] { 1, 2, 3 }/*]*/)
        {
            sum += number;
        }

        return sum;
    }

    static void Main() => Check(Sum() + Sum(), 12);

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
