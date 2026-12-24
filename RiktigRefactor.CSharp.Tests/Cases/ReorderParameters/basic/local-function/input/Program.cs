using System;

class Program
{
    static void Main()
    {
        var offset = 100;
        Check(Minus(5, 3), 102);
        int /*|*/Minus(int left, int right) => offset + left - right;
        Check(Minus(3, 5), 98);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
