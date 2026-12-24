using System;

class Program
{
    static int /*|*/Minus(int left, int right) => left - right;

    static void Main()
    {
        int[] items = [7];
        var three = 3;
        Check(Minus(items[0], 2), 5);
        Check(Minus(three, items[0]), -4);
        Check(Minus(three + 1, items[0]), -3);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
