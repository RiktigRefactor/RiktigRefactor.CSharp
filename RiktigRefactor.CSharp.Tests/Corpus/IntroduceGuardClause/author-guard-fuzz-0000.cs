// ATTACK a2 -
// ATTACK a4 -
// ATTACK a6 -
// ATTACK a8 -
// ATTACK a12 -
// ATTACK a14 -
// ATTACK a18 -
// ATTACK a20 -
// ATTACK a22 -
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
        for (int i1 = 0; i1 < 3; i1++)
        {
            y = 6;
            L(y);
        }
        y = y;
        /*@a2*/if (!In(0))
        {
            x = x + 1;
            y = x;
        }
        else
        {
            /*@a4*/if (x < y)
            {
                y = y;
                switch (x % 2)
                {
                    case 0:
                        L(7);
                        break;
                    default:
                        L(x + 1);
                        break;
                }
            }
            else
            {
                y = y * 2;
                return x + y;
            }
            L(x);
            return G();
        }
        /*@a6*/if (In(0))
        {
            x = x + 1;
            /*@a8*/if (x % 2 == 0)
            {
                L(y);
                for (int i10 = 0; i10 < 3; i10++)
                {
                    L(G());
                }
            }
            else if (In(2) || x > 3)
            {
                /*@a12*/if (In(1) && y > 2)
                {
                    x = 5;
                    L(x);
                    return x;
                }
                try
                {
                    L(y);
                }
                finally
                {
                    x = y;
                    L(x);
                }
                /*@a14*/if (x % 2 == 0)
                {
                    L(y);
                }
                return x + y;
                return x + y;
            }
            else
            {
                for (int i16 = 0; i16 < 3; i16++)
                {
                    L(0);
                    L(y);
                }
                return G();
            }
        }
        else
        {
            y = x + 1;
            x = 2;
        }
        try
        {
            L(x);
            int z17_0 = y * 2;
            fs.Add(() => z17_0++);
            /*@a18*/if (In(1))
            {
                x = x + 1;
                /*@a20*/if (!In(0))
                {
                    x = y * 2;
                }
                return x + y;
            }
            throw new Exception("t" + x);
        }
        catch (Exception)
        {
            /*@a22*/if (In(2))
            {
                for (int i24 = 0; i24 < 3; i24++)
                {
                    L(y);
                    L(y);
                }
            }
            return x + y;
        }
        int z25_0 = 3;
        L(z25_0);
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
