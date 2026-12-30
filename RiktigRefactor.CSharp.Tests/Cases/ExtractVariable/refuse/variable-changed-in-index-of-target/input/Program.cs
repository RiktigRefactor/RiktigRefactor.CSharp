using System;

class Program
{
    static void Main()
    {
        var size = 1;
        Check(/*[*/size + 1/*]*/, 2);
        var sizes = new int[3];
        sizes[size++] = size + 1;
        Check(sizes[1], 3);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
