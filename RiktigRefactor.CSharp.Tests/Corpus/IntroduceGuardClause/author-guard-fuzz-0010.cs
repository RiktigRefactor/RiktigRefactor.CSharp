// ATTACK a1 -
// ATTACK a4 -
using System;
using System.Collections.Generic;
class P
{
    static int bits, g, steps;
    static readonly List<Action> fs = [];
    static bool In(int i) => (bits & (1 << (i + g++ % 2))) != 0;
    static int G() { L("g"); return g++; }
    static void L(object o) { if (++steps > 200) throw new OperationCanceledException(); Console.Write(o + " "); }
    class D(int n) : IDisposable { public void Dispose() => Console.Write("d" + n + " "); }
    static int Run()
    {
        int x = 0;
        int y = 3;
        L(y);
        /*@a1*/if (In(1) || x > 3)
        {
            for (int i3 = 0; i3 < 3; i3++)
            {
                /*@a4*/if (In(2) && y > 2)
                {
                    L(x);
                    L(x);
                    L(G());
                    return x;
                }
                else
                {
                    L(x + 1);
                }
            }
        }
        return x;
        return x * 10 + y;
    }
    static void Main()
    {
        for (bits = 0; bits < 32; bits++)
        {
            g = 0; steps = 0; fs.Clear();
            try { Console.Write("r" + Run()); foreach (var f in fs) f(); } catch (Exception e) { Console.Write(e.GetType().Name + e.Message); }
            Console.WriteLine();
        }
    }
}
