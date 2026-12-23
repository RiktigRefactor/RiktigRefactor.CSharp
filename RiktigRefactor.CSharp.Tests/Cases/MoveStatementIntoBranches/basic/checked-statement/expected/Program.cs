using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Log = [];

    static int number = int.MaxValue;

    static void Run(bool isLong)
    {
        if (isLong)
        {
            Log.Add("long");
            checked
            {
                number++;
            }
        }
        else
        {
            Log.Add("short");
            checked
            {
                number++;
            }
        }
    }

    static void Main()
    {
        foreach (var isLong in new[] { true, false })
        {
            try
            {
                Run(isLong);
            }
            catch (OverflowException)
            {
                Log.Add("overflow");
            }
        }
        Check(string.Join(",", Log), "long,overflow,short,overflow");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
