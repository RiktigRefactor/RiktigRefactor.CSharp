// ATTACK a2 -
// ATTACK a6 -
// ATTACK a12 -
// ATTACK a14 -
// ATTACK a16 -
// ATTACK a22 -
// ATTACK a26 -
// ATTACK a28 -
// ATTACK a30 -
// ATTACK a32 -
// ATTACK a37 -
// ATTACK a39 -
// ATTACK a43 -
// ATTACK a45 -
// ATTACK a49 -
// ATTACK a51 -
// ATTACK a55 -
// ATTACK a58 -
// ATTACK a60 -
// ATTACK a68 -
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
            try
            {
                L(y);
            }
            catch (Exception)
            {
                try
                {
                    L(x + 1);
                }
                finally
                {
                    L(y);
                    L(x + 1);
                    using var d1 = new D(x);
                }
                /*@a2*/if ((object)x is int p3)
                {
                    L(y);
                    L(y);
                    x = y * 2;
                }
                else
                {
                    L(5);
                    x = G();
                    x = 0;
                    return x;
                }
                lab4:
                L(x);
                int z5_1 = x + 1;
                fs.Add(() => z5_1++);
                y = y;
                L(x + 1);
                if (G() < 9) goto lab4;
            }
        }
        finally
        {
            L(y);
            /*@a6*/if ((object)x is int p7)
            {
                for (int i8 = 0; i8 < 3; i8++)
                {
                    x = y * 2;
                }
                int z9_2 = 8;
                L(z9_2);
                using var d10 = new D(x);
            }
            else if (In(1) || x > 3)
            {
                /*@a12*/if (x < y)
                {
                    L(x + 1);
                    L(x + 1);
                }
                else
                {
                    L(3);
                    L(x + 1);
                    L(x + 1);
                    throw new Exception("t" + x);
                }
                y = 0;
            }
        }
        y = y;
        /*@a14*/if (x < y)
        {
            /*@a16*/if (!In(2))
            {
                int z18_0 = 1;
                L(z18_0);
                L(x);
            }
            else if (In(3) && y > 2)
            {
                x = y;
                try
                {
                    L(G());
                    L(0);
                }
                catch (Exception)
                {
                    L(y * 2);
                    L(4);
                    using var d20 = new D(x);
                }
            }
            else
            {
                x = 7;
                L(y);
                x = 3;
                return x + y;
            }
            using var d21 = new D(x);
            /*@a22*/if (!In(1))
            {
                using var d24 = new D(x);
                using var d25 = new D(x);
            }
            else
            {
                /*@a26*/if (In(1) || x > 3)
                {
                    L(x + 1);
                    L(y);
                    L(G());
                    return G();
                }
                x = y;
                /*@a28*/if (!In(2))
                {
                    L(G());
                }
                else
                    x = x;
                throw new Exception("t" + x);
            }
            return x;
        }
        else
        {
            /*@a30*/if (x < y)
            {
                /*@a32*/if (In(2) || x > 3)
                {
                    x = x;
                    int z34_1 = y * 2;
                    fs.Add(() => z34_1++);
                    using var d35 = new D(x);
                }
                else if (!In(3))
                {
                    L(y * 2);
                    L(x + 1);
                    return G();
                }
                else
                {
                    L(y);
                    x = y * 2;
                }
                y = G();
                x = y * 2;
            }
            return G();
        }
        /*@a37*/if ((object)x is int p38)
        {
            /*@a39*/if (!In(1))
            {
                using var d41 = new D(x);
                for (int i42 = 0; i42 < 3; i42++)
                {
                    L(G());
                }
            }
            else
                x = G();
            /*@a43*/if (x < y)
            {
                /*@a45*/if ((object)x is int p46)
                {
                    L(G());
                    L(x + 1);
                }
                else
                {
                    L(0);
                    L(5);
                }
                y = x;
                return G();
            }
        }
        else
        {
            for (int i47 = 0; i47 < 3; i47++)
            {
                y = x + 1;
                try
                {
                    L(y * 2);
                    L(G());
                    using var d48 = new D(x);
                }
                catch (Exception)
                {
                    L(y);
                    x = x + 1;
                    L(y);
                }
            }
            /*@a49*/if (x < y)
            {
                /*@a51*/if (In(3))
                {
                    L(x);
                }
                else
                {
                    L(y);
                    L(y);
                    L(2);
                }
            }
            return x;
            return G();
        }
        int z53_2 = x;
        L(z53_2);
        switch (x % 2)
        {
            case 0:
                for (int i54 = 0; i54 < 3; i54++)
                {
                    /*@a55*/if (x < y)
                    {
                        L(y);
                        L(x + 1);
                    }
                    else
                        L(x);
                    y = y * 2;
                }
                int z57_0 = y;
                fs.Add(() => z57_0++);
                /*@a58*/if (In(1))
                {
                    /*@a60*/if (In(1) && y > 2)
                    {
                        int z62_1 = x;
                        L(z62_1);
                        int z63_3 = x + 1;
                        fs.Add(() => z63_3++);
                        int z64_1 = y;
                        L(z64_1);
                    }
                    int z65_3 = y;
                    fs.Add(() => z65_3++);
                    for (int i66 = 0; i66 < 3; i66++)
                    {
                        L(y * 2);
                    }
                    return G();
                }
                else if ((object)x is int p67)
                {
                    /*@a68*/if (x < y)
                    {
                        L(x);
                        L(x);
                        L(x);
                        throw new Exception("t" + x);
                    }
                    switch (x % 2)
                    {
                        case 0:
                            break;
                        default:
                            L(x + 1);
                            break;
                    }
                }
                else
                {
                    int z71_0 = 3;
                    L(z71_0);
                }
                break;
            default:
                lab72:
                L(x);
                int z73_0 = y;
                L(z73_0);
                if (G() < 9) goto lab72;
                y = y;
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
