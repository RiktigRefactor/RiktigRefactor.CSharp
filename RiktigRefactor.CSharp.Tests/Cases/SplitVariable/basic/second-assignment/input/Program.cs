using System;

class Program
{
    static void Main()
    {
        var number = 1;
        var first = number * 10;
        /*|*/number = 2;
        Check(first + number, 12);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
