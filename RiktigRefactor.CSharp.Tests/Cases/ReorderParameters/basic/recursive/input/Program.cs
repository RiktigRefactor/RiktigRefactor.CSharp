using System;

class Program
{
    static int /*|*/Sum(int count, int total) => count == 0 ? total : Sum(count - 1, total + count);

    static void Main()
    {
        Check(Sum(4, 100), 110);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
