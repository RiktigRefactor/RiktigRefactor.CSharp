// ATTACK a1 -
// ATTACK a3 -
// ATTACK a5 -
// ATTACK a9 -
// ATTACK a14 -
// ATTACK a16 -
// ATTACK a19 -
// ATTACK a22 -
// ATTACK a26 -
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
        try
        {
            /*@a1*/if (In(0))
            {
                /*@a3*/if (x < y)
                {
                    x = y * 2;
                    y = x + 1;
                    return x + y;
                }
                x = y * 2;
                /*@a5*/if (In(1) && y > 2)
                {
                    L(G());
                }
                return G();
            }
            return G();
        }
        catch (Exception)
        {
            x = G();
            L(y);
            L(x);
        }
        try
        {
            using var d7 = new D(x);
            int z8_1 = x;
            L(z8_1);
            y = x;
        }
        finally
        {
            /*@a9*/if (In(1) || x > 3)
            {
                x = y;
                for (int i11 = 0; i11 < 3; i11++)
                {
                    int z12_1 = y * 2;
                    L(z12_1);
                }
            }
            else
            {
                for (int i13 = 0; i13 < 3; i13++)
                {
                    L(x);
                    L(x);
                    L(x);
                }
                /*@a14*/if (x < y)
                {
                    L(x);
                    L(G());
                    throw new Exception("t" + x);
                }
                else
                {
                    x = G();
                    throw new Exception("t" + x);
                }
                throw new Exception("t" + x);
            }
            /*@a16*/if (In(0))
            {
                x = y * 2;
                y = G();
            }
            throw new Exception("t" + x);
        }
        y = y * 2;
        try
        {
            for (int i18 = 0; i18 < 3; i18++)
            {
                /*@a19*/if (!In(3))
                {
                    using var d21 = new D(x);
                    y = G();
                    break;
                }
                y = 0;
            }
        }
        finally
        {
            /*@a22*/if ((object)x is int p23)
            {
                L(y);
                L(x);
            }
            throw new Exception("t" + x);
        }
        switch (x % 2)
        {
            case 0:
                lab24:
                L(x);
                try
                {
                    y = y * 2;
                    int z25_1 = x + 1;
                    fs.Add(() => z25_1++);
                }
                catch (Exception)
                {
                    y = y;
                    L(x + 1);
                }
                x = x + 1;
                if (G() < 9) goto lab24;
                break;
            default:
                x = x + 1;
                y = 5;
                x = x + 1;
                break;
        }
        /*@a26*/if (x % 2 == 0)
        {
            x = y * 2;
            int z28_2 = 3;
            fs.Add(() => z28_2++);
            for (int i29 = 0; i29 < 3; i29++)
            {
                y = x + 1;
                switch (x % 2)
                {
                    case 0:
                        L(y);
                        break;
                    default:
                        int z30_1 = y;
                        fs.Add(() => z30_1++);
                        break;
                }
                try
                {
                    L(x);
                    L(y * 2);
                    y = G();
                }
                catch (Exception)
                {
                    using var d31 = new D(x);
                    L(x);
                }
            }
        }
        else if (In(0) && y > 2)
        {
            /*@a33*/if (In(1) && y > 2)
            {
                for (int i35 = 0; i35 < 3; i35++)
                {
                    y = 3;
                    L(4);
                }
                return x;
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
