// ATTACK a2 -
// ATTACK a4 -
// ATTACK a8 -
// ATTACK a10 -
// ATTACK a13 -
// ATTACK a16 -
// ATTACK a19 -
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
        using var d1 = new D(x);
        /*@a2*/if (In(2))
        {
            /*@a4*/if (In(0))
            {
                for (int i6 = 0; i6 < 3; i6++)
                {
                    L(G());
                    L(G());
                    L(x);
                }
                return x;
            }
            int z7_3 = y * 2;
            L(z7_3);
            /*@a8*/if (!In(2))
            {
                /*@a10*/if (x < y)
                {
                    L(x);
                    L(y);
                    throw new Exception("t" + x);
                }
                else if (x % 2 == 0)
                {
                    L(x);
                    L(y);
                    L(x);
                    return x;
                }
                else
                {
                    L(y * 2);
                }
                /*@a13*/if (x < y)
                {
                    L(y);
                }
                return G();
                return x;
            }
            else if (In(0) && y > 2)
            {
                /*@a16*/if (x < y)
                {
                    L(x);
                    int z18_0 = y * 2;
                    L(z18_0);
                    L(y);
                }
                /*@a19*/if (x < y)
                {
                    L(y);
                    L(x);
                }
                else
                {
                    L(8);
                    x = y * 2;
                    using var d21 = new D(x);
                    return x;
                }
                try
                {
                    y = G();
                    L(x + 1);
                    L(y * 2);
                }
                finally
                {
                    L(x);
                    x = y;
                    int z22_3 = y;
                    L(z22_3);
                }
            }
            else
            {
                using var d23 = new D(x);
                throw new Exception("t" + x);
            }
        }
        else
        {
            int z24_2 = G();
            fs.Add(() => z24_2++);
            int z25_3 = x;
            L(z25_3);
            L(x);
        }
        L(y);
        L(x);
        for (int i26 = 0; i26 < 3; i26++)
        {
            x = 7;
        }
        using var d27 = new D(x);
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
