using System;

class Program
{
    static void Change(ref int number)
    {
        /*|*/number = 2;
        Check(number, 2);
    }

    static void Main()
    {
        var outside = 1;
        Change(ref outside);
        Check(outside, 2);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
