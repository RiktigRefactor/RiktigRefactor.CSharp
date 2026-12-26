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
            return 2;
        }
    }

    static void Main()
    {
        Check(Run(true), 1);
        Check(Run(false), 2);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
