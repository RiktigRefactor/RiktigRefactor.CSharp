using System;
using System.Runtime.CompilerServices;

class Calculator
{
    static int /*|*/Minus(int left, int right) => left - right;
}

class Program
{
    [UnsafeAccessor(UnsafeAccessorKind.StaticMethod, Name = "Minus")]
    static extern int CallMinus(Calculator? type, int left, int right);

    static void Main()
    {
        Check(CallMinus(null, 5, 3), 2);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
