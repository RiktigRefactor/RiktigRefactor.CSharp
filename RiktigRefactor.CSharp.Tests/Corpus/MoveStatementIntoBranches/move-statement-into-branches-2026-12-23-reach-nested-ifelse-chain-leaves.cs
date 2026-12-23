// ATTACK a -
using System;
using System.Collections.Generic;

class P
{
    static void Log(object? o) => Console.WriteLine(o);
    const bool Yes = true; static int[] arr = new int[1];
    enum E { A, B }
    [System.Diagnostics.CodeAnalysis.DoesNotReturn] static void Fail() => throw new Exception("fail");
    static T Never<T>() => throw new Exception("never");
    class D : IDisposable { public void Dispose() => Log("disp"); }
    static void Run(int k)
    {
        int k0 = k;
        if (k0 % 2 == 0)
        {
            Log("t");
            if (k > 2) { return; } else if (k > 1) { throw new Exception("m"); } else { while (true) { return; } }
        }
        else
        {
            Log("e");
        }
        /*@a*/Log("s" + k0);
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

