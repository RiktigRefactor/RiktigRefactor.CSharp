using System;
using System.Linq;

class Program
{
    static void Main()
    {
        var size = 2;
        Check(/*[*/size + 1/*]*/, 3);
        var big = from number in new[] { 1, 5 } where number > size + 1 select number;
        Check(big.Single(), 5);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
