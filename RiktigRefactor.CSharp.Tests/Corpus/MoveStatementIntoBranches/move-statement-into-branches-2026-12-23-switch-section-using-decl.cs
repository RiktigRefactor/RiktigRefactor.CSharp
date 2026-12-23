// ATTACK a -
using System;
using System.Collections.Generic;

class P
{
    static void Log(object? o) => Console.WriteLine(o);

    static void Run(int k)
    {
        if (k % 2 == 0)
        {
            switch (k) { case 0: { using var d = new D(); Log("t"); break; } default: break; }
        }
        else
        {
            Log("e");
        }
        /*@a*/Log("s" + k);
        Log("after");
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
class D : IDisposable { public void Dispose() => Console.WriteLine("close"); }
