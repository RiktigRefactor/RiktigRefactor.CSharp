// ATTACK a1 -
// ATTACK a4 -
// ATTACK a6 -
// ATTACK a9 -
// ATTACK a12 -
// ATTACK a17 -
// ATTACK a19 -
// ATTACK a22 -
// ATTACK a24 -
// ATTACK a31 -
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
        y = x;
        /*@a1*/if (In(2) || x > 3)
        {
            for (int i3 = 0; i3 < 3; i3++)
            {
                x = y * 2;
            }
            L(x);
            /*@a4*/if (In(2))
            {
                L(x);
                try
                {
                    L(x + 1);
                }
                catch (Exception)
                {
                    L(y * 2);
                    L(y * 2);
                    L(y * 2);
                }
                /*@a6*/if ((object)x is int p7)
                {
                    L(x);
                    L(G());
                    x = y;
                }
                else
                {
                    L(G());
                }
            }
            throw new Exception("t" + x);
        }
        else
        {
            try
            {
                try
                {
                    L(x);
                    L(y * 2);
                }
                catch (Exception)
                {
                    L(G());
                    L(x + 1);
                    int z8_2 = 4;
                    L(z8_2);
                }
                /*@a9*/if (!In(2))
                {
                    L(G());
                    L(7);
                    L(x);
                }
                else if ((object)x is int p11)
                    L(y);
                else
                {
                    L(y);
                    return G();
                }
                /*@a12*/if (x % 2 == 0)
                {
                    using var d14 = new D(x);
                    L(y);
                    L(1);
                    return G();
                }
                else if (In(1))
                {
                    int z16_1 = G();
                    fs.Add(() => z16_1++);
                    L(3);
                    L(y);
                    throw new Exception("t" + x);
                }
            }
            catch (Exception)
            {
                /*@a17*/if (In(3) && y > 2)
                {
                    y = x;
                    L(x + 1);
                    L(x);
                    throw new Exception("t" + x);
                }
                else
                {
                    y = x + 1;
                }
            }
            /*@a19*/if (x < y)
            {
                for (int i21 = 0; i21 < 3; i21++)
                {
                    L(3);
                    L(G());
                    y = x + 1;
                }
                L(y);
            }
            throw new Exception("t" + x);
            return x + y;
        }
        /*@a22*/if (In(3) || x > 3)
        {
            try
            {
                /*@a24*/if (x < y)
                {
                    y = y;
                }
                else if (In(0))
                {
                    int z27_0 = 5;
                    fs.Add(() => z27_0++);
                    int z28_3 = y;
                    L(z28_3);
                    x = x;
                }
            }
            catch (Exception)
            {
                int z29_0 = 1;
                L(z29_0);
                for (int i30 = 0; i30 < 3; i30++)
                {
                    x = G();
                    L(y);
                    L(x);
                }
            }
            L(x);
            switch (x % 2)
            {
                case 0:
                    switch (x % 2)
                    {
                        case 0:
                            L(y);
                            L(y);
                            break;
                        default:
                            x = y * 2;
                            x = 1;
                            break;
                    }
                    break;
                default:
                    /*@a31*/if (x < y)
                    {
                        L(y * 2);
                        L(y);
                        break;
                    }
                    else
                    {
                        L(x);
                        int z33_3 = 4;
                        L(z33_3);
                    }
                    /*@a34*/if (!In(2))
                    {
                        L(y);
                        int z36_2 = y * 2;
                        fs.Add(() => z36_2++);
                        L(x);
                    }
                    break;
            }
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
