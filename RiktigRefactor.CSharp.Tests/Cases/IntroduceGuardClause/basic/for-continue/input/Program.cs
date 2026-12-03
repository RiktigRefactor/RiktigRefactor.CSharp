using System;
using System.Collections.Generic;
using System.Threading.Tasks;

class Program
{
    static string Collect()
    {
        var odds = "";
        for (var number = 0; number < 6; number++)
        {
            /*|*/if (number % 2 == 1)
            {
                odds += number;
            }
        }

        return odds;
    }

    static void Main()
    {
        Check(Collect(), "135");
    }

    static void Check(string actual, string expected)
    {
        if (actual.Replace("\r\n", "\n") != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
