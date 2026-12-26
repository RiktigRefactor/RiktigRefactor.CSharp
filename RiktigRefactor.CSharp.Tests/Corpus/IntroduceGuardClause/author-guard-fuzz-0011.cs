// ATTACK a1 -
// ATTACK a5 -
// ATTACK a7 -
// ATTACK a10 -
// ATTACK a12 -
// ATTACK a14 -
// ATTACK a16 -
// ATTACK a20 -
// ATTACK a22 -
// ATTACK a26 -
// ATTACK a29 -
// ATTACK a33 -
// ATTACK a37 -
// ATTACK a39 -
// ATTACK a41 -
// ATTACK a44 -
// ATTACK a48 -
// ATTACK a51 -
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
        x = y;
        y = x;
        /*@a1*/if (In(1) || x > 3)
        {
            switch (x % 2)
            {
                case 0:
                    lab3:
                    L(x);
                    int z4_2 = x + 1;
                    L(z4_2);
                    if (G() < 9) goto lab3;
                    break;
                default:
                    x = G();
                    /*@a5*/if (In(3) || x > 3)
                    {
                        y = x + 1;
                        L(y);
                    }
                    /*@a7*/if (x % 2 == 0)
                    {
                        L(4);
                        L(x);
                    }
                    else
                    {
                        int z9_3 = x + 1;
                        fs.Add(() => z9_3++);
                        y = y * 2;
                    }
                    break;
            }
            L(x);
            /*@a10*/if ((object)x is int p11)
            {
                /*@a12*/if (In(1))
                {
                    L(5);
                    L(y * 2);
                    L(x);
                }
                return x + y;
            }
            return G();
        }
        else
        {
            /*@a14*/if ((object)x is int p15)
            {
                x = y * 2;
                y = x + 1;
                /*@a16*/if (x % 2 == 0)
                {
                    L(5);
                    L(x);
                }
                else
                {
                    L(7);
                    x = y;
                    L(y);
                }
            }
            else
            {
                y = G();
                L(y);
                return x;
            }
            for (int i18 = 0; i18 < 3; i18++)
            {
                try
                {
                    x = x + 1;
                }
                finally
                {
                    int z19_1 = y * 2;
                    fs.Add(() => z19_1++);
                    x = y;
                }
            }
        }
        x = y;
        /*@a20*/if (x % 2 == 0)
        {
            /*@a22*/if (In(2) && y > 2)
            {
                try
                {
                    L(x + 1);
                }
                catch (Exception)
                {
                    L(G());
                    y = y * 2;
                    L(x);
                }
                for (int i24 = 0; i24 < 3; i24++)
                {
                    L(y);
                }
                int z25_3 = x + 1;
                L(z25_3);
                throw new Exception("t" + x);
            }
            else
            {
                /*@a26*/if (In(1) && y > 2)
                {
                    y = x;
                    L(G());
                    using var d28 = new D(x);
                }
                throw new Exception("t" + x);
            }
            /*@a29*/if (x < y)
            {
                y = y;
                try
                {
                    int z31_0 = G();
                    fs.Add(() => z31_0++);
                    using var d32 = new D(x);
                }
                finally
                {
                    L(x);
                    L(y);
                }
                /*@a33*/if (In(2) || x > 3)
                    y = x + 1;
                else if (x % 2 == 0)
                {
                    x = y;
                    L(x);
                }
                return G();
            }
            else
            {
                x = y * 2;
                for (int i36 = 0; i36 < 3; i36++)
                {
                    L(x);
                    x = 3;
                    L(x + 1);
                }
            }
            throw new Exception("t" + x);
        }
        else
        {
            /*@a37*/if ((object)x is int p38)
            {
                try
                {
                    L(7);
                    L(G());
                    x = y * 2;
                }
                catch (Exception)
                {
                    y = x + 1;
                    L(6);
                    L(x);
                }
                try
                {
                    x = 1;
                }
                finally
                {
                    L(y);
                    y = 2;
                    L(y);
                }
            }
            return x;
        }
        /*@a39*/if (In(0))
        {
            L(x);
            y = x + 1;
            /*@a41*/if (In(2) && y > 2)
            {
                for (int i43 = 0; i43 < 3; i43++)
                {
                    L(y * 2);
                }
                /*@a44*/if (In(3) && y > 2)
                {
                    L(x + 1);
                }
                else if (In(1))
                {
                    L(7);
                    int z47_1 = y * 2;
                    fs.Add(() => z47_1++);
                    L(y);
                }
                else
                {
                    L(y * 2);
                    L(x);
                }
                try
                {
                    L(y);
                    L(y);
                }
                finally
                {
                    x = G();
                    L(x + 1);
                }
            }
            return x;
        }
        else
        {
            /*@a48*/if ((object)x is int p49)
            {
                try
                {
                    x = x;
                    int z50_3 = x;
                    L(z50_3);
                    L(x);
                }
                finally
                {
                    L(y);
                    L(x);
                    L(y * 2);
                }
                return x + y;
            }
            else
            {
                y = 4;
                /*@a51*/if (In(1))
                {
                    L(x);
                    int z53_1 = G();
                    L(z53_1);
                    L(y);
                }
                else
                {
                    L(5);
                    L(G());
                    x = x + 1;
                    return G();
                }
            }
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
