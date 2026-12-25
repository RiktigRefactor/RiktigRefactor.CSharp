// ATTACK a1 seconda1
// ATTACK a2 seconda2
// ATTACK a4 seconda4
// ATTACK a5 seconda5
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
        /*@a1*/y = (In(1) ? x : x);
        /*@a2*/y = x;
        lab3:
        L(y);
        /*@a4*/y = 7;
        /*@a5*/y = (In(2) ? y : x);
        switch (N(3))
        {
            case 0:
                L(y);
                /*@a6*/y = 2;
                /*@a7*/y = x;
                if (G() > 40) break; goto case 1;
            case 1:
                y += y + 1;
                /*@a8*/x = y;
                L(y);
                /*@a9*/x = 4;
                break;
            default:
                if (In(2)) return;
                if (In(2))
                {
                    if (In(0)) throw new Exception();
                    if (In(3)) throw new Exception();
                    /*@a10*/y = 1;
                }
                else
                {
                    L(x);
                }
                /*@a11*/x = 2;
                if (In(1)) throw new Exception();
                break;
        }
        if (In(1)) return;
        if (G() < 30 && In(0)) goto lab3;
        if (In(3)) return;
        /*@a12*/x = x;
        if (In(0)) return;
        L(y);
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
