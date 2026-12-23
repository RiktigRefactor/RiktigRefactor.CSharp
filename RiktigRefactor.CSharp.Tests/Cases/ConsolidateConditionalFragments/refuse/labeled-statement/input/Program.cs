using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Log = [];

    static void Run(bool isLong)
    {
        /*|*/if (isLong)
        {
            if (Log.Count > 0)
            {
                goto end;
            }

            Log.Add("long");
        end:
            Log.Add("end");
        }
        else
        {
            if (Log.Count > 5)
            {
                goto end;
            }

            Log.Add("short");
        end:
            Log.Add("end");
        }
    }

    static void Main()
    {
        Run(true);
        Run(true);
        Run(false);
        Check(string.Join(",", Log), "long,end,end,short,end");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
