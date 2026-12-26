using System;

class Program
{
    static void Main()
    {
        var size = 1;
        size = 3;
        Check(/*[*/size * 2/*]*/, 6);
        size = (size * 2) + 1;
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
