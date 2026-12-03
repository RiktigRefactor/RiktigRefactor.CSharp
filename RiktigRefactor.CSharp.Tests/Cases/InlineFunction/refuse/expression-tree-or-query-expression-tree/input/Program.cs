using System;
using System.Linq.Expressions;

class Program
{
    static int Twice(int value) => value * 2;

    static void Main()
    {
        Expression<Func<int, int>> expression = number => /*|*/Twice(number);
        Check(expression.Compile()(4), 8);
    }

    static void Check(int actual, int expected)
    {
        if (actual != expected)
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
