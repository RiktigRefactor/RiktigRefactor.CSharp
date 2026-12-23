using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Log = [];

    static void Run(bool isLong, int value)
    {
        if (isLong)
        {
            Log.Add("long");
            Log.Add($"{\u0076alue}{@value}");
        }
        else
        {
            Log.Add("short");
            Log.Add($"{\u0076alue}{@value}");
        }
    }

    static void Main()
    {
        Run(true, 1);
        Run(false, 2);
        if (string.Join(",", Log) != "long,11,short,22")
        {
            throw new Exception(string.Join(",", Log));
        }
    }
}
