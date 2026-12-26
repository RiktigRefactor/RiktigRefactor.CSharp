// ATTACK c3 -
// ATTACK c7 -
// ATTACK c8 b=w9
// ATTACK c10 -
// ATTACK c13 b=w14,n=w15,y=w16
// ATTACK c17 -
// ATTACK c18 b=w19,n=w20,y=w21 --inline-all
// ATTACK c22 -
// ATTACK c23 -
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
        b -= b + 1;
        b -= b + 1;
        for (int i1 = 0; i1 < 2; i1++)
        {
            L(new[] { 1, 2, 3 }.Where(q => q > b).Count());
            continue;
        }
        return b;
    }
    static int H1()
    {
        g += g * 2;
        for (int b = 0; b < 2; b++)
        {
            L(g);
        }
        return T();
    }
    static int H2(int b, int n, int y)
    {
        g += n;
        L(b);
        y += bits;
        return n;
    }
    static int H3()
    {
        for (int z3 = 0; z3 < 2; z3++)
        {
            g += g * 2;
            g = g;
        }
        return g;
    }
    static int Run()
    {
        int x = 1;
        int y = 3;
        fs.Add(() => y++);
        y = y;
        y = x + 1;
        if (/*@c3*/H3() < 0)
        {
            for (int i6 = 0; i6 < 3; i6++)
            {
                L(/*@c7*/H3());
                L(y + /*@c8*/H0(3));
            }
            /*@c10*/H0(bits);
            for (int i12 = 0; i12 < 3; i12++)
            {
                L(/*@c13*/H2(g, T(), bits));
                x = /*@c17*/H0(y);
            }
            if (/*@c18*/H2(x, 8, 4) > 4)
            {
                L(g + /*@c22*/H3());
                x = /*@c23*/H1();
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
