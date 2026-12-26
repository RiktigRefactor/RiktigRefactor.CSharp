using System;

class Program
{
    static readonly int number = 42;

    static void Main()
    {
        /*|*/if (true)
            int.TryParse("5", out var number);

        Check(number, 42);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
