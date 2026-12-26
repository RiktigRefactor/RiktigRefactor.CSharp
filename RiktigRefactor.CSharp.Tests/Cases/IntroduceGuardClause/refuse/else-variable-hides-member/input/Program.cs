using System;

class Program
{
    static int Run(bool isOpen)
    {
        /*|*/if (isOpen)
        {
            return 1;
        }
        else
        {
            int number = 2;
            Check(number, 2);
        }

        return number;
    }

    static readonly int number = 42;

    static void Main()
    {
        Check(Run(true), 1);
        Check(Run(false), 42);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
