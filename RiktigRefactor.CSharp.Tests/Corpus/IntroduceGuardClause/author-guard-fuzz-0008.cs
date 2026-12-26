// ATTACK a1 -
// ATTACK a3 -
// ATTACK a5 -
// ATTACK a8 -
// ATTACK a10 -
// ATTACK a12 -
// ATTACK a15 -
// ATTACK a18 -
// ATTACK a20 -
// ATTACK a22 -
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
        try
        {
            /*@a1*/if (x < y)
                y = y * 2;
            return x + y;
        }
        finally
        {
            /*@a3*/if (x % 2 == 0)
            {
                y = G();
                x = 2;
            }
            throw new Exception("t" + x);
        }
        x = 2;
        /*@a5*/if (In(2) && y > 2)
        {
            y = 8;
            using var d7 = new D(x);
            return G();
        }
        /*@a8*/if (In(1) && y > 2)
        {
            /*@a10*/if (In(0) && y > 2)
            {
                x = 7;
                /*@a12*/if (!In(2))
                {
                    y = x + 1;
                    L(x);
                }
                return x;
                return G();
            }
            return x + y;
        }
        int z14_3 = y * 2;
        L(z14_3);
        /*@a15*/if (x % 2 == 0)
        {
            x = G();
            int z17_3 = G();
            fs.Add(() => z17_3++);
            return x;
        }
        else
        {
            /*@a18*/if (In(2) || x > 3)
            {
                /*@a20*/if ((object)x is int p21)
                {
                    L(y);
                    L(0);
                    L(7);
                }
                return x + y;
                return G();
            }
            /*@a22*/if (In(1) && y > 2)
            {
                for (int i24 = 0; i24 < 3; i24++)
                {
                    L(y);
                }
                L(x);
            }
            else
            {
                y = x + 1;
                return x;
            }
            int z25_3 = G();
            fs.Add(() => z25_3++);
        }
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
