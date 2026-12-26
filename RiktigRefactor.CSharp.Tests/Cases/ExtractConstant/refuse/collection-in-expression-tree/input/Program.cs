using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        System.Linq.Expressions.Expression<Func<int, int>> tree = index => /*[*/new[] { 1, 2 }/*]*/[index];
        Check(tree.Body.ToString().Contains("new"), true);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
