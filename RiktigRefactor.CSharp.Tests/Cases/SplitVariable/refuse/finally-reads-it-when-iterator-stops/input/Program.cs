using System;
using System.Collections.Generic;

class Program
{
    static int last;

    static IEnumerable<int> Numbers()
    {
        var number = 1;
        try
        {
            yield return number;
            /*|*/number = 2;
            yield return number;
            number = 3;
        }
        finally
        {
            last = number;
        }
    }

    static void Main()
    {
        foreach (var number in Numbers())
        {
            if (number == 2)
            {
                break;
            }
        }

        Check(last, 2);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
