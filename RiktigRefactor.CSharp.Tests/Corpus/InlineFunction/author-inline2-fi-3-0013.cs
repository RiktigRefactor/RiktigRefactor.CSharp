// ATTACK c5 a=w6,y=w7,b=w8
// ATTACK c9 a=w10
// ATTACK c17 x=w18,a=w19,n=w20
// ATTACK c21 x=w22,a=w23,n=w24 --inline-all
// ATTACK c25 a=w26,n=w27,y=w28
// ATTACK c31 x=w32,a=w33,n=w34
// ATTACK c35 a=w36,y=w37,b=w38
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
    static int H0(int a, int n, int y)
    {
        L(new[] { 1, 2, 3 }.Where(q => q > n).Count());
        return n;
    }
    static int H1(int a, int y)
    {
        var b = a;
        return b;
    }
    static int H2()
    {
        for (int i1 = 0; i1 < 2; i1++)
        {
            var b = g;
            L(g);
            continue;
        }
        int a = g * 2;
        for (int b = 0; b < 2; b++)
        {
            g++;
        }
        return a;
    }
    static int H3(int x, int a, int n)
    {
        for (int i2 = 0; i2 < 2; i2++)
        {
            int y = x;
            y += a + 1;
            y = bits;
        }
        return a;
    }
    static int Run()
    {
        int x = 1;
        int y = 3;
        for (int i4 = 0; i4 < 3; i4++)
        {
            /*@c5*/H1(1, x);
            x = /*@c9*/H2();
        }
        for (int i15 = 0; i15 < 3; i15++)
        {
            L(g + x + 1);
            for (int i16 = 0; i16 < 3; i16++)
            {
                x += /*@c17*/H3(y++, g, 2);
                L(bits);
                int r = /*@c21*/H3(x: x, a: y + 1, n: 5) * g;
                L(r + 1);
            }
            y = /*@c25*/H0(x + 1, bits, y);
            for (int i30 = 0; i30 < 3; i30++)
            {
                int n = /*@c31*/H3(x, y + 1, y);
                L(g + 3);
                L(/*@c35*/H1(y: y + 1, a: g));
                L(y);
            }
        }
        fs.Add(() => x++);
        fs.Add(() => y++);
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
