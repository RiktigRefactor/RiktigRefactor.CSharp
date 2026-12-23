// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

class P
{
    static void Log(object? o) => Console.WriteLine(o);
    static int f;
    static async System.Threading.Tasks.Task Go(int k)
    {
        if (k % 2 == 0)
        {
            Log("t");
        }
        else
        {
            Log("e");
        }
        /*@a*/Log(await new W(k
            + 1));
    }
    static void Run(int k)
    {
        Go(k).GetAwaiter().GetResult();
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
class W { public W(int i) { } }
static class X { public static TaskAwaiter<string> GetAwaiter(this W w) => System.Threading.Tasks.Task.FromResult(E(w)).GetAwaiter(); static string E(object o, [CallerArgumentExpression("o")] string? e = null) => e ?? "null"; }
