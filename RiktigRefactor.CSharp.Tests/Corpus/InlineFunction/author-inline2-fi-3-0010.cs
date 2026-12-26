// ATTACK c2 y=w3,x=w4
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
    static int H0(int n)
    {
        if (In(3))
        {
            var b = n * 2;
            int x = b;
            var a = n;
        }
        if (In(1))
        {
            for (int i1 = 0; i1 < 2; i1++)
            {
                L(n);
                L(g);
                continue;
            }
        }
        return 8;
    }
    static int H1(int a)
    {
        a += bits;
        // a comment
        var y = T();
        return y;
    }
    static int H2(int a, int n, int x)
    {
        a = n;
        for (int b = 0; b < 2; b++)
        {
            n -= x;
            int z1 = bits;
        }
        n += (a > 2 ? n : 3);
        return n;
    }
    static int H3(int y)
    {
        if (y < y)
        {
            int n = T();
            n = g;
            L(new[] { 1, 2, 3 }.Where(q => q > y).Count());
        }
        else
        {
            y++;
        }
        var x = bits;
        y = g;
        return 4;
    }
    static int Run()
    {
        int x = 1;
        int y = 3;
        var a = /*@c2*/H3(bits) + y;
        L(g + x);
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
