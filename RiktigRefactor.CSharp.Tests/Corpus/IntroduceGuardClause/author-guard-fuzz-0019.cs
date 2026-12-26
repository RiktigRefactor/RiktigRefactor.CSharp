// ATTACK a4 -
// ATTACK a6 -
// ATTACK a10 -
// ATTACK a13 -
// ATTACK a15 -
// ATTACK a17 -
// ATTACK a21 -
// ATTACK a23 -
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
        lab1:
        L(x);
        int z2_3 = y;
        fs.Add(() => z2_3++);
        y = y;
        for (int i3 = 0; i3 < 3; i3++)
        {
            /*@a4*/if ((object)x is int p5)
            {
                L(y * 2);
                L(y * 2);
            }
            else
            {
                L(x + 1);
                y = 5;
                L(x);
                throw new Exception("t" + x);
            }
            /*@a6*/if ((object)x is int p7)
            {
                y = y;
                L(y * 2);
                return x + y;
            }
            else
            {
                int z8_1 = x;
                fs.Add(() => z8_1++);
                return G();
            }
            L(y);
        }
        if (G() < 9) goto lab1;
        int z9_0 = x;
        L(z9_0);
        y = y * 2;
        /*@a10*/if (In(0) || x > 3)
        {
            try
            {
                using var d12 = new D(x);
                L(x);
            }
            finally
            {
                /*@a13*/if ((object)x is int p14)
                {
                    L(x + 1);
                    throw new Exception("t" + x);
                }
                /*@a15*/if (!In(2))
                {
                    L(G());
                    L(x);
                }
                else
                {
                    L(x + 1);
                    L(2);
                    throw new Exception("t" + x);
                }
                /*@a17*/if (In(2))
                {
                    int z19_3 = 6;
                    L(z19_3);
                    L(8);
                }
                else
                {
                    L(x + 1);
                    throw new Exception("t" + x);
                }
            }
            for (int i20 = 0; i20 < 3; i20++)
            {
                /*@a21*/if (!In(0))
                {
                    L(x);
                    return x + y;
                }
                else
                {
                    L(6);
                    y = 0;
                    continue;
                }
            }
            L(y);
            throw new Exception("t" + x);
        }
        /*@a23*/if (In(2) && y > 2)
            y = x;
        throw new Exception("t" + x);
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
