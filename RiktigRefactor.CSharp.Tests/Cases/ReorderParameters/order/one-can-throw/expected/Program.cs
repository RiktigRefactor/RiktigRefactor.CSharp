using System;

class Program
{
    static int Minus(int right, int left) => left - right;

    static void Main()
    {
        int[] items = [7];
        var three = 3;
        Check(Minus(2, items[0]), 5);
        Check(Minus(items[0], three), -4);
        Check(Minus(items[0], three + 1), -3);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
