using System;

class Program
{
    static int Run(bool isOpen)
    {
        var points = 0;
        for (var round = 0; round < 3; round++)
        {
            /*|*/if (isOpen)
            {
                points += 5;
            }

            continue;
        }

        return points;
    }

    static void Main()
    {
        Check(Run(true), 15);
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
