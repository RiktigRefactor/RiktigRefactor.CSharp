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
        if (k % 2 == 0)
        {
            switch (k)
            {
                case 0:
                    Log("t0");
                    break;
                default:
                    Log("t");
                    break;
            }
        }
        else
        {
            switch (k) { case 1: Log("e1"); break; }
        }
        /*@a*/Log("s" + k);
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

