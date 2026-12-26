// ATTACK c1 n=w2,y=w3
// ATTACK c8 b=w9,n=w10,x=w11,a=w12
// ATTACK c13 b=w14,n=w15
// ATTACK c23 -
// ATTACK c24 -
// ATTACK c30 b=w31,n=w32,x=w33,a=w34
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
    static int H0(int b, int n, int x)
    {
        var a = bits;
        return bits;
    }
    static int H1(int n, int y, int x)
    {
        L(y);
        return y;
    }
    static int H2(int b, int n)
    {
        return b;
    }
    static int H3()
    {
        L(new[] { 1, 2, 3 }.Where(q => q > g).Count());
        g += g;
        return g;
    }
    static int Run()
    {
        int x = 1;
        int y = 3;
        var b = /*@c1*/H1(y + 1, x, (y > 2 ? x : 3)) + x;
        for (int i7 = 0; i7 < 3; i7++)
        {
            y = /*@c8*/H0(g, x * 2, b * 2);
            L(b + /*@c13*/H2(b, 8));
            fs.Add(() => x++);
        }
        fs.Add(() => x++);
        for (int i22 = 0; i22 < 3; i22++)
        {
            var n = /*@c23*/H3();
            L(/*@c24*/H3());
            for (int i29 = 0; i29 < 3; i29++)
            {
                b += bits;
                L(bits);
                /*@c30*/H0(b, y + 1, x);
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
