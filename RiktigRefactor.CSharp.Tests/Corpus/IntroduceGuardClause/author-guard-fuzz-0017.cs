// ATTACK a1 -
// ATTACK a3 -
// ATTACK a5 -
// ATTACK a7 -
// ATTACK a9 -
// ATTACK a11 -
// ATTACK a14 -
// ATTACK a18 -
// ATTACK a21 -
// ATTACK a25 -
// ATTACK a27 -
// ATTACK a29 -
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
        /*@a1*/if (x % 2 == 0)
        {
            /*@a3*/if (In(0))
            {
                x = y * 2;
                try
                {
                    L(y);
                }
                finally
                {
                    y = y;
                    y = y * 2;
                }
                /*@a5*/if (In(0) || x > 3)
                {
                    L(y * 2);
                    L(x);
                    L(y * 2);
                }
                return x;
            }
            else
            {
                /*@a7*/if (In(3))
                {
                    L(G());
                    throw new Exception("t" + x);
                }
            }
            /*@a9*/if (!In(3))
            {
                x = G();
                /*@a11*/if (x < y)
                {
                    L(y);
                    L(y * 2);
                }
                return x + y;
            }
            else if (In(3))
            {
                /*@a14*/if (In(1) && y > 2)
                {
                    L(x + 1);
                    L(G());
                    L(G());
                }
                else if (x < y)
                {
                    L(x);
                    L(1);
                }
                else
                {
                    x = y * 2;
                    x = G();
                    L(y);
                }
                int z17_0 = x;
                L(z17_0);
                /*@a18*/if (In(3) || x > 3)
                {
                    x = y * 2;
                    L(0);
                }
                else if (x % 2 == 0)
                {
                    L(G());
                }
                else
                {
                    L(x);
                    throw new Exception("t" + x);
                }
            }
            else
            {
                /*@a21*/if (In(0))
                {
                    L(x + 1);
                    y = x + 1;
                }
                else if (In(2))
                {
                    L(3);
                    L(y);
                }
                else
                {
                    x = 5;
                    x = y * 2;
                    return G();
                }
                y = y;
                y = x + 1;
            }
            return x;
        }
        else
        {
            for (int i24 = 0; i24 < 3; i24++)
            {
                /*@a25*/if (!In(3))
                    y = x + 1;
                switch (x % 2)
                {
                    case 0:
                        L(x);
                        break;
                    default:
                        L(x);
                        break;
                }
            }
            /*@a27*/if (x % 2 == 0)
                y = x;
            throw new Exception("t" + x);
        }
        /*@a29*/if (In(3) || x > 3)
        {
            L(x);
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
