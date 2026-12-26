using System;

class Program
{
    static int Next(int number)
    {
        number++;
        return number;
    }

    static int Run(int number)
    {
        var next = /*|*/Next(number);
        return next + number;
    }

    static void Main()
    {
        Check(Run(1), 3);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
