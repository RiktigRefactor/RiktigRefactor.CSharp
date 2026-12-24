using System;
using System.Linq.Expressions;

class Program
{
    static int /*|*/Minus(int left, int right) => left - right;

    static void Main()
    {
        Expression<Func<int>> tree = () => Minus(5, 3);
        var arguments = ((MethodCallExpression)tree.Body).Arguments;
        Check(((ConstantExpression)arguments[0]).Value!, 5);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
