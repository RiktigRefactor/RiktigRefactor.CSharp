using System;

class Program
{
    static int Run(bool isOpen)
    {
        var points = 0;
        switch (points)
        {
            case 0:
                /*|*/if (isOpen)
                {
                    points += 5;
                }

                break;
        }

        return points;
    }

    static void Main()
    {
        Check(Run(true), 5);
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
