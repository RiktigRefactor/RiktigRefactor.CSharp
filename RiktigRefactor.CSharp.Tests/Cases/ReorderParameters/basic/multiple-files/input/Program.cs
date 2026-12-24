using System;

class Program
{
    static void Main()
    {
        Check(Order./*|*/Quote(1, 2), "1 x 2");
        Check(Invoice.Print(), "Total: 4 x 9");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
