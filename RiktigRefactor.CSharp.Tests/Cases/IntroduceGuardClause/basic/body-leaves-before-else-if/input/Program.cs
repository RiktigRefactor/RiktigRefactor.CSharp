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
        else if (points == 1)
        {
            points += 2;
        }
        else
        {
            points += 3;
        }

        return points;
    }

    static void Main()
    {
        Check(Run(true), 1);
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
