using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Log = [];

    static void Run(int[] values)
    {
        foreach (var value in values)
        {
            try
            {
                if (value > 1)
                {
                    Log.Add("big");
                    Log.Add((10 / value).ToString());
                }
                else if (value < 0)
                {
                    continue;
                }
                else
                {
                    Log.Add("small");
                    Log.Add((10 / value).ToString());
                }
            }
            catch (DivideByZeroException)
            {
                Log.Add("caught");
            }
            finally
            {
                Log.Add("finally");
            }
        }
    }

    static void Main()
    {
        Run([2, -1, 0]);
        Check(string.Join(",", Log), "big,5,finally,finally,small,caught,finally");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
