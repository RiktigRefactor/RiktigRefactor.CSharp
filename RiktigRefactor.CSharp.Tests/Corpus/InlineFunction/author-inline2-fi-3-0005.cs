// ATTACK c3 x=w4
// ATTACK c8 x=w9
// ATTACK c10 x=w11,b=w12,y=w13
// ATTACK c14 x=w15
// ATTACK c16 x=w17,b=w18
// ATTACK c21 x=w22,b=w23,y=w24
// ATTACK c25 x=w26 --inline-all
// ATTACK c27 a=w28
// ATTACK c29 n=w30,y=w31
// ATTACK c33 n=w34,y=w35
// ATTACK c37 x=w38
// ATTACK c39 a=w40,b=w41 --inline-all
// ATTACK c42 -
// ATTACK c43 n=w44,y=w45
// ATTACK c46 x=w47,b=w48
// ATTACK c53 a=w54,b=w55
// ATTACK c56 -
// ATTACK c57 x=w58,b=w59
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
        int x = g;
        x++;
        // a comment
        L(0);
        return (x > 2 ? x : 3);
    }
    static int H1(int a, int b)
    {
        if (a % 2 == 0)
        {
            if (b % 2 == 0)
            {
                // a comment
            }
            int z1 = (a > 2 ? a : 3);
        }
        b -= g;
        return b + 1;
    }
    static int H2(int x, int b, int y)
    {
        L(b);
        g += b;
        y -= b;
        return b;
    }
    static int H3(int n, int y)
    {
        return y;
    }
    static int Run()
    {
        int x = 1;
        int y = 3;
        try
        {
            foreach (var e5 in Enumerable.Range(0, /*@c3*/H0() & 3)) L(2);
            try
            {
                x = /*@c8*/H0();
                L(/*@c10*/H2(x: y * 2, y: y, b: T()));
                L(/*@c14*/H0());
                /*@c16*/H2(x, bits, y);
            }
            finally
            {
                L(x);
            }
        }
        finally
        {
            L(y);
        }
        fs.Add(() => x++);
        if (/*@c21*/H2(x, bits, y++) < 5)
        {
            int n = /*@c25*/H0();
            if (/*@c27*/H1(x, bits) < 3)
            {
                L(n);
                L(T() + /*@c29*/H3(n, x + 1));
            }
        }
        for (int i32 = 0; i32 < 3; i32++)
        {
            if (/*@c33*/H3(g, x + 1) > 3)
            {
                fs.Add(() => y++);
                L(/*@c37*/H0());
                int a = /*@c39*/H1(T(), bits) + y;
                y = /*@c42*/H1(a, x);
            }
            /*@c43*/H3(y + 1, y);
            y += /*@c46*/H2(y, y * 2, x * 2);
            for (int i52 = 0; i52 < 3; i52++)
            {
                y = /*@c53*/H1(y, g);
                /*@c56*/H3(y: x, n: y + 1);
                L(/*@c57*/H2(x, 1, y));
            }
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
