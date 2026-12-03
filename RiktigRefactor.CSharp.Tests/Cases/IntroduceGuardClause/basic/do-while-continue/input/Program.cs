using System;
using System.Collections.Generic;
using System.Threading.Tasks;

class Program
{
    static string Collect()
    {
        var number = 0;
        var evens = "";
        do
        {
            number++;
            /*|*/if (number % 2 == 0)
            {
                evens += number;
            }
        }
        while (number < 6);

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
