// ATTACK c1 x=w2,b=w3
// ATTACK c4 y=w5,b=w6 --inline-all
// ATTACK c7 y=w8,b=w9
// ATTACK c10 x=w11,b=w12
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
    static int H0(int y, int b)
    {
        y -= g;
        if (In(0))
        {
            y -= bits;
        }
        if (y < y)
        {
            y += T();
        }
        return b * 2;
    }
    static int H1()
    {
        return bits;
    }
    static int H2(int x)
    {
        int b = T();
        return b;
    }
    static int H3(int x, int b, int a)
    {
        return a;
    }
    static int Run()
    {
        int x = 1;
        int y = 3;
        var r = /*@c1*/H2(g) * g;
        var b = /*@c4*/H0((r > 2 ? x : 3), r++) * g;
        x = /*@c7*/H0(y, b);
        var n = /*@c10*/H3((x > 2 ? x : 3), r, g) + y;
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
