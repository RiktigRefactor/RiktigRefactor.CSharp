// ATTACK c3 -
// ATTACK c8 a=w9,b=w10,n=w11
// ATTACK c12 -
// ATTACK c13 y=w14,n=w15 --inline-all
// ATTACK c16 y=w17,n=w18
// ATTACK c21 -
// ATTACK c22 -
// ATTACK c23 -
// ATTACK c24 -
// ATTACK c29 -
// ATTACK c33 a=w34,b=w35,n=w36
// ATTACK c37 -
// ATTACK c38 y=w39,n=w40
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
    static int H0(int a, int b)
    {
        // a comment
        int n = a * 2;
        L(a);
        return g;
    }
    static int H1()
    {
        g = (g > 2 ? g : 3);
        try
        {
            g = g * 2;
            throw new Exception("h");
        }
        catch (Exception)
        {
            g -= g * 2;
        }
        for (int i1 = 0; i1 < 2; i1++)
        {
            int z2 = g;
        }
        return g + 1;
    }
    static int H2(int y)
    {
        if (y < y)
        {
            // a comment
            y++;
            if (Has(out int o2) && y % 2 == 0) L(1);
        }
        else
        {
            y += y;
            if (y < y)
            {
                g += y;
                L(y);
                L(y);
            }
            if (In(1))
            {
                var x = y + 1;
            }
        }
        int n = y + 1;
        return y;
    }
    static int H3()
    {
        L(g);
        L(new[] { 1, 2, 3 }.Where(q => q > g).Count());
        int n = (g > 2 ? g : 3);
        return n;
    }
    static int Run()
    {
        int x = 1;
        int y = 3;
        int r = /*@c3*/H1() + x;
        for (int i4 = 0; i4 < 3; i4++)
        {
            for (int i7 = 0; i7 < 3; i7++)
            {
                r = T();
                x = /*@c8*/H0(y, x);
                L(x + /*@c12*/H1());
                /*@c13*/H2(g);
            }
            L(/*@c16*/H2(r + 1));
            for (int i20 = 0; i20 < 3; i20++)
            {
                L(/*@c21*/H2(y));
                x = /*@c22*/H0(T(), g);
                r += /*@c23*/H3();
                L(/*@c24*/H1());
            }
        }
        for (int i28 = 0; i28 < 3; i28++)
        {
            L(/*@c29*/H1());
            try
            {
                L(/*@c33*/H0(r * 2, y * 2));
                L(x * 2);
                L(r + /*@c37*/H3());
                int b = bits + r;
            }
            finally
            {
                L(y);
            }
            var n = /*@c38*/H2(x);
        }
        y = r * 2;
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
