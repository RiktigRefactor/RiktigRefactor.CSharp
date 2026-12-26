// ATTACK c1 -
// ATTACK c2 n=w3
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
    static int H0(int x)
    {
        x -= T();
        x = x * 2;
        return x;
    }
    static int H1(int n)
    {
        if (In(3))
        {
            int b = T();
        }
        else
        {
            int g = T();
            n++;
            L(n);
        }
        return (n > 2 ? n : 3);
    }
    static int H2(int n, int x)
    {
        if (n < x)
        {
            L(x);
        }
        else
        {
            var z1 = T();
            x -= T();
        }
        L(new[] { 1, 2, 3 }.Where(q => q > n).Count());
        return n;
    }
    static int H3()
    {
        g++;
        L(g);
        return g;
    }
    static int Run()
    {
        int x = 1;
        int y = 3;
        x = /*@c1*/H3();
        var r = y;
        x = /*@c2*/H1(3);
        L(T() + y * 2);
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
