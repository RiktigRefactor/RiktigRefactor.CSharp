using System;

class Program
{
    static int count;

    static int Next(int step)
    {
        count += step;
        return count;
    }

    static int Run()
    {
        int step = 2;
        count += step;
        _ = count;
        Next(3);
        return count;
    }

    static void Main()
    {
        Check(Run(), 5);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
