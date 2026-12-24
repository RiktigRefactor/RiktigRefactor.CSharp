using System;

class Program
{
    static int Sum(int total, int count) => count == 0 ? total : Sum(total + count, count - 1);

    static void Main()
    {
        Check(Sum(100, 4), 110);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
