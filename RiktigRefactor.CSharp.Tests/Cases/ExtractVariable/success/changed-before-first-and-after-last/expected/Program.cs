using System;

class Program
{
    static void Main()
    {
        var size = 1;
        size = 3;
        var extracted = size * 2;
        Check(extracted, 6);
        size = extracted + 1;
        Check(size, 7);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
