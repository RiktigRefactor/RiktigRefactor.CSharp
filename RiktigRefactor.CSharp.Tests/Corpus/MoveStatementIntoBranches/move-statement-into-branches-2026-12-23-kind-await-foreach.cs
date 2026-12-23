// ATTACK a -
using System;
using System.Collections.Generic;

class P
{
    static void Log(object? o) => Console.WriteLine(o);
    static async IAsyncEnumerable<int> Gen(int k) { yield return k; await System.Threading.Tasks.Task.Yield(); yield return k + 1; }
    static async System.Threading.Tasks.Task Run(int k)
    {
        if (k % 2 == 0)
        {
            Log("t");
        }
        else
        {
            Log("e");
        }
        /*@a*/await foreach (var x in Gen(k)) Log(x);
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

