using System;

class Program
{
    static void Main()
    {
        var first = /*[*/new int[2]/*]*/;
        var second = new int[2];
        first[0] = 1;
        Check(second[0], 0);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
