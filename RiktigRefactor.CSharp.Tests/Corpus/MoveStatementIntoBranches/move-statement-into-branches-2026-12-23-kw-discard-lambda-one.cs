// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

class P
{
    static void Log(object? o) => Console.WriteLine(o);
    static int f;
    static void Use(Func<int, int, int> f) => Log(f(1, 2));
    static void Run(int k)
    {
        if (k % 2 == 0)
        {
            int _ = 5;
            Log(_);
        }
        else
        {
            return;
        }
        /*@a*/Use((_, _) => 1);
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

