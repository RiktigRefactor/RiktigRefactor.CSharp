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
// ATTACK a13 seconda13
// ATTACK a14 seconda14
// ATTACK a15 seconda15
// ATTACK a16 seconda16
// ATTACK a17 seconda17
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
        if (In(0))
        {
            /*@a1*/y = x;
            L(x);
            if (In(1))
            {
                if (In(0)) throw new Exception();
                if (In(0))
                {
                    L(x);
                    L(x);
                }
                x += x;
            }
            if (In(1))
            {
                if (In(2))
                {
                    /*@a2*/x = x + 4;
                    x += 3;
                    L(x);
                    L(x);
                }
                for (int i3 = 0; i3 < 3; i3++)
                {
                    /*@a4*/y = y;
                    /*@a5*/x = 4;
                    L(y);
                    /*@a6*/y = x;
                }
                /*@a7*/x = y;
            }
        }
        if (In(0))
        {
            if (In(1))
            {
                if (In(0)) return;
                if (In(2))
                {
                    L(x);
                    /*@a8*/y = (In(1) ? x : y);
                    /*@a9*/x = x;
                    L(x);
                }
            }
            else
            {
                /*@a10*/y = 2;
                /*@a11*/x = y;
                /*@a12*/x = 7;
            }
            try
            {
                /*@a13*/x = 3;
            }
            finally
            {
                L(x);
            }
            try
            {
                /*@a14*/x = 2;
                if (In(0)) throw new Exception();
            }
            catch (Exception)
            {
                L(x);
                /*@a15*/y = y + 4;
                /*@a16*/x = (In(0) ? y : y);
                /*@a17*/x = x;
            }
            /*@a18*/y = 3;
        }
        /*@a19*/y = y;
        L(x);
        L(x);
        /*@a20*/x = y;
        /*@a21*/y = (In(1) ? x : x);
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
