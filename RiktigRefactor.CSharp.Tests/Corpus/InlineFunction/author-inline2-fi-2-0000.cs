// ATTACK c1 -
// ATTACK c2 -
// ATTACK c3 y=w4,a=w5,b=w6 --inline-all
// ATTACK c7 a=w8
// ATTACK c9 - --inline-all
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
    static int H0()
    {
        for (int z3 = 0; z3 < 2; z3++)
        {
            g -= (g > 2 ? g : 3);
            L(g);
        }
        g += g;
        return g;
    }
    static int H1(int n, int a)
    {
        var z1 = (a > 2 ? a : 3);
        L(a);
        return z1;
    }
    static int H2(int y, int a, int b)
    {
        a += bits;
        // a comment
        L(a);
        return y;
    }
    static int H3()
    {
        return g * 2;
    }
    static int Run()
    {
        int x = 1;
        int y = 3;
        x = /*@c1*/H0();
        x = /*@c2*/H0();
        if (/*@c3*/H2(b: y, a: y * 2, y: y) == 4)
        {
            int n = x;
            int b = /*@c7*/H1(n, n + 1);
            y = /*@c9*/H0();
        }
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
