using System;

class Program
{
    static int number = 1;

    static int Read() => number;

    static void Main()
    {
        /*|*/number = 2;
        Check(number + Read(), 4);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
