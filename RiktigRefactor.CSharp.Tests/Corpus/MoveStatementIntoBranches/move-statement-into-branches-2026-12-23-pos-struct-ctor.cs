// ATTACK a -
using System;
using System.Collections.Generic;

class P
{
    static void Log(object? o) => Console.WriteLine(o);

    static void Run(int k)
    {
        Log(new S(k).V);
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
struct S { public int V; public S(int k) { if (k % 2 == 0)
        {
            V = 1;
        }
        else
        {
            V = 2;
        }
        /*@a*/V += k;
    } }
