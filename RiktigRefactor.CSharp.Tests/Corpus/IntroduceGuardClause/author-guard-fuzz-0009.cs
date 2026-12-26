// ATTACK a1 -
// ATTACK a7 -
// ATTACK a10 -
// ATTACK a12 -
// ATTACK a14 -
// ATTACK a16 -
// ATTACK a18 -
// ATTACK a20 -
// ATTACK a23 -
// ATTACK a27 -
// ATTACK a32 -
// ATTACK a34 -
// ATTACK a37 -
// ATTACK a39 -
// ATTACK a41 -
// ATTACK a45 -
// ATTACK a49 -
// ATTACK a52 -
// ATTACK a54 -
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
        /*@a1*/if (In(0) || x > 3)
        {
            int z3_3 = y * 2;
            fs.Add(() => z3_3++);
            for (int i4 = 0; i4 < 3; i4++)
            {
                int z5_2 = x + 1;
                fs.Add(() => z5_2++);
                for (int i6 = 0; i6 < 3; i6++)
                {
                    x = x;
                    y = G();
                }
                /*@a7*/if (In(2) || x > 3)
                {
                    L(8);
                }
                else
                {
                    x = x + 1;
                    L(x + 1);
                    L(0);
                    break;
                }
            }
            return x + y;
        }
        else if (!In(0))
            x = y * 2;
        else
        {
            x = x + 1;
            /*@a10*/if ((object)x is int p11)
            {
                /*@a12*/if ((object)x is int p13)
                {
                    y = G();
                    L(x + 1);
                    return x + y;
                }
                else
                {
                    x = x;
                    L(y * 2);
                    L(x + 1);
                }
                x = G();
                /*@a14*/if ((object)x is int p15)
                {
                    L(y * 2);
                    return x + y;
                }
                else
                {
                    L(4);
                    x = y * 2;
                    return x;
                }
            }
            /*@a16*/if (In(0))
            {
                L(y);
                /*@a18*/if ((object)x is int p19)
                {
                    L(x + 1);
                    y = y;
                    return x;
                }
            }
            return x + y;
            return G();
        }
        y = y * 2;
        try
        {
            /*@a20*/if ((object)x is int p21)
            {
                switch (x % 2)
                {
                    case 0:
                        L(y);
                        break;
                    default:
                        L(y * 2);
                        L(6);
                        break;
                }
                throw new Exception("t" + x);
            }
            for (int i22 = 0; i22 < 3; i22++)
            {
                L(x);
                /*@a23*/if (In(0) || x > 3)
                {
                    using var d25 = new D(x);
                    L(x);
                }
                else
                {
                    L(x);
                    x = G();
                    L(6);
                }
            }
        }
        catch (Exception)
        {
            x = x + 1;
            y = y * 2;
        }
        for (int i26 = 0; i26 < 3; i26++)
        {
            /*@a27*/if (!In(3))
            {
                try
                {
                    int z29_3 = y * 2;
                    fs.Add(() => z29_3++);
                    y = y;
                }
                catch (Exception)
                {
                    L(x + 1);
                    int z30_0 = G();
                    fs.Add(() => z30_0++);
                }
            }
        }
        try
        {
            lab31:
            L(x);
            x = G();
            /*@a32*/if (x % 2 == 0)
            {
                L(x + 1);
            }
            else
            {
                L(y * 2);
                return G();
            }
            if (G() < 9) goto lab31;
            x = G();
        }
        catch (Exception)
        {
            y = x + 1;
            try
            {
                /*@a34*/if (In(3))
                {
                    int z36_0 = G();
                    fs.Add(() => z36_0++);
                    L(x);
                    L(x);
                }
                else
                {
                    L(x + 1);
                    x = y;
                    L(x + 1);
                }
                L(y);
                /*@a37*/if (x < y)
                {
                    x = y * 2;
                    L(y * 2);
                }
                else
                {
                    x = x + 1;
                    L(y * 2);
                    L(2);
                    return x + y;
                }
            }
            finally
            {
                /*@a39*/if (In(3) || x > 3)
                {
                    L(x);
                    throw new Exception("t" + x);
                }
                else
                {
                    L(y * 2);
                    throw new Exception("t" + x);
                }
                /*@a41*/if ((object)x is int p42)
                {
                    L(y * 2);
                    L(y);
                    int z43_1 = x + 1;
                    L(z43_1);
                }
                else
                {
                    y = y;
                    throw new Exception("t" + x);
                }
                L(y);
            }
            using var d44 = new D(x);
        }
        /*@a45*/if (In(1))
        {
            y = x;
            int z47_0 = G();
            L(z47_0);
            for (int i48 = 0; i48 < 3; i48++)
            {
                /*@a49*/if ((object)x is int p50)
                {
                    y = y;
                    L(y * 2);
                    x = y;
                    return x;
                }
            }
            return x;
        }
        else if (In(1) && y > 2)
        {
            /*@a52*/if (x < y)
            {
                /*@a54*/if (In(2))
                {
                    x = 4;
                    L(y);
                }
                throw new Exception("t" + x);
            }
            throw new Exception("t" + x);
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
