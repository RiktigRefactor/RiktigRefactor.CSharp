// ATTACK c3 x=w4,n=w5,a=w6
// ATTACK c8 -
// ATTACK c10 -
// ATTACK c11 x=w12,n=w13,b=w14,a=w15,g=w16
// ATTACK c18 x=w19,n=w20,a=w21
// ATTACK c22 n=w23,y=w24
// ATTACK c28 -
// ATTACK c29 n=w30,y=w31
// ATTACK c32 n=w33,y=w34 --inline-all
// ATTACK c35 -
// ATTACK c36 b=w37,a=w38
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
    static int H0(int x, int n, int a)
    {
        // a comment
        L(0);
        return a;
    }
    static int H1(int n, int y)
    {
        if (In(1))
        {
            y = y;
            y = y + 1;
            int x = 8;
        }
        else
        {
            for (int i1 = 0; i1 < 2; i1++)
            {
                L(n);
                continue;
            }
            if (Has(out int o2) && In(0)) L(1);
            y -= n;
        }
        return y;
    }
    static int H2(int b, int a)
    {
        if (a < b)
        {
            a++;
            L(b);
        }
        return b;
    }
    static int H3(int x, int n, int b)
    {
        x += bits;
        var a = (b > 2 ? n : 3);
        int g = a;
        return b;
    }
    static int Run()
    {
        int x = 1;
        int y = 3;
        int n = /*@c3*/H0(x, x * 2, x);
        for (int i7 = 0; i7 < 3; i7++)
        {
            foreach (var e9 in Enumerable.Range(0, /*@c8*/H1(n, y) & 3)) L(2);
            var b = /*@c10*/H3(x, n, (n > 2 ? y : 3)) + x;
        }
        if (/*@c11*/H3(x, n, 1) < 5)
        {
            foreach (var e17 in Enumerable.Range(0, x * 2 & 3)) L(2);
            n = /*@c18*/H0(x, n, y + 1);
            y = /*@c22*/H1(n, n * 2);
            try
            {
                y = /*@c28*/H1(x, y);
                L(n * 2);
                y = /*@c29*/H1(5, y++);
                L(/*@c32*/H1(n, n + 1));
            }
            catch (Exception)
            {
                L(x);
            }
        }
        if (/*@c35*/H3(bits, n, g) < 3)
        {
            fs.Add(() => x++);
            y += /*@c36*/H2((n > 2 ? n : 3), y + 1);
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
