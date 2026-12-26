// ATTACK a1 -
// ATTACK a3 -
using System;
using System.Collections.Generic;
class P
{
    static int bits, g, steps;
    static readonly List<Action> fs = [];
    static bool In(int i) => (bits & (1 << (i + g++ % 2))) != 0;
    static int G() { L("g"); return g++; }
    static void L(object o) { if (++steps > 200) throw new OperationCanceledException(); Console.Write(o + " "); }
    class D(int n) : IDisposable { public void Dispose() => Console.Write("d" + n + " "); }
    static int Run()
    {
        int x = 0;
        int y = 3;
        /*@a1*/if (In(2) || x > 3)
        {
            /*@a3*/if (In(0) && y > 2)
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    x = x + 1;
                    y = G();
                }
                x = 5;
                x = x;
            }
            else
            {
                int z6_0 = x + 1;
                L(z6_0);
                for (int i7 = 0; i7 < 3; i7++)
                {
                    int z8_1 = G();
                    L(z8_1);
                }
                return G();
            }
        }
        return G();
        return x * 10 + y;
    }
    static void Main()
    {
        for (bits = 0; bits < 32; bits++)
        {
            g = 0; steps = 0; fs.Clear();
            try { Console.Write("r" + Run()); foreach (var f in fs) f(); } catch (Exception e) { Console.Write(e.GetType().Name + e.Message); }
            Console.WriteLine();
        }
    }
}
