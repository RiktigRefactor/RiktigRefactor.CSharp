// ATTACK a1 -
// ATTACK a3 -
// ATTACK a8 -
// ATTACK a10 -
// ATTACK a14 -
// ATTACK a18 -
// ATTACK a20 -
// ATTACK a22 -
// ATTACK a24 -
// ATTACK a34 -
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
        L(x);
        y = y;
        /*@a1*/if (!In(2))
        {
            try
            {
                /*@a3*/if (x % 2 == 0)
                {
                    L(x + 1);
                    L(x);
                    y = 1;
                }
                else if (!In(1))
                {
                    y = G();
                    return G();
                }
                else
                {
                    int z6_1 = 3;
                    fs.Add(() => z6_1++);
                    L(x);
                }
                int z7_3 = y * 2;
                L(z7_3);
            }
            finally
            {
                /*@a8*/if (In(3) || x > 3)
                {
                    L(G());
                    L(x);
                    L(G());
                }
                else
                {
                    x = G();
                    throw new Exception("t" + x);
                }
                /*@a10*/if (x % 2 == 0)
                    y = y * 2;
                else if (In(0) || x > 3)
                {
                    L(4);
                    L(x);
                    throw new Exception("t" + x);
                }
                else
                {
                    y = y * 2;
                    L(2);
                    y = x + 1;
                }
                L(y);
            }
            using var d13 = new D(x);
            y = y;
        }
        L(x);
        /*@a14*/if (In(3) && y > 2)
        {
            int z16_1 = x;
            fs.Add(() => z16_1++);
            y = G();
        }
        else if (x < y)
        {
            /*@a18*/if (!In(0))
            {
                /*@a20*/if (x < y)
                {
                    L(y);
                    L(x);
                }
            }
            return x;
        }
        switch (x % 2)
        {
            case 0:
                /*@a22*/if (In(1) || x > 3)
                {
                    /*@a24*/if (In(2) || x > 3)
                    {
                        L(y * 2);
                        y = x;
                    }
                    else if (In(2) || x > 3)
                    {
                        int z27_3 = 8;
                        L(z27_3);
                        x = y;
                        return x;
                    }
                    else
                    {
                        L(x + 1);
                        break;
                    }
                    x = x;
                }
                for (int i29 = 0; i29 < 3; i29++)
                {
                    using var d30 = new D(x);
                    using var d31 = new D(x);
                }
                break;
            default:
                L(x);
                lab32:
                L(x);
                int z33_2 = 0;
                fs.Add(() => z33_2++);
                x = G();
                if (G() < 9) goto lab32;
                /*@a34*/if (In(0))
                {
                    y = x + 1;
                }
                else if (In(2))
                {
                    for (int i37 = 0; i37 < 3; i37++)
                    {
                        int z38_1 = x + 1;
                        L(z38_1);
                        L(y * 2);
                    }
                    int z39_0 = 7;
                    fs.Add(() => z39_0++);
                    L(y);
                    return x + y;
                }
                else
                {
                    try
                    {
                        L(7);
                        L(x);
                    }
                    catch (Exception)
                    {
                        using var d40 = new D(x);
                        L(y);
                    }
                    return x + y;
                }
                break;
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
