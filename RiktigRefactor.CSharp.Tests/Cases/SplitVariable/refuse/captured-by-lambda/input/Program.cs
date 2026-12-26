using System;

class Program
{
    static void Main()
    {
        var number = 1;
        Func<int> read = () => number;
        /*|*/number = 2;
        Check(read() + number, 4);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
