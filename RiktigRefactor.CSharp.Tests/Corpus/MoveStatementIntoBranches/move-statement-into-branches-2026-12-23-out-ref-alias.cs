// ATTACK a -
using System;
using System.Collections.Generic;

class P
{
    static void Log(object? o) => Console.WriteLine(o);
    static void Swap(ref int x, ref int y, out int z) { x++; y *= 2; z = x + y; }
    static void Run(int k)
    {
        int a = k, b = 0;
        if (k % 2 == 0)
        {
            a++;
        }
        else
        {
            b--;
        }
        /*@a*/Swap(ref a, ref a, out b);
        Log(a + "," + b);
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

