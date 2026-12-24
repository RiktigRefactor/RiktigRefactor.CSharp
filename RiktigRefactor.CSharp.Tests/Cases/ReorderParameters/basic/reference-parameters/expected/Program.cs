using System;

class Program
{
    static void Split(out int last, ref int first, in int rest)
    {
        last = rest % 10;
        first += rest / 10;
    }

    static void Main()
    {
        var sum = 1;
        var number = 42;
        Split(out var last, ref sum, number);
        Check(sum + " " + last, "5 2");
        Split(out _, ref sum, 37);
        Check(sum, 8);
        Split(out last, ref sum, in number);
        Check(sum + " " + last, "12 2");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
