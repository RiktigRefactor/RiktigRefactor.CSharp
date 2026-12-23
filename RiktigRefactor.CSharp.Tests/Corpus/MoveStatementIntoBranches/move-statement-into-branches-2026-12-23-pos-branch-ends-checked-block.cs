// ATTACK a -
using System;
using System.Collections.Generic;

class P
{
    static void Log(object? o) => Console.WriteLine(o);

    static void Run(int k)
    {
        int big = int.MaxValue - 1;
        if (k % 2 == 0)
        {
            checked
            {
                Log("t");
            }
        }
        else
        {
            unsafe
            {
                Log("e");
            }
        }
        /*@a*/Log(big + k);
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

