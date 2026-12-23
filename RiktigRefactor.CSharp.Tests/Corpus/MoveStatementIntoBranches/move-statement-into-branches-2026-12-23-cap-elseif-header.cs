// ATTACK a -
using System;
using System.Collections.Generic;

class P
{
    static void Log(object? o) => Console.WriteLine(o);
    static int total;
    static void Run(int k)
    {
        object o = k;
        if (k == 0)
        {
            Log("zero");
        }
        else if (o is int total && total > 1)
        {
            Log("t");
        }
        else
        {
            Log("e");
        }
        /*@a*/total = k + 10;
        Log(P.total);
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

