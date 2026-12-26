// ATTACK a1 seconda1
// ATTACK a2 seconda2
// ATTACK a3 seconda3
// ATTACK a4 seconda4
using System;
class P
{
    static int bits, g, steps;
    static bool In(int i) => (bits & (1 << (i + g++ % 2))) != 0;
    static int N(int i) => (bits >> i) % 3;
    static int G() => g++;
    static bool W(int v) { L("w" + v); return v % 2 == 0; }
    static void L(object o) { if (++steps > 300) throw new OperationCanceledException(); Console.Write(o + " "); }
    static void Run()
    {
        int x = 0;
        int y = 1;
        L(y);
        if (In(3)) throw new Exception();
        /*@a1*/x = y;
        if (In(3)) return;
        /*@a2*/x = x;
        L(y);
        if (In(3))
        {
            if (In(0)) throw new Exception();
            /*@a3*/x = x;
            /*@a4*/x = (In(1) ? x : x);
        }
        L(x);
        L(y);
    }
    static void Main()
    {
        for (bits = 0; bits < 32; bits++)
        {
            g = 0; steps = 0;
            try { Run(); } catch (Exception e) { Console.Write(e.GetType().Name); }
            Console.WriteLine();
        }
    }
}
