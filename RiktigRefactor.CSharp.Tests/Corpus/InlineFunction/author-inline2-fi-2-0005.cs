// ATTACK c1 -
// ATTACK c5 x=w6
// ATTACK c7 a=w8,b=w9
// ATTACK c10 b=w11
// ATTACK c12 x=w13
// ATTACK c21 y=w22,b=w23
// ATTACK c24 b=w25,a=w26
// ATTACK c27 y=w28,b=w29,x=w30 --inline-all
// ATTACK c31 b=w32,a=w33
// ATTACK c34 a=w35,b=w36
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
    static int H0(int y, int b, int x)
    {
        try
        {
            y -= y;
            int n = 0;
            y -= T();
        }
        catch (Exception)
        {
            y = x + 1;
        }
        return b;
    }
    static int H1(int a, int b)
    {
        return b;
    }
    static int H2(int b)
    {
        int a = T();
        b -= b;
        return (b > 2 ? a : 3);
    }
    static int H3(int x)
    {
        x -= x * 2;
        return x + 1;
    }
    static int Run()
    {
        int x = 1;
        int y = 3;
        if (/*@c1*/H0(T(), y, x) == 0)
        {
            fs.Add(() => y++);
            L(g + y);
            y += x;
        }
        if (/*@c5*/H3(bits) == 5)
        {
            if (x < 1)
            {
                int b = /*@c7*/H1(g, (y > 2 ? x : 3)) * g;
                L(/*@c10*/H2(b * 2));
                var a = x * g;
            }
            var n = /*@c12*/H3(x) * g;
        }
        try
        {
            try
            {
                fs.Add(() => y++);
                y += /*@c21*/H0(y, y * 2, x);
                x = /*@c24*/H2(5);
                var r = /*@c27*/H0((y > 2 ? x : 3), g, x) * g;
            }
            finally
            {
                L(y);
            }
            int a = /*@c31*/H2(x + 1) * g;
        }
        finally
        {
            L(y);
        }
        L(y + /*@c34*/H1(bits, (x > 2 ? y : 3)));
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
