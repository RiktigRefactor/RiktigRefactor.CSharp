using System;
using System.Collections.Generic;
using System.Threading.Tasks;

class Program
{
    static string Summarize(int[] numbers)
    {
        var sum = 0;
        var seen = 0;
        foreach (var number in numbers)
        {
            seen++;
            /*|*/if (number > 10)
            {
                sum += number;
            }
        }

        return sum + "/" + seen;
    }

    static void Main()
    {
        Check(Summarize([5, 20, 30, 1]), "50/4");
    }

    static void Check(string actual, string expected)
    {
        if (actual.Replace("\r\n", "\n") != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
