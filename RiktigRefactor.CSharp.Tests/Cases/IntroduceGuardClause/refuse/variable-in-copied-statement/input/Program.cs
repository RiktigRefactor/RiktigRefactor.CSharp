using System;

class Program
{
    static int Run(bool isOpen)
    {
        /*|*/if (isOpen)
        {
            Console.Write("");
        }

        return int.TryParse("3", out var number) ? number : 0;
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
