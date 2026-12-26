using System;

class Program
{
    static int Run(bool isOpen)
    {
        var points = 1;
        /*|*/if (isOpen)
        {
            return points;
        }
        else
        {
            points += 2;
        }

        points++;
        return points;
    }

    static void Main()
    {
        Check(Run(true), 1);
        Check(Run(false), 4);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
