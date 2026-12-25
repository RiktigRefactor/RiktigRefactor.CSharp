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
// ATTACK a16 seconda16
// ATTACK a17 seconda17
// ATTACK a18 seconda18
// ATTACK a19 seconda19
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
        try
        {
            /*@a1*/x = y + 1;
            /*@a2*/y = (In(0) ? y : x);
            try
            {
                if (In(2)) return;
                y += (In(0) ? y : x);
                /*@a3*/x = 5;
                L(x);
            }
            finally
            {
                if (In(1))
                {
                    L(y);
                    /*@a4*/y = (In(0) ? x : y);
                }
                else
                {
                    /*@a5*/x = (In(0) ? x : y);
                    L(y);
                }
                L(x);
                /*@a6*/y = (In(0) ? x : x);
                if (In(0))
                {
                    /*@a7*/y = y;
                    /*@a8*/x = x + 3;
                    L(x);
                }
            }
            /*@a9*/x = 1;
        }
        finally
        {
            try
            {
                /*@a10*/x = x + 3;
                L(y);
                /*@a11*/y = 6;
                L(y);
            }
            catch (Exception)
            {
                if (In(1))
                {
                    /*@a12*/y = (In(3) ? y : y);
                    /*@a13*/y = y;
                    /*@a14*/x = 6;
                }
                /*@a15*/y = (In(3) ? x : x);
            }
        }
        L(y);
        L(x);
        /*@a16*/y = x;
        /*@a17*/x = 4;
        /*@a18*/y = y + 4;
        /*@a19*/x = x;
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
