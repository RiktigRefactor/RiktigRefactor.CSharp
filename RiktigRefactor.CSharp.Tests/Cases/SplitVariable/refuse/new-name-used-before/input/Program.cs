using System;

class Program
{
    static readonly int second = 7;

    static void Main()
    {
        var number = 1;
        Check(second, 7);
        /*|*/number = 2;
        Check(number, 2);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
