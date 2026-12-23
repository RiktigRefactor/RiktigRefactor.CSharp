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
        int y = 0;
        if (k % 2 == 0)
        {
            W _ = new W();
            Log(_);
        }
        else
        {
            Log("e");
        }
        /*@a*/(y, (_, _)) = (k, (1, 2));
        Log(y);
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
class W { public static implicit operator W(int i) { Console.WriteLine("conv " + i); return new W(); } public override string ToString() => "W"; }
