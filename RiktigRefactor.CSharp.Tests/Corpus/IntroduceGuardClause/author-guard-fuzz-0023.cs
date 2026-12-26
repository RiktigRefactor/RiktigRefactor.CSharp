// ATTACK a1 -
// ATTACK a5 -
// ATTACK a7 -
// ATTACK a10 -
// ATTACK a13 -
// ATTACK a15 -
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
        x = x;
        /*@a1*/if (In(1) || x > 3)
        {
            using var d3 = new D(x);
            return x + y;
        }
        else if ((object)x is int p4)
        {
            y = x + 1;
            x = 2;
        }
        else
        {
            /*@a5*/if (x % 2 == 0)
            {
                /*@a7*/if ((object)x is int p8)
                    L(y * 2);
                return G();
            }
            else if (x < y)
            {
                /*@a10*/if (x % 2 == 0)
                    L(G());
                else
                {
                    L(G());
                    return x;
                }
            }
            else
            {
                try
                {
                    L(x);
                    L(y * 2);
                }
                finally
                {
                    int z12_3 = G();
                    L(z12_3);
                }
            }
        }
        y = y * 2;
        /*@a13*/if (In(3) || x > 3)
        {
            x = y * 2;
        }
        else
        {
            /*@a15*/if (In(0) && y > 2)
                x = y;
            return x;
        }
        x = y;
        x = x + 1;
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
