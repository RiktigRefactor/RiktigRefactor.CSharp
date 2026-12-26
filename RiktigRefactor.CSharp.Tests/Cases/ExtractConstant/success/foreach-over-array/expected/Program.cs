using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    private static readonly int[] Names = new[] { 1, 2, 3 };
    static int Sum()
    {
        var sum = 0;
        foreach (var number in Names)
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
