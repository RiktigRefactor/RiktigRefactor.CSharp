// ATTACK a1 seconda1
// ATTACK a2 seconda2
// ATTACK a3 seconda3
// ATTACK a4 seconda4
// ATTACK a5 seconda5
// ATTACK a6 seconda6
// ATTACK a7 seconda7
// ATTACK a8 seconda8
// ATTACK a9 seconda9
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
        /*@a1*/y = x;
        /*@a2*/x = 7;
        /*@a3*/x = 4;
        /*@a4*/x = y;
        /*@a5*/y = x + 2;
        if (In(3)) throw new Exception();
        switch (N(3))
        {
            case 0:
                /*@a6*/x = y + 4;
                break;
            case 1:
                if (In(1)) return;
                L(x);
                /*@a7*/x = y;
                L(y);
                if (G() > 40) break; goto case 0;
            default:
                L(y);
                try
                {
                    L(y);
                }
                catch (Exception) when (W(y))
                {
                    if (In(2))
                    {
                        /*@a8*/y = x;
                        L(y);
                    }
                }
                /*@a9*/y = x + 1;
                break;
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
