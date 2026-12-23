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
        int x = k;
        if (k % 2 == 0)
        {
            dynamic nameof = new Func<object, string>(o => "hijacked");
            Log("t");
        }
        else
        {
            Log("e");
        }
        /*@a*/Log(nameof(x));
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

