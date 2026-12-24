using System;

class Program
{
    static int /*|*/Minus(int left, int right) => left - right;

    static void Main()
    {
        Func<int, int, int> minus = Minus;
        Check(minus(5, 3), 2);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
