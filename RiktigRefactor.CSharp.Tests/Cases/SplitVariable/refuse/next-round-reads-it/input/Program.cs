using System;

class Program
{
    static void Main()
    {
        var number = 1;
        var total = 0;
        for (var round = 0; round < 2; round++)
        {
            total += number;
            /*|*/number = 5;
        }

        Check(total, 6);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
