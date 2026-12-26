using System;

class Program
{
    static int Run(bool isOpen)
    {
        /*|*/if (isOpen)
        {
            Console.Write("");
        }

        return new Func<int>(() => 3)();
    }

    static void Main()
    {
        Check(Run(true), 3);
        Check(Run(false), 3);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
