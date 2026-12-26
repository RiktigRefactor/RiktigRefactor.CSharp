using System;

class Program
{
    static void Main()
    {
        var number = 1;
        var total = 0;
        again:
        total += number;
        /*|*/number = 5;
        if (total < 6)
        {
            goto again;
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
