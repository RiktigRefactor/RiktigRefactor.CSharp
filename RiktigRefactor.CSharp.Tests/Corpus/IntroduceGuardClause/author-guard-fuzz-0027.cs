// ATTACK a1 -
// ATTACK a6 -
// ATTACK a9 -
// ATTACK a12 -
// ATTACK a15 -
// ATTACK a17 -
// ATTACK a21 -
// ATTACK a23 -
// ATTACK a26 -
// ATTACK a28 -
// ATTACK a31 -
// ATTACK a33 -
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
        y = 6;
        try
        {
            L(y);
        }
        catch (Exception)
        {
            /*@a1*/if ((object)x is int p2)
            {
                int z3_0 = G();
                fs.Add(() => z3_0++);
            }
            else if (!In(2))
            {
                using var d5 = new D(x);
                /*@a6*/if (In(0) || x > 3)
                {
                    L(x + 1);
                    L(1);
                    y = y * 2;
                }
                else
                {
                    using var d8 = new D(x);
                    L(G());
                    L(y);
                }
                /*@a9*/if (x % 2 == 0)
                {
                    L(y);
                    L(x);
                    L(y);
                }
                else if (x < y)
                {
                    L(y * 2);
                    L(y);
                    L(x + 1);
                    return x;
                }
                else
                {
                    y = y;
                    L(x);
                    y = x + 1;
                    return G();
                }
            }
            else
                y = G();
            /*@a12*/if (In(2) && y > 2)
            {
                for (int i14 = 0; i14 < 3; i14++)
                {
                    L(7);
                }
                switch (x % 2)
                {
                    case 0:
                        L(G());
                        L(0);
                        break;
                    default:
                        L(y * 2);
                        L(x + 1);
                        break;
                }
            }
            else
            {
                /*@a15*/if (x % 2 == 0)
                {
                    L(x + 1);
                    L(y * 2);
                    L(y);
                }
                throw new Exception("t" + x);
            }
            try
            {
                /*@a17*/if (In(2))
                {
                    L(x + 1);
                    L(y);
                }
                else if (In(0) && y > 2)
                {
                    int z20_1 = G();
                    fs.Add(() => z20_1++);
                    y = x + 1;
                }
                else
                {
                    L(x);
                    x = x + 1;
                    return x;
                }
            }
            finally
            {
                /*@a21*/if (x < y)
                {
                    L(7);
                    L(x);
                }
                throw new Exception("t" + x);
            }
        }
        y = y;
        x = G();
        L(x);
        /*@a23*/if (In(3))
        {
            L(x);
            return x + y;
        }
        else
        {
            switch (x % 2)
            {
                case 0:
                    for (int i25 = 0; i25 < 3; i25++)
                    {
                        y = y * 2;
                        L(0);
                    }
                    /*@a26*/if (In(1) && y > 2)
                    {
                        L(3);
                    }
                    else
                    {
                        L(G());
                        L(0);
                        return x + y;
                    }
                    y = x + 1;
                    break;
                default:
                    /*@a28*/if (In(0) || x > 3)
                    {
                        L(y);
                        return x;
                    }
                    else
                    {
                        using var d30 = new D(x);
                        L(x);
                        y = G();
                        break;
                    }
                    break;
            }
            /*@a31*/if (x % 2 == 0)
            {
                /*@a33*/if (In(0) || x > 3)
                {
                    L(4);
                    L(y * 2);
                }
                else
                {
                    L(y * 2);
                    L(G());
                    L(x);
                    throw new Exception("t" + x);
                }
                int z35_1 = y;
                fs.Add(() => z35_1++);
            }
            return x;
            return x + y;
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
