using System;

class Program
{
    static int Twice(int number)
    {
        var old = number;
        /*|*/number = 4;
        return old + number;
    }

    static void Main()
    {
        Check(Twice(3), 7);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
