// ATTACK a3 -
// ATTACK a7 -
// ATTACK a10 -
// ATTACK a14 -
// ATTACK a16 -
// ATTACK a20 -
// ATTACK a22 -
// ATTACK a25 -
// ATTACK a29 -
// ATTACK a31 -
// ATTACK a34 -
// ATTACK a36 -
// ATTACK a39 -
// ATTACK a42 -
// ATTACK a45 -
// ATTACK a47 -
// ATTACK a51 -
// ATTACK a56 -
// ATTACK a59 -
// ATTACK a61 -
// ATTACK a63 -
// ATTACK a66 -
// ATTACK a69 -
// ATTACK a73 -
// ATTACK a75 -
// ATTACK a78 -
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
            int z2_3 = y * 2;
            L(z2_3);
        }
        /*@a3*/if ((object)x is int p4)
        {
            switch (x % 2)
            {
                case 0:
                    int z5_0 = x;
                    L(z5_0);
                    for (int i6 = 0; i6 < 3; i6++)
                    {
                        x = x;
                        L(x);
                        L(G());
                    }
                    /*@a7*/if (x < y)
                    {
                        L(G());
                        L(x);
                    }
                    return x;
                    break;
                default:
                    int z9_0 = x;
                    L(z9_0);
                    /*@a10*/if (x % 2 == 0)
                    {
                        L(G());
                        L(G());
                        x = y;
                        return x + y;
                    }
                    else
                    {
                        using var d12 = new D(x);
                        L(x);
                        L(2);
                        return x;
                    }
                    break;
            }
        }
        else
        {
            for (int i13 = 0; i13 < 3; i13++)
            {
                L(x);
            }
            /*@a14*/if (x % 2 == 0)
            {
                /*@a16*/if (!In(0))
                {
                    L(y);
                    L(4);
                }
                else if (x < y)
                {
                    L(y);
                    L(x + 1);
                    L(y);
                }
                else
                {
                    L(y * 2);
                    return x + y;
                }
                lab19:
                L(x);
                L(x);
                if (G() < 9) goto lab19;
                throw new Exception("t" + x);
            }
            /*@a20*/if (x % 2 == 0)
            {
                /*@a22*/if (x < y)
                    L(G());
                else
                {
                    L(7);
                    return x;
                }
                return x + y;
            }
            else if (!In(2))
            {
                /*@a25*/if (!In(1))
                {
                    L(x);
                    L(y * 2);
                    return G();
                }
                else if (In(3) || x > 3)
                {
                    x = G();
                    L(x + 1);
                }
                else
                {
                    int z28_3 = 7;
                    fs.Add(() => z28_3++);
                }
                /*@a29*/if (x % 2 == 0)
                {
                    L(G());
                    return x + y;
                }
            }
            else
            {
                x = y;
                /*@a31*/if ((object)x is int p32)
                {
                    y = x;
                    L(y * 2);
                    int z33_1 = y;
                    fs.Add(() => z33_1++);
                }
                throw new Exception("t" + x);
            }
        }
        switch (x % 2)
        {
            case 0:
                L(x);
                break;
            default:
                /*@a34*/if (In(3))
                {
                    /*@a36*/if (!In(3))
                    {
                        L(y);
                        L(x);
                    }
                    else
                    {
                        L(x);
                        L(y * 2);
                        L(x + 1);
                    }
                    for (int i38 = 0; i38 < 3; i38++)
                    {
                        L(x + 1);
                    }
                    return x + y;
                }
                /*@a39*/if (!In(1))
                {
                    for (int i41 = 0; i41 < 3; i41++)
                    {
                        L(x);
                        L(x + 1);
                    }
                    /*@a42*/if (x % 2 == 0)
                    {
                        L(G());
                        L(x);
                        L(y);
                        return x + y;
                    }
                }
                return G();
                break;
        }
        int z44_0 = 4;
        L(z44_0);
        /*@a45*/if (In(1))
        {
            try
            {
                /*@a47*/if (x % 2 == 0)
                {
                    L(G());
                }
                else if (x % 2 == 0)
                {
                    L(x);
                    L(5);
                }
                else
                {
                    int z50_1 = 0;
                    fs.Add(() => z50_1++);
                    L(0);
                }
            }
            catch (Exception)
            {
                /*@a51*/if (In(0))
                {
                    y = x + 1;
                }
                else if (!In(2))
                {
                    L(x + 1);
                    x = y;
                    L(x);
                    return x;
                }
                else
                {
                    x = y;
                }
            }
            using var d54 = new D(x);
            for (int i55 = 0; i55 < 3; i55++)
            {
                /*@a56*/if (In(3) && y > 2)
                {
                    L(x + 1);
                    L(y * 2);
                }
                else
                    x = 5;
            }
        }
        else if (In(1) && y > 2)
        {
            /*@a59*/if (x < y)
            {
                L(x);
            }
            throw new Exception("t" + x);
            return x + y;
        }
        /*@a61*/if (!In(3))
        {
            /*@a63*/if (In(2))
            {
                switch (x % 2)
                {
                    case 0:
                        L(y);
                        L(x + 1);
                        L(x + 1);
                        break;
                    default:
                        break;
                }
                /*@a66*/if (x % 2 == 0)
                {
                    L(x + 1);
                    y = x + 1;
                    L(y);
                    return G();
                }
                else
                {
                    L(y);
                    throw new Exception("t" + x);
                }
            }
            else if (In(2) || x > 3)
            {
                /*@a69*/if (In(1) && y > 2)
                {
                    L(y);
                    L(x);
                    x = x + 1;
                    return G();
                }
                else
                {
                    int z71_0 = x;
                    L(z71_0);
                }
            }
        }
        else if (In(3) || x > 3)
        {
            /*@a73*/if (x < y)
            {
                try
                {
                    y = x;
                    L(G());
                    L(G());
                }
                finally
                {
                    L(x + 1);
                }
                /*@a75*/if (x % 2 == 0)
                {
                    x = y * 2;
                }
                throw new Exception("t" + x);
            }
            return G();
            return G();
        }
        else
        {
            try
            {
                x = G();
                int z77_1 = y * 2;
                L(z77_1);
                /*@a78*/if (In(1))
                {
                    L(y);
                    y = x;
                    y = G();
                }
                return x + y;
            }
            finally
            {
                int z80_1 = y;
                fs.Add(() => z80_1++);
                y = y * 2;
                x = 0;
            }
            int z81_2 = x;
            fs.Add(() => z81_2++);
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
