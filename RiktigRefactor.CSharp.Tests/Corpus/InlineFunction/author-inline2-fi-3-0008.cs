// ATTACK c8 -
// ATTACK c12 -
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
    static int H0(int b, int n)
    {
        L(b);
        for (int i1 = 0; i1 < 2; i1++)
        {
            int y = (n > 2 ? b : 3);
        }
        return b;
    }
    static int H1(int n, int y, int b)
    {
        if (y < n)
        {
            if (b < n)
            {
                L(1);
            }
            L(y);
        }
        int a = y + 1;
        return b;
    }
    static int H2(int n, int a)
    {
        L(n);
        return 5;
    }
    static int H3(int a)
    {
        if (Has(out int o2) && In(1)) L(1);
        if (a % 2 == 0)
        {
            L(a);
            // a comment
            a += a + 1;
        }
        if (In(3))
        {
            if (Has(out int o3) && a < a) L(1);
            a += g;
        }
        return (a > 2 ? a : 3);
    }
    static int Run()
    {
        int x = 1;
        int y = 3;
        for (int i7 = 0; i7 < 3; i7++)
        {
            y += /*@c8*/H3(bits);
            fs.Add(() => x++);
            for (int i10 = 0; i10 < 3; i10++)
            {
                L(g);
                L((y > 2 ? y : 3));
            }
            fs.Add(() => x++);
        }
        var b = /*@c12*/H2(g, x);
        L(T() + g);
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
