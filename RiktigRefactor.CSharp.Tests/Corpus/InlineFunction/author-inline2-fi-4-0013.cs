// ATTACK c5 a=w6
// ATTACK c7 -
// ATTACK c8 x=w9
// ATTACK c10 -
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
    static int H0(int b, int x, int a)
    {
        b++;
        return x;
    }
    static int H1(int a)
    {
        a = a * 2;
        // a comment
        a++;
        return a;
    }
    static int H2(int n, int x)
    {
        if (Has(out int o1) && n < x) L(1);
        return 4;
    }
    static int H3(int x)
    {
        g += x;
        var z1 = T();
        try
        {
            x = 8;
        }
        finally
        {
            var b = 5;
        }
        return x;
    }
    static int Run()
    {
        int x = 1;
        int y = 3;
        try
        {
            L(T() + /*@c5*/H1(x));
            L(/*@c7*/H0(bits, x, y * 2));
            /*@c8*/H2(bits, x);
        }
        finally
        {
            L(x);
        }
        y = g;
        int b = /*@c10*/H0(1, x, T()) * g;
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
