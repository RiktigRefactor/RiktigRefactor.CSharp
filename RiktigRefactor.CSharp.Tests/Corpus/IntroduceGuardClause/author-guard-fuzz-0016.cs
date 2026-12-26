// ATTACK a1 -
// ATTACK a6 -
// ATTACK a8 -
// ATTACK a12 -
// ATTACK a14 -
// ATTACK a17 -
// ATTACK a20 -
// ATTACK a22 -
// ATTACK a24 -
// ATTACK a26 -
// ATTACK a28 -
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
            switch (x % 2)
            {
                case 0:
                    for (int i3 = 0; i3 < 3; i3++)
                    {
                        L(x);
                    }
                    try
                    {
                        L(x + 1);
                    }
                    finally
                    {
                        x = x + 1;
                        L(y * 2);
                    }
                    break;
                default:
                    for (int i4 = 0; i4 < 3; i4++)
                    {
                        L(G());
                    }
                    L(x);
                    L(x);
                    break;
            }
            int z5_1 = y * 2;
            L(z5_1);
            /*@a6*/if (In(2) && y > 2)
            {
                try
                {
                    x = y * 2;
                    L(y);
                }
                finally
                {
                    L(x);
                }
                /*@a8*/if (In(2) && y > 2)
                {
                    L(y);
                }
                else
                {
                    L(x);
                    y = y * 2;
                    return x + y;
                }
                using var d10 = new D(x);
                return x;
            }
        }
        else if (In(2))
        {
            /*@a12*/if (x % 2 == 0)
            {
                /*@a14*/if (!In(2))
                {
                    using var d16 = new D(x);
                }
                x = x;
            }
            else
            {
                /*@a17*/if (x % 2 == 0)
                {
                    L(y);
                    L(x);
                    return x + y;
                }
                int z19_3 = x + 1;
                fs.Add(() => z19_3++);
                /*@a20*/if ((object)x is int p21)
                    L(x);
                return G();
            }
        }
        else
        {
            x = G();
            /*@a22*/if (In(3) || x > 3)
            {
                /*@a24*/if (In(0) || x > 3)
                    x = G();
                return x + y;
            }
            else
            {
                x = x;
                return G();
            }
            return G();
        }
        /*@a26*/if (!In(0))
        {
            /*@a28*/if (!In(3))
            {
                try
                {
                    L(x);
                    L(x);
                }
                finally
                {
                    L(x + 1);
                    L(3);
                }
            }
            return x + y;
        }
        return x + y;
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
