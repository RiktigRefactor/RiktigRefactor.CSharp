// ATTACK a1 seconda1
// ATTACK a2 seconda2
// ATTACK a3 seconda3
// ATTACK a4 seconda4
// ATTACK a5 seconda5
// ATTACK a6 seconda6
// ATTACK a7 seconda7
// ATTACK a8 seconda8
// ATTACK a9 seconda9
// ATTACK a10 seconda10
// ATTACK a11 seconda11
// ATTACK a12 seconda12
// ATTACK a14 seconda14
// ATTACK a15 seconda15
// ATTACK a16 seconda16
// ATTACK a18 seconda18
// ATTACK a19 seconda19
// ATTACK a20 seconda20
// ATTACK a21 seconda21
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
        /*@a1*/x = (In(0) ? x : y);
        if (In(2))
        {
            L(y);
        }
        L(x);
        try
        {
            if (In(2)) return;
            /*@a2*/y = 1;
            try
            {
                if (In(3))
                {
                    L(x);
                    if (In(1)) throw new Exception();
                    L(y);
                    /*@a3*/x = y + 3;
                }
                else
                {
                    L(y);
                }
                L(y);
            }
            finally
            {
                switch (N(1))
                {
                    case 0:
                        /*@a4*/y = x;
                        break;
                    case 1:
                        /*@a5*/y = x;
                        L(x);
                        if (G() > 40) break; goto case 0;
                    default:
                        /*@a6*/y = y + 2;
                        L(y);
                        L(x);
                        /*@a7*/x = (In(2) ? y : x);
                        break;
                }
                switch (N(2))
                {
                    case 0:
                        /*@a8*/y = 4;
                        L(y);
                        /*@a9*/y = x + 1;
                        break;
                    case 1:
                        L(x);
                        L(x);
                        L(y);
                        /*@a10*/x = 7;
                        break;
                    default:
                        /*@a11*/x = 5;
                        break;
                }
            }
            /*@a12*/y = x;
        }
        catch (Exception)
        {
            for (int i13 = 0; i13 < 3; i13++)
            {
                try
                {
                    x += 8;
                    L(x);
                }
                finally
                {
                    /*@a14*/y = y + 3;
                    /*@a15*/x = (In(0) ? y : y);
                    /*@a16*/y = x;
                    L(x);
                }
            }
            for (int i17 = 0; i17 < 3; i17++)
            {
                /*@a18*/x = 7;
                /*@a19*/x = (In(0) ? y : x);
                L(x);
            }
            if (In(2)) throw new Exception();
            if (In(0)) return;
        }
        x += (In(3) ? y : x);
        /*@a20*/y = 1;
        /*@a21*/x = 5;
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
