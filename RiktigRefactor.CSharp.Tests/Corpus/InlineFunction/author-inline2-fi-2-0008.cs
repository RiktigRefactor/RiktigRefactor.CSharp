// ATTACK c4 -
// ATTACK c5 b=w6,z1=w7,x=w8
// ATTACK c9 -
// ATTACK c11 b=w12,y=w13,n=w14,z2=w15
// ATTACK c16 x=w17,a=w18
// ATTACK c19 - --inline-all
// ATTACK c20 -
// ATTACK c21 b=w22,y=w23,n=w24,z2=w25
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
    static int H0(int b)
    {
        try
        {
            var n = 5;
            n += T();
        }
        catch (Exception)
        {
            for (int z3 = 0; z3 < 2; z3++)
            {
                g += b;
                b++;
                g += b;
            }
            L(b);
        }
        var z1 = 1;
        int x = bits;
        return x;
    }
    static int H1(int b, int y, int n)
    {
        int z2 = b;
        if (In(0))
        {
            n = n * 2;
            try
            {
                int a = T();
                g += b;
            }
            finally
            {
                L(bits);
                z2 = g;
                L(z2);
            }
        }
        else
        {
            L(new[] { 1, 2, 3 }.Where(q => q > n).Count());
            int x = y;
            if (b < z2)
            {
                z2 -= (n > 2 ? b : 3);
                L(y);
                L(b);
            }
            else
            {
                var g = z2;
            }
        }
        return z2;
    }
    static int H2(int x, int a)
    {
        L(x);
        try
        {
            if (In(0))
            {
                a++;
            }
            throw new Exception("h");
        }
        finally
        {
            int n = x;
            var z2 = 2;
            L(a);
        }
        L(new[] { 1, 2, 3 }.Where(q => q > a).Count());
        return a;
    }
    static int H3()
    {
        if (g < g)
        {
            if (Has(out int o1) && In(2)) L(1);
            for (int b = 0; b < 2; b++)
            {
                L(g * 2);
                // a comment
                L(g);
            }
        }
        L(g);
        return g;
    }
    static int Run()
    {
        int x = 1;
        int y = 3;
        for (int i3 = 0; i3 < 3; i3++)
        {
            x = /*@c4*/H3();
            x += /*@c5*/H0(x);
            L(T() + /*@c9*/H3());
            try
            {
                /*@c11*/H1(n: g, y: y, b: g);
                y = /*@c16*/H2(x, y++);
            }
            catch (Exception)
            {
                L(x);
            }
        }
        var n = /*@c19*/H3() * g;
        x = /*@c20*/H3();
        y += /*@c21*/H1(n, y, n);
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
