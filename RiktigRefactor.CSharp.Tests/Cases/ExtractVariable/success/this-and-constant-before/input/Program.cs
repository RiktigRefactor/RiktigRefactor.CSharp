using System;

class Calculator
{
    const int Factor = 2;
    int _counter;

    int Next() => ++_counter;

    int Scale(int factor, int value) => factor * value;

    public int RunInBlock()
    {
        return this.Scale(Factor, /*[*/Next()/*]*/);
    }
}

class Program
{
    static void Main()
    {
        var calculator = new Calculator();
        if (calculator.RunInBlock() != 2)
        {
            throw new Exception("Expected 2.");
        }
    }
}
