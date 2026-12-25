using System;

class Program
{
    static void Main()
    {
        var round = 0;
        while (round++ < 3)
            /*|*/if (false) round = 9;
        round += 10;

        Check(round, 14);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
