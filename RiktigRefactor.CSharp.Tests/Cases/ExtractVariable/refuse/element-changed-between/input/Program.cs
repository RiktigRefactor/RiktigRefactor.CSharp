using System;

class Program
{
    static void Main()
    {
        var rates = new[] { 1, 2 };
        var last = 1;
        var before = /*[*/rates[1] * 2/*]*/;
        rates[last] = 5;
        Check(rates[1] * 2, 10);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
