using System;

class Program
{
    static int /*|*/Minus(
        int left,
#if NEVER
        int extra,
#endif
        int right) => left - right;

    static void Main()
    {
        Check(Minus(5, 3), 2);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
