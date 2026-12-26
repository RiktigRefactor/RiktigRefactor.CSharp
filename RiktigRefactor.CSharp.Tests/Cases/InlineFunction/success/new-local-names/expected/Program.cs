using System;

class Program
{
    static int Scaled(int size)
    {
        var factor = 10;
        for (var step = 0; step < 2; step++)
        {
            factor += step;
        }

        return size * factor;
    }

    static int Run(int size)
    {
        var factor = 2;
        int newSize = size + factor;
        var newFactor = 10;
        for (var step = 0; step < 2; step++)
        {
            newFactor += step;
        }
        return (newSize * newFactor) + size * factor;
    }

    static void Main()
    {
        Check(Run(1), 35);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
