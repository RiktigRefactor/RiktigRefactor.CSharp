// ATTACK c4 - --inline-all
// ATTACK c5 x=w6
// ATTACK c7 b=w8,n=w9 --inline-all
// ATTACK c10 -
// ATTACK c11 x=w12 --inline-all
// ATTACK c13 b=w14
// ATTACK c15 -
// ATTACK c16 b=w17,n=w18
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
        for (int i1 = 0; i1 < 2; i1++)
        {
            g = bits;
            if (g < g)
            {
                g += g;
                L(g);
            }
            else
            {
                L((g > 2 ? g : 3));
                int n = g;
            }
            int a = bits;
        }
        if (In(2))
        {
            if (g < g)
            {
                L(g);
                L(g);
            }
            int y = 4;
            L(new[] { 1, 2, 3 }.Where(q => q > y).Count());
        }
        else
        {
            g = bits;
            g = g * 2;
        }
        g += g * 2;
        return g;
    }
    static int H1(int x)
    {
        x -= g;
        x += bits;
        for (int i2 = 0; i2 < 2; i2++)
        {
            L(new[] { 1, 2, 3 }.Where(q => q > x).Count());
            for (int i3 = 0; i3 < 2; i3++)
            {
                L(x);
                x = T();
                int g = 3;
            }
            try
            {
                int a = x;
            }
            finally
            {
                L(g);
                int z1 = (x > 2 ? x : 3);
            }
        }
        return x;
    }
    static int H2(int b, int n)
    {
        b += b;
        L(new[] { 1, 2, 3 }.Where(q => q > n).Count());
        return T();
    }
    static int H3(int b)
    {
        b -= 6;
        L(new[] { 1, 2, 3 }.Where(q => q > b).Count());
        return b;
    }
    static int Run()
    {
        int x = 1;
        int y = 3;
        L(g + y * 2);
        if (/*@c4*/H0() > 2)
        {
            if (/*@c5*/H1(x) == 3)
            {
                L(/*@c7*/H2(y * 2, (y > 2 ? x : 3)));
                x += /*@c10*/H2(y * 2, T());
            }
            if (x < 0)
            {
                L(/*@c11*/H1(x));
                int b = /*@c13*/H2((x > 2 ? y : 3), y) + y;
                L((x > 2 ? x : 3));
            }
            x = /*@c15*/H0();
        }
        x += /*@c16*/H2(x++, T());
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
