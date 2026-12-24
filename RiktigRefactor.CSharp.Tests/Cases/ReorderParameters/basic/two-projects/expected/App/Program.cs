using System;

class Program
{
    static void Main()
    {
        Check(Order.Quote(2, 1), "1 x 2");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
