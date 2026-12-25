// ATTACK a1 seconda1
// ATTACK a4 seconda4
// ATTACK a5 seconda5
// ATTACK a6 seconda6
// ATTACK a7 seconda7
// ATTACK a8 seconda8
// ATTACK a9 seconda9
// ATTACK a10 seconda10
// ATTACK a12 seconda12
// ATTACK a13 seconda13
// ATTACK a14 seconda14
// ATTACK a15 seconda15
// ATTACK a16 seconda16
// ATTACK a17 seconda17
// ATTACK a18 seconda18
// ATTACK a19 seconda19
// ATTACK a20 seconda20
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
        /*@a1*/y = 7;
        lab2:
        L(y);
        for (int i3 = 0; i3 < 3; i3++)
        {
            L(y);
            /*@a4*/x = 0;
        }
        /*@a5*/y = y;
        try
        {
            L(x);
            /*@a6*/x = 4;
            /*@a7*/y = (In(1) ? y : y);
        }
        finally
        {
            /*@a8*/y = x;
            y += 4;
            /*@a9*/y = 7;
        }
        try
        {
            /*@a10*/y = 0;
            L(x);
            for (int i11 = 0; i11 < 3; i11++)
            {
                L(y);
            }
            switch (N(0))
            {
                case 0:
                    L(x);
                    /*@a12*/y = (In(1) ? x : y);
                    /*@a13*/x = x;
                    L(x);
                    break;
                case 1:
                    L(y);
                    if (G() > 40) break; goto case 0;
                default:
                    L(y);
                    L(x);
                    y += x;
                    L(x);
                    if (G() > 40) break; goto case 1;
            }
        }
        catch (Exception) when (W(y))
        {
            /*@a14*/x = (In(2) ? y : x);
            /*@a15*/y = x;
            if (In(3))
            {
                L(x);
                L(x);
            }
            if (In(1))
            {
                L(y);
                L(x);
                L(x);
            }
            else
            {
                L(x);
                /*@a16*/y = y;
            }
        }
        if (G() < 30 && In(2)) goto lab2;
        /*@a17*/x = y;
        L(x);
        /*@a18*/x = x;
        /*@a19*/y = (In(2) ? x : y);
        /*@a20*/x = y + 2;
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
