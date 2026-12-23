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
        if (k % 2 == 0)
        {
            Log("t");
        }
        else /*@a*/if (k == 1)
        {
            Log("1");
        }
        else
        {
            Log("e");
        }
        if (k == 0)
        {
            Log("zero");
        }
        else
        {
            Log("nz");
        }
        /*@b*/if (k == 3)
        {
            Log("three");
        }
        else
        {
            Log("n3");
        }
        /*@c*/Log("s" + k);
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

