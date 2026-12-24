using System;

class Program
{
    static int /*|*/Minus(int left, int right) => left - right;

    static void Main()
    {
        Check(Minus(5, 3), 2);
#if NEVER
        Check(Minus(3, 5), -2);
#endif
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
