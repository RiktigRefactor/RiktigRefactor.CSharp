// ATTACK a1 -
// ATTACK a4 -
// ATTACK a6 -
// ATTACK a8 -
// ATTACK a10 -
// ATTACK a12 -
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
        /*@a1*/if (x < y)
        {
            int z3_0 = x + 1;
            L(z3_0);
            /*@a4*/if (x < y)
            {
                /*@a6*/if (!In(1))
                {
                    L(x + 1);
                    L(G());
                    return x + y;
                }
                else
                    L(G());
                /*@a8*/if ((object)x is int p9)
                {
                    L(x + 1);
                    L(5);
                    x = x + 1;
                }
                return G();
            }
            return x + y;
            return x + y;
        }
        /*@a10*/if (In(2))
            x = y;
        else
        {
            /*@a12*/if (In(3) && y > 2)
            {
                x = y;
                y = y * 2;
                int z14_1 = x;
                L(z14_1);
            }
            throw new Exception("t" + x);
        }
        x = 4;
        y = G();
        y = G();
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
