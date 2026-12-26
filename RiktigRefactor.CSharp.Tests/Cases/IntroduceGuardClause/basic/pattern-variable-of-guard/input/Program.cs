using System;

class Program
{
    static int Run(bool isOpen)
    {
        object value = isOpen ? 5 : "five";
        /*|*/if (value is int number)
        {
            number++;
        }
        else
        {
            return 0;
        }

        return number;
    }

    static void Main()
    {
        Check(Run(true), 6);
        Check(Run(false), 0);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
