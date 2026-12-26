using System;

class Program
{
    static int First(int start)
    {
        int number = start;
        var sum = number + number;
        return sum + 1;
    }

    static int Second(int start)
    {
        int number = start * 2;
        var sum = number + number;
        var length = sum;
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
