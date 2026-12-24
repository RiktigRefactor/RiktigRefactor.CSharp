using System;

static partial class Calculator
{
    public static partial int Minus(int left, int right);
}

static partial class Calculator
{
    public static partial int /*|*/Minus(int left, int right) => left - right;
}

class Program
{
    static void Main()
    {
        Check(Calculator.Minus(5, 3), 2);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
