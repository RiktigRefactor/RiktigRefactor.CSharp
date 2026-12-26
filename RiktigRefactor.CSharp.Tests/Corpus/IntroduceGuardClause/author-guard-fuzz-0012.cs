// ATTACK a1 -
// ATTACK a3 -
// ATTACK a5 -
// ATTACK a7 -
// ATTACK a10 -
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
        /*@a1*/if (In(3))
        {
            /*@a3*/if (In(0) || x > 3)
            {
                /*@a5*/if ((object)x is int p6)
                {
                    L(x + 1);
                    L(G());
                    L(G());
                }
                else
                    L(y * 2);
                L(y);
                /*@a7*/if (x < y)
                {
                    L(y * 2);
                    L(0);
                    L(y);
                }
                else if (!In(2))
                {
                    L(x + 1);
                    L(4);
                    L(x + 1);
                    throw new Exception("t" + x);
                }
                else
                {
                    L(G());
                    L(x);
                    return x;
                }
                throw new Exception("t" + x);
            }
        }
        /*@a10*/if (In(2) && y > 2)
            x = x;
        return G();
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
