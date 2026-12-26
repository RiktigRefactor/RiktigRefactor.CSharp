// ATTACK a1 -
// ATTACK a5 -
// ATTACK a8 -
// ATTACK a11 -
// ATTACK a14 -
// ATTACK a20 -
// ATTACK a22 -
// ATTACK a25 -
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
        y = G();
        /*@a1*/if (x < y)
        {
            using var d3 = new D(x);
            lab4:
            L(x);
            /*@a5*/if (In(0) && y > 2)
            {
                L(y);
                L(G());
                return x + y;
            }
            else
            {
                using var d7 = new D(x);
                L(y * 2);
                L(y * 2);
                throw new Exception("t" + x);
            }
            y = x + 1;
            if (G() < 9) goto lab4;
            return x;
        }
        else
        {
            L(x);
        }
        /*@a8*/if (In(0))
        {
            for (int i10 = 0; i10 < 3; i10++)
            {
                /*@a11*/if (In(1) && y > 2)
                {
                    L(x);
                    L(y * 2);
                    int z13_0 = G();
                    fs.Add(() => z13_0++);
                }
                else
                {
                    y = y;
                    L(x);
                }
                /*@a14*/if (In(1) && y > 2)
                    L(3);
                break;
            }
            switch (x % 2)
            {
                case 0:
                    int z16_3 = x + 1;
                    fs.Add(() => z16_3++);
                    break;
                default:
                    y = x + 1;
                    for (int i17 = 0; i17 < 3; i17++)
                    {
                        y = G();
                        int z18_2 = 0;
                        L(z18_2);
                        L(x + 1);
                    }
                    try
                    {
                        L(y);
                        L(y);
                        L(x);
                    }
                    finally
                    {
                        L(x + 1);
                        x = x;
                        L(x);
                    }
                    break;
            }
            for (int i19 = 0; i19 < 3; i19++)
            {
                x = y;
            }
        }
        else
        {
            /*@a20*/if (In(2) || x > 3)
            {
                switch (x % 2)
                {
                    case 0:
                        L(x + 1);
                        break;
                    default:
                        L(G());
                        break;
                }
                x = x + 1;
            }
            return G();
        }
        x = G();
        /*@a22*/if (x < y)
        {
            int z24_0 = y;
            L(z24_0);
            return x + y;
        }
        /*@a25*/if (x < y)
        {
            for (int i27 = 0; i27 < 3; i27++)
            {
                try
                {
                    L(y * 2);
                }
                catch (Exception)
                {
                    L(x);
                }
            }
            int z28_0 = x + 1;
            L(z28_0);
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
