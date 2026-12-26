using System;

class Program
{
    static int Run(bool isOpen)
    {
        var points = 1;
        /*|*/if (isOpen)
        {
            points += 2;
        }
        else
        {
            points += 10;
            return points;
        }

        points++;
        return points;
    }

    static void Main()
    {
        Check(Run(true), 4);
        Check(Run(false), 11);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
