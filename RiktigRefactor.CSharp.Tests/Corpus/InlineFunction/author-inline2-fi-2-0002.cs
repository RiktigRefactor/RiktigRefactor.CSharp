// ATTACK c1 b=w2,x=w3,z1=w4 --inline-all
// ATTACK c5 b=w6,x=w7,z1=w8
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
        int y = T();
        int b = 3;
        return b;
    }
    static int H1(int n, int b)
    {
        b += 5;
        return bits;
    }
    static int H2(int x)
    {
        if (In(0))
        {
            int n = 5;
        }
        L(x);
        return g;
    }
    static int H3(int b, int x)
    {
        int z1 = (x > 2 ? x : 3);
        return z1;
    }
    static int Run()
    {
        int x = 1;
        int y = 3;
        x += /*@c1*/H3(g, g);
        int n = /*@c5*/H3(bits, x++) + y;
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
