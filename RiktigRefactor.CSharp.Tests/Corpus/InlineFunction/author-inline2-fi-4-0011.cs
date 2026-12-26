// ATTACK c2 -
// ATTACK c3 - --inline-all
// ATTACK c4 -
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
        g = g;
        for (int i1 = 0; i1 < 2; i1++)
        {
            try
            {
                L(T());
            }
            finally
            {
                int n = (g > 2 ? g : 3);
            }
            var z2 = g + 1;
        }
        return g;
    }
    static int H1(int x, int y)
    {
        return x + 1;
    }
    static int H2()
    {
        g -= 2;
        return g;
    }
    static int H3()
    {
        g++;
        return 5;
    }
    static int Run()
    {
        int x = 1;
        int y = 3;
        var r = x + 1 + x;
        int n = /*@c2*/H3();
        var a = /*@c3*/H0() + r;
        L(/*@c4*/H3());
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
