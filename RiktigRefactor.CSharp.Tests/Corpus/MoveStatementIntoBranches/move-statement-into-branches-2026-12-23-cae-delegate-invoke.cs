// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
delegate void D(int v, [CallerArgumentExpression("v")] string? e = null);
class P
{
    static void Log(object? o) => Console.WriteLine(o);
    static int f;

    static void Run(int k)
    {
        D d = (v, e) => Log(e);
        if (k % 2 == 0)
        {
            Log("t");
        }
        else
        {
            Log("e");
        }
        /*@a*/d(k
            + 1);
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

