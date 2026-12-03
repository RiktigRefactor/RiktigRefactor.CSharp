using System;
using System.Collections.Generic;
using System.Threading.Tasks;

class Program
{
    static string Collect()
    {
        var number = 0;
        var evens = "";
        while (number < 6)
        {
            number++;
            /*|*/if (number % 2 == 0)
            {
                evens += number;
            }
        }

        return evens;
    }

    static void Main()
    {
        Check(Collect(), "246");
    }

    static void Check(string actual, string expected)
    {
        if (actual.Replace("\r\n", "\n") != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
