// ATTACK a -
// ATTACK b -
// ATTACK c -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

class P
{
    static void Log(object? o) => Console.WriteLine(o);
    static int f;

    static void Run(int k)
    {
        switch (k)
        {
            case 0:
                if (k % 2 == 0)
                {
                    Log("t");
                }
                else
                {
                    Log("e");
                }
            /*@a*/goto default;
            /*@b*/default:
                /*@c*/Log("d");
                break;
        }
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

