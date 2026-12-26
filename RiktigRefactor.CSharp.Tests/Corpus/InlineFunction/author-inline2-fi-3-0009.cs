// ATTACK c3 b=w4,x=w5
// ATTACK c6 a=w7
// ATTACK c8 -
// ATTACK c9 -
// ATTACK c10 a=w11,n=w12
// ATTACK c13 x=w14
// ATTACK c15 a=w16,n=w17
// ATTACK c18 a=w19
// ATTACK c20 -
// ATTACK c21 n=w22
// ATTACK c23 a=w24
// ATTACK c25 - --inline-all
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
        int a = 8;
        int n = g;
        n = g;
        return a;
    }
    static int H1(int x)
    {
        x -= T();
        for (int i1 = 0; i1 < 2; i1++)
        {
            var g = x + 1;
            // a comment
            g += x;
        }
        return x;
    }
    static int H2(int b, int x)
    {
        L(x);
        x -= b * 2;
        return b;
    }
    static int H3(int a)
    {
        a -= T();
        L(a);
        for (int i2 = 0; i2 < 2; i2++)
        {
            // a comment
        }
        return g;
    }
    static int Run()
    {
        int x = 1;
        int y = 3;
        if (/*@c3*/H2(b: y++, x: 7) > 5)
        {
            L(/*@c6*/H3(T()));
            L(1);
        }
        y = bits;
        if (/*@c8*/H2(x, x) < 5)
        {
            y = /*@c9*/H3(x + 1);
            y = /*@c10*/H0();
            L(/*@c13*/H1(x));
        }
        if (/*@c15*/H0() > 0)
        {
            y = /*@c18*/H3(7);
            if (/*@c20*/H2(T(), x) > 2)
            {
                x = /*@c21*/H0();
                L(/*@c23*/H3(4));
            }
            L(/*@c25*/H2(x * 2, bits));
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
