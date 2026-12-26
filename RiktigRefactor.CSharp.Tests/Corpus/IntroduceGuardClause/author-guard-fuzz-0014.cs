// ATTACK a1 -
// ATTACK a4 -
// ATTACK a7 -
// ATTACK a11 -
// ATTACK a13 -
// ATTACK a16 -
// ATTACK a18 -
// ATTACK a21 -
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
        y = x;
        /*@a1*/if (In(0) || x > 3)
        {
            y = y * 2;
            int z3_3 = G();
            L(z3_3);
            x = x;
            return x;
        }
        /*@a4*/if (x < y)
        {
            x = x + 1;
            switch (x % 2)
            {
                case 0:
                    /*@a7*/if (In(3) && y > 2)
                        L(x);
                    else if ((object)x is int p9)
                    {
                        L(x);
                    }
                    break;
                default:
                    L(y);
                    break;
            }
        }
        else if (In(3) || x > 3)
        {
            /*@a11*/if (x % 2 == 0)
            {
                /*@a13*/if (!In(0))
                {
                    L(G());
                    y = x + 1;
                    return x;
                }
                else
                {
                    L(x);
                    L(y);
                }
                int z15_3 = x + 1;
                L(z15_3);
            }
            else
            {
                switch (x % 2)
                {
                    case 0:
                        x = G();
                        L(x);
                        break;
                    default:
                        L(x);
                        L(y * 2);
                        y = G();
                        break;
                }
                /*@a16*/if (x < y)
                {
                    L(y);
                    L(x);
                }
                return G();
            }
        }
        y = y;
        /*@a18*/if (In(0) && y > 2)
        {
            L(y);
            lab20:
            L(x);
            /*@a21*/if (!In(1))
            {
                L(y);
                L(y * 2);
                x = 6;
            }
            for (int i23 = 0; i23 < 3; i23++)
            {
                int z24_1 = y * 2;
                fs.Add(() => z24_1++);
                L(5);
            }
            /*@a25*/if (!In(0))
            {
                L(x + 1);
                return x;
            }
            else if (!In(0))
                L(y * 2);
            else
            {
                L(x + 1);
                x = x;
                L(x);
                return G();
            }
            if (G() < 9) goto lab20;
            try
            {
                x = x + 1;
            }
            catch (Exception)
            {
                using var d28 = new D(x);
            }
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
