// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

class P
{
    static void Log(object? o) => Console.WriteLine(o);
    static int f;
    static void Use(Func<int, int> f) => Log(f(1));
    static void Run(int k)
    {
        if (k % 2 == 0)
        {
            string _ = "outer";
            Log(_);
        }
        else
        {
            return;
        }
        /*@a*/Use(q => _ = q);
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

