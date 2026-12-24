using System;

interface ICalculator
{
    int Minus(int left, int right);
}

class Calculator
{
    public int /*|*/Minus(int left, int right) => left - right;
}

class Derived : Calculator, ICalculator;

class Program
{
    static void Main()
    {
        ICalculator calculator = new Derived();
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
