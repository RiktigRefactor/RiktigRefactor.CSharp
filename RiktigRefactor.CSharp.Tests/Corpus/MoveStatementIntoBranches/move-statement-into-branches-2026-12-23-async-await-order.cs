// ATTACK a -
using System;
using System.Collections.Generic;

class P
{
    static void Log(object? o) => Console.WriteLine(o);
    static async System.Threading.Tasks.Task<string> Step(string s) { Log("start " + s); await System.Threading.Tasks.Task.Yield(); return s; }
    static async System.Threading.Tasks.Task Run(int k)
    {
        if (k % 2 == 0)
        {
            Log(await Step("t"));
        }
        else
        {
            if (k > 2) return;
            Log(await Step("e"));
        }
        /*@a*/Log(await Step("s"));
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

