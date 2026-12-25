using System;

class Program
{
    static void Main()
    {
        int total = 1;
        int second = 2;
        total = second + 5;
        Check(total, 7);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
