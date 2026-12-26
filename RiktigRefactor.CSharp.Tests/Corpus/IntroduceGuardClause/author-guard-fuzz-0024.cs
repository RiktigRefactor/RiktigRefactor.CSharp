// ATTACK a2 -
// ATTACK a4 -
// ATTACK a6 -
// ATTACK a9 -
// ATTACK a11 -
// ATTACK a15 -
// ATTACK a17 -
// ATTACK a19 -
// ATTACK a21 -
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
        x = 1;
        if (G() < 9) goto lab1;
        /*@a2*/if (In(3) || x > 3)
        {
            /*@a4*/if (x % 2 == 0)
            {
                /*@a6*/if (x % 2 == 0)
                {
                    L(x);
                    L(2);
                }
                return x;
            }
            else if (In(1) || x > 3)
            {
                /*@a9*/if (In(2))
                    L(x);
                return x;
                return x;
            }
            else
            {
                L(x);
                throw new Exception("t" + x);
            }
            L(x);
            /*@a11*/if (In(3))
            {
                try
                {
                    int z13_0 = x;
                    fs.Add(() => z13_0++);
                }
                catch (Exception)
                {
                    x = x + 1;
                    x = x;
                    L(y * 2);
                }
                x = x;
                return x + y;
            }
            else if (x < y)
            {
                x = G();
                L(y);
                x = x;
            }
            else
            {
                /*@a15*/if (In(0) && y > 2)
                {
                    L(G());
                    L(2);
                }
                throw new Exception("t" + x);
                throw new Exception("t" + x);
            }
            return G();
        }
        /*@a17*/if (x % 2 == 0)
        {
            /*@a19*/if (x % 2 == 0)
            {
                x = x + 1;
                L(x);
                /*@a21*/if (x % 2 == 0)
                    x = x;
                else
                {
                    L(0);
                    x = G();
                    return G();
                }
                return x + y;
            }
            else
            {
                int z23_1 = x;
                L(z23_1);
                switch (x % 2)
                {
                    case 0:
                        L(7);
                        break;
                    default:
                        L(y);
                        break;
                }
            }
        }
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
