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
        var c = new D2();
        if (k % 2 == 0)
        {
            Log("t");
        }
        else
        {
            Log("e");
        }
        /*@a*/c.M(k
            + 1);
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
class B2 { public virtual void M(int v, [CallerArgumentExpression("v")] string? e = null) => Console.WriteLine(e); }
class D2 : B2 { public override void M(int v, string? e = null) => Console.WriteLine("D:" + e); }
