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
        object o = k;
        if (k % 2 == 0)
        {
            const int _ = 0;
            Log(_);
        }
        else
        {
            Log("e");
        }
        /*@a*/Log((o switch { _ => "d" }) + "|" + ((o, 1) is (_, 1)));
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

