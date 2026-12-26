// ATTACK c4 y=w5
// ATTACK c6 -
// ATTACK c7 a=w8,y=w9
// ATTACK c10 n=w11,x=w12
// ATTACK c13 -
// ATTACK c14 n=w15,x=w16,y=w17,b=w18
// ATTACK c19 n=w20,x=w21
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
    static int H0(int a)
    {
        int y = T();
        a -= g;
        L(new[] { 1, 2, 3 }.Where(q => q > a).Count());
        return a;
    }
    static int H1(int n, int x)
    {
        if (x < n)
        {
            try
            {
                x++;
                var y = x * 2;
                L(y);
            }
            finally
            {
                L(x);
                L(g);
                L(n);
            }
        }
        else
        {
            try
            {
                // a comment
                L(g);
            }
            catch (Exception)
            {
                n++;
            }
            L(n);
        }
        n -= g;
        return x;
    }
    static int H2()
    {
        L(g);
        return bits;
    }
    static int H3(int n, int x)
    {
        g += x;
        var y = n + 1;
        var b = n + 1;
        return b;
    }
    static int Run()
    {
        int x = 1;
        int y = 3;
        try
        {
            if (x > 5)
            {
                L(/*@c4*/H0(bits));
                L(/*@c6*/H2());
                L(/*@c7*/H0(g));
            }
            try
            {
                x = /*@c10*/H1(1, x);
                int n = /*@c13*/H2();
                int a = n * g;
            }
            finally
            {
                L(y);
            }
        }
        finally
        {
            L(x);
        }
        L(g + x * 2);
        y += /*@c14*/H3(y++, y);
        L(x + /*@c19*/H1(x: x, n: x + 1));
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
