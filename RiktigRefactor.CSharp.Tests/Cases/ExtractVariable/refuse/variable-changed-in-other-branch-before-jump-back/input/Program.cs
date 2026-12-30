using System;

class Program
{
    static void Main()
    {
        var size = 1;
        var sum = /*[*/size + 1/*]*/;
        var isFirst = true;
    again:
        sum += isFirst
            ? size++
            : size + 1;
        if (isFirst)
        {
            isFirst = false;
            goto again;
        }

        Check(sum, 6);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
