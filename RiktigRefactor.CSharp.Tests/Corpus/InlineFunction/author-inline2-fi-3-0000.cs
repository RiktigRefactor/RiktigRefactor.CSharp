// ATTACK c2 -
// ATTACK c5 n=w6
// ATTACK c7 -
// ATTACK c8 x=w9
// ATTACK c10 -
// ATTACK c17 n=w18
// ATTACK c19 x=w20
// ATTACK c21 x=w22
// ATTACK c31 n=w32
// ATTACK c34 x=w35
// ATTACK c36 -
// ATTACK c37 x=w38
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
        try
        {
            g += n;
            g += n;
            throw new Exception("h");
        }
        catch (Exception)
        {
            L(new[] { 1, 2, 3 }.Where(q => q > n).Count());
        }
        L(n);
        return n;
    }
    static int H1()
    {
        for (int i1 = 0; i1 < 2; i1++)
        {
            if (In(3))
            {
                var y = bits;
                L(y);
            }
            try
            {
                L(g * 2);
                g += g;
                g += g + 1;
                throw new Exception("h");
            }
            finally
            {
                L(g * 2);
                L(g * 2);
            }
            L(new[] { 1, 2, 3 }.Where(q => q > g).Count());
        }
        return g;
    }
    static int H2(int n, int b, int a)
    {
        L(a);
        L(new[] { 1, 2, 3 }.Where(q => q > a).Count());
        a -= b + 1;
        return n;
    }
    static int H3(int x)
    {
        x++;
        g += x;
        return x;
    }
    static int Run()
    {
        int x = 1;
        int y = 3;
        if (/*@c2*/H1() < 2)
        {
            for (int i4 = 0; i4 < 3; i4++)
            {
                /*@c5*/H0(y * 2);
                x = /*@c7*/H1();
                y = (y > 2 ? y : 3);
                y += /*@c8*/H3(x);
            }
            foreach (var e11 in Enumerable.Range(0, /*@c10*/H1() & 3)) L(2);
            for (int i16 = 0; i16 < 3; i16++)
            {
                y += /*@c17*/H0(y + 1);
                L(g + /*@c19*/H3((x > 2 ? x : 3)));
            }
        }
        var n = /*@c21*/H3(x);
        fs.Add(() => n++);
        for (int i27 = 0; i27 < 3; i27++)
        {
            y += bits;
            fs.Add(() => n++);
            for (int i30 = 0; i30 < 3; i30++)
            {
                var a = /*@c31*/H0(x) + n;
                fs.Add(() => y++);
                L(/*@c34*/H3(x));
                a += /*@c36*/H3(x);
            }
            foreach (var e39 in Enumerable.Range(0, /*@c37*/H3(x) & 3)) L(2);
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
