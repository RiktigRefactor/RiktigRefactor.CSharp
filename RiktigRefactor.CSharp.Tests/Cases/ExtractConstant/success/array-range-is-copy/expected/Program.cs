using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    private static readonly int[] Names = new[] { 1, 2, 3 };
    static int[] Later()
    {
        var later = Names[1..];
        later[0]++;
        return later;
    }

    static void Main() => Check(Later()[0] + Later()[0], 6);

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
