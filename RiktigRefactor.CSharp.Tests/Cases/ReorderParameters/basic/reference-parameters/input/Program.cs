using System;

class Program
{
    static void /*|*/Split(ref int first, in int rest, out int last)
    {
        last = rest % 10;
        first += rest / 10;
    }

    static void Main()
    {
        var sum = 1;
        var number = 42;
        Split(ref sum, number, out var last);
        Check(sum + " " + last, "5 2");
        Split(ref sum, 37, out _);
        Check(sum, 8);
        Split(ref sum, in number, out last);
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
