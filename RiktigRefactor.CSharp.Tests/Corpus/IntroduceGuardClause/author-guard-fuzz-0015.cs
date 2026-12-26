// ATTACK a1 -
// ATTACK a3 -
// ATTACK a7 -
// ATTACK a9 -
// ATTACK a14 -
// ATTACK a17 -
// ATTACK a19 -
// ATTACK a21 -
// ATTACK a23 -
// ATTACK a26 -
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
        y = 2;
        try
        {
            /*@a1*/if (x < y)
            {
                /*@a3*/if (!In(2))
                {
                    using var d5 = new D(x);
                }
                return x;
            }
            return G();
        }
        finally
        {
            switch (x % 2)
            {
                case 0:
                    y = 2;
                    int z6_3 = x + 1;
                    L(z6_3);
                    break;
                default:
                    L(y);
                    /*@a7*/if (In(3) || x > 3)
                    {
                        L(x + 1);
                        L(y * 2);
                    }
                    else
                    {
                        L(x);
                        throw new Exception("t" + x);
                    }
                    x = G();
                    break;
            }
            /*@a9*/if (In(2) || x > 3)
            {
                for (int i11 = 0; i11 < 3; i11++)
                {
                    L(7);
                    using var d12 = new D(x);
                    L(G());
                }
                throw new Exception("t" + x);
            }
            for (int i13 = 0; i13 < 3; i13++)
            {
                /*@a14*/if (In(2))
                    y = x;
                throw new Exception("t" + x);
            }
        }
        int z16_1 = y;
        fs.Add(() => z16_1++);
        y = G();
        L(y);
        /*@a17*/if (!In(0))
        {
            try
            {
                /*@a19*/if (x < y)
                    L(x);
                return x + y;
            }
            finally
            {
                x = y * 2;
                /*@a21*/if (In(3))
                {
                    x = y;
                    L(y * 2);
                    L(y * 2);
                }
                throw new Exception("t" + x);
            }
            L(x);
            /*@a23*/if (x < y)
            {
                int z25_1 = x;
                fs.Add(() => z25_1++);
                /*@a26*/if (!In(2))
                {
                    L(y);
                    L(y * 2);
                }
                else
                {
                    y = x + 1;
                    x = G();
                }
                for (int i28 = 0; i28 < 3; i28++)
                {
                    L(x);
                    L(x);
                    L(y);
                }
            }
        }
        else
        {
            using var d29 = new D(x);
            x = x + 1;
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
