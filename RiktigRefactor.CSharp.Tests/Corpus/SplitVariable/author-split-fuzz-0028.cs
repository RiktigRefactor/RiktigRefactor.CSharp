// ATTACK a1 seconda1
// ATTACK a2 seconda2
// ATTACK a4 seconda4
// ATTACK a5 seconda5
// ATTACK a6 seconda6
// ATTACK a7 seconda7
// ATTACK a9 seconda9
// ATTACK a10 seconda10
// ATTACK a11 seconda11
// ATTACK a12 seconda12
// ATTACK a13 seconda13
// ATTACK a14 seconda14
// ATTACK a15 seconda15
// ATTACK a16 seconda16
// ATTACK a17 seconda17
// ATTACK a19 seconda19
// ATTACK a21 seconda21
// ATTACK a22 seconda22
// ATTACK a23 seconda23
// ATTACK a24 seconda24
// ATTACK a25 seconda25
// ATTACK a26 seconda26
// ATTACK a27 seconda27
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
        /*@a2*/y = y;
        switch (N(0))
        {
            case 0:
                L(y);
                if (G() > 40) break; goto case 1;
            case 1:
                L(y);
                switch (N(1))
                {
                    case 0:
                        for (int i3 = 0; i3 < 3; i3++)
                        {
                            /*@a4*/y = 8;
                            L(y);
                        }
                        if (In(3))
                        {
                            /*@a5*/y = x;
                            /*@a6*/x = 8;
                        }
                        break;
                    case 1:
                        /*@a7*/x = x + 4;
                        lab8:
                        L(x);
                        /*@a9*/x = 5;
                        /*@a10*/y = 5;
                        /*@a11*/x = 6;
                        if (G() < 30 && In(3)) goto lab8;
                        break;
                    default:
                        /*@a12*/y = (In(2) ? x : x);
                        /*@a13*/y = x;
                        /*@a14*/x = y;
                        break;
                }
                break;
            default:
                /*@a15*/x = (In(1) ? y : x);
                switch (N(1))
                {
                    case 0:
                        L(y);
                        L(x);
                        break;
                    case 1:
                        /*@a16*/x = 8;
                        if (G() > 40) break; goto case 0;
                    default:
                        /*@a17*/y = (In(3) ? y : y);
                        if (In(2)) return;
                        for (int i18 = 0; i18 < 3; i18++)
                        {
                            /*@a19*/x = 5;
                        }
                        for (int i20 = 0; i20 < 3; i20++)
                        {
                            /*@a21*/x = 2;
                            if (In(1)) break;
                            if (In(0)) continue;
                            /*@a22*/y = 4;
                        }
                        break;
                }
                break;
        }
        /*@a23*/y = 5;
        if (In(2))
        {
            /*@a24*/y = 6;
        }
        else
        {
            /*@a25*/x = 3;
        }
        /*@a26*/y = (In(1) ? y : y);
        /*@a27*/x = (In(2) ? y : x);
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
