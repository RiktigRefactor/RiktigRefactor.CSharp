using System;
using System.Linq;

class Program
{
    static int Run(bool isLong, int[] values)
    {
        int result;
        /*|*/if (isLong)
        {
            result = (from value in values select value + 1).Sum();
        }
        else
        {
            result = (from value in values select value + 1).Sum();
        }

        return result;
    }

    static void Main()
    {
        Check(Run(true, [1, 2]).ToString() + Run(false, [3]), "54");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
