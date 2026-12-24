using System;

class Program
{
    static int /*|*/Minus(int left, int right) => left - right;

    static void Main()
    {
        var zero = 0;
        int[] none = [];
        try
        {
            Check(Minus(1 / zero, none[0]), 0);
        }
        catch (DivideByZeroException)
        {
            return;
        }

        throw new Exception("The other argument was evaluated first.");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
