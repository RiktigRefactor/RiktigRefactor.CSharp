// ATTACK a -
using System;
using System.Collections.Generic;

class P
{
    static void Log(object? o) => Console.WriteLine(o);

    static async System.Threading.Tasks.Task Run(int k)
    {
        if (k % 2 == 0)
        {
            await System.Threading.Tasks.Task.Delay(1);
            Log("t");
        }
        else
        {
            Log("e");
        }
        /*@a*/await System.Threading.Tasks.Task.Yield();
        Log("after");
    }
    static void Main()
    {
        for (int k = 0; k < 4; k++)
        {
            try { Run(k).GetAwaiter().GetResult(); } catch (Exception e) { Console.WriteLine(e.GetType().Name + ": " + e.Message); }
            Console.WriteLine("--");
        }
    }
}

