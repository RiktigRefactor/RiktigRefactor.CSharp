// ATTACK c2 y=w3,a=w4,b=w5,z2=w6
#nullable disable
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static int bits, g, t, steps;
    static readonly List<Action> fs = [];
    static bool In(int i) => (bits & (1 << (i + t++ % 2))) != 0;
    static bool Has(out int o) { o = g; return true; }
    static int T() { L("t"); return t++; }
    static void L(object o) { if (++steps > 200) throw new OperationCanceledException(); Console.Write(o + " "); }
    static int H0(int a)
    {
        return a;
    }
    static int H1(int a, int y)
    {
        g += a;
        return y;
    }
    static int H2(int y, int a, int b)
    {
        int z2 = bits;
        g += z2;
        try
        {
            L(b);
            z2 -= a * 2;
        }
        catch (Exception)
        {
            L(z2);
        }
        return z2;
    }
    static int H3(int y)
    {
        if (Has(out int o1) && y % 2 == 0) L(1);
        return g;
    }
    static int Run()
    {
        int x = 1;
        int y = 3;
        int n = y * g;
        /*@c2*/H2(x, y, g);
        L(y + T());
        return x * 10 + y;
    }
    static void Main()
    {
        for (bits = 0; bits < 16; bits++)
        {
            g = 0; t = 0; steps = 0; fs.Clear(); int save = bits;
            try { L(Run()); foreach (var f in fs) f(); } catch (Exception e) { Console.Write(e.GetType().Name + e.Message); }
            bits = save;
            Console.WriteLine();
        }
    }
}
