// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

class P
{
    static void Log(object? o) => Console.WriteLine(o);
    static int f;

    static void Run(int k)
    {
        void Check(int v, [CallerArgumentExpression("v")] string? e = null) => Log(e);
        if (k % 2 == 0)
        {
            Log("t");
        }
        else
        {
            Log("e");
        }
        /*@a*/Check(k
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

