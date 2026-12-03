using System;
using System.Collections.Generic;

class Program
{
    static List<string> Log = new();

    static int Trace(string name, int value)
    {
        Log.Add(name);
        return value;
    }

    static void Main()
    {
        int sum;
        sum = Trace("a", 1) + /*[*/Trace("b", 2)/*]*/;
        if (sum != 3 || string.Join(",", Log) != "a,b")
        {
            throw new Exception($"Expected 3 and a,b but got {sum} and {string.Join(",", Log)}.");
        }
    }
}
