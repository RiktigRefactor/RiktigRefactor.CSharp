// ATTACK a -
using System;
using System.Collections.Generic;

class P
{
    static void Log(object? o) => Console.WriteLine(o);

    static int Run(int k)
    {
        if (k % 2 == 0)
        {
            Log("t");
        }
        else
        {
            Log("e");
        }
        /*@a*/return k * 2;
        #pragma warning disable CS0162
        Log("dead"); return 0;
    }
    static void Main()
    {
        for (int k = 0; k < 4; k++)
        {
            try { Log(Run(k)); } catch (Exception e) { Console.WriteLine(e.GetType().Name + ": " + e.Message); }
            Console.WriteLine("--");
        }
    }
}

