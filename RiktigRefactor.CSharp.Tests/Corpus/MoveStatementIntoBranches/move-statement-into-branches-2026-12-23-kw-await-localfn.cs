// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

class P
{
    static void Log(object? o) => Console.WriteLine(o);
    static int f;
    static string await(int v) => "member";
    static void Run(int k)
    {
        if (k % 2 == 0)
        {
            string await(int v) => "local";
            Log(await(1));
        }
        else
        {
            Log("e");
        }
        /*@a*/Log(await(k));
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

