using System;
using System.Collections.Generic;
using System.Threading.Tasks;

class Program
{
    static int Count(int number)
    {
        var count = 0;
        if (number > 0)
        {
            count = number;
        }

        return count;
    }

    static int Last(int number)
    {
        /*|*/if (number > 0)
        {
            return number;
        }
        return 0;
    }

    static void Main()
    {
        Check(Count(3) + "," + Last(2), "3,2");
    }

    static void Check(string actual, string expected)
    {
        if (actual.Replace("\r\n", "\n") != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
