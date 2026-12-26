// ATTACK c1 a=w2,x=w3,y=w4,z2=w5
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
    static int H0(int a, int x, int y)
    {
        var z2 = T();
        return y;
    }
    static int H1(int x)
    {
        g += x;
        if (In(1))
        {
            L(x);
            int a = 1;
            L(x);
        }
        else
        {
            g += x;
        }
        return (x > 2 ? x : 3);
    }
    static int H2()
    {
        // a comment
        var x = g * 2;
        x -= g;
        return x;
    }
    static int H3(int n, int x)
    {
        int y = bits;
        L(x);
        g += y;
        return x;
    }
    static int Run()
    {
        int x = 1;
        int y = 3;
        int a = /*@c1*/H0(a: bits, x: x, y: x) * g;
        x = (x > 2 ? y : 3);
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
