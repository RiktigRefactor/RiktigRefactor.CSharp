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

    static int Combine(int first, int second, int third, int fourth) => first + second * 10 + third * 100 + fourth * 1000;

    static void Main()
    {
        var one = 1;
        int result;
        var second = Trace("b", 3);
        result = Combine(one, 2, second, Trace("c", 4));
        if (result != 4321 || string.Join(",", Log) != "b,c")
        {
            throw new Exception($"Expected 4321 and b,c but got {result} and {string.Join(",", Log)}.");
        }
    }
}
