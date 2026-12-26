// ATTACK c3 a=w4,n=w5
// ATTACK c11 a=w12,b=w13,x=w14
// ATTACK c15 a=w16,n=w17
// ATTACK c19 a=w20,b=w21,x=w22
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
    static int H0(int b, int a, int y)
    {
        for (int i1 = 0; i1 < 2; i1++)
        {
            y -= 2;
            int g = b;
            var x = y + 1;
            continue;
        }
        g += a;
        return y;
    }
    static int H1(int a, int n)
    {
        return a;
    }
    static int H2(int a, int b, int x)
    {
        if (x < x)
        {
            var z2 = T();
            a += a * 2;
            if (x < a)
            {
                z2 += a;
                a = z2;
                var z1 = g;
            }
        }
        else
        {
            var z1 = b;
            x += x;
        }
        x -= T();
        x -= b;
        return x;
    }
    static int H3(int n, int y, int b)
    {
        if (Has(out int o2) && n % 2 == 0) L(1);
        L(b);
        return y;
    }
    static int Run()
    {
        int x = 1;
        int y = 3;
        if (/*@c3*/H1(x, y) > 4)
        {
            for (int i10 = 0; i10 < 3; i10++)
            {
                L(g + /*@c11*/H2((x > 2 ? x : 3), bits, x));
                /*@c15*/H1(bits, x * 2);
            }
            foreach (var e18 in Enumerable.Range(0, bits & 3)) L(2);
            x = /*@c19*/H2(a: g, x: y * 2, b: 5);
        }
        var b = T() * g;
        x = b;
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
