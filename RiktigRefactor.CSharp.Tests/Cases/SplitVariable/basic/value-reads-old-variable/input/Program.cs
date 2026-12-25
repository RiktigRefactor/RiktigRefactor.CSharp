using System;

class Program
{
    static void Main()
    {
        int total = 1;
        /*|*/total = total + 5;
        Check(total, 6);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
