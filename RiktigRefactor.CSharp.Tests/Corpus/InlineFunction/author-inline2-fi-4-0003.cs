// ATTACK c2 -
// ATTACK c4 y=w5,b=w6,x=w7 --inline-all
// ATTACK c13 x=w14,b=w15,n=w16
// ATTACK c18 -
// ATTACK c19 y=w20,b=w21,x=w22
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
    static int H0(int n)
    {
        n = n;
        var a = n + 1;
        return n;
    }
    static int H1(int x, int b, int n)
    {
        L(x);
        try
        {
            int g = (n > 2 ? b : 3);
            var y = n;
        }
        catch (Exception)
        {
            if (b % 2 == 0)
            {
                // a comment
                L(b);
                b -= 0;
            }
            for (int i1 = 0; i1 < 2; i1++)
            {
                L(x);
                int a = (n > 2 ? x : 3);
                var z1 = (n > 2 ? b : 3);
            }
        }
        return n + 1;
    }
    static int H2()
    {
        for (int a = 0; a < 2; a++)
        {
            g += g * 2;
        }
        if (g < g)
        {
            L(g);
            var n = g + 1;
            g = n;
        }
        g += g;
        return g;
    }
    static int H3(int y, int b, int x)
    {
        return b;
    }
    static int Run()
    {
        int x = 1;
        int y = 3;
        var r = /*@c2*/H2() + y;
        try
        {
            var a = 0 + r;
            x = /*@c4*/H3(y, a++, x);
            fs.Add(() => y++);
            try
            {
                L(/*@c13*/H1(7, bits, (r > 2 ? x : 3)));
                fs.Add(() => y++);
                var n = y + 1 * g;
                var b = /*@c18*/H2();
            }
            finally
            {
                L(x);
            }
        }
        finally
        {
            L(x);
        }
        r = /*@c19*/H3(y, T(), bits);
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
