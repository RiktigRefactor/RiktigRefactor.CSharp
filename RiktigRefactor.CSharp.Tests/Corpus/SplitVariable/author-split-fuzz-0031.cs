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
// ATTACK a17 seconda17
// ATTACK a18 seconda18
// ATTACK a19 seconda19
// ATTACK a20 seconda20
// ATTACK a21 seconda21
// ATTACK a22 seconda22
// ATTACK a23 seconda23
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
        /*@a1*/x = 7;
        L(y);
        /*@a2*/y = 5;
        lab3:
        L(y);
        if (In(0))
        {
            /*@a4*/x = 6;
            /*@a5*/x = x;
            if (In(1))
            {
                L(y);
                if (In(1)) throw new Exception();
                /*@a6*/y = 7;
            }
        }
        /*@a7*/x = 5;
        for (int i8 = 0; i8 < 3; i8++)
        {
            /*@a9*/x = y;
            L(x);
            /*@a10*/x = 2;
            /*@a11*/x = 8;
        }
        if (G() < 30 && In(0)) goto lab3;
        L(x);
        try
        {
            /*@a12*/y = 6;
            /*@a13*/y = (In(0) ? x : y);
        }
        catch (Exception) when (W(y))
        {
            /*@a14*/y = y + 2;
            /*@a15*/x = 4;
            try
            {
                lab16:
                L(x);
                /*@a17*/y = 8;
                L(y);
                /*@a18*/x = x;
                if (G() < 30 && In(2)) goto lab16;
            }
            finally
            {
                L(y);
                switch (N(1))
                {
                    case 0:
                        y += x;
                        L(y);
                        /*@a19*/x = (In(1) ? y : x);
                        if (G() > 40) break; goto case 1;
                    case 1:
                        /*@a20*/y = x + 1;
                        L(x);
                        break;
                    default:
                        L(y);
                        /*@a21*/x = (In(3) ? y : y);
                        if (G() > 40) break; goto case 1;
                }
                L(y);
            }
            /*@a22*/x = 8;
        }
        finally
        {
            /*@a23*/y = 3;
            L(y);
        }
        if (In(3)) throw new Exception();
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
