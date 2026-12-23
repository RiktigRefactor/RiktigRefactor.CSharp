// ATTACK a -
using System;
using System.Collections.Generic;

class P
{
    static void Log(object? o) => Console.WriteLine(o);

    static void Run(int k)
    {
        List<int>? s = k > 1 ? new List<int> { 1 } : null;
        if (k % 2 == 0)
        {
            Log("t");
        }
        else
        {
            Log("e");
        }
        /*@a*/s?.Clear();
        Log(s?.Count);
    }
    static void Main()
    {
        for (int k = 0; k < 4; k++)
        {
            try { Run(k); } catch (Exception e) { Console.WriteLine(e.GetType().Name + ": " + e.Message); }
            Console.WriteLine("--");
        }
    }
}

