using System;

class Program
{
    static int number;

    static int Next() => ++number;

    static void Main()
    {
        var first = /*[*/Next()/*]*/;
        var second = Next();
        Check(second, first + 1);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
