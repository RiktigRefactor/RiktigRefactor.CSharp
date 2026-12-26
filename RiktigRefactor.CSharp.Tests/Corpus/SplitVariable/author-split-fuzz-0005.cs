// ATTACK a2 seconda2
// ATTACK a3 seconda3
// ATTACK a4 seconda4
// ATTACK a5 seconda5
// ATTACK a6 seconda6
// ATTACK a7 seconda7
// ATTACK a8 seconda8
// ATTACK a10 seconda10
// ATTACK a11 seconda11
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
        L(x);
        if (In(3))
        {
            L(y);
            lab1:
            L(y);
            /*@a2*/x = x + 2;
            switch (N(3))
            {
                case 0:
                    L(y);
                    /*@a3*/x = x + 3;
                    break;
                case 1:
                    /*@a4*/x = 6;
                    /*@a5*/y = x;
                    break;
                default:
                    L(y);
                    /*@a6*/x = x;
                    L(y);
                    if (In(1)) return;
                    break;
            }
            L(y);
            if (G() < 30 && In(3)) goto lab1;
        }
        /*@a7*/y = x;
        L(y);
        /*@a8*/y = y;
        L(y);
        for (int i9 = 0; i9 < 3; i9++)
        {
            /*@a10*/x = (In(0) ? y : x);
            /*@a11*/x = 4;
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
