using System;

class Program
{
    static void Main()
    {
        var number = 1;
        var first = number * 10;
        var second = 2;
        Check(first + second, 12);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
