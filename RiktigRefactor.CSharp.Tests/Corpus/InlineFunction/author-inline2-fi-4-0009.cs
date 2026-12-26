// ATTACK c3 b=w4,g=w5 --inline-all
// ATTACK c6 b=w7,n=w8
// ATTACK c9 b=w10,g=w11 --inline-all
// ATTACK c12 b=w13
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
    static int H0(int b)
    {
        b++;
        L(new[] { 1, 2, 3 }.Where(q => q > b).Count());
        var n = b + 1;
        return b;
    }
    static int H1(int n)
    {
        g += n;
        var x = n;
        return x;
    }
    static int H2(int b)
    {
        return b;
    }
    static int H3(int b)
    {
        int g = T();
        return g;
    }
    static int Run()
    {
        int x = 1;
        int y = 3;
        try
        {
            /*@c3*/H3((x > 2 ? x : 3));
            L(g + /*@c6*/H0(2));
            var n = /*@c9*/H3((x > 2 ? x : 3)) * g;
        }
        finally
        {
            L(y);
        }
        L(x + /*@c12*/H2(T()));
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
