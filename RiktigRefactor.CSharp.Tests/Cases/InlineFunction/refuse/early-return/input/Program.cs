using System;

class Program
{
    static int Limit(int number)
    {
        if (number > 10)
        {
            return 10;
        }

        return number;
    }

    static int Run(int value)
    {
        return /*|*/Limit(value) + 1;
    }

    static void Main()
    {
        Check(Run(20), 11);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
