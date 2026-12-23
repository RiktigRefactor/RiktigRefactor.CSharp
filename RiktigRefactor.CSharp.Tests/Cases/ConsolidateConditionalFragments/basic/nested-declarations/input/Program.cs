using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Log = [];

    static void Run(bool isLong, List<object> values)
    {
        /*|*/if (isLong)
        {
            Log.Add("long");
            foreach (var value in values)
            {
                var text = value.ToString();
                if (value is int number)
                {
                    text += number + 1;
                }

                Log.Add(text!);
            }
        }
        else
        {
            foreach (var value in values)
            {
                var text = value.ToString();
                if (value is int number)
                {
                    text += number + 1;
                }

                Log.Add(text!);
            }
        }
    }

    static void Main()
    {
        Run(true, [1, "a"]);
        Run(false, [2]);
        Check(string.Join(",", Log), "long,12,a,23");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
