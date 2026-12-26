// ATTACK c2 x=w3,a=w4
// ATTACK c6 -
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
    static int H0(int y)
    {
        if (y % 2 == 0)
        {
            for (int a = 0; a < 2; a++)
            {
                y += (y > 2 ? y : 3);
                y++;
            }
            y = (y > 2 ? y : 3);
            y += y;
        }
        return y;
    }
    static int H1(int x)
    {
        int a = x * 2;
        return x;
    }
    static int H2(int y, int b)
    {
        y = b + 1;
        return b;
    }
    static int H3(int n, int y)
    {
        if (In(2))
        {
            n = g;
            var b = 8;
        }
        else
        {
            int b = y;
            for (int i1 = 0; i1 < 2; i1++)
            {
                L(y);
                continue;
            }
            if (n % 2 == 0)
            {
                n -= n + 1;
            }
        }
        var a = bits;
        return n * 2;
    }
    static int Run()
    {
        int x = 1;
        int y = 3;
        foreach (var e5 in Enumerable.Range(0, /*@c2*/H1(y + 1) & 3)) L(2);
        var b = /*@c6*/H2(y, g) * g;
        y += (y > 2 ? b : 3);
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
