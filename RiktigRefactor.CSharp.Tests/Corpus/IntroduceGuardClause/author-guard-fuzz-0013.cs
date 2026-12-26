// ATTACK a1 -
// ATTACK a10 -
// ATTACK a12 -
// ATTACK a16 -
// ATTACK a18 -
// ATTACK a20 -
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
        /*@a1*/if ((object)x is int p2)
        {
            x = 4;
            int z3_0 = x + 1;
            L(z3_0);
            y = y * 2;
        }
        else if ((object)x is int p4)
        {
            for (int i5 = 0; i5 < 3; i5++)
            {
                int z6_0 = G();
                L(z6_0);
                for (int i7 = 0; i7 < 3; i7++)
                {
                    L(y * 2);
                    x = y * 2;
                    int z8_0 = x + 1;
                    L(z8_0);
                }
            }
            using var d9 = new D(x);
            /*@a10*/if (In(1) && y > 2)
            {
                /*@a12*/if (In(1) || x > 3)
                {
                    L(G());
                    x = 6;
                }
                throw new Exception("t" + x);
            }
        }
        else
        {
            for (int i14 = 0; i14 < 3; i14++)
            {
                int z15_2 = 7;
                L(z15_2);
                try
                {
                    x = x;
                }
                finally
                {
                    y = x;
                    L(y * 2);
                }
            }
        }
        /*@a16*/if (In(0) && y > 2)
        {
            y = 5;
            switch (x % 2)
            {
                case 0:
                    /*@a18*/if (x % 2 == 0)
                    {
                        L(y);
                        L(0);
                        L(y);
                    }
                    else
                    {
                        L(y);
                        throw new Exception("t" + x);
                    }
                    break;
                default:
                    /*@a20*/if (x % 2 == 0)
                    {
                        y = x + 1;
                        int z22_2 = x + 1;
                        L(z22_2);
                    }
                    else if (x < y)
                    {
                        L(1);
                        int z24_2 = y * 2;
                        L(z24_2);
                        x = y;
                    }
                    else
                    {
                        y = 3;
                        return x;
                    }
                    for (int i25 = 0; i25 < 3; i25++)
                    {
                        L(x);
                        x = 6;
                    }
                    break;
            }
            int z26_0 = x;
            fs.Add(() => z26_0++);
        }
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
