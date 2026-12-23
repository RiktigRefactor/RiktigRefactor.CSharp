// ATTACK a -
using System;
using System.Collections.Generic;

class P
{
    static void Log(object? o) => Console.WriteLine(o);
    static int await = 100;
    static void Run(int k)
    {
        if (k % 2 == 0)
        {
            int await = 5;
            Log(await);
        }
        else
        {
            Log("e");
        }
        /*@a*/Log(await + k);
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

