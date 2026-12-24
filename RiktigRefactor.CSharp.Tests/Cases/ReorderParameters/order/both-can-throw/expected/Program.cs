using System;

class Program
{
    static int Minus(int right, int left) => left - right;

    static void Main()
    {
        var zero = 0;
        int[] none = [];
        try
        {
            Check(Minus(left: 1 / zero, right: none[0]), 0);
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
