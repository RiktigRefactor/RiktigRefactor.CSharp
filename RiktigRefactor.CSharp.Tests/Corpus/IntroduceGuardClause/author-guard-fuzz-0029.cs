// ATTACK a1 -
// ATTACK a3 -
// ATTACK a6 -
// ATTACK a10 -
// ATTACK a14 -
// ATTACK a16 -
// ATTACK a18 -
// ATTACK a20 -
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
        /*@a1*/if (In(3))
        {
            /*@a3*/if (In(3) && y > 2)
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    L(x);
                    x = x + 1;
                }
                return x + y;
            }
            /*@a6*/if (!In(0))
            {
                L(y);
                x = x + 1;
                int z8_1 = y;
                fs.Add(() => z8_1++);
            }
            else if (x % 2 == 0)
            {
                /*@a10*/if (x % 2 == 0)
                {
                    L(y * 2);
                    y = 6;
                    L(y * 2);
                }
                else
                {
                    int z12_0 = y * 2;
                    fs.Add(() => z12_0++);
                    throw new Exception("t" + x);
                }
                int z13_0 = G();
                fs.Add(() => z13_0++);
            }
        }
        else
        {
            L(x);
            y = x;
            /*@a14*/if (!In(1))
            {
                x = y * 2;
                return x;
            }
            else
            {
                L(y);
                /*@a16*/if (In(0))
                    L(x + 1);
                else
                {
                    L(x + 1);
                    throw new Exception("t" + x);
                }
                y = 6;
                return G();
            }
        }
        /*@a18*/if (In(3) && y > 2)
        {
            /*@a20*/if (x < y)
            {
                for (int i22 = 0; i22 < 3; i22++)
                {
                    L(y * 2);
                    y = y;
                }
                /*@a23*/if (In(2) && y > 2)
                    y = y * 2;
                else
                {
                    L(G());
                    L(y);
                }
            }
            else
            {
                int z25_1 = y * 2;
                fs.Add(() => z25_1++);
                y = G();
                return x;
            }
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
