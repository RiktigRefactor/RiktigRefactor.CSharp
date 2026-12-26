using System;

class Program
{
    static int First(int start)
    {
        return /*|*/Twice(start) + 1;
    }

    /// <summary>Doubles a number.</summary>
    static int Twice(int number)
    {
        var sum = number + number;
        return sum;
    }

    static int Second(int start)
    {
        var length = Twice(start * 2);
        return length;
    }

    static void Main()
    {
        Check(First(3), 7);
        Check(Second(3), 12);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
