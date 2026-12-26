// ATTACK c2 y=w3
// ATTACK c4 n=w5,a=w6,x=w7,z1=w8 --inline-all
// ATTACK c9 b=w10,n=w11,a=w12,y=w13 --inline-all
// ATTACK c14 -
// ATTACK c15 b=w16,n=w17,a=w18,y=w19
// ATTACK c23 b=w24,n=w25,a=w26,y=w27
// ATTACK c33 y=w34,z2=w35 --inline-all
// ATTACK c41 n=w42,a=w43,x=w44,z1=w45
// ATTACK c47 n=w48,a=w49,x=w50,z1=w51
// ATTACK c58 -
// ATTACK c59 y=w60,z2=w61
// ATTACK c62 -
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
    static int H0(int b, int n, int a)
    {
        int y = n + 1;
        return y;
    }
    static int H1(int y)
    {
        y += 7;
        return y;
    }
    static int H2(int y)
    {
        int z2 = bits;
        return y;
    }
    static int H3(int n, int a, int x)
    {
        a = T();
        int z1 = g;
        return x;
    }
    static int Run()
    {
        int x = 1;
        int y = 3;
        for (int i1 = 0; i1 < 3; i1++)
        {
            if (/*@c2*/H1(y) < 1)
            {
                L(/*@c4*/H3(y * 2, (y > 2 ? x : 3), x));
                /*@c9*/H0(1, y + 1, g);
                L(/*@c14*/H3(x: y++, n: x + 1, a: x));
            }
            var b = /*@c15*/H0(T(), x++, x++);
            for (int i22 = 0; i22 < 3; i22++)
            {
                x = /*@c23*/H0(b, x, 4);
                fs.Add(() => b++);
                int n = b + 1 + b;
            }
            int a = /*@c33*/H2(g) * g;
        }
        try
        {
            /*@c41*/H3(x: T(), a: y + 1, n: x++);
            for (int i46 = 0; i46 < 3; i46++)
            {
                L(x + 1);
                x = /*@c47*/H3(x * 2, T(), x);
            }
            for (int i57 = 0; i57 < 3; i57++)
            {
                L(/*@c58*/H3(x, x * 2, bits));
                y += /*@c59*/H2(y);
                y = /*@c62*/H2(x);
                L((x > 2 ? x : 3));
            }
        }
        catch (Exception)
        {
            L(x);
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
