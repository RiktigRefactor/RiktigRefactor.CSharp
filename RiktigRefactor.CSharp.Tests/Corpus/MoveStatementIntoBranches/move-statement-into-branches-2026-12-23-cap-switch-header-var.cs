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
        if (k % 2 == 0)
        {
            switch (o is int total ? total : 0) { case 0: Log("z"); break; default: Log("nz"); break; }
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

