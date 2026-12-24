using System;

abstract class Calculator
{
    public abstract int Minus(int left, int right);
}

class Ordinary : Calculator
{
    public override int /*|*/Minus(int left, int right) => left - right;
}

class Program
{
    static void Main()
    {
        Calculator calculator = new Ordinary();
        Check(calculator.Minus(5, 3), 2);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
