// ATTACK a1 -
// ATTACK a3 -
// ATTACK a8 -
// ATTACK a10 -
// ATTACK a13 -
// ATTACK a15 -
// ATTACK a17 -
// ATTACK a23 -
// ATTACK a25 -
// ATTACK a27 -
// ATTACK a32 -
// ATTACK a36 -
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
        y = G();
        x = G();
        /*@a1*/if (In(2) || x > 3)
        {
            /*@a3*/if (In(0))
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    y = x;
                    x = x + 1;
                    int z6_1 = G();
                    fs.Add(() => z6_1++);
                }
                return G();
            }
            int z7_3 = 1;
            L(z7_3);
            try
            {
                /*@a8*/if (x % 2 == 0)
                {
                    L(G());
                    L(y);
                    L(y * 2);
                    throw new Exception("t" + x);
                }
                else
                {
                    L(G());
                    L(G());
                    L(y * 2);
                    throw new Exception("t" + x);
                }
                /*@a10*/if (In(0) && y > 2)
                {
                    L(x + 1);
                    x = y;
                    L(3);
                    return G();
                }
            }
            catch (Exception)
            {
                try
                {
                    L(7);
                    L(y);
                }
                catch (Exception)
                {
                    L(x);
                    L(y);
                    y = y * 2;
                }
                x = y * 2;
            }
        }
        else if (!In(1))
        {
            /*@a13*/if (!In(2))
                x = G();
            return G();
            throw new Exception("t" + x);
        }
        /*@a15*/if (In(0))
        {
            /*@a17*/if (x % 2 == 0)
            {
                x = x + 1;
                for (int i19 = 0; i19 < 3; i19++)
                {
                    using var d20 = new D(x);
                    int z21_1 = 5;
                    fs.Add(() => z21_1++);
                    L(G());
                }
                int z22_2 = x + 1;
                L(z22_2);
            }
            return G();
            return G();
        }
        /*@a23*/if (In(3))
        {
            /*@a25*/if (In(1) || x > 3)
            {
                x = y * 2;
                /*@a27*/if ((object)x is int p28)
                {
                    L(2);
                    return x + y;
                }
                else
                {
                    y = y * 2;
                    int z29_1 = y * 2;
                    L(z29_1);
                    x = 8;
                    return x;
                }
                int z30_1 = y;
                fs.Add(() => z30_1++);
            }
            else
            {
                for (int i31 = 0; i31 < 3; i31++)
                {
                    L(y);
                    y = 4;
                }
                /*@a32*/if (!In(2))
                {
                    L(x + 1);
                    int z34_3 = y * 2;
                    L(z34_3);
                    L(x);
                }
                else if (In(1) && y > 2)
                {
                    L(y * 2);
                    y = y * 2;
                }
                else
                {
                    L(x + 1);
                    throw new Exception("t" + x);
                }
                return G();
            }
            y = 4;
            /*@a36*/if (x % 2 == 0)
            {
                using var d38 = new D(x);
            }
            return G();
        }
        int z39_0 = y * 2;
        L(z39_0);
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
