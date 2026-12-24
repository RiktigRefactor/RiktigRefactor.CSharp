using System;

class Calculator
{
    public virtual int /*|*/Minus(int left, int right) => left - right;
}

class Reversed : Calculator
{
    public override int Minus(int a, int b) => b - a;
}

class Program
{
    static void Main()
    {
        Calculator calculator = new Reversed();
        Check(calculator.Minus(5, 3), -2);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
