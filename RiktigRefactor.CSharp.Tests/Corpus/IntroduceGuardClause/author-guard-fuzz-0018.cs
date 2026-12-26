// ATTACK a3 -
// ATTACK a5 -
// ATTACK a7 -
// ATTACK a9 -
// ATTACK a12 -
// ATTACK a15 -
// ATTACK a19 -
// ATTACK a22 -
// ATTACK a24 -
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
        try
        {
            lab1:
            L(x);
            L(y);
            y = y;
            L(x);
            if (G() < 9) goto lab1;
            lab2:
            L(x);
            /*@a3*/if (!In(2))
            {
                x = x;
                return x;
            }
            if (G() < 9) goto lab2;
        }
        catch (Exception)
        {
            try
            {
                L(y);
                /*@a5*/if (In(3) || x > 3)
                {
                    L(x + 1);
                    L(G());
                    y = x;
                }
                else
                {
                    y = x;
                    L(y * 2);
                }
            }
            catch (Exception)
            {
                y = x + 1;
                /*@a7*/if (In(0) || x > 3)
                {
                    L(x + 1);
                    L(y);
                    return x + y;
                }
                /*@a9*/if (x % 2 == 0)
                {
                    int z11_3 = x;
                    fs.Add(() => z11_3++);
                    y = G();
                    L(y);
                }
                else
                {
                    y = 1;
                    x = y;
                }
            }
        }
        /*@a12*/if (In(3))
        {
            int z14_0 = y;
            fs.Add(() => z14_0++);
            L(x);
            /*@a15*/if (x % 2 == 0)
            {
                for (int i17 = 0; i17 < 3; i17++)
                {
                    L(y);
                    L(G());
                }
            }
            throw new Exception("t" + x);
            return x;
        }
        for (int i18 = 0; i18 < 3; i18++)
        {
            /*@a19*/if (In(2) || x > 3)
            {
                int z21_3 = x;
                fs.Add(() => z21_3++);
                break;
            }
            /*@a22*/if ((object)x is int p23)
            {
                y = y * 2;
                /*@a24*/if (In(2) && y > 2)
                {
                    x = x;
                    L(x + 1);
                }
                return G();
            }
            continue;
        }
        /*@a26*/if (!In(1))
        {
            y = 4;
            L(y);
            int z28_1 = x + 1;
            L(z28_1);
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
