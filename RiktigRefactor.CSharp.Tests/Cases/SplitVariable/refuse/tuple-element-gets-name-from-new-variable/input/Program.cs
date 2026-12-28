using System;

class Program
{
    static void Main()
    {
        var Item3 = 1;
        Check(Item3, 1);
        /*|*/Item3 = 2;
        (int, long) pair = (Item3, 5);
        Check(pair, (2, 5L));
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
