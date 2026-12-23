// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using static System.Math;
class P
{
    static void Log(object? o) => Console.WriteLine(o);
    static int f;

    static void Run(int k)
    {
        if (k % 2 == 0)
        {
            Func<int, int> Abs = v => -99;
            Log(Abs(1));
        }
        else
        {
            Log("e");
        }
        /*@a*/Log(Abs(-k));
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

