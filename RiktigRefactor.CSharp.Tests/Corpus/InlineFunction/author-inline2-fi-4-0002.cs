// ATTACK c4 n=w5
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
    static int H0(int x)
    {
        x -= g;
        for (int i1 = 0; i1 < 2; i1++)
        {
            try
            {
                // a comment
            }
            finally
            {
                x++;
                L(x * 2);
                // a comment
            }
        }
        return x * 2;
    }
    static int H1()
    {
        int a = g + 1;
        g -= T();
        var x = T();
        return x;
    }
    static int H2(int n)
    {
        if (Has(out int o2) && n % 2 == 0) L(1);
        return (n > 2 ? n : 3);
    }
    static int H3()
    {
        var a = g * 2;
        return a + 1;
    }
    static int Run()
    {
        int x = 1;
        int y = 3;
        lab3:
        L(5);
        y = 0;
        if (T() < 9) goto lab3;
        L(g + /*@c4*/H2(x * 2));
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
