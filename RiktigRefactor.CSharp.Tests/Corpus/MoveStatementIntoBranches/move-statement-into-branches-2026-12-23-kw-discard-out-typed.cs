// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

class P
{
    static void Log(object? o) => Console.WriteLine(o);
    static int f;
    static void Get(out int v) { v = 42; }
    static void Run(int k)
    {
        if (k % 2 == 0)
        {
            int _ = 5;
            Log(_);
        }
        else
        {
            Log("e");
        }
        /*@a*/Get(out int _);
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

