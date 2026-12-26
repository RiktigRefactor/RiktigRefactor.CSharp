// ATTACK c3 x=w4
// ATTACK c8 -
// ATTACK c11 a=w12
// ATTACK c13 x=w14
// ATTACK c15 x=w16
// ATTACK c17 x=w18,n=w19,a=w20
// ATTACK c21 -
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
        g++;
        // a comment
        g++;
        return g;
    }
    static int H1(int a)
    {
        for (int i1 = 0; i1 < 2; i1++)
        {
            L(new[] { 1, 2, 3 }.Where(q => q > a).Count());
        }
        if (a % 2 == 0)
        {
            int z2 = 5;
            // a comment
        }
        else
        {
            if (Has(out int o2) && a % 2 == 0) L(1);
            L(a);
            int g = a * 2;
        }
        // a comment
        L(0);
        return a;
    }
    static int H2(int x, int n, int a)
    {
        L(n);
        x = a;
        return x;
    }
    static int H3()
    {
        int x = T();
        return x;
    }
    static int Run()
    {
        int x = 1;
        int y = 3;
        foreach (var e5 in Enumerable.Range(0, /*@c3*/H3() & 3)) L(2);
        fs.Add(() => y++);
        try
        {
            L(y + /*@c8*/H1((x > 2 ? x : 3)));
            try
            {
                int n = (x > 2 ? y : 3) * g;
                y += /*@c11*/H1((x > 2 ? x : 3));
                L(/*@c13*/H3());
                L(/*@c15*/H3());
            }
            finally
            {
                L(y);
            }
            x = /*@c17*/H2(y, x++, y);
            int a = /*@c21*/H0() + x;
        }
        finally
        {
            L(x);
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
