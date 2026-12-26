// ATTACK a1 seconda1
// ATTACK a2 seconda2
// ATTACK a3 seconda3
// ATTACK a4 seconda4
// ATTACK a6 seconda6
// ATTACK a7 seconda7
// ATTACK a8 seconda8
// ATTACK a9 seconda9
// ATTACK a10 seconda10
// ATTACK a11 seconda11
// ATTACK a12 seconda12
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
        /*@a1*/x = 3;
        switch (N(3))
        {
            case 0:
                L(x);
                /*@a2*/x = 8;
                if (In(2))
                {
                    /*@a3*/y = y;
                    L(y);
                }
                break;
            case 1:
                try
                {
                    L(y);
                    /*@a4*/x = x;
                }
                catch (Exception)
                {
                    L(x);
                    L(x);
                }
                break;
            default:
                if (In(0))
                {
                    for (int i5 = 0; i5 < 3; i5++)
                    {
                        if (In(1)) return;
                        /*@a6*/y = 1;
                        y += x + 4;
                    }
                    L(x);
                }
                /*@a7*/y = x;
                if (G() > 40) break; goto case 1;
        }
        L(y);
        if (In(3)) return;
        L(x);
        if (In(0))
        {
            /*@a8*/x = 8;
            /*@a9*/x = 4;
            /*@a10*/y = y + 1;
        }
        else
        {
            L(y);
            L(y);
            /*@a11*/x = y;
        }
        /*@a12*/x = 7;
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
