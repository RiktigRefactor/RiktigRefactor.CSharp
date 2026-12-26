// ATTACK c5 z1=w6
// ATTACK c12 b=w13,x=w14,n=w15,z1=w16
// ATTACK c17 z1=w18 --inline-all
// ATTACK c19 b=w20,y=w21,a=w22,x=w23
// ATTACK c24 b=w25,x=w26,n=w27,z1=w28
// ATTACK c35 b=w36,x=w37,n=w38,z1=w39
// ATTACK c40 -
// ATTACK c41 x=w42,a=w43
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
    static int H0()
    {
        // a comment
        int z1 = g + 1;
        z1 = g * 2;
        return T();
    }
    static int H1(int x, int a)
    {
        // a comment
        try
        {
            if (x % 2 == 0)
            {
                a++;
                L(a);
                L((a > 2 ? a : 3));
            }
            else
            {
                L(a);
                x -= a * 2;
                int g = bits;
            }
            g += a;
            throw new Exception("h");
        }
        catch (Exception)
        {
            x += bits;
            L(x);
        }
        return x;
    }
    static int H2(int b, int x)
    {
        if (Has(out int o1) && x % 2 == 0) L(1);
        var n = T();
        var z1 = n + 1;
        return (n > 2 ? z1 : 3);
    }
    static int H3(int b, int y, int a)
    {
        for (int i2 = 0; i2 < 2; i2++)
        {
            for (int i3 = 0; i3 < 2; i3++)
            {
                L(y);
                continue;
            }
        }
        var x = 8;
        for (int z3 = 0; z3 < 2; z3++)
        {
            g += b;
            continue;
        }
        return a * 2;
    }
    static int Run()
    {
        int x = 1;
        int y = 3;
        for (int i4 = 0; i4 < 3; i4++)
        {
            /*@c5*/H0();
            y = y + 1;
            try
            {
                int b = /*@c12*/H2(b: x * 2, x: bits) + y;
                int r = /*@c17*/H0();
                var n = (b > 2 ? x : 3) * g;
                int a = /*@c19*/H3(n, 5, b) * g;
            }
            catch (Exception)
            {
                L(y);
            }
            y += /*@c24*/H2(g, bits);
        }
        for (int i29 = 0; i29 < 3; i29++)
        {
            for (int i31 = 0; i31 < 3; i31++)
            {
                fs.Add(() => x++);
                L(y * 2);
                L(/*@c35*/H2(bits, y));
            }
            x = /*@c40*/H1(x: bits, a: 4);
        }
        y = /*@c41*/H1(x * 2, T());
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
