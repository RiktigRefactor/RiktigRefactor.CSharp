// ATTACK c1 a=w2,n=w3 --inline-all
// ATTACK c4 a=w5,x=w6
// ATTACK c7 a=w8,x=w9
// ATTACK c10 -
// ATTACK c11 a=w12,n=w13
// ATTACK c14 a=w15,y=w16,b=w17
// ATTACK c18 a=w19,y=w20,b=w21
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
        a++;
        var n = 0;
        return a;
    }
    static int H1(int a, int x)
    {
        // a comment
        L(a);
        return x;
    }
    static int H2(int b)
    {
        b = (b > 2 ? b : 3);
        g += b;
        return 8;
    }
    static int H3(int a, int y, int b)
    {
        b = a + 1;
        if (a < y)
        {
            int z1 = b * 2;
            y -= 6;
        }
        else
        {
            L(a);
            a += y + 1;
        }
        L(y);
        return a;
    }
    static int Run()
    {
        int x = 1;
        int y = 3;
        if (/*@c1*/H0(y + 1) == 3)
        {
            var a = /*@c4*/H1(a: x * 2, x: x) + x;
            a += /*@c7*/H1(y + 1, x);
            L(T() + /*@c10*/H3(a, bits, bits));
        }
        var r = /*@c11*/H0(y) + x;
        x += /*@c14*/H3(x + 1, r, x);
        r += /*@c18*/H3(y: (r > 2 ? y : 3), b: y * 2, a: x);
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
