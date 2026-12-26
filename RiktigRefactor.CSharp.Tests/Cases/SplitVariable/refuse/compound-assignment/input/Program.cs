using System;

class Program
{
    static void Main()
    {
        var number = 1;
        /*|*/number = 2;
        number += 3;
        Check(number, 5);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
