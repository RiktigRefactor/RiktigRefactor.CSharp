// ATTACK a1 seconda1
// ATTACK a2 seconda2
// ATTACK a3 seconda3
// ATTACK a4 seconda4
// ATTACK a5 seconda5
// ATTACK a6 seconda6
// ATTACK a7 seconda7
// ATTACK a8 seconda8
// ATTACK a9 seconda9
// ATTACK a11 seconda11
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
        if (In(1)) return;
        L(x);
        /*@a1*/y = 0;
        /*@a2*/y = y;
        if (In(2))
        {
            L(y);
        }
        else
        {
            if (In(1))
            {
                switch (N(1))
                {
                    case 0:
                        L(x);
                        /*@a3*/x = 2;
                        L(x);
                        /*@a4*/y = 4;
                        if (G() > 40) break; goto case 1;
                    case 1:
                        if (In(0)) return;
                        /*@a5*/x = x;
                        /*@a6*/x = y + 2;
                        /*@a7*/y = x + 2;
                        if (G() > 40) break; goto case 0;
                    default:
                        if (In(3)) return;
                        /*@a8*/y = (In(0) ? y : y);
                        /*@a9*/y = y;
                        if (In(1)) return;
                        break;
                }
            }
            else
            {
                for (int i10 = 0; i10 < 3; i10++)
                {
                    L(y);
                }
                /*@a11*/y = y;
                try
                {
                    /*@a12*/y = (In(1) ? y : x);
                    L(y);
                }
                finally
                {
                    L(y);
                    /*@a13*/x = x + 3;
                    /*@a14*/y = 2;
                }
            }
            /*@a15*/y = x;
            if (In(0))
            {
                /*@a16*/y = x + 2;
                /*@a17*/y = y;
                L(x);
                try
                {
                    /*@a18*/x = x;
                    if (In(2)) throw new Exception();
                }
                catch (Exception) when (W(x))
                {
                    L(y);
                    L(y);
                    /*@a19*/y = 0;
                }
            }
        }
        /*@a20*/x = 4;
        L(x);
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
