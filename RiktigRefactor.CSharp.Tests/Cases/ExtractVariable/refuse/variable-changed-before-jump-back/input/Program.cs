using System;

class Program
{
    static void Main()
    {
        var size = 1;
        var sum = /*[*/size * 2/*]*/;
    again:
        sum += size * 2;
        if (size == 1)
        {
            size = 3;
            goto again;
        }

        Check(sum, 10);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
