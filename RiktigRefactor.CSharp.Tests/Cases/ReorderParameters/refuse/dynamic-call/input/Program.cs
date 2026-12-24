using System;

class Calculator
{
    public int /*|*/Minus(int left, int right) => left - right;
}

class Program
{
    static void Main()
    {
        dynamic calculator = new Calculator();
        Check((object)calculator.Minus(5, 3), 2);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
