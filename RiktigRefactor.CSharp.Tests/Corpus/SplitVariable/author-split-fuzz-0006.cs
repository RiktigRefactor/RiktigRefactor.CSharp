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
// ATTACK a13 seconda13
// ATTACK a14 seconda14
// ATTACK a15 seconda15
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
        /*@a1*/x = (In(0) ? x : x);
        /*@a2*/x = 2;
        L(y);
        /*@a3*/y = 3;
        /*@a4*/y = 3;
        if (In(3))
        {
            if (In(2))
            {
                /*@a5*/y = 7;
                x += y;
                L(x);
            }
            else
            {
                switch (N(0))
                {
                    case 0:
                        if (In(0)) throw new Exception();
                        /*@a6*/y = y;
                        if (In(2)) throw new Exception();
                        if (G() > 40) break; goto case 1;
                    case 1:
                        L(x);
                        if (In(0)) throw new Exception();
                        /*@a7*/y = 3;
                        break;
                    default:
                        L(y);
                        L(x);
                        /*@a8*/x = y;
                        break;
                }
            }
            try
            {
                /*@a9*/y = x;
                /*@a10*/x = x;
                /*@a11*/y = x;
            }
            catch (Exception)
            {
                /*@a12*/x = 6;
                try
                {
                    L(x);
                }
                catch (Exception)
                {
                    /*@a13*/y = x;
                    /*@a14*/y = y + 3;
                }
                L(x);
            }
            L(x);
        }
        /*@a15*/x = y + 4;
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
